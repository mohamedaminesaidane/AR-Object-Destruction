using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HideBarOnStart : MonoBehaviour
{
    [SerializeField] private GameObject[] objectsToHide;

    void Start()
    {
        UIButtonHandler.OnUIStartButtonClicked += OnStartButtonClicked;
        UIButtonHandler.OnUIResetButtonClicked += OnResetButtonClicked;
    }

    private void OnResetButtonClicked()
    {
        SetObjectsActive(true);
    }

    private void OnStartButtonClicked()
    {
        SetObjectsActive(false);
    }

    private void SetObjectsActive(bool active)
    {
        foreach (GameObject obj in objectsToHide)
        {
            if (obj != null)
                obj.SetActive(active);
        }
    }
}
