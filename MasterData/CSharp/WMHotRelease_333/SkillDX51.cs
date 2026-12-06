public class SkillDX51 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		SkillDX51_BattleFinishBuff skillDX51_BattleFinishBuff = new SkillDX51_BattleFinishBuff(_effectParam, _gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(skillDX51_BattleFinishBuff);
		skillDX51_BattleFinishBuff.Execute(performData);
	}
}
