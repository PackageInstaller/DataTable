public class EnemyAI_OnlyAttackBack : EnemyBaseAI
{
	protected override void AddSpecialState()
	{
		base.AddSpecialState();
		AIAddState(AIState.AISearchState, typeof(EnemyAIOnlyAttackBackSearchState));
	}
}
