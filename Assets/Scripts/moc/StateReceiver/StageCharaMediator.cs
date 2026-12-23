using SceneState;
using System;
using UnityEngine;
using UnityEngine.Assertions;

//ステージ上のキャラクターを制御するクラス
//キャラクター：シーンの状態を受けて自身の状態を制御するオブジェクト
public class StageCharaMediator : MonoBehaviour, IStageStateReceiver
{
    public event Action OnPlayerReachedGoal;//プレイヤーゴール通知
    public event Action OnPlayerDied;       //プレイヤー死亡通知
    [SerializeField] Player _player = null; //プレイヤー(コロリ)
    [SerializeField] Goal _goal = null;     //ゴール(姫)

    private void Awake()
    {
        OnPlayerReachedGoal = null;
        OnPlayerDied = null;
        Assert.IsNotNull(_player);
        Assert.IsNotNull(_goal);
    }

    private void Start()
    {
        OnPlayerReachedGoal += () => { Debug.Log("プレイヤーがゴールに到達しました"); };
        OnPlayerDied += () => { Debug.Log("プレイヤーが死亡しました"); };
        Receive(StageState.Initialize);
    }

    public void Test(string state)
    {
        switch (state)
        {
            case "Initialize":
                Receive(StageState.Initialize);
                break;
            case "Opening":
                Receive(StageState.Opening);
                break;
            case "Wait":
                Receive(StageState.Wait);
                break;
            case "Playing":
                Receive(StageState.Playing);
                break;
            case "Menu":
                Receive(StageState.Menu);
                break;
            case "GameClear":
                Receive(StageState.Result);
                break;
            case "GameOver":
                Receive(StageState.GameOver);
                break;
        }

    }

    public void Receive(StageState newState)
    {
        switch (newState)
        {
            case StageState.Initialize:
                //プレイヤー及びゴールに対して通知設定
                _player.OnReachedGoal += OnPlayerReachedGoal; //プレイヤーが死亡したら外部に死亡通知を送る
                _player.OnDied += () =>
                {
                    _goal.SetDirection(_player.transform.position); //ゴールがプレイヤーのほうを向くよう調整
                    _goal.Receive(StageState.GameOver);             //シーン全体の状態が変わる前にゴールの状態を先に変える
                                                                    //ゴールのアニメーションが終わってから、シーンを終了するため
                };
                _goal.OnFinishedSorrow += OnPlayerDied;     //ゴールが一定時間悲しんでから、
                                                            //プレイヤーの死亡をマネージャーに通知
                break;
        }

        //プレイヤーとゴールにシーンの状態を通知
        _player.Receive(newState);
        _goal.Receive(newState);
    }
}
