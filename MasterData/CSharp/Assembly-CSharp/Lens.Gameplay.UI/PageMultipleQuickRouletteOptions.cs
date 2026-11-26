using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageMultipleQuickRouletteOptions : UIOptions
{
	public ulong playerId;

	public bool isSwitchIn;

	public override void OnReset()
	{
		base.OnReset();
		playerId = 0uL;
		isSwitchIn = false;
	}
}
