using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class WarehouseWindowController : AWindowController
{
	private enum EItemSortType
	{
		SortBy_Default,
		SortBy_Quality,
		SortBy_Count,
		_End
	}

	private MonoWarehouseWindowController _monoData;

	private ComDropdownItem _dropdownFilter;

	private ComDropdownItem _dropdownSort;

	private ModelItem _modelItem;

	private List<CommonTabData> _showTabList = new List<CommonTabData>();

	private List<ItemInfo> _itemInfos;

	private EBagTabType _curBagType = EBagTabType.Normal;

	private EItemQuality cur_quality;

	private int cur_type;

	private List<int> _typeList;

	private List<ItemInfo> _showList;

	private string sfx = "Ani_WarehouseWindowController_Cut";

	private EItemSortType cur_sortType = EItemSortType.SortBy_Quality;

	private bool cur_sortOrder = true;

	protected override void OnOpen()
	{
		if (_modelItem == null)
		{
			_modelItem = ModelFacade4All.GetModel<ModelItem>();
		}
		if (_dropdownFilter == null)
		{
			_dropdownFilter = _monoData.transFilter.GetComponent<ComDropdownItem>();
		}
		if (_dropdownSort == null)
		{
			_dropdownSort = _monoData.transSort.GetComponent<ComDropdownItem>();
		}
		_showList = CollectionPool<List<ItemInfo>, ItemInfo>.Get();
		if (Data != null)
		{
			WarehouseUIParam warehouseUIParam = Data as WarehouseUIParam;
			_curBagType = warehouseUIParam.type;
		}
		_showTabList.Clear();
		_showTabList.Add(GetTopTabData(EBagTabType.Normal));
		_showTabList.Add(GetTopTabData(EBagTabType.TrialCard));
		_showTabList.Add(GetTopTabData(EBagTabType.Other));
		InitDropdownSort();
		Signals.Get<OnItemDataRefresh>().AddListener(OnItemDataRefresh);
		Signals.Get<ScreenTopTabChangeSignal>().AddListener(OnScreenTopTabChangeSignal);
		_modelItem.OpenExpireShow();
	}

	protected override void OnClose()
	{
		_modelItem.Req_ReadItems((int)_curBagType, _typeList);
		_monoData.ComTitleBar.SetSelectChangeCallback(null);
		Signals.Get<OnItemDataRefresh>().RemoveListener(OnItemDataRefresh);
		Signals.Get<ScreenTopTabChangeSignal>().RemoveListener(OnScreenTopTabChangeSignal);
		if (_showList != null)
		{
			CollectionPool<List<ItemInfo>, ItemInfo>.Release(_showList);
			_showList = null;
		}
	}

	protected override void OnReset()
	{
		int num = 0;
		for (int i = 0; i < _showTabList.Count; i++)
		{
			if (_curBagType == (EBagTabType)_showTabList.get_Item(i).index)
			{
				num = i;
				break;
			}
		}
		_monoData.ComTitleBar.UpdateScrollView(_showTabList, num);
		_monoData.ComTitleBar.SetSelectChangeCallback(OnClickTab);
		OnClickTab(-1, num);
	}

	private void InitDropdownSort()
	{
		_dropdownSort.Clear();
		for (int i = 0; i < 3; i++)
		{
			switch ((EItemSortType)i)
			{
			case EItemSortType.SortBy_Quality:
				_dropdownSort.AddOptions(i, 92uL);
				break;
			case EItemSortType.SortBy_Count:
				_dropdownSort.AddOptions(i, 93uL);
				break;
			case EItemSortType.SortBy_Default:
				_dropdownSort.AddOptions(i, 96uL);
				break;
			}
		}
		ComDropdownItem dropdownSort = _dropdownSort;
		dropdownSort.onValueChanged = (ComDropdownItem.DelegateToggleChanged)Delegate.Combine(dropdownSort.onValueChanged, new ComDropdownItem.DelegateToggleChanged(OnFilterCompare));
		_dropdownSort.Apply();
	}

	private void InitDropdownFilter()
	{
		_typeList = _modelItem.GetItemTypeList(_curBagType);
		UIUtils.SetActive(_dropdownFilter.gameObject, _typeList.Count > 1);
		if (_typeList.Count > 1)
		{
			_dropdownFilter.Clear();
			_dropdownFilter.AddOptions(0, 84uL);
			for (int i = 0; i < _typeList.Count; i++)
			{
				ItemType itemType = _modelItem.GetItemType(_typeList.get_Item(i));
				_dropdownFilter.AddOptions(i + 1, (ulong)itemType.Name.Value);
			}
			ComDropdownItem dropdownFilter = _dropdownFilter;
			dropdownFilter.onValueChanged = (ComDropdownItem.DelegateToggleChanged)Delegate.Combine(dropdownFilter.onValueChanged, new ComDropdownItem.DelegateToggleChanged(OnFilterItemType));
			_dropdownFilter.Apply();
		}
	}

	private void RefreshListView()
	{
		_showList.Clear();
		if (_itemInfos == null)
		{
			UIUtils.SetActive(_monoData.goEmpty, flag: true);
			UIUtils.SetActive(_monoData.scrollDetails.gameObject, flag: false);
			return;
		}
		if (cur_type != 0)
		{
			for (int i = 0; i < _itemInfos.Count; i++)
			{
				if (_itemInfos.get_Item(i).itemBase.Type == cur_type)
				{
					_showList.Add(_itemInfos.get_Item(i));
				}
			}
		}
		else
		{
			_showList.AddRange(_itemInfos);
		}
		_showList = ItemUtils.ItemInfoCheck(_showList);
		if (_showList.Count <= 0)
		{
			UIUtils.SetActive(_monoData.goEmpty, flag: true);
			UIUtils.SetActive(_monoData.scrollDetails.gameObject, flag: false);
			return;
		}
		UIUtils.SetActive(_monoData.goEmpty, flag: false);
		UIUtils.SetActive(_monoData.scrollDetails.gameObject, flag: true);
		Sort();
		_monoData.scrollDetails.UpdateScrollView(_showList);
	}

	private CommonTabData GetTopTabData(EBagTabType type)
	{
		ulong bagTabTextId = _modelItem.GetBagTabTextId(type);
		CommonTabData commonTabData = new CommonTabData((int)type, bagTabTextId);
		commonTabData.SetTabRedDot("MAIN_BAG/MUL_TAG", (int)type);
		return commonTabData;
	}

	private void OnItemDataRefresh()
	{
		RefreshListView();
	}

	private void OnScreenTopTabChangeSignal(string screenId, int tabIndex)
	{
		if (screenId == ScreenId)
		{
			_monoData.ComTitleBar.SetSelect(tabIndex);
		}
	}

	private void OnClickTab(int oldIndex, int newIndex)
	{
		if (oldIndex > -1)
		{
			GetComponent<Animation>().Play(sfx);
		}
		EBagTabType index = (EBagTabType)_showTabList.get_Item(newIndex).index;
		if (_curBagType != index)
		{
			_modelItem.Req_ReadItems((int)_curBagType, _typeList);
		}
		_curBagType = index;
		_itemInfos = _modelItem.GetItemListByBagType(index);
		InitDropdownFilter();
		InitDropdownSort();
		_dropdownSort.SetIdOn(0);
		RefreshListView();
	}

	private void OnClickSort(bool arg0)
	{
		cur_sortOrder = arg0;
		Sort();
		_monoData.scrollDetails.UpdateData();
	}

	private void OnFilterItemType(int oldIndex, int newIndex)
	{
		int num = 0;
		if (newIndex != 0)
		{
			num = _typeList.get_Item(newIndex - 1);
		}
		if (cur_type != num)
		{
			cur_type = num;
			RefreshListView();
		}
	}

	private void OnFilterCompare(int _, int index)
	{
		cur_sortType = (EItemSortType)index;
		Sort();
		_monoData.scrollDetails.UpdateData();
	}

	private void Sort()
	{
		_showList.Sort(CompareItem);
	}

	private int CompareItem(ItemInfo a, ItemInfo b)
	{
		int num = cur_sortType switch
		{
			EItemSortType.SortBy_Default => (a.id <= b.id) ? 1 : (-1), 
			EItemSortType.SortBy_Quality => b.itemBase.Quality - a.itemBase.Quality, 
			EItemSortType.SortBy_Count => (a.count < b.count) ? 1 : (-1), 
			_ => 0, 
		};
		if (num != 0)
		{
			if (!cur_sortOrder)
			{
				return -num;
			}
			return num;
		}
		if (a.id <= b.id)
		{
			return 1;
		}
		return -1;
	}

	protected override void AddMonoData()
	{
		if (_monoData == null)
		{
			_monoData = gameObject.GetComponent<MonoWarehouseWindowController>();
		}
		_monoData.toggleSort.SetIsOn(isOn: true);
	}

	protected override void AddListeners()
	{
		_monoData.toggleSort.onValueChanged.AddListener(OnClickSort);
	}

	protected override void RemoveListeners()
	{
		_monoData.toggleSort.onValueChanged.RemoveAllListeners();
	}
}
