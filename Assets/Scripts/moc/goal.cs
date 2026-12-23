using SceneState;
using System;
using UnityEngine;

//ゴールクラス
//シーンの状態を受け取って自身を制御する
//悲しむのが終了したら外部へ通知を送る
[RequireComponent(typeof(Collider2D))]
public class Goal : MonoBehaviour, IStageStateReceiver
{
    public event Action OnFinishedSorrow;       //悲しみ終わった通知
    private Animator _animator = null;          //ゴールのアニメーター
    private bool _hasWaited;                    //一番最初のみ待機アニメーションをトリガーするためのフラグ
    const float NORMAL_SPEED = 1.0f;            //アニメーション再生用
    const float STOP_SPEED = 0.0f;              //アニメーション停止用
    
    //アニメーション再生用トリガー
    [SerializeField] private string _waitAnimTrigger;   //待機開始
    [SerializeField] private string _sorrowAnimTrigger; //悲しむ
    [SerializeField] private string _happyAnimTrigger;  //喜ぶ

    //衝突対象識別用タグ名(これはマスターに持たせたほうがいいかも)
    [SerializeField] private string _playerObjectTag;         //プレイヤーオブジェクト識別用タグ

    private void Awake()
    {
        //メンバ初期化
        OnFinishedSorrow = null;
        _animator = GetComponent<Animator>();
        _hasWaited = false;
    }

    //シーンの状態を受け取り、自身の制御を行う
    public void Receive(StageState newState)
    {
        switch (newState)
        {
            case StageState.Initialize:
                //通知のチェック
                if(OnFinishedSorrow == null)
                {
                    Debug.LogWarning("悲しみ終わった通知の送り先が設定されていません");
                }
                break;

            case StageState.Playing:
                if(!_hasWaited)
                {
                    //初回起動時のみ待機アニメーションを起動
                    _animator.SetTrigger(_waitAnimTrigger);
                    _hasWaited = true;
                }
                else
                {
                    //それ以降はアニメーション再生スピードで制御
                    SetResume(true);
                }
                    break;
            case StageState.Menu:
                SetResume(false);   //メニュー画面表示中は一時停止
                break;

            case StageState.Tutorial:
                SetResume(false);   //チュートリアル中は一時停止
                break;
            
            case StageState.GameOver:
                _animator.SetTrigger(_sorrowAnimTrigger);
                break;
        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //衝突したのがプレイヤーなら喜ぶ
        if(collision.gameObject.CompareTag(_playerObjectTag))
        {
            _animator.SetTrigger(_happyAnimTrigger);
        }
    }

    //アニメーションの再生切り替え
    private void SetResume(bool isResume)
    {
        _animator.speed = (isResume)? NORMAL_SPEED : STOP_SPEED;
    }

    //悲しむアニメーション終了時処理
    public void OnFinishedSorrowAnim()
    {
        OnFinishedSorrow?.Invoke();
    }

    //向き変更
    //ゲームオーバー時にプレイヤーの方向を向くため
    public void SetDirection(Vector2 target)
    {

    }
}
