using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDWorldBlueprint
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldBlueprintTable, TDWorldBlueprint, int>.GetInstance().GetInt(rowOffset, 0);

	public string[] path => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDWorldBlueprintTable, TDWorldBlueprint, int>.GetInstance().GetVString(rowOffset, 1));

	public Dictionary<string, float> param => Singleton<TableMgr>.Instance.GetStrFloatDict(TDBaseTable<TDWorldBlueprintTable, TDWorldBlueprint, int>.GetInstance().GetVString(rowOffset, 2));

	public Dictionary<string, string> stringParam => Singleton<TableMgr>.Instance.GetStrStrDict(TDBaseTable<TDWorldBlueprintTable, TDWorldBlueprint, int>.GetInstance().GetVString(rowOffset, 3));

	public Dictionary<string, int> intParam => Singleton<TableMgr>.Instance.GetStrIntDict(TDBaseTable<TDWorldBlueprintTable, TDWorldBlueprint, int>.GetInstance().GetVString(rowOffset, 4));

	public Dictionary<string, bool> boolParam => Singleton<TableMgr>.Instance.GetStrBoolDict(TDBaseTable<TDWorldBlueprintTable, TDWorldBlueprint, int>.GetInstance().GetVString(rowOffset, 5));

	public int collisionType => TDBaseTable<TDWorldBlueprintTable, TDWorldBlueprint, int>.GetInstance().GetInt(rowOffset, 6);

	public int paramTemplate => TDBaseTable<TDWorldBlueprintTable, TDWorldBlueprint, int>.GetInstance().GetInt(rowOffset, 7);

	public int GetIntParamCount()
	{
		return intParam.Count;
	}

	public KeyValuePair<string, int> GetIntParamListData(int index)
	{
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
		return param.Count;
	}

	public KeyValuePair<string, float> GetFloatParamListData(int index)
	{
		Dictionary<string, float>.Enumerator enumerator = param.GetEnumerator();
		while (index >= 0 && index < 1000)
		{
			enumerator.MoveNext();
			index--;
		}
		return enumerator.Current;
	}

	public int GetBoolParamCount()
	{
		return boolParam.Count;
	}

	public KeyValuePair<string, bool> GetBoolParamListData(int index)
	{
		Dictionary<string, bool>.Enumerator enumerator = boolParam.GetEnumerator();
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

	public bool FindStringParamListData(string name, ref string data)
	{
		if (GetStringParamCount() <= 0)
		{
			return false;
		}
		foreach (KeyValuePair<string, string> item in stringParam)
		{
			if (item.Key.MEquals(name))
			{
				data = item.Value;
				return true;
			}
		}
		return false;
	}

	public bool FindFloatParamByName(string name, ref float data)
	{
		if (GetStringParamCount() <= 0)
		{
			return false;
		}
		foreach (KeyValuePair<string, float> item in param)
		{
			if (item.Key.MEquals(name))
			{
				data = item.Value;
				return true;
			}
		}
		return false;
	}

	public static bool operator ==(TDWorldBlueprint left, TDWorldBlueprint right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldBlueprint left, TDWorldBlueprint right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldBlueprint? left, TDWorldBlueprint? right)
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

	public static bool operator !=(TDWorldBlueprint? left, TDWorldBlueprint? right)
	{
		return !(left == right);
	}
}
