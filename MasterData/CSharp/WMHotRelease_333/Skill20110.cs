using System.Collections.Generic;
using UnityEngine;

public class Skill20110 : ActiveSkillCtrl, ITrigger
{
	private VirtualMoveComponent _virtualMoveComponent;

	private MapGridItemCtrl _unitBeforeGrid;

	private MapGridItemCtrl _resultGrid;

	private SkillCounter _nextRound;

	private SkillCounter _returnCounter;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_virtualMoveComponent = new VirtualMoveComponent();
		_virtualMoveComponent.Init(_unit, skill.ID, () =>
		{
			InActive();
			BattleUI.inst.SelectUnitUIAnim.UpdateSelfAppendSkillState(_unit, SkillInfo);
		}, () =>
		{
			Active();
			BattleUI.inst.SelectUnitUIAnim.UpdateSelfAppendSkillState(_unit, SkillInfo);
		});
		_returnCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_nextRound = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		BattleEventSystem.Inst.AddEventListener(15, OnUnitActEnd, this);
		BattleEventSystem.Inst.AddEventListener(73, OnBeforeChangeTurn, this);
	}

	public override void GetSkillPerform(PerformData data, List<MapGridItemCtrl> targets, SkillDynamicParam dynamicParam = null)
	{
		_unitBeforeGrid = MapGridLayout.inst.GetByPos(_unit.model.pos);
		MovePerformPlanData(data, targets.get_Item(0).gridPos, isReturn: false);
		_returnCounter.RawChangeCount(data, isSet: true, 2);
		_nextRound.RawChangeCount(data, isSet: true, RoundManager.inst.CurRound + 1);
	}

	private void OnUnitActEnd(int id, IParam param)
	{
		BattleUnitActEndEvtParam battleUnitActEndEvtParam = param as BattleUnitActEndEvtParam;
		if (battleUnitActEndEvtParam.dynamicId == _unit.model.dynamicId && _returnCounter.GetCounterTimes() != 0)
		{
			_returnCounter.RawChangeCount(battleUnitActEndEvtParam.PerformData, isSet: false, -1);
			if (_returnCounter.GetCounterTimes() <= 0)
			{
				_resultGrid = CheckGrid(_unitBeforeGrid);
				MovePerformPlanData(battleUnitActEndEvtParam.PerformData, _resultGrid.gridPos, isReturn: true);
				_nextRound.RawChangeCount(battleUnitActEndEvtParam.PerformData, isSet: true, 0);
			}
		}
	}

	private void OnBeforeChangeTurn(int id, IParam param)
	{
		if (RoundManager.inst.CurRound != _nextRound.GetCounterTimes())
		{
			return;
		}
		BeforeChangeTurnParam beforeChangeTurnParam = param as BeforeChangeTurnParam;
		if (RoundManager.inst.CurCorpsTurn.forces == _unit.model.unitForce && _returnCounter.GetCounterTimes() != 0)
		{
			_returnCounter.RawChangeCount(beforeChangeTurnParam.PerformData, isSet: false, -1);
			if (_returnCounter.GetCounterTimes() <= 0)
			{
				_resultGrid = CheckGrid(_unitBeforeGrid);
				MovePerformPlanData(beforeChangeTurnParam.PerformData, _resultGrid.gridPos, isReturn: true);
			}
		}
	}

	private MapGridItemCtrl CheckGrid(MapGridItemCtrl mapGridItemCtrl)
	{
		if (!mapGridItemCtrl.hasUnit)
		{
			return mapGridItemCtrl;
		}
		GridVector gridPos = mapGridItemCtrl.gridPos;
		return CheckGridHasUnit(gridPos);
	}

	private MapGridItemCtrl CheckGridHasUnit(GridVector gridVector)
	{
		for (int i = 1; i <= 6; i++)
		{
			List<GridVector> rangeGrids = GridVectorHelper.GetRangeGrids(i, gridVector);
			rangeGrids.Sort((GridVector a, GridVector b) => (a.x != b.x) ? b.x.CompareTo(a.x) : a.y.CompareTo(b.y));
			for (int num = 0; num < rangeGrids.Count; num++)
			{
				MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(rangeGrids.get_Item(num));
				if (!byPos.hasUnit && !byPos.data.IsCannotStay(_unit.model))
				{
					return byPos;
				}
			}
		}
		Debug.LogError("6个曼哈顿范围内都没有找到无单位的格子，请检查");
		return null;
	}

	private void MovePerformPlanData(PerformData data, GridVector targetGrid, bool isReturn)
	{
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, null, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		GridVector pos = _unit.model.pos;
		PerformMoveData battleData = BattleDataPool.Inst.GetBattleData<PerformMoveData>();
		battleData.DataType = PerformDataType.None;
		battleData.TimelineEvent = "setMove";
		battleData.BeMovedUnit = _unit;
		battleData.SetMovePos(pos, targetGrid);
		battleData.PreExcute();
		data.AppendPerform(battleData);
		if (isReturn)
		{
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
			BattleWarningCheck.Check(data, _unit, targetGrid);
			if (!_unit.model.IsDead && (int)_unit.model.Hp > 0)
			{
				GridEffectCheck.TriggerGridEffect(_unit, data, beforePerform: true, targetGrid);
			}
			if (!_unit.model.IsDead && (int)_unit.model.Hp > 0)
			{
				OnlyUnitIdEvtParam onlyUnitIdEvtParam = new OnlyUnitIdEvtParam();
				onlyUnitIdEvtParam.dynamicId = _unit.model.dynamicId;
				onlyUnitIdEvtParam.PerformData = data;
				BattleEventSystem.Inst.DispatchEvent(137, onlyUnitIdEvtParam);
			}
		}
		TriggerParam battleData2 = BattleDataPool.Inst.GetBattleData<TriggerParam>();
		battleData2.SetGridVectorToList(targetGrid);
		battleData2.SetGridVectorToList(pos);
		RawTriggerCommand.CreateAndExcute(data, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 0, battleData2, finishOnTrigger: false);
		CameraFollowData battleData3 = BattleDataPool.Inst.GetBattleData<CameraFollowData>();
		battleData3.Target = _unit;
		data.AppendPerform(battleData3);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	public override void Clear()
	{
		base.Clear();
		_virtualMoveComponent.End();
		BattleEventSystem.Inst.RemoveEventListener(15, OnUnitActEnd, this);
		BattleEventSystem.Inst.RemoveEventListener(73, OnBeforeChangeTurn, this);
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
}
