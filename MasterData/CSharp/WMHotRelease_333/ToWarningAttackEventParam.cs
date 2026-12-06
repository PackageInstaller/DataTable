using System.Collections.Generic;

public class ToWarningAttackEventParam : BattleStateEventParam
{
	public BaseUnitCtrl Attacker;

	public BaseUnitCtrl AttackTarget;

	public List<StatusData> StatusDataList;

	public SkillInfo SkillInfo;

	public int AttackCount;

	public string AttackTimelineName = string.Empty;
}
