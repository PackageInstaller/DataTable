using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDAccountInitial
{
	public int rowOffset;

	public int id => TDBaseTable<TDAccountInitialTable, TDAccountInitial, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> itemId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDAccountInitialTable, TDAccountInitial, int>.GetInstance().GetVString(rowOffset, 1));

	public List<int> param => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDAccountInitialTable, TDAccountInitial, int>.GetInstance().GetVString(rowOffset, 2));

	public List<int> itemId_tishen => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDAccountInitialTable, TDAccountInitial, int>.GetInstance().GetVString(rowOffset, 3));

	public static bool operator ==(TDAccountInitial left, TDAccountInitial right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAccountInitial left, TDAccountInitial right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAccountInitial? left, TDAccountInitial? right)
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

	public static bool operator !=(TDAccountInitial? left, TDAccountInitial? right)
	{
		return !(left == right);
	}
}
