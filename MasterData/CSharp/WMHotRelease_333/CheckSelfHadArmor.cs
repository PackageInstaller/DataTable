using System.Collections.Generic;

public class CheckSelfHadArmor : SkillPerformLogic
{
	private float _percent;

	public override void Init(SkillPerformData performData, BaseUnitCtrl unit)
	{
		base.Init(performData, unit);
		if (performData.SkillParam != null && performData.SkillParam.Length > 0)
		{
			_percent = (float)int.Parse(performData.SkillParam[0]) * 0.01f;
		}
		else
		{
			_percent = 0f;
		}
	}

	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		if ((float)(int)_unit.model.Armor <= _percent * (float)(int)_unit.model.MaxArmor)
		{
			return PerformData.NextPerform[0];
		}
		return PerformData.NextPerform[1];
	}
}
