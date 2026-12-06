using System.Collections.Generic;

public class SkillPerformLogic
{
	protected BaseUnitCtrl _unit;

	public SkillPerformData PerformData;

	public virtual void Init(SkillPerformData data, BaseUnitCtrl unit)
	{
		_unit = unit;
		PerformData = data;
	}

	public virtual string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		return "-1";
	}

	public virtual string CreatePerform(PerformData data, List<MapGridItemCtrl> targets)
	{
		return "-1";
	}
}
