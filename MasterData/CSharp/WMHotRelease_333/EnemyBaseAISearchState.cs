using System;
using System.Collections.Generic;

public class EnemyBaseAISearchState : AISearchState
{
	private Dictionary<string, SkillUseCondition> _skillConditionLogic = new Dictionary<string, SkillUseCondition>();

	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		_unit.model.RefreshAllWalkAndAttackPos();
	}

	public override void End()
	{
		_unit.HideSelectGrids();
		RunType = StateRunType.End;
	}

	protected bool AttackFirstTargetInRange()
	{
		if (HasFirstTarget())
		{
			Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchAttackTargetsByCorps(_unit.model, GetFirstTargetForces());
			if (dictionary.Count > 0)
			{
				BaseUnitCtrl minArmorAndMinHPAndMinDisTarget = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, dictionary);
				AIEventParam.SetAttackPerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget);
				return true;
			}
			return false;
		}
		return false;
	}

	protected UnitForcesData GetFirstTargetForces()
	{
		return ((EnemyBaseAI)_ai).firstTargetForcesData;
	}

	protected bool HasFirstTarget()
	{
		return GetFirstTargetForces() != null;
	}

	protected virtual bool AttackFirstTarget(bool checkMoveUseSkill)
	{
		UnitForcesData firstTargetForcesData = ((EnemyBaseAI)_ai).firstTargetForcesData;
		if (firstTargetForcesData == null)
		{
			return false;
		}
		if (((EnemyBaseAI)_ai).attackTendency == EnemyBaseAI.AttackTendency.Attack && TryIssueSkill(checkMoveUseSkill))
		{
			return true;
		}
		Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchWillAttackTargetsByCorps(_unit.model, firstTargetForcesData);
		if (dictionary.Count > 0)
		{
			BaseUnitCtrl minArmorAndMinHPAndMinDisTarget = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, dictionary);
			GridVector walkablePosByMainWeapon = _unit.GetWalkablePosByMainWeapon(minArmorAndMinHPAndMinDisTarget);
			if (walkablePosByMainWeapon != null && !walkablePosByMainWeapon.IsInvalid)
			{
				AIEventParam.SetMoveAndAttackPerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget, isMainWeapon: true);
				return true;
			}
		}
		if (((EnemyBaseAI)_ai).attackTendency == EnemyBaseAI.AttackTendency.Attack)
		{
			List<BaseUnitCtrl> allAliveUnitInCorps = UnitManager.Inst.GetAllAliveUnitInCorps(firstTargetForcesData);
			if (allAliveUnitInCorps.Count > 0)
			{
				BaseUnitCtrl minDisTarget = FindTargetHelper.GetMinDisTarget(_unit.model, allAliveUnitInCorps);
				GridVector gridVector = _unit.AutoFindWalkablePosToTarget(minDisTarget.model.pos);
				dictionary = FindTargetHelper.SearchAttackTargets(_unit.model, gridVector);
				if (dictionary.Count == 0)
				{
					AIEventParam.SetMoveToCertainGridParam(_unit, gridVector);
					return true;
				}
				BaseUnitCtrl minArmorAndMinHPAndMinDisTarget2 = FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, dictionary);
				AIEventParam.SetMoveAndAttackPerformProcessParam(_unit, minArmorAndMinHPAndMinDisTarget2, gridVector);
				return true;
			}
		}
		return false;
	}

	public virtual bool TryIssueSkill(bool checkMoveUseSkill = true)
	{
		return TryIssueSkill(_unit.model.ActiveSkill, checkMoveUseSkill);
	}

	public virtual bool TryIssueSkill(List<SkillInfo> activeSkill, bool checkMoveUseSkill = true)
	{
		SkillInfo skillInfo = null;
		foreach (SkillInfo item in activeSkill)
		{
			skillInfo = item;
			bool disableAfterMove = item.skBase.disableAfterMove;
			if (_unit.skillCtrl.inWarningSkill != null && _unit.skillCtrl.inWarningSkill != item)
			{
				continue;
			}
			ActiveSkillCtrl activeSkill2 = _unit.skillCtrl.GetActiveSkill(skillInfo.ID);
			if (activeSkill2.SkillDisabled)
			{
				continue;
			}
			bool isNeedTarget = skillInfo.skBase.IsNeedTarget;
			bool isGrids = skillInfo.skBase.IsGrids;
			if (SkillLogicHelper.GetSKillCD(activeSkill2) > 0)
			{
				continue;
			}
			SkillUseData skillUseData = PreGetSkillTargets(skillInfo, _unit.model.pos);
			if (!skillUseData.CanUse && !skillInfo.skBase.SkillTagList.Contains(SkillTag.PreWarningSkill))
			{
				if (!checkMoveUseSkill || disableAfterMove || !SearchWillSkill(skillInfo))
				{
					continue;
				}
				return true;
			}
			bool flag = false;
			ActiveSkillCtrl activeSkill3 = _unit.skillCtrl.GetActiveSkill(skillInfo.ID);
			if (activeSkill3 != null && activeSkill3 is PreWarningSkillCtrl)
			{
				PreWarningSkillCtrl preWarningSkillCtrl = activeSkill3 as PreWarningSkillCtrl;
				flag = preWarningSkillCtrl.isWarning;
			}
			if (flag || (skillUseData.Targets.Count > 0 && CheckSkillTargetHasFirstTarget(skillUseData.Targets, skillInfo)) || skillUseData.GridTargets.Count > 0)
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
		bool flag2 = false;
		if (skillInfo != null && skillInfo.skBase.needClick)
		{
			ActiveSkillCtrl activeSkill4 = _unit.skillCtrl.GetActiveSkill(skillInfo.ID);
			flag2 = SkillLogicHelper.GetSKillCD(activeSkill4) <= 0;
			if (activeSkill4.SkillDisabled)
			{
				flag2 = false;
			}
		}
		if (flag2)
		{
			bool isNeedTarget2 = skillInfo.skBase.IsNeedTarget;
			bool isGrids2 = skillInfo.skBase.IsGrids;
			bool disableAfterMove2 = skillInfo.skBase.disableAfterMove;
			SkillUseData skillUseData2 = PreGetSkillTargets(skillInfo, _unit.model.pos);
			if ((skillUseData2.Targets.Count > 0 || skillUseData2.GridTargets.Count > 0) && CheckSkillTargetHasFirstTarget(skillUseData2.Targets, skillInfo))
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

	private bool CheckSkillTargetHasFirstTarget(List<BaseUnitCtrl> skillTarget, SkillInfo skillInfo)
	{
		if (skillInfo.skBase.SkillTargets.ContainsKey(SkillTargets.Self))
		{
			return true;
		}
		if (!(_ai is EnemyBaseAI))
		{
			return false;
		}
		UnitForcesData firstTargetForcesData = ((EnemyBaseAI)_ai).firstTargetForcesData;
		if (firstTargetForcesData == null)
		{
			return true;
		}
		for (int i = 0; i < skillTarget.Count; i++)
		{
			if (skillTarget.get_Item(i).model.unitForcesData == firstTargetForcesData)
			{
				return true;
			}
		}
		return false;
	}

	private BaseUnitCtrl GetOneValidSkillTarget(List<BaseUnitCtrl> skillTarget)
	{
		if (skillTarget == null || skillTarget.Count == 0)
		{
			return null;
		}
		UnitForcesData firstTargetForcesData = ((EnemyBaseAI)_ai).firstTargetForcesData;
		if (firstTargetForcesData == null)
		{
			return skillTarget.get_Item(0);
		}
		for (int i = 0; i < skillTarget.Count; i++)
		{
			if (skillTarget.get_Item(i).model.unitForcesData == firstTargetForcesData)
			{
				return skillTarget.get_Item(i);
			}
		}
		return null;
	}

	protected bool SearchWillSkill(SkillInfo skillInfo)
	{
		if (skillInfo.skBase.IsGrids)
		{
			SkillUseData willSkillTargets = GetWillSkillTargets(skillInfo, _unit.model.pos);
			if (willSkillTargets.CanUse)
			{
				if (willSkillTargets.CanMove && willSkillTargets.MovePos != null && !willSkillTargets.MovePos.IsInvalid)
				{
					AIEventParam.SetMoveAndSkillPerformProcessParam(_unit, willSkillTargets.MovePos, willSkillTargets.GridTargets, skillInfo);
				}
				else
				{
					AIEventParam.SetIssuePerformProcessParam(_unit, willSkillTargets.GridTargets, skillInfo);
				}
				BattleDataPool.Inst.ClearBattleData(willSkillTargets);
				return true;
			}
		}
		else
		{
			List<BaseUnitCtrl> willSkillTargets2 = SkillTargetsHelper.GetWillSkillTargets(_unit.model, skillInfo.skBase, _unit.model.pos);
			BaseUnitCtrl baseUnitCtrl = ((skillInfo.skBase.SkillType != SkillType.Recover) ? GetOneValidSkillTarget(willSkillTargets2) : FindTargetHelper.GetMinArmorAndMinHPAndMinDisTarget(_unit.model, willSkillTargets2));
			if (baseUnitCtrl != null)
			{
				WeaponShootWay skillWeaponShootWay = skillInfo.skBase.GetSkillWeaponShootWay(_unit.model);
				GridVector walkablePosBySkill = _unit.GetWalkablePosBySkill(baseUnitCtrl.model, skillWeaponShootWay, skillInfo.skBase);
				if (walkablePosBySkill == null || walkablePosBySkill.IsInvalid)
				{
					return false;
				}
				SkillUseData skillUseData = PreGetSkillTargets(skillInfo, walkablePosBySkill);
				if (!skillUseData.CanUse)
				{
					return false;
				}
				if (skillUseData.Targets.Count > 0 && CheckSkillTargetHasFirstTarget(skillUseData.Targets, skillInfo))
				{
					_unit.SetPosTeleportEnd();
					SkillDynamicParam skillDynamicParam = null;
					if (skillUseData.SkillDir != IndicatorDir.None)
					{
						skillDynamicParam = new SkillDynamicParam();
						skillDynamicParam.Init(skillUseData.SkillDir);
					}
					List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
					list.AddRange(skillUseData.Targets);
					AIEventParam.SetMoveAndSkillPerformProcessParam(_unit, walkablePosBySkill, list, skillInfo, skillDynamicParam, skillUseData.HitPos);
					BattleDataPool.Inst.ClearBattleData(skillUseData);
					return true;
				}
				BattleDataPool.Inst.ClearBattleData(skillUseData);
			}
		}
		return false;
	}

	protected SkillUseData PreGetSkillTargets(SkillInfo skillInfo, GridVector pos)
	{
		return GetSkillTargets(skillInfo, pos, skillInfo.skBase.IsNeedTarget);
	}

	protected SkillUseData GetWillSkillTargets(SkillInfo skillInfo, GridVector pos)
	{
		return GetSkillTargets(skillInfo, pos, skillInfo.skBase.IsNeedTarget, canMove: true);
	}

	protected SkillUseData GetSkillTargets(SkillInfo skillInfo, GridVector pos, bool isNeedtarget, bool canMove = false)
	{
		if (string.IsNullOrEmpty(skillInfo.skBase.UseConditionLogic))
		{
			List<BaseUnitCtrl> list = null;
			if (skillInfo.skBase.SkillReadyState == "SkillDirTargetsReadyState")
			{
				IndicatorDir indicatorDir = IndicatorDir.None;
				for (IndicatorDir indicatorDir2 = IndicatorDir.Top; indicatorDir2 <= IndicatorDir.Right; indicatorDir2++)
				{
					_unit.model.ChangeIndicatorDir(indicatorDir2);
					List<BaseUnitCtrl> skillTargetsForEnemy = SkillTargetsHelper.GetSkillTargetsForEnemy(_unit.model, skillInfo.skBase, pos, isNeedtarget);
					if (skillTargetsForEnemy.Count != 0)
					{
						if (indicatorDir == IndicatorDir.None)
						{
							list = skillTargetsForEnemy;
							indicatorDir = indicatorDir2;
						}
						else if (skillTargetsForEnemy.Count > list.Count)
						{
							list = skillTargetsForEnemy;
							indicatorDir = indicatorDir2;
						}
					}
				}
				if (indicatorDir == IndicatorDir.None)
				{
					IndicatorDir dir = ((_unit.model.faceTo != FaceTo.Right) ? IndicatorDir.Left : IndicatorDir.Right);
					_unit.model.ChangeIndicatorDir(dir);
				}
				else
				{
					_unit.model.ChangeIndicatorDir(indicatorDir);
				}
			}
			else
			{
				_unit.view.SetDefaultIndicatorDir();
				list = SkillTargetsHelper.GetSkillTargetsForEnemy(_unit.model, skillInfo.skBase, pos, isNeedtarget);
			}
			SkillUseData battleData = BattleDataPool.Inst.GetBattleData<SkillUseData>();
			if (list != null && list.Count > 0)
			{
				battleData.Targets.AddRange(list);
				battleData.CanUse = true;
				battleData.SkillDir = _unit.model.curIndicatorDir;
			}
			else
			{
				battleData.CanUse = false;
			}
			return battleData;
		}
		if (!_skillConditionLogic.TryGetValue(skillInfo.skBase.UseConditionLogic, out var value))
		{
			value = Activator.CreateInstance(Type.GetType(skillInfo.skBase.UseConditionLogic)) as SkillUseCondition;
			_skillConditionLogic.Add(skillInfo.skBase.UseConditionLogic, value);
		}
		canMove = canMove && !skillInfo.skBase.disableAfterMove;
		return value.CheckUse(_unit, skillInfo, pos, canMove);
	}

	public virtual bool TryEscape()
	{
		if (!((EnemyBaseAI)_ai).isEscapeFirst)
		{
			return false;
		}
		List<GridVector> escapeGrids = ((EnemyBaseAI)_ai).escapeGrids;
		if (escapeGrids.Count == 0)
		{
			return false;
		}
		GridVector gridVector = escapeGrids.FindNearestPos(_unit.model.pos);
		if (_unit.model.curWalkablePos.ContainsGridVector(gridVector))
		{
			AIEventParam.SetMoveToCertainGridParam(_unit, gridVector);
		}
		else
		{
			GridVector gridVector2 = _unit.AutoFindWalkablePosToTarget(gridVector);
			Dictionary<int, BaseUnitCtrl> dictionary = FindTargetHelper.SearchAttackTargets(_unit.model, main: true, gridVector2);
			if (dictionary.Count == 0)
			{
				AIEventParam.SetMoveToCertainGridParam(_unit, gridVector2);
			}
			else
			{
				AIEventParam.SetMoveAndAttackPerformProcessParam(_unit, FindTargetHelper.GetOne(dictionary), gridVector2);
			}
		}
		return true;
	}
}
