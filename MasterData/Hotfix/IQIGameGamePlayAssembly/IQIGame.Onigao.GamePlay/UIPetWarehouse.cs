using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIPetWarehouse : UIBaseWindow
{
	protected class UIB_UIPetWarehouse
	{
		public GameObject topLeftBack { get; protected set; }

		public GameObject subModeBack { get; protected set; }

		public ExButton subModeBackButton { get; protected set; }

		public GameObject assetBar { get; protected set; }

		public GameObject baseInfo { get; protected set; }

		public GameObject emptyInfo { get; protected set; }

		public GameObject warehouse { get; protected set; }

		public GameObject panelSkill { get; protected set; }

		public GameObject updateLv { get; protected set; }

		public GameObject petRefinement { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value);
			topLeftBack = value;
			__binding.TryGetVariableValue<GameObject>("subModeBack", out var value2);
			subModeBack = value2;
			__binding.TryGetVariableValue<ExButton>("subModeBackButton", out var value3);
			subModeBackButton = value3;
			__binding.TryGetVariableValue<GameObject>("assetBar", out var value4);
			assetBar = value4;
			__binding.TryGetVariableValue<GameObject>("baseInfo", out var value5);
			baseInfo = value5;
			__binding.TryGetVariableValue<GameObject>("emptyInfo", out var value6);
			emptyInfo = value6;
			__binding.TryGetVariableValue<GameObject>("warehouse", out var value7);
			warehouse = value7;
			__binding.TryGetVariableValue<GameObject>("panelSkill", out var value8);
			panelSkill = value8;
			__binding.TryGetVariableValue<GameObject>("updateLv", out var value9);
			updateLv = value9;
			__binding.TryGetVariableValue<GameObject>("petRefinement", out var value10);
			petRefinement = value10;
		}
	}

	private enum PetWarehouseMode
	{
		Default,
		Release,
		Update,
		Refinement
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIPetWarehouse",
		layer = EUILayer.Normal,
		isFullScreen = true
	};

	private UIN_PetBaseInfo petBaseInfo;

	private UIN_PetWarehouse petWarehouse;

	private UIN_PetUpdateLv _petUpdateLv;

	private UIN_PetRefinement _petRefinement;

	private Pet currPet;

	private PetWarehouseMode _mode;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIPetWarehouse ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIPetWarehouse();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		InitChildNode<UIN_AssetBar>(ui.assetBar, showFollowParent: true).Show(APIUIPetWarehouse.assetBarItems);
		petBaseInfo = InitChildNode<UIN_PetBaseInfo>(ui.baseInfo);
		petWarehouse = InitChildNode<UIN_PetWarehouse>(ui.warehouse);
		_petUpdateLv = InitChildNode<UIN_PetUpdateLv>(ui.updateLv);
		_petRefinement = InitChildNode<UIN_PetRefinement>(ui.petRefinement);
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
	}

	protected override void OnShow(UIBaseData data)
	{
		SetData(data);
		ShowView();
	}

	protected override void OnHide()
	{
		_mode = PetWarehouseMode.Default;
		ui.topLeftBack.SetActive(value: true);
		ui.subModeBack.SetActive(value: false);
		_petUpdateLv.Hide();
		_petRefinement.Hide();
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return UD_PetWarehouse.Create(currPet);
	}

	protected override void AddUGUIListener()
	{
		ui.subModeBackButton.onClick.AddListener(OnClickSubModeBack);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener(MsgEventType.PetListChange, RefreshWarehouse);
		uiMsgDispatcher.AddListener<long>(MsgEventType.PetCurrentChange, RefreshCurrPetInfo);
	}

	protected override void OnDispose()
	{
		currPet = null;
		_petUpdateLv = null;
		_petRefinement = null;
	}

	private void SetData(object data)
	{
		if (data is UD_PetWarehouse uD_PetWarehouse)
		{
			currPet = uD_PetWarehouse.pet;
		}
	}

	private void ShowView()
	{
		ShowWarehouse();
		ShowPet(currPet);
	}

	private void ShowWarehouse()
	{
		ShowWarehouseList(currPet?.id ?? (-1));
	}

	private void ShowWarehouseList(long currPetId = -1L)
	{
		petWarehouse.Show(OnWarehoseCall, OnRefinementRequest, currPetId);
	}

	private void OnWarehoseCall(Pet pet = null, bool releaseMode = false)
	{
		if (releaseMode)
		{
			_mode = PetWarehouseMode.Release;
		}
		else if (_mode == PetWarehouseMode.Release)
		{
			_mode = PetWarehouseMode.Default;
		}
		ShowPetDetail(pet);
	}

	private void ShowPet(Pet pet)
	{
		ShowPetDetail(pet);
	}

	private void ShowPetDetail(Pet pet)
	{
		currPet = pet;
		bool flag = pet == null;
		ShowEmptyInfo(flag);
		RefreshBackButtons();
		switch (_mode)
		{
		case PetWarehouseMode.Release:
			_petUpdateLv.Hide();
			_petRefinement.Hide();
			petBaseInfo.Show(pet, releaseMode: true);
			break;
		case PetWarehouseMode.Update:
			petBaseInfo.Hide();
			_petRefinement.Hide();
			_petUpdateLv.Show(pet);
			break;
		case PetWarehouseMode.Refinement:
			petBaseInfo.Hide();
			_petUpdateLv.Hide();
			_petRefinement.Show(pet);
			break;
		default:
			_petUpdateLv.Hide();
			_petRefinement.Hide();
			petBaseInfo.Show(pet, releaseMode: false, OnUpdateRequest);
			break;
		}
	}

	private void SwitchMode(PetWarehouseMode mode, Pet pet)
	{
		_mode = mode;
		ShowPetDetail(pet);
	}

	private void OnRefinementRequest(Pet pet)
	{
		if (pet != null && _mode != PetWarehouseMode.Release)
		{
			SwitchMode(PetWarehouseMode.Refinement, pet);
		}
	}

	private void OnUpdateRequest(Pet pet)
	{
		if (pet != null && _mode != PetWarehouseMode.Release)
		{
			SwitchMode(PetWarehouseMode.Update, pet);
		}
	}

	private void OnClickSubModeBack()
	{
		if (_mode == PetWarehouseMode.Release)
		{
			petWarehouse.ExitFreeMode();
		}
		else
		{
			SwitchMode(PetWarehouseMode.Default, currPet);
		}
	}

	private void RefreshBackButtons()
	{
		bool flag = _mode != PetWarehouseMode.Default;
		ui.topLeftBack.SetActive(!flag);
		ui.subModeBack.SetActive(flag);
	}

	private void ShowEmptyInfo(bool isActive)
	{
		ui.emptyInfo.SetActive(isActive);
		ui.panelSkill.SetActive(!isActive);
	}

	private void RefreshCurrPetInfo(long petId)
	{
		GameDataCenter.PlayerData.pet.TryGetValue(petId, out var outPet);
		currPet = outPet;
		ShowPetDetail(outPet);
		petId = outPet?.id ?? (-1);
		ShowWarehouseList(petId);
	}

	public void RefreshWarehouse()
	{
		ShowView();
	}
}
