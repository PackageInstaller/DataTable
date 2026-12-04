using System;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_PetBaseInfo : UIBaseNode
{
	protected class UIB_UIN_PetBaseInfo
	{
		public ExHrefText skillDes { get; protected set; }

		public ExButton name { get; protected set; }

		public ExText textName { get; protected set; }

		public ExText textLvMax { get; protected set; }

		public ExText textLv { get; protected set; }

		public ExProgressBar expBar { get; protected set; }

		public ExButton btnLockState { get; protected set; }

		public ExText textType { get; protected set; }

		public GameObject costMoney { get; protected set; }

		public ExButton btnUpdate { get; protected set; }

		public GameObject generalPassive { get; protected set; }

		public ExText skillName { get; protected set; }

		public GameObject updateRedDot { get; protected set; }

		public GameObject lockState { get; protected set; }

		public ExRawImage petHead { get; protected set; }

		public ExButton btnOpenUpdate { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExHrefText>("skillDes", out var value);
			skillDes = value;
			__binding.TryGetVariableValue<ExButton>("name", out var value2);
			name = value2;
			__binding.TryGetVariableValue<ExText>("textName", out var value3);
			textName = value3;
			__binding.TryGetVariableValue<ExText>("textLvMax", out var value4);
			textLvMax = value4;
			__binding.TryGetVariableValue<ExText>("textLv", out var value5);
			textLv = value5;
			__binding.TryGetVariableValue<ExProgressBar>("expBar", out var value6);
			expBar = value6;
			__binding.TryGetVariableValue<ExButton>("btnLockState", out var value7);
			btnLockState = value7;
			__binding.TryGetVariableValue<ExText>("textType", out var value8);
			textType = value8;
			__binding.TryGetVariableValue<GameObject>("costMoney", out var value9);
			costMoney = value9;
			__binding.TryGetVariableValue<ExButton>("btnUpdate", out var value10);
			btnUpdate = value10;
			__binding.TryGetVariableValue<GameObject>("generalPassive", out var value11);
			generalPassive = value11;
			__binding.TryGetVariableValue<ExText>("skillName", out var value12);
			skillName = value12;
			__binding.TryGetVariableValue<GameObject>("updateRedDot", out var value13);
			updateRedDot = value13;
			__binding.TryGetVariableValue<GameObject>("lockState", out var value14);
			lockState = value14;
			__binding.TryGetVariableValue<ExRawImage>("petHead", out var value15);
			petHead = value15;
			__binding.TryGetVariableValue<ExButton>("btnOpenUpdate", out var value16);
			btnOpenUpdate = value16;
		}
	}

	private UIN_PetGeneralPassive _generalPassive;

	private Pet pet;

	private bool releaseMode;

	private Action<Pet> _onOpenUpdate;

	protected UIB_UIN_PetBaseInfo ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_PetBaseInfo();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_generalPassive = InitChildNode<UIN_PetGeneralPassive>(ui.generalPassive);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		ClearData();
	}

	protected override void AddUGUIListener()
	{
		ui.btnLockState.onClick.AddListener(OnClickBtnChangeLockState);
		ui.name.onClick.AddListener(OnClickChangeName);
		ui.btnOpenUpdate.onClick.AddListener(OnClickOpenUpdate);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener(MsgEventType.PetRenameSuccess, OnMsgPetRenameSuccess);
	}

	protected override void OnDispose()
	{
		ClearData();
	}

	public void Show(Pet pet, bool releaseMode, Action<Pet> onOpenUpdate = null)
	{
		this.releaseMode = releaseMode;
		_onOpenUpdate = onOpenUpdate;
		if (pet == null)
		{
			Hide();
			return;
		}
		SetData(pet);
		Show();
		ShowSkill();
		ShowBaseInfo();
	}

	private void SetData(Pet pet)
	{
		this.pet = pet;
		_ = this.pet.cfgData;
	}

	private void ClearData()
	{
		pet = null;
		_onOpenUpdate = null;
	}

	private void ShowSkill()
	{
		SkillBaseData skillData = pet.skillData;
		CfgSkill cfgData = skillData.cfgData;
		ui.skillName.text = cfgData.Name;
		ui.skillDes.text = skillData.cfgLv.EffectText;
		_generalPassive.Show(pet);
	}

	private void ShowBaseInfo()
	{
		SetRawImageTexture(ui.petHead, pet.cfgData.PetBodyImage_fullPath);
		ShowName();
		ShowType();
		ShowLockState();
		ShowExp();
		ShowLv();
	}

	private void ShowName()
	{
		string name = pet.GetName();
		ui.textName.text = name;
	}

	private void ShowType()
	{
		CfgPet cfgData = pet.cfgData;
		ui.textType.text = cfgData.TypeName;
	}

	private void ShowLockState()
	{
		ui.lockState.SetActive(pet.isLock);
	}

	private void ShowExp()
	{
		CfgPetLevel cfgLevel = pet.cfgLevel;
		CfgPetLevel cfgMaxLevel = pet.cfgMaxLevel;
		bool flag = cfgLevel == cfgMaxLevel;
		int num = (flag ? 1 : pet.exp);
		int num2 = (flag ? 1 : cfgLevel.NextEXP);
		ui.expBar.SetValue(num, num2);
	}

	private void ShowLv()
	{
		ui.textLv.text = pet.level.ToString();
		CfgPetLevel cfgMaxLevel = pet.cfgMaxLevel;
		ui.textLvMax.text = "/" + cfgMaxLevel.Id;
	}

	private void OnClickOpenUpdate()
	{
		if (!releaseMode)
		{
			_onOpenUpdate?.Invoke(pet);
		}
	}

	private void RefreshCurrPetInfo()
	{
		MsgDispatcher.Broadcast(MsgEventType.PetCurrentChange, pet.id);
	}

	private void OnClickBtnChangeLockState()
	{
		SendChangeLockState().Forget();
	}

	private async UniTaskVoid SendChangeLockState()
	{
		bool isLockState = !pet.isLock;
		if ((await PetModule.NetCore.CS_lock(pet.id, isLockState)).IsSuccess)
		{
			if (isLockState)
			{
				NoticeModule.ShowNotice(APIUIPet.NoticeCid_PetLock).Forget();
			}
			else
			{
				NoticeModule.ShowNotice(APIUIPet.NoticeCid_PetUnLock).Forget();
			}
			pet.UpdataLockState(isLockState);
			RefreshCurrPetInfo();
		}
	}

	private void OnClickChangeName()
	{
		OpenUI<UIPetEditName>(UD_PetEditName.Create(pet));
	}

	private void OnMsgPetRenameSuccess()
	{
		RefreshCurrPetInfo();
	}
}
