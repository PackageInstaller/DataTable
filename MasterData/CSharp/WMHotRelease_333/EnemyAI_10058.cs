public class EnemyAI_10058 : EnemyBaseAI
{
	protected override void AddSpecialState()
	{
		base.AddSpecialState();
		AIAddState(AIState.AISearchState, typeof(Enemy10058AISearchState));
	}
}
