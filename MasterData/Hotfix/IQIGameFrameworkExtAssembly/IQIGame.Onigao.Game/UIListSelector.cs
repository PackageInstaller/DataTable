using System;
using System.Collections.Generic;
using System.Linq;
using IQIGame.Onigao.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.Game;

public class UIListSelector<T> : BaseUISelector<T> where T : UIBaseNode
{
	public struct SelectorData
	{
		public UnitSelectType selectedType;

		public int maxSelectCount;

		public bool isLoopList;

		public UIListSelectorValueChanged<T> onValueChanged;

		public Func<int, bool> callCheckCanSelect;

		public Action onClickWhenSelectionFull;
	}

	internal class ListItemCache : IReusableClass
	{
		public T node;

		public Selectable component;

		public int listIndex = -1;

		public uint MaxStore => 50u;

		public void OnReset()
		{
			node = null;
			component = null;
			listIndex = -1;
		}
	}

	private SelectorData _currentData;

	private Dictionary<GameObject, ListItemCache> _goCacheMap = new Dictionary<GameObject, ListItemCache>();

	private ExToggleGroup _toggleGroup;

	private bool? _originalAllowSwitchOff;

	public UnitSelectType selectedType => _currentData.selectedType;

	private int singleSelectedIndex
	{
		get
		{
			if (selectedIndexes.Count != 0)
			{
				return selectedIndexes.First();
			}
			return -1;
		}
	}

	public override HashSet<int> selectedIndexes { get; protected set; } = new HashSet<int>();

	public void Initialize(SelectorData data)
	{
		if (data.selectedType == UnitSelectType.None)
		{
			LogGame.LogError("初始化UI List失败：选择器类型为None。");
		}
		_currentData = data;
	}

	public void SetMaxSelectCount(int maxSelectCount, Action onClickWhenSelectionFull = null)
	{
		_currentData.maxSelectCount = maxSelectCount;
		_currentData.onClickWhenSelectionFull = onClickWhenSelectionFull;
	}

	public override void OnBeginRefill(ExToggleGroup toggleGroup)
	{
		ClearInnerSelectData();
		_toggleGroup = toggleGroup;
		if (_toggleGroup != null)
		{
			_originalAllowSwitchOff = _originalAllowSwitchOff ?? _toggleGroup.allowSwitchOff;
			_toggleGroup.allowSwitchOff = true;
		}
	}

	public override void OnEndRefill(int defaultSelect, int maxCount)
	{
		_maxDataCount = maxCount;
		SetSelected(defaultSelect, isOn: true, needNotify: true);
		if (!_currentData.isLoopList && _toggleGroup != null)
		{
			_toggleGroup.allowSwitchOff = _originalAllowSwitchOff.Value;
		}
	}

	public override void OnItemNodeRefresh(T uiNode, int index)
	{
		if (!_goCacheMap.TryGetValue(uiNode.gameObject, out var value))
		{
			value = ClassPool<ListItemCache>.Get();
			value.node = uiNode;
			switch (selectedType)
			{
			case UnitSelectType.ByExToggle:
			{
				ExToggle exToggle = uiNode.gameObject.GetComponent<ExToggle>();
				if (exToggle == null)
				{
					exToggle = uiNode.gameObject.AddComponent<ExToggle>();
					if (_toggleGroup == null)
					{
						_toggleGroup = uiNode.gameObject.transform.parent.gameObject.GetComponent<ExToggleGroup>();
						if (_toggleGroup == null)
						{
							_toggleGroup = uiNode.gameObject.transform.parent.gameObject.AddComponent<ExToggleGroup>();
							_toggleGroup.allowSwitchOff = false;
						}
						_originalAllowSwitchOff = _toggleGroup.allowSwitchOff;
					}
					exToggle.group = _toggleGroup;
				}
				exToggle.systemOnValueChanged = OnToggleValueChanged;
				exToggle.funcCheckIsCanClick = CheckIsCanClick;
				exToggle.onClickWhenForbidden = OnClickWhenForbidden;
				value.component = exToggle;
				break;
			}
			case UnitSelectType.ByExButton:
			{
				ExButton component = uiNode.gameObject.GetComponent<ExButton>();
				if (component != null)
				{
					component.systemOnValueChanged = OnBtnValueChanged;
					component.funcCheckIsCanClick = CheckIsCanClick;
					component.onClickWhenForbidden = OnClickWhenForbidden;
					value.component = component;
				}
				else
				{
					LogGame.LogError("UIListSelector不支持自动添加ExButton，请事先绑好，因为UIList内只会使用ExButton的Select功能，该功能刚需选中节点，但自动绑定无法获知哪个节点是选中节点。");
				}
				break;
			}
			}
			_goCacheMap.Add(uiNode.gameObject, value);
		}
		value.listIndex = index;
		SetSelected(value.component, selectedIndexes.Contains(index), needNotify: false);
	}

