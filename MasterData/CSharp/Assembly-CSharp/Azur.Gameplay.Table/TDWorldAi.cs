using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Table;

public struct TDWorldAi
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldAiTable, TDWorldAi, int>.GetInstance().GetInt(rowOffset, 0);

	public string[] path => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDWorldAiTable, TDWorldAi, int>.GetInstance().GetVString(rowOffset, 1));

	public int battleTreeId => TDBaseTable<TDWorldAiTable, TDWorldAi, int>.GetInstance().GetInt(rowOffset, 2);

	public int changeBattleTreeId => TDBaseTable<TDWorldAiTable, TDWorldAi, int>.GetInstance().GetInt(rowOffset, 3);

	public Dictionary<int, int> subTrees => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDWorldAiTable, TDWorldAi, int>.GetInstance().GetVString(rowOffset, 4));

	public Dictionary<string, float> paramFloat => Singleton<TableMgr>.Instance.GetStrFloatDict(TDBaseTable<TDWorldAiTable, TDWorldAi, int>.GetInstance().GetVString(rowOffset, 5));

	public Dictionary<string, string> paramStr => Singleton<TableMgr>.Instance.GetStrStrDict(TDBaseTable<TDWorldAiTable, TDWorldAi, int>.GetInstance().GetVString(rowOffset, 6));

	public Dictionary<string, int> paramInt => Singleton<TableMgr>.Instance.GetStrIntDict(TDBaseTable<TDWorldAiTable, TDWorldAi, int>.GetInstance().GetVString(rowOffset, 7));

	public Dictionary<string, bool> paramBool => Singleton<TableMgr>.Instance.GetStrBoolDict(TDBaseTable<TDWorldAiTable, TDWorldAi, int>.GetInstance().GetVString(rowOffset, 8));

	public string paramEnum => TDBaseTable<TDWorldAiTable, TDWorldAi, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString paramEnumVStr => TDBaseTable<TDWorldAiTable, TDWorldAi, int>.GetInstance().GetVString(rowOffset, 9);

	public string GetPath()
	{
		string text = path.SafeGetDataSlient(0);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		TDBattleBehaviortree data = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(battleTreeId);
		if (null != data)
		{
			return data.behaviorTree.SafeGetDataSlient(0);
		}
		return string.Empty;
	}

	public bool TryGetSubTreesValue(int key, out int value)
	{
		return subTrees.TryGetValue(key, out value);
	}

	public int GetIntParamCount()
	{
		return paramInt.Count;
	}

	public KeyValuePair<string, int> GetIntParamListData(int index)
	{
		Dictionary<string, int>.Enumerator enumerator = paramInt.GetEnumerator();
		while (index >= 0 && index < 1000)
		{
			enumerator.MoveNext();
			index--;
		}
		return enumerator.Current;
	}

	public int GetFloatParamCount()
	{
		return paramFloat.Count;
	}

	public KeyValuePair<string, float> GetFloatParamListData(int index)
	{
		Dictionary<string, float>.Enumerator enumerator = paramFloat.GetEnumerator();
		while (index >= 0 && index < 1000)
		{
			enumerator.MoveNext();
			index--;
		}
		return enumerator.Current;
	}

	public Dictionary<string, bool> GetBoolParamList()
	{
		return ResolveBoolParamList(paramBool);
	}

	private static Dictionary<string, bool> ResolveBoolParamList(string value)
	{
		return Singleton<TableMgr>.Instance.GetStrBoolDict(string.IsNullOrEmpty(value) ? VString.Invalid : value.ToVString());
	}

	private static Dictionary<string, bool> ResolveBoolParamList(Dictionary<string, bool> value)
	{
		return value;
	}

	public int GetBoolParamCount()
	{
		return GetBoolParamList().Count;
	}

	public KeyValuePair<string, bool> GetBoolParamListData(int index)
	{
		Dictionary<string, bool>.Enumerator enumerator = GetBoolParamList().GetEnumerator();
		while (index >= 0 && index < 1000)
		{
			enumerator.MoveNext();
			index--;
		}
		return enumerator.Current;
	}

	public int GetStringParamCount()
	{
		return paramStr.Count;
	}

	public KeyValuePair<string, string> GetStringParamListData(int index)
	{
		Dictionary<string, string>.Enumerator enumerator = paramStr.GetEnumerator();
		while (index >= 0 && index < 1000)
		{
			enumerator.MoveNext();
			index--;
		}
		return enumerator.Current;
	}

	public int GetEnumParamCount()
	{
		if (string.IsNullOrEmpty(paramEnum))
		{
			return 0;
		}
		return Singleton<TableMgr>.Instance.GetListStrIntDict(paramEnumVStr).Count;
	}

	public KeyValuePair<string, KeyValuePair<string, int>> GetEnumParamListData(int index)
	{
		return Singleton<TableMgr>.Instance.GetListStrIntDict(paramEnumVStr).SafeGetData(index);
	}

	public static bool operator ==(TDWorldAi left, TDWorldAi right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldAi left, TDWorldAi right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldAi? left, TDWorldAi? right)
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

	public static bool operator !=(TDWorldAi? left, TDWorldAi? right)
	{
		return !(left == right);
	}
}
