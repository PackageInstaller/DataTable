using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIPetListSort : UIBaseWindow
{
	protected class UIB_UIPetListSort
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
		prefabName = "UIPetListSort",
		layer = EUILayer.Pop
	};

	private ListScrollAdapter<UIN_CommonToggleOn> types;

	private ListScrollAdapter<UIN_CommonToggleOn> orders;

	private PetSort sort = PetSort.Default;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIPetListSort ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIPetListSort();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		types = InitListScroll<UIN_CommonToggleOn>(ui.toggleSortType, OnTypeChanged);
		types.InitSelector(UnitSelectType.ByExToggle, OnTypeSelected);
		orders = InitListScroll<UIN_CommonToggleOn>(ui.toggleOrder, OnOrderChanged);
		orders.InitSelector(UnitSelectType.ByExToggle, OnOrderSelected);
	}

	protected override void OnShow(UIBaseData data)
	{
		SetData(data);
		ShowView();
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.btnConfirm.onClick.AddListener(OnClickConfirm);
		ui.btnCancel.onClick.AddListener(OnClickCancel);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void SetData(object data)
	{
		if (data is PetSort other)
		{
			sort.Sync(other);
		}
	}

	private void ShowView()
	{
		ShowTypes();
		ShowOrders();
	}

	private void ShowTypes()
	{
		int totalCount = 3;
		int selectIndex = -1;
		for (PetSortType petSortType = PetSortType.Lv; petSortType < PetSortType.MaxLength; petSortType++)
		{
			int num = (int)petSortType;
			if (sort.sortType == 0 || sort.sortType == num)
			{
				selectIndex = num - 1;
				break;
			}
		}
		types.RefillCells(totalCount, selectIndex);
	}

	private void OnTypeChanged(UIN_CommonToggleOn item, int index)
	{
		string strSortType = APIUIPet.GetStrSortType(index + 1);
		item.Show(index, strSortType);
	}

	private void OnTypeSelected(int index, UIN_CommonToggleOn item, bool isOn)
	{
		if (isOn && item != null)
		{
			int sortType = index + 1;
			sort.sortType = sortType;
		}
	}

	private void ShowOrders()
	{
		int selectIndex = ((!sort.isDesc) ? 1 : 0);
		orders.RefillCells(2, selectIndex);
	}

	private void OnOrderChanged(UIN_CommonToggleOn item, int index)
	{
		string orderName = APIUIPet.GetOrderName(index);
		item.Show(index, orderName);
	}

	private void OnOrderSelected(int index, UIN_CommonToggleOn item, bool isOn)
	{
		if (isOn)
		{
			sort.isDesc = index == 0;
		}
	}

	private void OnClickConfirm()
	{
		MsgDispatcher.Broadcast(MsgEventType.PetSort, sort);
		Close();
	}

	private void OnClickCancel()
	{
		Close();
	}
}
