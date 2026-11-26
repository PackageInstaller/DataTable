using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldObjPropertyTable : TDBaseTable<TDWorldObjPropertyTable, TDWorldObjProperty, int>
{
	protected override string tableName => "world_obj_property";

	protected override string fingerprint => "5d5689c3904e08adf2cec7d948c4a878";

	protected override void ClearExtend()
	{
	}

	protected override TDWorldObjProperty OnGenData(TDWorldObjProperty data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(35)
		{
			{ "id", 0 },
			{ "walkAnim", 1 },
			{ "runAnim", 2 },
			{ "walkSpeed", 3 },
			{ "runSpeed", 4 },
			{ "patrolRadius", 5 },
			{ "patrolHeight", 6 },
			{ "patrolInterval", 7 },
			{ "patrolMotionType", 8 },
			{ "patrolSpeedRatio", 9 },
			{ "IsAggressive", 10 },
			{ "chaseRadius", 11 },
			{ "chaseHeight", 12 },
			{ "escapeRadius", 13 },
			{ "escapeInnerRadius", 14 },
			{ "strongAlertRadius", 15 },
			{ "strongAlertHeight", 16 },
			{ "strongAlertAngle", 17 },
			{ "weakAlertRadius", 18 },
			{ "weakAlertHeight", 19 },
			{ "weakAlertAngle", 20 },
			{ "strongAlertValueEdge", 21 },
			{ "weakAlertValueEdge", 22 },
			{ "alertValueKeepTime", 23 },
			{ "alertValueCoolTime", 24 },
			{ "weakAlertValueAdd", 25 },
			{ "strongAlertValueAdd", 26 },
			{ "backStartAlertValueDel", 27 },
			{ "commonAlertValueDel", 28 },
			{ "leaveBattleTime", 29 },
			{ "traceFailureRadius", 30 },
			{ "visionDistance", 31 },
			{ "warningDistance", 32 },
			{ "alertStateType", 33 },
			{ "characterState", 34 }
		};
	}
}
