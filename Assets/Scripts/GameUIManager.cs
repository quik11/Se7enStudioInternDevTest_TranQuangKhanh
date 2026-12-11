using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles full scene Reset button, Checkpoint Respawn button, and Death/Win UI panels.
/// </summary>
public class GameUIManager : MonoBehaviour
{
    [Header("Status UI Panels")]
    [SerializeField] private GameObject deathPanel;
    [SerializeField] private GameObject winPanel;

    [Header("Optional Checkpoint Respawn Button")]
    [SerializeField] private GameObject respawnCheckpointButton;
    [SerializeField] private bool onlyShowRespawnAfterCheckpoint = true;

    [Header("Quit")]
    [SerializeField] private bool allowEscapeToQuit = true;

    private void Awake()
    {
        if (deathPanel != null) deathPanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);
    }

    private void Update()
    {
        if (allowEscapeToQuit && Input.GetKeyDown(KeyCode.Escape))
        {
            QuitGame();
        }
    }

    /// <summary>
    /// Hook this method to the top-right "Reset" UI Button's OnClick() event.
    /// Reloads the entire scene back to Room 1.
    /// </summary>
    public void ResetScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    /// <summary>
    /// Hook this method to the "Respawn at Checkpoint" button inside DeathPanel.
    /// </summary>
    public void RespawnAtCheckpoint()
    {
        if (deathPanel != null) deathPanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);

        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            player.RespawnAtCheckpoint();
        }
    }

    public void ShowDeathUI()
    {
        if (deathPanel != null)
        {
            deathPanel.SetActive(true);
        }

        if (respawnCheckpointButton != null && onlyShowRespawnAfterCheckpoint)
        {
            PlayerController player = FindObjectOfType<PlayerController>();
            bool canRespawn = player != null && player.HasCheckpoint;
            respawnCheckpointButton.SetActive(canRespawn);
        }
    }

    public void ShowWinUI()
    {
        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }
    }

    /// <summary>
    /// Hook this method to a "Quit" UI Button's OnClick() event (or press Esc).
    /// </summary>
    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
