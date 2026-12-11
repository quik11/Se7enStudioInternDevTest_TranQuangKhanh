using UnityEngine;

/// <summary>
/// Attach to traps or pit-fall zones in Room 2 to trigger Char9's Death state on contact.
/// Works with both Trigger colliders (pit) and solid colliders (via PlayerController.OnControllerColliderHit).
/// </summary>
public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player != null)
        {
            TriggerDeath(player);
        }
    }

    public void TriggerDeath(PlayerController player)
    {
        if (player == null || player.IsDead || player.HasWon) return;

        player.Die();
        GameUIManager ui = FindObjectOfType<GameUIManager>();
        if (ui != null)
        {
            ui.ShowDeathUI();
        }
    }
}
