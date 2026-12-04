using System;
using System.Collections.Generic;
using System.Linq;
using IQIGame.Onigao.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.Game;

public abstract class BaseUIList<T> : IUpdatableUIList, IUIList, IDisposable where T : UIBaseNode, new()
{
	protected GameObject _root;

	protected bool _isRootActive;

	protected UIListRefreshCallack<T> _onNodeRefresh;

	protected ExToggleGroup _toggleGroup;

	protected BaseUISelector<T> _selector;

	protected bool _needUpdate;

	public int singleSelectedIndex
	{
		get
		{
			if (_selector != null)
			{
				if (_selector.selectedIndexes.Count != 0)
				{
					return _selector.selectedIndexes.First();
				}
				return -1;
			}
			return -1;
		}
	}

	public HashSet<int> selectedIndexs => _selector?.selectedIndexes;

	public bool needUpdate => _needUpdate;

	public BaseUIList(GameObject root, UIListRefreshCallack<T> onNodeRefresh)
	{
		_root = root;
		_isRootActive = _root.activeSelf;
		_onNodeRefresh = onNodeRefresh;
	}

	protected void RegisterItem(GameObject item)
	{
		ExToggle component = item.GetComponent<ExToggle>();
		if (component != null)
		{
			ToggleGroup toggleGroup = component.group;
			if (toggleGroup != null && !(toggleGroup is ExToggleGroup))
			{
				LogGame.LogError("请不要使用原生ToggleGroup，使用ExToggleGroup");
			}
			else
			{
				_toggleGroup = toggleGroup as ExToggleGroup;
			}
		}
	}

	public abstract void OnUpdate(float deltaTime, float unscaledDeltaTime);

	public abstract void RefreshCells();

	public virtual void InitSelector(UnitSelectType selectedType, UIListSelectorValueChanged<T> onValueChanged)
	{
		if (_selector == null)
		{
			InitSelector(new UIListSelector<T>.SelectorData
			{
				selectedType = selectedType,
				maxSelectCount = 1,
				onValueChanged = onValueChanged
			});
		}
	}

	public void InitSelector(UIListSelectorValueChanged<T> onValueChanged)
	{
		InitSelector(UnitSelectType.ByExToggle, onValueChanged);
	}

	public virtual void InitSelector(UIListSelector<T>.SelectorData data)
	{
		if (_selector == null)
		{
			UIListSelector<T> uIListSelector = new UIListSelector<T>();
			uIListSelector.Initialize(data);
			_selector = uIListSelector;
		}
	}

	public void SetMaxSelectCount(int maxSelectCount, Action onClickWhenSelectionFull = null)
	{
		if (_selector == null)
		{
			LogGame.LogError("没有初始化选择器，不能设置选择数量上限。");
		}
		else if (!(_selector is UIListSelector<T>))
		{
			LogGame.LogError("只有UIListSelector支持设置最大选择数。");
		}
		else
		{
			(_selector as UIListSelector<T>).SetMaxSelectCount(maxSelectCount, onClickWhenSelectionFull);
		}
	}

	public void InitSelectDispatcher(UIListSelectorValueChanged<T> onInteract)
	{
		if (_selector != null)
		{
			LogGame.LogError("选择器已存在，不能重复初始化。");
			return;
		}
		UIListSelectDispatcher<T> uIListSelectDispatcher = new UIListSelectDispatcher<T>();
		uIListSelectDispatcher.Initialize(onInteract);
		_selector = uIListSelectDispatcher;
	}

	public void InitUnitUpdate()
	{
		_needUpdate = true;
	}

	public void SetSelected(int selectIndex, bool isOn)
	{
		SetSelected(selectIndex, isOn, needNotify: true);
	}

	public void SetSelected(int selectIndex, bool isOn, bool needNotify)
	{
		_selector?.SetSelected(selectIndex, isOn, needNotify);
	}

	public void SetActive(bool isActive)
	{
		if (_isRootActive != isActive)
		{
			_isRootActive = isActive;
			_root?.SetActive(isActive);
		}
	}

	protected void OnNodeRefresh(T node, int index)
	{
		_onNodeRefresh?.Invoke(node, index);
	}

	public virtual void Dispose()
	{
		_onNodeRefresh = null;
		_root = null;
		_isRootActive = false;
		_selector?.Dispose();
		_selector = null;
	}
}
