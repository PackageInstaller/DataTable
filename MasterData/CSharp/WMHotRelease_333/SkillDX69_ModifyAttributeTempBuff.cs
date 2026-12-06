using System.Collections.Generic;
using UnityEngine;

public class SkillDX69_ModifyAttributeTempBuff : BaseSkillStatus
{
	private BlockUnitView _blockView;

	private AttributeType _attribute;

	private float _percent;

	private int _changePoint;

	private List<ArmyType> _armyTypes = new List<ArmyType>();

	public SkillDX69_ModifyAttributeTempBuff(string param, MapGridItemCtrl gridTarget)
	{
		StatusId = 10069;
		GridTarget = gridTarget;
		string[] array = param.Split(';');
		_attribute = (AttributeType)int.Parse(array[0]);
		_percent = (float)int.Parse(array[1]) * 0.01f;
		string text = array[2];
		if (text != "-1")
		{
			string[] array2 = text.Split(',');
			for (int i = 0; i < array2.Length; i++)
			{
				_armyTypes.Add((ArmyType)int.Parse(array2[i]));
			}
		}
		InitEventListenerInfo(3, OnUnitReachGrid, this);
		InitEventListenerInfo(22, OnUnitLeave, this);
		InitEventListenerInfo(0, OnRoundBegin, this);
		InitEventListenerInfo(4, OnUnitDead, this);
		if (_attribute == AttributeType.None)
		{
			Debug.LogError("错误，此地格上的DX69参数中未配置buffId，坐标：" + gridTarget.gridPos);
			return;
		}
		BlockUnitCtrl block = gridTarget.block;
		if (block != null)
		{
			_blockView = block.blockView;
		}
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 3);
		AddEventListener(performData, 22);
		AddEventListener(performData, 0);
		AddEventListener(performData, 4);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 3);
		RemoveEventListener(performData, 22);
		RemoveEventListener(performData, 0);
		RemoveEventListener(performData, 4);
	}

	public void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
		if (GridTarget.IsOccupyByUnitIgnoreDead(unitCtrl))
		{
			ShowStayEffect(show: false, battleUnitDeadEvtParam.PerformData);
		}
	}

	public void OnUnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleReachGridEvtParam.dynamicId);
		if (battleReachGridEvtParam.isChangePos && IsTargetValide(unitCtrl) && battleReachGridEvtParam.toPos == GridTarget.gridPos)
		{
			_changePoint = Mathf.RoundToInt((float)unitCtrl.model.GetOrigin(_attribute) * _percent);
			RawChangeAttributeCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, -1, unitCtrl, _attribute, _changePoint);
			ModifyPreviewUnitData(battleReachGridEvtParam.PerformData, unitCtrl, add: true);
			ShowStayEffect(show: true, battleReachGridEvtParam.PerformData);
		}
	}

	private void OnUnitLeave(int eventId, IParam param)
	{
		BattleUnitLeaveEvtParam battleUnitLeaveEvtParam = param as BattleUnitLeaveEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitLeaveEvtParam.dynamicId);
		if (IsTargetValide(unitCtrl) && battleUnitLeaveEvtParam.leavePos == GridTarget.gridPos)
		{
			RawRevertAttributeCommand.CreateAndExcute(battleUnitLeaveEvtParam.PerformData, -1, unitCtrl, _attribute, _changePoint);
			ModifyPreviewUnitData(battleUnitLeaveEvtParam.PerformData, unitCtrl, add: false);
			ShowStayEffect(show: false, battleUnitLeaveEvtParam.PerformData);
		}
	}

	private void ShowStayEffect(bool show, PerformData performData)
	{
		ShowBlockLoopEffectData battleData = BattleDataPool.Inst.GetBattleData<ShowBlockLoopEffectData>();
		battleData.Init(_blockView, show);
		battleData.PreExcute();
		performData.AppendPerform(battleData);
	}

	private void ModifyPreviewUnitData(PerformData performData, BaseUnitCtrl actor, bool add)
	{
		int dynamicId = actor.model.dynamicId;
		if (performData.PreviewUnits.ContainsKey(dynamicId))
		{
			float num = actor.model.GetDynamic(_attribute);
			float value = num;
			performData.PreviewUnits.get_Item(dynamicId).AttributeDic.set_Item(_attribute, value);
		}
	}

	private bool IsTargetValide(BaseUnitCtrl target)
	{
		if (_armyTypes.Count > 0)
		{
			bool flag = false;
			List<ArmyType> armyTypes = target.model.ArmyTypes;
			for (int i = 0; i < _armyTypes.Count; i++)
			{
				for (int j = 0; j < armyTypes.Count; j++)
				{
					if (_armyTypes.get_Item(i) == armyTypes.get_Item(j))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	private void OnRoundBegin(int eventId, IParam param)
	{
		if (RoundManager.inst.CurRound == 1 && GridTarget.hasUnit)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(GridTarget.curUnit.dynamicId);
			if (IsTargetValide(unitCtrl))
			{
				BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
				_changePoint = Mathf.RoundToInt((float)unitCtrl.model.GetOrigin(_attribute) * _percent);
				RawChangeAttributeCommand.CreateAndExcute(battleRoundEvtParam.PerformData, -1, unitCtrl, _attribute, _changePoint);
				ShowStayEffect(show: true, battleRoundEvtParam.PerformData);
			}
		}
	}
}
