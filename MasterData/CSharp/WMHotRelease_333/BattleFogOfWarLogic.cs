using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BattleFogOfWarLogic : IUndo
{
	private FogOfWarCtrl _FOW;

	private int _mapHeight;

	private List<GridVector> _gridsLit = new List<GridVector>();

	private int _xMin;

	private int _xMax;

	private int _yMin;

	private int _yMax;

	private Dictionary<int, List<GridVector>> _dicBlockFOW = new Dictionary<int, List<GridVector>>();

	private List<GridVector> _tempGrids = new List<GridVector>();

	public static BattleFogOfWarLogic inst
	{
		[CompilerGenerated]
		get
		{
			return MapCtrl.inst.FOWLogic;
		}
	}

	public BattleFogOfWarLogic(FogOfWarCtrl fow, RectInt rect, bool isNight)
	{
		UndoCtrl.inst.Add(this, UndoPriority.Low);
		BattleEventSystem.Inst.AddEventListener(0, NextRound, this);
		BattleEventSystem.Inst.AddEventListener(49, OnBeforePerform, this);
		BattleEventSystem.Inst.AddEventListener(47, OnProcessEnd, this);
		BattleEventSystem.Inst.AddEventListener(83, OnSelectGridShow, this);
		_FOW = fow;
		_mapHeight = rect.height;
		_xMin = rect.x;
		_xMax = rect.x + rect.width;
		_yMin = rect.y;
		_yMax = rect.y + rect.height;
		if (isNight)
		{
			fow.SetFogColor(Color.white * 0.3f);
		}
		else
		{
			fow.SetFogColor(Color.white * 0.6f);
		}
	}

	public bool IsInFOW(GridVector pos)
	{
		return !_gridsLit.ContainsGridVector(pos);
	}

	public bool IsUnitVisible(BaseUnitModel unit)
	{
		if (unit.isVisibleInFOW)
		{
			return true;
		}
		List<GridVector> occupyGrids = unit.GetOccupyGrids();
		for (int i = 0; i < occupyGrids.Count; i++)
		{
			if (!IsInFOW(occupyGrids.get_Item(i)) || IsInTempGrids(occupyGrids.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsUnitCanBeAttacked(BaseUnitModel unit)
	{
		List<GridVector> occupyGrids = unit.GetOccupyGrids();
		for (int i = 0; i < occupyGrids.Count; i++)
		{
			if (!IsInFOW(occupyGrids.get_Item(i)) || IsInTempGrids(occupyGrids.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	public void SharedFieldOfView(bool shared, int range, BaseUnitCtrl target)
	{
		target.model.SharedFieldOfView(shared, range);
		if (shared)
		{
			AddUnitFOW(target);
		}
		else
		{
			RemoveUnitFOW(target);
		}
	}

	public void AddUnitFOW(BaseUnitCtrl unit)
	{
		AddLitFOW(GetUnitFieldOfView(unit));
	}

	public void RemoveUnitFOW(BaseUnitCtrl unit)
	{
		ClearTempGrids();
		unit.view.CheckContentVisible();
	}

	private void AddLitFOW(List<GridVector> grids)
	{
		PushGrids(grids);
		ShowFOW();
		CheckMostersVisible();
	}

	public void FOWLitBlockChange(int gridInt, bool lit, List<GridVector> grids)
	{
		if (lit && !_dicBlockFOW.ContainsKey(gridInt))
		{
			List<GridVector> list = new List<GridVector>();
			list.AddRange(grids);
			_dicBlockFOW.Add(gridInt, list);
			AddLitFOW(grids);
		}
		else if (!lit && _dicBlockFOW.ContainsKey(gridInt))
		{
			_dicBlockFOW.Remove(gridInt);
			RefreshFOW();
		}
	}

	public void RefreshFOW()
	{
		ClearGrids();
		List<BaseUnitCtrl> allAliveUnitCtrls = UnitManager.Inst.GetAllAliveUnitCtrls(-1, exceptBlock: true);
		for (int i = 0; i < allAliveUnitCtrls.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = allAliveUnitCtrls.get_Item(i);
			if (baseUnitCtrl.model.IsSharedFieldOfView || UnitForcesManager.Inst.IsPlayerFriend(baseUnitCtrl.model.unitForce))
			{
				PushGrids(GetUnitFieldOfView(baseUnitCtrl));
			}
		}
		foreach (KeyValuePair<int, List<GridVector>> item in _dicBlockFOW)
		{
			PushGrids(item.Value);
		}
		ShowFOW();
		CheckMostersVisible();
	}

	public void Clear()
	{
		BattleEventSystem.Inst.RemoveEventListener(0, NextRound, this);
		BattleEventSystem.Inst.RemoveEventListener(49, OnBeforePerform, this);
		BattleEventSystem.Inst.RemoveEventListener(47, OnProcessEnd, this);
		BattleEventSystem.Inst.RemoveEventListener(83, OnSelectGridShow, this);
	}

	private void NextRound(int eventId, IParam param)
	{
		RefreshFOW();
		CheckMostersVisible();
	}

	private void OnProcessEnd(int eventId, IParam param)
	{
		BattleProcessEndParam battleProcessEndParam = param as BattleProcessEndParam;
		BaseUnitCtrl actor = battleProcessEndParam.Actor;
		if (!UnitForcesManager.Inst.IsPlayerFriend(actor.model.unitForce) && !actor.model.IsSharedFieldOfView)
		{
			RemoveUnitFOW(actor);
		}
		else
		{
			AddUnitFOW(actor);
		}
	}

	private void OnBeforePerform(int eventId, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.Type == PerformProcessType.Attack || performCheckParam.Type == PerformProcessType.Skill)
		{
			BaseUnitCtrl processAttacker = performCheckParam.ProcessAttacker;
			if (!UnitForcesManager.Inst.IsPlayerFriend(processAttacker.model.unitForce) && !processAttacker.view.CurrentContentActive())
			{
				processAttacker.view.ShowContent(showSpine: true, showAlwaysEffect: true);
				GridVector pos = processAttacker.model.pos;
				TempPushGrids(processAttacker.model.GetCurViewOccupyGrids(pos));
				ShowFOW();
			}
		}
	}

	private void OnSelectGridShow(int eventId, IParam param)
	{
		SelectGridShowParam selectGridShowParam = param as SelectGridShowParam;
		if (selectGridShowParam.mapGridType == MapGridType.Formation)
		{
			return;
		}
		List<GridVector> pos = selectGridShowParam.pos;
		for (int num = pos.Count - 1; num >= 0; num--)
		{
			if (IsInFOW(pos.get_Item(num)))
			{
				pos.RemoveAt(num);
			}
		}
	}

	private void TempPushGrids(List<GridVector> tempGrids)
	{
		_tempGrids.Clear();
		_tempGrids.AddRange(tempGrids);
		PushGrids(_tempGrids);
	}

	private void ClearTempGrids()
	{
		_gridsLit.Except(_tempGrids);
		_tempGrids.Clear();
		ShowFOW();
	}

	private bool IsInTempGrids(GridVector pos)
	{
		return _tempGrids.ContainsGridVector(pos);
	}

	private void PushGrids(List<GridVector> grids)
	{
		for (int i = 0; i < grids.Count; i++)
		{
			GridVector gridVector = grids.get_Item(i);
			if (!IsOutOfRange(gridVector))
			{
				_gridsLit.Add(gridVector);
			}
		}
	}

	private List<GridVector> GetUnitFieldOfView(BaseUnitCtrl unit)
	{
		List<GridVector> rangeGrids = GridVectorHelper.GetRangeGrids(unit.model.fieldOfView, unit.model.pos);
		rangeGrids.Add(unit.model.OriginPos);
		return rangeGrids;
	}

	private bool IsOutOfRange(GridVector grid)
	{
		return grid.x < _xMin || grid.x > _xMax || grid.y < _yMin || grid.y > _yMax;
	}

	private void ClearGrids()
	{
		_gridsLit.Clear();
	}

	private void ShowFOW()
	{
		_FOW.SetFog(_gridsLit);
	}

	private void CheckMostersVisible()
	{
		List<BaseUnitCtrl> allAliveEnemy = UnitManager.Inst.GetAllAliveEnemy(UnitForcesManager.Inst.playerUnitForces);
		allAliveEnemy.AddRange(UnitManager.Inst.GetAllBlocks());
		for (int i = 0; i < allAliveEnemy.Count; i++)
		{
			if (IsUnitVisible(allAliveEnemy.get_Item(i).model))
			{
				allAliveEnemy.get_Item(i).view.ShowContent(showSpine: true, showAlwaysEffect: true);
			}
			else if (!allAliveEnemy.get_Item(i).view.ProcessTopAnchorInFOW())
			{
				allAliveEnemy.get_Item(i).view.HideContent();
			}
		}
	}

	public void Undo(PerformData performData)
	{
		RefreshFOW();
	}

	public void Record()
	{
	}
}
