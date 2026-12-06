using System.Collections.Generic;
using UnityEngine;

public class Skill15100 : ActiveSkillCtrl, ITrigger
{
	private List<int> _sisterIdList = new List<int> { 60032, 60034, 60039, 60041 };

	private GridVector _targetGrid;

	private BaseUnitCtrl _targetCtrl;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		BattleEventSystem.Inst.AddEventListener(85, OnAfterActedAddBuff, this);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl baseUnitCtrl = null;
		GridVector gridVector = null;
		_targetGrid = null;
		_targetCtrl = null;
		int num = 100000;
		for (int i = 0; i < targets.Count; i++)
		{
			if (_sisterIdList.Contains(targets.get_Item(i).model.cardId))
			{
				int num2 = targets.get_Item(i).model.pos.ManhattanDistanceTo(_unit.model.pos);
				if (num2 < num)
				{
					num = num2;
					gridVector = targets.get_Item(i).model.pos;
					baseUnitCtrl = targets.get_Item(i);
				}
			}
		}
		if (gridVector == null || baseUnitCtrl == null)
		{
			return;
		}
		for (int j = 0; j < 10; j++)
		{
			ManhattanSearch(gridVector, j, baseUnitCtrl);
			if (_targetGrid != null)
			{
				break;
			}
		}
		if (!(_targetGrid == null))
		{
			MovePerformPlanData(data, _targetGrid, hitPos);
		}
	}

	private void ManhattanSearch(GridVector originPos, int distance, BaseUnitCtrl target)
	{
		int num = distance * -1;
		int num2 = -1;
		int num3 = distance * -1;
		for (int i = distance; i != num; i += num2)
		{
			for (int j = num3; j <= distance; j++)
			{
				if (j == 0 && i == 0)
				{
					continue;
				}
				int num4 = Mathf.Abs(i) + Mathf.Abs(j);
				if (num4 <= distance)
				{
					GridVector gridVector = new GridVector(originPos.x + i, originPos.y + j);
					if (CheckPosCanMove(gridVector))
					{
						_targetGrid = gridVector;
						_targetCtrl = target;
						break;
					}
				}
			}
			if (_targetGrid != null)
			{
				break;
			}
		}
	}

	private bool CheckPosCanMove(GridVector checkPos)
	{
		MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(checkPos);
		if (byPos == null)
		{
			return false;
		}
		if (byPos.curUnit == _unit.model)
		{
			return true;
		}
		if (byPos.hasUnit || !byPos.data.isAttackRange)
		{
			return false;
		}
		if (!byPos.data.HasEffect(GridEffect.DX01))
		{
			return false;
		}
		return true;
	}

	private void MovePerformPlanData(PerformData data, GridVector targetGrid, GridVector hitPos)
	{
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, null, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		GridVector pos = _unit.model.pos;
		PerformMoveData battleData = BattleDataPool.Inst.GetBattleData<PerformMoveData>();
		battleData.DataType = PerformDataType.None;
		battleData.IsTimelineMove = false;
		battleData.BeMovedUnit = _unit;
		battleData.SetMovePos(pos, targetGrid);
		battleData.AddEffect("VFX_flash_04_red", pos);
		battleData.AddEffect("VFX_flash_04_red", targetGrid);
		battleData.PreExcute();
		data.AppendPerform(battleData);
		BattleUnitLeaveEvtParam battleUnitLeaveEvtParam = new BattleUnitLeaveEvtParam();
		battleUnitLeaveEvtParam.dynamicId = _unit.model.dynamicId;
		battleUnitLeaveEvtParam.leavePos = pos;
		battleUnitLeaveEvtParam.toPos = targetGrid;
		battleUnitLeaveEvtParam.PerformData = data;
		BattleEventSystem.Inst.DispatchEvent(22, battleUnitLeaveEvtParam);
		BattleReachGridEvtParam battleReachGridEvtParam = new BattleReachGridEvtParam();
		battleReachGridEvtParam.dynamicId = _unit.model.dynamicId;
		battleReachGridEvtParam.grids = new List<GridVector> { targetGrid };
		battleReachGridEvtParam.isChangePos = true;
		battleReachGridEvtParam.leavePos = pos;
		battleReachGridEvtParam.toPos = targetGrid;
		battleReachGridEvtParam.PerformData = data;
		BattleEventSystem.Inst.DispatchEvent(3, battleReachGridEvtParam);
		TriggerParam battleData2 = BattleDataPool.Inst.GetBattleData<TriggerParam>();
		battleData2.SetGridVectorToList(targetGrid);
		battleData2.SetGridVectorToList(pos);
		RawTriggerCommand.CreateAndExcute(data, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 1, battleData2, finishOnTrigger: false);
		CameraFollowData battleData3 = BattleDataPool.Inst.GetBattleData<CameraFollowData>();
		battleData3.Target = _unit;
		data.AppendPerform(battleData3);
		HitEffectData battleData4 = BattleDataPool.Inst.GetBattleData<HitEffectData>();
		battleData4.Init(_unit, _targetCtrl, "hit", isRepair: true, hitOnShield: false);
		data.AppendPerform(battleData4);
		RawAddBuffCommand.CreateAndExcute(data, _unit, _targetCtrl, SkillInfo.skBase.BuffData.get_Item(0));
		RawAddBuffCommand.CreateAndExcute(data, _unit, _targetCtrl, SkillInfo.skBase.BuffData.get_Item(1));
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId == _unit.model.dynamicId && battleUnitActEndAddBuff.Type == PerformProcessType.Skill)
		{
			SkillCheckParam skillCheckParam = battleUnitActEndAddBuff.CheckParm as SkillCheckParam;
			if (skillCheckParam.SkillInfo.ID == SkillInfo.ID)
			{
				RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, SkillInfo.skBase.BuffData.get_Item(2));
			}
		}
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		_unit.model.UpdatePosition(param.GridVectorList.get_Item(0));
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		_unit.model.UpdatePosition(param.GridVectorList.get_Item(1));
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
		_unit.model.UpdateOriginPosition();
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}

	public override void Clear()
	{
		base.Clear();
		BattleEventSystem.Inst.RemoveEventListener(85, OnAfterActedAddBuff, this);
	}
}
