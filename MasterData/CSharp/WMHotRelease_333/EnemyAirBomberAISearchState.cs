using System.Collections.Generic;

public class EnemyAirBomberAISearchState : EnemyBaseAISearchState
{
	public override void Begin(AIStateParam param)
	{
		base.Begin(param);
		if (TryIssueSkill())
		{
			return;
		}
		if (((EnemyBaseAI)_ai).attackTendency == EnemyBaseAI.AttackTendency.Attack)
		{
			List<BaseUnitCtrl> list = FindTargetHelper.SearchCanAttackTargetsInMap(_unit.model);
			if (list.Count > 0)
			{
				BaseUnitCtrl minDisTarget = FindTargetHelper.GetMinDisTarget(_unit.model, list);
				AIEventParam.SetMovePerformProcessParam(_unit, minDisTarget);
				return;
			}
		}
		AIEventParam.SetAIToActedAndOptinEnd(_unit);
	}
}
