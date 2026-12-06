public class SkillDX46 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		EnemyBornPointBuffV2 enemyBornPointBuffV = new EnemyBornPointBuffV2(_effectParam, _gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(enemyBornPointBuffV);
		enemyBornPointBuffV.Execute(performData);
	}
}
