public class SkillStatus106 : BaseSkillStatus
{
	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		if (Target.model.TacticsSkill != null)
		{
			for (int i = 0; i < Target.model.TacticsSkill.Count; i++)
			{
				int iD = Target.model.TacticsSkill.get_Item(i).ID;
				PassiveSkillCtrl passiveSkill = Target.skillCtrl.GetPassiveSkill(iD);
				passiveSkill.Pause(performData);
			}
		}
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		if (Target.model.TacticsSkill != null)
		{
			for (int i = 0; i < Target.model.TacticsSkill.Count; i++)
			{
				int iD = Target.model.TacticsSkill.get_Item(i).ID;
				PassiveSkillCtrl passiveSkill = Target.skillCtrl.GetPassiveSkill(iD);
				passiveSkill.Continue(performData);
			}
		}
	}
}
