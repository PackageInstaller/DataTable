using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableChallengeStartComponent : PlayableUnitUIComponent
{
	protected override EPlayableUIModule UIModule => EPlayableUIModule.ChallengeStart;

	public override bool removeWhenPlayableNodeDispose => true;

	public void ShowChallengeStart(int startType)
	{
		PlayableChallengeStartUIOptions playableChallengeStartUIOptions = ClassManager.Get<PlayableChallengeStartUIOptions>();
		playableChallengeStartUIOptions.startType = startType;
		UpdateModuleData(playableChallengeStartUIOptions);
	}
}
