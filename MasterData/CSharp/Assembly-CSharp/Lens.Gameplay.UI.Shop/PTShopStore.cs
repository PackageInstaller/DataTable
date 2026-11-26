using System;
using Azur.Gameplay.Table;
using Protocal.Cs;

namespace Lens.Gameplay.UI.Shop;

public class PTShopStore : BaseStore
{
	public int GetGoodsStockNum(int shopId, int goodsId)
	{
		ShopStore store = StoreManager.GetStore<ShopStore>();
		TDGoods data = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(goodsId);
		string item = data.item;
		(bool, int) tuple = store.IsHaveNotGainSpecialItem(item);
		if (!tuple.Item1)
		{
			uint num = 0u;
			PlayerMallGoods singleGoodsInfoByParams = store.GetSingleGoodsInfoByParams(shopId, goodsId);
			if (singleGoodsInfoByParams != null)
			{
				num = singleGoodsInfoByParams.currPurchaseNum;
			}
			return Math.Max(0, (int)(data.goodsNum - num));
		}
		if (tuple.Item2 != 0)
		{
			return data.goodsNum;
		}
		return 0;
	}

	public int CompareSortGoods(int shopId, int goodsIdA, int goodsIdB)
	{
		ShopStore store = StoreManager.GetStore<ShopStore>();
		TDGoods data = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(goodsIdA);
		TDGoods data2 = TDBaseTable<TDGoodsTable, TDGoods, int>.GetData(goodsIdB);
		int shopItemStatus = store.GetShopItemStatus(shopId, goodsIdA);
		int shopItemStatus2 = store.GetShopItemStatus(shopId, goodsIdB);
		if (shopItemStatus != shopItemStatus2)
		{
			return shopItemStatus.CompareTo(shopItemStatus2);
		}
		int num = data.order.CompareTo(data2.order);
		if (num != 0)
		{
			return num;
		}
		return goodsIdA.CompareTo(goodsIdB);
	}

	public override void Initialize()
	{
	}

	public override void Clear()
	{
	}
}
