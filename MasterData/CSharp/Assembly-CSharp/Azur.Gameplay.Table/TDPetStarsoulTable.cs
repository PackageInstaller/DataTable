using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public class TDPetStarsoulTable : TDBaseTable<TDPetStarsoulTable, TDPetStarsoul, int>
{
	public struct StarSoulRowData
	{
		public int stage;

		public int node;

		public Dictionary<int, int> attrSumParam;
	}

	private Dictionary<int, Dictionary<int, Dictionary<int, StarSoulRowData>>> m_Data;

	private bool m_CacheReady;

	protected override string tableName => "pet_starsoul";

	protected override string fingerprint => "0bb85fd4f932a55b3d1a26ca1cf776c5";

	private void InitCache()
	{
		if (m_CacheReady)
		{
			return;
		}
		EnsureDataParsed();
		m_Data = new Dictionary<int, Dictionary<int, Dictionary<int, StarSoulRowData>>>();
		foreach (KeyValuePair<int, TDPetStarsoul> item in TDBaseTable<TDPetStarsoulTable, TDPetStarsoul, int>.GetInstance())
		{
			TDPetStarsoul value = item.Value;
			if (value.rowOffset != 0)
			{
				int templateId = value.templateId;
				int num = value.group;
				int node = value.node;
				if (!m_Data.TryGetValue(templateId, out var value2))
				{
					value2 = new Dictionary<int, Dictionary<int, StarSoulRowData>>();
					m_Data.set_Item(templateId, value2);
				}
				if (!value2.TryGetValue(num, out var value3))
				{
					value3 = new Dictionary<int, StarSoulRowData>();
					value2.set_Item(num, value3);
				}
				Dictionary<int, int> attrSumParam = Singleton<TableMgr>.Instance.GetIntIntDict(value.attrSumParamVStr) ?? new Dictionary<int, int>(0);
				value3.set_Item(node, new StarSoulRowData
				{
					stage = num,
					node = node,
					attrSumParam = attrSumParam
				});
			}
		}
		m_CacheReady = true;
	}

	public StarSoulRowData GetTplByStageNode(int templateId, int stage, int node)
	{
		InitCache();
		if (m_Data.TryGetValue(templateId, out var value) && value.TryGetValue(stage, out var value2) && value2.TryGetValue(node, out var value3))
		{
			return value3;
		}
		return default;
	}

	public int GetMaxStage(int templateId)
	{
		InitCache();
		if (m_Data.TryGetValue(templateId, out var value))
		{
			return value.Count;
		}
		return 0;
	}

	public Dictionary<int, Dictionary<int, StarSoulRowData>> GetStageData(int templateId)
	{
		InitCache();
		if (m_Data.TryGetValue(templateId, out var value))
		{
			return value;
		}
		return null;
	}

	public int GetNodeCnt(int templateId, int stage)
	{
		InitCache();
		if (m_Data.TryGetValue(templateId, out var value) && value.TryGetValue(stage, out var value2))
		{
			return value2.Count;
		}
		return 0;
	}

	protected override void ClearExtend()
	{
		m_Data = null;
		m_CacheReady = false;
	}

	protected override TDPetStarsoul OnGenData(TDPetStarsoul data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(14)
		{
			{ "id", 0 },
			{ "templateId", 1 },
			{ "group", 2 },
			{ "node", 3 },
			{ "type", 4 },
			{ "unlocklevel", 5 },
			{ "item", 6 },
			{ "kiboItemNum", 7 },
			{ "attrParam", 8 },
			{ "attrSumParam", 9 },
			{ "skillParam", 10 },
			{ "skillSumParam", 11 },
			{ "itemReturn", 12 },
			{ "kiboItemReturn", 13 }
		};
	}
}
