using Lens.Gameplay.World.Tools;

namespace Lens.Gameplay.Modules.BigWorld;

public class CreateItemTransmitArgs : BaseTransmitArgs
{
	public BattleItemInfo itemInfo;

	public override void OnReset()
	{
		itemInfo = null;
		base.OnReset();
	}
}
