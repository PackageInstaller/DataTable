using System.Collections.Generic;
using Azur.Gameplay.Log;

namespace Azur.Gameplay.Table;

public class TDHomeBuildingTable : TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>
{
	private Dictionary<int, List<int>> m_groupBuildingsDict;

	private Dictionary<int, int> m_MaxLevelDic;

	protected override string tableName => "home_building";

	protected override string fingerprint => "aa1a859ec485cad63da3a6dc947918c6";

	protected override void ClearExtend()
	{
		if (m_groupBuildingsDict != null)
		{
			m_groupBuildingsDict.Clear();
			m_groupBuildingsDict = null;
		}
		if (m_MaxLevelDic != null)
		{
			m_MaxLevelDic.Clear();
			m_MaxLevelDic = null;
		}
	}

	public int OnGetMaxLevelByGroup(int group)
	{
		if (m_MaxLevelDic == null)
		{
			m_MaxLevelDic = new Dictionary<int, int>(20);
			using TableEnumerator tableEnumerator = GetEnumerator();
			while (tableEnumerator.MoveNext())
			{
				KeyValuePair<int, TDHomeBuilding> current = tableEnumerator.Current;
				int groupId = current.Value.groupId;
				int level = current.Value.level;
				if (m_MaxLevelDic.TryGetValue(groupId, out var value))
				{
					if (level > value)
					{
						m_MaxLevelDic.set_Item(groupId, level);
					}
				}
				else
				{
					m_MaxLevelDic.Add(groupId, level);
				}
			}
		}
		if (m_MaxLevelDic.TryGetValue(group, out var value2))
		{
			return value2;
		}
		MJLog.LogError("Home_building no find group {0}", group);
		return 0;
	}

	public static int OnGetMaxLevelById(int buildId)
	{
		TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(buildId);
		if (data == null)
		{
			return 0;
		}
		int groupId = data.groupId;
		return TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().OnGetMaxLevelByGroup(groupId);
	}

	public List<int> GetBuildingsByGroup(int groupId)
	{
		EnsureDataParsed();
		if (m_groupBuildingsDict == null)
		{
			m_groupBuildingsDict = new Dictionary<int, List<int>>(20);
			using TableEnumerator tableEnumerator = GetEnumerator();
			while (tableEnumerator.MoveNext())
			{
				KeyValuePair<int, TDHomeBuilding> current = tableEnumerator.Current;
				int groupId2 = current.Value.groupId;
				if (!m_groupBuildingsDict.TryGetValue(groupId2, out var value))
				{
					value = new List<int>();
					m_groupBuildingsDict.Add(groupId2, value);
				}
				value.Add(current.Value.id);
			}
		}
		if (!m_groupBuildingsDict.TryGetValue(groupId, out var value2))
		{
			MJLog.LogError("Home_building no find group {0}", groupId);
		}
		return value2;
	}

	protected override TDHomeBuilding OnGenData(TDHomeBuilding data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(33)
		{
			{ "id", 0 },
			{ "groupId", 1 },
			{ "objId", 2 },
			{ "upgradeObjId", 3 },
			{ "level", 4 },
			{ "name", 5 },
			{ "frameTexture", 6 },
			{ "buildingPixelIcon", 7 },
			{ "desc", 8 },
			{ "desc_2", 9 },
			{ "upgradeDesc", 10 },
			{ "upgradeCondition", 11 },
			{ "material", 12 },
			{ "time", 13 },
			{ "technologyExp", 14 },
			{ "nextLevel", 15 },
			{ "stackNum", 16 },
			{ "slotNumber", 17 },
			{ "trough", 18 },
			{ "isShowName", 19 },
			{ "dormCharacterNum", 20 },
			{ "dormPixelIconSmall", 21 },
			{ "dormPixelIconBig", 22 },
			{ "exp", 23 },
			{ "prosperity", 24 },
			{ "path", 25 },
			{ "param", 26 },
			{ "ouput", 27 },
			{ "elementalCurrencyLimitIncrease", 28 },
			{ "isPopout", 29 },
			{ "popoutSize", 30 },
			{ "dormAvatarPos", 31 },
			{ "openingSE", 32 }
		};
	}
}
