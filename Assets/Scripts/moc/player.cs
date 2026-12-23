using UnityEngine;
using SceneState;
using System;
using System.Collections;

//プレイヤークラス
//シーンの状態を受け取って自身を制御する
//ゴール時と死亡時に外部へ通知を送る
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Player : MonoBehaviour, IStageStateReceiver
{
    public event Action OnDied;         //死亡通知
    public event Action OnReachedGoal;  //ゴール通知
    private Rigidbody2D _rb = null;     //物理制御用コンポーネント
    private Animator _animator = null;  //プレイヤーのアニメーター
    private bool _hasTransformed;       //一番最初のみ変形アニメーションを再生するためのフラグ
    const float NORMAL_SPEED = 1.0f;    //アニメーション再生用
    const float STOP_SPEED = 0.0f;      //アニメーション停止用
    [SerializeField] private float _deathDelay = 1.0f; //障害物に当たってから死亡するまでの遅延時間

    //アニメーション再生用トリガー
    [SerializeField] private string _transformAnimTrigger;  //球体へ変形
    [SerializeField] private string _sorrowAnimTrigger;     //死亡時
    [SerializeField] private string _happyAnimTrigger;      //ゴール時

    //衝突対象識別用タグ名(これはマスターに持たせたほうがいいかも)
    [SerializeField] private string _goalObjectTag;         //ゴールオブジェクト識別用タグ
    [SerializeField] private string _obstacleObjectTag;     //障害物オブジェクト識別用タグ
    private void Awake()
    {
        //メンバ初期化
        OnDied = null;
        OnReachedGoal = null;
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _hasTransformed = false;
    }

    //シーンの状態を受け取り、自身の制御を行う
    public void Receive(StageState newState)
    {
        switch (newState)
        {
            case StageState.Initialize:
                _rb.simulated = false; //最初は物理制御を無効化

                //通知登録のチェック
                if(OnDied == null)
                {
                    Debug.LogWarning("死亡時通知の送り先が設定されていません");
                }
                if (OnReachedGoal == null)
                {
                    Debug.LogWarning("ゴール時通知の送り先が設定されていません");
                }

                break;

            case StageState.Playing:
                //一番最初のプレイ状態遷移時のみ、プレイヤーを変形させる
                if(!_hasTransformed)
                {
                    _animator.SetTrigger(_transformAnimTrigger);
                    _hasTransformed = true;
                }
                else
                {
                    SetMove(true); //プレイヤーの動作開始
                                   //初回時はアニメーションイベントで動作開始
                }
                break;

            case StageState.Menu:
                SetMove(false); //プレイヤーの動作停止
                break;

            case StageState.Tutorial:
                SetMove(false); //プレイヤーの動作停止
                break;
        }
    }

    //プレイヤーが転がる動作の停止/再生を切り替え
    private void SetMove(bool isResume)
    {
        //アニメーションの再生速度と物理挙動の有効/無効を切り替える
        _animator.speed = (isResume) ? NORMAL_SPEED : STOP_SPEED;
        _rb.simulated = isResume;
    }

    //衝突時、衝突対象がゴールなら喜び、障害物なら悲しむ
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag(_goalObjectTag))
        {
            //ゴールしたら停止して喜ぶ
            _rb.simulated = false;
            SetDirection(collision.transform.position);
            _animator.SetTrigger(_happyAnimTrigger);
        }
        else if(collision.gameObject.CompareTag(_obstacleObjectTag))
        {
            //障害物に当たったら死亡
            StartCoroutine(Die());
        }
    }

    //物理制御が完全に終わるまで数秒待ってから死亡処理を行う
    private IEnumerator Die()
    {
        //数秒待つ
        yield return new WaitForSeconds(_deathDelay);

        //死亡時通知
        OnDied?.Invoke();

        //物理制御を無効化し、死亡時アニメーションを再生
        _rb.simulated = false;
        _animator.SetTrigger(_sorrowAnimTrigger);
    }

    //変形アニメーション終了時
    public void OnFinishTransformAnim()
    {
        Debug.Log("Call: OnFinishTransformAnim");
        SetMove(true); //変形終了後に動作開始
    }

    //喜ぶアニメーション終了時
    public void OnFinishHapplyAnim()
    {
        OnReachedGoal?.Invoke(); //ゴール通知を送る
    }

    //プレイヤーの向きを変更
    //ゴール時にゴールの方向を向くため
    public void SetDirection(Vector2 target)
    {

    }
}
