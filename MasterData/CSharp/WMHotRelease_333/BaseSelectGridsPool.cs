using System.Collections.Generic;
using UnityEngine;

public abstract class BaseSelectGridsPool
{
	protected List<BaseSelectGrid> _gridPool = new List<BaseSelectGrid>();

	protected int _currentUseCount;

	protected GameObject _go;

	protected Dictionary<string, BaseSelectGrid> _gridDic;

	public virtual void ShowGrids(List<GridVector> pos, GridVector curPos, MapGridType gridType, bool yieldShow = true)
	{
		BeforeReuseGrids(pos);
		for (int i = 0; i < pos.Count; i++)
		{
			int index = i + _currentUseCount - pos.Count;
			float yield = ((gridType != MapGridType.Walkable) ? 0f : 0f);
			_gridPool.get_Item(index).Show(pos.get_Item(i), MapCtrl.ToWorldPosWithHeight(pos.get_Item(i), offsetForZFight: true), gridType, yield);
			_gridDic.set_Item(pos.get_Item(i).ToString(), _gridPool.get_Item(index));
		}
	}

	public void AddToEnough(int needCount)
	{
		while (_gridPool.Count - _currentUseCount < needCount)
		{
			CreateNewGrid(13);
		}
	}

	public void BeforeReuseGrids(List<GridVector> pos)
	{
		if (_gridPool.Count - _currentUseCount < pos.Count)
		{
			AddToEnough(pos.Count);
		}
		_currentUseCount += pos.Count;
	}

	public abstract void CreateNewGrid(int count);

	public void RecycleAll()
	{
		while (_currentUseCount > 0)
		{
			_gridPool.get_Item(--_currentUseCount).Recycle();
		}
	}
}
