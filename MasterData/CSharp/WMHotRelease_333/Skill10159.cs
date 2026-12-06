using System.Collections.Generic;
using UnityEngine;

public class Skill10159 : AssaultSkillCtrl
{
	private int _forcePercent = 100;

	private int _checkBuff1 = 83;

	private int _checkBuff2 = 376;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		int num = _unit.model.pos.ManhattanDistanceTo(_unit.model.OriginPos);
		BaseUnitCtrl target = ((targets == null || targets.Count <= 0) ? null : targets.get_Item(0));
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		PerformMoveData battleData = BattleDataPool.Inst.GetBattleData<PerformMoveData>();
		battleData.DataType = PerformDataType.None;
		battleData.TimelineEvent = "setMove";
		battleData.BeMovedUnit = _unit;
		GridVector pos = _unit.model.pos;
		GridVector moveToPos = _moveToPos;
		battleData.SetMovePos(pos, moveToPos);
		_unit.model.UpdatePosition(moveToPos);
		data.AppendPerform(battleData);
		HitEffectData battleData2 = BattleDataPool.Inst.GetBattleData<HitEffectData>();
		battleData2.Init(_unit, targets, "hit", isRepair: false);
		data.AppendPerform(battleData2);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		string timelineEvent = "damage";
		DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, 1, isAoe: true, SkillInfo.ID, timelineEvent, needCheckAddAttack: true, hitPos);
		GridVector gridVector = baseUnitCtrl.model.pos - _unit.model.pos;
		if (gridVector.x == 0)
		{
			int dir = (int)Mathf.Sign(gridVector.y);
			Repel(data, baseUnitCtrl, dir, checkX: false);
		}
		else
		{
			int dir2 = (int)Mathf.Sign(gridVector.x);
			Repel(data, baseUnitCtrl, dir2, checkX: true);
		}
		RawAddBuffCommand.CreateAndExcute(data, _unit, baseUnitCtrl, SkillInfo.skBase.BuffData.get_Item(0));
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
		if (num != 0 && (_unit.BuffContainer.CheckHadBuff(_checkBuff1) || _unit.BuffContainer.CheckHadBuff(_checkBuff2)))
		{
			ExtraMoveEventParam extraMoveEventParam = new ExtraMoveEventParam();
			extraMoveEventParam.SkillId = SkillInfo.ID;
			extraMoveEventParam.Attacker = _unit;
			extraMoveEventParam.MoveValue = num;
			data.AddExtraAction(BattleStateType.ExtraMovePerformState, extraMoveEventParam);
		}
	}

	private void Repel(PerformData performData, BaseUnitCtrl target, int dir, bool checkX)
	{
		GridVector zero = GridVector.zero;
		GridVector gridVector = target.model.pos;
		GridVector iNVALID = GridVector.INVALID;
		for (int i = 1; i <= 2; i++)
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
			iNVALID = gridVector2;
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

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}
}
