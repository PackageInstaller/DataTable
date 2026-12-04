using System;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_PetUpdateLv : UIBaseNode
{
	protected class UIB_UIN_PetUpdateLv
	{
		public ExRawImage petHead { get; protected set; }

		public ExButton name { get; protected set; }

		public ExText textName { get; protected set; }

		public GameObject generalPassive { get; protected set; }

		public ExButton oneButton { get; protected set; }

		public ExButton maxButton { get; protected set; }

		public ExText textValue { get; protected set; }

		public ExText textValueMax { get; protected set; }

		public GameObject costMoney { get; protected set; }

		public ExButton btnUpdate { get; protected set; }

		public GameObject updateRedDot { get; protected set; }

		public ExText oneButtonText { get; protected set; }

		public ExText maxButtonText { get; protected set; }

		public virtual void InitBinding(ObjectBinding binding)
		{
			binding.TryGetVariableValue<ExRawImage>("petHead", out var value);
			petHead = value;
			binding.TryGetVariableValue<ExButton>("name", out var value2);
			name = value2;
			binding.TryGetVariableValue<ExText>("textName", out var value3);
			textName = value3;
			binding.TryGetVariableValue<GameObject>("generalPassive", out var value4);
			generalPassive = value4;
			binding.TryGetVariableValue<ExButton>("oneButton", out var value5);
			oneButton = value5;
			binding.TryGetVariableValue<ExButton>("maxButton", out var value6);
			maxButton = value6;
			binding.TryGetVariableValue<ExText>("textValue", out var value7);
			textValue = value7;
			binding.TryGetVariableValue<ExText>("textValueMax", out var value8);
			textValueMax = value8;
			binding.TryGetVariableValue<GameObject>("costMoney", out var value9);
			costMoney = value9;
			binding.TryGetVariableValue<ExButton>("btnUpdate", out var value10);
			btnUpdate = value10;
			binding.TryGetVariableValue<GameObject>("updateRedDot", out var value11);
			updateRedDot = value11;
			binding.TryGetVariableValue<ExText>("oneButtonText", out var value12);
			oneButtonText = value12;
			binding.TryGetVariableValue<ExText>("maxButtonText", out var value13);
			maxButtonText = value13;
		}
	}

	private UIB_UIN_PetUpdateLv ui;

	private UIN_CostMoney _costMoney;

	private UIN_PetGeneralPassive _generalPassive;

	private Pet _pet;

	private int _targetLevel;

	private int _costValue;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_PetUpdateLv();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_costMoney = InitChildNode<UIN_CostMoney>(ui.costMoney);
		_generalPassive = InitChildNode<UIN_PetGeneralPassive>(ui.generalPassive);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		_pet = null;
	}

	protected override void AddUGUIListener()
	{
		ui.oneButton.onClick.AddListener(OnClickAddLevel);
		ui.maxButton.onClick.AddListener(OnClickMaxLevel);
		ui.btnUpdate.onClick.AddListener(OnClickUpdate);
		ui.name.onClick.AddListener(OnClickChangeName);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_pet = null;
	}

	public void Show(Pet pet)
	{
		_pet = pet;
		if (pet == null)
		{
			Hide();
			return;
		}
		Show();
		ui.oneButtonText.text = "+1";
		ui.maxButtonText.text = "Max";
		_targetLevel = Math.Min(_pet.level + 1, _pet.cfgMaxLevel.Id);
		RefreshView();
	}

	private void RefreshView()
	{
		SetRawImageTexture(ui.petHead, _pet.cfgData.PetBodyImage_fullPath);
		ui.textName.text = _pet.GetName();
		RefreshLevelAndCost();
	}

	private void RefreshLevelAndCost()
	{
		int id = _pet.cfgMaxLevel.Id;
		bool flag = _pet.level >= id;
		_targetLevel = Math.Max(_pet.level, Math.Min(_targetLevel, id));
		ui.textValue.text = _targetLevel.ToString();
		ui.textValueMax.text = "/" + id;
		_generalPassive.Show(_pet, _targetLevel);
		_costValue = GetCostToLevel(_targetLevel);
		ui.costMoney.SetActive(!flag);
		ui.btnUpdate.SetActive(!flag);
		ui.oneButton.SetActive(!flag && _targetLevel < id);
		ui.maxButton.SetActive(!flag && _targetLevel < id);
		if (!flag)
		{
			int petExpItemCid = TableCenter.global.PetExpItemCid;
			_costMoney.Show(petExpItemCid, _costValue);
			ui.updateRedDot.SetActive(_costMoney.CheckIsEnough(isTip: false));
		}
	}

	private int GetCostToLevel(int targetLevel)
	{
		int num = 0;
		for (int i = _pet.level; i < targetLevel; i++)
		{
			CfgPetLevel cfgPetLevel = TableCenter.petLevel.Get(i);
			num += cfgPetLevel.NextEXP;
			if (i == _pet.level)
			{
				num -= _pet.exp;
			}
		}
		return Math.Max(0, num);
	}

	private int GetMaxAffordableLevel()
	{
		int id = _pet.cfgMaxLevel.Id;
		int petExpItemCid = TableCenter.global.PetExpItemCid;
		int num = Singleton<ItemModule>.Instance.GetNum(petExpItemCid);
		int i;
		for (i = _pet.level; i < id; i++)
		{
			int num2 = TableCenter.petLevel.Get(i).NextEXP;
			if (i == _pet.level)
			{
				num2 -= _pet.exp;
			}
			if (num < num2)
			{
				break;
			}
			num -= num2;
		}
		return Math.Max(Math.Min(_pet.level + 1, id), i);
	}

	private void OnClickAddLevel()
	{
		_targetLevel = Math.Min(_targetLevel + 1, _pet.cfgMaxLevel.Id);
		RefreshLevelAndCost();
	}

	private void OnClickMaxLevel()
	{
		_targetLevel = GetMaxAffordableLevel();
		RefreshLevelAndCost();
	}

	private void OnClickUpdate()
	{
		if (_costValue > 0 && _costMoney.CheckIsEnough())
		{
			SendUpLevel().Forget();
		}
	}

	private async UniTaskVoid SendUpLevel()
	{
		long petId = _pet.id;
		CNetPet.UpLevelResultData upLevelResultData = await PetModule.NetCore.CS_upLevel(petId, _costValue);
		if (upLevelResultData.IsSuccess)
		{
			NoticeModule.ShowNotice(20139).Forget();
			Singleton<PetModule>.Instance.UpdateOrNewPet(upLevelResultData.petPOD);
			MsgDispatcher.Broadcast(MsgEventType.PetCurrentChange, petId);
		}
	}

	private void OnClickChangeName()
	{
		OpenUI<UIPetEditName>(UD_PetEditName.Create(_pet));
	}
}
