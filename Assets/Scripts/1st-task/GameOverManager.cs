using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [SerializeField] private GameObject gameOverUI;
    [SerializeField] private float restartDelay = 5f;

    private SecurityCamera[] _cameras;
    private bool _isGameOver;

    private void Awake()
    {
        _cameras = FindObjectsByType<SecurityCamera>(FindObjectsSortMode.None);

        if (gameOverUI != null)
            gameOverUI.SetActive(false);
    }

    private void OnEnable()
    {
        foreach (SecurityCamera cam in _cameras)
            cam.OnPlayerDetected += HandlePlayerDetected;
    }

    private void OnDisable()
    {
        foreach (SecurityCamera cam in _cameras)
        {
            if (cam != null)
                cam.OnPlayerDetected -= HandlePlayerDetected;
        }
    }

    private void HandlePlayerDetected()
    {
        if (_isGameOver)
            return;

        _isGameOver = true;

        PlayerMovement player = FindFirstObjectByType<PlayerMovement>();
        if (player != null)
            player.enabled = false;

        if (gameOverUI != null)
            gameOverUI.SetActive(true);

        StartCoroutine(RestartAfterDelay());
    }

    private IEnumerator RestartAfterDelay()
    {
        yield return new WaitForSeconds(restartDelay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}