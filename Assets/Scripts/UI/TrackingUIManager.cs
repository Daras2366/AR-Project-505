using UnityEngine;
using TMPro;

public class TrackingUIManager : MonoBehaviour
{
    public static TrackingUIManager Instance;

    public GameObject statusPanel;
    public TMP_Text statusText;

    private int trackedMarkers = 0;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        ShowWaiting();
    }

    public void MarkerFound()
    {
        trackedMarkers++;

        if (trackedMarkers > 0)
        {
            statusPanel.GetComponent<CanvasGroupFader>().FadeOut();
        }
    }

    public void MarkerLost()
    {
        trackedMarkers = Mathf.Max(0, trackedMarkers - 1);

        if (trackedMarkers == 0)
        {
            statusPanel.GetComponent<CanvasGroupFader>().FadeIn();
            statusText.text = "Marker Lost\n\nPoint the camera back at the marker.";
        }
    }

    public void ShowWaiting()
    {
        trackedMarkers = 0;
        statusPanel.GetComponent<CanvasGroupFader>().FadeIn();
        statusText.text = "Point your camera at a marker\nto begin the AR experience.";
    }
}