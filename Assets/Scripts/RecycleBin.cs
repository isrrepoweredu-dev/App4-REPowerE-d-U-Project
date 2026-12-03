using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class RecycleBin : MonoBehaviour
{
    public XRSocketInteractor socket;
    public GameObject badBatteryPrefab;

    private void OnEnable()
    {
        socket.selectEntered.AddListener(OnObjectInserted);
    }

    private void OnDisable()
    {
        socket.selectEntered.RemoveListener(OnObjectInserted);
    }

    private void OnObjectInserted(SelectEnterEventArgs args)
    {
        GameObject inserted = args.interactableObject.transform.gameObject;

        // Check if this object is your bad battery
        if (inserted.name.Contains(badBatteryPrefab.name))
        {
            Destroy(inserted);
        }
        else
        {
            // Optional: immediately eject the object so it doesn't stay in the bin
            socket.EndManualInteraction();
        }
    }
}
