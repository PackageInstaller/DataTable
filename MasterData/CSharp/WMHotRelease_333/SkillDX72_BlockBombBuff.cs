using System.Collections.Generic;
using UnityEngine;

public class SkillDX72_BlockBombBuff : BaseSkillStatus
{
	private float _percent;

	private bool _affectAreaIsManhattan;

	private int _affectAreaRange;

	private List<GridVector> _affectAreaGrids = new List<GridVector>();

	private List<MapGridItemCtrl> _affectAreaGridCtrls = new List<MapGridItemCtrl>();

	private int _unitBuffId;

	private int _unitBuffDuration;

	private int _unitBuffLayer;

	private int _gridBuffId;

	private int _gridBuffDuration;

	private int _gridBuffLayer;

	private List<ArmyType> _armyTypes = new List<ArmyType>();

	private List<int> _corps = new List<int>();

	public SkillDX72_BlockBombBuff(string param, MapGridItemCtrl gridTarget)
	{
		UndoCtrl.inst.Add(this);
		StatusId = 10072;
		GridTarget = gridTarget;
		string[] array = param.Split(';');
		int num = 0;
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
		_unitBuffId = int.Parse(array[num++]);
		_unitBuffDuration = int.Parse(array[num++]);
		_unitBuffLayer = int.Parse(array[num++]);
		_gridBuffId = int.Parse(array[num++]);
		_gridBuffDuration = int.Parse(array[num++]);
		_gridBuffLayer = int.Parse(array[num++]);
		GridVector gridPos = gridTarget.gridPos;
		if (_affectAreaRange == 0)
		{
			_affectAreaGridCtrls.Add(gridTarget);
			_affectAreaGrids.Add(gridPos);
		}
		else
		{
			if (_affectAreaIsManhattan)
			{
				_affectAreaGrids = GridVectorHelper.GetRangeGrids(_affectAreaRange, gridPos);
			}
			else
			{
				_affectAreaGrids = GridVectorHelper.GetSudokuGrids(_affectAreaRange, gridPos);
			}
			for (int k = 0; k < _affectAreaGrids.Count; k++)
			{
				MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(_affectAreaGrids.get_Item(k));
				if (byPos != null)
				{
					_affectAreaGridCtrls.Add(byPos);
				}
			}
		}
		InitEventListenerInfo(4, OnUnitDead, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 4);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 4);
	}

	private void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
		if (unitCtrl.model.pos != GridTarget.gridPos)
		{
			return;
		}
		List<BaseUnitCtrl> targetsInGrids = FindTargetHelper.GetTargetsInGrids(_affectAreaGridCtrls);
		for (int i = 0; i < targetsInGrids.Count; i++)
		{
			BaseUnitCtrl target = targetsInGrids.get_Item(i);
			if (IsTargetValide(target))
			{
				OnDamage(target, battleUnitDeadEvtParam.PerformData);
				AddBuffToUnit(target, battleUnitDeadEvtParam.PerformData);
			}
		}
		if (_gridBuffId != 0)
		{
			for (int j = 0; j < _affectAreaGridCtrls.Count; j++)
			{
				AddBuffToGrid(_affectAreaGridCtrls.get_Item(j), battleUnitDeadEvtParam.PerformData);
			}
		}
		RawRemoveBuffCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, null, GridTarget, StatusId);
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

	private void AddBuffToUnit(BaseUnitCtrl target, PerformData performData)
	{
		if (_unitBuffId != 0)
		{
			StatusData statusData = StatusData.CreateDefault();
			statusData.Id = _unitBuffId;
			statusData.Duration = _unitBuffDuration;
			statusData.Layer = _unitBuffLayer;
			RawAddBuffCommand.CreateAndExcute(performData, null, target, statusData);
		}
	}

	private void AddBuffToGrid(MapGridItemCtrl grid, PerformData performData)
	{
		StatusData statusData = StatusData.CreateDefault();
		statusData.Id = _gridBuffId;
		statusData.Duration = _gridBuffDuration;
		statusData.Layer = _gridBuffLayer;
		RawAddBuffCommand.CreateAndExcute(performData, null, grid, statusData);
	}
}
