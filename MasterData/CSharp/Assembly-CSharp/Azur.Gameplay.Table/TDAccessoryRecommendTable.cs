using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Table;

public class TDAccessoryRecommendTable : TDBaseTable<TDAccessoryRecommendTable, TDAccessoryRecommend, int>
{
	protected override string tableName => "accessory_recommend";

	protected override string fingerprint => "5d691a343031cdc416a4df2657c1b62e";

	public static List<TDAccessoryRecommend> GetDataByHeroConfigId(int heroConfigId)
	{
		int intVal = TDGameTable.GetData("ACCESSORY_RECOMMEND_LV_HIDE").intVal;
		int num = AzurWorld.playerMgr.myPlayerData.baseInfoData.level - intVal;
		List<TDAccessoryRecommend> list = new List<TDAccessoryRecommend>();
		int num2 = int.MinValue;
		foreach (KeyValuePair<int, TDAccessoryRecommend> item in TDBaseTable<TDAccessoryRecommendTable, TDAccessoryRecommend, int>.GetInstance())
		{
			TDAccessoryRecommend value = item.Value;
			if (value.heroId == heroConfigId)
			{
				list.Add(value);
				if (value.id > num2)
				{
					num2 = value.id;
				}
			}
		}
		for (int num3 = list.Count - 1; num3 >= 0; num3--)
		{
			TDAccessoryRecommend tDAccessoryRecommend = list.get_Item(num3);
			if (tDAccessoryRecommend.id != num2 && tDAccessoryRecommend.lv <= num)
			{
				list.RemoveAt(num3);
			}
		}
		return list;
	}

	public static List<TDAccessoryRecommend> GetDatasByHeroId(int heroId)
	{
		List<TDAccessoryRecommend> list = new List<TDAccessoryRecommend>();
		foreach (KeyValuePair<int, TDAccessoryRecommend> item in TDBaseTable<TDAccessoryRecommendTable, TDAccessoryRecommend, int>.GetInstance())
		{
			TDAccessoryRecommend value = item.Value;
			if (value.heroId == heroId)
			{
				list.Add(value);
			}
		}
		return list;
	}

	protected override TDAccessoryRecommend OnGenData(TDAccessoryRecommend data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(10)
		{
			{ "id", 0 },
			{ "heroId", 1 },
			{ "caseId", 2 },
			{ "caseName", 3 },
			{ "lv", 4 },
			{ "recommend1", 5 },
			{ "recommend2", 6 },
			{ "recommend3", 7 },
			{ "recommend4", 8 },
			{ "recommend5", 9 }
		};
	}
}
