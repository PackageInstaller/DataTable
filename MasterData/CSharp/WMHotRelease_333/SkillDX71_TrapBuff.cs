using System.Collections.Generic;
using UnityEngine;

public class SkillDX71_TrapBuff : BaseSkillStatus, ITrigger
{
	private float _percent;

	private bool _triggerAreaIsManhattan;

	private int _triggerAreaRange;

	private bool _affectAreaIsManhattan;

	private int _affectAreaRange;

	private bool _isEnable = true;

	private bool _isOnce = true;

	private BaseUnitCtrl _triggerTarget;

	private List<GridVector> _triggerAreaGrids = new List<GridVector>();

	private List<MapGridItemCtrl> _triggerAreaGridCtrls = new List<MapGridItemCtrl>();

	private List<GridVector> _affectAreaGrids = new List<GridVector>();

	private List<MapGridItemCtrl> _affectAreaGridCtrls = new List<MapGridItemCtrl>();

	private int _buffId;

	private int _buffDuration;

	private int _buffLayer;

	private List<ArmyType> _armyTypes = new List<ArmyType>();

	private List<int> _corps = new List<int>();

	private BlockUnitView _blockView;

	private readonly List<int> _enableRecord = new List<int>();

	public SkillDX71_TrapBuff(string param, MapGridItemCtrl gridTarget)
	{
		UndoCtrl.inst.Add(this);
		StatusId = 10071;
		GridTarget = gridTarget;
		string[] array = param.Split(';');
		int num = 0;
		_isOnce = array[num++] == "1";
		_triggerAreaIsManhattan = array[num++] == "1";
		_triggerAreaRange = int.Parse(array[num++]);
		_affectAreaIsManhattan = array[num++] == "1";
		_affectAreaRange = int.Parse(array[num++]);
		string text = array[num++];
		if (text != "-1")
		{
			string[] array2 = text.Split(',');
			for (int i = 0; i < array2.Length; i++)
			{
				_armyTypes.Add((ArmyType)int.Parse(array2[i]));
			}
		}
		string text2 = array[num++];
		if (text2 != "-1")
		{
			string[] array3 = text2.Split(',');
			for (int j = 0; j < array3.Length; j++)
			{
				_corps.Add(int.Parse(array3[j]));
			}
		}
		_percent = (float)int.Parse(array[num++]) * 0.01f;
		_buffId = int.Parse(array[num++]);
		_buffDuration = int.Parse(array[num++]);
		_buffLayer = int.Parse(array[num++]);
		BlockUnitCtrl block = gridTarget.block;
		if (block != null)
		{
			_blockView = block.blockView;
		}
		_triggerAreaGrids = CacheGrids(gridTarget, _triggerAreaRange, _triggerAreaGridCtrls, _triggerAreaGrids);
		_affectAreaGrids = CacheGrids(gridTarget, _affectAreaRange, _affectAreaGridCtrls, _affectAreaGrids);
		InitEventListenerInfo(3, OnUnitReachGrid, this);
		InitEventListenerInfo(22, OnUnitLeave, this);
		InitEventListenerInfo(4, OnUnitDead, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 3);
		AddEventListener(performData, 22);
		AddEventListener(performData, 4);
	}

