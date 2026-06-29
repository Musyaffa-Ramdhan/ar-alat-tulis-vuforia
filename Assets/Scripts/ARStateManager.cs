using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

/// <summary>
/// Singleton. State manager tap — kompatibel dengan New Input System.
/// Pasang di ARCamera. Assign _arCamera via Inspector.
/// </summary>
public class ARStateManager : MonoBehaviour
{
    public static ARStateManager Instance { get; private set; }

    [SerializeField] LayerMask _interactableLayer = ~0;
    [SerializeField] Camera    _arCamera;

    ObjectInteraction _activeObject = null;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void OnEnable()
    {
        // Aktifkan Enhanced Touch Support (New Input System)
        EnhancedTouchSupport.Enable();
    }

    void OnDisable()
    {
        EnhancedTouchSupport.Disable();
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }


    void Start()
    {
        if (_arCamera == null)
            _arCamera = Camera.main;
    }

    void Update()
    {
        bool    didTap = false;
        Vector2 tapPos = Vector2.zero;

#if UNITY_EDITOR
        // Editor: pakai mouse klik kiri
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            didTap = true;
            tapPos = Mouse.current.position.ReadValue();
        }
#else
        // Device: pakai Enhanced Touch (New Input System)
        if (Touch.activeTouches.Count > 0)
        {
            var touch = Touch.activeTouches[0];
            if (touch.phase == UnityEngine.InputSystem.TouchPhase.Began)
            {
                didTap = true;
                tapPos = touch.screenPosition;
            }
        }
#endif

        if (!didTap) return;

        // Jangan proses tap jika mengenai UI
        if (UnityEngine.EventSystems.EventSystem.current != null &&
            UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
            return;

        if (_arCamera == null)
        {
            _arCamera = Camera.main;
            if (_arCamera == null) return;
        }

        Ray        ray = _arCamera.ScreenPointToRay(tapPos);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 10f, _interactableLayer))
        {
            ObjectInteraction hitObj =
                hit.collider.GetComponentInParent<ObjectInteraction>();

            if (hitObj != null)
            {
                if (_activeObject == hitObj)
                    ForceDeactivate();
                else
                {
                    ForceDeactivate();
                    hitObj.Activate();
                    _activeObject = hitObj;
                }
                return;
            }
        }

        ForceDeactivate();
    }

    public void ForceDeactivate()
    {
        if (_activeObject == null) return;
        _activeObject.Deactivate();
        _activeObject = null;
    }
}