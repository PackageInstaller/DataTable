using System.Collections.Generic;
using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public class TDKeyCodeTable : TDBaseTable<TDKeyCodeTable, TDKeyCode, int>
{
	private static Dictionary<VString, TDKeyCode> keyCodeDict = new Dictionary<VString, TDKeyCode>();

	protected override string tableName => "keyCode";

	protected override string fingerprint => "5d02eed81de28cdb33fae4b70c677018";

	protected override void ClearExtend()
	{
		keyCodeDict.Clear();
	}

	public static TDKeyCode GetKeyCodeTD(string key)
	{
		if (keyCodeDict.Count == 0)
		{
			foreach (KeyValuePair<int, TDKeyCode> item in TDBaseTable<TDKeyCodeTable, TDKeyCode, int>.GetInstance())
			{
				VString keyCodeVStr = item.Value.keyCodeVStr;
				keyCodeDict.set_Item(keyCodeVStr, item.Value);
			}
		}
		keyCodeDict.TryGetValue(key.ToVString(), out var value);
		return value;
	}

	protected override TDKeyCode OnGenData(TDKeyCode data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(6)
		{
			{ "id", 0 },
			{ "keyCode", 1 },
			{ "note", 2 },
			{ "keyName", 3 },
			{ "shortKey", 4 },
			{ "canBeUsed", 5 }
		};
	}
}
