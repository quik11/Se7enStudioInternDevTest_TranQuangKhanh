using UnityEngine;

/// <summary>
/// Place at the end of Room 2's vent tunnel to detect mission completion,
/// freeze Char9 in a winning pose, and show the Win panel.
/// </summary>
public class GoalZone : MonoBehaviour
{
    [SerializeField] private bool triggerOnce = true;

    private bool _reached;

    private void OnTriggerEnter(Collider other)
    {
        if (triggerOnce && _reached) return;

        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null || player.IsDead || player.HasWon) return;

        _reached = true;
        player.Win();

        GameUIManager ui = FindObjectOfType<GameUIManager>();
        if (ui != null)
        {
            ui.ShowWinUI();
        }
    }
}
