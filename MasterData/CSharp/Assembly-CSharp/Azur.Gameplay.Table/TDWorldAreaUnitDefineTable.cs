using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldAreaUnitDefineTable : TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>
{
	private Dictionary<int, List<int>> m_AutoCreateAreaBySceneId;

	protected override string tableName => "world_area_unit_define";

	protected override string fingerprint => "0308f9ea373df6d578b50ac5b204d77f";

	protected override void ClearExtend()
	{
	}

	protected override void CompleteRowAdd(TDWorldAreaUnitDefine tdData)
	{
		if (tdData.GetAutoCreate() == 0 && tdData.isTemplate == 0)
		{
			int sceneId = tdData.GetSceneId();
			if (m_AutoCreateAreaBySceneId == null)
			{
				m_AutoCreateAreaBySceneId = new Dictionary<int, List<int>>();
			}
			if (!m_AutoCreateAreaBySceneId.TryGetValue(sceneId, out var value))
			{
				m_AutoCreateAreaBySceneId.set_Item(sceneId, value = new List<int>());
			}
			if (!value.Contains(tdData.id))
			{
				value.Add(tdData.id);
			}
		}
	}

	private void InitAutoCreateAreaCfg()
	{
		if (TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetInstance().m_AutoCreateAreaBySceneId != null)
		{
			return;
		}
		TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetInstance().m_AutoCreateAreaBySceneId = new Dictionary<int, List<int>>();
		Dictionary<int, List<int>> autoCreateAreaBySceneId = TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetInstance().m_AutoCreateAreaBySceneId;
		foreach (KeyValuePair<int, TDWorldAreaUnitDefine> item in TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetInstance())
		{
			TDWorldAreaUnitDefine value = item.Value;
			if (value.GetAutoCreate() == 0 && value.isTemplate == 0)
			{
				int sceneId = value.GetSceneId();
				if (!autoCreateAreaBySceneId.TryGetValue(sceneId, out var value2))
				{
					autoCreateAreaBySceneId.set_Item(sceneId, value2 = new List<int>());
				}
				if (!value2.Contains(value.id))
				{
					value2.Add(value.id);
				}
			}
		}
	}

	public static List<int> GetAllAreaUnitIdBySceneId(int sceneId)
	{
		TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetInstance().InitAutoCreateAreaCfg();
		TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetInstance().m_AutoCreateAreaBySceneId.TryGetValue(sceneId, out var value);
		return value;
	}

	protected override TDWorldAreaUnitDefine OnGenData(TDWorldAreaUnitDefine data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(13)
		{
			{ "id", 0 },
			{ "sceneId", 1 },
			{ "isTemplate", 2 },
			{ "useTemplateId", 3 },
			{ "gamePlayTagCondt", 4 },
			{ "autoCreate", 5 },
			{ "triggerActionId", 6 },
			{ "type", 7 },
			{ "height", 8 },
			{ "areaPos", 9 },
			{ "vertices", 10 },
			{ "checkPriority", 11 },
			{ "callbackPriority", 12 }
		};
	}
}
