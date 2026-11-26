using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCollectionToolTable : TDBaseTable<TDCollectionToolTable, TDCollectionTool, int>
{
	private Dictionary<int, List<TDCollectionTool>> m_toolsByType;

	protected override string tableName => "collection_tool";

	protected override string fingerprint => "7f803bb17a6cdba82a28d5e11d41fb6d";

	private void EnsureToolsByTypeIndex()
	{
		EnsureDataParsed();
		if (m_toolsByType != null)
		{
			return;
		}
		m_toolsByType = new Dictionary<int, List<TDCollectionTool>>();
		using TableEnumerator tableEnumerator = GetEnumerator();
		while (tableEnumerator.MoveNext())
		{
			TDCollectionTool value = tableEnumerator.Current.Value;
			if (value.id != 0)
			{
				if (!m_toolsByType.TryGetValue(value.type, out var value2))
				{
					value2 = new List<TDCollectionTool>();
					m_toolsByType.set_Item(value.type, value2);
				}
				value2.Add(value);
			}
		}
	}

	public int GetBestConfigIdForTypes(IList<int> types, int maxRarity)
	{
		if (types == null || types.Count == 0 || maxRarity <= 0)
		{
			return 0;
		}
		EnsureToolsByTypeIndex();
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < types.Count; i++)
		{
			int key = types.get_Item(i);
			if (!m_toolsByType.TryGetValue(key, out var value))
			{
				continue;
			}
			for (int j = 0; j < value.Count; j++)
			{
				TDCollectionTool tDCollectionTool = value.get_Item(j);
				if (tDCollectionTool.rarity <= maxRarity && (tDCollectionTool.rarity > num2 || (tDCollectionTool.rarity == num2 && tDCollectionTool.id > num)))
				{
					num2 = tDCollectionTool.rarity;
					num = tDCollectionTool.id;
				}
			}
		}
		return num;
	}

	protected override void ClearExtend()
	{
		m_toolsByType = null;
	}

	protected override TDCollectionTool OnGenData(TDCollectionTool data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(16)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "name", 2 },
			{ "weaponId", 3 },
			{ "rarity", 4 },
			{ "desc", 5 },
			{ "specialDesc", 6 },
			{ "icon", 7 },
			{ "damage", 8 },
			{ "dropRate", 9 },
			{ "endurance", 10 },
			{ "enduranceCost", 11 },
			{ "technologyExp", 12 },
			{ "tag", 13 },
			{ "way", 14 },
			{ "wayDesc", 15 }
		};
	}
}
