using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDungeonMaterialTypeTable : TDBaseTable<TDDungeonMaterialTypeTable, TDDungeonMaterialType, int>
{
	private static Dictionary<int, List<int>> m_tagToType;

	protected override string tableName => "dungeon_material_type";

	protected override string fingerprint => "ab871285e370254172119e6cf8dae37e";

	private static void _TryInit()
	{
		if (m_tagToType != null)
		{
			return;
		}
		m_tagToType = new Dictionary<int, List<int>>();
		foreach (KeyValuePair<int, TDDungeonMaterialType> item in TDBaseTable<TDDungeonMaterialTypeTable, TDDungeonMaterialType, int>.GetInstance())
		{
			int tagId = item.Value.tagId;
			if (!m_tagToType.TryGetValue(tagId, out var value))
			{
				value = new List<int>();
				m_tagToType.Add(tagId, value);
			}
			value.Add(item.Key);
		}
		foreach (List<int> value2 in m_tagToType.Values)
		{
			value2.Sort((int a, int b) =>
			{
				TDDungeonMaterialType data = TDBaseTable<TDDungeonMaterialTypeTable, TDDungeonMaterialType, int>.GetData(a);
				TDDungeonMaterialType data2 = TDBaseTable<TDDungeonMaterialTypeTable, TDDungeonMaterialType, int>.GetData(b);
				return data.sortId - data2.sortId;
			});
		}
	}

	public static List<int> GetTypeListByTagId(int tagId)
	{
		_TryInit();
		if (!m_tagToType.TryGetValue(tagId, out var value))
		{
			return null;
		}
		return value;
	}

	protected override TDDungeonMaterialType OnGenData(TDDungeonMaterialType data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "tagId", 1 },
			{ "unlock", 2 },
			{ "showCondition", 3 },
			{ "sortId", 4 }
		};
	}
}
