using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;



public class BaseGameMode : MonoBehaviour
{
    public static BaseGameMode Instance => _Instance;
    private static BaseGameMode _Instance;
    
    [SerializeField] protected PauseMenu _PauseMenu;

    private bool _CanPause = true;
    private bool _IsPaused = false;
    public bool IsPaused {
        get { return _IsPaused; }
    }
    public UnityEvent OnPause = new UnityEvent();
    public UnityEvent OnUnPause = new UnityEvent();


    protected void Awake()
    {
        if (_Instance != null)
        {
            GameObject.Destroy(this.gameObject);
        }
        else
        {
            _Instance = this;
        }
        _PauseMenu.OnMenuClose.AddListener(UnPause);
    }

    protected void OnDestroy()
    {
        _PauseMenu.OnMenuClose.RemoveListener(UnPause);
    }

    public void SetPausable(bool value)
    {
        _CanPause = value;
    }
    
    public void Pause()
    {
        if (IsPaused || !_CanPause) return;
        Time.timeScale = 0.0f;
        _IsPaused = true;
        OnPause.Invoke();
        _PauseMenu.gameObject.SetActive(true);
    }

    public void UnPause()
    {
        if (!_IsPaused) return;
        Time.timeScale = 1.0f;
        _IsPaused = false;
        OnUnPause.Invoke();
    }
}
