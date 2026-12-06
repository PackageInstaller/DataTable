public class NPCAI_MoveFirst : BaseAI
{
	protected override void AddSpecialState()
	{
		AIAddState(AIState.AIIdleState);
		AIAddState(AIState.AISearchState, typeof(NPCMoveFirstAISearchState));
		AIAddState(AIState.AITeleportState);
		AIAddState(AIState.AIStaticSelectState);
		AIAddState(AIState.AIVirtualMoveState);
		AIAddState(AIState.AIReadyAttackState);
	}
}
