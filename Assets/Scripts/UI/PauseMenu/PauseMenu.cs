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
        this.gameObject.SetActive(false);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CloseMenu()
    {
        this.gameObject.SetActive(false);
        OnMenuClose.Invoke();
    }
}
