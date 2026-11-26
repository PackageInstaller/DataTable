using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI.Util;

namespace Azur.Gameplay.Table;

public struct TDMallPayGoods
{
	public int rowOffset;

	public int goodsId => TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetInt(rowOffset, 0);

	public string item => TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString itemVStr => TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetVString(rowOffset, 1);

	public LangString goodsName => Singleton<TableMgr>.Instance.GetLangStr("mall_pay_goods", TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("mall_pay_goods", TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetVString(rowOffset, 3));

	public int autoOpen => TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetInt(rowOffset, 4);

	public int purchaseSdkID => TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetInt(rowOffset, 5);

	public int costPurchaseDiamondNum => TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetInt(rowOffset, 6);

	public int costDiamondOriginal => TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetInt(rowOffset, 7);

	public string commonCondition => TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString commonConditionVStr => TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetVString(rowOffset, 8);

	public List<int> unlockParam => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetVString(rowOffset, 9));

	public List<LangString> unlockDesc => Singleton<TableMgr>.Instance.GetListLangStr("mall_pay_goods", TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetVString(rowOffset, 10));

	public int specialPrice => TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetInt(rowOffset, 11);

	public List<string> specialTips => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetVString(rowOffset, 12));

	public int order => TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetInt(rowOffset, 13);

	public int refreshType => TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetInt(rowOffset, 14);

	public List<int> refreshTypeParam => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetVString(rowOffset, 15));

	public int timelimit => TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetInt(rowOffset, 16);

	public int wideType => TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetInt(rowOffset, 17);

	public int giftType => TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetInt(rowOffset, 18);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetVString(rowOffset, 19));

	public List<List<string>> illustrationPic => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetVString(rowOffset, 20));

	public string[] buyTipLPic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetVString(rowOffset, 21));

	public int rarity => TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetInt(rowOffset, 22);

	public int goodsNum => TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetInt(rowOffset, 23);

	public LangString limitTxt => Singleton<TableMgr>.Instance.GetLangStr("mall_pay_goods", TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetVString(rowOffset, 24));

	public int disappearType => TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetInt(rowOffset, 25);

	public string showCondition => TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetVString(rowOffset, 26).value;

	public VString showConditionVStr => TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetVString(rowOffset, 26);

	public int redDots => TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetInt(rowOffset, 27);

	public int clothingSceneId => TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetInt(rowOffset, 28);

	public List<int> giftTagIndex => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetVString(rowOffset, 29));

	public int mailId => TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetInt(rowOffset, 30);

	public string _note => TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetVString(rowOffset, 31).value;

	public VString _noteVStr => TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetVString(rowOffset, 31);

	public int originalPriceGoodsId => TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetInstance().GetInt(rowOffset, 32);

	public RewardData GetRewardDataByItemType(int itemType)
	{
		foreach (RewardData rewardData in RewardUtil.GetRewardDataList(item))
		{
			if (rewardData.itemType == itemType)
			{
				return rewardData;
			}
		}
		return default;
	}

	public List<RewardData> GetRewardDataListByItemType(int itemType)
	{
		List<RewardData> rewardDataList = RewardUtil.GetRewardDataList(item);
		List<RewardData> list = new List<RewardData>();
		foreach (RewardData item in rewardDataList)
		{
			if (item.itemType == itemType)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public static bool operator ==(TDMallPayGoods left, TDMallPayGoods right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDMallPayGoods left, TDMallPayGoods right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDMallPayGoods? left, TDMallPayGoods? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDMallPayGoods? left, TDMallPayGoods? right)
	{
		return !(left == right);
	}
}
