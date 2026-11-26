using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class FurnitureShopBuyTipOptions : UIModuleOptions
{
	public int shopId;

	public int goodsId;

	public bool isPurchase;

	public FurnitureShopCostData costData;

	public double deadTime;

	public override void OnReset()
	{
		base.OnReset();
		shopId = 0;
		goodsId = 0;
		isPurchase = false;
		costData = null;
		deadTime = 0.0;
	}
}
