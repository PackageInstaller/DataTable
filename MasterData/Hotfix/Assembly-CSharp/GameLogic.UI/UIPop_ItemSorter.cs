using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Helper;
using UnityEngine;
using UnityEngine.Events;

namespace GameLogic.UI;

public class UIPop_ItemSorter : MonoBehaviour
{
	private static readonly int SORTER_SELECT_COUNT = 5;

	public GameObject[] arrObj_select = new GameObject[SORTER_SELECT_COUNT];

	public GameObject[] arrObj_cutoff = new GameObject[SORTER_SELECT_COUNT];

	public UILabel[] arrLabel_title = new UILabel[SORTER_SELECT_COUNT];

	public UI2DSprite uiSprite_order;

	public UnityEvent event_open;

	public UnityEvent event_close;

	private SortOrder _currentOrder;

	private List<SortType> _listCond = new List<SortType>();

	private List<SortType> _currentSort = new List<SortType>();

	private Action<List<SortType>, SortOrder> _doClick;

	private bool _isOpen;

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__TouchBegin>(CallBack_ClosePanel);
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__TouchBegin>(CallBack_ClosePanel);
	}

	public void CB_SetType()
	{
		if (!_isOpen)
		{
			OpenPanel();
		}
	}

	public void CB_Select1()
	{
		DoSelect(0);
		_doClick?.Invoke(_currentSort, _currentOrder);
	}

	public void CB_Select2()
	{
		DoSelect(1);
		_doClick?.Invoke(_currentSort, _currentOrder);
	}

	public void CB_Select3()
	{
		DoSelect(2);
		_doClick?.Invoke(_currentSort, _currentOrder);
	}

	public void CB_Select4()
	{
		DoSelect(3);
		_doClick?.Invoke(_currentSort, _currentOrder);
	}

	public void CB_Select5()
	{
		DoSelect(4);
		_doClick?.Invoke(_currentSort, _currentOrder);
	}

	public void CB_SetOrder()
	{
		_currentOrder = ((_currentOrder == SortOrder.Descend) ? SortOrder.Ascend : SortOrder.Descend);
		uiSprite_order.flip = ((_currentOrder != SortOrder.Descend) ? UIBasicSprite.Flip.Vertically : UIBasicSprite.Flip.Nothing);
		_doClick?.Invoke(_currentSort, _currentOrder);
	}

	public void RP_RefreshSort(SortType sortType, SortOrder sortOrder)
	{
		_currentOrder = sortOrder;
		uiSprite_order.flip = ((sortOrder != SortOrder.Descend) ? UIBasicSprite.Flip.Vertically : UIBasicSprite.Flip.Nothing);
	}

	private void CallBack_ClosePanel(Touch touch)
	{
		if (_isOpen)
		{
			StartCoroutine(RespondClosePanel());
		}
	}

	public void InitData(List<SortType> listCond, Action<List<SortType>, SortOrder> doClick)
	{
		if (listCond != null)
		{
			_listCond = listCond;
			for (int i = 0; i < _listCond.Count; i++)
			{
				_currentSort.Add(_listCond.get_Item(i));
			}
			_doClick = doClick;
			DoSelect(0);
			ClosePanel();
		}
	}

	public void OpenPanel()
	{
		if (_isOpen)
		{
			return;
		}
		for (int i = 0; i < SORTER_SELECT_COUNT; i++)
		{
			if (i + 1 < _currentSort.Count)
			{
				GLMisc.SetActive(arrObj_select[i], in_enable: true);
				GLMisc.SetActive(arrObj_cutoff[i], i + 1 < _currentSort.Count - 1);
				arrLabel_title[i].text = Localization.Get("UI_SortType_" + _currentSort.get_Item(i + 1));
			}
			else
			{
				GLMisc.SetActive(arrObj_select[i], in_enable: false);
			}
		}
		event_open?.Invoke();
		_isOpen = true;
	}

	public void ClosePanel()
	{
		if (!_isOpen)
		{
			return;
		}
		if (event_close == null)
		{
			for (int i = 0; i < SORTER_SELECT_COUNT; i++)
			{
				GLMisc.SetActive(arrObj_select[i], in_enable: false);
			}
		}
		else
		{
			event_close.Invoke();
		}
		_isOpen = false;
	}

	private IEnumerator RespondClosePanel()
	{
		yield return new WaitForEndOfFrame();
		ClosePanel();
	}

	private void DoSelect(int index)
	{
		if (index + 1 >= _currentSort.Count)
		{
			return;
		}
		SortType sortType = _currentSort.get_Item(index + 1);
		_currentSort.Clear();
		_currentSort.Add(sortType);
		for (int i = 0; i < _listCond.Count; i++)
		{
			if (sortType != _listCond.get_Item(i))
			{
				_currentSort.Add(_listCond.get_Item(i));
			}
		}
	}
}
