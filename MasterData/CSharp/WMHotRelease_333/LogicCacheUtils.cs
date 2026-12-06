using System.Collections.Generic;

public static class LogicCacheUtils
{
	private static Dictionary<string, IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>>> _indexTablesByIdInt = new Dictionary<string, IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>>>();

	private static Dictionary<string, IReadOnlyDictionary<int, Dictionary<int, IReadOnlyDictionary<string, string>>>> _indexTablesByIdsInt = new Dictionary<string, IReadOnlyDictionary<int, Dictionary<int, IReadOnlyDictionary<string, string>>>>();

	private static Dictionary<string, IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>>> _indexTablesByIdString = new Dictionary<string, IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>>>();

	private static Dictionary<string, IReadOnlyDictionary<string, Dictionary<string, IReadOnlyDictionary<string, string>>>> _indexTablesByIdsString = new Dictionary<string, IReadOnlyDictionary<string, Dictionary<string, IReadOnlyDictionary<string, string>>>>();

	private static Dictionary<string, IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>>> _indexTablesByIdStringConcat = new Dictionary<string, IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>>>();

	private static Dictionary<string, Dictionary<string, List<IReadOnlyDictionary<string, string>>>> _indexToArrayByIdStringConcat = new Dictionary<string, Dictionary<string, List<IReadOnlyDictionary<string, string>>>>();

	public static void Clear()
	{
		_indexTablesByIdInt.Clear();
		_indexTablesByIdsInt.Clear();
		_indexTablesByIdString.Clear();
		_indexTablesByIdsString.Clear();
		_indexTablesByIdStringConcat.Clear();
		_indexToArrayByIdStringConcat.Clear();
	}

	public static IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> IndexByIdInt(string tableName, string idKey)
	{
		string indexKey = tableName + "-" + idKey;
		if (_indexTablesByIdInt.ContainsKey(indexKey))
		{
			return _indexTablesByIdInt.get_Item(indexKey);
		}
		Dictionary<int, IReadOnlyDictionary<string, string>> dicDatas = new Dictionary<int, IReadOnlyDictionary<string, string>>();
		List<Dictionary<string, string>> tableData = StaticJsonManager.GetTableData(tableName);
		tableData.ForEach((Dictionary<string, string> dic) =>
		{
			int num = int.Parse(dic.get_Item(idKey));
			if (dicDatas.ContainsKey(num))
			{
				WMUtils.Assert(false, "ERROR, table: " + indexKey + "  重复key:" + num);
			}
			dicDatas.set_Item(num, (IReadOnlyDictionary<string, string>)dic);
		});
		_indexTablesByIdInt.set_Item(indexKey, (IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>>)dicDatas);
		return dicDatas;
	}

