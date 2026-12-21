using CharacterSelect;
using RippitGameManager;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PlayerSpawn
{
    [Serializable]
    public struct SpawnPrefab {
        public Character CharacterName;
        public GameObject Prefab; 
    }
    public class PlayerSpawn : MonoBehaviour
    {
        public static PlayerSpawn Instance => FindFirstObjectByType<PlayerSpawn>();

        public bool SpawnOnStart = false;

        [SerializeField] private SpawnPrefab[] PrefabOptions;
        // Use this for initialization
        void Start()
        {
            if (SpawnOnStart)
            {
                SpawnPlayers();
            }
        }
        public GameObject GetPrefabForCharacter (CharacterSelect.Character character)
        {
            var selection = PrefabOptions.Where(p => p.CharacterName == character).FirstOrDefault().Prefab;
            if (selection == null) return PrefabOptions[0].Prefab;
            return selection;
        }

        public Skater[] SpawnPlayers()
        {
            List<Skater> spawnedObjects = new List<Skater>();
            if (GameManager.Instance.CharacterSelection.Count == 0)
            {
                var newPlayerObj = GameObject.Instantiate(PrefabOptions[0].Prefab);
                newPlayerObj.transform.position = transform.position;

                var Skater = newPlayerObj.GetComponent<Skater>();
                var playerIndex = Skater.PlayerIndex;
                spawnedObjects.Add(Skater);
            }
            else
            {
                foreach (KeyValuePair<int,PlayerCharacterSelection> selection in GameManager.Instance.CharacterSelection)
                {
                    GameObject toSpawn = GetPrefabForCharacter(selection.Value.Character);
                    InputDevice[] InputDevice = selection.Value.InputDevice;
                    InputDevice.Append(Mouse.current);

                    var playerIndex = selection.Key;
                    GameObject newPlayerObj = PlayerInput.Instantiate(toSpawn, playerIndex, null, -1, InputDevice).gameObject;
                    newPlayerObj.transform.position = transform.position;
                    spawnedObjects.Add(newPlayerObj.GetComponent<Skater>());
                }
            }
            return spawnedObjects.ToArray();
        }

    }
}