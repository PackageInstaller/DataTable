using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsKiboDuelMap
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsKiboDuelMapTable, TDGameEventsKiboDuelMap, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("game_events_kibo_duel_map", TDBaseTable<TDGameEventsKiboDuelMapTable, TDGameEventsKiboDuelMap, int>.GetInstance().GetVString(rowOffset, 1));

	public int gameEventId => TDBaseTable<TDGameEventsKiboDuelMapTable, TDGameEventsKiboDuelMap, int>.GetInstance().GetInt(rowOffset, 2);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsKiboDuelMapTable, TDGameEventsKiboDuelMap, int>.GetInstance().GetVString(rowOffset, 3));

	public static bool operator ==(TDGameEventsKiboDuelMap left, TDGameEventsKiboDuelMap right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsKiboDuelMap left, TDGameEventsKiboDuelMap right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsKiboDuelMap? left, TDGameEventsKiboDuelMap? right)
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

	public static bool operator !=(TDGameEventsKiboDuelMap? left, TDGameEventsKiboDuelMap? right)
	{
		return !(left == right);
	}
}
