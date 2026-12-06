using System.Collections.Generic;

public class AITauntSearchState : AIBaseState
{
	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		_unit.model.RefreshAllWalkAndAttackPos();
		BaseUnitCtrl target = param.TargetStateParam as BaseUnitCtrl;
		Dictionary<int, BaseUnitCtrl> targetsDic = FindTargetHelper.SearchAttackTargets(_unit.model);
		if (FindTargetHelper.ContainsInDic(targetsDic, target))
		{
			AIEventParam.SetAttackPerformProcessParam(_unit, target);
			return;
		}
		if (_unit.UnitAI is ISPGMode iSPGMode && iSPGMode.GetSPGMode() == SelfPropelledArtilleryMode.SetUp)
		{
			AIEventParam.SetIdlePerformProcessParam(_unit);
			return;
		}
		targetsDic = FindTargetHelper.SearchWillAttackTargets(_unit.model);
		if (FindTargetHelper.ContainsInDic(targetsDic, target))
		{
			GridVector walkablePosByMainWeapon = _unit.GetWalkablePosByMainWeapon(target);
			if (walkablePosByMainWeapon != null && !walkablePosByMainWeapon.IsInvalid)
			{
				AIEventParam.SetMoveAndAttackPerformProcessParam(_unit, target, isMainWeapon: true);
				return;
			}
		}
		AIEventParam.SetMovePerformProcessParam(_unit, target);
	}

	public override void End()
	{
		RunType = StateRunType.End;
	}
}
