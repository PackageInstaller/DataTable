using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsFollow
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsFollowTable, TDGameEventsFollow, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDGameEventsFollowTable, TDGameEventsFollow, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("game_events_follow", TDBaseTable<TDGameEventsFollowTable, TDGameEventsFollow, int>.GetInstance().GetVString(rowOffset, 2));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsFollowTable, TDGameEventsFollow, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString sdk => Singleton<TableMgr>.Instance.GetLangStr("game_events_follow", TDBaseTable<TDGameEventsFollowTable, TDGameEventsFollow, int>.GetInstance().GetVString(rowOffset, 4));

	public string followBlack => TDBaseTable<TDGameEventsFollowTable, TDGameEventsFollow, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString followBlackVStr => TDBaseTable<TDGameEventsFollowTable, TDGameEventsFollow, int>.GetInstance().GetVString(rowOffset, 5);

	public List<List<string>> GetBlackList()
	{
		return Singleton<TableMgr>.Instance.GetListListStr(followBlackVStr);
	}

	public static bool operator ==(TDGameEventsFollow left, TDGameEventsFollow right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsFollow left, TDGameEventsFollow right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsFollow? left, TDGameEventsFollow? right)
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

	public static bool operator !=(TDGameEventsFollow? left, TDGameEventsFollow? right)
	{
		return !(left == right);
	}
}
