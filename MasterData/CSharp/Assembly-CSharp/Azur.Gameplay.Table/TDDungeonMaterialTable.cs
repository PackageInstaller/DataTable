using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDungeonMaterialTable : TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>
{
	private Dictionary<int, int> m_dungeonIdToCfgId;

	private Dictionary<int, List<int>> m_diffToDungeonMaterialIds;

	private Dictionary<int, List<int>> m_typeIdToDungeonList;

	protected override string tableName => "dungeon_material";

	protected override string fingerprint => "fb33380472dd4d598ebbf15829842a47";

	protected override void ClearExtend()
	{
		m_dungeonIdToCfgId?.Clear();
		m_dungeonIdToCfgId = null;
		m_diffToDungeonMaterialIds?.Clear();
		m_diffToDungeonMaterialIds = null;
		m_typeIdToDungeonList?.Clear();
		m_typeIdToDungeonList = null;
	}

	private void _TryInit()
	{
		if (m_dungeonIdToCfgId != null)
		{
			return;
		}
		EnsureDataParsed();
		m_dungeonIdToCfgId = new Dictionary<int, int>();
		m_diffToDungeonMaterialIds = new Dictionary<int, List<int>>(5);
		m_typeIdToDungeonList = new Dictionary<int, List<int>>();
		foreach (KeyValuePair<int, TDDungeonMaterial> item in TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance())
		{
			TDDungeonMaterial value = item.Value;
			int key = item.Key;
			m_dungeonIdToCfgId.TryAdd(value.dungeonId, key);
			if (!m_diffToDungeonMaterialIds.TryGetValue(item.Value.diff, out var value2))
			{
				value2 = new List<int>();
				m_diffToDungeonMaterialIds.Add(item.Value.diff, value2);
			}
			value2.Add(key);
			if (!m_typeIdToDungeonList.TryGetValue(item.Value.type, out var value3))
			{
				value3 = new List<int>();
				m_typeIdToDungeonList.Add(item.Value.type, value3);
			}
			value3.Add(key);
		}
	}

	public static TDDungeonMaterial GetDataByDungeonId(int dungeonId)
	{
		TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance()._TryInit();
		return TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().m_dungeonIdToCfgId.GetValueOrDefault(dungeonId));
	}

	public static List<int> GetDungeonMaterialIdsByDiff(int diff)
	{
		TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance()._TryInit();
		return TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().m_diffToDungeonMaterialIds.GetValueOrDefault(diff, null);
	}

	public static List<int> GetDungeonMaterialIdsByType(int type)
	{
		TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance()._TryInit();
		return TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetInstance().m_typeIdToDungeonList.GetValueOrDefault(type, null);
	}

	protected override TDDungeonMaterial OnGenData(TDDungeonMaterial data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(24)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "type", 2 },
			{ "diff", 3 },
			{ "dungeonId", 4 },
			{ "showCondition", 5 },
			{ "unlock", 6 },
			{ "stamina", 7 },
			{ "challengeReward", 8 },
			{ "rewardShow", 9 },
			{ "starRewardShow1", 10 },
			{ "starRewardShow2", 11 },
			{ "starRewardShow3", 12 },
			{ "level", 13 },
			{ "pic", 14 },
			{ "iconPath", 15 },
			{ "icon", 16 },
			{ "bossIcon", 17 },
			{ "diffColor", 18 },
			{ "artName", 19 },
			{ "nameColor", 20 },
			{ "multBack", 21 },
			{ "multPic", 22 },
			{ "recruitPic", 23 }
		};
	}
}
