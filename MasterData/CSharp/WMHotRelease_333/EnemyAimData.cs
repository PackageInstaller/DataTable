public class EnemyAimData : BattlePerformData
{
	public BaseUnitCtrl target;

	public BaseUnitCtrl attacker;

	public EnemyAimData()
	{
		HadDuration = true;
	}

	public override void OnPerform()
	{
		target.SetAttackSelectState(select: true, attacker, attackBack: false, target.view.GetViewPos());
		WMTimer.Delay(Define.AttackSignDurationForEnemy, () =>
		{
			target.SetAttackSelectState(select: false, null, attackBack: false, GridVector.zero);
			HadDuration = false;
		});
	}

	public override void Clear()
	{
		base.Clear();
		target = null;
		HadDuration = true;
		attacker = null;
	}
}
