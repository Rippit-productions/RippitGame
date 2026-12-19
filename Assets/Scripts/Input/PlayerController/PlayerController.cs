using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UIElements.InputSystem;

public enum PlayerControllerMode
{
    Default,
    UI
}

[RequireComponent(typeof(InputSystemUIInputModule))]
[RequireComponent(typeof(MultiplayerEventSystem))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerController : MonoBehaviour
{
    public int PlayerIndex => _PlayerInputComponent.playerIndex;
    public PlayerInput InputComponent => _PlayerInputComponent;
    private PlayerInput _PlayerInputComponent;

    public InputSystemUIInputModule UIInput => _UIInput;
    private InputSystemUIInputModule _UIInput;
    public MultiplayerEventSystem EventSystem => _EventSystem;
    private MultiplayerEventSystem _EventSystem;

    [SerializeField] private string _DefaultActionMap;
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
    
    void Awake()
    {
        _UIInput = GetComponent<InputSystemUIInputModule>();
        _EventSystem = GetComponent<MultiplayerEventSystem>();

        _PlayerInputComponent = GetComponent<PlayerInput>();
        _PlayerInputComponent.notificationBehavior = PlayerNotifications.InvokeCSharpEvents;
        _PlayerInputComponent.notificationBehavior = PlayerNotifications.InvokeCSharpEvents;
    }

    public void EnableUIMode()
    {
        _PlayerInputComponent.actions.FindActionMap(_UIActionMap).Enable();
        _PlayerInputComponent.actions.FindActionMap(_DefaultActionMap).Disable();
    }

    public void EnableGameMode()
    {
        _PlayerInputComponent.actions.FindActionMap(_UIActionMap).Disable();
        _PlayerInputComponent.actions.FindActionMap(_DefaultActionMap).Enable();
    }

    public void SetUIFocus(GameObject target)
    {
        EventSystem.SetSelectedGameObject(target);
    }

    public void SetEnabled(bool value)
    {
        _PlayerInputComponent.enabled = value;
        this.enabled = value;
        _UIInput.enabled = value;
    }
}
