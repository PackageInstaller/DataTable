using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsCulStatus
{
	public int rowOffset;

	public int statusID => TDBaseTable<TDGameEventsCulStatusTable, TDGameEventsCulStatus, int>.GetInstance().GetInt(rowOffset, 0);

	public int activityid => TDBaseTable<TDGameEventsCulStatusTable, TDGameEventsCulStatus, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString statusName => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_status", TDBaseTable<TDGameEventsCulStatusTable, TDGameEventsCulStatus, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString statusDesc => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_status", TDBaseTable<TDGameEventsCulStatusTable, TDGameEventsCulStatus, int>.GetInstance().GetVString(rowOffset, 3));

	public int isNegative => TDBaseTable<TDGameEventsCulStatusTable, TDGameEventsCulStatus, int>.GetInstance().GetInt(rowOffset, 4);

	public List<int> effect => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulStatusTable, TDGameEventsCulStatus, int>.GetInstance().GetVString(rowOffset, 5));

	public int duration => TDBaseTable<TDGameEventsCulStatusTable, TDGameEventsCulStatus, int>.GetInstance().GetInt(rowOffset, 6);

	public int charge => TDBaseTable<TDGameEventsCulStatusTable, TDGameEventsCulStatus, int>.GetInstance().GetInt(rowOffset, 7);

	public string showtype => TDBaseTable<TDGameEventsCulStatusTable, TDGameEventsCulStatus, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString showtypeVStr => TDBaseTable<TDGameEventsCulStatusTable, TDGameEventsCulStatus, int>.GetInstance().GetVString(rowOffset, 8);

	public static bool operator ==(TDGameEventsCulStatus left, TDGameEventsCulStatus right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCulStatus left, TDGameEventsCulStatus right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCulStatus? left, TDGameEventsCulStatus? right)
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

	public static bool operator !=(TDGameEventsCulStatus? left, TDGameEventsCulStatus? right)
	{
		return !(left == right);
	}
}
