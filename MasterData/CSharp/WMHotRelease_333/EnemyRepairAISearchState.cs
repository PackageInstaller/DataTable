using System.Collections.Generic;

public class EnemyRepairAISearchState : EnemyBaseAISearchState
{
	public override void Begin(AIStateParam param)
	{
		base.Begin(param);
		if (TryIssueSkill())
		{
			return;
		}
		List<BaseUnitCtrl> allAliveEnemy = UnitManager.Inst.GetAllAliveEnemy(_unit.model.unitForce);
		GridVector gridVector = null;
		for (int i = 0; i < _unit.model.curWalkablePos.Count; i++)
		{
			GridVector gridVector2 = _unit.model.curWalkablePos.get_Item(i);
			bool flag = true;
			for (int j = 0; j < allAliveEnemy.Count; j++)
			{
				if (allAliveEnemy.get_Item(j).IsTargetPosInAttack(gridVector2))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				gridVector = gridVector2;
				break;
			}
		}
		if (gridVector != null)
		{
			AIEventParam.SetMoveToGridPerformProcessParam(_unit, gridVector);
			return;
		}
		Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchAttackTargets(_unit.model);
		if (dictionary.Count > 0)
		{
			BaseUnitCtrl minArmorAndMinHPAndMinDisTarget = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, dictionary);
			AIEventParam.SetAttackPerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget);
			return;
		}
		if (((EnemyBaseAI)_ai).attackTendency == EnemyBaseAI.AttackTendency.Attack)
		{
			dictionary = FindTargetHelper.SearchWillAttackTargets(_unit.model);
			if (dictionary.Count > 0)
			{
				BaseUnitCtrl minArmorAndMinHPAndMinDisTarget2 = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, dictionary);
				AIEventParam.SetMoveAndAttackPerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget2, isMainWeapon: true);
				return;
			}
			List<BaseUnitCtrl> allAliveUnitByTypeWithoutSelf = UnitManager.Inst.GetAllAliveUnitByTypeWithoutSelf(_unit.model.unitForce, _unit.model.dynamicId);
			if (allAliveUnitByTypeWithoutSelf.Count > 0)
			{
				BaseUnitCtrl minArmorAndMinDisTarget = FindTargetHelper.GetMinArmorAndMinDisTarget(_unit.model, allAliveUnitByTypeWithoutSelf);
				AIEventParam.SetMovePerformProcessParam(_unit, minArmorAndMinDisTarget);
				return;
			}
		}
		AIEventParam.SetAIToActedAndOptinEnd(_unit);
	}
}
