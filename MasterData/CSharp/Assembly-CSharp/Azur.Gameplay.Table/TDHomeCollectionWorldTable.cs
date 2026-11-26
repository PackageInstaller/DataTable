using System.Collections.Generic;
using Azur.Gameplay.Log;

namespace Azur.Gameplay.Table;

public class TDHomeCollectionWorldTable : TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>
{
	private Dictionary<int, TDHomeCollectionWorld> m_GroupDic;

	private Dictionary<int, int> m_WorldId2BuldIds = new Dictionary<int, int>();

	protected override string tableName => "home_collection_world";

	protected override string fingerprint => "0fcdfe99c1d32e5f270ab157d0985c5a";

	protected override void ClearExtend()
	{
		m_WorldId2BuldIds.Clear();
	}

	protected override void CompleteRowAdd(TDHomeCollectionWorld tdData)
	{
		m_WorldId2BuldIds.set_Item(tdData.worldMapObjectUnfixed, tdData.id);
	}

	public static bool GetWorkingPointBuildId(int worldId, out int buildingId)
	{
		TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().EnsureDataParsed();
		return TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().m_WorldId2BuldIds.TryGetValue(worldId, out buildingId);
	}

	public static bool GetDataByWorldMapId(int worldMapId, out TDHomeCollectionWorld info)
	{
		TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().EnsureDataParsed();
		if (TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().m_WorldId2BuldIds.TryGetValue(worldMapId, out var value))
		{
			info = TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetData(value);
			return true;
		}
		info = default;
		return false;
	}

	public static TDHomeCollectionWorld OnGetConfigByGroup(int groupId)
	{
		if (TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().m_GroupDic == null)
		{
			TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().m_GroupDic = new Dictionary<int, TDHomeCollectionWorld>(40);
			TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().EnsureDataParsed();
			foreach (KeyValuePair<int, TDHomeCollectionWorld> item in TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance())
			{
				TDHomeCollectionWorld value = item.Value;
				if (TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().m_GroupDic.TryGetValue(value.groupId, out var _))
				{
					MJLog.LogError("TDHomeCollectionWorld Group配置重复， groupId:{0}", groupId);
				}
				else
				{
					TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().m_GroupDic.Add(value.groupId, value);
				}
			}
		}
		if (TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance().m_GroupDic.TryGetValue(groupId, out var value3))
		{
			return value3;
		}
		MJLog.LogError("TDHomeCollectionWorld no find this data, groupId:{0}", groupId);
		return default;
	}

	protected override TDHomeCollectionWorld OnGenData(TDHomeCollectionWorld data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(24)
		{
			{ "id", 0 },
			{ "domainId", 1 },
			{ "type", 2 },
			{ "name", 3 },
			{ "worldMapObjectUnfixed", 4 },
			{ "worldMapObjectFixed", 5 },
			{ "groupId", 6 },
			{ "sort", 7 },
			{ "pixelIcon", 8 },
			{ "idleIcon", 9 },
			{ "workingIcon", 10 },
			{ "cameraDistance", 11 },
			{ "cameraVerticalAngle", 12 },
			{ "cameraHorizontalAngle", 13 },
			{ "objectOffset", 14 },
			{ "collectionType", 15 },
			{ "localName", 16 },
			{ "controlbenchShow", 17 },
			{ "buildSound", 18 },
			{ "elementalaltarEffect", 19 },
			{ "effectPos", 20 },
			{ "worldMapId", 21 },
			{ "customBuildingCover", 22 },
			{ "areaID", 23 }
		};
	}
}
