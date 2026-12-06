using System.Collections.Generic;

public class EnemyAISearchState : EnemyBaseAISearchState
{
	public override void Begin(AIStateParam param)
	{
		base.Begin(param);
		if (TryEscape() || AttackFirstTarget(checkMoveUseSkill: true) || TryIssueSkill())
		{
			return;
		}
		if (_unit.model.isBigUnit)
		{
			Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchAttackTargets(_unit.model);
			if (dictionary.Count > 0)
			{
				BaseUnitCtrl minArmorAndMinHPAndMinDisTarget = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, dictionary);
				AIEventParam.SetAttackPerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget);
				return;
			}
		}
		else
		{
			Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchWillAttackTargets(_unit.model);
			if (dictionary.Count > 0)
			{
				BaseUnitCtrl minArmorAndMinHPAndMinDisTarget2 = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, dictionary);
				GridVector walkablePosByMainWeapon = _unit.GetWalkablePosByMainWeapon(minArmorAndMinHPAndMinDisTarget2);
				if (walkablePosByMainWeapon != null && !walkablePosByMainWeapon.IsInvalid)
				{
					AIEventParam.SetMoveAndAttackPerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget2, isMainWeapon: true);
					return;
				}
			}
		}
		if (((EnemyBaseAI)_ai).attackTendency == EnemyBaseAI.AttackTendency.Attack)
		{
			List<BaseUnitCtrl> list = FindTargetHelper.SearchCanAttackTargetsInMap(_unit.model);
			if (list.Count > 0)
			{
				BaseUnitCtrl minArmorAndMinHPAndMinDisTarget3 = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, list);
				AIEventParam.SetMovePerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget3);
				return;
			}
		}
		AIEventParam.SetAIToActedAndOptinEnd(_unit);
	}
}
