using UnityEngine;

/// <summary>
/// Vent door that starts closed and smoothly slides/rotates open when interacted with.
/// </summary>
public class VentDoor : MonoBehaviour, IInteractable
{
    [Header("Open Animation")]
    [SerializeField] private Vector3 openPositionOffset = new Vector3(0f, 2.2f, 0f);
    [SerializeField] private Vector3 openRotationOffset = Vector3.zero;
    [SerializeField] private float openSpeed = 4f;
    [SerializeField] private bool disableColliderOnOpen = true;

    [Header("UI Anchor")]
    [SerializeField] private Transform iconAnchor;

    private Vector3 _closedLocalPos;
    private Quaternion _closedLocalRot;
    private bool _isOpen;

    public bool CanInteract => !_isOpen;
    public Transform IconAnchor => iconAnchor;

    private void Awake()
    {
        _closedLocalPos = transform.localPosition;
        _closedLocalRot = transform.localRotation;
    }

    private void Update()
    {
        if (!_isOpen) return;

        Vector3 targetPos = _closedLocalPos + openPositionOffset;
        Quaternion targetRot = _closedLocalRot * Quaternion.Euler(openRotationOffset);

        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPos, openSpeed * Time.deltaTime);
        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRot, openSpeed * Time.deltaTime);
    }

    public void Interact(PlayerController player)
    {
        if (_isOpen) return;
        _isOpen = true;

        if (disableColliderOnOpen)
        {
            Collider[] cols = GetComponentsInChildren<Collider>();
            for (int i = 0; i < cols.Length; i++)
            {
                cols[i].enabled = false;
            }
        }
    }
}