	public static IReadOnlyDictionary<int, Dictionary<int, IReadOnlyDictionary<string, string>>> IndexByIdInt(string tableName, string idKey1, string idKey2)
	{
		string indexKey = tableName + "-" + idKey1 + "-" + idKey2;
		if (_indexTablesByIdsInt.ContainsKey(indexKey))
		{
			return _indexTablesByIdsInt.get_Item(indexKey);
		}
		Dictionary<int, Dictionary<int, IReadOnlyDictionary<string, string>>> dicDatas = new Dictionary<int, Dictionary<int, IReadOnlyDictionary<string, string>>>();
		List<Dictionary<string, string>> tableData = StaticJsonManager.GetTableData(tableName);
		tableData.ForEach((Dictionary<string, string> dic) =>
		{
			int num = int.Parse(dic.get_Item(idKey1));
			int num2 = int.Parse(dic.get_Item(idKey2));
			if (!dicDatas.ContainsKey(num))
			{
				dicDatas.set_Item(num, new Dictionary<int, IReadOnlyDictionary<string, string>>());
			}
			if (dicDatas.get_Item(num).ContainsKey(num2))
			{
				WMUtils.Assert(false, "ERROR, table: " + indexKey + " key1:" + num + " key2:" + num2);
			}
			dicDatas.get_Item(num).set_Item(num2, (IReadOnlyDictionary<string, string>)dic);
		});
		_indexTablesByIdsInt.set_Item(indexKey, (IReadOnlyDictionary<int, Dictionary<int, IReadOnlyDictionary<string, string>>>)dicDatas);
		return dicDatas;
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> IndexByIdString(string tableName, string idKey, bool assertNoSameKey = true)
	{
		string indexKey = tableName + "-" + idKey;
		if (_indexTablesByIdString.ContainsKey(indexKey))
		{
			return _indexTablesByIdString.get_Item(indexKey);
		}
		Dictionary<string, IReadOnlyDictionary<string, string>> dicDatas = new Dictionary<string, IReadOnlyDictionary<string, string>>();
		List<Dictionary<string, string>> tableData = StaticJsonManager.GetTableData(tableName);
		tableData.ForEach((Dictionary<string, string> dic) =>
		{
			string text = dic.get_Item(idKey);
			if (assertNoSameKey && dicDatas.ContainsKey(text))
			{
				WMUtils.Assert(false, "ERROR, table: " + indexKey + ", 重复key: " + text);
			}
			dicDatas.set_Item(text, (IReadOnlyDictionary<string, string>)dic);
		});
		_indexTablesByIdString.set_Item(indexKey, (IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>>)dicDatas);
		return dicDatas;
	}

	public static IReadOnlyDictionary<string, Dictionary<string, IReadOnlyDictionary<string, string>>> IndexByIdsString(string tableName, string idKey1, string idKey2)
	{
		string indexKey = tableName + "-" + idKey1 + "-" + idKey2;
		if (_indexTablesByIdsString.ContainsKey(indexKey))
		{
			return _indexTablesByIdsString.get_Item(indexKey);
		}
		Dictionary<string, Dictionary<string, IReadOnlyDictionary<string, string>>> dicDatas = new Dictionary<string, Dictionary<string, IReadOnlyDictionary<string, string>>>();
		List<Dictionary<string, string>> tableData = StaticJsonManager.GetTableData(tableName);
		tableData.ForEach((Dictionary<string, string> dic) =>
		{
			string text = dic.get_Item(idKey1);
			string text2 = dic.get_Item(idKey2);
			if (!dicDatas.ContainsKey(text))
			{
				dicDatas.set_Item(text, new Dictionary<string, IReadOnlyDictionary<string, string>>());
			}
			if (dicDatas.get_Item(text).ContainsKey(text2))
			{
				WMUtils.Assert(false, "ERROR, table: " + indexKey + " 重复key:" + text + "_" + text2);
			}
			dicDatas.get_Item(text).set_Item(text2, (IReadOnlyDictionary<string, string>)dic);
		});
		_indexTablesByIdsString.set_Item(indexKey, (IReadOnlyDictionary<string, Dictionary<string, IReadOnlyDictionary<string, string>>>)dicDatas);
		return dicDatas;
	}

	public static IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> IndexByIdStringConcat(string tableName, string idKey1, string idKey2, string idKey3 = null)
	{
		string indexKey = tableName + "-" + idKey1 + "-" + idKey2 + "-" + idKey3;
		if (_indexTablesByIdStringConcat.ContainsKey(indexKey))
		{
			return _indexTablesByIdStringConcat.get_Item(indexKey);
		}
		Dictionary<string, IReadOnlyDictionary<string, string>> dicDatas = new Dictionary<string, IReadOnlyDictionary<string, string>>();
		List<Dictionary<string, string>> tableData = StaticJsonManager.GetTableData(tableName);
		tableData.ForEach((Dictionary<string, string> dic) =>
		{
			string text = dic.get_Item(idKey1);
			string text2 = dic.get_Item(idKey2);
			string text3 = text + "_" + text2;
			if (idKey3 != null)
			{
				text3 = text3 + "_" + dic.get_Item(idKey3);
			}
			if (dicDatas.ContainsKey(text3))
			{
				WMUtils.Assert(false, "ERROR, table: " + indexKey + "  重复key:" + text3);
			}
			dicDatas.set_Item(text3, (IReadOnlyDictionary<string, string>)dic);
		});
		_indexTablesByIdStringConcat.set_Item(indexKey, (IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>>)dicDatas);
		return dicDatas;
	}

	public static IReadOnlyDictionary<string, List<IReadOnlyDictionary<string, string>>> IndexToArrayByIdStringConcat(string tableName, string idKey1, string idKey2 = null)
	{
		string key = tableName + "-" + idKey1 + "-" + idKey2;
		if (_indexToArrayByIdStringConcat.ContainsKey(key))
		{
			return _indexToArrayByIdStringConcat.get_Item(key);
		}
		Dictionary<string, List<IReadOnlyDictionary<string, string>>> dicDatas = new Dictionary<string, List<IReadOnlyDictionary<string, string>>>();
		List<Dictionary<string, string>> tableData = StaticJsonManager.GetTableData(tableName);
		tableData.ForEach((Dictionary<string, string> dic) =>
		{
			string text = dic.get_Item(idKey1);
			if (idKey2 != null)
			{
				text = text + "_" + dic.get_Item(idKey2);
			}
			if (!dicDatas.ContainsKey(text))
			{
				dicDatas.set_Item(text, new List<IReadOnlyDictionary<string, string>>());
			}
			dicDatas.get_Item(text).Add(dic);
		});
		_indexToArrayByIdStringConcat.set_Item(key, dicDatas);
		return dicDatas;
	}
}
