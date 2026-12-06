public class DecorationBaseAI : BaseAI
{
	protected override void AddSpecialState()
	{
		AIAddState(AIState.AIIdleState, typeof(DecorationIdleState));
		AIAddState(AIState.AIStaticSelectState, typeof(DecorationStaticSelectState));
	}

	public override void ShowSelectGrid()
	{
	}
}
