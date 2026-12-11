using UnityEngine;

/// <summary>
/// Trigger zone placed at the entrance of Room 2 to save Char9's respawn checkpoint.
/// </summary>
public class CheckpointZone : MonoBehaviour
{
    [Tooltip("Optional exact spawn point. If left empty, uses this object's position and rotation.")]
    [SerializeField] private Transform spawnPoint;

    private bool _activated;

    private void OnTriggerEnter(Collider other)
    {
        if (_activated) return;

        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null || player.IsDead || player.HasWon) return;

        _activated = true;
        Transform point = spawnPoint != null ? spawnPoint : transform;
        player.SetCheckpoint(point.position, point.rotation);
    }
}
