public class KV2_Auto : EnemyBaseAI
{
	protected override void AddSpecialState()
	{
		base.AddSpecialState();
		AIAddState(AIState.AISearchState, typeof(EnemyAISearchState));
		AIAddState(AIState.AIExtraActionTeleportState, typeof(EnemyAISearchState));
	}

	public override bool CheckCanAttackBack()
	{
		if (!KV2AI.CheckHadAmmo(_unit))
		{
			return false;
		}
		return true;
	}
}
