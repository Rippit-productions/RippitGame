using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using GameLevel;

[RequireComponent(typeof(Track))]
public class RaceGameMode : BaseGameMode
{
    public SceneReference CharacterSelectScene;
    public static new RaceGameMode Instance => FindFirstObjectByType<RaceGameMode>();
    public enum RaceState
    {
        Intro,
        CountDown,
        InProgress,
        Finished
    }

    private RaceState _State = RaceState.CountDown;
    public RaceState State => _State;

    public const string FMODParam_RaceEnd = "RaceEnd";

    [Header("Events")]
    public UnityEvent OnPlayerFinish = new UnityEvent();
    public UnityEvent OnRaceFinish = new UnityEvent();

    private float _timer;
    public float Timer => _timer;

    private Track _track;
    
    public class PlayerInfo
    {
        public Skater SkaterComponent;
        public int Lap;
        public int TargetCheckPoint;
        public float Completion;
        public bool Finished;
        public bool DNF;
        public float FinalTime;

        public string GetTimeString()
        {
            if (DNF) return "DNF";
            var timespan = System.TimeSpan.FromSeconds(FinalTime);
            var resultString = timespan.Duration().ToString(@"mm\:ss\.ff");

            return resultString; 
        }
    }

    List<PlayerInfo> _Players = new List<PlayerInfo>();

    private new void Awake()
    {
        base.Awake();
        this.SetPausable(false);
        Skater.OnSkaterSpawn += OnSkaterSpawn;
        Skater.OnSkateDestroy += OnSKaterDestroy;
        _track = GetComponent<Track>();

        var players = PlayerSpawn.PlayerSpawn.Instance.SpawnPlayers();
        // Set Pause Event
        players[0].PlayerController.Pause.started += (inputcontext) =>
        {
            if (!this.IsPaused)
                Pause();
            else UnPause();
            var DefaultUIObject = PauseMenu.Instance.DefaultObject;
            var controller = Skater.All[0].PlayerController;

            controller.SetUIFocus(DefaultUIObject);
            controller.SetUIRoot(PauseMenu.Instance.gameObject);
        };

        foreach (var player in players)
        {
            player.PlayerController.SetInputMode(PlayerController.InputMode.UI);
        }
    }


    // Update is called once per frame
    void Update()
    {
        
        if (IsPaused == false)
        {
            switch (_State)
            {
                case RaceState.InProgress:
                    _timer += Time.deltaTime;
                    UpdateLeaderboard();

                    if (IsRaceFinished())
                    {
                        Level.GetInstance().LevelMusic.SetAudioParam(FMODParam_RaceEnd, 1.0f);
                        this._State = RaceState.Finished;
                        this.OnRaceFinish.Invoke();
                    }
                    break;

                default:
                    break;
            }
        }
    }
    private new void OnDestroy()
    {
        base.OnDestroy();
        //Unbind Events 
        Skater.OnSkaterSpawn -= OnSkaterSpawn;
        Skater.OnSkateDestroy -= OnSKaterDestroy;
    }

    public void StartRace()
    {
        foreach (var player in Skater.All)
        {
            player.PlayerController.SetInputMode(PlayerController.InputMode.Game);
        }
        _State = RaceState.InProgress;
        this.SetPausable(true);
    }

    public string GetTimeString()
    {
        var timespan = System.TimeSpan.FromSeconds(_timer);
        var timerString = timespan.Duration().ToString(@"mm\:ss\.ff");
        return timerString;
    }

    private void AddPlayerToRace (Skater newPlayer)
    {
            _Players.Add(new PlayerInfo
            {
                SkaterComponent = newPlayer,
                Lap = 0,
                TargetCheckPoint = 0,
                Finished = false,
                DNF = false
            });
    }
    
    public bool IsRaceFinished()
    {
        if (_Players.Count == 0) return false;
        return !_Players.Where(p => p.Finished == false).Any();
    }

    private void UpdateLeaderboard()
    {
        for (int i = 0; i < _Players.Count; i++)
        {
            var playerPosition = _Players[i].SkaterComponent.transform.position;
            var checkPointIndex = _Players[i].TargetCheckPoint;
            
            var info = _Players[i];
            //Check if checkpoint reached
            if (_track.PointOverlapsCheckPoint(playerPosition, checkPointIndex))
            {
                info.SkaterComponent.RespawnPosition = _track.GetRespawnPosition(checkPointIndex);

                info.TargetCheckPoint += 1;
                if (info.TargetCheckPoint >= _track.CheckPoints.Length)
                {
                    info.Lap += 1;
                    info.TargetCheckPoint = 0;
                }
                if (info.Lap == _track.Laps)
                {
                    info.Finished = true;
                    info.FinalTime = _timer;
                }
                
            }
            
            
            // Calculate Progress Value
            float ProgressValue = info.Lap;

            float splineValue = _track.GetPointOnTrack(
                info.SkaterComponent.transform.position
                ).NPosition;

            float maxSplineValue = (float)info.TargetCheckPoint / (float)_track.CheckPointCount;
            if (splineValue > maxSplineValue) splineValue = maxSplineValue;

            ProgressValue += Mathf.Clamp( splineValue,0.0f,1.0f);
            info.Completion = ProgressValue / _track.Laps;
            _Players[i] = info;
        }

    }

