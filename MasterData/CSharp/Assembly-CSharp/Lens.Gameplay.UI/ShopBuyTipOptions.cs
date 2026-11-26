using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework;

namespace Lens.Gameplay.UI;

public class ShopBuyTipOptions : UIOptions
{
	public int goodsId = -1;

	public int slotId = -1;

	public int curShopId = -1;

	public bool isPurchase;

	public bool isNoneMallGoods;

	public bool soldOutMask;

	public bool lockActive;

	public int stockNum = -1;

	public double deadTime = -1.0;

	public double resetTime = -1.0;

	public List<int> resBarItemTplIdList;

	public bool payByCash = true;

	public bool hideMask;

	public bool isNumSlider;

	public ShopBuyTipOptions Init(int goodsId, int slotId, int curShopId, bool isPurchase = false, bool isNoneMallGoods = false, bool soldOutMask = false, bool lockActive = false, int stockNum = 1, double deadTime = 0.0, double resetTime = 0.0, List<int> resBarItemTplIdList = null, bool payByCash = true, bool isNumSlider = false)
	{
		this.goodsId = goodsId;
		this.slotId = slotId;
		this.curShopId = curShopId;
		this.isPurchase = isPurchase;
		this.isNoneMallGoods = isNoneMallGoods;
		this.soldOutMask = soldOutMask;
		this.lockActive = lockActive;
		this.stockNum = stockNum;
		this.deadTime = deadTime;
		this.resetTime = resetTime;
		this.resBarItemTplIdList = resBarItemTplIdList;
		this.payByCash = payByCash;
		this.isNumSlider = isNumSlider;
		return this;
	}

	public override void OnReset()
	{
		base.OnReset();
		goodsId = -1;
		slotId = -1;
		curShopId = -1;
		isPurchase = false;
		isNoneMallGoods = false;
		soldOutMask = false;
		lockActive = false;
		stockNum = -1;
		deadTime = -1.0;
		resetTime = -1.0;
		resBarItemTplIdList = new List<int>();
		isNumSlider = false;
	}

	public static ShopBuyTipOptions Get()
	{
		return ClassManager.Get<ShopBuyTipOptions>();
	}
}
