public class EnemyAI_Normal : EnemyBaseAI
{
	protected override void AddSpecialState()
	{
		base.AddSpecialState();
		AIAddState(AIState.AISearchState, typeof(EnemyAISearchState));
	}
}
