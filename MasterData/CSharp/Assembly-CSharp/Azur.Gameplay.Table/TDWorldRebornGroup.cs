using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDWorldRebornGroup
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldRebornGroupTable, TDWorldRebornGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> rebornCycle => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldRebornGroupTable, TDWorldRebornGroup, int>.GetInstance().GetVString(rowOffset, 1));

	public int rebornQuantity => TDBaseTable<TDWorldRebornGroupTable, TDWorldRebornGroup, int>.GetInstance().GetInt(rowOffset, 2);

	public string appearCond => TDBaseTable<TDWorldRebornGroupTable, TDWorldRebornGroup, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString appearCondVStr => TDBaseTable<TDWorldRebornGroupTable, TDWorldRebornGroup, int>.GetInstance().GetVString(rowOffset, 3);

	public int rebornNow => TDBaseTable<TDWorldRebornGroupTable, TDWorldRebornGroup, int>.GetInstance().GetInt(rowOffset, 4);

	public int type => TDBaseTable<TDWorldRebornGroupTable, TDWorldRebornGroup, int>.GetInstance().GetInt(rowOffset, 5);

	public int useNonRepeat => TDBaseTable<TDWorldRebornGroupTable, TDWorldRebornGroup, int>.GetInstance().GetInt(rowOffset, 6);

	public static bool operator ==(TDWorldRebornGroup left, TDWorldRebornGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldRebornGroup left, TDWorldRebornGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldRebornGroup? left, TDWorldRebornGroup? right)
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

	public static bool operator !=(TDWorldRebornGroup? left, TDWorldRebornGroup? right)
	{
		return !(left == right);
	}
}
