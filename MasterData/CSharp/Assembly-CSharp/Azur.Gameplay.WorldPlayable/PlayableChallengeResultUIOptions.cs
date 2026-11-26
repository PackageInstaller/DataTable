using Azur.Gameplay.UI;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableChallengeResultUIOptions : UIModuleOptions
{
	public bool result;

	public override void OnReset()
	{
		base.OnReset();
		result = true;
	}
}
