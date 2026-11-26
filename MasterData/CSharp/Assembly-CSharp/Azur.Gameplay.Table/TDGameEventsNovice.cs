using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsNovice
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsNoviceTable, TDGameEventsNovice, int>.GetInstance().GetInt(rowOffset, 0);

	public int systemId => TDBaseTable<TDGameEventsNoviceTable, TDGameEventsNovice, int>.GetInstance().GetInt(rowOffset, 1);

	public int taskId => TDBaseTable<TDGameEventsNoviceTable, TDGameEventsNovice, int>.GetInstance().GetInt(rowOffset, 2);

	public string unlockCondition => TDBaseTable<TDGameEventsNoviceTable, TDGameEventsNovice, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString unlockConditionVStr => TDBaseTable<TDGameEventsNoviceTable, TDGameEventsNovice, int>.GetInstance().GetVString(rowOffset, 3);

	public int unlockTime => TDBaseTable<TDGameEventsNoviceTable, TDGameEventsNovice, int>.GetInstance().GetInt(rowOffset, 4);

	public int taskOrder => TDBaseTable<TDGameEventsNoviceTable, TDGameEventsNovice, int>.GetInstance().GetInt(rowOffset, 5);

	public List<LangString> lockDesc => Singleton<TableMgr>.Instance.GetListLangStr("game_events_novice", TDBaseTable<TDGameEventsNoviceTable, TDGameEventsNovice, int>.GetInstance().GetVString(rowOffset, 6));

	public List<int> lockParam => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsNoviceTable, TDGameEventsNovice, int>.GetInstance().GetVString(rowOffset, 7));

	public static bool operator ==(TDGameEventsNovice left, TDGameEventsNovice right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsNovice left, TDGameEventsNovice right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsNovice? left, TDGameEventsNovice? right)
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

	public static bool operator !=(TDGameEventsNovice? left, TDGameEventsNovice? right)
	{
		return !(left == right);
	}
}
