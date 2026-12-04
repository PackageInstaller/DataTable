using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CommonEquipTips : UIBaseNode
{
	public enum EquipTipBtnType
	{
		Detail,
		Strengthen,
		Wear,
		TakeOff
	}

	protected class UIB_UIN_CommonEquipTips
	{
		public ExImage bgQuality { get; protected set; }

		public GameObject commonItem { get; protected set; }

		public ExText textName { get; protected set; }

		public ExText textNameEng { get; protected set; }

		public GameObject attribueMould { get; protected set; }

		public GameObject skillMould { get; protected set; }

		public ExButton buttonTakeOff { get; protected set; }

		public ExButton buttonWear { get; protected set; }

		public ExButton buttonDetail { get; protected set; }

		public ExButton buttonStrengthen { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("bgQuality", out var value);
			bgQuality = value;
			__binding.TryGetVariableValue<GameObject>("commonItem", out var value2);
			commonItem = value2;
			__binding.TryGetVariableValue<ExText>("textName", out var value3);
			textName = value3;
			__binding.TryGetVariableValue<ExText>("textNameEng", out var value4);
			textNameEng = value4;
			__binding.TryGetVariableValue<GameObject>("attribueMould", out var value5);
			attribueMould = value5;
			__binding.TryGetVariableValue<GameObject>("skillMould", out var value6);
			skillMould = value6;
			__binding.TryGetVariableValue<ExButton>("buttonTakeOff", out var value7);
			buttonTakeOff = value7;
			__binding.TryGetVariableValue<ExButton>("buttonWear", out var value8);
			buttonWear = value8;
			__binding.TryGetVariableValue<ExButton>("buttonDetail", out var value9);
			buttonDetail = value9;
			__binding.TryGetVariableValue<ExButton>("buttonStrengthen", out var value10);
			buttonStrengthen = value10;
		}
	}

	private UIN_OneItem item;

	private ListScrollAdapter<UIN_CommonAttribute> attrs;

	private ListScrollAdapter<UIN_CommonEquipTipsSkill> skills;

	private HeroData heroData;

	private ItemEquipmentData equipItem;

	private ItemEquipmentData oldCompareItem;

	private bool _showDetailInsteadOfStrengthen;

	private Action<EquipTipBtnType, ItemEquipmentData> callOnClickBtn;

	private IReadOnlyDictionary<int, float> equipAllAttrCid2Value;

	private List<int> equipAllAttrCids = ListPool<int>.Get();

	protected UIB_UIN_CommonEquipTips ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CommonEquipTips();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		item = InitChildNode<UIN_OneItem>(ui.commonItem);
		attrs = InitListScroll<UIN_CommonAttribute>(ui.attribueMould, OnAttrChanged);
		skills = InitListScroll<UIN_CommonEquipTipsSkill>(ui.skillMould, OnSkillChanged);
		ui.buttonDetail.onClick.AddListener(OnClickDetail);
		ui.buttonStrengthen.onClick.AddListener(OnClickStrengthen);
		ui.buttonTakeOff.onClick.AddListener(OnClickTakeOff);
		ui.buttonWear.onClick.AddListener(OnClickWear);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnDispose()
	{
		if (equipAllAttrCids != null)
		{
			ListPool<int>.Put(equipAllAttrCids);
		}
		equipAllAttrCids = null;
		ClearData();
	}

	private void ClearData()
	{
		heroData = null;
		equipItem = null;
		oldCompareItem = null;
		callOnClickBtn = null;
		equipAllAttrCid2Value = null;
		equipAllAttrCids?.Clear();
	}

	private void OnClickDetail()
	{
		ExcuteCallOnClick(EquipTipBtnType.Detail);
	}

	private void OnClickStrengthen()
	{
		ExcuteCallOnClick(EquipTipBtnType.Strengthen);
	}

	private void OnClickTakeOff()
	{
		ExcuteCallOnClick(EquipTipBtnType.TakeOff);
	}

	private void OnClickWear()
	{
		ExcuteCallOnClick(EquipTipBtnType.Wear);
	}

	private void ExcuteCallOnClick(EquipTipBtnType btnType)
	{
		callOnClickBtn?.Invoke(btnType, equipItem);
	}

	public void ShowEquipWear(ItemEquipmentData equipItem, HeroData heroData)
	{
		ShowEquipWear(equipItem, heroData, showDetailInsteadOfStrengthen: false, null, null);
	}

	public void ShowEquipWear(ItemEquipmentData equipItem, HeroData heroData, bool showDetailInsteadOfStrengthen, ItemEquipmentData oldCompareItem, Action<EquipTipBtnType, ItemEquipmentData> funcBtnClick)
	{
		callOnClickBtn = funcBtnClick;
		this.heroData = heroData;
		this.oldCompareItem = oldCompareItem;
		_showDetailInsteadOfStrengthen = showDetailInsteadOfStrengthen;
		if (!ShowDefault(equipItem))
		{
			ClearData();
		}
		else
		{
			ShowEquipWearBtn();
		}
	}

	private bool ShowDefault(ItemEquipmentData equipItem)
	{
		if (!IsValidData(equipItem))
		{
			Hide();
			return false;
		}
		SetData(equipItem);
		Show();
		SetUnitDefualt();
		ShowBase();
		ShowAttribute();
		ShowSkill();
		return true;
	}

	private bool IsValidData(ItemData itemData)
	{
		if (itemData != null)
		{
			return itemData.cfgData != null;
		}
		return false;
	}

	private void SetData(ItemEquipmentData equipItem)
	{
		this.equipItem = equipItem;
		equipAllAttrCid2Value = AttributeDataUtils.GetEquipAllAttributeDic(equipItem, GameDataCenter.PlayerData.equipSkins);
		equipAllAttrCids.Clear();
		equipAllAttrCids.AddRange(equipAllAttrCid2Value.Keys);
	}

	private void SetUnitDefualt()
	{
		ui.buttonDetail.SetActive(isActive: false);
		ui.buttonStrengthen.SetActive(isActive: false);
		ui.buttonTakeOff.SetActive(isActive: false);
		ui.buttonWear.SetActive(isActive: false);
	}

	private void ShowBase()
	{
		ItemEquipmentData itemEquipmentData = oldCompareItem ?? equipItem;
		int wearEquipPos = heroData.GetWearEquipPos(itemEquipmentData);
		item.ShowEquip(equipItem, heroData, wearEquipPos);
		CfgItem cfgData = equipItem.cfgData;
		SetImageSprite(ui.bgQuality, APICommpnEquipTips.GetTipTopQualityBar(cfgData.Quality));
		ui.textName.text = cfgData.Name;
	}

	private void ShowAttribute()
	{
		int count = equipAllAttrCids.Count;
		attrs.RefillCells(count);
	}

	private void OnAttrChanged(UIN_CommonAttribute item, int index)
	{
		int num = equipAllAttrCids.get_Item(index);
		float num2 = equipAllAttrCid2Value.get_Item(num);
		if (oldCompareItem != null && AttributeDataUtils.TryGetEquipAttribute(oldCompareItem, num, out var attrValue))
		{
			float changeNum = num2 - attrValue;
			item.Show(num, num2, changeNum, isGrow: false, showValue: true);
		}
		else
		{
			item.Show(num, num2);
		}
	}

	private void ShowSkill()
	{
		int totalCount = Math.Min(equipItem.cfgStar.SkillIds.Count / 2, equipItem.star);
		skills.RefillCells(totalCount);
	}

	private void OnSkillChanged(UIN_CommonEquipTipsSkill item, int index)
	{
		IReadOnlyList<int> skillIds = equipItem.cfgStar.SkillIds;
		int num = skillIds.get_Item(index * 2);
		int skillLv = skillIds.get_Item(index * 2 + 1);
		CfgSkill cfgSkill = TableCenter.skill.Get(num);
		CfgSkillLevel cfg = TableCenter.skillLevel.GetCfg(num, skillLv);
		if (cfgSkill == null || cfg == null)
		{
			LogGame.LogError($"未找到等级1的技能{num}");
		}
		item.Show(1, cfgSkill.Name, cfg.EffectText);
	}

	private void ShowEquipWearBtn()
	{
		if (callOnClickBtn != null)
		{
			ui.buttonDetail.SetActive(_showDetailInsteadOfStrengthen);
			ui.buttonStrengthen.SetActive(!_showDetailInsteadOfStrengthen);
			bool flag = equipItem != oldCompareItem;
			ui.buttonWear.SetActive(flag);
			ui.buttonTakeOff.SetActive(!flag);
		}
	}
}
