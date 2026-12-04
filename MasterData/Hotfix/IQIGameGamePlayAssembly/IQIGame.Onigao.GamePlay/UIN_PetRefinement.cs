using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_PetRefinement : UIBaseNode
{
	protected class UIB_UIN_PetRefinement
	{
		public GameObject pabilityToggle { get; protected set; }

		public ExButton btnReselect { get; protected set; }

		public ExButton btnCancel { get; protected set; }

		public ExButton btnSave { get; protected set; }

		public GameObject costMoney { get; protected set; }

		public GameObject change { get; protected set; }

		public GameObject petRefinementAttrOld { get; protected set; }

		public GameObject petRefinementAttrNew { get; protected set; }

		public GameObject panel { get; protected set; }

		public GameObject none { get; protected set; }

		public GameObject tip { get; protected set; }

		public ExImage petImage { get; protected set; }

		public ExText textName { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("pabilityToggle", out var value);
			pabilityToggle = value;
			__binding.TryGetVariableValue<ExButton>("btnReselect", out var value2);
			btnReselect = value2;
			__binding.TryGetVariableValue<ExButton>("btnCancel", out var value3);
			btnCancel = value3;
			__binding.TryGetVariableValue<ExButton>("btnSave", out var value4);
			btnSave = value4;
			__binding.TryGetVariableValue<GameObject>("costMoney", out var value5);
			costMoney = value5;
			__binding.TryGetVariableValue<GameObject>("change", out var value6);
			change = value6;
			__binding.TryGetVariableValue<GameObject>("petRefinementAttrOld", out var value7);
			petRefinementAttrOld = value7;
			__binding.TryGetVariableValue<GameObject>("petRefinementAttrNew", out var value8);
			petRefinementAttrNew = value8;
			__binding.TryGetVariableValue<GameObject>("panel", out var value9);
			panel = value9;
			__binding.TryGetVariableValue<GameObject>("none", out var value10);
			none = value10;
			__binding.TryGetVariableValue<GameObject>("tip", out var value11);
			tip = value11;
			__binding.TryGetVariableValue<ExImage>("petImage", out var value12);
			petImage = value12;
			__binding.TryGetVariableValue<ExText>("textName", out var value13);
			textName = value13;
		}
	}

	private Pet _pet;

	private ListScrollAdapter<UIN_PetReSelectToggle> _reselectToggles;

	private UIN_CostMoney _costMoney;

	private int _currentIndex;

	private PetAttrPOD _newAttrPOD;

	private UIN_PetRefinementAttrOld _oldAttributeView;

	private UIN_PetRefinementAttrNew _newAttributeView;

	protected UIB_UIN_PetRefinement ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_PetRefinement();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_costMoney = InitChildNode<UIN_CostMoney>(ui.costMoney);
		_reselectToggles = InitListScroll<UIN_PetReSelectToggle>(ui.pabilityToggle, OnPabilityToggleChange);
		_reselectToggles.InitSelector(OnPabilityToggleSelected);
		_oldAttributeView = InitChildNode<UIN_PetRefinementAttrOld>(ui.petRefinementAttrOld);
		_newAttributeView = InitChildNode<UIN_PetRefinementAttrNew>(ui.petRefinementAttrNew);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.btnCancel.onClick.AddListener(OnClickCancel);
		ui.btnSave.onClick.AddListener(OnClickSave);
		ui.btnReselect.onClick.AddListener(OnClickReselect);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_pet = null;
		_newAttrPOD = null;
		_currentIndex = 0;
	}

	public void Show(Pet pet)
	{
		int num = ((isActive && _pet != null && pet != null && _pet.id == pet.id && pet.randomAttr.Count > 0) ? Mathf.Clamp(_currentIndex, 0, pet.randomAttr.Count - 1) : 0);
		_pet = pet;
		_newAttrPOD = null;
		_currentIndex = num;
		Show();
		bool flag = _pet != null;
		ui.panel.SetActive(value: true);
		ui.none.SetActive(!flag);
		ui.tip.SetActive(value: false);
		if (flag)
		{
			SetImageSprite(ui.petImage, _pet.cfgData.Icon_fullPath);
			ui.textName.text = _pet.GetName();
			_reselectToggles.RefillCells(_pet.randomAttr.Count, num);
			ShowViewType(0);
		}
	}

	private void OnPabilityToggleChange(UIN_PetReSelectToggle toggle, int index)
	{
		toggle.Show(_pet.randomAttr.get_Item(index), index);
	}

	private void OnPabilityToggleSelected(int index, UIN_PetReSelectToggle node, bool isOn)
	{
		if (isOn)
		{
			SetCurrentIndex(index);
		}
	}

	private void SetCurrentIndex(int index)
	{
		_currentIndex = index;
		SetCost();
	}

	private void OnClickCancel()
	{
		Confirm(isSave: false).Forget();
	}

	private void OnClickSave()
	{
		Confirm(isSave: true).Forget();
	}

	private void OnClickReselect()
	{
		if (_costMoney.CheckIsEnough())
		{
			Reselect().Forget();
		}
	}

	private async UniTaskVoid Reselect()
	{
		Pet requestPet = _pet;
		int requestIndex = _currentIndex;
		_newAttrPOD = null;
		CNetPet.ReSelectAttrResultData reSelectAttrResultData = await PetModule.NetCore.CS_reSelectAttr(requestPet.id, requestIndex);
		if (reSelectAttrResultData.IsSuccess)
		{
			if (!isActive || _pet != requestPet || _currentIndex != requestIndex)
			{
				await PetModule.NetCore.CS_reSelectAttrConfirm(requestPet.id, save: false);
				return;
			}
			_newAttrPOD = reSelectAttrResultData.newAttr;
			ShowViewType(1);
		}
	}

	private async UniTaskVoid Confirm(bool isSave)
	{
		if ((await PetModule.NetCore.CS_reSelectAttrConfirm(_pet.id, isSave)).IsSuccess)
		{
			if (isSave)
			{
				_pet.UpdateRandAttrData(_currentIndex, _newAttrPOD.attrId, _newAttrPOD.attrValue, _newAttrPOD.randomAttrPoolId);
				_reselectToggles.RefreshCells();
				MsgDispatcher.Broadcast(MsgEventType.PetCurrentChange, _pet.id);
			}
			ShowViewType(0);
		}
	}

	private void ShowViewType(int viewType)
	{
		ui.tip.SetActive(viewType == 1);
		ui.change.SetActive(viewType == 1);
		ui.btnCancel.SetActive(viewType == 1);
		ui.btnSave.SetActive(viewType == 1);
		ui.costMoney.SetActive(viewType == 0);
		ui.btnReselect.SetActive(viewType == 0);
		if (viewType == 0)
		{
			SetCost();
		}
		else
		{
			ShowChangeInfo();
		}
	}

	private void SetCost()
	{
		_pet.cfgData.ReSelectCost.get_Item(0);
		_pet.cfgData.ReSelectCost.get_Item(1);
		CfgPet cfgData = _pet.cfgData;
		_costMoney.Show(cfgData.ReSelectCost.get_Item(0), cfgData.ReSelectCost.get_Item(1));
	}

	private void ShowChangeInfo()
	{
		PetAttribute petAttribute = _pet.randomAttr.get_Item(_currentIndex);
		if (petAttribute != null)
		{
			_oldAttributeView.Show(petAttribute);
		}
		else
		{
			_oldAttributeView.Hide();
		}
		if (_newAttrPOD != null)
		{
			PetAttribute petAttribute2 = ClassPool<PetAttribute>.Get();
			petAttribute2.Sync(_pet.id, _newAttrPOD.attrId, _newAttrPOD.attrValue, _newAttrPOD.randomAttrPoolId);
			_newAttributeView.Show(petAttribute2);
			ClassPool<PetAttribute>.Put(petAttribute2);
		}
		else
		{
			_newAttributeView.Hide();
		}
	}
}
