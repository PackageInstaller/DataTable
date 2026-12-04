using System;
using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Onigao.Game;

public abstract class BaseUILinearIncreasingList<T> : BaseUIList<T> where T : UIBaseNode, new()
{
	protected List<T> _activeNodes = new List<T>();

	public List<T> nodes => _activeNodes;

	public BaseUILinearIncreasingList(GameObject root, UIListRefreshCallack<T> onNodeRefresh)
		: base(root, onNodeRefresh)
	{
	}

	protected abstract T CreateNode();

	protected abstract void OnHideAll();

	protected void HideAll()
	{
		OnHideAll();
		_selector?.ClearCache();
	}

	public virtual void RefillCells(int totalCount, int selectIndex = 0)
	{
		SetActive(isActive: true);
		HideAll();
		_selector?.OnBeginRefill(_toggleGroup);
		for (int i = 0; i < totalCount; i++)
		{
			T val = CreateNode();
			_activeNodes.Add(val);
			OnNodeRefresh(val, i);
			_selector?.OnItemNodeRefresh(val, i);
		}
		_selector?.OnEndRefill(selectIndex, totalCount);
	}

	public override void RefreshCells()
	{
		for (int i = 0; i < _activeNodes.Count; i++)
		{
			T node = _activeNodes.get_Item(i);
			OnNodeRefresh(node, i);
		}
	}

	public override void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		if (!_needUpdate)
		{
			return;
		}
		for (int num = _activeNodes.Count - 1; num >= 0; num--)
		{
			T val = _activeNodes.get_Item(num);
			if (val.isActive)
			{
				val.Update(deltaTime, unscaledDeltaTime);
			}
		}
	}

	[Obsolete]
	public T GetItemNode(int index)
	{
		if (index < 0 || index >= _activeNodes.Count)
		{
			return null;
		}
		return _activeNodes.get_Item(index);
	}

	public override void Dispose()
	{
		HideAll();
		base.Dispose();
	}
}
