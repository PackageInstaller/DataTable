using System.Collections.Generic;

public class BeforeSkillPerformParam : BattleStateEventParam
{
	public BaseUnitCtrl Attacker;

	public SkillInfo SkillInfo;

	public List<MapGridItemCtrl> SkillGridTargets;

	public List<BaseUnitCtrl> SkillTargets;

	public bool TriggerFirstStrike;
}
