using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject _menuPanel;      // панель меню (дочерний объект)
    [SerializeField] private Button _playButton;
    [SerializeField] private Button _quitButton;

    private void Start()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null) return;

        _playButton.onClick.AddListener(gm.StartGame);
        _quitButton.onClick.AddListener(QuitGame);

        gm.OnGameRunningChanged += HandleGameRunningChanged;

        // Синхронизируемся с текущим состоянием при загрузке
        HandleGameRunningChanged(gm.IsGameRunning);
    }

    private void OnDestroy()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null) return;

        gm.OnGameRunningChanged -= HandleGameRunningChanged;
        _playButton.onClick.RemoveListener(gm.StartGame);
        _quitButton.onClick.RemoveListener(QuitGame);
    }

    private void HandleGameRunningChanged(bool isRunning)
    {
        _menuPanel.SetActive(!isRunning);
    }

    // Выход — ответственность UI, GameManager о нём не знает
    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
