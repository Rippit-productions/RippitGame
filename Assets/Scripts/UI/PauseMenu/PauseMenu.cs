using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PauseMenu : MonoBehaviour
{
    public GameObject DefaultObject => _DefaultObject;
    [SerializeField] private GameObject _DefaultObject;

    public UnityEvent OnMenuClose = new UnityEvent();

    private void Awake()
    {
        var GameMode = BaseGameMode.Instance;
        GameMode.OnPause.AddListener(OpenMenu);
        GameMode.OnUnPause.AddListener(CloseMenu);
        this.gameObject.SetActive(false);
    }

    private void OpenMenu()
    {
        this.gameObject.SetActive(true);
    }

    public void CloseMenu()
    {
        this.gameObject.SetActive(false);
        OnMenuClose.Invoke();
    }
}
