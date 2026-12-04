using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIEquipListSort : UIBaseWindow
{
	protected class UIB_UIEquipListSort
	{
		public ExButton btnConfirm { get; protected set; }

		public ExButton btnCancel { get; protected set; }

		public GameObject toggleSortType { get; protected set; }

		public GameObject toggleOrder { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnConfirm", out var value);
			btnConfirm = value;
			__binding.TryGetVariableValue<ExButton>("btnCancel", out var value2);
			btnCancel = value2;
			__binding.TryGetVariableValue<GameObject>("toggleSortType", out var value3);
			toggleSortType = value3;
			__binding.TryGetVariableValue<GameObject>("toggleOrder", out var value4);
			toggleOrder = value4;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIEquipListSort",
		layer = EUILayer.Pop
	};

	private ListScrollAdapter<UIN_CommonToggleOn> sortTypes;

	private ListScrollAdapter<UIN_CommonToggleOn> orders;

	private EquipSort currSort = EquipSort.Default;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIEquipListSort ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIEquipListSort();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		sortTypes = InitListScroll<UIN_CommonToggleOn>(ui.toggleSortType, OnSortTypeChanged);
		sortTypes.InitSelector(UnitSelectType.ByExToggle, OnSortTypeSelected);
		orders = InitListScroll<UIN_CommonToggleOn>(ui.toggleOrder, OnOrderChanged);
		orders.InitSelector(UnitSelectType.ByExToggle, OnOrderSelected);
		ui.btnConfirm.onClick.AddListener(OnClickConfirm);
		ui.btnCancel.onClick.AddListener(OnClickCancel);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void OnClickConfirm()
	{
		MsgDispatcher.Broadcast(MsgEventType.EquipSort, currSort);
		Close();
	}

	private void OnClickCancel()
	{
		Close();
	}

	protected override void OnDispose()
	{
		sortTypes = null;
		orders = null;
	}

	protected override void OnShow(UIBaseData data)
	{
		if (data is UD_EquipListSort uD_EquipListSort)
		{
			currSort.Sync(uD_EquipListSort.sort);
			int sortType = currSort.sortType;
			sortTypes.RefillCells(3, sortType);
			int selectIndex = ((!currSort.isDesc) ? 1 : 0);
			orders.RefillCells(2, selectIndex);
		}
	}

	private void OnSortTypeChanged(UIN_CommonToggleOn item, int index)
	{
		string sortName = APIUIEquip.GetSortName(index);
		item.Show(index, sortName);
	}

	private void OnSortTypeSelected(int index, UIN_CommonToggleOn item, bool isOn)
	{
		if (isOn)
		{
			currSort.Sync(index, currSort.isDesc);
		}
	}

	private void OnOrderChanged(UIN_CommonToggleOn item, int index)
	{
		string orderName = APIUIEquip.GetOrderName(index);
		item.Show(index, orderName);
	}

	private void OnOrderSelected(int index, UIN_CommonToggleOn item, bool isOn)
	{
		if (isOn)
		{
			currSort.Sync(currSort.sortType, index == 0);
		}
	}
}
