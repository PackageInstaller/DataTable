using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.Game;

public class UIListSelectDispatcher<T> : BaseUISelector<T> where T : UIBaseNode
{
	private class Cache : IReusableClass
	{
		public T node;

		public Selectable component;

		public int index = -1;

		public uint MaxStore => 50u;

		public void OnReset()
		{
			node = null;
			component = null;
			index = -1;
		}
	}

	private Dictionary<GameObject, Cache> _objCacheMap = new Dictionary<GameObject, Cache>();

	private UIListSelectorValueChanged<T> _OnInteract;

	public override HashSet<int> selectedIndexes { get; protected set; } = new HashSet<int>();

	public override void OnBeginRefill(ExToggleGroup toggleGroup)
	{
		selectedIndexes.Clear();
	}

	public override void OnEndRefill(int defaultSelectIndex, int maxDataCount)
	{
		_maxDataCount = maxDataCount;
		SetSelected(defaultSelectIndex, isOn: true, needNotify: true);
	}

	public override void OnItemNodeRefresh(T uiNode, int index)
	{
		if (!_objCacheMap.TryGetValue(uiNode.gameObject, out var value))
		{
			value = ClassPool<Cache>.Get();
			value.node = uiNode;
			Selectable component = uiNode.gameObject.GetComponent<ExToggle>();
			if (component != null)
			{
				(component as ExToggle).systemOnValueChanged = OnToggleValueChanged;
			}
			else
			{
				component = uiNode.gameObject.GetComponent<ExButton>();
				if (!(component != null))
				{
					Debug.LogError("UIList item 上没有绑定ExToggle或ExButton，UIListSelectDispatcher不支持。");
					return;
				}
				ExButton exButton = component as ExButton;
				if (exButton.isSelectable)
				{
					exButton.systemOnValueChanged = OnBtnValueChanged;
				}
				else
				{
					exButton.systemCallClick = (Action<ExButton>)Delegate.Combine(exButton.systemCallClick, new Action<ExButton>(OnBtnClicked));
				}
			}
			value.component = component;
			_objCacheMap.Add(uiNode.gameObject, value);
		}
		value.index = index;
		SetSelected(value.component, selectedIndexes.Contains(index), needNotify: false);
	}

	public override void RemoveCache(GameObject gameObject)
	{
		if (_objCacheMap.TryGetValue(gameObject, out var value))
		{
			SetSelected(value.component, isSelected: false, needNotify: false);
			ClassPool<Cache>.Put(value);
			_objCacheMap.Remove(gameObject);
		}
	}

	public override void ClearCache()
	{
		foreach (Cache value in _objCacheMap.Values)
		{
			ClassPool<Cache>.Put(value);
		}
		_objCacheMap.Clear();
		_maxDataCount = 0;
	}

	public override void SetSelected(int index, bool isOn, bool needNotify)
	{
		if (index == -1 || _maxDataCount == 0)
		{
			return;
		}
		if (index >= _maxDataCount)
		{
			LogGame.LogWarning($"设置的选择索引[{index}]超过数据总长度[{_maxDataCount}], 以改为选择最后一个数据。");
			index = _maxDataCount - 1;
		}
		bool flag = false;
		foreach (Cache value in _objCacheMap.Values)
		{
			if (value.index == index)
			{
				SetSelected(value.component, isOn, needNotify);
				flag = true;
				break;
			}
		}
		if (!flag || !needNotify)
		{
			ChangeSelectData(index, isOn);
		}
		if (!flag && needNotify)
		{
			_OnInteract?.Invoke(index, null, isOn);
		}
	}

	public override void Dispose()
	{
		ClearCache();
	}

	public void Initialize(UIListSelectorValueChanged<T> onInteract)
	{
		_OnInteract = onInteract;
	}

	private void OnToggleValueChanged(ExToggle tog, bool isOn)
	{
		OnSelectableValueChanged(tog, isOn);
	}

	private void OnBtnValueChanged(ExButton btn, bool isOn)
	{
		OnSelectableValueChanged(btn, isOn);
	}

	private void OnBtnClicked(ExButton btn)
	{
		OnSelectableValueChanged(btn, isOn: false);
	}

	private void OnSelectableValueChanged(Selectable com, bool isOn)
	{
		if (_objCacheMap.TryGetValue(com.gameObject, out var value))
		{
			int index = value.index;
			ChangeSelectData(index, isOn);
			_OnInteract?.Invoke(index, value.node, isOn);
		}
	}

	private void ChangeSelectData(int index, bool isOn)
	{
		if (isOn)
		{
			selectedIndexes.Add(index);
		}
		else
		{
			selectedIndexes.Remove(index);
		}
	}
}
