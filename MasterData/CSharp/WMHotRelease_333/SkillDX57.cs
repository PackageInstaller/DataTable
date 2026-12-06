public class SkillDX57 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		SkillDX57_BattleFinishBuff skillDX57_BattleFinishBuff = new SkillDX57_BattleFinishBuff(_effectParam, _gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(skillDX57_BattleFinishBuff);
		skillDX57_BattleFinishBuff.Execute(performData);
	}
}
