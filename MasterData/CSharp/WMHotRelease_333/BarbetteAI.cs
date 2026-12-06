public class BarbetteAI : BaseAI
{
	protected override void AddSpecialState()
	{
		base.AddSpecialState();
		AIAddState(AIState.AISearchState, typeof(BarbetteSearchState));
	}
}
