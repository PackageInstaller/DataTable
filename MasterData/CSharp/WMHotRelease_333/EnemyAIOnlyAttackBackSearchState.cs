public class EnemyAIOnlyAttackBackSearchState : EnemyBaseAISearchState
{
	public override void Begin(AIStateParam param)
	{
		base.Begin(param);
		AIEventParam.SetAIToActedAndOptinEnd(_unit);
	}
}
