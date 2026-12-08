using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SculptureInfo))]
public class GazeInfoPanel : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject infoIcon;
    [SerializeField] private GameObject infoPanel;

    [Header("Gaze Settings")]
    [SerializeField] private float openDelay = 0.5f;
    [SerializeField] private float closeDelay = 1f;
    [SerializeField] private float expandDuration = 0.2f;

    private Coroutine expandCoroutine;
    private Coroutine closeCoroutine;

    private Vector3 expandedScale;
    private bool isGazedAt;
    private bool isCollapsing;
    private RectTransform textRect;
    private BoxCollider textCollider;

    private void Awake()
    {
        SculptureInfo sculptureInfo = GetComponent<SculptureInfo>();
        if (infoIcon == null || infoPanel == null || sculptureInfo.informationText == null)
        {
            Debug.LogError("Assign the info icon, panel and information text.", this);
            enabled = false;
            return;
        }

        textRect = sculptureInfo.informationText.rectTransform;
        textCollider = textRect.GetComponent<BoxCollider>();
        if (infoIcon.GetComponent<Collider>() == null || textCollider == null)
        {
            Debug.LogError("Add colliders to the info icon and information text.", this);
            enabled = false;
            return;
        }

        if (!infoIcon.transform.IsChildOf(transform) ||
            !infoPanel.transform.IsChildOf(transform) ||
            !textRect.IsChildOf(infoPanel.transform) ||
            openDelay <= 0f || textCollider.size.z <= 0f)
        {
            Debug.LogError("The icon and panel must be children of Info, the text must be inside the panel, and the open delay and text collider depth must be positive.", this);
            enabled = false;
            return;
        }

        sculptureInfo.interactModeOverride = InteractMode.Dwell;
        sculptureInfo.dwellTimerOverride = openDelay;
        expandedScale = infoPanel.transform.localScale;
        infoPanel.SetActive(false);
        infoIcon.SetActive(true);
    }

    public void OnGazeEnter()
    {
        if (!isActiveAndEnabled)
            return;

        isGazedAt = true;

        if (closeCoroutine != null)
        {
            StopCoroutine(closeCoroutine);
            closeCoroutine = null;
            if (isCollapsing)
            {
                isCollapsing = false;
                expandCoroutine = StartCoroutine(ExpandPanel());
            }
        }
    }

    public void OnGazeExit()
    {
        if (!isActiveAndEnabled)
            return;

        isGazedAt = false;

        if (infoPanel.activeSelf && closeCoroutine == null)
        {
            closeCoroutine = StartCoroutine(ClosePanel());
        }
    }

    public void OpenPanel()
    {
        if (!isGazedAt || infoPanel.activeSelf)
            return;

        infoIcon.SetActive(false);
        infoPanel.SetActive(true);

        Canvas.ForceUpdateCanvases();
        UpdateTextCollider();
        infoPanel.transform.localScale = Vector3.zero;
        expandCoroutine = StartCoroutine(ExpandPanel());
    }

    private IEnumerator ExpandPanel()
    {
        Vector3 startScale = infoPanel.transform.localScale;
        float elapsed = 0f;

        while (elapsed < expandDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / expandDuration);

            infoPanel.transform.localScale =
                Vector3.Lerp(startScale, expandedScale, t);

            yield return null;
        }

        infoPanel.transform.localScale = expandedScale;
        expandCoroutine = null;
    }

    private void LateUpdate()
    {
        if (infoPanel.activeInHierarchy)
            UpdateTextCollider();
    }

    private void UpdateTextCollider()
    {
        Rect rect = textRect.rect;
        textCollider.center = new Vector3(rect.center.x, rect.center.y, textCollider.center.z);
        textCollider.size = new Vector3(rect.width, rect.height, textCollider.size.z);
    }

    private IEnumerator ClosePanel()
    {
        yield return new WaitForSeconds(closeDelay);

        if (isGazedAt)
        {
            closeCoroutine = null;
            yield break;
        }

        if (expandCoroutine != null)
        {
            StopCoroutine(expandCoroutine);
            expandCoroutine = null;
        }

        isCollapsing = true;
        Vector3 startScale = infoPanel.transform.localScale;
        float elapsed = 0f;
        while (elapsed < expandDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / expandDuration);
            infoPanel.transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
            yield return null;
        }

        isCollapsing = false;
        closeCoroutine = null;
        infoPanel.transform.localScale = expandedScale;
        infoPanel.SetActive(false);
        infoIcon.SetActive(true);
    }
}