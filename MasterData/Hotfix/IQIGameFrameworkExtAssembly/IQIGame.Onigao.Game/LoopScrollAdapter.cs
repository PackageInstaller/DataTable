using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.Game;

public class LoopScrollAdapter<T> : BaseUIList<T> where T : UIBaseNode, new()
{
	private UIBaseWindow belongWindow;

	private List<T> _tempUpdateList = new List<T>();

	private Dictionary<GameObject, T> _uiBaseNodePool = new Dictionary<GameObject, T>();

	private Dictionary<GameObject, T> _activeGoNodeMap = new Dictionary<GameObject, T>();

	private IExLoopScrollRect exLoopScrollRect { get; }

	private LoopScrollRectBase originLoopScrollRect { get; }

	public float horizontalNormalizedPosition
	{
		get
		{
			return originLoopScrollRect.horizontalNormalizedPosition;
		}
		set
		{
			originLoopScrollRect.horizontalNormalizedPosition = value;
		}
	}

	public float verticalNormalizedPosition
	{
		get
		{
			return originLoopScrollRect.verticalNormalizedPosition;
		}
		set
		{
			originLoopScrollRect.verticalNormalizedPosition = value;
		}
	}

	public Dictionary<GameObject, T> activeNodes => _activeGoNodeMap;

	public LoopScrollAdapter(IExLoopScrollRect loopScrollRect, UIBaseWindow baseWindow, UIListRefreshCallack<T> onNodeRefresh)
		: base(loopScrollRect.loopScrollRect.gameObject, onNodeRefresh)
	{
		loopScrollRect.eventObtainItemObject = OnObtainItemObject;
		loopScrollRect.eventReturnItemObject = OnReleaseItemObject;
		loopScrollRect.eventItemDataChange = OnItemDataChange;
		belongWindow = baseWindow;
		exLoopScrollRect = loopScrollRect;
		originLoopScrollRect = loopScrollRect.loopScrollRect;
		GameObject item = (GameObject)loopScrollRect.source.GetType().GetField("prefab", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(loopScrollRect.source);
		RegisterItem(item);
	}

	public override void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		if (!_needUpdate)
		{
			return;
		}
		_tempUpdateList.AddRange(_activeGoNodeMap.Values);
		foreach (T tempUpdate in _tempUpdateList)
		{
			if (tempUpdate.isActive)
			{
				tempUpdate.Update(deltaTime, unscaledDeltaTime);
			}
		}
		_tempUpdateList.Clear();
	}

	public void RefillCells(int totalCount, int defaultSelect = 0)
	{
		_selector?.OnBeginRefill(_toggleGroup);
		SetActive(isActive: true);
		originLoopScrollRect.totalCount = totalCount;
		originLoopScrollRect.RefillCells();
		_selector?.OnEndRefill(defaultSelect, totalCount);
	}

	public void RefillCellsToIndex(int totalCount, int startIndex = 0)
	{
		_selector?.OnBeginRefill(_toggleGroup);
		SetActive(isActive: true);
		originLoopScrollRect.totalCount = totalCount;
		originLoopScrollRect.RefillCells(startIndex);
		_selector?.OnEndRefill(startIndex, totalCount);
	}

	public override void RefreshCells()
	{
		originLoopScrollRect.RefreshCells();
	}

	public void ScrollToCell(int index, float speed)
	{
		originLoopScrollRect.ScrollToCell(index, speed);
	}

	public void ScrollToCellWithinTime(int index, float time)
	{
		originLoopScrollRect.ScrollToCellWithinTime(index, time);
	}

	public void SetTotalCount(int totalCount)
	{
		originLoopScrollRect.totalCount = totalCount;
	}

	public void StopMovement()
	{
		originLoopScrollRect.StopMovement();
	}

	private void OnObtainItemObject(GameObject gobj)
	{
		if (_uiBaseNodePool.TryGetValue(gobj, out var value))
		{
			_uiBaseNodePool.Remove(gobj);
		}
		else
		{
			value = new T();
			value.Init(gobj, belongWindow);
		}
		_activeGoNodeMap.Add(gobj, value);
		value.Show();
	}

	private void OnReleaseItemObject(GameObject gobj)
	{
		if (_activeGoNodeMap.TryGetValue(gobj, out var value))
		{
			value.Hide();
			_uiBaseNodePool.Add(value.gameObject, value);
			_activeGoNodeMap.Remove(value.gameObject);
			_selector?.RemoveCache(gobj);
		}
	}

	private void OnItemDataChange(GameObject gobj, int index)
	{
		if (!_activeGoNodeMap.ContainsKey(gobj))
		{
			OnObtainItemObject(gobj);
		}
		T val = _activeGoNodeMap.get_Item(gobj);
		_selector?.OnItemNodeRefresh(val, index);
		OnNodeRefresh(val, index);
	}

	public override void InitSelector(UnitSelectType selectedType, UIListSelectorValueChanged<T> onValueChanged)
	{
		InitSelector(new UIListSelector<T>.SelectorData
		{
			selectedType = selectedType,
			maxSelectCount = 1,
			isLoopList = true,
			onValueChanged = onValueChanged
		});
	}

	public override void InitSelector(UIListSelector<T>.SelectorData data)
	{
		if (_selector == null)
		{
			UIListSelector<T> uIListSelector = new UIListSelector<T>();
			data.isLoopList = true;
			uIListSelector.Initialize(data);
			_selector = uIListSelector;
		}
	}

	public override void Dispose()
	{
		exLoopScrollRect.eventObtainItemObject = null;
		exLoopScrollRect.eventReturnItemObject = null;
		exLoopScrollRect.eventItemDataChange = null;
		belongWindow = null;
		_uiBaseNodePool.AddRange(_activeGoNodeMap);
		_activeGoNodeMap.Clear();
		foreach (T value in _uiBaseNodePool.Values)
		{
			value.Dispose();
		}
		_uiBaseNodePool.Clear();
		base.Dispose();
	}
}
