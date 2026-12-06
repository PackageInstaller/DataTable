using System.Collections.Generic;

public class SPG_AISearchState : EnemyBaseAISearchState
{
	public override void Begin(AIStateParam param)
	{
		base.Begin(param);
		if (_unit.model.AttackDisabled)
		{
			AIEventParam.SetAIToActedAndOptinEnd(_unit);
			return;
		}
		ISPGMode iSPGMode = _ai as ISPGMode;
		SelfPropelledArtilleryMode sPGMode = iSPGMode.GetSPGMode();
		if (sPGMode == SelfPropelledArtilleryMode.SetUp && TryIssueSkill(checkMoveUseSkill: false))
		{
			return;
		}
		EnemyBaseAI enemyBaseAI = _ai as EnemyBaseAI;
		EnemyAI_SPG enemyAI_SPG = _ai as EnemyAI_SPG;
		if (enemyBaseAI.attackTendency == EnemyBaseAI.AttackTendency.Defend)
		{
			if (sPGMode != SelfPropelledArtilleryMode.SetUp)
			{
				AIEventParam.SetSPGSetupPerformProcessParam(_unit);
				return;
			}
			if (AttackFirstTargetInRange())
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
			enemyAI_SPG.noTargetInSetupDuration++;
		}
		else if (sPGMode == SelfPropelledArtilleryMode.SetUp)
		{
			Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchAttackTargets(_unit.model);
			if (dictionary.Count > 0)
			{
				enemyAI_SPG.noTargetInSetupDuration = 0;
				BaseUnitCtrl minArmorAndMinHPAndMinDisTarget2 = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, dictionary);
				AIEventParam.SetAttackPerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget2);
				return;
			}
			enemyAI_SPG.noTargetInSetupDuration++;
			if (enemyAI_SPG.noTargetInSetupDuration >= 2)
			{
				enemyAI_SPG.noTargetInSetupDuration = 0;
				AIEventParam.SetSPGHidePerformProcessParam(_unit);
				return;
			}
		}
		else
		{
			Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchAttackTargets(_unit.model);
			if (dictionary.Count > 0)
			{
				AIEventParam.SetSPGSetupPerformProcessParam(_unit);
				return;
			}
			dictionary = FindTargetHelper.SearchWillAttackTargets(_unit.model);
			if (dictionary.Count > 0)
			{
				BaseUnitCtrl minArmorAndMinHPAndMinDisTarget3 = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, dictionary);
				AIEventParam.SetMoveAndSetupPerformProcessParam(_ai, _unit, minArmorAndMinHPAndMinDisTarget3);
				return;
			}
			List<BaseUnitCtrl> list = FindTargetHelper.SearchCanAttackTargetsInMap(_unit.model);
			if (list.Count > 0)
			{
				BaseUnitCtrl minArmorAndMinHPAndMinDisTarget4 = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, list);
				AIEventParam.SetMovePerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget4);
				return;
			}
		}
		AIEventParam.SetAIToActedAndOptinEnd(_unit);
	}
}
