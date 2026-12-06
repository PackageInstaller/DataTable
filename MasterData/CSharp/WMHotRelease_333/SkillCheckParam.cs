using System.Collections.Generic;

public class SkillCheckParam : IParam
{
	public BaseUnitCtrl Attacker;

	public SkillInfo SkillInfo;

	public List<MapGridItemCtrl> SkillGridTargets;

	public List<BaseUnitCtrl> SkillTargets;

	public bool TriggerFirstStrike;

	public GridVector hitPos;
}
