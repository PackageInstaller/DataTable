using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_EquipSortAndFilter : UIBaseNode
{
	protected class UIB_UIN_EquipFilter
	{
		public ExButton btnSort { get; protected set; }

		public ExText sortType { get; protected set; }

		public GameObject sortItem { get; protected set; }

		public GameObject sortTab { get; protected set; }

		public GameObject image { get; protected set; }

		public GameObject image_02 { get; protected set; }

		public ExButton btnSortType { get; protected set; }

		public ExButton btnFilter { get; protected set; }

		public ExButton btnFilterClear { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnSort", out var value);
			btnSort = value;
			__binding.TryGetVariableValue<ExText>("sortType", out var value2);
			sortType = value2;
			__binding.TryGetVariableValue<GameObject>("sortItem", out var value3);
			sortItem = value3;
			__binding.TryGetVariableValue<GameObject>("sortTab", out var value4);
			sortTab = value4;
			__binding.TryGetVariableValue<GameObject>("image", out var value5);
			image = value5;
			__binding.TryGetVariableValue<GameObject>("image_02", out var value6);
			image_02 = value6;
			__binding.TryGetVariableValue<ExButton>("btnSortType", out var value7);
			btnSortType = value7;
			__binding.TryGetVariableValue<ExButton>("btnFilter", out var value8);
			btnFilter = value8;
			__binding.TryGetVariableValue<ExButton>("btnFilterClear", out var value9);
			btnFilterClear = value9;
		}
	}

	private EquipSort _currSort = EquipSort.Default;

	private EquipFilter _filter = EquipFilter.Default;

	private bool _showType;

	private UIItemPool<UIN_EquipSortItem> _sortItems;

	private Action _onFilterClear;

	protected UIB_UIN_EquipFilter ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_EquipFilter();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.btnSort.onClick.AddListener(OnBtnSort_Clicked);
		ui.btnSortType.onClick.AddListener(OnBtnSortType_Clicked);
		ui.btnFilter.onClick.AddListener(OnBtnFilter_Clicked);
		ui.btnFilterClear.onClick.AddListener(OnFilterClear_Clicked);
		_sortItems = InitPool<UIN_EquipSortItem>(ui.sortItem);
		for (int i = 0; i < 3; i++)
		{
			UIN_EquipSortItem one = _sortItems.GetOne();
			one.Refresh((UIEquipSortType)i, isSelected: false);
			one.RegisterClicked(OnSortTypeChanged);
		}
		_showType = false;
		ui.sortTab.SetActive(_showType);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(Action onClickFilterClear)
	{
		_onFilterClear = onClickFilterClear;
		Show();
	}

	public void SyncSort(EquipSort sort, EquipFilter filter)
	{
		_currSort.Sync(sort);
		_filter.Sync(filter);
		ui.sortType.text = APIUIEquip.GetSortName(_currSort.sortType);
		ui.image_02.SetActive(_currSort.isDesc);
		bool flag = _filter == EquipFilter.Default;
		ui.btnFilter.SetSelectState(flag);
		if (_onFilterClear != null)
		{
			ui.btnFilterClear.SetActive(!flag);
		}
	}

	private void OnBtnSort_Clicked()
	{
		_currSort.isDesc = !_currSort.isDesc;
		ui.image_02.SetActive(_currSort.isDesc);
		Sort();
	}

	private void OnBtnSortType_Clicked()
	{
		_showType = !_showType;
		ui.sortTab.SetActive(_showType);
	}

	private void OnBtnFilter_Clicked()
	{
		OpenUI<UIEquipListScreen>(UD_EquipListCreen.Create(_filter));
	}

	private void OnFilterClear_Clicked()
	{
		_onFilterClear?.Invoke();
	}

	private void OnSortTypeChanged(UIEquipSortType type)
	{
		_currSort.sortType = (int)type;
		ui.sortType.text = APIUIEquip.GetSortName(_currSort.sortType);
		Sort();
		_showType = false;
		ui.sortTab.SetActive(value: false);
	}

	private void Sort()
	{
		MsgDispatcher.Broadcast(MsgEventType.EquipSort, _currSort);
	}
}
