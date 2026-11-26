using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDStaminaChestDropTable : TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>
{
	private Dictionary<int, Dictionary<int, int>> m_TypeIdDict = new Dictionary<int, Dictionary<int, int>>();

	protected override string tableName => "stamina_chest_drop";

	protected override string fingerprint => "7a2cbeb5c006efd0dccb5d5e84b7a343";

	protected override void ClearExtend()
	{
		m_TypeIdDict.Clear();
	}

	public static int GetIdToType(int type, int key)
	{
		if (TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetInstance().m_TypeIdDict.TryGetValue(type, out var value) && value.TryGetValue(key, out var value2))
		{
			return value2;
		}
		foreach (KeyValuePair<int, TDStaminaChestDrop> item in TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetInstance())
		{
			List<int> worldFilter = item.Value.worldFilter;
			if (worldFilter.Count >= 2)
			{
				if (!TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetInstance().m_TypeIdDict.TryGetValue(worldFilter.get_Item(0), out var value3))
				{
					value3 = new Dictionary<int, int>();
					TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetInstance().m_TypeIdDict.Add(worldFilter.get_Item(0), value3);
				}
				if (!value3.TryGetValue(worldFilter.get_Item(1), out var _))
				{
					value3.set_Item(worldFilter.get_Item(1), item.Value.id);
				}
				if (worldFilter.get_Item(0) == type && worldFilter.get_Item(1) == key)
				{
					return item.Value.id;
				}
			}
		}
		return 0;
	}

	protected override TDStaminaChestDrop OnGenData(TDStaminaChestDrop data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(19)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "type", 2 },
			{ "need", 3 },
			{ "rewardChance", 4 },
			{ "multimes", 5 },
			{ "firstclear", 6 },
			{ "drop", 7 },
			{ "rewardDisplay", 8 },
			{ "dropUp", 9 },
			{ "rewardDisplayUp", 10 },
			{ "rewardChanceUp", 11 },
			{ "time", 12 },
			{ "upDuration", 13 },
			{ "worldFilter", 14 },
			{ "worldmapid", 15 },
			{ "worldmapcityid", 16 },
			{ "spawnerid", 17 },
			{ "blueprint", 18 }
		};
	}
}
