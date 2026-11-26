using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsCulExcultivation
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance().GetInt(rowOffset, 0);

	public int eventsid => TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance().GetInt(rowOffset, 1);

	public int type => TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance().GetInt(rowOffset, 2);

	public int lvl => TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance().GetInt(rowOffset, 3);

	public string unlockcondition => TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString unlockconditionVStr => TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance().GetVString(rowOffset, 4);

	public int uXtype => TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance().GetInt(rowOffset, 5);

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_excultivation", TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance().GetVString(rowOffset, 6));

	public int showcharid => TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance().GetInt(rowOffset, 7);

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance().GetVString(rowOffset, 8));

	public string cost => TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString costVStr => TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance().GetVString(rowOffset, 9);

	public List<int> effect => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance().GetVString(rowOffset, 10));

	public LangString unlockdesc => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_excultivation", TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance().GetVString(rowOffset, 11));

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_excultivation", TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance().GetVString(rowOffset, 12));

	public List<int> unlockasst => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulExcultivationTable, TDGameEventsCulExcultivation, int>.GetInstance().GetVString(rowOffset, 13));

	public static bool operator ==(TDGameEventsCulExcultivation left, TDGameEventsCulExcultivation right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCulExcultivation left, TDGameEventsCulExcultivation right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCulExcultivation? left, TDGameEventsCulExcultivation? right)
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

	public static bool operator !=(TDGameEventsCulExcultivation? left, TDGameEventsCulExcultivation? right)
	{
		return !(left == right);
	}
}
