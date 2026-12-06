public class Skill45064Buff : PassiveSkillCtrl
{
	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_unit.SetCanWalkOnTheSea(canWalkOnTheSea: true);
		_unit.SetImmuneSnowfield(immune: true);
	}

	public override void OnPause(PerformData performData)
	{
		RawTriggerCommand.CreateAndExcute(performData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
	}

	public override void OnContinue(PerformData performData)
	{
		RawTriggerCommand.CreateAndExcute(performData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 1, null, finishOnTrigger: false);
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			_unit.SetCanWalkOnTheSea(canWalkOnTheSea: false);
			_unit.SetImmuneSnowfield(immune: false);
		}
		else
		{
			_unit.SetCanWalkOnTheSea(canWalkOnTheSea: true);
			_unit.SetImmuneSnowfield(immune: true);
		}
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			_unit.SetCanWalkOnTheSea(canWalkOnTheSea: true);
			_unit.SetImmuneSnowfield(immune: true);
		}
		else
		{
			_unit.SetCanWalkOnTheSea(canWalkOnTheSea: false);
			_unit.SetImmuneSnowfield(immune: false);
		}
	}
}
