using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(ARObjectInfo))]
public class ObjectInteraction : MonoBehaviour
{
    public bool IsActive { get; private set; } = false;

    ARObjectInfo  _info;
    Animator      _animator;
    Animation     _legacyAnim;

    Vector3   _idleLocalPos;
    Vector3   _idleLocalScale;
    Coroutine _activeCoroutine;

    GameObject[] _paperChildren;

    // Objek membesar 2.5x dan naik saat di-tap
    const float SCALE_MULTIPLIER = 2.5f;
    

    void Start()
    {
        _info           = GetComponent<ARObjectInfo>();
        _idleLocalPos   = transform.localPosition;
        _idleLocalScale = transform.localScale;
        _animator       = GetComponent<Animator>();
        _legacyAnim     = GetComponent<Animation>();

        CachePaperChildren();
        SetPaperVisible(false);
    }

    void CachePaperChildren()
    {
        if (_info == null) return;
        var paperNames = _info.paperChildNames;
        _paperChildren = new GameObject[paperNames.Length];
        for (int i = 0; i < paperNames.Length; i++)
        {
            Transform found = null;
            foreach (var t in GetComponentsInChildren<Transform>(true))
                if (t.name == paperNames[i] && t != transform)
                { found = t; break; }
            _paperChildren[i] = found?.gameObject;
            if (found == null)
                Debug.LogWarning($"[ObjInteract] {name}: paper '{paperNames[i]}' NOT FOUND");
        }
    }

    public void Activate()
    {
        if (IsActive) return;
        IsActive = true;

        if (_activeCoroutine != null) StopCoroutine(_activeCoroutine);
        _activeCoroutine = StartCoroutine(ActivateRoutine());

        ARUIManager.Instance?.ShowCard(_info);
    }

    IEnumerator ActivateRoutine()
    {
        // Tampilkan kertas SEBELUM animasi
        SetPaperVisible(true);

        // Scale up + naik. Tinggi naik diambil dari Inspector (ARObjectInfo.floatHeight)
        Vector3 targetScale = _idleLocalScale * SCALE_MULTIPLIER;
        Vector3 targetPos   = _idleLocalPos + Vector3.up * _info.floatHeight;

        float duration = _info.floatDuration;
        float elapsed  = 0f;
        Vector3 startPos   = transform.localPosition;
        Vector3 startScale = transform.localScale;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t  = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
            transform.localPosition = Vector3.Lerp(startPos,   targetPos,   t);
            transform.localScale    = Vector3.Lerp(startScale, targetScale, t);
            yield return null;
        }
        transform.localPosition = targetPos;
        transform.localScale    = targetScale;

        // Mulai animasi setelah naik
        PlayAnim(true);
    }

    public void Deactivate()
    {
        if (!IsActive) return;
        IsActive = false;

        if (_activeCoroutine != null) StopCoroutine(_activeCoroutine);
        _activeCoroutine = StartCoroutine(DeactivateRoutine());

        ARUIManager.Instance?.HideCard();
    }

    IEnumerator DeactivateRoutine()
    {
        PlayAnim(false);
        SetPaperVisible(false);

        float duration = _info.floatDuration;
        float elapsed  = 0f;
        Vector3 startPos   = transform.localPosition;
        Vector3 startScale = transform.localScale;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t  = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
            transform.localPosition = Vector3.Lerp(startPos,   _idleLocalPos,   t);
            transform.localScale    = Vector3.Lerp(startScale, _idleLocalScale, t);
            yield return null;
        }
        transform.localPosition = _idleLocalPos;
        transform.localScale    = _idleLocalScale;
    }

    void PlayAnim(bool play)
    {
        // ── Legacy Animation (Buku) ──────────────────────────
        if (_info.useLegacyAnimation)
        {
            if (_legacyAnim == null)
            {
                _legacyAnim = GetComponent<Animation>();
                if (_legacyAnim == null) { Debug.LogWarning($"[ObjInteract] {name}: No Animation!"); return; }
            }

            if (play)
            {
                // Tiap clip menyasar transform berbeda (Controller-Object + Page-1..5),
                // jadi semua diputar bersamaan, masing-masing di layer berbeda agar
                // tidak saling menghentikan (Play default = StopSameLayer).
                int layer = 0;
                foreach (AnimationState state in _legacyAnim)
                {
                    state.wrapMode = WrapMode.Loop;
                    state.layer    = layer++;
                    state.weight   = 1f;
                    state.speed    = 1f;
                    _legacyAnim.Play(state.name, PlayMode.StopSameLayer);
                }
            }
            else
            {
                _legacyAnim.Stop();
            }
            return;
        }

        // ── Animator (Pensil, Pulpen, Penghapus, TempPensil) ────
        if (_animator == null)
        {
            _animator = GetComponent<Animator>();
            if (_animator == null) { Debug.LogWarning($"[ObjInteract] {name}: No Animator!"); return; }
        }

        _animator.SetBool("isActive", play);
        // TIDAK pakai Rebind() karena akan reset paper visibility
    }

    void SetPaperVisible(bool visible)
    {
        if (_paperChildren == null) return;
        foreach (var go in _paperChildren)
        {
            if (go != null)
                go.SetActive(visible);
        }
    }
}