using Azur.Gameplay.UI;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableChallengeStartUIOptions : UIModuleOptions
{
	public int startType;

	public override void OnReset()
	{
		base.OnReset();
		startType = 0;
	}
}
