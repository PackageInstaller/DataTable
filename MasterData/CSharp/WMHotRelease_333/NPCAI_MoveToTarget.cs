public class NPCAI_MoveToTarget : BaseAI
{
	protected override void AddSpecialState()
	{
		AIAddState(AIState.AIIdleState);
		AIAddState(AIState.AISearchState, typeof(NPCMoveToTargetAISearchState));
		AIAddState(AIState.AITeleportState);
		AIAddState(AIState.AIStaticSelectState);
		AIAddState(AIState.AIVirtualMoveState);
		AIAddState(AIState.AIReadyAttackState);
	}
}
