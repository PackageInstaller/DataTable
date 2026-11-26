using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSkillsubLogicTable : TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>
{
	protected override string tableName => "skillsub_logic";

	protected override string fingerprint => "99094b142b120cae87f4ae48c5e2223a";

	protected override void ClearExtend()
	{
	}

	protected override TDSkillsubLogic OnGenData(TDSkillsubLogic data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(67)
		{
			{ "skillId", 0 },
			{ "skillLogicType", 1 },
			{ "skillTag", 2 },
			{ "petSkillLogicTag", 3 },
			{ "skillValidityCondition", 4 },
			{ "cleanupElementsOnSkillEnd", 5 },
			{ "kiBoAttackSp", 6 },
			{ "kiBoInitialSp", 7 },
			{ "kiBoSpMax", 8 },
			{ "kiBoCoolDownDefault", 9 },
			{ "kiBoVersusCoolDown", 10 },
			{ "coolDown", 11 },
			{ "mountCoolDown", 12 },
			{ "rndCoolDownMax", 13 },
			{ "coolDownHint", 14 },
			{ "coolDownCount", 15 },
			{ "coolDownDefault", 16 },
			{ "rndCoolDownDefaultMax", 17 },
			{ "coolDownCountDefault", 18 },
			{ "spCost", 19 },
			{ "startSkillListShape", 20 },
			{ "startSkillListParameter", 21 },
			{ "startSkillListOffset", 22 },
			{ "targetType", 23 },
			{ "battleLockPriority", 24 },
			{ "worldLockPriority", 25 },
			{ "lockCondition", 26 },
			{ "lockRange", 27 },
			{ "lockRangeAngle", 28 },
			{ "lockAlertRange", 29 },
			{ "lockAngle", 30 },
			{ "lockTargetSortType", 31 },
			{ "worldLockRange", 32 },
			{ "worldLockRangeAngle", 33 },
			{ "worldLockAngle", 34 },
			{ "allowSprint", 35 },
			{ "sprintMin", 36 },
			{ "sprintMax", 37 },
			{ "directionType", 38 },
			{ "indicator", 39 },
			{ "indicatorValue", 40 },
			{ "conditionType", 41 },
			{ "conditionValue", 42 },
			{ "inputTriggerType", 43 },
			{ "holdTriggerTime", 44 },
			{ "priority", 45 },
			{ "castPriority", 46 },
			{ "castPriorityWeight", 47 },
			{ "attackCheckMinDirection", 48 },
			{ "attackCheckMaxDirection", 49 },
			{ "attackCheckAngleL", 50 },
			{ "attackCheckAngleR", 51 },
			{ "useDirection", 52 },
			{ "selfCDGroup", 53 },
			{ "selfCD", 54 },
			{ "publicCDGroup", 55 },
			{ "publicCD", 56 },
			{ "GCD", 57 },
			{ "aiToken", 58 },
			{ "aiTokenResetCD", 59 },
			{ "aiTokenType", 60 },
			{ "petWorkPos", 61 },
			{ "emotionIndex", 62 },
			{ "streamLoadPriority", 63 },
			{ "kiboNestCoopScale", 64 },
			{ "NestCoopIgnoreEntity", 65 },
			{ "lockAlertRangeY", 66 }
		};
	}
}
