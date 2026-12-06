public class SkillDX41 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(_gridCtrl.curUnit.dynamicId);
		EnemyChaseUnitStandbyBuff enemyChaseUnitStandbyBuff = new EnemyChaseUnitStandbyBuff(int.Parse(_effectParam), unitCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(enemyChaseUnitStandbyBuff);
		enemyChaseUnitStandbyBuff.Execute(performData);
	}
}
