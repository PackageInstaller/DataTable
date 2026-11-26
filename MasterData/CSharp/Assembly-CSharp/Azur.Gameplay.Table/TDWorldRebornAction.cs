using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDWorldRebornAction
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldRebornActionTable, TDWorldRebornAction, int>.GetInstance().GetInt(rowOffset, 0);

	public List<List<int>> actionList => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDWorldRebornActionTable, TDWorldRebornAction, int>.GetInstance().GetVString(rowOffset, 1));

	public static bool operator ==(TDWorldRebornAction left, TDWorldRebornAction right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldRebornAction left, TDWorldRebornAction right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldRebornAction? left, TDWorldRebornAction? right)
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

	public static bool operator !=(TDWorldRebornAction? left, TDWorldRebornAction? right)
	{
		return !(left == right);
	}
}
