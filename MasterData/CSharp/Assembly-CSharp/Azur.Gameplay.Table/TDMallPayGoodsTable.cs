using System.Collections.Generic;
using Lens.Gameplay.UI.Util;

namespace Azur.Gameplay.Table;

public class TDMallPayGoodsTable : TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>
{
	protected override string tableName => "mall_pay_goods";

	protected override string fingerprint => "c6cf6b730cee06618b321909ab5c5128";

	public static List<TDMallPayGoods> GetPayGoodsContainShopKiboSkinId()
	{
		List<TDMallPayGoods> list = new List<TDMallPayGoods>();
		foreach (KeyValuePair<int, TDMallPayGoods> item in TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance())
		{
			foreach (RewardData rewardData in RewardUtil.GetRewardDataList(item.Value.item))
			{
				if (rewardData.itemType == 37)
				{
					list.Add(item.Value);
				}
			}
		}
		return list;
	}

	public static TDMallPayGoods GetPayGoodsContainShopKiboSkinId(int skinId)
	{
		foreach (KeyValuePair<int, TDMallPayGoods> item in TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance())
		{
			foreach (RewardData rewardData in RewardUtil.GetRewardDataList(item.Value.item))
			{
				if (rewardData.itemType == 37 && rewardData.itemId == skinId)
				{
					return item.Value;
				}
			}
		}
		return default;
	}

	protected override TDMallPayGoods OnGenData(TDMallPayGoods data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(33)
		{
			{ "goodsId", 0 },
			{ "item", 1 },
			{ "goodsName", 2 },
			{ "desc", 3 },
			{ "autoOpen", 4 },
			{ "purchaseSdkID", 5 },
			{ "costPurchaseDiamondNum", 6 },
			{ "costDiamondOriginal", 7 },
			{ "commonCondition", 8 },
			{ "unlockParam", 9 },
			{ "unlockDesc", 10 },
			{ "specialPrice", 11 },
			{ "specialTips", 12 },
			{ "order", 13 },
			{ "refreshType", 14 },
			{ "refreshTypeParam", 15 },
			{ "timelimit", 16 },
			{ "wideType", 17 },
			{ "giftType", 18 },
			{ "icon", 19 },
			{ "illustrationPic", 20 },
			{ "BuyTipLPic", 21 },
			{ "rarity", 22 },
			{ "goodsNum", 23 },
			{ "limitTxt", 24 },
			{ "disappearType", 25 },
			{ "showCondition", 26 },
			{ "redDots", 27 },
			{ "clothingSceneId", 28 },
			{ "giftTagIndex", 29 },
			{ "mailId", 30 },
			{ "_note", 31 },
			{ "originalPriceGoodsId", 32 }
		};
	}
}
