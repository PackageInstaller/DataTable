using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsCulStarting
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance().GetInt(rowOffset, 0);

	public int startingId => TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance().GetInt(rowOffset, 1);

	public int systemId => TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance().GetInt(rowOffset, 2);

	public int unlockTime => TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance().GetInt(rowOffset, 3);

	public string condition => TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString conditionVStr => TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance().GetVString(rowOffset, 4);

	public LangString startingName => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_starting", TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance().GetVString(rowOffset, 5));

	public LangString unlockDesc => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_starting", TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance().GetVString(rowOffset, 6));

	public string[] startingPic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance().GetVString(rowOffset, 7));

	public List<int> initialCharacter => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance().GetVString(rowOffset, 8));

	public int exCharAmonut => TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance().GetInt(rowOffset, 9);

	public int difficult => TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance().GetInt(rowOffset, 10);

	public int exCharAdd => TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance().GetInt(rowOffset, 11);

	public List<int> effect => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance().GetVString(rowOffset, 12));

	public List<LangString> startingDesc => Singleton<TableMgr>.Instance.GetListLangStr("game_events_cul_starting", TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance().GetVString(rowOffset, 13));

	public List<LangString> startingDesc2 => Singleton<TableMgr>.Instance.GetListLangStr("game_events_cul_starting", TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance().GetVString(rowOffset, 14));

	public List<int> lockCharacter => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance().GetVString(rowOffset, 15));

	public List<int> storyId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance().GetVString(rowOffset, 16));

	public List<List<int>> stroycondition => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance().GetVString(rowOffset, 17));

	public static bool operator ==(TDGameEventsCulStarting left, TDGameEventsCulStarting right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCulStarting left, TDGameEventsCulStarting right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCulStarting? left, TDGameEventsCulStarting? right)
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

	public static bool operator !=(TDGameEventsCulStarting? left, TDGameEventsCulStarting? right)
	{
		return !(left == right);
	}
}
