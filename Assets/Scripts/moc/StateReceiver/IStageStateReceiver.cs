using SceneState;

namespace SceneState
{
    public enum StageState
    {
        None,
        Initialize,
        Opening,
        Wait,
        Playing,
        Menu,
        Tutorial,
        Result,
        GameOver
    }
}

public interface IStageStateReceiver
{
    void Receive(StageState newState);
}
