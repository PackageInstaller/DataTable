public class EnemyAI_SPG : EnemyBaseAI, ISPGMode
{
	public const int WaitForCancelSetupRound = 2;

	public int noTargetInSetupDuration;

	private SelfPropelledArtilleryMode _mode;

	public SelfPropelledArtilleryMode GetSPGMode()
	{
		return _mode;
	}

	public void SetSPGMode(SelfPropelledArtilleryMode mode)
	{
		_mode = mode;
	}

	protected override void AddSpecialState()
	{
		base.AddSpecialState();
		AIAddState(AIState.AISearchState, typeof(SPG_AISearchState));
	}

	public override void ShowSelectGrid()
	{
		if (_mode == SelfPropelledArtilleryMode.Move)
		{
			_unit.ShowWalkableGrids();
			return;
		}
		_unit.ShowMainAttackRange();
		UnitSignCtrl.inst.SetCanBeAttackUnitsHPBarState(show: true);
	}
}
