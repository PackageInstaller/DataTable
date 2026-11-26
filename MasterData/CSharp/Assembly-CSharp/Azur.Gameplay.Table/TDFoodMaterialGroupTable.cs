using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDFoodMaterialGroupTable : TDBaseTable<TDFoodMaterialGroupTable, TDFoodMaterialGroup, int>
{
	private Dictionary<int, Dictionary<int, int>> m_Group2ItemIds;

	protected override string tableName => "food_material_group";

	protected override string fingerprint => "b365d0f5f571e0a51119dbd4c0059796";

	protected override void ClearExtend()
	{
		m_Group2ItemIds = null;
	}

	public static Dictionary<int, int> GetGroupItemIds(int groupId)
	{
		TDBaseTable<TDFoodMaterialGroupTable, TDFoodMaterialGroup, int>.GetInstance().EnsureDataParsed();
		Dictionary<int, Dictionary<int, int>> group2ItemIds = TDBaseTable<TDFoodMaterialGroupTable, TDFoodMaterialGroup, int>.GetInstance().m_Group2ItemIds;
		if (group2ItemIds == null)
		{
			GetItemId(groupId, 0);
			group2ItemIds = TDBaseTable<TDFoodMaterialGroupTable, TDFoodMaterialGroup, int>.GetInstance().m_Group2ItemIds;
		}
		if (group2ItemIds != null && group2ItemIds.TryGetValue(groupId, out var value))
		{
			return value;
		}
		return null;
	}

	public static int GetItemId(int groupId, int rarity)
	{
		TDBaseTable<TDFoodMaterialGroupTable, TDFoodMaterialGroup, int>.GetInstance().EnsureDataParsed();
		Dictionary<int, Dictionary<int, int>> group2ItemIds = TDBaseTable<TDFoodMaterialGroupTable, TDFoodMaterialGroup, int>.GetInstance().m_Group2ItemIds;
		if (group2ItemIds == null)
		{
			TDBaseTable<TDFoodMaterialGroupTable, TDFoodMaterialGroup, int>.GetInstance().m_Group2ItemIds = new Dictionary<int, Dictionary<int, int>>(40);
			group2ItemIds = TDBaseTable<TDFoodMaterialGroupTable, TDFoodMaterialGroup, int>.GetInstance().m_Group2ItemIds;
			foreach (KeyValuePair<int, TDFoodMaterialGroup> item in TDBaseTable<TDFoodMaterialGroupTable, TDFoodMaterialGroup, int>.GetInstance())
			{
				int key = item.Key;
				TDFoodMaterialGroup value = item.Value;
				if (!group2ItemIds.TryGetValue(key, out var value2))
				{
					group2ItemIds.set_Item(key, new Dictionary<int, int>());
					value2 = group2ItemIds.get_Item(key);
				}
				foreach (KeyValuePair<int, int> includeItem in value.includeItems)
				{
					int key2 = includeItem.Key;
					int value3 = includeItem.Value;
					value2.set_Item(value3, key2);
				}
			}
		}
		if (group2ItemIds.TryGetValue(groupId, out var value4) && value4.TryGetValue(rarity, out var value5))
		{
			return value5;
		}
		return 0;
	}

	protected override TDFoodMaterialGroup OnGenData(TDFoodMaterialGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "includeItems", 1 }
		};
	}
}
