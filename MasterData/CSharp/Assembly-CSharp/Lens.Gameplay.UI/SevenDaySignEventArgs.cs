using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class SevenDaySignEventArgs : BaseModuleEventArgs
{
	public int Index;

	public bool isClickReward;

	public bool isCanReceiveReward;

	public int itemType;

	public int itemId;

	public override void OnReset()
	{
		Index = 0;
		isClickReward = false;
		isCanReceiveReward = false;
		itemType = 0;
		itemId = 0;
	}
}
