using System.Collections;
using UnityEngine;

/// <summary>
/// Interactive button in room 2 that extends all assigned RetractablePlatforms when clicked.
/// </summary>
public class PlatformButton : MonoBehaviour, IInteractable
{
    [Header("Platforms to Extend")]
    [SerializeField] private RetractablePlatform[] platforms;
    [SerializeField] private float staggerDelay = 0.15f;

    [Header("Visual Feedback")]
    [SerializeField] private Vector3 pressedLocalOffset = new Vector3(0f, -0.05f, 0f);
    [SerializeField] private Transform iconAnchor;

    private bool _isActivated;

    public bool CanInteract => !_isActivated;
    public Transform IconAnchor => iconAnchor;

    public void Interact(PlayerController player)
    {
        if (_isActivated) return;
        _isActivated = true;
        transform.localPosition += pressedLocalOffset;
        StartCoroutine(ExtendPlatformsRoutine());
    }

    private IEnumerator ExtendPlatformsRoutine()
    {
        if (platforms == null) yield break;

        for (int i = 0; i < platforms.Length; i++)
        {
            if (platforms[i] != null)
            {
                platforms[i].Extend();
            }

            if (staggerDelay > 0f)
            {
                yield return new WaitForSeconds(staggerDelay);
            }
        }
    }
}
