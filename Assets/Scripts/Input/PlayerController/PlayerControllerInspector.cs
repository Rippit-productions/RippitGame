using System.Collections;
using System.Collections.Generic;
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

        // Action References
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


        // Input Map Fields
        root.Add(CreateInputMapField("Default Map", serializedObject.FindProperty("_DefaultActionMap")));
        root.Add(CreateInputMapField("Player Map", serializedObject.FindProperty("_PlayerActionMap")));
        root.Add(CreateInputMapField("UI", serializedObject.FindProperty("_UIActionMap")));

        return root;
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
