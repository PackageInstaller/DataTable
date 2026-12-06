using System.Collections.Generic;

public class SPGAISearchState : AISearchState_Auto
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
			SkillInfo commandSkill = _unit.model.CommandSkill;
			ActiveSkillCtrl activeSkill = _unit.skillCtrl.GetActiveSkill(commandSkill.ID);
			bool flag = SkillLogicHelper.GetSKillCD(activeSkill) <= 0;
			dictionary = FindTargetHelper.SearchWillAttackTargets(_unit.model);
			if (dictionary.Count > 0)
			{
				BaseUnitCtrl minArmorAndMinHPAndMinDisTarget2 = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, dictionary);
				GridVector walkablePosByMainWeapon = _unit.GetWalkablePosByMainWeapon(minArmorAndMinHPAndMinDisTarget2);
				if (flag)
				{
					AIEventParam.SetMoveAndSkillPerformProcessParam(_unit, walkablePosByMainWeapon, new List<BaseUnitCtrl> { minArmorAndMinHPAndMinDisTarget2 }, commandSkill);
				}
				else
				{
					AIEventParam.SetMoveToGridPerformProcessParam(_unit, walkablePosByMainWeapon);
				}
				return;
			}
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

	public override bool TryIssueSkill(bool checkMoveUseSkill = true)
	{
		if (_curSPGMode == SelfPropelledArtilleryMode.Move)
		{
			if (_unit.model.ActiveSkill.Count > 1)
			{
				SkillInfo skillInfo = _unit.model.ActiveSkill.get_Item(1);
				if (skillInfo.skBase.SkillType != SkillType.Attack && skillInfo.skBase.ID == _unit.model.ActiveSkill.get_Item(1).ID)
				{
					return TryIssueOneSkill(skillInfo);
				}
			}
			return false;
		}
		foreach (SkillInfo item in _unit.model.ActiveSkill)
		{
			if (TryIssueOneSkill(item))
			{
				return true;
			}
		}
		return false;
	}
}
