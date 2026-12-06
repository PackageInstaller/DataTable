public class EnemyAI_AirBomber : EnemyBaseAI
{
	protected override void AddSpecialState()
	{
		base.AddSpecialState();
		AIAddState(AIState.AISearchState, typeof(EnemyAirBomberAISearchState));
	}
}
