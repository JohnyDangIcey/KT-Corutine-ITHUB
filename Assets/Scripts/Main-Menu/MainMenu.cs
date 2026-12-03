using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Scenes")]
    [SerializeField] private string _warehouseSceneName = "Warehouse";
    [SerializeField] private string _starCollectorSceneName = "StarCollector";

    [Header("Buttons")]
    [SerializeField] private Button _warehouseButton;
    [SerializeField] private Button _starCollectorButton;

    private void OnEnable()
    {
        if (_warehouseButton != null)
            _warehouseButton.onClick.AddListener(LoadWarehouse);

        if (_starCollectorButton != null)
            _starCollectorButton.onClick.AddListener(LoadStarCollector);
    }

    private void OnDisable()
    {
        if (_warehouseButton != null)
            _warehouseButton.onClick.RemoveListener(LoadWarehouse);

        if (_starCollectorButton != null)
            _starCollectorButton.onClick.RemoveListener(LoadStarCollector);
    }

    private void LoadWarehouse()
    {
        SceneManager.LoadScene(_warehouseSceneName);
    }

    private void LoadStarCollector()
    {
        SceneManager.LoadScene(_starCollectorSceneName);
    }
}