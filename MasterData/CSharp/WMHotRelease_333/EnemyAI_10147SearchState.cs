using System.Collections.Generic;

public class EnemyAI_10147SearchState : EnemyBaseAISearchState
{
	public override void Begin(AIStateParam param)
	{
		base.Begin(param);
		if (TryEscape() || AttackFirstTarget(checkMoveUseSkill: true) || TryIssueSkill())
		{
			return;
		}
		Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchAttackTargets(_unit.model);
		if (dictionary.Count > 0)
		{
			BaseUnitCtrl minArmorAndMinHPAndMinDisTarget = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, dictionary);
			AIEventParam.SetAttackPerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget);
			return;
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
