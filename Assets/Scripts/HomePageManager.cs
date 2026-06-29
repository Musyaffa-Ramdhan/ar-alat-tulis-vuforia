using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Controller untuk HomePage.
/// </summary>
public class HomePageManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] GameObject _homePanel;
    [SerializeField] GameObject _helpPanel;

    public void OnStartButton()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void OnCaraPakaiButton()
    {
        if (_homePanel != null) _homePanel.SetActive(false);
        if (_helpPanel != null) _helpPanel.SetActive(true);
    }

    public void OnBackButton()
    {
        if (_helpPanel != null) _helpPanel.SetActive(false);
        if (_homePanel != null) _homePanel.SetActive(true);
    }
}