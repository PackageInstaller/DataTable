using Azur.Gameplay.CommonCounter;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableScoreboardComponent : PlayableUnitUIComponent
{
	protected override EPlayableUIModule UIModule => EPlayableUIModule.Scoreboard;

	public override bool removeWhenPlayableNodeDispose => true;

	public void InitScoreboard(int leftValue, int rightValue)
	{
		PlayableScoreboardUIOptions playableScoreboardUIOptions = ClassManager.Get<PlayableScoreboardUIOptions>();
		playableScoreboardUIOptions.initData = true;
		playableScoreboardUIOptions.visible = true;
		playableScoreboardUIOptions.leftValue = leftValue;
		playableScoreboardUIOptions.rightValue = rightValue;
		UpdateModuleData(playableScoreboardUIOptions);
	}

	public void UpdateLeftValue(int value)
	{
		PlayableScoreboardUIOptions playableScoreboardUIOptions = ClassManager.Get<PlayableScoreboardUIOptions>();
		playableScoreboardUIOptions.updateLeftOnly = true;
		playableScoreboardUIOptions.leftValue = value;
		UpdateModuleData(playableScoreboardUIOptions);
	}

	public void UpdateRightValue(int value)
	{
		PlayableScoreboardUIOptions playableScoreboardUIOptions = ClassManager.Get<PlayableScoreboardUIOptions>();
		playableScoreboardUIOptions.updateRightOnly = true;
		playableScoreboardUIOptions.rightValue = value;
		UpdateModuleData(playableScoreboardUIOptions);
	}

	public void SetVisible(bool visible)
	{
		PlayableScoreboardUIOptions playableScoreboardUIOptions = ClassManager.Get<PlayableScoreboardUIOptions>();
		playableScoreboardUIOptions.visible = visible;
		UpdateModuleData(playableScoreboardUIOptions);
	}
}
