using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameEvents
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetInt(rowOffset, 0);

	public int show => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("game_events", TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 2));

	public int type => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetInt(rowOffset, 3);

	public int sort => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetInt(rowOffset, 4);

	public int systemId => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetInt(rowOffset, 5);

	public int unlockShow => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetInt(rowOffset, 6);

	public string preShowCondition => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString preShowConditionVStr => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 7);

	public string quickUnlock => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString quickUnlockVStr => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 8);

	public int quickUnlockTips => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetInt(rowOffset, 9);

	public string condition => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString conditionVStr => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 10);

	public List<LangString> lockText => Singleton<TableMgr>.Instance.GetListLangStr("game_events", TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 11));

	public List<int> lockJump => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 12));

	public string eventClosed => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 13).value;

	public VString eventClosedVStr => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 13);

	public int closedTipsEmailId => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetInt(rowOffset, 14);

	public int guideTaskId => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetInt(rowOffset, 15);

	public int endTaskId => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetInt(rowOffset, 16);

	public int filterMarkId => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetInt(rowOffset, 17);

	public int commonJump => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetInt(rowOffset, 18);

	public string[] tabBg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 19));

	public string[] tabImg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 20));

	public string[] typeIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 21));

	public int endShowType => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetInt(rowOffset, 22);

	public int timelimit => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetInt(rowOffset, 23);

	public LangString fakeTime => Singleton<TableMgr>.Instance.GetLangStr("game_events", TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 24));

	public int autoWindow => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetInt(rowOffset, 25);

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("game_events", TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 26));

	public List<int> dropList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 27));

	public string rewardShow => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 28).value;

	public VString rewardShowVStr => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 28);

	public int help => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetInt(rowOffset, 29);

	public string[] eventKV => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 30));

	public string[] eventTittle => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 31));

	public bool eventShare => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetBool(rowOffset, 32);

	public string[] eventShareQR => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 33));

	public int eventShareDrop => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetInt(rowOffset, 34);

	public int currencyid => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetInt(rowOffset, 35);

	public int ptShopId => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetInt(rowOffset, 36);

	public int ptCurrencyId => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetInt(rowOffset, 37);

	public int ptCurrencyMax => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetInt(rowOffset, 38);

	public List<List<int>> param => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 39));

	public int loopType => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetInt(rowOffset, 40);

	public int loopInterval => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetInt(rowOffset, 41);

	public int loopTime => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetInt(rowOffset, 42);

	public string[] rewardShowIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 43));

	public LangString rewardShowTips => Singleton<TableMgr>.Instance.GetLangStr("game_events", TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 44));

	public string[] buttonIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 45));

	public string[] ptShopIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 46));

	public LangString ptShopName => Singleton<TableMgr>.Instance.GetLangStr("game_events", TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 47));

	public string[] taskIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 48));

	public LangString taskName => Singleton<TableMgr>.Instance.GetLangStr("game_events", TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 49));

	public int taskJump => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetInt(rowOffset, 50);

	public string[] paramIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 51));

	public LangString paramName => Singleton<TableMgr>.Instance.GetLangStr("game_events", TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 52));

	public int paramJump => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetInt(rowOffset, 53);

	public string timeRGB => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 54).value;

	public VString timeRGBVStr => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 54);

	public string decRGB => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 55).value;

	public VString decRGBVStr => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 55);

	public string rewardShowRGB => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 56).value;

	public VString rewardShowRGBVStr => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 56);

	public string jumpRGB => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 57).value;

	public VString jumpRGBVStr => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 57);

	public string ptTaskRGB => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 58).value;

	public VString ptTaskRGBVStr => TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetInstance().GetVString(rowOffset, 58);

	public static bool operator ==(TDGameEvents left, TDGameEvents right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEvents left, TDGameEvents right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEvents? left, TDGameEvents? right)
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

	public static bool operator !=(TDGameEvents? left, TDGameEvents? right)
	{
		return !(left == right);
	}
}
