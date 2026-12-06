using System.Collections.Generic;

public class AISearchState_Auto : EnemyBaseAISearchState
{
	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		_unit.model.RefreshAllWalkAndAttackPos();
		if (TryIssueSkill())
		{
			return;
		}
		if (_unit.model.isBigUnit)
		{
			Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchAttackTargets(_unit.model);
			if (dictionary.Count > 0)
			{
				BaseUnitCtrl minArmorAndMinHPAndMinDisTarget = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, dictionary);
				AIEventParam.SetAttackPerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget);
				return;
			}
		}
		else
		{
			Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchWillAttackTargets(_unit.model);
			if (dictionary.Count > 0)
			{
				BaseUnitCtrl minArmorAndMinHPAndMinDisTarget2 = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, dictionary);
				GridVector walkablePosByMainWeapon = _unit.GetWalkablePosByMainWeapon(minArmorAndMinHPAndMinDisTarget2);
				if (walkablePosByMainWeapon != null && !walkablePosByMainWeapon.IsInvalid)
				{
					AIEventParam.SetMoveAndAttackPerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget2, isMainWeapon: true);
					return;
				}
			}
		}
		List<BaseUnitCtrl> list = FindTargetHelper.SearchCanAttackTargetsInMap(_unit.model);
		if (list.Count > 0)
		{
			BaseUnitCtrl minArmorAndMinHPAndMinDisTarget3 = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, list);
			AIEventParam.SetMovePerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget3);
		}
		else
		{
			AIEventParam.SetAIToActedAndOptinEnd(_unit);
		}
	}

	protected bool TryIssueOneSkill(SkillInfo skillInfo)
	{
		ActiveSkillCtrl activeSkill = _unit.skillCtrl.GetActiveSkill(skillInfo.ID);
		if (activeSkill.SkillDisabled || SkillLogicHelper.GetSKillCD(activeSkill) > 0)
		{
			return false;
		}
		bool isGrids = skillInfo.skBase.IsGrids;
		SkillUseData skillUseData = PreGetSkillTargets(skillInfo, _unit.model.pos);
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
				AIEventParam.SetIssuePerformProcessParam(_unit, list, skillInfo, skillDynamicParam, skillTargets.HitPos);
			}
			BattleDataPool.Inst.ClearBattleData(skillTargets);
			return true;
		}
		return false;
	}

	protected List<SkillInfo> GetAllSkillsReadyToIssue()
	{
		List<SkillInfo> list = new List<SkillInfo>();
		list.AddRange(_unit.model.ActiveSkill);
		if (_unit.model.CommandSkill != null)
		{
			list.Add(_unit.model.CommandSkill);
		}
		return list;
	}
}
