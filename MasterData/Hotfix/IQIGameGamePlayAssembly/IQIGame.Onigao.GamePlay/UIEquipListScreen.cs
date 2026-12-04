using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIEquipListScreen : UIBaseWindow
{
	protected class UIB_UIEquipListScreen
	{
		public ExButton btnConfirm { get; protected set; }

		public ExButton btnClear { get; protected set; }

		public ExButton btnClose { get; protected set; }

		public GameObject toggleSubType { get; protected set; }

		public GameObject toggleLocation { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnConfirm", out var value);
			btnConfirm = value;
			__binding.TryGetVariableValue<ExButton>("btnClear", out var value2);
			btnClear = value2;
			__binding.TryGetVariableValue<ExButton>("btnClose", out var value3);
			btnClose = value3;
			__binding.TryGetVariableValue<GameObject>("toggleSubType", out var value4);
			toggleSubType = value4;
			__binding.TryGetVariableValue<GameObject>("toggleLocation", out var value5);
			toggleLocation = value5;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIEquipListScreen",
		layer = EUILayer.Pop
	};

	private ListScrollAdapter<UIN_CommonToggleOn> subTypes;

	private ListScrollAdapter<UIN_CommonToggleOn> locations;

	private EquipFilter currFitler = EquipFilter.Default;

	private bool isRestoringFilter;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIEquipListScreen ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIEquipListScreen();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		subTypes = InitListScroll<UIN_CommonToggleOn>(ui.toggleSubType, OnSubTypeChanged);
		locations = InitListScroll<UIN_CommonToggleOn>(ui.toggleLocation, OnLocationChanged);
		ui.btnClear.text = "清 空";
		ui.btnConfirm.onClick.AddListener(OnClickConfirm);
		ui.btnClear.onClick.AddListener(OnClickClear);
		ui.btnClose.onClick.AddListener(OnClickClose);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void OnClickConfirm()
	{
		MsgDispatcher.Broadcast(MsgEventType.EquipFilter, currFitler);
		Close();
	}

	private void OnClickClear()
	{
		currFitler = EquipFilter.Default;
		RefreshFilterCells();
	}

	private void OnClickClose()
	{
		Close();
	}

	protected override void OnDispose()
	{
		subTypes = null;
		locations = null;
	}

	protected override void OnShow(UIBaseData data)
	{
		isRestoringFilter = true;
		try
		{
			if (data is UD_EquipListCreen uD_EquipListCreen)
			{
				currFitler.Sync(uD_EquipListCreen.filter);
			}
			subTypes.RefillCells(APIUIEquip.AllQualitys.Length);
			locations.RefillCells(3);
			subTypes.RefreshCells();
			locations.RefreshCells();
		}
		finally
		{
			isRestoringFilter = false;
		}
	}

	private void RefreshFilterCells()
	{
		isRestoringFilter = true;
		try
		{
			subTypes.RefreshCells();
			locations.RefreshCells();
		}
		finally
		{
			isRestoringFilter = false;
		}
	}

	private void OnSubTypeChanged(UIN_CommonToggleOn item, int index)
	{
		string label = APIUIEquip.AllQualitys[index];
		int value = 2 + index;
		bool defaultIsOn = currFitler.IsQualitySelected(value);
		item.SetDefaultIsOn(defaultIsOn);
		item.SetCallOnValChanged(OnSubTypeSelected);
		item.Show(index, label);
	}

	private void OnSubTypeSelected(int index, bool isOn)
	{
		if (!isRestoringFilter)
		{
			int value = 2 + index;
			currFitler.SetQualitySelected(value, isOn);
		}
	}

	private void OnLocationChanged(UIN_CommonToggleOn item, int index)
	{
		int num = index + 1;
		string locationName = APIUIEquip.GetLocationName(num);
		bool defaultIsOn = currFitler.IsLocationSelected(num);
		item.SetDefaultIsOn(defaultIsOn);
		item.SetCallOnValChanged(OnLocationSelected);
		item.Show(index, locationName);
	}

	private void OnLocationSelected(int index, bool isOn)
	{
		if (!isRestoringFilter)
		{
			int value = index + 1;
			currFitler.SetLocationSelected(value, isOn);
		}
	}
}
