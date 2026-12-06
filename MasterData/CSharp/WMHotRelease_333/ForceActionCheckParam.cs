using System.Collections.Generic;

public class ForceActionCheckParam : IParam
{
	public PerformProcessType Type;

	public BaseUnitCtrl Attacker;

	public List<BaseUnitCtrl> Targets = new List<BaseUnitCtrl>();

	public List<MapGridItemCtrl> GridTargets = new List<MapGridItemCtrl>();

	public SkillInfo Skill;
}
