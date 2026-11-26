using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsCulEnd
{
	public int rowOffset;

	public int endingId => TDBaseTable<TDGameEventsCulEndTable, TDGameEventsCulEnd, int>.GetInstance().GetInt(rowOffset, 0);

	public int systemId => TDBaseTable<TDGameEventsCulEndTable, TDGameEventsCulEnd, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString endingName => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_end", TDBaseTable<TDGameEventsCulEndTable, TDGameEventsCulEnd, int>.GetInstance().GetVString(rowOffset, 2));

	public Dictionary<int, int> trial => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDGameEventsCulEndTable, TDGameEventsCulEnd, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString endingDesc => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_end", TDBaseTable<TDGameEventsCulEndTable, TDGameEventsCulEnd, int>.GetInstance().GetVString(rowOffset, 4));

	public string[] endingPic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsCulEndTable, TDGameEventsCulEnd, int>.GetInstance().GetVString(rowOffset, 5));

	public int unlockTime => TDBaseTable<TDGameEventsCulEndTable, TDGameEventsCulEnd, int>.GetInstance().GetInt(rowOffset, 6);

	public string condition => TDBaseTable<TDGameEventsCulEndTable, TDGameEventsCulEnd, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString conditionVStr => TDBaseTable<TDGameEventsCulEndTable, TDGameEventsCulEnd, int>.GetInstance().GetVString(rowOffset, 7);

	public LangString unlockDesc => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_end", TDBaseTable<TDGameEventsCulEndTable, TDGameEventsCulEnd, int>.GetInstance().GetVString(rowOffset, 8));

	public static bool operator ==(TDGameEventsCulEnd left, TDGameEventsCulEnd right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCulEnd left, TDGameEventsCulEnd right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCulEnd? left, TDGameEventsCulEnd? right)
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

	public static bool operator !=(TDGameEventsCulEnd? left, TDGameEventsCulEnd? right)
	{
		return !(left == right);
	}
}
