using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;


public class Menu : MonoBehaviour
{
    [SerializeField] protected bool TakeFocusOnStart = true;
    public GameObject DefaultObject => _DefaultObj;
    [SerializeField] protected GameObject _DefaultObj;
    // GameObject to go back to when back button is pressed.

    protected void Start()
    {
        if (TakeFocusOnStart)
        {
            EventSystem.current.SetSelectedGameObject(_DefaultObj);
        }
    }

    public Menu GetRoot()
    {
        var menus = GetComponentsInParent<Menu>();
        if (menus.Length == 0) return this;
        else
        {
            return menus.Last();
        }
    }

}
