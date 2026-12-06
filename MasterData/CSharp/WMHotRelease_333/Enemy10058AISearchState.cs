using System.Collections.Generic;

public class Enemy10058AISearchState : EnemyBaseAISearchState
{
	public override void Begin(AIStateParam param)
	{
		base.Begin(param);
		if (TryEscape())
		{
			return;
		}
		Skill45048 skill = _unit.skillCtrl.GetPassiveSkill(45048) as Skill45048;
		if (skill.GetIsFinish() && TryIssueSkill(checkMoveUseSkill: false))
		{
			return;
		}
		UnitForcesData firstTargetForcesData = ((EnemyBaseAI)_ai).firstTargetForcesData;
		if (firstTargetForcesData != null)
		{
			Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchWillAttackTargetsByCorps(_unit.model, firstTargetForcesData);
			if (dictionary.Count > 0)
			{
				BaseUnitCtrl minArmorAndMinHPAndMinDisTarget = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, dictionary);
				AIEventParam.SetMovePerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget);
				return;
			}
			List<BaseUnitCtrl> allAliveUnitInCorps = UnitManager.Inst.GetAllAliveUnitInCorps(firstTargetForcesData);
			if (allAliveUnitInCorps.Count > 0)
			{
				BaseUnitCtrl minDisTarget = FindTargetHelper.GetMinDisTarget(_unit.model, allAliveUnitInCorps);
				GridVector target = _unit.AutoFindWalkablePosToTarget(minDisTarget.model.pos);
				AIEventParam.SetMoveToCertainGridParam(_unit, target);
				return;
			}
			allAliveUnitInCorps = FindTargetHelper.SearchCanAttackTargetsInMap(_unit.model);
			if (allAliveUnitInCorps.Count > 0)
			{
				BaseUnitCtrl minArmorAndMinHPAndMinDisTarget2 = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, allAliveUnitInCorps);
				AIEventParam.SetMovePerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget2);
				return;
			}
		}
		else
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
