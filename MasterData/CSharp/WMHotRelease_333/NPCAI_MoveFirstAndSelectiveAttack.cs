public class NPCAI_MoveFirstAndSelectiveAttack : BaseAI
{
	protected override void AddSpecialState()
	{
		base.AddSpecialState();
		AIAddState(AIState.AISearchState, typeof(NPCAI_MoveFirstAndSelectiveAttackAISearchState));
	}
}
