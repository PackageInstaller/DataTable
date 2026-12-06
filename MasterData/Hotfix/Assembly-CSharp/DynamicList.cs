using System;
using System.Collections.Generic;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public abstract class DynamicList<TComponent, TData> : MonoBehaviour where TComponent : UIComponentBase
{
	public UIPanel uiPanel;

	public UIScrollView uiScrollView;

	public Transform uiTrans_addTo;

	private int _itemIndex;

	private Transform uiTrans_panel;

	private Action<TComponent, TData, int> _cb_initItem;

	protected int _NUMBER_PER_LINE = 1;

	protected int _MAX_ITEM_SHOW_LINE = 10;

	protected int _REFRESH_THRESHOLD = int.MaxValue;

	protected int _FIX_OFFSET;

	protected int _ITEM_POSTION_OFFSET;

	protected int _DRAG_DIRECTION;

	protected float _SHOW_SIZE = 3f;

	protected List<TComponent> _listComponent = new List<TComponent>();

	protected List<TData> _listItemData = new List<TData>();

	private bool _lock;

	protected virtual void Update()
	{
		if (_lock)
		{
			if (_DRAG_DIRECTION == 0)
			{
				if (uiTrans_panel.localPosition.y - (float)_FIX_OFFSET > (float)_REFRESH_THRESHOLD && uiTrans_panel.localPosition.y + (float)_FIX_OFFSET < ((float)(_listItemData.Count - 1) - _SHOW_SIZE) * (float)_REFRESH_THRESHOLD)
				{
					_lock = false;
				}
			}
			else if (uiTrans_panel.localPosition.x - (float)_FIX_OFFSET < (float)(-_REFRESH_THRESHOLD) && uiTrans_panel.localPosition.x + (float)_FIX_OFFSET > (0f - ((float)(_listItemData.Count - 1) - _SHOW_SIZE)) * (float)_REFRESH_THRESHOLD)
			{
				_lock = false;
			}
		}
		else
		{
			updateDynamicItem(_cb_initItem);
		}
	}

	protected abstract void initItemListData(List<TData> in_listData);

	protected abstract void callback_refreshItem(TComponent in_component, TData in_data, int in_idx);

	protected abstract int findIndex(int in_dataId);

	protected virtual void init(List<TData> in_listData)
	{
		if (uiTrans_panel == null)
		{
			uiTrans_panel = uiPanel.gameObject.transform;
		}
		if (_ITEM_POSTION_OFFSET == 0)
		{
			_ITEM_POSTION_OFFSET = _MAX_ITEM_SHOW_LINE * _REFRESH_THRESHOLD;
		}
		_listItemData.Clear();
		_listComponent.Clear();
		initItemListData(in_listData);
		_cb_initItem = callback_refreshItem;
	}

	public virtual void ClearComponent()
	{
		for (int num = _listComponent.Count - 1; num >= 0; num--)
		{
			GLMisc.ReleaseUIComponent(_listComponent.get_Item(num));
		}
		_listComponent.Clear();
		_listItemData.Clear();
		_itemIndex = 0;
	}

	public void CenterAtStep(int in_uniId)
	{
		int num = -1;
		num = findIndex(in_uniId);
		if (num >= 0)
		{
			int num2 = num / _NUMBER_PER_LINE;
			for (int i = 0; i < num2; i++)
			{
				int in_endIndex = i * _NUMBER_PER_LINE;
				repositionPrefab(in_endIndex, _cb_initItem);
			}
			float num3 = Mathf.Min(Mathf.Ceil((float)_listItemData.Count / (float)_NUMBER_PER_LINE) - _SHOW_SIZE, num2) * (float)_REFRESH_THRESHOLD;
			if (_DRAG_DIRECTION == 0)
			{
				uiScrollView.MoveRelative(new Vector3(0f, num3, 0f));
			}
			else
			{
				uiScrollView.MoveRelative(new Vector3(num3, 0f, 0f));
			}
		}
	}

	protected void updateDynamicItem(Action<TComponent, TData, int> callback_init)
	{
		if (!(uiPanel == null) && !(uiTrans_panel == null))
		{
			Vector3 localPosition = uiTrans_panel.localPosition;
			int num = 0;
			num = ((_DRAG_DIRECTION != 0) ? ((int)Mathf.Floor((localPosition.x - (float)_FIX_OFFSET) / (float)_REFRESH_THRESHOLD) * _NUMBER_PER_LINE) : ((int)Mathf.Floor((localPosition.y - (float)_FIX_OFFSET) / (float)_REFRESH_THRESHOLD) * _NUMBER_PER_LINE));
			repositionPrefab(num, callback_init);
		}
	}

	protected void removeItem(Func<TData, int, bool> comparator, int cond, Action finish)
	{
		if (comparator == null)
		{
			return;
		}
		for (int i = 0; i < _listItemData.Count; i++)
		{
			if (comparator(_listItemData.get_Item(i), cond))
			{
				_listItemData.RemoveAt(i);
				break;
			}
		}
		if (_itemIndex < 0)
		{
			_itemIndex = 0;
		}
		for (int j = 0; j < _listComponent.Count; j++)
		{
			if (_itemIndex + j < _listItemData.Count)
			{
				_cb_initItem(_listComponent.get_Item(j), _listItemData.get_Item(_itemIndex + j), _itemIndex + j);
				if (!GLMisc.GetActive(_listComponent.get_Item(j).gameObject))
				{
					GLMisc.SetActive(_listComponent.get_Item(j).gameObject, in_enable: true);
				}
			}
			else if (GLMisc.GetActive(_listComponent.get_Item(j).gameObject))
			{
				GLMisc.SetActive(_listComponent.get_Item(j).gameObject, in_enable: false);
			}
		}
	}

	private void repositionPrefab(int in_endIndex, Action<TComponent, TData, int> callback_init)
	{
		if (in_endIndex < 0 || (float)in_endIndex > (Mathf.Ceil((float)_listItemData.Count / (float)_NUMBER_PER_LINE) - (float)_MAX_ITEM_SHOW_LINE) * (float)_NUMBER_PER_LINE)
		{
			_lock = true;
		}
		else
		{
			if (in_endIndex == _itemIndex)
			{
				return;
			}
			if (in_endIndex > _itemIndex)
			{
				_itemIndex += _NUMBER_PER_LINE;
				for (int i = 0; i < _NUMBER_PER_LINE; i++)
				{
					TComponent val = _listComponent.get_Item(0);
					Vector3 localPosition = val.gameObject.transform.localPosition;
					if (_DRAG_DIRECTION == 0)
					{
						localPosition.y -= _ITEM_POSTION_OFFSET;
					}
					else
					{
						localPosition.x -= _ITEM_POSTION_OFFSET;
					}
					val.gameObject.transform.localPosition = localPosition;
					_listComponent.RemoveAt(0);
					_listComponent.Add(val);
					int num = _itemIndex + _NUMBER_PER_LINE * (_MAX_ITEM_SHOW_LINE - 1) + i;
					if (num < _listItemData.Count)
					{
						callback_init?.Invoke(val, _listItemData.get_Item(num), num);
						GLMisc.SetActive(val.gameObject, in_enable: true);
					}
					else
					{
						GLMisc.SetActive(val.gameObject, in_enable: false);
					}
				}
			}
			else
			{
				_itemIndex -= _NUMBER_PER_LINE;
				for (int j = 0; j < _NUMBER_PER_LINE; j++)
				{
					TComponent val2 = _listComponent.get_Item(_listComponent.Count - 1);
					Vector3 localPosition2 = val2.gameObject.transform.localPosition;
					if (_DRAG_DIRECTION == 0)
					{
						localPosition2.y += _ITEM_POSTION_OFFSET;
					}
					else
					{
						localPosition2.x += _ITEM_POSTION_OFFSET;
					}
					val2.gameObject.transform.localPosition = localPosition2;
					_listComponent.RemoveAt(_listComponent.Count - 1);
					_listComponent.Insert(0, val2);
					int num2 = _itemIndex + _NUMBER_PER_LINE - j - 1;
					if (num2 < _listItemData.Count)
					{
						callback_init?.Invoke(val2, _listItemData.get_Item(num2), num2);
						GLMisc.SetActive(val2.gameObject, in_enable: true);
					}
					else
					{
						GLMisc.SetActive(val2.gameObject, in_enable: false);
					}
				}
			}
			repositionPrefab(in_endIndex, _cb_initItem);
		}
	}
}
