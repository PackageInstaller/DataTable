using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ShopRecommendTabEventArgs : BaseModuleEventArgs
{
	public int recommendId;

	public override void OnReset()
	{
		recommendId = 0;
	}
}
