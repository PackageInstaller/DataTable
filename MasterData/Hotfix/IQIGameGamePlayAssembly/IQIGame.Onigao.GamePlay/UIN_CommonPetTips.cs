using System;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CommonPetTips : UIBaseNode
{
	public enum PetTipBtnType
	{
		Detail,
		Wear,
		TakeOff
	}

	protected class UIB_UIN_CommonPetTips
	{
		public GameObject baseAttribute { get; protected set; }

		public ExButton buttonTakeOff { get; protected set; }

		public ExButton buttonWear { get; protected set; }

		public ExButton buttonDetail { get; protected set; }

		public ExText textSkillName { get; protected set; }

		public ExText textSkillDes { get; protected set; }

		public GameObject commonHeroEquipPetCell { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("baseAttribute", out var value);
			baseAttribute = value;
			__binding.TryGetVariableValue<ExButton>("buttonTakeOff", out var value2);
			buttonTakeOff = value2;
			__binding.TryGetVariableValue<ExButton>("buttonWear", out var value3);
			buttonWear = value3;
			__binding.TryGetVariableValue<ExButton>("buttonDetail", out var value4);
			buttonDetail = value4;
			__binding.TryGetVariableValue<ExText>("textSkillName", out var value5);
			textSkillName = value5;
			__binding.TryGetVariableValue<ExText>("textSkillDes", out var value6);
			textSkillDes = value6;
			__binding.TryGetVariableValue<GameObject>("commonHeroEquipPetCell", out var value7);
			commonHeroEquipPetCell = value7;
		}
	}

	private UIN_HeroEquipPetCell petUnit;

	private ListScrollAdapter<UIN_CommonPetTipsBaseAttribute> baseAttrs;

	private Pet pet;

	private HeroData heroData;

	private Action<PetTipBtnType, Pet> callOnClickBtn;

	protected UIB_UIN_CommonPetTips ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CommonPetTips();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		petUnit = InitChildNode<UIN_HeroEquipPetCell>(ui.commonHeroEquipPetCell);
		baseAttrs = InitListScroll<UIN_CommonPetTipsBaseAttribute>(ui.baseAttribute, OnBaseAttrChanged);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.buttonDetail.onClick.AddListener(OnClickDetail);
		ui.buttonTakeOff.onClick.AddListener(OnClickTakeOff);
		ui.buttonWear.onClick.AddListener(OnClickWear);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		ClearData();
	}

	private void OnClickDetail()
	{
		ExcuteCallOnClick(PetTipBtnType.Detail);
	}

	private void OnClickTakeOff()
	{
		ExcuteCallOnClick(PetTipBtnType.TakeOff);
	}

	private void OnClickWear()
	{
		ExcuteCallOnClick(PetTipBtnType.Wear);
	}

	private void ExcuteCallOnClick(PetTipBtnType btnType)
	{
		callOnClickBtn?.Invoke(btnType, pet);
	}

	public void ShowWear(Pet pet, HeroData heroData = null, Action<PetTipBtnType, Pet> funcClickBtn = null)
	{
		SetData(pet, heroData, funcClickBtn);
		HideAllBtns();
		Show();
		ShowPet();
		ShowPetSkill();
		ShowPetAttribute();
		ShowOperateBtns();
	}

	private void SetData(Pet pet, HeroData heroData, Action<PetTipBtnType, Pet> funcClickBtn)
	{
		this.pet = pet;
		this.heroData = heroData;
		callOnClickBtn = funcClickBtn;
	}

	private void ClearData()
	{
		pet = null;
		callOnClickBtn = null;
	}

	private void HideAllBtns()
	{
		ui.buttonDetail.SetActive(isActive: false);
		ui.buttonTakeOff.SetActive(isActive: false);
		ui.buttonWear.SetActive(isActive: false);
	}

	private void ShowPet()
	{
		petUnit.Show(pet, null, heroData.level);
	}

	private void ShowPetSkill()
	{
		SkillBaseData skillData = pet.skillData;
		CfgSkill cfgData = skillData.cfgData;
		ui.textSkillName.text = cfgData.Name;
		ui.textSkillDes.text = skillData.cfgLv.EffectText;
	}

	private void ShowPetAttribute()
	{
		baseAttrs.RefillCells(pet.randomAttr.Count);
	}

	private void OnBaseAttrChanged(UIN_CommonPetTipsBaseAttribute item, int index)
	{
		PetAttribute petAttribute = pet.randomAttr.get_Item(index);
		int attrId = petAttribute.attrId;
		int attrValue = petAttribute.attrValue;
		CfgAttribute cfgAttribute = TableCenter.attribute.Get(attrId);
		string strAttributeValue = APIAttributeUIUtils.GetStrAttributeValue(cfgAttribute.ShowType, attrValue);
		item.Show(cfgAttribute.Icon_fullPath, cfgAttribute.Name, strAttributeValue, index);
	}

	private void ShowOperateBtns()
	{
		if (callOnClickBtn != null && heroData != null)
		{
			HeroData currWearer = pet.currWearer;
			bool active = currWearer != heroData;
			bool active2 = currWearer == heroData;
			ui.buttonDetail.SetActive(isActive: true);
			ui.buttonTakeOff.SetActive(active2);
			ui.buttonWear.SetActive(active);
		}
	}
}
