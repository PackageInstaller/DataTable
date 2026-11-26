using System;
using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.Table;

public class TDUnicodeWhiteTable : TDBaseTable<TDUnicodeWhiteTable, TDUnicodeWhite, int>
{
	private Dictionary<int, List<Vector2Int>> unicodeWhite;

	protected override string tableName => "unicode_white";

	protected override string fingerprint => "967da05353dc185147729bf845d73a09";

	public bool IsUnicodeWhite(char ch, int level)
	{
		if (unicodeWhite == null)
		{
			TDBaseTable<TDUnicodeWhiteTable, TDUnicodeWhite, int>.GetInstance().EnsureDataParsed();
			unicodeWhite = new Dictionary<int, List<Vector2Int>>();
			foreach (KeyValuePair<int, TDUnicodeWhite> item2 in TDBaseTable<TDUnicodeWhiteTable, TDUnicodeWhite, int>.GetInstance())
			{
				TDUnicodeWhite value = item2.Value;
				if (!unicodeWhite.TryGetValue(value.isName, out var value2))
				{
					value2 = new List<Vector2Int>();
					unicodeWhite.Add(value.isName, value2);
				}
				Vector2Int item = new Vector2Int(Convert.ToInt32(value.unicode_start, 16), Convert.ToInt32(value.unicode_end, 16));
				value2.Add(item);
			}
		}
		if (unicodeWhite.TryGetValue(level, out var value3))
		{
			foreach (Vector2Int item3 in value3)
			{
				if (ch >= item3.x && ch <= item3.y)
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override void ClearExtend()
	{
		base.ClearExtend();
		unicodeWhite?.Clear();
		unicodeWhite = null;
	}

	protected override TDUnicodeWhite OnGenData(TDUnicodeWhite data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "Id", 0 },
			{ "isName", 1 },
			{ "unicode_start", 2 },
			{ "unicode_end", 3 }
		};
	}
}
