using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCommonItemChangeTable : TDBaseTable<TDCommonItemChangeTable, TDCommonItemChange, int>
{
	private static bool m_InitData;

	private static Dictionary<int, List<TDCommonItemChange>> m_changeItemIdKeyDict = new Dictionary<int, List<TDCommonItemChange>>();

	protected override string tableName => "common_item_change";

	protected override string fingerprint => "7aa41d8e908546a2fcddc8e17e39f019";

	protected override void ClearExtend()
	{
		base.ClearExtend();
		m_changeItemIdKeyDict.Clear();
		m_InitData = false;
	}

	public static List<TDCommonItemChange> GetOriginItemByChange(int change)
	{
		TryInit();
		return m_changeItemIdKeyDict.GetValueOrDefault(change);
	}

	public static void TryInit()
	{
		if (m_InitData)
		{
			return;
		}
		m_changeItemIdKeyDict.Clear();
		m_InitData = true;
		foreach (KeyValuePair<int, TDCommonItemChange> item in TDBaseTable<TDCommonItemChangeTable, TDCommonItemChange, int>.GetInstance())
		{
			string[] array = item.Value.change.Split("#");
			if (array.Length > 1)
			{
				int key = int.Parse(array[1]);
				if (!m_changeItemIdKeyDict.TryGetValue(key, out var value))
				{
					value = new List<TDCommonItemChange>();
					m_changeItemIdKeyDict.Add(key, value);
				}
				value.Add(item.Value);
			}
		}
	}

	protected override TDCommonItemChange OnGenData(TDCommonItemChange data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "itemId", 1 },
			{ "itemType", 2 },
			{ "itemNum", 3 },
			{ "change", 4 },
			{ "title", 5 }
		};
	}
}
