using System;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_EquipInfoStar : UIBaseNode
{
	protected class UIB_UIN_EquipInfoStar
	{
		public ExButton buttonRight { get; protected set; }

		public ExButton buttonLeft { get; protected set; }

		public GameObject attributeMould { get; protected set; }

		public GameObject skillDes { get; protected set; }

		public ExToggle toggleMaxStarPreview { get; protected set; }

		public GameObject star { get; protected set; }

		public ExText textCost { get; protected set; }

		public GameObject costMoney { get; protected set; }

		public ExButton btnUpStar { get; protected set; }

		public GameObject starMax { get; protected set; }

		public GameObject costTip { get; protected set; }

		public GameObject equipBody { get; protected set; }

		public ExText equipName { get; protected set; }

		public ExImage equipType { get; protected set; }

		public GameObject bodyStar { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("buttonRight", out var value);
			buttonRight = value;
			__binding.TryGetVariableValue<ExButton>("buttonLeft", out var value2);
			buttonLeft = value2;
			__binding.TryGetVariableValue<GameObject>("attributeMould", out var value3);
			attributeMould = value3;
			__binding.TryGetVariableValue<GameObject>("skillDes", out var value4);
			skillDes = value4;
			__binding.TryGetVariableValue<ExToggle>("toggleMaxStarPreview", out var value5);
			toggleMaxStarPreview = value5;
			__binding.TryGetVariableValue<GameObject>("star", out var value6);
			star = value6;
			__binding.TryGetVariableValue<ExText>("textCost", out var value7);
			textCost = value7;
			__binding.TryGetVariableValue<GameObject>("costMoney", out var value8);
			costMoney = value8;
			__binding.TryGetVariableValue<ExButton>("btnUpStar", out var value9);
			btnUpStar = value9;
			__binding.TryGetVariableValue<GameObject>("starMax", out var value10);
			starMax = value10;
			__binding.TryGetVariableValue<GameObject>("costTip", out var value11);
			costTip = value11;
			__binding.TryGetVariableValue<GameObject>("equipBody", out var value12);
			equipBody = value12;
			__binding.TryGetVariableValue<ExText>("equipName", out var value13);
			equipName = value13;
			__binding.TryGetVariableValue<ExImage>("equipType", out var value14);
			equipType = value14;
			__binding.TryGetVariableValue<GameObject>("bodyStar", out var value15);
			bodyStar = value15;
		}
	}

	private UIN_EquipBody equip;

	private ListScrollAdapter<UIN_EquipInfoLevelAttribute> attrs;

	private ListScrollAdapter<UIN_CommonTitleValue> skillNameDescs;

	private ListScrollAdapter<UIN_CommonDarkLightPreview> stars;

	private UIN_CostMoney costMoney;

	private UD_EquipInfo udEquip;

	private int equipCount;

	private int equipIndex;

	private int starInit;

	private int starCurr;

	private int starMax;

	private bool isStarMaxInit;

	protected UIB_UIN_EquipInfoStar ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_EquipInfoStar();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.buttonRight.onClick.AddListener(OnClickRight);
		ui.buttonLeft.onClick.AddListener(OnClickLeft);
		ui.btnUpStar.onClick.AddListener(OnClickUp);
		ui.toggleMaxStarPreview.onValueChanged.AddListener(OnValChangeMaxStarPreview);
		equip = InitChildNode<UIN_EquipBody>(ui.equipBody);
		equip.InitStarDisplay(ui.bodyStar);
		equip.SetCallClickView(OnClickEquipView);
		attrs = InitListScroll<UIN_EquipInfoLevelAttribute>(ui.attributeMould, OnAttrChanged);
		skillNameDescs = InitListScroll<UIN_CommonTitleValue>(ui.skillDes, OnSkillNameDescChanged);
		stars = InitListScroll<UIN_CommonDarkLightPreview>(ui.star, OnStarChanged);
		costMoney = InitChildNode<UIN_CostMoney>(ui.costMoney);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void OnClickRight()
	{
		GetBelongUI()?.ChangeEquip(isNext: true);
	}

	private UIEquipInfo GetBelongUI()
	{
		return belongWindow as UIEquipInfo;
	}

	private void OnClickLeft()
	{
		GetBelongUI()?.ChangeEquip(isNext: false);
	}

	private void OnClickEquipView()
	{
		GetBelongUI()?.ShowEquipPicture();
	}

	private void OnValChangeMaxStarPreview(bool isOn)
	{
		ViewPreview(isOn);
	}

	private void OnClickUp()
	{
		ItemEquipmentData itemEquipmentData = udEquip?.equipItem;
		if (itemEquipmentData == null)
		{
			return;
		}
		if (!costMoney.CheckIsEnough())
		{
			NoticeModule.ShowNoticeNoCall(20188);
			return;
		}
		CfgEquipStar cfgStar = itemEquipmentData.cfgStar;
		if (cfgStar.CostBasicEquipNum > 0 && Singleton<ItemModule>.Instance.GetNum(itemEquipmentData.cid, FilterCostItem) < cfgStar.CostBasicEquipNum)
		{
			NoticeModule.ShowNoticeNoCall(20188);
		}
		else if (Singleton<EquipmentModule>.Instance.CheckCanStarUpLvCosts(itemEquipmentData))
		{
			SendUpStar().Forget();
		}
	}

	private async UniTaskVoid SendUpStar()
	{
		if ((await EquipmentModule.NetCore.CS_upStar(udEquip.equipItem.id)).IsSuccess)
		{
			udEquip.RefresEquipItems();
			RefreshCountAndIndex();
			(parentNode as UIEquipInfo)?.Refresh();
			Singleton<EquipmentModule>.Instance.RefreshEquipmentRedDot();
		}
	}

	protected override void OnDispose()
	{
		equip = null;
		attrs = null;
		skillNameDescs = null;
		stars = null;
		costMoney = null;
		udEquip = null;
		equipIndex = 0;
		equipCount = 0;
	}

	public void Show(UD_EquipInfo udEquip)
	{
		Show();
		this.udEquip = udEquip;
		RefreshCountAndIndex();
		Refresh();
	}

	private void RefreshCountAndIndex()
	{
		equipCount = udEquip.equipCount;
		equipIndex = udEquip.equipIndex;
	}

	private void Refresh(ItemEquipmentData equipItem = null)
	{
		equipItem = ((equipItem == null) ? udEquip.equipItem : equipItem);
		udEquip.ChangeEquip(equipItem);
		RefreshData();
		SetImageSprite(ui.equipType, APIUIEquip.GetEquipType(udEquip.equipItem.cfgData.SubType));
		ui.equipName.text = udEquip.equipItem.cfgData.Name;
		equip.Refresh(equipItem);
		ViewBtn();
		ViewAttribute();
		ViewSkillNameDesc();
		ViewStar();
		ViewCost();
		ViewMax();
	}

	private void RefreshData()
	{
		ItemEquipmentData equipItem = udEquip.equipItem;
		starInit = equipItem.star;
		starMax = equipItem.maxStar;
		isStarMaxInit = starMax <= starInit;
		starCurr = Math.Min(starInit + 1, starMax);
		ui.toggleMaxStarPreview.SetIsOnWithoutNotify(value: false);
	}

	private void ViewBtn()
	{
		ui.buttonRight.SetActive(equipIndex < equipCount - 1);
		ui.buttonLeft.SetActive(equipIndex > 0);
		ui.toggleMaxStarPreview.SetActive(!isStarMaxInit);
		ui.btnUpStar.SetActive(!isStarMaxInit);
	}

	private void ViewAttribute()
	{
		int count = udEquip.allAttributeCids.Count;
		attrs.RefillCells(count);
	}

	private void OnAttrChanged(UIN_EquipInfoLevelAttribute item, int index)
	{
		ItemEquipmentData equipItem = udEquip.equipItem;
		int num = udEquip.allAttributeCids.get_Item(index);
		float attributeValue = udEquip.GetAttributeValue(num);
		float num2 = 0f;
		if (!isStarMaxInit)
		{
			num2 = AttributeDataUtils.GetEquipChangeAttributeByUpStar(equipItem, num, starCurr);
		}
		item.Show(num, attributeValue, attributeValue + num2);
	}

	private void ViewSkillNameDesc()
	{
		ItemEquipmentData equipItem = udEquip.equipItem;
		int totalCount = TableCenter.equipStar.GetCfg(equipItem.cid, starCurr).SkillIds.Count / 2;
		skillNameDescs.RefillCells(totalCount);
	}

	private void OnSkillNameDescChanged(UIN_CommonTitleValue item, int index)
	{
		ItemEquipmentData equipItem = udEquip.equipItem;
		CfgEquipStar cfg = TableCenter.equipStar.GetCfg(equipItem.cid, starCurr);
		int num = cfg.SkillIds.get_Item(index * 2);
		CfgSkillLevel cfg2 = TableCenter.skillLevel.GetCfg(num, cfg.SkillIds.get_Item(index * 2 + 1));
		CfgSkill cfgSkill = TableCenter.skill.Get(num);
		int state = ((starInit >= index + 1) ? 1 : 0);
		item.SetState(state);
		item.Show(cfg2.EffectText, cfgSkill.Name);
	}

	private void ViewStar()
	{
		stars.RefillCells(starMax);
		equip.RefreshStars(starInit, starMax, starCurr);
	}

	private void OnStarChanged(UIN_CommonDarkLightPreview item, int index)
	{
		int num = index + 1;
		int state = 0;
		if (starInit >= num)
		{
			state = 1;
		}
		else if (starCurr >= num)
		{
			state = 2;
		}
		item.Show(state);
	}

	private bool FilterCostItem(ItemData item)
	{
		if (item == null)
		{
			return false;
		}
		if (item is ItemEquipmentData { level: <=1, star: <=1 } itemEquipmentData)
		{
			if (!itemEquipmentData.isLock && itemEquipmentData.currWearer == null)
			{
				return udEquip.equipItem != itemEquipmentData;
			}
			return false;
		}
		return false;
	}

	private void ViewCost()
	{
		if (isStarMaxInit)
		{
			ui.costTip.SetActive(value: false);
			costMoney.Hide();
			return;
		}
		ItemEquipmentData equipItem = udEquip.equipItem;
		CfgEquipStar cfgStar = equipItem.cfgStar;
		int num = -1;
		int i = 0;
		for (int count = cfgStar.CostItems.Count; i < count; i += APIUIEquip.OneCostItemCount)
		{
			CfgItem cfgItem = TableCenter.item.Get(cfgStar.CostItems.get_Item(i));
			if (cfgItem != null && cfgItem.Type == ItemType.Basic)
			{
				num = i;
			}
		}
		if (num >= 0)
		{
			costMoney.Show(cfgStar.CostItems.get_Item(num), cfgStar.CostItems.get_Item(num + 1));
		}
		else
		{
			costMoney.Hide();
		}
		bool flag = cfgStar.CostBasicEquipNum > 0;
		ui.costTip.SetActive(flag);
		if (flag)
		{
			int cid = equipItem.cid;
			int num2 = Singleton<ItemModule>.Instance.GetNum(cid, FilterCostItem);
			ui.textCost.text = $"{num2}/{cfgStar.CostBasicEquipNum}";
		}
	}

	private void ViewMax()
	{
		ui.starMax.SetActive(isStarMaxInit);
	}

	private void ViewPreview(bool isPreview)
	{
		starCurr = (isPreview ? starMax : Math.Min(starInit + 1, starMax));
		ViewAttribute();
		ViewSkillNameDesc();
		ViewStar();
	}
}
