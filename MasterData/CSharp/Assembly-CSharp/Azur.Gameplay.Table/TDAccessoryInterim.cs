using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDAccessoryInterim
{
	public int rowOffset;

	public int id => TDBaseTable<TDAccessoryInterimTable, TDAccessoryInterim, int>.GetInstance().GetInt(rowOffset, 0);

	public int accessoryid => TDBaseTable<TDAccessoryInterimTable, TDAccessoryInterim, int>.GetInstance().GetInt(rowOffset, 1);

	public int level => TDBaseTable<TDAccessoryInterimTable, TDAccessoryInterim, int>.GetInstance().GetInt(rowOffset, 2);

	public int mainAttr => TDBaseTable<TDAccessoryInterimTable, TDAccessoryInterim, int>.GetInstance().GetInt(rowOffset, 3);

	public List<int> accessorysub => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDAccessoryInterimTable, TDAccessoryInterim, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDAccessoryInterim left, TDAccessoryInterim right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAccessoryInterim left, TDAccessoryInterim right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAccessoryInterim? left, TDAccessoryInterim? right)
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

	public static bool operator !=(TDAccessoryInterim? left, TDAccessoryInterim? right)
	{
		return !(left == right);
	}
}
