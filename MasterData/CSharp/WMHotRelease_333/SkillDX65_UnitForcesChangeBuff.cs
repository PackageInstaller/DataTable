using System.Collections.Generic;

public class SkillDX65_UnitForcesChangeBuff : BaseSkillStatus, ITrigger
{
	private List<BaseUnitCtrl> _relationUnits;

	private List<int> _triggerCropsIds = new List<int>();

	private bool _allCorpsCanTrigger;

	private bool _onlyOnce;

	private bool _hasTriggerd;

	private bool _disableWhenLeave;

	public SkillDX65_UnitForcesChangeBuff(string param, List<BaseUnitCtrl> relationUnits, MapGridItemCtrl gridTarget)
	{
		StatusId = 10065;
		GridTarget = gridTarget;
		string[] array = param.Split(';');
		_relationUnits = relationUnits;
		string[] array2 = array[1].Split('#');
		for (int i = 0; i < array2.Length; i++)
		{
			int num = int.Parse(array2[i]);
			if (num == -1)
			{
				_allCorpsCanTrigger = true;
			}
			_triggerCropsIds.Add(num);
		}
		_onlyOnce = array[2] == "0";
		_disableWhenLeave = array[3] == "1";
		InitEventListenerInfo(3, OnUnitReachGrid, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 3);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 3);
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(param.IntValue);
			for (int i = 0; i < _relationUnits.Count; i++)
			{
				BaseUnitCtrl baseUnitCtrl = _relationUnits.get_Item(i);
				if (!baseUnitCtrl.model.isBlock)
				{
					baseUnitCtrl.ModifyUnitForces(unitCtrl.model.unitForcesData);
				}
				if (baseUnitCtrl.model.isBlock)
				{
					((BlockUnitView)baseUnitCtrl.view).OnUnitForcesChange();
				}
			}
			_hasTriggerd = true;
			return;
		}
		for (int j = 0; j < _relationUnits.Count; j++)
		{
			_relationUnits.get_Item(j).RevertUnitForces();
			if (_relationUnits.get_Item(j).model.isBlock)
			{
				((BlockUnitView)_relationUnits.get_Item(j).view).OnUnitForcesChange();
			}
		}
	}

	public void OnUnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleReachGridEvtParam.dynamicId);
		if (!battleReachGridEvtParam.isChangePos || (!_allCorpsCanTrigger && !_triggerCropsIds.Contains(unitCtrl.model.unitForcesData.corpsIndex)))
		{
			return;
		}
		BaseUnitModel model = unitCtrl.model;
		UnitForces unitForce = model.unitForce;
		UnitForces unitForce2 = _relationUnits.get_Item(0).model.unitForce;
		if (battleReachGridEvtParam.toPos == GridTarget.gridPos)
		{
			TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
			battleData.IntValue = battleReachGridEvtParam.dynamicId;
			RawTriggerCommand.CreateAndExcuteForGrid(battleReachGridEvtParam.PerformData, GridTarget, TriggerFrom.Buff, StatusId, 0, battleData, finishOnTrigger: false);
			DispatchChangeEvent(battleReachGridEvtParam.PerformData, model, unitForce2, unitForce);
			if (_onlyOnce)
			{
				RawRemoveBuffCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, null, GridTarget, StatusId);
				if (GridTarget.block != null)
				{
					RawUnitDeadCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, GridTarget.block, -1, DamageType.None, forceDead: true);
				}
			}
		}
		else if (_disableWhenLeave && battleReachGridEvtParam.leavePos == GridTarget.gridPos)
		{
			RawTriggerCommand.CreateAndExcuteForGrid(battleReachGridEvtParam.PerformData, GridTarget, TriggerFrom.Buff, StatusId, 1, null, finishOnTrigger: false);
			DispatchChangeEvent(battleReachGridEvtParam.PerformData, model, unitForce2, unitForce);
		}
	}

	private void DispatchChangeEvent(PerformData performData, BaseUnitModel curModel, UnitForces lastForces, UnitForces curForces)
	{
		UnitForcesChangedParam unitForcesChangedParam = new UnitForcesChangedParam();
		unitForcesChangedParam.modifiedUnits = _relationUnits;
		unitForcesChangedParam.triggerUnit = curModel;
		unitForcesChangedParam.lastUnitForces = lastForces;
		unitForcesChangedParam.curUnitForces = curForces;
		unitForcesChangedParam.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(100, unitForcesChangedParam);
	}
}
