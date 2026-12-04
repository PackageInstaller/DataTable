using System;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_OneItem : UIBaseNode
{
	protected class UIB_UIN_OneItem
	{
		public ExImage imageQuality { get; protected set; }

		public ExImage imageIcon { get; protected set; }

		public GameObject imageGray { get; protected set; }

		public GameObject lv { get; protected set; }

		public GameObject star { get; protected set; }

		public ExText textLv { get; protected set; }

		public GameObject countRoot { get; protected set; }

		public ExText textCount { get; protected set; }

		public GameObject costOrHave { get; protected set; }

		public ExText textHave { get; protected set; }

		public ExText textNeed { get; protected set; }

		public ExText textName { get; protected set; }

		public GameObject equipType { get; protected set; }

		public ExImage iconEquipType { get; protected set; }

		public GameObject tagWear { get; protected set; }

		public GameObject tagOtherWearer { get; protected set; }

		public GameObject tagLock { get; protected set; }

		public GameObject tagWearCurr { get; protected set; }

		public GameObject tagWearRepeat { get; protected set; }

		public ExImage iconOtherWearer { get; protected set; }

		public ExButton buttonTip { get; protected set; }

		public GameObject buttonTipObj { get; protected set; }

		public ExImage favorIcon { get; protected set; }

		public GameObject complete { get; protected set; }

		public ExImage imageEquipQuality { get; protected set; }

		public GameObject selected { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("imageQuality", out var value);
			imageQuality = value;
			__binding.TryGetVariableValue<ExImage>("imageIcon", out var value2);
			imageIcon = value2;
			__binding.TryGetVariableValue<GameObject>("imageGray", out var value3);
			imageGray = value3;
			__binding.TryGetVariableValue<GameObject>("lv", out var value4);
			lv = value4;
			__binding.TryGetVariableValue<GameObject>("star", out var value5);
			star = value5;
			__binding.TryGetVariableValue<ExText>("textLv", out var value6);
			textLv = value6;
			__binding.TryGetVariableValue<GameObject>("countRoot", out var value7);
			countRoot = value7;
			__binding.TryGetVariableValue<ExText>("textCount", out var value8);
			textCount = value8;
			__binding.TryGetVariableValue<GameObject>("costOrHave", out var value9);
			costOrHave = value9;
			__binding.TryGetVariableValue<ExText>("textHave", out var value10);
			textHave = value10;
			__binding.TryGetVariableValue<ExText>("textNeed", out var value11);
			textNeed = value11;
			__binding.TryGetVariableValue<ExText>("textName", out var value12);
			textName = value12;
			__binding.TryGetVariableValue<GameObject>("equipType", out var value13);
			equipType = value13;
			__binding.TryGetVariableValue<ExImage>("iconEquipType", out var value14);
			iconEquipType = value14;
			__binding.TryGetVariableValue<GameObject>("tagWear", out var value15);
			tagWear = value15;
			__binding.TryGetVariableValue<GameObject>("tagOtherWearer", out var value16);
			tagOtherWearer = value16;
			__binding.TryGetVariableValue<GameObject>("tagLock", out var value17);
			tagLock = value17;
			__binding.TryGetVariableValue<GameObject>("tagWearCurr", out var value18);
			tagWearCurr = value18;
			__binding.TryGetVariableValue<GameObject>("tagWearRepeat", out var value19);
			tagWearRepeat = value19;
			__binding.TryGetVariableValue<ExImage>("iconOtherWearer", out var value20);
			iconOtherWearer = value20;
			__binding.TryGetVariableValue<ExButton>("buttonTip", out var value21);
			buttonTip = value21;
			__binding.TryGetVariableValue<GameObject>("buttonTipObj", out var value22);
			buttonTipObj = value22;
			__binding.TryGetVariableValue<ExImage>("favorIcon", out var value23);
			favorIcon = value23;
			__binding.TryGetVariableValue<GameObject>("complete", out var value24);
			complete = value24;
			__binding.TryGetVariableValue<ExImage>("imageEquipQuality", out var value25);
			imageEquipQuality = value25;
			__binding.TryGetVariableValue<GameObject>("selected", out var value26);
			selected = value26;
		}
	}

	private ListScrollAdapter<UIN_CommonDarkLight> stars;

	private int currStar;

	private bool openBaseTip = true;

	private Action<UIN_OneItem> _customOnClick;

	protected UIB_UIN_OneItem ui { get; set; }

	private int cfgItemID { get; set; }

	public ItemEquipmentData equipData { get; private set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_OneItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		stars = InitListScroll<UIN_CommonDarkLight>(ui.star, OnStarChanged);
	}

	protected override void OnShow()
	{
		ui.selected.SetActive(value: false);
	}

	protected override void OnHide()
	{
	}

	protected override void OnDispose()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.buttonTip.onClick.AddListener(OnClickTip);
	}

	private void OnClickTip()
	{
		if (_customOnClick != null)
		{
			_customOnClick(this);
		}
		else if (openBaseTip)
		{
			UD_ItemTips uData = UD_ItemTips.NewFromPool().Sync(cfgItemID);
			OpenUI<UIItemTips>(uData);
		}
	}

	private void SetUnitDefualt()
	{
		SetActiveCost(isActive: false);
		SetActiveLv(isActive: false);
		SetGray(isGray: false);
		SetActiveEquipClassType(isActive: false);
		SetActiveEquipTagLock(isActive: false);
		SetActiveEquipTagOtherWearer(isActive: false);
		SetActiveEquipTagWear(isActive: false);
		SetActiveEquipTagWearCurr(isActive: false);
		SetActiveEquipTagWearRepeart(isActive: false);
		SetActiveFavor(isActive: false);
		ui.complete.SetActive(value: false);
		ui.selected.SetActive(value: false);
	}

	public bool Show(CfgItem cfg)
	{
		if (cfg == null)
		{
			Hide();
			return false;
		}
		Show();
		SetUnitDefualt();
		ShowStar(0);
		SetName(cfg.Name);
		SetIcon(cfg.Icon_fullPath);
		SetQuality(cfg.Quality);
		cfgItemID = cfg.Id;
		gameObject.name = "OneItem";
		return true;
	}

	public bool Show(int itemCid, int itemNum)
	{
		CfgItem cfg = TableCenter.item.Get(itemCid);
		bool flag = Show(cfg);
		if (flag)
		{
			SetCount(itemNum, itemNum > 1);
			return flag;
		}
		Hide();
		return flag;
	}

	public void SetActiveCount(bool isActive)
	{
		ui.countRoot.SetActive(isActive);
	}

	private void SetActiveCost(bool isActive)
	{
		ui.costOrHave.SetActive(isActive);
	}

	private void SetActiveLv(bool isActive)
	{
		ui.lv.SetActive(isActive);
	}

	private void SetActiveFavor(bool isActive)
	{
		ui.favorIcon.SetActive(isActive);
	}

	private void SetCost(int numHas, int numCost)
	{
		int num = 2;
		string text = "";
		string text2 = numHas.ToString();
		if (numCost > 0)
		{
			text = "/" + numCost;
			num = ((numCost <= numHas) ? 1 : 0);
		}
		ui.textNeed.text = text;
		ui.textHave.text = text2;
		ui.textHave.color = ((num == 1) ? APICommon.ItemEnoughColor : APICommon.ItemNotEnoughColor);
	}

	public void SetCost(int numHas, int numCost, bool isActive)
	{
		SetCost(numHas, numCost);
		SetActiveCost(isActive);
	}

	public void SetName(string name)
	{
		ui.textName.text = name;
	}

	private void SetCount(int num)
	{
		ui.textCount.text = APIUIWarehouse.GetItemCount(num);
	}

	public void SetCount(int num, bool isActive)
	{
		SetCount(num);
	}

	public void ShowLv(int lv)
	{
		SetLv(lv);
		SetActiveLv(isActive: true);
	}

	private void SetLv(int lv)
	{
		ui.textLv.text = $"{lv:00}";
	}

	public void SetIcon(string img)
	{
		SetImageSprite(ui.imageIcon, img);
	}

	public void SetQuality(int quality)
	{
		SetImageSprite(ui.imageQuality, APICommonItem.GetItemCellQualityIcon(quality));
	}

	private void SetEquipQuality(int quality)
	{
		SetImageSprite(ui.imageEquipQuality, APICommonItem.GetItemEquipQualityIcon(quality));
	}

	public void SetGray(bool isGray)
	{
		ui.imageGray.SetActive(isGray);
	}

	public void SetOpenBaseTip(bool isOpen)
	{
		openBaseTip = isOpen;
		ui.buttonTipObj.SetActive(isOpen);
	}

	public void ShowGift(int giftItemCid, int num, string favorType)
	{
		Show(giftItemCid, num);
		if (string.IsNullOrEmpty(favorType))
		{
			SetActiveFavor(isActive: false);
		}
		else
		{
			SetImageSprite(ui.favorIcon, favorType);
			SetActiveFavor(isActive: true);
		}
		SetOpenBaseTip(isOpen: false);
	}

	public void ShowEquip(ItemEquipmentData equipItem, HeroData heroData, int equipPos)
	{
		if (!ShowEquip(equipItem))
		{
			return;
		}
		int wearEquipPos = heroData.GetWearEquipPos(equipItem);
		if (wearEquipPos > 0 && wearEquipPos == equipPos)
		{
			SetActiveEquipTagWearCurr(isActive: true);
			return;
		}
		HeroData currWearer = equipItem.currWearer;
		if (currWearer != null)
		{
			bool flag = currWearer != heroData;
			if (flag)
			{
				SetEquipOtherWearerIcon(currWearer.cfgSkin.HeadIcon_fullPath);
			}
			SetActiveEquipTagOtherWearer(flag);
			SetActiveEquipTagWear(!flag);
		}
		else if (heroData.GetWearSameCidEquipPos(equipItem) != -1)
		{
			SetActiveEquipTagWearRepeart(isActive: true);
		}
	}

	public bool ShowEquip(ItemEquipmentData equipItem)
	{
		equipData = equipItem;
		CfgItem cfgData = equipItem.cfgData;
		if (!Show(cfgData))
		{
			return false;
		}
		SetActiveEquipTagLock(equipItem.isLock);
		SetEquipClassType(cfgData.SubType);
		ShowStar(equipItem.star, equipItem.maxStar);
		SetEquipQuality(equipItem.cfgData.Quality);
		ShowLv(equipItem.level);
		SetOpenBaseTip(isOpen: false);
		return true;
	}

	private void ShowStar(int currStar, int maxStar = 0)
	{
		this.currStar = currStar;
		stars.RefillCells(maxStar);
	}

	private void OnStarChanged(UIN_CommonDarkLight item, int index)
	{
		bool isLight = currStar >= index + 1;
		item.Show(isLight);
	}

	private void SetActiveEquipClassType(bool isActive)
	{
		ui.equipType.SetActive(isActive);
	}

	private void SetEquipClassType(int equipClassType, bool isActive = true)
	{
		if (isActive)
		{
			SetImageSprite(ui.iconEquipType, APICommonItem.GetItemCellEquipType(equipClassType));
		}
		SetActiveEquipClassType(isActive);
	}

	private void SetActiveEquipTagWear(bool isActive)
	{
		ui.tagWear.SetActive(isActive);
	}

	private void SetActiveEquipTagWearCurr(bool isActive)
	{
		ui.tagWearCurr.SetActive(isActive);
	}

	private void SetActiveEquipTagWearRepeart(bool isActive)
	{
		ui.tagWearRepeat.SetActive(isActive);
	}

	private void SetActiveEquipTagOtherWearer(bool isActive)
	{
		ui.tagOtherWearer.SetActive(isActive);
	}

	private void SetEquipOtherWearerIcon(string heroIconAssetPath)
	{
		SetImageSprite(ui.iconOtherWearer, heroIconAssetPath);
	}

	private void SetActiveEquipTagLock(bool isActive)
	{
		ui.tagLock.SetActive(isActive);
	}

	public void SetCustomClick(Action<UIN_OneItem> onClick)
	{
		_customOnClick = onClick;
		SetOpenBaseTip(isOpen: true);
	}

	public void ShowWithComplete(int itemId, int itemNum, bool complete)
	{
		Show(itemId, itemNum);
		ui.complete.SetActive(complete);
	}

	public void SetSelected(bool isSelected)
	{
		ui.selected.SetActive(isSelected);
	}
}
