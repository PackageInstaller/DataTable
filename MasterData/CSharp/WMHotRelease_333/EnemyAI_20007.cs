public class EnemyAI_20007 : EnemyBaseAI
{
	protected override void AddSpecialState()
	{
		base.AddSpecialState();
		AIAddState(AIState.AISearchState, typeof(Enemy20007AISearchState));
	}
}
