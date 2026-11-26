using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;

namespace Azur.Gameplay.Table;

public class TDHomeBuildingCollectionTable : TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>
{
	private Dictionary<int, Dictionary<int, TDHomeBuildingCollection>> m_GroupDic;

	private Dictionary<int, int> m_GroupLevelDic;

	protected override string tableName => "home_building_collection";

	protected override string fingerprint => "35f7bcfa76883f5ad53615b093bf697b";

	protected override void ClearExtend()
	{
		m_GroupDic = null;
		m_GroupLevelDic = null;
	}

	public static TDHomeBuildingCollection OnGetConfigByGroupAndLevel(int groupId, int level)
	{
		if (TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().m_GroupDic == null)
		{
			TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().EnsureDataParsed();
			TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().m_GroupDic = new Dictionary<int, Dictionary<int, TDHomeBuildingCollection>>(40);
			foreach (KeyValuePair<int, TDHomeBuildingCollection> item in TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance())
			{
				TDHomeBuildingCollection value = item.Value;
				if (TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().m_GroupDic.TryGetValue(value.groupId, out var value2))
				{
					if (value2.ContainsKey(value.level))
					{
						MJLog.LogError("TDHomeBuildingCollection 等级配置重复， groupId:{0}, level:{1}", groupId, level);
					}
					else
					{
						value2.Add(value.level, value);
					}
				}
				else
				{
					value2 = new Dictionary<int, TDHomeBuildingCollection>(4) { { value.level, value } };
					TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().m_GroupDic.Add(value.groupId, value2);
				}
			}
		}
		if (TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().m_GroupDic.TryGetValue(groupId, out var value3) && value3.TryGetValue(level, out var value4))
		{
			return value4;
		}
		MJLog.LogError("TDHomeBuildingCollection no find this data, groupId:{0}, level:{1}", groupId, level);
		return default;
	}

	public static TDHomeBuildingCollection OnGetConfigByCollectBuildId(int collectId, int level)
	{
		TDHomeCollectionWorld data = TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetData(collectId);
		if (data == null)
		{
			MJLog.LogError("TDHomeCollectionWorldTable no find this data, collectId:{0}, level:{1}", collectId, level);
			return default;
		}
		return OnGetConfigByGroupAndLevel(data.groupId, level);
	}

	public static int OnGetMaxLevelByCollectGroupId(int groupId)
	{
		if (TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().m_GroupLevelDic == null)
		{
			TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().EnsureDataParsed();
			TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().m_GroupLevelDic = new Dictionary<int, int>(40);
			foreach (KeyValuePair<int, TDHomeBuildingCollection> item in TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance())
			{
				TDHomeBuildingCollection value = item.Value;
				if (TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().m_GroupLevelDic.TryGetValue(value.groupId, out var value2))
				{
					if (value2 < value.level)
					{
						TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().m_GroupLevelDic.set_Item(value.groupId, value.level);
					}
				}
				else
				{
					TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().m_GroupLevelDic.Add(value.groupId, value.level);
				}
			}
		}
		if (TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetInstance().m_GroupLevelDic.TryGetValue(groupId, out var value3))
		{
			return value3;
		}
		MJLog.LogError("TDHomeBuildingCollection no find this data, groupId:{0}", groupId);
		return 0;
	}

	public static List<int> GetShowAllProducts(int collectionId, int level = 1, bool includeExtra = true)
	{
		return new List<int>();
	}

	public static List<int> GetShowProducts(int collectionId, int level = 1)
	{
		return GetShowAllProducts(collectionId, level, includeExtra: false);
	}

	private static int GetDropShowKey(int productId)
	{
		TDProductsCollection data = TDBaseTable<TDProductsCollectionTable, TDProductsCollection, int>.GetData(productId);
		if (data.id == 0)
		{
			return 0;
		}
		string dropShow = data.dropShow;
		List<List<int>> retList = new List<List<int>>();
		dropShow.ToListList(ref retList);
		if (retList.Count > 0 && retList.get_Item(0).Count > 1)
		{
			return retList.get_Item(0).get_Item(1);
		}
		return 0;
	}

	public static float GetHomeLevelExpPerHourGains(int collectionId, int level = 1)
	{
		float result = 0f;
		TDHomeCollectionWorld data = TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetData(collectionId);
		if (data == null)
		{
			MJLog.LogError("TDHomeCollectionWorldTable no find this data, collectionId:{0}", collectionId);
			return result;
		}
		int groupId = data.groupId;
		int num = OnGetMaxLevelByCollectGroupId(groupId);
		for (int i = level; i <= num; i++)
		{
			_ = OnGetConfigByGroupAndLevel(groupId, i).id;
		}
		return result;
	}

	protected override TDHomeBuildingCollection OnGenData(TDHomeBuildingCollection data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(20)
		{
			{ "id", 0 },
			{ "level", 1 },
			{ "groupId", 2 },
			{ "petCapacity", 3 },
			{ "frameTexture", 4 },
			{ "buffParamsId", 5 },
			{ "pixelIcon", 6 },
			{ "miniIcon", 7 },
			{ "icon", 8 },
			{ "name", 9 },
			{ "upgradeDesc", 10 },
			{ "upgradeCondition", 11 },
			{ "technologyExp", 12 },
			{ "material", 13 },
			{ "type", 14 },
			{ "cameraDistance", 15 },
			{ "cameraVerticalAngle", 16 },
			{ "cameraHorizontalAngle", 17 },
			{ "objectOffset", 18 },
			{ "decoration", 19 }
		};
	}
}
