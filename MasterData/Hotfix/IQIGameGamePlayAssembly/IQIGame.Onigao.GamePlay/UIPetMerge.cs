using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIPetMerge : UIBaseWindow
{
	protected class UIB_UIPetMerge
	{
		public GameObject mainPet { get; protected set; }

		public GameObject materialPet { get; protected set; }

		public GameObject wareHouse { get; protected set; }

		public GameObject topLeftBack { get; protected set; }

		public ExButton btnMerge { get; protected set; }

		public GameObject costMoney { get; protected set; }

		public GameObject assetBar { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("mainPet", out var value);
			mainPet = value;
			__binding.TryGetVariableValue<GameObject>("materialPet", out var value2);
			materialPet = value2;
			__binding.TryGetVariableValue<GameObject>("wareHouse", out var value3);
			wareHouse = value3;
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value4);
			topLeftBack = value4;
			__binding.TryGetVariableValue<ExButton>("btnMerge", out var value5);
			btnMerge = value5;
			__binding.TryGetVariableValue<GameObject>("costMoney", out var value6);
			costMoney = value6;
			__binding.TryGetVariableValue<GameObject>("assetBar", out var value7);
			assetBar = value7;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIPetMerge",
		layer = EUILayer.Normal,
		isFullScreen = true
	};

	private UIN_MergeMainPet _mainPetUI;

	private UIN_MergeMateriaPet _materiaPetUI;

	private UIN_MergeWareHouse _mergeWarehouse;

	private UIN_CostMoney _costMoney;

	private Pet _mainPet;

	private Pet _materiaPet;

	private int _newAttrIndex;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIPetMerge ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIPetMerge();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		InitChildNode<UIN_AssetBar>(ui.assetBar, showFollowParent: true).Show(APIUIPetWarehouse.assetBarItems);
		_mergeWarehouse = InitChildNode<UIN_MergeWareHouse>(ui.wareHouse, showFollowParent: true);
		_mainPetUI = InitChildNode<UIN_MergeMainPet>(ui.mainPet, showFollowParent: true);
		_materiaPetUI = InitChildNode<UIN_MergeMateriaPet>(ui.materialPet, showFollowParent: true);
		_costMoney = InitChildNode<UIN_CostMoney>(ui.costMoney, showFollowParent: true);
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_PetMerge uD_PetMerge = data as UD_PetMerge;
		_mainPet = uD_PetMerge.pet;
		_materiaPet = null;
		_newAttrIndex = 0;
		ShowView();
	}

	protected override void OnHide()
	{
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
		ui.btnMerge.onClick.AddListener(OnClickMerge);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void ShowView()
	{
		_mainPetUI.Show(_mainPet, SetMergeData);
		_materiaPetUI.ShowEmpty(empty: true);
		ui.btnMerge.SetActive(isActive: false);
		ui.costMoney.SetActive(value: false);
		_mergeWarehouse.Show(SetPetData, _mainPet);
	}

	private void SetPetData(Pet pet)
	{
		if (pet == null)
		{
			ResetMaterialPet();
			return;
		}
		_materiaPet = pet;
		ShowSetMaterialPet();
		_materiaPetUI.Show(pet, SetMergeData);
	}

	private void ShowSetMaterialPet()
	{
		SetMergeData(0);
		SetCost();
		ui.btnMerge.SetActive(isActive: true);
		ui.costMoney.SetActive(value: true);
		_materiaPetUI.ShowEmpty(empty: false);
	}

	private void ResetMaterialPet()
	{
		_mainPetUI.RefreshNewAttr(-1);
		_materiaPetUI.ShowEmpty(empty: true);
		ui.btnMerge.SetActive(isActive: false);
		ui.costMoney.SetActive(value: false);
		_materiaPet = null;
	}

	private void SetMergeData(int newAttrIndex)
	{
		_newAttrIndex = newAttrIndex;
		_mainPetUI.RefreshNewAttr(newAttrIndex);
		_materiaPetUI.RefreshSelectedAttr(newAttrIndex);
	}

	private void SetCost()
	{
		IReadOnlyList<int> petUnlockAttributeSlotCost = TableCenter.global.PetUnlockAttributeSlotCost;
		_costMoney.Show(petUnlockAttributeSlotCost.get_Item(0));
	}

	private void OnClickMerge()
	{
		Mix();
	}

	private void Mix()
	{
		int num = TableCenter.global.PetUnlockAttributeSlotCost.get_Item(0);
		int num2 = 1;
		int num3 = Singleton<ItemModule>.Instance.GetNum(num);
		CfgItem cfgItem = TableCenter.item.Get(num);
		NoticeModule.ShowCostConfirm(APIUIPet.NoticeCid_MixPet, num, num3, OnCallClickSureMix, cfgItem.Name, num2.ToString());
	}

	private void OnCallClickSureMix()
	{
		CallMix().Forget();
	}

	private async UniTaskVoid CallMix()
	{
		if (_costMoney.CheckIsEnough())
		{
			CNetPet.MixResultData mixResultData = await PetModule.NetCore.CS_mix(_materiaPet.id, _mainPet.id, _newAttrIndex);
			if (mixResultData.IsSuccess)
			{
				Singleton<PetModule>.Instance.UpdateOrNewPet(mixResultData.targetPet);
				_mainPetUI.Show(_mainPet);
				MsgDispatcher.Broadcast(MsgEventType.PetListChange);
				NoticeModule.ShowUIItemGet(mixResultData.getItems);
			}
		}
	}
}
