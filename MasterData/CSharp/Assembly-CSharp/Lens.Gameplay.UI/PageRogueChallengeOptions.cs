using Azur.Gameplay.Rogue;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageRogueChallengeOptions : UIOptions
{
	public ERogueModeType type;

	public override void OnReset()
	{
		base.OnReset();
		type = ERogueModeType.None;
	}
}
