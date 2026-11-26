using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDGameEventsCulRest
{
	public int rowOffset;

	public int rest => TDBaseTable<TDGameEventsCulRestTable, TDGameEventsCulRest, int>.GetInstance().GetInt(rowOffset, 0);

	public int systemId => TDBaseTable<TDGameEventsCulRestTable, TDGameEventsCulRest, int>.GetInstance().GetInt(rowOffset, 1);

	public int type => TDBaseTable<TDGameEventsCulRestTable, TDGameEventsCulRest, int>.GetInstance().GetInt(rowOffset, 2);

	public int weight => TDBaseTable<TDGameEventsCulRestTable, TDGameEventsCulRest, int>.GetInstance().GetInt(rowOffset, 3);

	public int addStamina => TDBaseTable<TDGameEventsCulRestTable, TDGameEventsCulRest, int>.GetInstance().GetInt(rowOffset, 4);

	public List<int> effect => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulRestTable, TDGameEventsCulRest, int>.GetInstance().GetVString(rowOffset, 5));

	public int earn => TDBaseTable<TDGameEventsCulRestTable, TDGameEventsCulRest, int>.GetInstance().GetInt(rowOffset, 6);

	public static bool operator ==(TDGameEventsCulRest left, TDGameEventsCulRest right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCulRest left, TDGameEventsCulRest right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCulRest? left, TDGameEventsCulRest? right)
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

	public static bool operator !=(TDGameEventsCulRest? left, TDGameEventsCulRest? right)
	{
		return !(left == right);
	}
}
