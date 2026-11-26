using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDGameEventsCulEffect
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsCulEffectTable, TDGameEventsCulEffect, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDGameEventsCulEffectTable, TDGameEventsCulEffect, int>.GetInstance().GetInt(rowOffset, 1);

	public List<List<int>> param => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDGameEventsCulEffectTable, TDGameEventsCulEffect, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDGameEventsCulEffect left, TDGameEventsCulEffect right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCulEffect left, TDGameEventsCulEffect right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCulEffect? left, TDGameEventsCulEffect? right)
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

	public static bool operator !=(TDGameEventsCulEffect? left, TDGameEventsCulEffect? right)
	{
		return !(left == right);
	}
}
