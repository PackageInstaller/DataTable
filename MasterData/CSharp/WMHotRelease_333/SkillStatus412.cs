public class SkillStatus412 : BaseSkillStatus
{
	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		SPGSetupData battleData = BattleDataPool.Inst.GetBattleData<SPGSetupData>();
		battleData.Unit = Target;
		battleData.PreExcute();
		performData.AppendPerform(battleData);
		if (Target.model.CommandSkill != null)
		{
			ChangeActiveSkillData.RawChangeActiveSkillData(performData, Target, Target.model.CommandSkill.ID, 20101, refreshSkilCD: false, SkillMode.Command);
		}
	}
}
