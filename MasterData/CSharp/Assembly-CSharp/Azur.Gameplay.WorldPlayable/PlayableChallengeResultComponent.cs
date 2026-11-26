using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableChallengeResultComponent : PlayableUnitUIComponent
{
	protected override EPlayableUIModule UIModule => EPlayableUIModule.ChallengeResult;

	public override bool removeWhenPlayableNodeDispose => true;

	public void ShowChallengeResult(bool isSuccess)
	{
		PlayableChallengeResultUIOptions playableChallengeResultUIOptions = ClassManager.Get<PlayableChallengeResultUIOptions>();
		playableChallengeResultUIOptions.result = isSuccess;
		UpdateModuleData(playableChallengeResultUIOptions);
	}
}
