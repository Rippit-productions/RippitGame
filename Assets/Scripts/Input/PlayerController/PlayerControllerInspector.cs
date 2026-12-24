using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;


[CustomEditor(typeof(PlayerController))]
public class PlayerControllerInspector : Editor
{
    public override UnityEngine.UIElements.VisualElement CreateInspectorGUI()
    {
        var root = new VisualElement();

        var DefaultModeField = new EnumField("Default Input Mode", PlayerController.InputMode.GameAndUI);
        DefaultModeField.BindProperty(serializedObject.FindProperty("_DefaultInputMode"));
        root.Add(DefaultModeField);

        root.Add(CreateHeader("Game Input "));
        // Game Input Actions
        PropertyField[] ActionFields =
        {
            new PropertyField(serializedObject.FindProperty("_MoveAction")),
            new PropertyField(serializedObject.FindProperty("_JumpAction")),
            new PropertyField(serializedObject.FindProperty("_TrickAction")),
            new PropertyField(serializedObject.FindProperty("_GrappleAction")),
            new PropertyField(serializedObject.FindProperty("_PauseAction"))
        };

        foreach (var actionField in ActionFields)
        {
            root.Add(actionField);
        }


        // Generic Inputs
        root.Add(CreateHeader("Generic Input"));
        root.Add(new PropertyField(serializedObject.FindProperty("_PauseAction")));


        root.Add(CreateHeader("InputMaps"));

        // Input Map Fields
        root.Add(CreateInputMapField("Game Input Map", serializedObject.FindProperty("_PlayerActionMap")));
        root.Add(CreateInputMapField("UI Input Map", serializedObject.FindProperty("_UIActionMap")));
        return root;
    }


    private Label CreateHeader(string text)
    {
        var header = new Label(text);
        header.style.unityFontStyleAndWeight = FontStyle.Bold;
        header.style.marginTop = 10;
        header.style.marginBottom = 5;
        return header;
    }
    // Create drop down for input action maps
    private DropdownField CreateInputMapField(string name, SerializedProperty property)
    {
        var field = new DropdownField(name);
        field.choices.AddRange(GetActionMapNames());
        field.BindProperty(property);
        return field;
    }

    private string[] GetActionMapNames()
    {
        List<string> MapNames = new List<string>();
        var gameObj = (PlayerController)serializedObject.targetObject;
        var PlayerInput = gameObj.GetComponent<PlayerInput>();
        if (PlayerInput.actions)
        {
            var maps = PlayerInput.actions.actionMaps.ToArray();
            foreach (var map in maps)
            {
                MapNames.Add(map.name);
            }
        } 
        return MapNames.ToArray();
    }
}
