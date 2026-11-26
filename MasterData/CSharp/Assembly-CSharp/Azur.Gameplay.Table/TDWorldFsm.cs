using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDWorldFsm
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldFsmTable, TDWorldFsm, int>.GetInstance().GetInt(rowOffset, 0);

	public string[] path => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDWorldFsmTable, TDWorldFsm, int>.GetInstance().GetVString(rowOffset, 1));

	public Dictionary<string, float> floatParam => Singleton<TableMgr>.Instance.GetStrFloatDict(TDBaseTable<TDWorldFsmTable, TDWorldFsm, int>.GetInstance().GetVString(rowOffset, 2));

	public Dictionary<string, string> stringParam => Singleton<TableMgr>.Instance.GetStrStrDict(TDBaseTable<TDWorldFsmTable, TDWorldFsm, int>.GetInstance().GetVString(rowOffset, 3));

	public Dictionary<string, int> intParam => Singleton<TableMgr>.Instance.GetStrIntDict(TDBaseTable<TDWorldFsmTable, TDWorldFsm, int>.GetInstance().GetVString(rowOffset, 4));

	public string boolParam => TDBaseTable<TDWorldFsmTable, TDWorldFsm, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString boolParamVStr => TDBaseTable<TDWorldFsmTable, TDWorldFsm, int>.GetInstance().GetVString(rowOffset, 5);

	public int GetIntParamCount()
	{
		return intParam.Count;
	}

	public KeyValuePair<string, int> GetIntParamListData(int index)
	{
		if (intParam.Count <= index)
		{
			return default;
		}
		Dictionary<string, int>.Enumerator enumerator = intParam.GetEnumerator();
		while (index >= 0 && index < 1000)
		{
			enumerator.MoveNext();
			index--;
		}
		return enumerator.Current;
	}

	public int GetFloatParamCount()
	{
		return floatParam.Count;
	}

	public KeyValuePair<string, float> GetFloatParamListData(int index)
	{
		if (floatParam.Count <= index)
		{
			return default;
		}
		Dictionary<string, float>.Enumerator enumerator = floatParam.GetEnumerator();
		while (index >= 0 && index < 1000)
		{
			enumerator.MoveNext();
			index--;
		}
		return enumerator.Current;
	}

	public int GetBoolParamCount()
	{
		return Singleton<TableMgr>.Instance.GetStrBoolDict(boolParamVStr).Count;
	}

	public KeyValuePair<string, bool> GetBoolParamListData(int index)
	{
		if (GetBoolParamCount() <= index)
		{
			return default;
		}
		Dictionary<string, bool>.Enumerator enumerator = Singleton<TableMgr>.Instance.GetStrBoolDict(boolParamVStr).GetEnumerator();
		while (index >= 0 && index < 1000)
		{
			enumerator.MoveNext();
			index--;
		}
		return enumerator.Current;
	}

	public int GetStringParamCount()
	{
		return stringParam.Count;
	}

	public KeyValuePair<string, string> GetStringParamListData(int index)
	{
		if (stringParam.Count <= index)
		{
			return default;
		}
		Dictionary<string, string>.Enumerator enumerator = stringParam.GetEnumerator();
		while (index >= 0 && index < 1000)
		{
			enumerator.MoveNext();
			index--;
		}
		return enumerator.Current;
	}

	public KeyValuePair<string, string> FindStringParamListData(string name, ref bool isSuccess)
	{
		if (GetStringParamCount() <= 0)
		{
			isSuccess = false;
			return default;
		}
		foreach (KeyValuePair<string, string> item in stringParam)
		{
			if (item.Key.MEquals(name))
			{
				isSuccess = true;
				return item;
			}
		}
		isSuccess = false;
		return default;
	}

	public static bool operator ==(TDWorldFsm left, TDWorldFsm right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldFsm left, TDWorldFsm right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldFsm? left, TDWorldFsm? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDWorldFsm? left, TDWorldFsm? right)
	{
		return !(left == right);
	}
}
