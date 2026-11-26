using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI.Home;

namespace Azur.Gameplay.Table;

public class TDHomeBuildingBuffWorldTable : TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>
{
	private Dictionary<int, Dictionary<int, int>> m_BuildLeveDic;

	private Dictionary<int, int> m_maxLeveDic;

	protected override string tableName => "home_building_buff_world";

	protected override string fingerprint => "b7fb2d65c91b328648fc96332ceba22e";

	protected override void ClearExtend()
	{
	}

	public static TDHomeBuildingBuffWorld GetDataByGroupWithLevel(int buildGroupId, int level)
	{
		TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetInstance()._OnInitBuildGroupLevel();
		TDHomeBuildingBuffWorld result = default;
		int value = 0;
		if (TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetInstance().m_BuildLeveDic != null && TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetInstance().m_BuildLeveDic.TryGetValue(buildGroupId, out var value2))
		{
			value2.TryGetValue(level, out value);
		}
		if (value > 0)
		{
			return TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetData(value);
		}
		return result;
	}

	public static int GetDataBuildIdByCollectId(int collectId)
	{
		TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetInstance()._OnInitBuildGroupLevel();
		TDHomeCollectionWorld data = TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetData(collectId);
		if (data == null)
		{
			return 0;
		}
		return GetDataBuildIdByGroupWithLevel(data.groupId, 1);
	}

	public static int GetDataBuildIdByGroupWithLevel(int buildGroupId, int level)
	{
		TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetInstance()._OnInitBuildGroupLevel();
		int value = 0;
		if (TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetInstance().m_BuildLeveDic != null && TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetInstance().m_BuildLeveDic.TryGetValue(buildGroupId, out var value2))
		{
			value2.TryGetValue(level, out value);
		}
		return value;
	}

	public static bool GetIsMaxLevel(int buildGroupId, int level)
	{
		TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetInstance()._OnInitBuildGroupLevel();
		if (TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetInstance().m_maxLeveDic != null && TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetInstance().m_maxLeveDic.TryGetValue(buildGroupId, out var value) && level >= value)
		{
			return true;
		}
		return false;
	}

	private void _OnInitBuildGroupLevel()
	{
		if (m_BuildLeveDic != null && m_maxLeveDic != null)
		{
			return;
		}
		m_BuildLeveDic = new Dictionary<int, Dictionary<int, int>>(4);
		m_maxLeveDic = new Dictionary<int, int>(8);
		foreach (KeyValuePair<int, TDHomeBuildingBuffWorld> item in TDBaseTable<TDHomeBuildingBuffWorldTable, TDHomeBuildingBuffWorld, int>.GetInstance())
		{
			TDHomeBuildingBuffWorld value = item.Value;
			int id = value.id;
			int groupId = value.groupId;
			int level = value.level;
			if (!m_BuildLeveDic.ContainsKey(groupId))
			{
				m_BuildLeveDic.Add(groupId, new Dictionary<int, int>(4));
			}
			Dictionary<int, int> dictionary = m_BuildLeveDic.get_Item(groupId);
			if (!dictionary.ContainsKey(level))
			{
				dictionary.Add(level, id);
			}
			if (m_maxLeveDic.ContainsKey(groupId))
			{
				if (m_maxLeveDic.get_Item(groupId) < level)
				{
					m_maxLeveDic.set_Item(groupId, level);
				}
			}
			else
			{
				m_maxLeveDic.Add(groupId, level);
			}
		}
	}

	public static List<HomeBuildingBuffWorldItem> GetCurBuffList(TDHomeBuildingBuffWorld tpl)
	{
		List<HomeBuildingBuffWorldItem> result = new List<HomeBuildingBuffWorldItem>();
		GetCurBuffList(tpl, result);
		return result;
	}

	public static void GetCurBuffList(TDHomeBuildingBuffWorld tpl, List<HomeBuildingBuffWorldItem> result)
	{
		result.Clear();
		if (tpl.id == 0)
		{
			return;
		}
		List<int> buffId = tpl.buffId;
		List<List<int>> buffParams = tpl.buffParams;
		List<List<int>> buffCondition = tpl.buffCondition;
		List<LangString> upgradeDesc = tpl.upgradeDesc;
		if (buffId != null)
		{
			for (int i = 0; i < buffId.Count; i++)
			{
				result.Add(new HomeBuildingBuffWorldItem
				{
					buffId = buffId.get_Item(i),
					buffParam = ((i < buffParams?.Count) ? buffParams.get_Item(i) : null),
					buffCondition = ((i < buffCondition?.Count) ? buffCondition.get_Item(i) : null),
					desc = ((upgradeDesc != null && i < upgradeDesc.Count) ? upgradeDesc.get_Item(i).value : string.Empty)
				});
			}
		}
	}

	protected override TDHomeBuildingBuffWorld OnGenData(TDHomeBuildingBuffWorld data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(12)
		{
			{ "id", 0 },
			{ "level", 1 },
			{ "groupId", 2 },
			{ "name", 3 },
			{ "buffCondition", 4 },
			{ "buffConditionLogic", 5 },
			{ "buffParams", 6 },
			{ "buffId", 7 },
			{ "upgradeDesc", 8 },
			{ "upgradeCondition", 9 },
			{ "technologyExp", 10 },
			{ "material", 11 }
		};
	}
}
