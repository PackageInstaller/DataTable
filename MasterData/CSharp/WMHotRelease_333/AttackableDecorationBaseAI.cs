public class AttackableDecorationBaseAI : EnemyBaseAI
{
	protected override void AddSpecialState()
	{
		base.AddSpecialState();
		AIAddState(AIState.AISearchState, typeof(AttackableDecorationSearchState));
	}
}
