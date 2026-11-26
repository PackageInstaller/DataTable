using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Table;

public static class TDWorldObjPropertyExtend
{
	public static void InitPropertyBoard(this TDWorldObjProperty td, WorldProperty propertyBoard)
	{
		if (propertyBoard != null)
		{
			propertyBoard.SetProperty("hateValue", 0);
			propertyBoard.SetProperty("walkAnim", td.walkAnim);
			propertyBoard.SetProperty("runAnim", td.runAnim);
			propertyBoard.SetProperty("baseWalkSpeed", td.walkSpeed);
			propertyBoard.SetProperty("baseRunSpeed", td.runSpeed);
			propertyBoard.SetProperty("patrolRadius", td.patrolRadius);
			propertyBoard.SetProperty("patrolHeight", td.patrolHeight);
			propertyBoard.SetProperty("patrolSpeed", td.patrolSpeedRatio);
			propertyBoard.SetProperty("patrolInterval", td.patrolInterval);
			propertyBoard.SetProperty("patrolMotion", td.patrolMotionType);
			propertyBoard.SetProperty("chaseRadius", td.chaseRadius);
			propertyBoard.SetProperty("chaseHeight", td.chaseHeight);
			propertyBoard.SetProperty("escapeRadius", td.escapeRadius);
			propertyBoard.SetProperty("escapeInnerRadius", td.escapeInnerRadius);
			propertyBoard.SetProperty("strongAlertRadius", td.strongAlertRadius);
			propertyBoard.SetProperty("strongAlertHeight", td.strongAlertHeight);
			propertyBoard.SetProperty("strongAlertAngle", td.strongAlertAngle);
			propertyBoard.SetProperty("weakAlertRadius", td.weakAlertRadius);
			propertyBoard.SetProperty("weakAlertHeight", td.weakAlertHeight);
			propertyBoard.SetProperty("weakAlertAngle", td.weakAlertAngle);
			propertyBoard.SetProperty("strongAlertValueEdge", td.strongAlertValueEdge);
			propertyBoard.SetProperty("weakAlertValueEdge", td.weakAlertValueEdge);
			propertyBoard.SetProperty("alertValueKeepTime", td.alertValueKeepTime);
			propertyBoard.SetProperty("alertValueCoolTime", td.alertValueCoolTime);
			propertyBoard.SetProperty("weakAlertValueAdd", td.weakAlertValueAdd);
			propertyBoard.SetProperty("strongAlertValueAdd", td.strongAlertValueAdd);
			propertyBoard.SetProperty("backStartAlertValueDel", td.backStartAlertValueDel);
			propertyBoard.SetProperty("commonAlertValueDel", td.commonAlertValueDel);
			propertyBoard.SetProperty("leaveBattleTime", td.leaveBattleTime);
			propertyBoard.SetProperty("traceFailureRadius", td.traceFailureRadius);
			propertyBoard.SetProperty("visionDistance", td.visionDistance);
			propertyBoard.SetProperty("warningDistance", td.warningDistance);
			propertyBoard.SetProperty("alertStateType", td.alertStateType);
			propertyBoard.SetProperty("characterState", td.characterState);
		}
	}
}
