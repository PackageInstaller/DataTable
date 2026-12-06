using System.Collections.Generic;
using UnityEngine;

public class BattleClickFilter
{
	private bool _filterClickUnit;

	private bool _filterClickNormalGrid;

	private bool _filterClickAttackableGrid;

	private bool _filterClickWalkableGrid;

	private bool _filterDragMap;

	private List<GridVector> _backDoorGrids = new List<GridVector>();

	public BattleClickFilter()
	{
		Clear();
	}

	public bool IsFilterClickUnit(GridVector clickGrid = null)
	{
		return IsFilterClick(_filterClickUnit, clickGrid);
	}

	public bool IsFilterClickNormalGrid(GridVector clickGrid = null)
	{
		return IsFilterClick(_filterClickNormalGrid, clickGrid);
	}

	public bool IsFilterClickAttackableGrid(GridVector clickGrid = null)
	{
		return IsFilterClick(_filterClickAttackableGrid, clickGrid);
	}

	public bool IsFilterClickWalkableGrid(GridVector clickGrid = null)
	{
		return IsFilterClick(_filterClickWalkableGrid, clickGrid);
	}

	private bool IsFilterClick(bool filter, GridVector pos = null)
	{
		if (pos == null)
		{
			return filter;
		}
		if (!filter)
		{
			return false;
		}
		return !_backDoorGrids.ContainsGridVector(pos);
	}

	public void FilterAll()
	{
		SetAllState(filter: true);
	}

	public void DisableFilterWalkable()
	{
		EditorDebug.LogWarning("DisableFilterWalkable");
		_filterClickWalkableGrid = false;
	}

	public void EnableFilterWalkable()
	{
		Debug.LogWarning("EnableFilterWalkable");
		_filterClickWalkableGrid = true;
	}

	public void DisableFilterUnit()
	{
		EditorDebug.LogWarning("DisableFilterUnit");
		_filterClickUnit = false;
	}

	public void EnableFilterUnit()
	{
		EditorDebug.LogWarning("EnableFilterUnit");
		_filterClickUnit = true;
	}

	public void Clear()
	{
		SetAllState(filter: false);
	}

	private void SetAllState(bool filter)
	{
		EditorDebug.LogWarning((!filter) ? "ClickFilter 取消屏蔽" : "ClickFilter 屏蔽所有");
		_backDoorGrids.Clear();
		_filterClickNormalGrid = filter;
		_filterClickUnit = filter;
		_filterClickAttackableGrid = filter;
		_filterClickWalkableGrid = filter;
	}

	public void RefreshBackDoor(GridVector grid)
	{
		_backDoorGrids.Clear();
		_backDoorGrids.Add(grid);
	}

	public void RefreshBackDoor(List<GridVector> grids)
	{
		_backDoorGrids.Clear();
		_backDoorGrids.AddRange(grids);
	}

	public void AddBackDoor(GridVector grid)
	{
		_backDoorGrids.Add(grid);
	}

	public void AddBackDoor(List<GridVector> grids)
	{
		_backDoorGrids.AddRange(grids);
	}

	public void ClearBackDoor()
	{
		_backDoorGrids.Clear();
	}
}
