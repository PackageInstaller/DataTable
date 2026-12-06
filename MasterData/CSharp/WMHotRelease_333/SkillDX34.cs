public class SkillDX34 : GridBaseSkillCtrl
{
	public override void Start(PerformData performData, GridVector pos, string effectId)
	{
		base.Start(performData, pos, effectId);
		EnemyBornPointBuff enemyBornPointBuff = new EnemyBornPointBuff(_effectParam, _gridCtrl);
		_gridCtrl.BuffContainer.OnlyAddBuff(enemyBornPointBuff);
		enemyBornPointBuff.Execute(performData);
	}
}
