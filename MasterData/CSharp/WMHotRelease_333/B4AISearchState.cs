using System.Collections.Generic;

public class B4AISearchState : AISearchState_Auto
{
	private SelfPropelledArtilleryMode _curSPGMode;

	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		_unit.model.RefreshAllWalkAndAttackPos();
		if (_unit.model.AttackDisabled)
		{
			AIEventParam.SetAIToActedAndOptinEnd(_unit);
			return;
		}
		ISPGMode iSPGMode = _ai as ISPGMode;
		_curSPGMode = iSPGMode.GetSPGMode();
		if (TryIssueSkill(checkMoveUseSkill: false))
		{
			return;
		}
		Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchAttackTargets(_unit.model);
		if (_curSPGMode == SelfPropelledArtilleryMode.SetUp)
		{
			if (dictionary.Count > 0)
			{
				BaseUnitCtrl minArmorAndMinHPAndMinDisTarget = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, dictionary);
				AIEventParam.SetAttackPerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget);
				return;
			}
			if (TryIssueOneSkill(_unit.model.CommandSkill))
			{
				return;
			}
		}
		else if (dictionary.Count > 0)
		{
			if (TryIssueOneSkill(_unit.model.CommandSkill))
			{
				return;
			}
		}
		else
		{
			SkillInfo setupSkillInfo = _unit.model.CommandSkill;
			ActiveSkillCtrl activeSkill = _unit.skillCtrl.GetActiveSkill(setupSkillInfo.ID);
			bool setUpSkillCD = SkillLogicHelper.GetSKillCD(activeSkill) <= 0;
			dictionary = FindTargetHelper.SearchWillAttackTargets(_unit.model);
			if (dictionary.Count > 0)
			{
				BaseUnitCtrl enemy = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, dictionary);
				GridVector moveTarget = _unit.GetWalkablePosByMainWeapon(enemy);
				_unit.view.PlayAnim(AnimState.deformed_on);
				float animDuration = _unit.view.animCtrl.GetAnimDuration(AnimState.deformed_on);
				WMTimer.Delay(animDuration, () =>
				{
					if (setUpSkillCD)
					{
						AIEventParam.SetMoveAndSkillPerformProcessParam(_unit, moveTarget, new List<BaseUnitCtrl> { enemy }, setupSkillInfo);
					}
					else
					{
						AIEventParam.SetMoveToGridPerformProcessParam(_unit, moveTarget);
					}
				});
				return;
			}
			List<BaseUnitCtrl> enemyCtrl = FindTargetHelper.SearchCanAttackTargetsInMap(_unit.model);
			if (enemyCtrl.Count > 0)
			{
				_unit.view.PlayAnim(AnimState.deformed_on);
				float animDuration2 = _unit.view.animCtrl.GetAnimDuration(AnimState.deformed_on);
				WMTimer.Delay(animDuration2, () =>
				{
					BaseUnitCtrl minArmorAndMinHPAndMinDisTarget2 = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, enemyCtrl);
					AIEventParam.SetMovePerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget2);
				});
				return;
			}
		}
		AIEventParam.SetAIToActedAndOptinEnd(_unit);
	}

	public override bool TryIssueSkill(bool checkMoveUseSkill = true)
	{
		if (_curSPGMode == SelfPropelledArtilleryMode.Move)
		{
			return false;
		}
		List<SkillInfo> allSkillsReadyToIssue = GetAllSkillsReadyToIssue();
		for (int i = 0; i < allSkillsReadyToIssue.Count; i++)
		{
			if (TryIssueOneSkill(allSkillsReadyToIssue.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}
}
