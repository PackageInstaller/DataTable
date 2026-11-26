namespace Azur.Gameplay.WorldPlayable;

public interface IPlayableStageHandler
{
	void OnPlayableStageChanged(PlayableStage prevStage, PlayableStage nextStage);
}
