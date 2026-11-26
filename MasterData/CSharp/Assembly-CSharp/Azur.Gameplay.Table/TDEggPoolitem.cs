using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDEggPoolitem
{
	public int rowOffset;

	public int id => TDBaseTable<TDEggPoolitemTable, TDEggPoolitem, int>.GetInstance().GetInt(rowOffset, 0);

	public int guaranteegroup5 => TDBaseTable<TDEggPoolitemTable, TDEggPoolitem, int>.GetInstance().GetInt(rowOffset, 1);

	public List<List<int>> guaranteegroup4 => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDEggPoolitemTable, TDEggPoolitem, int>.GetInstance().GetVString(rowOffset, 2));

	public int kipopool1 => TDBaseTable<TDEggPoolitemTable, TDEggPoolitem, int>.GetInstance().GetInt(rowOffset, 3);

	public List<List<int>> guaranteegrouprule => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDEggPoolitemTable, TDEggPoolitem, int>.GetInstance().GetVString(rowOffset, 4));

	public int kipopool2 => TDBaseTable<TDEggPoolitemTable, TDEggPoolitem, int>.GetInstance().GetInt(rowOffset, 5);

	public int kipopool3 => TDBaseTable<TDEggPoolitemTable, TDEggPoolitem, int>.GetInstance().GetInt(rowOffset, 6);

	public int kipopool4 => TDBaseTable<TDEggPoolitemTable, TDEggPoolitem, int>.GetInstance().GetInt(rowOffset, 7);

	public static bool operator ==(TDEggPoolitem left, TDEggPoolitem right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDEggPoolitem left, TDEggPoolitem right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDEggPoolitem? left, TDEggPoolitem? right)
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

	public static bool operator !=(TDEggPoolitem? left, TDEggPoolitem? right)
	{
		return !(left == right);
	}
}
