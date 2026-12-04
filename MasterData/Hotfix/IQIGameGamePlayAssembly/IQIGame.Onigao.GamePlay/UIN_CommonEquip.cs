using System;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CommonEquip : UIBaseNode
{
	protected class UIB_UIN_CommonEquip
	{
		public GameObject empty { get; protected set; }

		public ExImage iconEquip { get; protected set; }

		public GameObject star { get; protected set; }

		public ExText textLv { get; protected set; }

		public GameObject type { get; protected set; }

		public GameObject wear { get; protected set; }

		public ExImage iconHeroHead { get; protected set; }

		public ExButton btnView { get; protected set; }

		public GameObject locked { get; protected set; }

		public GameObject lockSelected { get; protected set; }

		public GameObject selected { get; protected set; }

		public ExImage iconType { get; protected set; }

		public ExImage qualityImage { get; protected set; }

		public DynamicRedDotComponent dynamicRedDot { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("empty", out var value);
			empty = value;
			__binding.TryGetVariableValue<ExImage>("iconEquip", out var value2);
			iconEquip = value2;
			__binding.TryGetVariableValue<GameObject>("star", out var value3);
			star = value3;
			__binding.TryGetVariableValue<ExText>("textLv", out var value4);
			textLv = value4;
			__binding.TryGetVariableValue<GameObject>("type", out var value5);
			type = value5;
			__binding.TryGetVariableValue<GameObject>("wear", out var value6);
			wear = value6;
			__binding.TryGetVariableValue<ExImage>("iconHeroHead", out var value7);
			iconHeroHead = value7;
			__binding.TryGetVariableValue<ExButton>("btnView", out var value8);
			btnView = value8;
			__binding.TryGetVariableValue<GameObject>("locked", out var value9);
			locked = value9;
			__binding.TryGetVariableValue<GameObject>("lockSelected", out var value10);
			lockSelected = value10;
			__binding.TryGetVariableValue<GameObject>("selected", out var value11);
			selected = value11;
			__binding.TryGetVariableValue<ExImage>("iconType", out var value12);
			iconType = value12;
			__binding.TryGetVariableValue<ExImage>("qualityImage", out var value13);
			qualityImage = value13;
			__binding.TryGetVariableValue<DynamicRedDotComponent>("dynamicRedDot", out var value14);
			dynamicRedDot = value14;
		}
	}

	private ListScrollAdapter<UIN_CommonDarkLight> stars;

	private bool isInitClickSelf;

	private int dataIndex = -1;

	private bool isTemplateEquipItem;

	private CfgItem cfgEquipItem;

	private Action<int, UIN_CommonEquip> callOnClickSelf;

	private Action<int, UIN_CommonEquip> callOnClickView;

	private bool isViewOneLvOneStar;

	protected UIB_UIN_CommonEquip ui { get; set; }

	public ItemEquipmentData equipItem { get; private set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CommonEquip();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		stars = InitListScroll<UIN_CommonDarkLight>(ui.star, OnStarChanged);
		ui.btnView.onClick.AddListener(OnClickView);
		SetViewActive(active: false);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		ClearData();
	}

	protected override void OnDispose()
	{
		callOnClickSelf = null;
		callOnClickView = null;
	}

	private void OnClickSelf()
	{
		callOnClickSelf?.Invoke(dataIndex, this);
	}

	private void OnClickView()
	{
		callOnClickView?.Invoke(dataIndex, this);
	}

	public void SetCallClickSelf(Action<int, UIN_CommonEquip> onClick)
	{
		InitClickSelf();
		callOnClickSelf = onClick;
	}

	private void InitClickSelf()
	{
		if (!isInitClickSelf)
		{
			isInitClickSelf = true;
			gameObject.GetOrAddComponent<ExButton>().onClick.AddListener(OnClickSelf);
		}
	}

	public void SetCallClickView(Action<int, UIN_CommonEquip> onClick)
	{
		callOnClickView = onClick;
	}

	public void SetViewActive(bool active)
	{
		ui.btnView.SetActive(active);
	}

	public bool ShowTemplate(int itemCid, int itemNum)
	{
		ItemEquipmentData data = ItemEquipmentData.ConvertFromCidNum(itemCid, itemNum);
		Show(data);
		bool flag = equipItem != null;
		if (flag)
		{
			isTemplateEquipItem = true;
		}
		return flag;
	}

	public void ShowOneLvOneStar(ItemEquipmentData data)
	{
		Show(data);
		if (equipItem != null)
		{
			isViewOneLvOneStar = true;
			ViewLv(1);
			ViewStar();
		}
	}

	public void Show(ItemEquipmentData data, int index = -1)
	{
		if (data == null)
		{
			Hide();
			return;
		}
		isTemplateEquipItem = false;
		isViewOneLvOneStar = false;
		bool num = equipItem == null || equipItem != data;
		dataIndex = index;
		equipItem = data;
		cfgEquipItem = data.cfgData;
		Show();
		ui.dynamicRedDot.gameObject.SetActive(value: false);
		SetLockSelected(isLockSelected: false);
		SetSelected(isSelected: false);
		if (num)
		{
			SetEmptyActive(isActive: false);
			ViewQualityAndIconType();
		}
		ViewSkin();
		ViewLv(equipItem.level);
		ViewStar();
		ViewWear();
		SetLocked(equipItem.isLock);
	}

	public void CheckRedPoint()
	{
		ui.dynamicRedDot.Refresh(RedDotId.EquipmentItem, equipItem.id);
	}

	private void ClearData()
	{
		dataIndex = -1;
		if (isTemplateEquipItem)
		{
			equipItem?.Put2Pool();
			isTemplateEquipItem = false;
		}
		equipItem = null;
		isViewOneLvOneStar = false;
		ui.dynamicRedDot.RemoveSelf();
	}

	private void ViewQualityAndIconType()
	{
		CfgItem cfgItem = cfgEquipItem;
		SetImageSprite(ui.iconType, APIUIEquip.GetEquipType(cfgItem.SubType));
		SetImageSprite(ui.qualityImage, APIUIEquip.GetEquipQuality(cfgItem.Quality));
	}

	private void ViewSkin()
	{
		CfgEquipSkin cfgSkin = equipItem.cfgSkin;
		CfgItem cfgItem = cfgEquipItem;
		string spriteAssetPath = cfgSkin?.EquipShow_fullPath ?? cfgItem.EquipShow_fullPath;
		SetImageSprite(ui.iconEquip, spriteAssetPath);
	}

	private void ViewLv(int lv)
	{
		ui.textLv.text = lv.ToString();
	}

	private void ViewStar()
	{
		stars.RefillCells(equipItem.maxStar);
	}

	private void ViewWear()
	{
		HeroData currWearer = equipItem.currWearer;
		bool flag = currWearer != null;
		ui.wear.SetActive(flag);
		if (flag)
		{
			SetImageSprite(ui.iconHeroHead, currWearer.cfgSkin.HeadIcon_fullPath);
		}
	}

	protected void SetEmptyActive(bool isActive)
	{
		ui.empty.SetActive(isActive);
	}

	public void SetSelected(bool isSelected)
	{
		ui.selected.SetActive(isSelected);
	}

	protected void SetLocked(bool locked)
	{
		ui.locked.SetActive(locked);
	}

	public void SetLockSelected(bool isLockSelected)
	{
		ui.lockSelected.SetActive(isLockSelected);
	}

	public void SetLockState(bool locked, bool isLockSelected = false)
	{
		SetLocked(locked);
		SetLockSelected(isLockSelected);
	}

	private void OnStarChanged(UIN_CommonDarkLight item, int index)
	{
		bool isLight = (isViewOneLvOneStar ? 1 : equipItem.star) >= index + 1;
		item.Show(isLight);
	}
}
