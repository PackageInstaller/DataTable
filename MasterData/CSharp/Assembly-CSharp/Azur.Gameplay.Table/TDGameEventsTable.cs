using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsTable : TDBaseTable<TDGameEventsTable, TDGameEvents, int>
{
	protected override string tableName => "game_events";

	protected override string fingerprint => "6edeef9cda77cd59c65896cc8670b855";

	protected override TDGameEvents OnGenData(TDGameEvents data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(59)
		{
			{ "id", 0 },
			{ "show", 1 },
			{ "name", 2 },
			{ "type", 3 },
			{ "sort", 4 },
			{ "systemId", 5 },
			{ "unlockShow", 6 },
			{ "preShowCondition", 7 },
			{ "quickUnlock", 8 },
			{ "quickUnlockTips", 9 },
			{ "condition", 10 },
			{ "lockText", 11 },
			{ "lockJump", 12 },
			{ "eventClosed", 13 },
			{ "closedTipsEmailId", 14 },
			{ "guideTaskId", 15 },
			{ "endTaskId", 16 },
			{ "filterMarkId", 17 },
			{ "commonJump", 18 },
			{ "tabBg", 19 },
			{ "tabImg", 20 },
			{ "typeIcon", 21 },
			{ "endShowType", 22 },
			{ "timelimit", 23 },
			{ "fakeTime", 24 },
			{ "autoWindow", 25 },
			{ "desc", 26 },
			{ "dropList", 27 },
			{ "rewardShow", 28 },
			{ "help", 29 },
			{ "eventKV", 30 },
			{ "eventTittle", 31 },
			{ "eventShare", 32 },
			{ "eventShareQR", 33 },
			{ "eventShareDrop", 34 },
			{ "currencyid", 35 },
			{ "ptShopId", 36 },
			{ "ptCurrencyId", 37 },
			{ "ptCurrencyMax", 38 },
			{ "param", 39 },
			{ "loopType", 40 },
			{ "loopInterval", 41 },
			{ "loopTime", 42 },
			{ "rewardShowIcon", 43 },
			{ "rewardShowTips", 44 },
			{ "buttonIcon", 45 },
			{ "ptShopIcon", 46 },
			{ "ptShopName", 47 },
			{ "taskIcon", 48 },
			{ "taskName", 49 },
			{ "taskJump", 50 },
			{ "paramIcon", 51 },
			{ "paramName", 52 },
			{ "paramJump", 53 },
			{ "timeRGB", 54 },
			{ "decRGB", 55 },
			{ "rewardShowRGB", 56 },
			{ "jumpRGB", 57 },
			{ "ptTaskRGB", 58 }
		};
	}
}
