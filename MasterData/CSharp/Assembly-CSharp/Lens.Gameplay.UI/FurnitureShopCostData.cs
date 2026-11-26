using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class FurnitureShopCostData : UIModuleOptions
{
	public int costId;

	public int costNum;

	public DataConst.PurchaseType type;

	public override void OnReset()
	{
		base.OnReset();
		costId = 0;
		costNum = 0;
		type = DataConst.PurchaseType.money;
	}
}
