using UnityEngine;

/// <summary>
/// Detects nearby IInteractable objects around Char9, displays the interact UI icon,
/// and triggers interaction when the player left-clicks the UI icon.
/// </summary>
public class PlayerInteractor : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private float interactRadius = 2.5f;
    [SerializeField] private Vector3 checkOffset = new Vector3(0f, 1f, 0f);

    [Header("UI Icon")]
    [SerializeField] private GameObject interactIconUI;
    [SerializeField] private RectTransform interactIconRect;
    [SerializeField] private Vector3 iconWorldOffset = new Vector3(0f, 1.2f, 0f);
    [SerializeField] private bool followTargetInWorld = true;

    [Header("References")]
    [SerializeField] private PlayerController playerController;

    private IInteractable _currentTarget;
    private Collider _currentTargetCollider;
    private readonly Collider[] _overlapResults = new Collider[32];

    private void Awake()
    {
        if (playerController == null)
        {
            playerController = GetComponent<PlayerController>();
        }
        if (interactIconUI != null)
        {
            if (interactIconRect == null)
            {
                interactIconRect = interactIconUI.GetComponent<RectTransform>();
            }
            interactIconUI.SetActive(false);
        }
    }

    private void Update()
    {
        if (playerController != null && (playerController.IsDead || playerController.HasWon))
        {
            _currentTarget = null;
            if (interactIconUI != null && interactIconUI.activeSelf)
            {
                interactIconUI.SetActive(false);
            }
            return;
        }

        _currentTarget = FindClosestInteractable(out _currentTargetCollider);
        UpdateIconUI();
    }

    /// <summary>
    /// Hook this method to the Interact UI Button's OnClick() event.
    /// </summary>
    public void OnInteractIconClicked()
    {
        if (_currentTarget == null || !_currentTarget.CanInteract) return;
        if (playerController != null && (playerController.IsDead || playerController.HasWon)) return;

        if (playerController != null)
        {
            playerController.TriggerInteract();
        }
        _currentTarget.Interact(playerController);
    }

    private IInteractable FindClosestInteractable(out Collider closestCollider)
    {
        Vector3 center = transform.position + checkOffset;
        int hitCount = Physics.OverlapSphereNonAlloc(center, interactRadius, _overlapResults, ~0, QueryTriggerInteraction.Collide);

        IInteractable closest = null;
        closestCollider = null;
        float closestSqrDist = float.MaxValue;

        for (int i = 0; i < hitCount; i++)
        {
            Collider col = _overlapResults[i];
            if (col == null) continue;

            IInteractable candidate = col.GetComponentInParent<IInteractable>();
            if (candidate == null || !candidate.CanInteract) continue;

            Transform anchor = candidate.IconAnchor;
            Vector3 targetPos = anchor != null ? anchor.position : col.bounds.center;
            float sqrDist = (targetPos - center).sqrMagnitude;

            if (sqrDist < closestSqrDist)
            {
                closestSqrDist = sqrDist;
                closest = candidate;
                closestCollider = col;
            }
        }

        return closest;
    }

    private void UpdateIconUI()
    {
        if (interactIconUI == null) return;

        bool shouldShow = _currentTarget != null;
        if (!shouldShow)
        {
            if (interactIconUI.activeSelf)
            {
                interactIconUI.SetActive(false);
            }
            return;
        }

        if (!followTargetInWorld || interactIconRect == null || Camera.main == null)
        {
            if (!interactIconUI.activeSelf)
            {
                interactIconUI.SetActive(true);
            }
            return;
        }

        Transform anchor = _currentTarget.IconAnchor;
        Vector3 basePos = anchor != null
            ? anchor.position
            : (_currentTargetCollider != null ? _currentTargetCollider.bounds.center : transform.position);
        Vector3 worldPos = basePos + iconWorldOffset;
        Vector3 screenPos = Camera.main.WorldToScreenPoint(worldPos);

        if (screenPos.z <= 0f)
        {
            if (interactIconUI.activeSelf)
            {
                interactIconUI.SetActive(false);
            }
            return;
        }

        const float margin = 60f;
        screenPos.x = Mathf.Clamp(screenPos.x, margin, Screen.width - margin);
        screenPos.y = Mathf.Clamp(screenPos.y, margin, Screen.height - margin);
        interactIconRect.position = screenPos;

        if (!interactIconUI.activeSelf)
        {
            interactIconUI.SetActive(true);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position + checkOffset, interactRadius);
    }
}
