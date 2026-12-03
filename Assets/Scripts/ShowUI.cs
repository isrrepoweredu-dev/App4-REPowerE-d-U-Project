using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class ShowUI : MonoBehaviour
{
    public XRGrabInteractable grabInteractable;
    public GameObject uiPanel;

    private void OnEnable()
    {
        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectExited.AddListener(OnRelease);
    }

    private void OnDisable()
    {
        grabInteractable.selectEntered.RemoveListener(OnGrab);
        grabInteractable.selectExited.RemoveListener(OnRelease);
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        if (uiPanel != null)
            uiPanel.SetActive(true);
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        if (uiPanel != null)
            uiPanel.SetActive(false);
    }
}
