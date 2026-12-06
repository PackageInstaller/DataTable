using System.Collections.Generic;

public class KV2AISearchState : AISearchState_Auto
{
	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		_unit.model.RefreshAllWalkAndAttackPos();
		if (_unit.model.AttackDisabled)
		{
			AIEventParam.SetAIToActedAndOptinEnd(_unit);
		}
		else
		{
			if (TryIssueSkill())
			{
				return;
			}
			Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchWillAttackTargets(_unit.model);
			if (dictionary.Count > 0)
			{
				BaseUnitCtrl minArmorAndMinHPAndMinDisTarget = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, dictionary);
				GridVector walkablePosByMainWeapon = _unit.GetWalkablePosByMainWeapon(minArmorAndMinHPAndMinDisTarget);
				if (walkablePosByMainWeapon != null && !walkablePosByMainWeapon.IsInvalid)
				{
					if (!KV2AI.CheckHadAmmo(_unit))
					{
						AIEventParam.SetMoveToGridPerformProcessParam(_unit, walkablePosByMainWeapon);
					}
					else
					{
						AIEventParam.SetMoveAndAttackPerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget, isMainWeapon: true);
					}
					return;
				}
			}
			List<BaseUnitCtrl> list = FindTargetHelper.SearchCanAttackTargetsInMap(_unit.model);
			if (list.Count > 0)
			{
				BaseUnitCtrl minArmorAndMinHPAndMinDisTarget2 = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, list);
				AIEventParam.SetMovePerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget2);
			}
			else
			{
				AIEventParam.SetAIToActedAndOptinEnd(_unit);
			}
		}
	}
}
