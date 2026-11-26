using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsKiboDuel
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsKiboDuelTable, TDGameEventsKiboDuel, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDGameEventsKiboDuelTable, TDGameEventsKiboDuel, int>.GetInstance().GetInt(rowOffset, 1);

	public int exId => TDBaseTable<TDGameEventsKiboDuelTable, TDGameEventsKiboDuel, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("game_events_kibo_duel", TDBaseTable<TDGameEventsKiboDuelTable, TDGameEventsKiboDuel, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("game_events_kibo_duel", TDBaseTable<TDGameEventsKiboDuelTable, TDGameEventsKiboDuel, int>.GetInstance().GetVString(rowOffset, 4));

	public int kiboDuelId => TDBaseTable<TDGameEventsKiboDuelTable, TDGameEventsKiboDuel, int>.GetInstance().GetInt(rowOffset, 5);

	public LangString buffDesc => Singleton<TableMgr>.Instance.GetLangStr("game_events_kibo_duel", TDBaseTable<TDGameEventsKiboDuelTable, TDGameEventsKiboDuel, int>.GetInstance().GetVString(rowOffset, 6));

	public int level => TDBaseTable<TDGameEventsKiboDuelTable, TDGameEventsKiboDuel, int>.GetInstance().GetInt(rowOffset, 7);

	public int unlockTime => TDBaseTable<TDGameEventsKiboDuelTable, TDGameEventsKiboDuel, int>.GetInstance().GetInt(rowOffset, 8);

	public List<int> buff => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsKiboDuelTable, TDGameEventsKiboDuel, int>.GetInstance().GetVString(rowOffset, 9));

	public static bool operator ==(TDGameEventsKiboDuel left, TDGameEventsKiboDuel right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsKiboDuel left, TDGameEventsKiboDuel right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsKiboDuel? left, TDGameEventsKiboDuel? right)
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

	public static bool operator !=(TDGameEventsKiboDuel? left, TDGameEventsKiboDuel? right)
	{
		return !(left == right);
	}
}
