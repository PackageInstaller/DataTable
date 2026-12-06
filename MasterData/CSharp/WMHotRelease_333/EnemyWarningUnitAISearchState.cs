using System.Collections.Generic;

public class EnemyWarningUnitAISearchState : EnemyBaseAISearchState
{
	private bool _isInWarning = true;

	public override void Begin(AIStateParam param)
	{
		base.Begin(param);
		Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchAttackTargets(_unit.model);
		if (dictionary.Count > 0)
		{
			BaseUnitCtrl minArmorAndMinHPAndMinDisTarget = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, dictionary);
			AIEventParam.SetAttackPerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget);
			_isInWarning = false;
			return;
		}
		if (((EnemyBaseAI)_ai).attackTendency == EnemyBaseAI.AttackTendency.Attack)
		{
			dictionary = FindTargetHelper.SearchWillAttackTargets(_unit.model);
			if (dictionary.Count > 0)
			{
				BaseUnitCtrl minArmorAndMinHPAndMinDisTarget2 = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, dictionary);
				AIEventParam.SetMoveAndAttackPerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget2, isMainWeapon: true);
				_isInWarning = false;
				return;
			}
			if (!_isInWarning)
			{
				List<BaseUnitCtrl> list = FindTargetHelper.SearchCanAttackTargetsInMap(_unit.model);
				if (list.Count > 0)
				{
					BaseUnitCtrl minArmorAndMinHPAndMinDisTarget3 = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, list);
					AIEventParam.SetMoveToGridPerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget3.model.pos);
					return;
				}
			}
		}
		AIEventParam.SetAIToActedAndOptinEnd(_unit);
	}
}
