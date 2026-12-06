using System.Collections.Generic;
using UnityEngine;

public class Skill45287 : PassiveSkillCtrl
{
	private int _statusId1 = 502;

	private int _statusId2 = 503;

	private int _repelDis = 2;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_skillEventListener.AddEventInfo(59, OnAfterDamage, this);
		_statusId1 = int.Parse(skill.skBase.SkillParameter[0]);
		_statusId2 = int.Parse(skill.skBase.SkillParameter[1]);
		_repelDis = int.Parse(skill.skBase.SkillParameter[2]);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 59);
	}

	private void OnBeforeDamage(int eventId, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == _dynamicId && DamageHelper.CheckIsActiveDamage(beforeDamageParam.Type) && _unit.BuffContainer.CheckHadBuff(_statusId2))
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(_dynamicId);
			previewUnit.DamageAppendBuff.Add(_skill.skBase.BuffData.get_Item(0));
		}
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (onAfterDamageEventParam.attacker == null || onAfterDamageEventParam.attacker.model.dynamicId != _dynamicId || !DamageHelper.CheckIsActiveDamage(onAfterDamageEventParam.damageType) || !_unit.BuffContainer.CheckHadBuff(_statusId1))
		{
			return;
		}
		PreviewUnit previewUnit = onAfterDamageEventParam.PerformData.PreviewUnits.get_Item(_dynamicId);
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
		for (int i = 1; i <= _repelDis; i++)
		{
			if (checkX)
			{
				zero.x = dir * i;
			}
			else
			{
				zero.y = dir * i;
			}
			GridVector gridVector2 = target.model.pos + zero;
			if (CheckTargetPos(target, gridVector2))
			{
				gridVector = gridVector2;
				continue;
			}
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

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 43);
		_skillEventListener.RawRemoveListener(performData, 59);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
