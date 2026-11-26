using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDropTable : TDBaseTable<TDDropTable, TDDrop, int>
{
	private Dictionary<int, List<int>> s_DropListDict;

	protected override string tableName => "drop";

	protected override string fingerprint => "98f83671e7710925a34d1adf35a57dcd";

	public static void TryGetDropList(int dropId, List<int> list)
	{
		TDBaseTable<TDDropTable, TDDrop, int>.GetInstance().TryInit();
		if (list == null)
		{
			return;
		}
		list.Clear();
		if (!TDBaseTable<TDDropTable, TDDrop, int>.GetInstance().s_DropListDict.TryGetValue(dropId, out var value))
		{
			return;
		}
		foreach (int item in value)
		{
			list.Add(item);
		}
	}

	private void TryInit()
	{
		if (s_DropListDict != null)
		{
			return;
		}
		EnsureDataParsed();
		s_DropListDict = new Dictionary<int, List<int>>();
		using TableEnumerator tableEnumerator = GetEnumerator();
		while (tableEnumerator.MoveNext())
		{
			TDDrop value = tableEnumerator.Current.Value;
			int dropId = value.dropId;
			if (!s_DropListDict.TryGetValue(dropId, out var value2))
			{
				value2 = new List<int>();
				s_DropListDict.Add(dropId, value2);
			}
			value2.Add(value.id);
		}
	}

	protected override void ClearExtend()
	{
		s_DropListDict = null;
	}

	protected override TDDrop OnGenData(TDDrop data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(14)
		{
			{ "id", 0 },
			{ "dropId", 1 },
			{ "dropGroupId", 2 },
			{ "tacticsGroup", 3 },
			{ "weight", 4 },
			{ "tacticsWeight", 5 },
			{ "type", 6 },
			{ "itemId", 7 },
			{ "minValue", 8 },
			{ "maxValue", 9 },
			{ "tacticsValue", 10 },
			{ "allowanceValue", 11 },
			{ "param", 12 },
			{ "splitNum", 13 }
		};
	}
}