    public PlayerInfo[] GetLeaderboard()
    {
        var finishedPlayers = this._Players.Where(p => p.Finished == true).OrderBy(p => p.FinalTime);
        var unfinishedPlayers = this._Players.Where(p => p.Finished == false)
            .OrderBy(playerInfo => playerInfo.Completion)
            .Reverse().ToArray();

        var leaderboard = new List<PlayerInfo>();
        leaderboard.AddRange(finishedPlayers);
        leaderboard.AddRange(unfinishedPlayers);
        return leaderboard.ToArray();
    }

    public PlayerInfo GetPlayerInfo(Skater target)
    {
        return _Players.Where(info => info.SkaterComponent == target).FirstOrDefault();
    }

    public void ToggleSkaterIdle(bool on)
    {
        foreach (var skater in Skater.All)
        {
            Debug.LogWarning("To add");
        }
    }

    /// <summary>
    /// Finish all players.
    /// Any places that haven't finished get DNF
    /// </summary>
    private void ForceFinish()
    {
        foreach (var info in this._Players)
        {
            if (info.Finished == false)
            {
                info.DNF = true;
                info.FinalTime = float.MaxValue;
                info.Finished = true;
            }
        }
    }
    
    private void OnSkaterSpawn(Skater newPlayer)
    {
        AddPlayerToRace(newPlayer);
    }

    private void OnSKaterDestroy(Skater skater)
    {
        for (int i = 0; i < _Players.Count; i++)
        {
            if (_Players[i].SkaterComponent == skater)
            {
                _Players.RemoveAt(i);
            }
        }
    }

#if UNITY_EDITOR 
    private void OnDrawGizmos()
    {
        foreach (var player in _Players) 
        {
            var playerPos = player.SkaterComponent.transform.position;
            var targetCheckPoint = _track.GetCheckPointPosition(player.TargetCheckPoint);

            var DirectionVector = (targetCheckPoint - playerPos).normalized;

            Gizmos.color = Color.green;
            Vector3 LineStart = playerPos + (Vector3)Vector2.up * 2.0f;
            Gizmos.DrawLine(LineStart, LineStart + DirectionVector );
        }
    }

    private int GuiID = Guid.NewGuid().GetHashCode();
    private Rect _GuiRect = new Rect(20, 500, 300, 50);

    private void OnGUI()
    {
        _GuiRect = GUILayout.Window(GuiID, _GuiRect, _DrawGUIWindow, $"Race GameMode  {this.gameObject.name}");
    }

    private void _DrawGUIWindow(int WindowID)
    {
        GUILayout.Label($"Time - {GetTimeString()}");
        GUILayout.Label($"Track Length : Laps {_track.Laps} | CheckPoints {_track.CheckPoints.Length} ");

        var leaderboard = GetLeaderboard();
        for (int i = 0; i < leaderboard.Length; i++) {

            var playerName = leaderboard[i].SkaterComponent.gameObject.name;
            var lapNum = leaderboard[i].Lap;
            var CheckPointNum = leaderboard[i].TargetCheckPoint;

            string PlayerString = $"{i + 1}. {playerName} | Lap {lapNum} | CheckPoint {CheckPointNum}|  {leaderboard[i].Completion}%";

            if (leaderboard[i].Finished)
            {
                PlayerString = $"{i + 1}.{playerName} | {leaderboard[i].GetTimeString()} ";
            }

            GUILayout.BeginHorizontal();
            GUILayout.Label(PlayerString);
            if (GUILayout.Button("Clone"))
            {
                if (Skater.All.Length >= RippitGameManager.GameManager.MaxPlayerCount) return;
                var toCopy = leaderboard[i].SkaterComponent.gameObject;
                var newPlayer = GameObject.Instantiate(toCopy.gameObject);
                newPlayer.transform.position = toCopy.transform.position;
            }
            if (GUILayout.Button("Delete"))
            {
                if (_Players.Count <= 1) return;
                var toDelete = leaderboard[i].SkaterComponent.gameObject;
                GameObject.Destroy(toDelete);
            }
            GUILayout.EndHorizontal();
        }

        if (GUILayout.Button("EndRace"))
        {
            this.ForceFinish();
        }

        GUI.DragWindow(new Rect(0, 0, float.MaxValue, float.MaxValue));
    }
#endif
}
