using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_PetListScreen : UIBaseNode
{
	protected class UIB_UIN_PetListScreen
	{
		public GameObject toggleType { get; protected set; }

		public GameObject toggleWear { get; protected set; }

		public GameObject toggleLock { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("toggleType", out var value);
			toggleType = value;
			__binding.TryGetVariableValue<GameObject>("toggleWear", out var value2);
			toggleWear = value2;
			__binding.TryGetVariableValue<GameObject>("toggleLock", out var value3);
			toggleLock = value3;
		}
	}

	private ListScrollAdapter<UIN_PetFilterToggle> types;

	private ListScrollAdapter<UIN_PetFilterToggle> wears;

	private ListScrollAdapter<UIN_PetFilterToggle> locks;

	private PetFilter filter = PetFilter.Default;

	protected UIB_UIN_PetListScreen ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_PetListScreen();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		types = InitListScroll<UIN_PetFilterToggle>(ui.toggleType, OnTypeChanged);
		types.InitSelector(UnitSelectType.ByExToggle, OnTypeSelected);
		types.SetMaxSelectCount(int.MaxValue);
		wears = InitListScroll<UIN_PetFilterToggle>(ui.toggleWear, OnWearChanged);
		wears.InitSelector(UnitSelectType.ByExToggle, OnWearSelected);
		locks = InitListScroll<UIN_PetFilterToggle>(ui.toggleLock, OnLockChanged);
		locks.InitSelector(UnitSelectType.ByExToggle, OnLockSelected);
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

	public void SetData(PetFilter filter)
	{
		this.filter.Sync(filter);
		Show();
		ShowView();
	}

	public PetFilter GetFilter()
	{
		return filter;
	}

	private void ShowView()
	{
		ShowTypes();
		ShowWears();
		ShowLocks();
	}

	private void ShowTypes()
	{
		int num = 3;
		types.RefillCells(num, -1);
		for (int i = 0; i < num; i++)
		{
			if ((filter.orgTypeMask & (1 << i)) != 0)
			{
				types.SetSelected(i, isOn: true, needNotify: false);
			}
		}
	}

	private void OnTypeChanged(UIN_PetFilterToggle item, int index)
	{
		PetType type = (PetType)(index + 1);
		string strType = APIUIPet.GetStrType(type);
		item.Show(index, strType, APIUIPet.GetImgType(type));
	}

	private void OnTypeSelected(int index, UIN_PetFilterToggle item, bool isOn)
	{
		int num = 1 << index;
		filter.orgTypeMask = (isOn ? (filter.orgTypeMask | num) : (filter.orgTypeMask & ~num));
	}

	private void ShowWears()
	{
		int totalCount = 2;
		int selectIndex = -1;
		for (PetFiterWearType petFiterWearType = PetFiterWearType.Wear; petFiterWearType < PetFiterWearType.MaxLength; petFiterWearType++)
		{
			int num = (int)petFiterWearType;
			if (filter.wearState == num)
			{
				selectIndex = num - 1;
				break;
			}
		}
		wears.RefillCells(totalCount, selectIndex);
	}

	private void OnWearChanged(UIN_PetFilterToggle item, int index)
	{
		int state = index + 1;
		string strFilterWear = APIUIPet.GetStrFilterWear(state);
		item.Show(index, strFilterWear, APIUIPet.GetImgFilterWear(state));
	}

	private void OnWearSelected(int index, UIN_PetFilterToggle item, bool isOn)
	{
		int num = index + 1;
		if (!isOn)
		{
			if (filter.wearState == num)
			{
				filter.wearState = 0;
			}
		}
		else if (item != null)
		{
			filter.wearState = num;
		}
	}

	private void ShowLocks()
	{
		int totalCount = 2;
		int selectIndex = -1;
		for (PetFiterLockType petFiterLockType = PetFiterLockType.Lock; petFiterLockType < PetFiterLockType.MaxLength; petFiterLockType++)
		{
			int num = (int)petFiterLockType;
			if (filter.lockState == num)
			{
				selectIndex = num - 1;
				break;
			}
		}
		locks.RefillCells(totalCount, selectIndex);
	}

	private void OnLockChanged(UIN_PetFilterToggle item, int index)
	{
		int num = index + 1;
		string strFilterLock = APIUIPet.GetStrFilterLock(num);
		bool defaultIsOn = filter.lockState == num;
		item.SetDefaultIsOn(defaultIsOn);
		item.Show(index, strFilterLock, APIUIPet.GetImgFilterLock(num));
	}

	private void OnLockSelected(int index, UIN_PetFilterToggle item, bool isOn)
	{
		int num = index + 1;
		if (!isOn)
		{
			if (filter.lockState == num)
			{
				filter.lockState = 0;
			}
		}
		else
		{
			filter.lockState = num;
		}
	}
}
