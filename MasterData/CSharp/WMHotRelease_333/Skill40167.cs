public class Skill40167 : PassiveSkillCtrl
{
	public override void Start(PerformData performData)
	{
		base.Start(performData);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		RawTriggerCommand.CreateAndExcute(performData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			_unit.SetImmuneSnowfield(immune: true);
		}
		else
		{
			_unit.SetImmuneSnowfield(immune: false);
		}
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			_unit.SetImmuneSnowfield(immune: false);
		}
		else
		{
			_unit.SetImmuneSnowfield(immune: true);
		}
	}

	public override void OnPause(PerformData performData)
	{
		RawRemoveBuffCommand.CreateAndExcute(performData, _unit, null, _skill.skBase.BuffData.get_Item(0).Id);
		RawTriggerCommand.CreateAndExcute(performData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 1, null, finishOnTrigger: false);
	}

	public override void OnContinue(PerformData performData)
	{
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		RawTriggerCommand.CreateAndExcute(performData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
	}

	public override void Clear()
	{
		base.Clear();
	}
}
