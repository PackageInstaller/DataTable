using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageWeeklyBossAddCountParam : UIOptions
{
	public int itemId;

	public int itemType;

	public override void OnReset()
	{
		itemId = 0;
		itemType = 0;
	}
}
