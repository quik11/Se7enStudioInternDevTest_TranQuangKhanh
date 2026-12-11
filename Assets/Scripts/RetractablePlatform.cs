using UnityEngine;

/// <summary>
/// Platform placed in its extended (open) pose in the Scene, which starts retracted
/// and smoothly extends when triggered by a PlatformButton.
/// </summary>
public class RetractablePlatform : MonoBehaviour
{
    [Header("Retracted Pose (relative to placed pose in Scene)")]
    [SerializeField] private Vector3 retractedPositionOffset = new Vector3(0f, 0f, -1.5f);
    [SerializeField] private Vector3 retractedScaleMultiplier = Vector3.one;
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private bool disableColliderWhileRetracted = true;

    private Vector3 _openLocalPos;
    private Vector3 _openLocalScale;
    private Vector3 _retractedLocalPos;
    private Vector3 _retractedLocalScale;
    private Collider[] _colliders;
    private bool _isExtended;

    private void Awake()
    {
        _openLocalPos = transform.localPosition;
        _openLocalScale = transform.localScale;
        _retractedLocalPos = _openLocalPos + retractedPositionOffset;
        _retractedLocalScale = Vector3.Scale(_openLocalScale, retractedScaleMultiplier);

        _colliders = GetComponentsInChildren<Collider>();

        transform.localPosition = _retractedLocalPos;
        transform.localScale = _retractedLocalScale;
        SetCollidersEnabled(!disableColliderWhileRetracted);
    }

    private void Update()
    {
        Vector3 targetPos = _isExtended ? _openLocalPos : _retractedLocalPos;
        Vector3 targetScale = _isExtended ? _openLocalScale : _retractedLocalScale;

        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPos, moveSpeed * Time.deltaTime);
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, moveSpeed * Time.deltaTime);
    }

    public void Extend()
    {
        if (_isExtended) return;
        _isExtended = true;
        SetCollidersEnabled(true);
    }

    private void SetCollidersEnabled(bool enabledState)
    {
        if (_colliders == null) return;
        for (int i = 0; i < _colliders.Length; i++)
        {
            _colliders[i].enabled = enabledState;
        }
    }
}
