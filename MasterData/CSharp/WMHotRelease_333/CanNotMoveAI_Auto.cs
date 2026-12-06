public class CanNotMoveAI_Auto : BaseAI
{
	protected override void AddSpecialState()
	{
		base.AddSpecialState();
		AIAddState(AIState.AISearchState, typeof(CanNotMoveAISearchState_Auto));
	}

	public override void ShowSelectGrid()
	{
		_unit.ShowMainAttackRange();
	}
}
