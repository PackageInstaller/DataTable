public class Skill45037 : PassiveSkillCtrl
{
	public override void Start(PerformData performData)
	{
		base.Start(performData);
		SPGSetupData battleData = BattleDataPool.Inst.GetBattleData<SPGSetupData>();
		battleData.Unit = _unit;
		battleData.PreExcute();
		performData.AppendPerform(battleData);
	}
}
