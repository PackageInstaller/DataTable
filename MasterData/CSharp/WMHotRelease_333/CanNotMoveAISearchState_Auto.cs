using System.Collections.Generic;

public class CanNotMoveAISearchState_Auto : EnemyBaseAISearchState
{
	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		_unit.model.RefreshAllWalkAndAttackPos();
		if (!TryIssueSkill(checkMoveUseSkill: false))
		{
			Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchAttackTargets(_unit.model);
			if (dictionary.Count > 0)
			{
				BaseUnitCtrl minArmorAndMinHPAndMinDisTarget = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, dictionary);
				AIEventParam.SetAttackPerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget);
			}
			else
			{
				AIEventParam.SetAIToActedAndOptinEnd(_unit);
			}
		}
	}
}
