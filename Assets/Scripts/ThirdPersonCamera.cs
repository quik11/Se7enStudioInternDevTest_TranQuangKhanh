using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Third-person orbit camera that follows the player and rotates smoothly while holding left mouse button.
/// </summary>
public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 targetOffset = new Vector3(0f, 1.4f, 0f);

    [Header("Orbit Settings")]
    [SerializeField] private float distance = 4.5f;
    [SerializeField] private float minDistance = 1.5f;
    [SerializeField] private float maxDistance = 8f;
    [SerializeField] private float sensitivityX = 3.5f;
    [SerializeField] private float sensitivityY = 2.5f;
    [SerializeField] private float minPitch = -20f;
    [SerializeField] private float maxPitch = 65f;
    [SerializeField] private float rotationSmoothTime = 0.04f;

    [Header("Collision")]
    [SerializeField] private float collisionRadius = 0.2f;
    [SerializeField] private float followSmoothTime = 0.05f;
    [SerializeField] private float zoomOutSmoothSpeed = 8f;

    private float _targetYaw;
    private float _targetPitch = 18f;
    private float _currentYaw;
    private float _currentPitch = 18f;
    private float _yawVelocity;
    private float _pitchVelocity;

    private bool _isDragging;
    private Vector3 _pivotVelocity;
    private Vector3 _smoothedPivot;
    private float _currentDistance;

    private void Start()
    {
        _currentDistance = distance;
        if (target == null)
        {
            PlayerController player = FindObjectOfType<PlayerController>();
            if (player != null)
            {
                target = player.transform;
            }
        }

        if (target != null)
        {
            _targetYaw = target.eulerAngles.y;
            _currentYaw = _targetYaw;
            _smoothedPivot = target.position + targetOffset;
        }
    }

    private void LateUpdate()
    {
        if (target == null) return;

        HandleRotationInput();
        HandleZoomInput();

        _currentYaw = Mathf.SmoothDampAngle(_currentYaw, _targetYaw, ref _yawVelocity, rotationSmoothTime);
        _currentPitch = Mathf.SmoothDamp(_currentPitch, _targetPitch, ref _pitchVelocity, rotationSmoothTime);

        Vector3 desiredPivot = target.position + targetOffset;
        _smoothedPivot = Vector3.SmoothDamp(_smoothedPivot, desiredPivot, ref _pivotVelocity, followSmoothTime);

        Quaternion rotation = Quaternion.Euler(_currentPitch, _currentYaw, 0f);
        Vector3 desiredDir = rotation * Vector3.back;
        float collisionDistance = ResolveCameraCollision(_smoothedPivot, desiredDir, distance);

        // Snap in quickly when blocked by walls, ease out smoothly when clear
        if (collisionDistance < _currentDistance)
        {
            _currentDistance = collisionDistance;
        }
        else
        {
            _currentDistance = Mathf.Lerp(_currentDistance, collisionDistance, zoomOutSmoothSpeed * Time.deltaTime);
        }

        transform.position = _smoothedPivot + desiredDir * _currentDistance;
        transform.LookAt(_smoothedPivot);
    }

    private void HandleRotationInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            _isDragging = !overUI;
        }
        else if (Input.GetMouseButtonUp(0))
        {
            _isDragging = false;
        }

        if (_isDragging && Input.GetMouseButton(0))
        {
            _targetYaw += Input.GetAxis("Mouse X") * sensitivityX;
            _targetPitch -= Input.GetAxis("Mouse Y") * sensitivityY;
            _targetPitch = Mathf.Clamp(_targetPitch, minPitch, maxPitch);
        }
    }

    private void HandleZoomInput()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.001f)
        {
            distance = Mathf.Clamp(distance - scroll * 2f, minDistance, maxDistance);
        }
    }

    private float ResolveCameraCollision(Vector3 pivot, Vector3 dir, float maxDist)
    {
        RaycastHit[] hits = Physics.SphereCastAll(pivot, collisionRadius, dir, maxDist, ~0, QueryTriggerInteraction.Ignore);
        float closest = maxDist;

        for (int i = 0; i < hits.Length; i++)
        {
            Transform hitTransform = hits[i].transform;
            if (hitTransform == target || hitTransform.IsChildOf(target))
            {
                continue;
            }
            if (hits[i].distance < closest)
            {
                closest = hits[i].distance;
            }
        }

        return Mathf.Max(0.4f, closest - 0.1f);
    }
}
