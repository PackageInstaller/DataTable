using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsCulEventstep
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsCulEventstepTable, TDGameEventsCulEventstep, int>.GetInstance().GetInt(rowOffset, 0);

	public int systemId => TDBaseTable<TDGameEventsCulEventstepTable, TDGameEventsCulEventstep, int>.GetInstance().GetInt(rowOffset, 1);

	public int step => TDBaseTable<TDGameEventsCulEventstepTable, TDGameEventsCulEventstep, int>.GetInstance().GetInt(rowOffset, 2);

	public int nextStep => TDBaseTable<TDGameEventsCulEventstepTable, TDGameEventsCulEventstep, int>.GetInstance().GetInt(rowOffset, 3);

	public int isFirstStep => TDBaseTable<TDGameEventsCulEventstepTable, TDGameEventsCulEventstep, int>.GetInstance().GetInt(rowOffset, 4);

	public LangString character => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_eventstep", TDBaseTable<TDGameEventsCulEventstepTable, TDGameEventsCulEventstep, int>.GetInstance().GetVString(rowOffset, 5));

	public LangString text => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_eventstep", TDBaseTable<TDGameEventsCulEventstepTable, TDGameEventsCulEventstep, int>.GetInstance().GetVString(rowOffset, 6));

	public List<int> option => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulEventstepTable, TDGameEventsCulEventstep, int>.GetInstance().GetVString(rowOffset, 7));

	public static bool operator ==(TDGameEventsCulEventstep left, TDGameEventsCulEventstep right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCulEventstep left, TDGameEventsCulEventstep right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCulEventstep? left, TDGameEventsCulEventstep? right)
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

	public static bool operator !=(TDGameEventsCulEventstep? left, TDGameEventsCulEventstep? right)
	{
		return !(left == right);
	}
}
