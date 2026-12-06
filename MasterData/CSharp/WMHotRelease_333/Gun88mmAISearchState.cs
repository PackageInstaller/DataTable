using System.Collections.Generic;

public class Gun88mmAISearchState : AISearchState_Auto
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
		if (dictionary.Count > 0)
		{
			BaseUnitCtrl minArmorAndMinHPAndMinDisTarget = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, dictionary);
			AIEventParam.SetAttackPerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget);
			return;
		}
		List<BaseUnitCtrl> list = FindTargetHelper.SearchCanAttackTargetsInMap(_unit.model);
		if (list.Count > 0)
		{
			BaseUnitCtrl enemy = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, list);
			iSPGMode.SetSPGMode(SelfPropelledArtilleryMode.Move);
			_unit.view.SwitchAnimCtrl(AnimCtrollerType.SFG_Move);
			_unit.view.PlayAnim(AnimState.reset);
			WMTimer.Delay(0.7f, () =>
			{
				AIEventParam.SetMovePerformProcessParam(_unit, enemy);
			});
		}
		else
		{
			AIEventParam.SetAIToActedAndOptinEnd(_unit);
		}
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
