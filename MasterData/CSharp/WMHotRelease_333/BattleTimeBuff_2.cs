public class BattleTimeBuff_2 : BaseSkillStatus
{
	private const int AttackRangeSub = 1;

	private const int FieldOfViewSub = 1;

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		Enable();
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		Disable();
	}

	private void Enable()
	{
		Target.model.SignCannotRevertAttackRange(-1);
		Target.model.FieldOfViewChange(-1);
		Target.model.AttackRangeChange(-1);
	}

	private void Disable()
	{
		Target.model.SignCannotRevertAttackRange(1);
		Target.model.FieldOfViewChange(1);
		Target.model.AttackRangeChange(1);
	}
}
