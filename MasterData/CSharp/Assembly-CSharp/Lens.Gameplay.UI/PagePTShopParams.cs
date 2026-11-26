using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PagePTShopParams : UIOptions
{
	public int actId;

	public bool isReddot;

	public override void OnReset()
	{
		actId = 0;
	}
}
