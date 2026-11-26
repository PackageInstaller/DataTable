using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEventsCulEvent
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsCulEventTable, TDGameEventsCulEvent, int>.GetInstance().GetInt(rowOffset, 0);

	public int systemId => TDBaseTable<TDGameEventsCulEventTable, TDGameEventsCulEvent, int>.GetInstance().GetInt(rowOffset, 1);

	public int eventType => TDBaseTable<TDGameEventsCulEventTable, TDGameEventsCulEvent, int>.GetInstance().GetInt(rowOffset, 2);

	public string unlockCondition => TDBaseTable<TDGameEventsCulEventTable, TDGameEventsCulEvent, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString unlockConditionVStr => TDBaseTable<TDGameEventsCulEventTable, TDGameEventsCulEvent, int>.GetInstance().GetVString(rowOffset, 3);

	public int postype => TDBaseTable<TDGameEventsCulEventTable, TDGameEventsCulEvent, int>.GetInstance().GetInt(rowOffset, 4);

	public LangString eventName => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_event", TDBaseTable<TDGameEventsCulEventTable, TDGameEventsCulEvent, int>.GetInstance().GetVString(rowOffset, 5));

	public int heroId => TDBaseTable<TDGameEventsCulEventTable, TDGameEventsCulEvent, int>.GetInstance().GetInt(rowOffset, 6);

	public int randweight => TDBaseTable<TDGameEventsCulEventTable, TDGameEventsCulEvent, int>.GetInstance().GetInt(rowOffset, 7);

	public LangString eventDesc => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_event", TDBaseTable<TDGameEventsCulEventTable, TDGameEventsCulEvent, int>.GetInstance().GetVString(rowOffset, 8));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsCulEventTable, TDGameEventsCulEvent, int>.GetInstance().GetVString(rowOffset, 9));

	public string[] pic => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsCulEventTable, TDGameEventsCulEvent, int>.GetInstance().GetVString(rowOffset, 10));

	public int posX => TDBaseTable<TDGameEventsCulEventTable, TDGameEventsCulEvent, int>.GetInstance().GetInt(rowOffset, 11);

	public int posY => TDBaseTable<TDGameEventsCulEventTable, TDGameEventsCulEvent, int>.GetInstance().GetInt(rowOffset, 12);

	public int repeattime => TDBaseTable<TDGameEventsCulEventTable, TDGameEventsCulEvent, int>.GetInstance().GetInt(rowOffset, 13);

	public int duration => TDBaseTable<TDGameEventsCulEventTable, TDGameEventsCulEvent, int>.GetInstance().GetInt(rowOffset, 14);

	public LangString iconName => Singleton<TableMgr>.Instance.GetLangStr("game_events_cul_event", TDBaseTable<TDGameEventsCulEventTable, TDGameEventsCulEvent, int>.GetInstance().GetVString(rowOffset, 15));

	public int icontype => TDBaseTable<TDGameEventsCulEventTable, TDGameEventsCulEvent, int>.GetInstance().GetInt(rowOffset, 16);

	public static bool operator ==(TDGameEventsCulEvent left, TDGameEventsCulEvent right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCulEvent left, TDGameEventsCulEvent right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCulEvent? left, TDGameEventsCulEvent? right)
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

	public static bool operator !=(TDGameEventsCulEvent? left, TDGameEventsCulEvent? right)
	{
		return !(left == right);
	}
}
