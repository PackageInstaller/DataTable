using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldMapEffectTable : TDBaseTable<TDWorldMapEffectTable, TDWorldMapEffect, int>
{
	private Dictionary<int, List<int>> m_WorldIdToList = new Dictionary<int, List<int>>();

	protected override string tableName => "world_map_effect";

	protected override string fingerprint => "2046f07d8696cc58aa6775d358a9626c";

	protected override void ClearExtend()
	{
		m_WorldIdToList.Clear();
	}

	public static List<TDWorldMapEffect> GetListDataByWorldId(int worldId)
	{
		TDBaseTable<TDWorldMapEffectTable, TDWorldMapEffect, int>.GetInstance().EnsureDataParsed();
		if (!TDBaseTable<TDWorldMapEffectTable, TDWorldMapEffect, int>.GetInstance().m_WorldIdToList.ContainsKey(worldId))
		{
			return null;
		}
		List<int> list = TDBaseTable<TDWorldMapEffectTable, TDWorldMapEffect, int>.GetInstance().m_WorldIdToList.get_Item(worldId);
		List<TDWorldMapEffect> list2 = new List<TDWorldMapEffect>();
		for (int i = 0; i < list.Count; i++)
		{
			TDWorldMapEffect data = TDBaseTable<TDWorldMapEffectTable, TDWorldMapEffect, int>.GetData(list.get_Item(i));
			if (data != null)
			{
				list2.Add(data);
			}
		}
		return list2;
	}

	protected override void CompleteRowAdd(TDWorldMapEffect tdData)
	{
		int worldId = tdData.worldId;
		if (!m_WorldIdToList.ContainsKey(worldId))
		{
			m_WorldIdToList.set_Item(worldId, new List<int>());
		}
		m_WorldIdToList.get_Item(worldId).Add(tdData.id);
	}

	protected override TDWorldMapEffect OnGenData(TDWorldMapEffect data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(8)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "position", 2 },
			{ "worldId", 3 },
			{ "openCondi", 4 },
			{ "closeCondi", 5 },
			{ "effect", 6 },
			{ "miniEffect", 7 }
		};
	}
}
