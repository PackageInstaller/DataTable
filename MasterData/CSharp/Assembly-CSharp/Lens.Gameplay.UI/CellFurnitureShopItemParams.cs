using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellFurnitureShopItemParams : UIModuleOptions
{
	public int goodsId;

	public int itemId;

	public int quality;

	public int slotId;

	public int shopId;

	public bool isSoldOutMask;

	public int deadTime;

	public bool lockActive;

	public int stockNum;

	public int order;

	public bool isPurchase;

	public override void OnReset()
	{
		base.OnReset();
		goodsId = 0;
		itemId = 0;
		quality = 0;
		slotId = 0;
		shopId = 0;
		isSoldOutMask = false;
		deadTime = 0;
		lockActive = false;
		stockNum = 0;
		order = 0;
		isPurchase = false;
	}
}
