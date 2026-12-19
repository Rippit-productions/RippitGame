using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public class CanvasSwitcher : MonoBehaviour
{
    public int CurrentLayer => _CurrentLayer;
    private int _CurrentLayer;

    [SerializeField]public int DefaultIndex = 0;

    private void Awake()
    {
        SetActiveIndex(DefaultIndex);
        Refresh();
    }

    public void Refresh()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(i == _CurrentLayer);
        }
    }

    public void SetActiveIndex(int newIndex){
        if (transform.childCount == 0) return;
        else if (newIndex < 0 || newIndex >= transform.childCount) return;
        else if (_CurrentLayer != newIndex)
        {
            _CurrentLayer = newIndex;
            Refresh();
        }
    }

    /// <summary>
    /// Set Canvas layer to show target Child Object.
    /// </summary>
    public void SwitchToObject(GameObject targetObj)
    {
        if (targetObj == null) return;
        var targetTransform = targetObj.transform; 

        for (int i = 0; i < transform.childCount;i++)
        {
            var layerTransform = transform.GetChild(i).transform;
            if (layerTransform == targetTransform || targetTransform.IsChildOf(layerTransform))
            {
                SetActiveIndex(i);
                break;
            }
        }
    }

    public CanvasSwitcher[] GetParentSwitchers()
    {
        return this.GetComponentsInParent<CanvasSwitcher>().Where(s =>
            s.gameObject != this.gameObject
        ).ToArray();
    }

    public CanvasSwitcher[] GetChildSwitchers()
    {
        return this.GetComponentsInChildren<CanvasSwitcher>().Where(s =>
            s.gameObject != this.gameObject
        ).ToArray();
    }
}
