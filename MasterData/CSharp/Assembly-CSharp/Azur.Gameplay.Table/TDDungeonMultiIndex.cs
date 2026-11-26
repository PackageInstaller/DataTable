using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDDungeonMultiIndex
{
	public int rowOffset;

	public int id => TDBaseTable<TDDungeonMultiIndexTable, TDDungeonMultiIndex, int>.GetInstance().GetInt(rowOffset, 0);

	public string simpleNum => TDBaseTable<TDDungeonMultiIndexTable, TDDungeonMultiIndex, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString simpleNumVStr => TDBaseTable<TDDungeonMultiIndexTable, TDDungeonMultiIndex, int>.GetInstance().GetVString(rowOffset, 1);

	public string doubleNum => TDBaseTable<TDDungeonMultiIndexTable, TDDungeonMultiIndex, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString doubleNumVStr => TDBaseTable<TDDungeonMultiIndexTable, TDDungeonMultiIndex, int>.GetInstance().GetVString(rowOffset, 2);

	public string tripleNum => TDBaseTable<TDDungeonMultiIndexTable, TDDungeonMultiIndex, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString tripleNumVStr => TDBaseTable<TDDungeonMultiIndexTable, TDDungeonMultiIndex, int>.GetInstance().GetVString(rowOffset, 3);

	public Dictionary<int, float> GetSimpleNum()
	{
		return Singleton<TableMgr>.Instance.GetIntFloatDict(simpleNumVStr);
	}

	public Dictionary<int, float> GetDoubleNum()
	{
		return Singleton<TableMgr>.Instance.GetIntFloatDict(doubleNumVStr);
	}

	public Dictionary<int, float> GetTripleNum()
	{
		return Singleton<TableMgr>.Instance.GetIntFloatDict(tripleNumVStr);
	}

	public static bool operator ==(TDDungeonMultiIndex left, TDDungeonMultiIndex right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDungeonMultiIndex left, TDDungeonMultiIndex right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDungeonMultiIndex? left, TDDungeonMultiIndex? right)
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

	public static bool operator !=(TDDungeonMultiIndex? left, TDDungeonMultiIndex? right)
	{
		return !(left == right);
	}
}
