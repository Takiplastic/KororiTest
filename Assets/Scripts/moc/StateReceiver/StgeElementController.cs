using SceneState;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Assertions;

//ステージ上に存在するオブジェクトのうち、プレイヤーの挙動と関連するものを制御するクラス
//管理する対象はメニュー画面やチュートリアル画面で停止する必要があるものに限定
public class StgeElementController : MonoBehaviour, IStageStateReceiver
{
    [SerializeField] BoltController _boltController = null; //ねじ管理クラス
    [SerializeField] GimmickBase[] _gimmicks = null;        //ギミック配列
    [SerializeField] GameObject[] _obstacles = null;        //障害物オブジェクト(プレイヤーが当たると死亡する)

    private string _obstacleTag = "Obstacle";   //障害物オブジェクト用タグ

    private void Awake()
    {
        Assert.IsNotNull(_boltController);
    }

    public void Receive(StageState newState)
    {
        switch (newState)
        {
            case StageState.Initialize:
                _boltController.Initialize();   //ねじ管理クラスを初期化
                //衝突物が衝突用タグを持っているかチェック
                foreach(GameObject obj in _obstacles)
                {
                    if(!obj.CompareTag(_obstacleTag))
                    {
                        Debug.LogError("障害物用タグを持っていません: " + obj.gameObject.name);
                    }
                }
                break;

            case StageState.Playing:
                //各オブジェクトのアニメーションを再開
                _boltController.Resume(true);
                foreach(GimmickBase gimmick in _gimmicks)
                {
                    gimmick.Resume(true);
                }
                foreach(GameObject obj in _obstacles)
                {
                    (obj as IElement).Resume(true);
                }
                break;
            case StageState.Tutorial:
                //各オブジェクトのアニメーションを停止
                _boltController.Resume(false);
                foreach (GimmickBase gimmick in _gimmicks)
                {
                    gimmick.Resume(false);
                }
                foreach (GameObject obj in _obstacles)
                {
                    (obj as IElement).Resume(false);
                }
                break;
            case StageState.Menu:
                //各オブジェクトのアニメーションを停止
                _boltController.Resume(false);
                foreach (GimmickBase gimmick in _gimmicks)
                {
                    gimmick.Resume(false);
                }
                foreach (GameObject obj in _obstacles)
                {
                    (obj as IElement).Resume(false);
                }
                break;
        }
    }
}
