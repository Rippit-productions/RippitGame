using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;


public class Menu : MonoBehaviour
{
    [SerializeField] protected bool TakeFocusOnStart = true;
    [SerializeField] private GameObject _DefaultObj;
    // GameObject to go back to when back button is pressed.

    private PlayerController _OwnerController;

    private CanvasSwitcher _CanvasSwitchers => GetComponentInChildren<CanvasSwitcher>();
    protected void Start()
    {
        if (TakeFocusOnStart)
        {
            EventSystem.current.SetSelectedGameObject(_DefaultObj);
        }
    }

    public Menu GetRootMenu()
    {
        var menus = GetComponentsInParent<Menu>();
        if (menus.Length == 0) return this;
        else
        {
            return menus.Last();
        }
    }

    public void TakeControllerFocus(PlayerController Controller)
    {
        Controller.SetUIFocus(this._DefaultObj);
        Controller.SetUIRoot(GetRootMenu().gameObject);
    }

    public void GiveFocusToMenu(Menu TargetMenu)
    {
        TargetMenu.TakeControllerFocus(this._OwnerController);
    }

}
