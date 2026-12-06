public class AdvancedWarsUnitAI : EnemyBaseAI
{
	protected override void AddSpecialState()
	{
		base.AddSpecialState();
		AIAddState(AIState.AISearchState, typeof(AdvancedWarsAISearchState_Auto));
	}
}
