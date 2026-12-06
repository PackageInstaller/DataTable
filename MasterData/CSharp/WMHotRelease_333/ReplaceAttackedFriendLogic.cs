using System.Collections.Generic;
using UnityEngine;

public class ReplaceAttackedFriendLogic : BaseTrigger
{
	private int _triggerCountPerRound = 1;

	private int _currentCount = 1;

	private int _range = 1;

	private Dictionary<ArmyType, int> _targetArmyType = new Dictionary<ArmyType, int>();

	private string _rangeType = "0";

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_rangeType = data.SkillParamDic.get_Item("range_type").ToString();
		_range = int.Parse(data.SkillParamDic.get_Item("range").ToString());
		_triggerCountPerRound = int.Parse(data.SkillParamDic.get_Item("count_per_round").ToString());
		_currentCount = _triggerCountPerRound;
		if (data.SkillParamDic.ContainsKey("target_army_type"))
		{
			string[] array = data.SkillParamDic.get_Item("target_army_type").ToString().Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				_targetArmyType.Add((ArmyType)int.Parse(array[i]), 1);
			}
		}
		else
		{
			_targetArmyType.Add(ArmyType.Land, 1);
		}
		InitEventListenerInfo(109, OnCheckReplaceAttacked, this);
		InitEventListenerInfo(0, OnBattleRound, this);
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		AddEventListener(data, 109);
		AddEventListener(data, 0);
		return PerformData.NextPerform[0];
	}

	private void OnCheckReplaceAttacked(int id, IParam param)
	{
		ReplaceAttackedParam replaceAttackedParam = param as ReplaceAttackedParam;
		if (_currentCount != 0 && !(replaceAttackedParam.ReplaceTarget != null) && replaceAttackedParam.OriginTarget.model.dynamicId != _unit.model.dynamicId && !replaceAttackedParam.OriginTarget.model.IsEnemyForce(_unit.model) && !replaceAttackedParam.OriginTarget.model.isBlock && !replaceAttackedParam.OriginTarget.model.isBigUnit && replaceAttackedParam.OriginTarget.model.ArmySoldier != ArmySoldier.Barbette && CheckTargetArmyType(replaceAttackedParam.OriginTarget) && CheckInRange(replaceAttackedParam.OriginTarget))
		{
			_currentCount--;
			replaceAttackedParam.ReplaceTarget = _unit;
		}
	}

	private bool CheckTargetArmyType(BaseUnitCtrl target)
	{
		for (int i = 0; i < target.model.ArmyTypes.Count; i++)
		{
			ArmyType key = target.model.ArmyTypes.get_Item(i);
			if (_targetArmyType.ContainsKey(key))
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckInRange(BaseUnitCtrl target)
	{
		int num = target.model.OriginPos.ManhattanDistanceTo(_unit.model.pos);
		if (_rangeType == "0")
		{
			if (num <= _range)
			{
				return true;
			}
			int num2 = Mathf.Abs(target.model.pos.x - _unit.model.pos.x);
			int num3 = Mathf.Abs(target.model.pos.y - _unit.model.pos.y);
			return num2 <= _range && num3 <= _range;
		}
		return num <= _range;
	}

	private void OnBattleRound(int id, IParam param)
	{
		_currentCount = _triggerCountPerRound;
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		RemoveEventListener(performData, 109);
		RemoveEventListener(performData, 0);
	}

	public override void Clear()
	{
	}

	private static void ChangeUnitPos(BaseUnitCtrl unit, GridVector oldPos, GridVector newPos)
	{
		MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(oldPos);
		byPos.CreateEffect("VFX_warp01", 1f);
		unit.model.UpdatePosition(newPos);
		Vector3 position = MapCtrl.ToWorldPosWithHeight(newPos);
		unit.transform.position = position;
		unit.model.UpdateOriginPosition();
	}

	public static ExchangeUnitPosData ExchangeUnitPosData(PerformData performData, BaseUnitCtrl originUnit, BaseUnitCtrl replaceUnit)
	{
		ExchangeUnitPosData battleData = BattleDataPool.Inst.GetBattleData<ExchangeUnitPosData>();
		battleData.Init(originUnit, replaceUnit);
		GridVector pos = originUnit.model.pos;
		GridVector pos2 = replaceUnit.model.pos;
		GridVector pos3 = replaceUnit.model.pos;
		GridVector pos4 = originUnit.model.pos;
		replaceUnit.model.UpdatePosition(GridVector.INVALID);
		originUnit.model.UpdatePosition(GridVector.INVALID);
		DispatchLeaveGridEvent(performData, originUnit, pos, pos3);
		DispatchLeaveGridEvent(performData, replaceUnit, pos2, pos4);
		ChangeUnitPos(originUnit, pos, pos3);
		ChangeUnitPos(replaceUnit, pos2, pos4);
		DispatchReachGridEvent(performData, originUnit, pos, pos3);
		DispatchReachGridEvent(performData, replaceUnit, pos2, pos4);
		originUnit.view.HideVirtualBloodBar();
		return battleData;
	}

	public static void ExchangeUnitsLineId(BaseUnitCtrl originUnit, BaseUnitCtrl replaceUnit)
	{
		int lineId = originUnit.lineId;
		originUnit.ResetLineId(replaceUnit.lineId);
		replaceUnit.ResetLineId(lineId);
	}

	private static void DispatchLeaveGridEvent(PerformData performData, BaseUnitCtrl unit, GridVector leavePos, GridVector toPos)
	{
		BattleUnitLeaveEvtParam battleUnitLeaveEvtParam = new BattleUnitLeaveEvtParam();
		battleUnitLeaveEvtParam.dynamicId = unit.model.dynamicId;
		battleUnitLeaveEvtParam.isForceChangePos = true;
		battleUnitLeaveEvtParam.leavePos = leavePos;
		battleUnitLeaveEvtParam.toPos = toPos;
		battleUnitLeaveEvtParam.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(22, battleUnitLeaveEvtParam);
	}

	private static void DispatchReachGridEvent(PerformData performData, BaseUnitCtrl unit, GridVector leavePos, GridVector toPos)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = new BattleReachGridEvtParam();
		battleReachGridEvtParam.dynamicId = unit.model.dynamicId;
		battleReachGridEvtParam.isForceChangePos = true;
		battleReachGridEvtParam.grids = unit.model.GetCurViewOccupyGrids(toPos);
		battleReachGridEvtParam.isChangePos = toPos != leavePos;
		battleReachGridEvtParam.leavePos = unit.model.OriginPos;
		battleReachGridEvtParam.toPos = toPos;
		battleReachGridEvtParam.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(3, battleReachGridEvtParam);
	}
}
