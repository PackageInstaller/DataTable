using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsSubitem
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsSubitemTable, TDGameEventsSubitem, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDGameEventsSubitemTable, TDGameEventsSubitem, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("game_events_subitem", TDBaseTable<TDGameEventsSubitemTable, TDGameEventsSubitem, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("game_events_subitem", TDBaseTable<TDGameEventsSubitemTable, TDGameEventsSubitem, int>.GetInstance().GetVString(rowOffset, 3));

	public string subItem => TDBaseTable<TDGameEventsSubitemTable, TDGameEventsSubitem, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString subItemVStr => TDBaseTable<TDGameEventsSubitemTable, TDGameEventsSubitem, int>.GetInstance().GetVString(rowOffset, 4);

	public string reward => TDBaseTable<TDGameEventsSubitemTable, TDGameEventsSubitem, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString rewardVStr => TDBaseTable<TDGameEventsSubitemTable, TDGameEventsSubitem, int>.GetInstance().GetVString(rowOffset, 5);

	public int unlockTime => TDBaseTable<TDGameEventsSubitemTable, TDGameEventsSubitem, int>.GetInstance().GetInt(rowOffset, 6);

	public static bool operator ==(TDGameEventsSubitem left, TDGameEventsSubitem right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsSubitem left, TDGameEventsSubitem right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsSubitem? left, TDGameEventsSubitem? right)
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

	public static bool operator !=(TDGameEventsSubitem? left, TDGameEventsSubitem? right)
	{
		return !(left == right);
	}
}
