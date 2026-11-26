using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeExchangeItemTable : TDBaseTable<TDHomeExchangeItemTable, TDHomeExchangeItem, int>
{
	private Dictionary<int, SortedList<int, int>> _tagIdToIdList = new Dictionary<int, SortedList<int, int>>();

	private bool _cacheInited;

	protected override string tableName => "home_exchange_item";

	protected override string fingerprint => "c81ed03d17f9082c924d028148b3736c";

	private void InitCache()
	{
		if (_cacheInited)
		{
			return;
		}
		_cacheInited = true;
		using TableEnumerator tableEnumerator = GetEnumerator();
		while (tableEnumerator.MoveNext())
		{
			var (num2, tDHomeExchangeItem2) = tableEnumerator.Current;
			foreach (int item in tDHomeExchangeItem2.tag)
			{
				if (!_tagIdToIdList.TryGetValue(item, out var value))
				{
					value = new SortedList<int, int>();
					_tagIdToIdList.Add(item, value);
				}
				value.Add(num2, num2);
			}
		}
	}

	public static IList<int> GetItemIdsByTag(int tag)
	{
		TDHomeExchangeItemTable instance = TDBaseTable<TDHomeExchangeItemTable, TDHomeExchangeItem, int>.GetInstance();
		instance.InitCache();
		if (instance._tagIdToIdList.TryGetValue(tag, out var value))
		{
			return value.Values;
		}
		return null;
	}

	protected override void ClearExtend()
	{
		_cacheInited = false;
		_tagIdToIdList?.Clear();
	}

	protected override TDHomeExchangeItem OnGenData(TDHomeExchangeItem data, int rowOffset)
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
			{ "type", 2 },
			{ "price", 3 },
			{ "Tag", 4 },
			{ "sortord", 5 }
		};
	}
}
