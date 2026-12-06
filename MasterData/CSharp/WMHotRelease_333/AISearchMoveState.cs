using System.Collections.Generic;

public class AISearchMoveState : EnemyBaseAISearchState
{
	public override void Begin(AIStateParam param)
	{
		base.Begin(param);
		BaseUnitCtrl minArmorAndMinHPAndMinDisTarget;
		if (((EnemyBaseAI)_ai).attackTendency == EnemyBaseAI.AttackTendency.Attack)
		{
			List<BaseUnitCtrl> targets = FindTargetHelper.SearchCanAttackTargetsInMap(_unit.model);
			minArmorAndMinHPAndMinDisTarget = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, targets);
		}
		else
		{
			Dictionary<int, BaseUnitCtrl> targetsDic = FindTargetHelper.SearchWillAttackTargets(_unit.model);
			minArmorAndMinHPAndMinDisTarget = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, targetsDic);
		}
		if (minArmorAndMinHPAndMinDisTarget != null)
		{
			WMInt moveValue = _unit.model.MoveValue;
			bool flag = param.intParam > 0;
			if (flag)
			{
				int intParam = param.intParam;
				_unit.model.SetDynamic(AttributeType.MoveValue, intParam);
			}
			AIEventParam.SetMovePerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget, setActed: false);
			if (flag)
			{
				_unit.model.SetDynamic(AttributeType.MoveValue, moveValue);
			}
		}
		else
		{
			AIEventParam.SetAIToActedAndOptinEnd(_unit);
		}
	}
}