	private List<GridVector> CacheGrids(MapGridItemCtrl target, int range, List<MapGridItemCtrl> areaGridCtrls, List<GridVector> grids)
	{
		GridVector gridPos = target.gridPos;
		if (range == 0)
		{
			areaGridCtrls.Add(target);
			grids.Add(gridPos);
		}
		else
		{
			grids = ((!_triggerAreaIsManhattan) ? GridVectorHelper.GetSudokuGrids(range, gridPos) : GridVectorHelper.GetRangeGrids(range, gridPos));
			for (int i = 0; i < grids.Count; i++)
			{
				MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(grids.get_Item(i));
				if (byPos != null)
				{
					areaGridCtrls.Add(byPos);
				}
			}
		}
		return grids;
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 3);
		RemoveEventListener(performData, 22);
		RemoveEventListener(performData, 4);
	}

	protected void OnUnitReachGrid(int id, IParam param)
	{
		if (!_isEnable)
		{
			return;
		}
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (!battleReachGridEvtParam.isChangePos || battleReachGridEvtParam.isForceChangePos)
		{
			return;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleReachGridEvtParam.dynamicId);
		GridVector pos = unitCtrl.model.pos;
		if (!_triggerAreaGrids.ContainsGridVector(pos) || !IsTargetValide(unitCtrl))
		{
			return;
		}
		ShowBlockOnceEffectData battleData = BattleDataPool.Inst.GetBattleData<ShowBlockOnceEffectData>();
		battleData.Init(_blockView, _isOnce);
		battleReachGridEvtParam.PerformData.AppendPerform(battleData);
		List<BaseUnitCtrl> targetsInGrids = FindTargetHelper.GetTargetsInGrids(_affectAreaGridCtrls);
		for (int i = 0; i < targetsInGrids.Count; i++)
		{
			BaseUnitCtrl target = targetsInGrids.get_Item(i);
			if (IsTargetValide(target))
			{
				OnDamage(target, battleReachGridEvtParam.PerformData);
				AddBuff(target, battleReachGridEvtParam.PerformData);
			}
		}
		TriggerParam triggerParam = new TriggerParam();
		triggerParam.IntValue = unitCtrl.model.dynamicId;
		RawTriggerCommand.CreateAndExcuteForGrid(battleReachGridEvtParam.PerformData, GridTarget, TriggerFrom.Buff, StatusId, 1, triggerParam, finishOnTrigger: false);
		if (_isOnce)
		{
			RawRemoveBuffCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, null, GridTarget, StatusId);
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
		if (_corps.Count > 0 && !_corps.Contains(target.model.unitForcesData.corpsIndex))
		{
			return false;
		}
		return true;
	}

	private void OnDamage(BaseUnitCtrl target, PerformData performData)
	{
		if (_percent != 0f)
		{
			int damageValue = Mathf.RoundToInt((float)((int)target.model.MaxHp + (int)target.model.MaxArmor) * _percent);
			RawPassiveDamageCommand.CreateAndExcute(performData, null, target, DamageType.None, damageValue);
		}
	}

	private void AddBuff(BaseUnitCtrl target, PerformData performData)
	{
		if (_buffId != 0)
		{
			StatusData statusData = StatusData.CreateDefault();
			statusData.Id = _buffId;
			statusData.Duration = _buffDuration;
			statusData.Layer = _buffLayer;
			RawAddBuffCommand.CreateAndExcute(performData, null, target, statusData);
		}
	}

	private void OnUnitLeave(int eventId, IParam param)
	{
		if (!_isOnce && !(_triggerTarget == null))
		{
			BattleUnitLeaveEvtParam battleUnitLeaveEvtParam = param as BattleUnitLeaveEvtParam;
			if (battleUnitLeaveEvtParam.dynamicId == _triggerTarget.model.dynamicId && !battleUnitLeaveEvtParam.isForceChangePos && !_triggerAreaGrids.ContainsGridVector(battleUnitLeaveEvtParam.toPos))
			{
				RawTriggerCommand.CreateAndExcuteForGrid(battleUnitLeaveEvtParam.PerformData, GridTarget, TriggerFrom.Buff, StatusId, 0, null, finishOnTrigger: false);
			}
		}
	}

	private void OnUnitDead(int id, IParam param)
	{
		if (!_isOnce && !(_triggerTarget == null))
		{
			BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
			if (battleUnitDeadEvtParam.victimDynamicId == _triggerTarget.model.dynamicId)
			{
				RawTriggerCommand.CreateAndExcuteForGrid(battleUnitDeadEvtParam.PerformData, GridTarget, TriggerFrom.Buff, StatusId, 0, null, finishOnTrigger: false);
			}
		}
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 1)
		{
			_isEnable = false;
		}
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 1)
		{
			_isEnable = true;
		}
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			OnTrapActive();
			return;
		}
		int intValue = param.IntValue;
		OnTrapTrigger(UnitManager.Inst.GetUnitCtrl(intValue));
	}

	private void OnTrapTrigger(BaseUnitCtrl triggerTarget)
	{
		_triggerTarget = triggerTarget;
	}

	private void OnTrapActive()
	{
		_triggerTarget = null;
		_isEnable = true;
	}

	public override void Undo(PerformData performData)
	{
		base.Undo(performData);
		int num = _enableRecord.Undo();
		if (num != -1 && num == 1)
		{
			OnTrapActive();
		}
	}

	public override void Record()
	{
		base.Record();
		_enableRecord.Record(_isEnable ? 1 : 0);
	}
}
