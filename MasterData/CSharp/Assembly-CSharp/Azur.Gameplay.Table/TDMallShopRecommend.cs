using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDMallShopRecommend
{
	public int rowOffset;

	public int id => TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetInstance().GetInt(rowOffset, 0);

	public int order => TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("mall_shop_recommend", TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetInstance().GetVString(rowOffset, 2));

	public string startTime => TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString startTimeVStr => TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetInstance().GetVString(rowOffset, 3);

	public string endTime => TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString endTimeVStr => TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetInstance().GetVString(rowOffset, 4);

	public int timelimit => TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetInstance().GetInt(rowOffset, 5);

	public int redDots => TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetInstance().GetInt(rowOffset, 6);

	public int type => TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetInstance().GetInt(rowOffset, 7);

	public int disappearType => TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetInstance().GetInt(rowOffset, 8);

	public List<List<int>> goodsParam => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetInstance().GetVString(rowOffset, 9));

	public List<List<int>> param => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetInstance().GetVString(rowOffset, 10));

	public List<int> jumpParam => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetInstance().GetVString(rowOffset, 11));

	public int timeShow => TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetInstance().GetInt(rowOffset, 12);

	public string[] modulePath => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetInstance().GetVString(rowOffset, 13));

	public string[] pic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetInstance().GetVString(rowOffset, 14));

	public List<string> specialTips => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetInstance().GetVString(rowOffset, 15));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetInstance().GetVString(rowOffset, 16));

	public int introductionId => TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetInstance().GetInt(rowOffset, 17);

	public static bool operator ==(TDMallShopRecommend left, TDMallShopRecommend right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDMallShopRecommend left, TDMallShopRecommend right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDMallShopRecommend? left, TDMallShopRecommend? right)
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

	public static bool operator !=(TDMallShopRecommend? left, TDMallShopRecommend? right)
	{
		return !(left == right);
	}
}
