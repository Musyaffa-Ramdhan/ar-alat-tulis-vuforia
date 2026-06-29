using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ARUIManager : MonoBehaviour
{
    public static ARUIManager Instance { get; private set; }

    [SerializeField] GameObject      _cardPanel;
    [SerializeField] TextMeshProUGUI _nameText;
    [SerializeField] TextMeshProUGUI _descText;
    [SerializeField] Button          _closeButton;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        // Sembunyikan card di awal
        if (_cardPanel != null) _cardPanel.SetActive(false);
    }

    void Start()
    {
        if (_closeButton != null)
            _closeButton.onClick.AddListener(OnCloseClicked);
    }

    void OnDestroy()
    {
        if (_closeButton != null)
            _closeButton.onClick.RemoveListener(OnCloseClicked);
        if (Instance == this) Instance = null;
    }


    public void ShowCard(ARObjectInfo info)
    {
        if (_cardPanel == null) return;
        if (_nameText != null) _nameText.text = info.objectName;
        if (_descText != null) _descText.text = info.description;
        _cardPanel.SetActive(true);
    }

    public void HideCard()
    {
        if (_cardPanel == null) return;
        _cardPanel.SetActive(false);
    }

    void OnCloseClicked()
    {
        if (ARStateManager.Instance != null)
            ARStateManager.Instance.ForceDeactivate();
        else
            HideCard();
    }
}