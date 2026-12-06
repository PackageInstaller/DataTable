public class AddSelfBuffOnBattleStart : PassiveSkillCtrl
{
	public override void Start(PerformData performData)
	{
		base.Start(performData);
		for (int i = 0; i < _skill.skBase.BuffData.Count; i++)
		{
			RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(i));
		}
	}
}
