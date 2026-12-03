using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class BatterySocket : MonoBehaviour
{
    [System.Serializable]
    public class BatteryUIPair
    {
        public GameObject batteryPrefab;   // The battery prefab that should match
        public GameObject uiPanel;         // The UI panel to show when this battery is placed
    }

    public XRSocketInteractor socket;
    public BatteryUIPair[] batteryUIPairs;

    private IXRSelectInteractable currentObject;

    private void OnEnable()
    {
        socket.selectEntered.AddListener(OnObjectPlaced);
        socket.selectExited.AddListener(OnObjectRemoved);
    }

    private void OnDisable()
    {
        socket.selectEntered.RemoveListener(OnObjectPlaced);
        socket.selectExited.RemoveListener(OnObjectRemoved);
    }

    private void OnObjectPlaced(SelectEnterEventArgs args)
    {
        currentObject = args.interactableObject;

        // Hide all panels first
        HideAllPanels();

        // Check which battery was placed
        GameObject placed = currentObject.transform.gameObject;

        foreach (var pair in batteryUIPairs)
        {
            // Check if the object placed is the same prefab
            if (placed.name.Contains(pair.batteryPrefab.name))
            {
                pair.uiPanel.SetActive(true);
                break;
            }
        }
    }

    private void OnObjectRemoved(SelectExitEventArgs args)
    {
        currentObject = null;
        HideAllPanels();
    }

    private void HideAllPanels()
    {
        foreach (var pair in batteryUIPairs)
        {
            pair.uiPanel.SetActive(false);
        }
    }
}
