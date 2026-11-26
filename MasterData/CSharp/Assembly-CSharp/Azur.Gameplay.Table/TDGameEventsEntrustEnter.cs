using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsEntrustEnter
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsEntrustEnterTable, TDGameEventsEntrustEnter, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("game_events_entrust_enter", TDBaseTable<TDGameEventsEntrustEnterTable, TDGameEventsEntrustEnter, int>.GetInstance().GetVString(rowOffset, 1));

	public List<LangString> artName => Singleton<TableMgr>.Instance.GetListLangStr("game_events_entrust_enter", TDBaseTable<TDGameEventsEntrustEnterTable, TDGameEventsEntrustEnter, int>.GetInstance().GetVString(rowOffset, 2));

	public int gameEventId => TDBaseTable<TDGameEventsEntrustEnterTable, TDGameEventsEntrustEnter, int>.GetInstance().GetInt(rowOffset, 3);

	public string buttonIcon => TDBaseTable<TDGameEventsEntrustEnterTable, TDGameEventsEntrustEnter, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString buttonIconVStr => TDBaseTable<TDGameEventsEntrustEnterTable, TDGameEventsEntrustEnter, int>.GetInstance().GetVString(rowOffset, 4);

	public static bool operator ==(TDGameEventsEntrustEnter left, TDGameEventsEntrustEnter right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsEntrustEnter left, TDGameEventsEntrustEnter right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsEntrustEnter? left, TDGameEventsEntrustEnter? right)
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

	public static bool operator !=(TDGameEventsEntrustEnter? left, TDGameEventsEntrustEnter? right)
	{
		return !(left == right);
	}
}
