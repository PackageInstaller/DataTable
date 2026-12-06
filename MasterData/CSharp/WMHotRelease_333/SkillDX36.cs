public class SkillDX36 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		SkillDX36_StrategyPointBuff skillDX36_StrategyPointBuff = new SkillDX36_StrategyPointBuff(_gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(skillDX36_StrategyPointBuff);
		skillDX36_StrategyPointBuff.Execute(performData);
	}
}
