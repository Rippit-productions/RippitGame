using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PauseMenu : Menu
{
    public static PauseMenu Instance => FindFirstObjectByType<PauseMenu>(FindObjectsInactive.Include);
    public UnityEvent OnMenuClose = new UnityEvent();

    private void Awake()
    {
        BaseGameMode.OnPause.AddListener(OpenMenu);
        BaseGameMode.OnUnPause.AddListener(CloseMenu);
        this.gameObject.SetActive(false);
    }

    private void OpenMenu()
    {
        this.gameObject.SetActive(true);
    }

    public void CloseMenu()
    {
        this.gameObject.SetActive(false);
        BaseGameMode.Instance.UnPause();
        OnMenuClose.Invoke();
    }
}
