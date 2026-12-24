using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UIElements.InputSystem;

[RequireComponent(typeof(InputSystemUIInputModule))]
[RequireComponent(typeof(MultiplayerEventSystem))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerController : MonoBehaviour
{
    public enum InputMode
    {
        Game,
        UI,
        GameAndUI
    }

    public int PlayerIndex => _PlayerInputComponent.playerIndex;
    public PlayerInput InputComponent => _PlayerInputComponent;
    private PlayerInput _PlayerInputComponent;

    public InputSystemUIInputModule UIInput => _UIInput;
    private InputSystemUIInputModule _UIInput;
    public MultiplayerEventSystem EventSystem => _EventSystem;
    private MultiplayerEventSystem _EventSystem;


    [SerializeField] private InputMode _DefaultInputMode = InputMode.Game;
    public InputMode CurrentInputMode => _InputMode;
    private InputMode _InputMode;

    [SerializeField] private string _PlayerActionMap;
    [SerializeField] private string _UIActionMap;

    private float _NoMoveInputTime = 0.0f;
    [SerializeField] private InputActionReference _MoveAction;
    [SerializeField] private InputActionReference _JumpAction;
    [SerializeField] private InputActionReference _TrickAction;
    [SerializeField] private InputActionReference _GrappleAction;

    [SerializeField] private InputActionReference _PauseAction;

    public InputAction Pause => _PlayerInputComponent.actions.FindAction(_PauseAction.name);
    public Vector2 Move => _PlayerInputComponent.actions.FindAction(_MoveAction.name).ReadValue<Vector2>();
    public float NoMoveInput => _NoMoveInputTime;
    public InputAction Jump => _PlayerInputComponent.actions.FindAction(_JumpAction.name);
    public InputAction Grapple => _PlayerInputComponent.actions.FindAction(_GrappleAction.name);

    private void Update()
    {
        if (Move.magnitude <= 0.1f)
        {
            _NoMoveInputTime += Time.deltaTime;
        }
        else
        {
            _NoMoveInputTime = 0.0f;
        }

    }

    void Start()
    {
        SetInputMode(this._DefaultInputMode);
    }

    void Awake()
    {
        _UIInput = GetComponent<InputSystemUIInputModule>();
        _EventSystem = GetComponent<MultiplayerEventSystem>();

        _PlayerInputComponent = GetComponent<PlayerInput>();
        _PlayerInputComponent.notificationBehavior = PlayerNotifications.InvokeCSharpEvents;
        _PlayerInputComponent.notificationBehavior = PlayerNotifications.InvokeCSharpEvents;
    }

    public void SetInputMode(InputMode mode)
    {

        _PlayerInputComponent.actions.FindAction(this._PauseAction.name).Enable();
        _PlayerInputComponent.actions.FindActionMap(this._UIActionMap).Enable();

        switch (mode){
            case InputMode.Game:
                _PlayerInputComponent.actions.FindActionMap(this._PlayerActionMap).Enable();
                break;
            case InputMode.UI:
                _PlayerInputComponent.actions.FindActionMap(this._PlayerActionMap).Disable();
                break;
            default:
                break;
            
        }
    }

    public void SetUIFocus(GameObject target)
    {
        EventSystem.SetSelectedGameObject(target);
    }

    public void SetUIRoot(GameObject target)
    {
        EventSystem.playerRoot = target;
    }
}
