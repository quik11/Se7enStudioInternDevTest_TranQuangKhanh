using UnityEngine;

/// <summary>
/// Contract for world objects (vent doors, platform buttons) that Char9 can interact with via UI icon.
/// </summary>
public interface IInteractable
{
    bool CanInteract { get; }
    Transform IconAnchor { get; }
    void Interact(PlayerController player);
}