	public override void RemoveCache(GameObject gameObject)
	{
		if (_goCacheMap.TryGetValue(gameObject, out var value))
		{
			SetSelected(value.component, isSelected: false, needNotify: false);
			ClassPool<ListItemCache>.Put(value);
			_goCacheMap.Remove(gameObject);
		}
	}

	public override void SetSelected(int index, bool isOn, bool needNotify)
	{
		if (index == -1 || _maxDataCount == 0)
		{
			return;
		}
		if (index >= _maxDataCount)
		{
			LogGame.LogError($"设置的选择索引[{index}]超过数据总长度[{_maxDataCount}], 已改为选择最后一个数据。");
			index = _maxDataCount - 1;
		}
		if (isOn && IsSelectionFull())
		{
			return;
		}
		bool flag = false;
		foreach (ListItemCache value in _goCacheMap.Values)
		{
			if (value.listIndex == index)
			{
				SetSelected(value.component, isOn, needNotify);
				flag = true;
				break;
			}
		}
		if ((!flag || !needNotify) && (ChangeSelectData(index, isOn) & needNotify))
		{
			_currentData.onValueChanged?.Invoke(index, null, isOn);
		}
	}

	private bool IsSelectionFull()
	{
		if (_currentData.maxSelectCount > 1)
		{
			return selectedIndexes.Count >= _currentData.maxSelectCount;
		}
		return false;
	}

	private void OnClickWhenForbidden()
	{
		if (IsSelectionFull())
		{
			_currentData.onClickWhenSelectionFull?.Invoke();
		}
	}

	private bool CheckIsCanClick(Selectable component)
	{
		if (_currentData.maxSelectCount == 0)
		{
			return false;
		}
		if (_currentData.isLoopList && _toggleGroup != null && !_originalAllowSwitchOff.Value && component is ExToggle { isOn: not false })
		{
			return false;
		}
		if (IsSelectionFull() && !(component is ExToggle { isOn: not false }))
		{
			return false;
		}
		if (_currentData.callCheckCanSelect != null && _goCacheMap.TryGetValue(component.gameObject, out var value))
		{
			return _currentData.callCheckCanSelect(value.listIndex);
		}
		return true;
	}

	private void OnToggleValueChanged(ExToggle tog, bool isOn)
	{
		OnSelectableValueChanged(tog, isOn);
	}

	private void OnBtnValueChanged(ExButton btn, bool isOn)
	{
		OnSelectableValueChanged(btn, isOn);
	}

	private void OnSelectableValueChanged(Selectable com, bool isOn)
	{
		if (isOn && _currentData.maxSelectCount == 1 && singleSelectedIndex != -1)
		{
			SetSelected(singleSelectedIndex, isOn: false, needNotify: false);
		}
		if (_goCacheMap.TryGetValue(com.gameObject, out var value))
		{
			int listIndex = value.listIndex;
			ChangeSelectData(listIndex, isOn);
			_currentData.onValueChanged?.Invoke(listIndex, value.node, isOn);
		}
	}

	private bool ChangeSelectData(int index, bool isOn)
	{
		if (isOn)
		{
			return selectedIndexes.Add(index);
		}
		return selectedIndexes.Remove(index);
	}

	private void ClearInnerSelectData()
	{
		selectedIndexes.Clear();
	}

	public override void ClearCache()
	{
		foreach (ListItemCache value in _goCacheMap.Values)
		{
			ClassPool<ListItemCache>.Put(value);
		}
		_goCacheMap.Clear();
		_maxDataCount = 0;
	}

	public override void Dispose()
	{
		_currentData = default;
		ClearInnerSelectData();
		ClearCache();
		_toggleGroup = null;
	}
}
