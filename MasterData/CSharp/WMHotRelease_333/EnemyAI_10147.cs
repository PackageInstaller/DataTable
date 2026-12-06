public class EnemyAI_10147 : EnemyBaseAI
{
	protected override void AddSpecialState()
	{
		base.AddSpecialState();
		AIAddState(AIState.AISearchState, typeof(EnemyAI_10147SearchState));
	}
}
