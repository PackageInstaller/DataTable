using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDGameEventsCulEventWanted
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsCulEventWantedTable, TDGameEventsCulEventWanted, int>.GetInstance().GetInt(rowOffset, 0);

	public int systemid => TDBaseTable<TDGameEventsCulEventWantedTable, TDGameEventsCulEventWanted, int>.GetInstance().GetInt(rowOffset, 1);

	public int wantedicon => TDBaseTable<TDGameEventsCulEventWantedTable, TDGameEventsCulEventWanted, int>.GetInstance().GetInt(rowOffset, 2);

	public int posid => TDBaseTable<TDGameEventsCulEventWantedTable, TDGameEventsCulEventWanted, int>.GetInstance().GetInt(rowOffset, 3);

	public int shopid => TDBaseTable<TDGameEventsCulEventWantedTable, TDGameEventsCulEventWanted, int>.GetInstance().GetInt(rowOffset, 4);

	public List<int> eventid => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulEventWantedTable, TDGameEventsCulEventWanted, int>.GetInstance().GetVString(rowOffset, 5));

	public int bounty => TDBaseTable<TDGameEventsCulEventWantedTable, TDGameEventsCulEventWanted, int>.GetInstance().GetInt(rowOffset, 6);

	public int difficulty => TDBaseTable<TDGameEventsCulEventWantedTable, TDGameEventsCulEventWanted, int>.GetInstance().GetInt(rowOffset, 7);

	public static bool operator ==(TDGameEventsCulEventWanted left, TDGameEventsCulEventWanted right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCulEventWanted left, TDGameEventsCulEventWanted right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCulEventWanted? left, TDGameEventsCulEventWanted? right)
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

	public static bool operator !=(TDGameEventsCulEventWanted? left, TDGameEventsCulEventWanted? right)
	{
		return !(left == right);
	}
}
