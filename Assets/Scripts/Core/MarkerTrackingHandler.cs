using UnityEngine;
using Vuforia;

public class MarkerTrackingHandler : MonoBehaviour
{
    ObserverBehaviour observer;

    void Start()
    {
        observer = GetComponent<ObserverBehaviour>();

        if (observer != null)
            observer.OnTargetStatusChanged += OnStatusChanged;
    }

    void OnDestroy()
    {
        if (observer != null)
            observer.OnTargetStatusChanged -= OnStatusChanged;
    }

    void OnStatusChanged(ObserverBehaviour behaviour, TargetStatus status)
    {
        bool tracked =
            status.Status == Status.TRACKED ||
            status.Status == Status.EXTENDED_TRACKED;

        if (tracked)
        {
            TrackingUIManager.Instance.MarkerFound();
        }
        else
        {
            TrackingUIManager.Instance.MarkerLost();
        }
    }
}