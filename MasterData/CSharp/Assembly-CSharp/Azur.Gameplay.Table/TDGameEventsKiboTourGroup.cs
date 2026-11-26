using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsKiboTourGroup
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsKiboTourGroupTable, TDGameEventsKiboTourGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDGameEventsKiboTourGroupTable, TDGameEventsKiboTourGroup, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("game_events_kibo_tour_group", TDBaseTable<TDGameEventsKiboTourGroupTable, TDGameEventsKiboTourGroup, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("game_events_kibo_tour_group", TDBaseTable<TDGameEventsKiboTourGroupTable, TDGameEventsKiboTourGroup, int>.GetInstance().GetVString(rowOffset, 3));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsKiboTourGroupTable, TDGameEventsKiboTourGroup, int>.GetInstance().GetVString(rowOffset, 4));

	public List<int> element => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsKiboTourGroupTable, TDGameEventsKiboTourGroup, int>.GetInstance().GetVString(rowOffset, 5));

	public string reward => TDBaseTable<TDGameEventsKiboTourGroupTable, TDGameEventsKiboTourGroup, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString rewardVStr => TDBaseTable<TDGameEventsKiboTourGroupTable, TDGameEventsKiboTourGroup, int>.GetInstance().GetVString(rowOffset, 6);

	public static bool operator ==(TDGameEventsKiboTourGroup left, TDGameEventsKiboTourGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsKiboTourGroup left, TDGameEventsKiboTourGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsKiboTourGroup? left, TDGameEventsKiboTourGroup? right)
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

	public static bool operator !=(TDGameEventsKiboTourGroup? left, TDGameEventsKiboTourGroup? right)
	{
		return !(left == right);
	}
}
