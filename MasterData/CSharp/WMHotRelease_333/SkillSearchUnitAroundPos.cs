using System.Collections.Generic;
using UnityEngine;

public class SkillSearchUnitAroundPos
{
	private List<GridVector> _searchGridList = new List<GridVector>();

	private List<int> _searchResult = new List<int>();

	private List<MapGridItemCtrl> _searchGridResult = new List<MapGridItemCtrl>();

	private List<GridVector> _searchGridPosResult = new List<GridVector>();

	private List<BaseUnitModel> _searchUnitModelResult = new List<BaseUnitModel>();

	public SkillSearchUnitAroundPos(int range, bool isManhattan)
	{
		RefreshInit(range, isManhattan);
	}

	public SkillSearchUnitAroundPos(List<GridVector> skillRangeGrids)
	{
		_searchGridList = skillRangeGrids;
	}

	public void RefreshInit(int range, bool isManhattan)
	{
		if (isManhattan)
		{
			ManhattanSearch(range);
		}
		else
		{
			AroundSearch(range);
		}
	}

	private void ManhattanSearch(int count)
	{
		int num = count * -1;
		int num2 = count * -1;
		for (int i = num2; i <= count; i++)
		{
			for (int j = num; j <= count; j++)
			{
				if (j != 0 || i != 0)
				{
					int num3 = Mathf.Abs(j) + Mathf.Abs(i);
					if (num3 <= count)
					{
						_searchGridList.Add(new GridVector(j, i));
					}
				}
			}
		}
	}

	private void AroundSearch(int count)
	{
		int num = count * -1;
		int num2 = count * -1;
		for (int i = num2; i <= count; i++)
		{
			for (int j = num; j <= count; j++)
			{
				if (j != 0 || i != 0)
				{
					_searchGridList.Add(new GridVector(j, i));
				}
			}
		}
	}

	private void SetRealSearchGrid(GridVector pos)
	{
		for (int i = 0; i < _searchGridList.Count; i++)
		{
			_searchGridList.get_Item(i) += pos;
		}
	}

	private void RevertSearchGrid(GridVector pos)
	{
		for (int i = 0; i < _searchGridList.Count; i++)
		{
			_searchGridList.get_Item(i) -= pos;
		}
	}

	public List<int> OnSearch(GridVector pos)
	{
		_searchResult.Clear();
		SetRealSearchGrid(pos);
		for (int i = 0; i < _searchGridList.Count; i++)
		{
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(_searchGridList.get_Item(i));
			if (byPos != null && byPos.hasUnit && !byPos.curUnit.IsDead && (int)byPos.curUnit.Hp > 0 && !_searchResult.Contains(byPos.curUnit.dynamicId))
			{
				_searchResult.Add(byPos.curUnit.dynamicId);
			}
		}
		RevertSearchGrid(pos);
		return _searchResult;
	}

	public List<BaseUnitModel> OnSearchUnitModel(GridVector pos)
	{
		_searchUnitModelResult.Clear();
		SetRealSearchGrid(pos);
		for (int i = 0; i < _searchGridList.Count; i++)
		{
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(_searchGridList.get_Item(i));
			if (byPos != null && byPos.hasUnit && !byPos.curUnit.IsDead && (int)byPos.curUnit.Hp > 0 && !_searchUnitModelResult.Contains(byPos.curUnit))
			{
				_searchUnitModelResult.Add(byPos.curUnit);
			}
		}
		RevertSearchGrid(pos);
		return _searchUnitModelResult;
	}

	public List<MapGridItemCtrl> OnSearchGrid(GridVector pos)
	{
		_searchGridResult.Clear();
		SetRealSearchGrid(pos);
		for (int i = 0; i < _searchGridList.Count; i++)
		{
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(_searchGridList.get_Item(i));
			if (byPos != null)
			{
				_searchGridResult.Add(byPos);
			}
		}
		RevertSearchGrid(pos);
		return _searchGridResult;
	}

	public List<MapGridItemCtrl> OnGetGrid(GridVector pos)
	{
		_searchGridResult.Clear();
		SetRealSearchGrid(pos);
		for (int i = 0; i < _searchGridList.Count; i++)
		{
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(_searchGridList.get_Item(i));
			if (byPos != null)
			{
				_searchGridResult.Add(byPos);
			}
		}
		RevertSearchGrid(pos);
		return _searchGridResult;
	}

	public List<GridVector> OnSearchGridPos(GridVector pos)
	{
		_searchGridPosResult.Clear();
		SetRealSearchGrid(pos);
		for (int i = 0; i < _searchGridList.Count; i++)
		{
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(_searchGridList.get_Item(i));
			if (byPos != null)
			{
				_searchGridPosResult.Add(byPos.gridPos);
			}
		}
		RevertSearchGrid(pos);
		return _searchGridPosResult;
	}

	public void OnClear()
	{
		_searchGridList.Clear();
		_searchResult.Clear();
		_searchGridResult.Clear();
	}
}
