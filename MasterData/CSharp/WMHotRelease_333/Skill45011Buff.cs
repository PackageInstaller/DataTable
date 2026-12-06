public class Skill45011Buff : PassiveSkillCtrl
{
	public override void Start(PerformData performData)
	{
		base.Start(performData);
		for (int i = 0; i < _skill.skBase.BuffData.Count; i++)
		{
			RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(i));
		}
	}

	public override void OnPause(PerformData performData)
	{
		for (int i = 0; i < _skill.skBase.BuffData.Count; i++)
		{
			RawRemoveBuffCommand.CreateAndExcute(performData, _unit, null, _skill.skBase.BuffData.get_Item(i).Id);
		}
	}

	public override void OnContinue(PerformData performData)
	{
		for (int i = 0; i < _skill.skBase.BuffData.Count; i++)
		{
			RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(i));
		}
	}
}
