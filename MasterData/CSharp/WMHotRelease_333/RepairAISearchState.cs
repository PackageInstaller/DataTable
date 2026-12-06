using System.Collections.Generic;

public class RepairAISearchState : EnemyBaseAISearchState
{
	public override void Begin(AIStateParam param)
	{
		base.Begin(param);
		if (TryIssueSkill())
		{
			return;
		}
		Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchWillRepairTargets(_unit.model);
		if (dictionary.Count > 0)
		{
			BaseUnitCtrl minArmorAndMinHPAndMinDisTarget = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, dictionary);
			AIEventParam.SetMoveAndRepairPerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget, isMainWeapon: true);
			return;
		}
		List<BaseUnitCtrl> allAliveUnitByTypeWithoutSelf = UnitManager.Inst.GetAllAliveUnitByTypeWithoutSelf(_unit.model.unitForce, _unit.model.dynamicId);
		if (allAliveUnitByTypeWithoutSelf.Count > 0)
		{
			BaseUnitCtrl minHPAndMinDisTarget = FindTargetHelper.GetMinHPAndMinDisTarget(_unit.model, allAliveUnitByTypeWithoutSelf);
			AIEventParam.SetMovePerformProcessParam(_unit, minHPAndMinDisTarget);
		}
		else
		{
			AIEventParam.SetAIToActedAndOptinEnd(_unit);
		}
	}

	public override bool TryIssueSkill(bool checkMoveUseSkill = true)
	{
		SkillInfo skillInfo = null;
		foreach (SkillInfo item in _unit.model.ActiveSkill)
		{
			skillInfo = item;
			bool disableAfterMove = item.skBase.disableAfterMove;
			ActiveSkillCtrl activeSkill = _unit.skillCtrl.GetActiveSkill(skillInfo.ID);
			if (activeSkill.SkillDisabled)
			{
				continue;
			}
			bool isGrids = skillInfo.skBase.IsGrids;
			if (SkillLogicHelper.GetSKillCD(activeSkill) > 0)
			{
				continue;
			}
			if (!disableAfterMove && SearchWillSkill(skillInfo))
			{
				return true;
			}
			SkillUseData skillUseData = PreGetSkillTargets(skillInfo, _unit.model.pos);
			if (!skillUseData.CanUse)
			{
				continue;
			}
			if (skillUseData.Targets.Count > 0 || skillUseData.GridTargets.Count > 0)
			{
				SkillUseData skillTargets = GetSkillTargets(skillInfo, _unit.model.pos, skillInfo.skBase.IsNeedTarget);
				_unit.SetPosTeleportEnd();
				SkillDynamicParam skillDynamicParam = null;
				if (skillTargets.SkillDir != IndicatorDir.None)
				{
					skillDynamicParam = new SkillDynamicParam();
					skillDynamicParam.Init(skillTargets.SkillDir);
				}
				if (isGrids)
				{
					AIEventParam.SetIssuePerformProcessParam(_unit, skillTargets.GridTargets, skillInfo, skillDynamicParam);
				}
				else
				{
					List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
					list.AddRange(skillTargets.Targets);
					AIEventParam.SetIssuePerformProcessParam(_unit, list, skillInfo, skillDynamicParam);
				}
				BattleDataPool.Inst.ClearBattleData(skillTargets);
				return true;
			}
			if (!checkMoveUseSkill || disableAfterMove || !SearchWillSkill(skillInfo))
			{
				continue;
			}
			return true;
		}
		skillInfo = _unit.model.CommandSkill;
		bool flag = false;
		if (skillInfo != null && skillInfo.skBase.needClick)
		{
			ActiveSkillCtrl activeSkill2 = _unit.skillCtrl.GetActiveSkill(skillInfo.ID);
			flag = SkillLogicHelper.GetSKillCD(activeSkill2) <= 0;
			if (activeSkill2.SkillDisabled)
			{
				flag = false;
			}
		}
		if (flag)
		{
			bool isGrids2 = skillInfo.skBase.IsGrids;
			bool disableAfterMove2 = skillInfo.skBase.disableAfterMove;
			SkillUseData skillUseData2 = PreGetSkillTargets(skillInfo, _unit.model.pos);
			if (skillUseData2.Targets.Count > 0 || skillUseData2.GridTargets.Count > 0)
			{
				SkillUseData skillTargets2 = GetSkillTargets(skillInfo, _unit.model.pos, skillInfo.skBase.IsNeedTarget);
				if (!skillTargets2.CanUse)
				{
					return false;
				}
				_unit.SetPosTeleportEnd();
				SkillDynamicParam skillDynamicParam2 = null;
				if (skillTargets2.SkillDir != IndicatorDir.None)
				{
					skillDynamicParam2 = new SkillDynamicParam();
					skillDynamicParam2.Init(skillTargets2.SkillDir);
				}
				if (isGrids2)
				{
					AIEventParam.SetIssuePerformProcessParam(_unit, skillTargets2.GridTargets, skillInfo, skillDynamicParam2);
				}
				else
				{
					List<BaseUnitCtrl> list2 = new List<BaseUnitCtrl>();
					list2.AddRange(skillTargets2.Targets);
					AIEventParam.SetAppendSkillPerformProcessParam(_unit, list2, skillInfo, skillDynamicParam2);
				}
				BattleDataPool.Inst.ClearBattleData(skillTargets2);
				return true;
			}
			if (checkMoveUseSkill && !disableAfterMove2 && SearchWillSkill(skillInfo))
			{
				return true;
			}
		}
		return false;
	}
}
