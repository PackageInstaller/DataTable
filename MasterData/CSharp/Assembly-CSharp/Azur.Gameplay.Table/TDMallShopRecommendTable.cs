using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Table;

public class TDMallShopRecommendTable : TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>
{
	private static List<int> s_allShopRecommendIds;

	protected override string tableName => "mall_shop_recommend";

	protected override string fingerprint => "47c5430c54c948ab073215c304f321aa";

	protected override void ClearExtend()
	{
		s_allShopRecommendIds = null;
	}

	public static List<int> GetAllShopRecommendIds()
	{
		if (s_allShopRecommendIds != null)
		{
			return s_allShopRecommendIds;
		}
		TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetInstance().EnsureDataParsed();
		s_allShopRecommendIds = new List<int>();
		foreach (KeyValuePair<int, TDMallShopRecommend> item in TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetInstance())
		{
			s_allShopRecommendIds.Add(item.Value.id);
		}
		return s_allShopRecommendIds;
	}

	public static bool CheckStartEndTime(int recommendId)
	{
		return CheckStartEndTime(TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetData(recommendId, showErrorTips: false));
	}

	public static bool CheckStartEndTime(TDMallShopRecommend td)
	{
		if (td == null)
		{
			return false;
		}
		if (td.timelimit <= 0)
		{
			return true;
		}
		if (!AzurWorld.CommonTimeManager.TryGetStartTime(td.timelimit, out var startTime) || !AzurWorld.CommonTimeManager.TryGetEndTime(td.timelimit, out var endTime))
		{
			return false;
		}
		double nowServer = TimeUtility.NowServer;
		if (nowServer >= (double)startTime)
		{
			return nowServer <= (double)endTime;
		}
		return false;
	}

	protected override TDMallShopRecommend OnGenData(TDMallShopRecommend data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(18)
		{
			{ "id", 0 },
			{ "order", 1 },
			{ "name", 2 },
			{ "startTime", 3 },
			{ "endTime", 4 },
			{ "timelimit", 5 },
			{ "redDots", 6 },
			{ "type", 7 },
			{ "disappearType", 8 },
			{ "goodsParam", 9 },
			{ "param", 10 },
			{ "jumpParam", 11 },
			{ "timeShow", 12 },
			{ "modulePath", 13 },
			{ "pic", 14 },
			{ "specialTips", 15 },
			{ "icon", 16 },
			{ "introductionId", 17 }
		};
	}
}
