using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDAccessoryCustomed
{
	public int rowOffset;

	public int id => TDBaseTable<TDAccessoryCustomedTable, TDAccessoryCustomed, int>.GetInstance().GetInt(rowOffset, 0);

	public int accessoryId => TDBaseTable<TDAccessoryCustomedTable, TDAccessoryCustomed, int>.GetInstance().GetInt(rowOffset, 1);

	public int extra => TDBaseTable<TDAccessoryCustomedTable, TDAccessoryCustomed, int>.GetInstance().GetInt(rowOffset, 2);

	public int kiboScore => TDBaseTable<TDAccessoryCustomedTable, TDAccessoryCustomed, int>.GetInstance().GetInt(rowOffset, 3);

	public int score => TDBaseTable<TDAccessoryCustomedTable, TDAccessoryCustomed, int>.GetInstance().GetInt(rowOffset, 4);

	public int scoreLimit => TDBaseTable<TDAccessoryCustomedTable, TDAccessoryCustomed, int>.GetInstance().GetInt(rowOffset, 5);

	public int grade => TDBaseTable<TDAccessoryCustomedTable, TDAccessoryCustomed, int>.GetInstance().GetInt(rowOffset, 6);

	public List<List<int>> quality => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDAccessoryCustomedTable, TDAccessoryCustomed, int>.GetInstance().GetVString(rowOffset, 7));

	public static bool operator ==(TDAccessoryCustomed left, TDAccessoryCustomed right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAccessoryCustomed left, TDAccessoryCustomed right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAccessoryCustomed? left, TDAccessoryCustomed? right)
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

	public static bool operator !=(TDAccessoryCustomed? left, TDAccessoryCustomed? right)
	{
		return !(left == right);
	}
}
