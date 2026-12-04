using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.Game;

public abstract class BaseUISelector<T> : IDisposable where T : UIBaseNode
{
	protected int _maxDataCount;

	public abstract HashSet<int> selectedIndexes { get; protected set; }

	public abstract void OnBeginRefill(ExToggleGroup toggleGroup);

	public abstract void OnEndRefill(int defaultSelect, int maxDataCount);

	public abstract void OnItemNodeRefresh(T uiNode, int index);

	public abstract void RemoveCache(GameObject gameObject);

	public abstract void ClearCache();

	public abstract void SetSelected(int index, bool isOn, bool needNotify);

	public abstract void Dispose();

	protected void SetSelected(Selectable component, bool isSelected, bool needNotify)
	{
		if (!(component is ExToggle exToggle))
		{
			if (component is ExButton exButton)
			{
				exButton.SetSelectState(isSelected, needNotify);
			}
		}
		else if (needNotify)
		{
			exToggle.isOn = isSelected;
		}
		else
		{
			exToggle.SetIsOnWithoutNotify(isSelected);
		}
	}
}
