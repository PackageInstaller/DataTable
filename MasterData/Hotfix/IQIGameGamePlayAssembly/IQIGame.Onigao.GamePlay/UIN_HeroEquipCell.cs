using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroEquipCell : UIBaseNode
{
	protected class UIB_UIN_HeroEquipCell
	{
		public GameObject equipLock { get; protected set; }

		public ExText lockDesc { get; protected set; }

		public GameObject empty { get; protected set; }

		public GameObject star { get; protected set; }

		public ExText lv { get; protected set; }

		public ExImage equipShow { get; protected set; }

		public ExImage equipQuality { get; protected set; }

		public ExText equipName { get; protected set; }

		public GameObject equip { get; protected set; }

		public ExButton btnEquip { get; protected set; }

		public ExImage iconEquipType { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("equipLock", out var value);
			equipLock = value;
			__binding.TryGetVariableValue<ExText>("lockDesc", out var value2);
			lockDesc = value2;
			__binding.TryGetVariableValue<GameObject>("empty", out var value3);
			empty = value3;
			__binding.TryGetVariableValue<GameObject>("star", out var value4);
			star = value4;
			__binding.TryGetVariableValue<ExText>("lv", out var value5);
			lv = value5;
			__binding.TryGetVariableValue<ExImage>("equipShow", out var value6);
			equipShow = value6;
			__binding.TryGetVariableValue<ExImage>("equipQuality", out var value7);
			equipQuality = value7;
			__binding.TryGetVariableValue<ExText>("equipName", out var value8);
			equipName = value8;
			__binding.TryGetVariableValue<GameObject>("equip", out var value9);
			equip = value9;
			__binding.TryGetVariableValue<ExButton>("btnEquip", out var value10);
			btnEquip = value10;
			__binding.TryGetVariableValue<ExImage>("iconEquipType", out var value11);
			iconEquipType = value11;
		}
	}

	private ListScrollAdapter<UIN_CommonDarkLight> _stars;

	private int _currStar;

	public Action onClickEquip;

	protected UIB_UIN_HeroEquipCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroEquipCell();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_stars = InitListScroll<UIN_CommonDarkLight>(ui.star, OnStarChanged);
		ui.btnEquip.AddClickEvent(OnClickEquip);
	}

	private void ShowStar(int currStar, int maxStar = 0)
	{
		_currStar = currStar;
		_stars.RefillCells(maxStar);
	}

	private void OnStarChanged(UIN_CommonDarkLight item, int index)
	{
		bool isLight = _currStar >= index + 1;
		item.Show(isLight);
	}

	private void OnClickEquip()
	{
		onClickEquip?.Invoke();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(HeroData heroData, int index)
	{
		Show();
		int num = APIUIHeroInfo.LimitLvUnlockHeroEquipColumns.get_Item(index);
		if (num > heroData.level)
		{
			ui.equipLock.SetActive(value: true);
			ui.equip.SetActive(value: false);
			ui.empty.SetActive(value: false);
			ui.lockDesc.text = APIUIHeroInfo.GetHeroEquipColumnUnlockStr(num);
		}
		else
		{
			int equipPos = index + 1;
			ItemEquipmentData wearEquipItem = heroData.GetWearEquipItem(equipPos);
			ui.equipLock.SetActive(value: false);
			RefreshEquipItem(wearEquipItem);
		}
	}

	public void RefreshEquipItem(ItemEquipmentData equipItem)
	{
		if (equipItem == null)
		{
			ui.equip.SetActive(value: false);
			ui.empty.SetActive(value: true);
			return;
		}
		ui.equip.SetActive(value: true);
		ui.empty.SetActive(value: false);
		ui.equipName.text = equipItem.cfgData.Name;
		ui.lv.text = equipItem.level.ToString();
		ShowStar(equipItem.star, equipItem.maxStar);
		string spriteAssetPath = ((equipItem.cfgSkin == null) ? equipItem.cfgData.EquipShow_fullPath : equipItem.cfgSkin.EquipShow_fullPath);
		SetImageSprite(ui.equipShow, spriteAssetPath);
		SetImageSprite(ui.equipQuality, APIUIEquip.GetEquipCellQualityBgPath(equipItem.cfgData.Quality));
		SetImageSprite(ui.iconEquipType, APIUIEquip.GetEquipType(equipItem.cfgData.SubType));
	}
}
