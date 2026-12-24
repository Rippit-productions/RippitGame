using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

public class UILink : MonoBehaviour, ISubmitHandler
{
    [SerializeField] private GameObject TargetOnSubmit; 

    public void OnSubmit(BaseEventData eventData)
    {
        var eventSystem = eventData.currentInputModule.GetComponent<EventSystem>();
        eventSystem.SetSelectedGameObject(TargetOnSubmit);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
