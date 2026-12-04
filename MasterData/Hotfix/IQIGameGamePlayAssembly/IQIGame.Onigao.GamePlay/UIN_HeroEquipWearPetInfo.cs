using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroEquipWearPetInfo : UIBaseNode
{
	protected class UIB_UIN_HeroEquipWearPetInfo
	{
		public ExText textSkillDes { get; protected set; }

		public ExText textSkillName { get; protected set; }

		public GameObject commonPetAttribute { get; protected set; }

		public ExToggle toggleShowPet { get; protected set; }

		public ExToggle toggleAllShowPet { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textSkillDes", out var value);
			textSkillDes = value;
			__binding.TryGetVariableValue<ExText>("textSkillName", out var value2);
			textSkillName = value2;
			__binding.TryGetVariableValue<GameObject>("commonPetAttribute", out var value3);
			commonPetAttribute = value3;
			__binding.TryGetVariableValue<ExToggle>("toggleShowPet", out var value4);
			toggleShowPet = value4;
			__binding.TryGetVariableValue<ExToggle>("toggleAllShowPet", out var value5);
			toggleAllShowPet = value5;
		}
	}

	private ListScrollAdapter<UIN_CommonPetTipsBaseAttribute> _perAttrs;

	private Pet pet;

	private HeroData _heroData;

	protected UIB_UIN_HeroEquipWearPetInfo ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroEquipWearPetInfo();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_perAttrs = InitListScroll<UIN_CommonPetTipsBaseAttribute>(ui.commonPetAttribute, OnPetAttrChanged);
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
		ui.toggleShowPet.onValueChanged.AddListener(OnShowPetChange);
		ui.toggleAllShowPet.onValueChanged.AddListener(OnAllShowPetChange);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(Pet pet, HeroData heroData)
	{
		if (pet == null)
		{
			Hide();
			return;
		}
		SetData(pet, heroData);
		Show();
		ShowSkill();
		ShowInitAttrs();
		ShowToggleAllPet();
		ShowHeroPet();
	}

	private void SetData(Pet pet, HeroData heroData)
	{
		this.pet = pet;
		_heroData = heroData;
	}

	private void ClearData()
	{
		pet = null;
	}

	private void ShowSkill()
	{
		SkillBaseData skillData = pet.skillData;
		CfgSkill cfgData = skillData.cfgData;
		ui.textSkillName.text = cfgData.Name;
		ui.textSkillDes.text = skillData.cfgLv.EffectText;
	}

	private void ShowInitAttrs()
	{
		_perAttrs.RefillCells(pet.randomAttr.Count);
	}

	private void OnPetAttrChanged(UIN_CommonPetTipsBaseAttribute item, int index)
	{
		PetAttribute petAttribute = pet.randomAttr.get_Item(index);
		int attrId = petAttribute.attrId;
		int attrValue = petAttribute.attrValue;
		CfgAttribute cfgAttribute = TableCenter.attribute.Get(attrId);
		string strAttributeValue = APIAttributeUIUtils.GetStrAttributeValue(cfgAttribute.ShowType, attrValue);
		item.Show(cfgAttribute.Icon_fullPath, cfgAttribute.Name, strAttributeValue, index);
	}

	private void ShowToggleAllPet()
	{
		ui.toggleAllShowPet.isOn = GameDataCenter.PlayerData.allShowPet;
	}

	private void ShowHeroPet()
	{
		ui.toggleShowPet.SetActive(isActive: false);
		if (_heroData != null && GameDataCenter.PlayerData.pet.TryGetValue(_heroData.petId, out var _))
		{
			ui.toggleShowPet.SetActive(isActive: true);
			ui.toggleShowPet.isOn = _heroData.showPet;
		}
	}

	private void OnShowPetChange(bool isOn)
	{
		Singleton<HeroModule>.Instance.OnPetShowChange(_heroData, isOn);
	}

	public void OnAllShowPetChange(bool isOn)
	{
		Singleton<PlayerModule>.Instance.OnAllShowPetChange(isOn);
	}
}
