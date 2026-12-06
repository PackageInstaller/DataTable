using System.Collections.Generic;
using UnityEngine;

public class SkillStatus360 : BaseSkillStatus
{
	private int _range = 1;

	private int _percent = 20;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_range = int.Parse(_statusInfo.ParamArr[0]);
		_percent = int.Parse(_statusInfo.ParamArr[1]);
		InitEventListenerInfo(59, OnAfterDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 59);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 59);
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (onAfterDamageEventParam.attacker == null || onAfterDamageEventParam.attacker.model.dynamicId != Target.model.dynamicId)
		{
			return;
		}
		bool flag = false;
		List<ArmyType> armyTypes = onAfterDamageEventParam.attacker.model.ArmyTypes;
		for (int i = 0; i < armyTypes.Count; i++)
		{
			if (onAfterDamageEventParam.target.model.ArmyTypes.Contains(armyTypes.get_Item(i)))
			{
				flag = true;
				break;
			}
		}
		if (!flag || !DamageHelper.CheckIsActiveDamage(onAfterDamageEventParam.damageType))
		{
			return;
		}
		if (onAfterDamageEventParam.damageType == DamageType.SkillDamage)
		{
			ActiveSkillCtrl activeSkill = Target.skillCtrl.GetActiveSkill(onAfterDamageEventParam.SkillId);
			if (activeSkill == null || activeSkill.SkillInfo.skBase.SkillRangeType != SkillRangeType.Single)
			{
				return;
			}
		}
		PreviewUnit previewUnit = onAfterDamageEventParam.PerformData.PreviewUnits.get_Item(Target.model.dynamicId);
		if (DamageHelper.IsDodge(previewUnit) || previewUnit.IsImmune)
		{
			return;
		}
		BaseUnitCtrl target = onAfterDamageEventParam.target;
		if (!target.model.IsDead)
		{
			GridVector gridVector = target.model.pos - onAfterDamageEventParam.attacker.model.pos;
			if (gridVector.x == 0)
			{
				int dir = (int)Mathf.Sign(gridVector.y);
				Repel(onAfterDamageEventParam.PerformData, target, dir, checkX: false);
			}
			else
			{
				int dir2 = (int)Mathf.Sign(gridVector.x);
				Repel(onAfterDamageEventParam.PerformData, target, dir2, checkX: true);
			}
		}
	}

	private void Repel(PerformData performData, BaseUnitCtrl target, int dir, bool checkX)
	{
		GridVector zero = GridVector.zero;
		GridVector gridVector = target.model.pos;
		GridVector gridVector2 = GridVector.INVALID;
		for (int i = 1; i <= _range; i++)
		{
			if (checkX)
			{
				zero.x = dir * i;
			}
			else
			{
				zero.y = dir * i;
			}
			GridVector gridVector3 = target.model.pos + zero;
			if (CheckTargetPos(target, gridVector3))
			{
				gridVector = gridVector3;
				continue;
			}
			gridVector2 = gridVector3;
			break;
		}
		if (gridVector == target.model.pos)
		{
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("没有移动，不需要移动表演");
			}
		}
		else
		{
			MovePerform(performData, target, gridVector);
		}
		if (gridVector2 != null && !gridVector2.IsInvalid)
		{
			if (!target.model.IsDead && (int)target.model.Hp > 0)
			{
				PassiveDamage(performData, target);
			}
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(gridVector2);
			if (byPos != null && byPos.hasUnit && !target.model.IsEnemyForce(byPos.curUnit))
			{
				BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(byPos.curUnit.dynamicId, onlyAlive: true);
				PassiveDamage(performData, unitCtrl);
			}
		}
	}

	private void MovePerform(PerformData performData, BaseUnitCtrl target, GridVector newPos)
	{
		GridVector pos = target.model.pos;
		PerformMoveData battleData = BattleDataPool.Inst.GetBattleData<PerformMoveData>();
		battleData.DataType = PerformDataType.None;
		battleData.BeMovedUnit = target;
		battleData.IsTimelineMove = false;
		battleData.SetMovePos(target.model.pos, newPos);
		battleData.PreExcute();
		performData.AppendPerform(battleData);
		BattleUnitLeaveEvtParam battleUnitLeaveEvtParam = new BattleUnitLeaveEvtParam();
		battleUnitLeaveEvtParam.dynamicId = target.model.dynamicId;
		battleUnitLeaveEvtParam.leavePos = pos;
		battleUnitLeaveEvtParam.toPos = newPos;
		battleUnitLeaveEvtParam.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(22, battleUnitLeaveEvtParam);
		BattleReachGridEvtParam battleReachGridEvtParam = new BattleReachGridEvtParam();
		battleReachGridEvtParam.dynamicId = target.model.dynamicId;
		battleReachGridEvtParam.isForceChangePos = true;
		battleReachGridEvtParam.grids = new List<GridVector> { newPos };
		battleReachGridEvtParam.isChangePos = true;
		battleReachGridEvtParam.leavePos = pos;
		battleReachGridEvtParam.toPos = newPos;
		battleReachGridEvtParam.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(3, battleReachGridEvtParam);
		BattleWarningCheck.Check(performData, target, newPos);
		if (!target.model.IsDead && (int)target.model.Hp > 0)
		{
			GridEffectCheck.TriggerGridEffect(target, performData, beforePerform: true, newPos);
		}
	}

	private void PassiveDamage(PerformData performData, BaseUnitCtrl target)
	{
		int damageValue = Mathf.FloorToInt((float)(((int)target.model.MaxHp + (int)target.model.MaxArmor) * _percent) * 0.01f);
		RawPassiveDamageCommand.CreateAndExcute(performData, Target, target, DamageType.None, damageValue);
		RawAddBuffCommand.CreateAndExcute(performData, Target, target, statusInfo.AppendStatus.get_Item(0));
	}

	private bool CheckTargetPos(BaseUnitCtrl target, GridVector pos)
	{
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(pos);
		if (byPos == null)
		{
			return false;
		}
		if (byPos.hasUnit)
		{
			return false;
		}
		if (byPos.data.IsCannotStay(target.model))
		{
			return false;
		}
		return true;
	}
}
