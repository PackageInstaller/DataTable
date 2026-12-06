using System.Collections.Generic;

public class AttackableDecorationSearchState : EnemyBaseAISearchState
{
	public override void Begin(AIStateParam param)
	{
		base.Begin(param);
		Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchAttackTargets(_unit.model);
		if (dictionary.Count > 0)
		{
			BaseUnitCtrl minHPAndMinDisTarget = FindTargetHelper.GetMinHPAndMinDisTarget(_unit.model, dictionary);
			AIEventParam.SetMoveAndAttackPerformProcessParam(_unit, minHPAndMinDisTarget, isMainWeapon: true);
		}
		else
		{
			AIEventParam.SetAIToActedAndOptinEnd(_unit);
		}
	}
}
