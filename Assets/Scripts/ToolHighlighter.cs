using UnityEngine;

public class ToolHighlighter : MonoBehaviour
{
    private Vector3 originalScale;

    [SerializeField]
    private float highlightScale = 1.15f;

    private Outline outline;

    void Awake()
    {
        originalScale = transform.localScale;

        outline = GetComponent<Outline>();

        if (outline != null)
            outline.enabled = false;
    }

    public void Highlight()
    {
        transform.localScale = originalScale * highlightScale;

        if (outline != null)
            outline.enabled = true;
    }

    public void RemoveHighlight()
    {
        transform.localScale = originalScale;

        if (outline != null)
            outline.enabled = false;
    }
}