public class EnmeyAI_WarningUnit : EnemyBaseAI
{
	protected override void AddSpecialState()
	{
		base.AddSpecialState();
		AIAddState(AIState.AISearchState, typeof(EnemyWarningUnitAISearchState));
	}
}
