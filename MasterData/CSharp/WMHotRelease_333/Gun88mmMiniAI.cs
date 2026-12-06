public class Gun88mmMiniAI : BaseAI
{
	protected override void AddSpecialState()
	{
		base.AddSpecialState();
		AIAddState(AIState.AISearchState, typeof(Gun88mmMiniSearchState));
	}
}
