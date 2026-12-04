#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class RoleSkinGetOptionalPanelController : APanelController
{
	private MonoRoleSkinGetOptionalPanelController monoData;

	private ModelItem _modelItem;

	private int _itemId;

	private ItemInfo _itemInfo;

	private ItemsBase _tbItemBase;

	private ItemBoxSkinCheckEnum _type;

	private int _curSel;

	private readonly string[] BGQUALITYICON = new string[6] { "", "", "Assets/GameRes/UI/Lobby/Image/Image1024/Store/Icon_Shop_QualityBg_1.png", "Assets/GameRes/UI/Lobby/Image/Image1024/Store/Icon_Shop_QualityBg_2.png", "Assets/GameRes/UI/Lobby/Image/Image1024/Store/Icon_Shop_QualityBg_3.png", "Assets/GameRes/UI/Lobby/Image/Image1024/Store/Icon_Shop_QualityBg_4.png" };

	protected override void OnOpen()
	{
		Signals.Get<ShowSkinGetOptionalPanel>().AddListener(OnShowSkinGetOptionalPanel);
		if (_modelItem == null)
		{
			_modelItem = ModelFacade4All.GetModel<ModelItem>();
		}
		if (Data is ItemBoxSkinPackOptional itemBoxSkinPackOptional)
		{
			_itemId = (int)itemBoxSkinPackOptional.ItemInfo.id;
			_itemInfo = itemBoxSkinPackOptional.ItemInfo;
			_type = itemBoxSkinPackOptional.Type;
		}
		if (_itemId == 0)
		{
			CSnapLogInstance.Error("数据不合法");
			return;
		}
		Debug.Log($"Anii 界面类型：{_type}");
		_tbItemBase = PbConfigManager.GetTables().TbItemsBase.Get(_itemId);
		if (_tbItemBase == null)
		{
			CSnapLogInstance.Error($"Error, ItemsBase can't found the key:{_itemId} !");
			return;
		}
		int param = _tbItemBase.Param1;
		switch (_type)
		{
		case ItemBoxSkinCheckEnum.Use:
			monoData.btnUse.gameObject.SetActive(value: true);
			switch (param)
			{
			case 100:
				if (_tbItemBase.ItemsShow.Length != 0)
				{
					ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_tbItemBase.ItemsShow[0][0]);
					if (itemsBase.Transform.Count > 0)
					{
						ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get(itemsBase.Transform.get_Item(0));
						monoData.txtDesc.SetText(UIUtils.GetLanguageText(8176) + "\n" + string.Format(UIUtils.GetLanguageText(8184), $" {itemsBase.Transform.get_Item(1)} {UIUtils.GetLanguageText(itemsBase2.Name)}"));
					}
					else
					{
						monoData.txtDesc.SetText(UIUtils.GetLanguageText(8176) + "\n" + string.Format(UIUtils.GetLanguageText(8184), $" {_tbItemBase.Param2} {UIUtils.GetLanguageText(2001)}"));
					}
				}
				else
				{
					monoData.txtDesc.SetText(UIUtils.GetLanguageText(8176) + "\n" + string.Format(UIUtils.GetLanguageText(8184), $" {_tbItemBase.Param2} {UIUtils.GetLanguageText(2001)}"));
				}
				break;
			case 105:
				monoData.txtDesc.SetText(UIUtils.GetLanguageText(8087) + "\n" + string.Format(UIUtils.GetLanguageText(8101), $" {_tbItemBase.Param2} {UIUtils.GetLanguageText(2001)}"));
				break;
			}
			break;
		case ItemBoxSkinCheckEnum.Preview:
			monoData.btnUse.gameObject.SetActive(value: false);
			monoData.txtDesc.SetText(UIUtils.GetLanguageText(8174));
			break;
		}
		RefreshUI();
	}

	protected override void OnClose()
	{
		Signals.Get<ShowSkinGetOptionalPanel>().AddListener(OnShowSkinGetOptionalPanel);
	}

	private void RefreshUI()
	{
		RefreshItemIcon();
		RefreshScrollView();
	}

	private void RefreshItemIcon()
	{
	}

	private void RefreshScrollView()
	{
		monoData.scrollItem.Clear();
		List<RewardData> list = new List<RewardData>();
		ModelFacade4All.GetModel<ModelSkin>();
		for (int i = 0; i < _tbItemBase.ItemsShow.Length; i++)
		{
			int[] array = _tbItemBase.ItemsShow[i];
			list.Add(new RewardData
			{
				id = (uint)array[0],
				count = array[1],
				isGet = _modelItem.CheckHaveImportantItem(array[0])
			});
		}
		monoData.scrollItem.UpdateScrollView(list, 0);
		monoData.scrollItem.SetSelectChangeCallback(ItemSelectChangeCallback);
		ItemSelectChangeCallback(-1, 0);
		monoData.scrollItem.ScrollToBegin();
	}

	private void ItemSelectChangeCallback(int oldIndex, int newIndex)
	{
		if (newIndex >= 0)
		{
			_curSel = newIndex;
			if (_type == ItemBoxSkinCheckEnum.Preview)
			{
				_ = monoData.scrollItem.GetItem(_curSel).GetComponent<RoleSkinRewardItem>().isGet;
			}
		}
	}

	private void OnShowSkinGetOptionalPanel()
	{
		Show();
	}

	private void OnBtnBgClick()
	{
	}

	private void OnBtnCloseClick()
	{
		CloseUI();
	}

	private void OnBtnUseClick()
	{
		_modelItem.Req_UseItems(_itemInfo.guid, 1uL, (uint)_curSel);
		CloseUI();
	}

	private void OnBtnSkinPreviewClick()
	{
		int num = _tbItemBase.ItemsShow[_curSel][0];
		int param = PbConfigManager.GetTables().TbItemsBase.Get(num).Param1;
		RoleSkin roleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(param);
		if (roleSkin == null)
		{
			CSnapLogInstance.Error($"RoleSkin not found : {num}");
			return;
		}
		UISkinData param2 = new UISkinData
		{
			uiType = 0,
			roleId = roleSkin.RoleId,
			skinId = param,
			entry = 1
		};
		MonoSingleton<UIViewManager>.Instance.HideAllPanel();
		MonoSingleton<UIViewManager>.Instance.OpenScreen("SkinOtherJumpWindowController", param2);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoRoleSkinGetOptionalPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnUse.onClick.AddListener(OnBtnUseClick);
		monoData.btnSkinPreview.onClick.AddListener(OnBtnSkinPreviewClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnUse.onClick.RemoveListener(OnBtnUseClick);
		monoData.btnSkinPreview.onClick.RemoveListener(OnBtnSkinPreviewClick);
	}
}
