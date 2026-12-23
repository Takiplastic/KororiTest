
using UnityEngine;
using UnityEngine.UI;

public class pause : MonoBehaviour
{
    [SerializeField]
    private bool needHilightObj = false;
    [SerializeField]
    private CanvasGroup restartButton = null;
    [SerializeField]
    private CanvasGroup menuButton = null;

    private Player player_ = null;
    private Goal goal_ = null;

}
