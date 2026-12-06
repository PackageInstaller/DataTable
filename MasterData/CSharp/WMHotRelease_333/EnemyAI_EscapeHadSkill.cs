public class EnemyAI_EscapeHadSkill : EnemyBaseAI
{
	public GridVector EscapeTarget { get; protected set; }

	protected override void InitAI(BaseUnitCtrl unitCtrl)
	{
		base.InitAI(unitCtrl);
	}

	protected override void AddSpecialState()
	{
		base.AddSpecialState();
		AIAddState(AIState.AISearchState, typeof(EnemyEscapeHadSkillAISearchState));
	}
}
