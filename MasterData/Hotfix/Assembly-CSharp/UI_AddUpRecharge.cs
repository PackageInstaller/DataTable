using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using Unity.Mathematics;
using UnityEngine;

public class UI_AddUpRecharge : UIBase
{
	public Animation _animation;

	[Header("角色展示")]
	public GameObject uiObj_character;

	public UITexture texture_character;

	public UI2DSprite sprite_element;

	public GameObject[] character_starList;

	public UIGrid grid_character;

	public UILabel label_characterName;

	[Header("记忆展示")]
	public GameObject uiObj_core;

	public UITexture texture_core;

	public UI2DSprite sprite_trait;

	public GameObject[] core_starList;

	public UIGrid grid_core;

	public UILabel label_coreName;

	[Header("道具展示")]
	public GameObject uiObj_item;

	public UI2DSprite sprite_item1;

	public UI2DSprite sprite_item2;

	public UILabel label_item1;

	public UILabel label_item2;

	[Header("稀有道具展示")]
	public GameObject uiObj_rareItem_character;

	public UITexture texture_rareItem_character;

	public UILabel label_rareItemDesc_character;

	[Header("稀有道具展示")]
	public GameObject uiObj_rareItem_core;

	public UITexture texture_rareItem_core;

	public UILabel label_rareItemDesc_core;

	[Header("箭头")]
	public GameObject uiObj_arrowLeft;

	public GameObject uiObj_arrowRight;

	[Header("奖励信息")]
	public GameObject uiObj_btnGet;

	public GameObject uiObj_btnGetted;

	public GameObject uiObj_btnNotReach;

	public UIGrid grid_reward;

	public UILabel label_desc;

	public UILabel label_price;

	public UI2DSprite sprite_icon;

	public GameObject uiObj_detail;

	private int _characterId;

	private int _coreId;

	private int _pageId;

	private int _pageMax;

	private List<GameData_ShopPayExt> _ShopPayExts;

	private GameData_ShopPayExt _currentShopPayExt;

	private int _panelType;

	private Ctrl_Shop ctrl_shop;

	public override void Init()
	{
		base.Init();
		ctrl_shop = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Shop>();
	}

	public override void Term()
	{
		base.Term();
	}

	public override void RequestData()
	{
		base.RequestData();
		Singleton<DataHub>.Get().GetDataList(out _ShopPayExts);
		if (_ShopPayExts != null)
		{
			SetDefalutPage();
			_pageMax = _ShopPayExts.Count;
			SwitchPage(_pageId);
			List<GameData_Help> pageHelp = DataMisc.GetPageHelp("UI_AddUpRecharge");
			if (pageHelp != null && pageHelp.Count > 0)
			{
				GLMisc.SetActive(uiObj_detail, in_enable: true);
			}
			else
			{
				GLMisc.SetActive(uiObj_detail, in_enable: false);
			}
		}
	}

	private void SetDefalutPage()
	{
		int pageId = 0;
		int panelType = 0;
		for (int i = 0; i < _ShopPayExts.Count; i++)
		{
			if (!ctrl_shop.CheckIsGettedTotalRechargeReward(_ShopPayExts.get_Item(i).ID))
			{
				_pageId = i;
				List<VecInt3> list = GLMisc.ParseMultiVec3FromStr_noCache(_ShopPayExts.get_Item(i).Pic);
				if (list.Count > 0)
				{
					_panelType = list.get_Item(0).x;
				}
				return;
			}
			pageId = i;
			List<VecInt3> list2 = GLMisc.ParseMultiVec3FromStr_noCache(_ShopPayExts.get_Item(i).Pic);
			if (list2.Count > 0)
			{
				panelType = list2.get_Item(0).x;
			}
		}
		_pageId = pageId;
		_panelType = panelType;
	}

	private void SwitchPage(int page)
	{
		if (page < 0)
		{
			page = 0;
		}
		if (page >= _pageMax)
		{
			page = _pageMax - 1;
		}
		_pageId = page;
		PlayCloseAnim(_panelType, () =>
		{
			RefreshPanel(_ShopPayExts.get_Item(_pageId));
			PlayOpenAnim(_panelType);
			RefreshArrow();
		});
	}

	public void RefreshPanel(GameData_ShopPayExt gameData)
	{
		_currentShopPayExt = gameData;
		int totalRechargeNum = ctrl_shop.GetTotalRechargeNum();
		float y = (float)gameData.Amount_CNY / 100f;
		float x = (float)totalRechargeNum / 100f;
		GLMisc.SetText(label_price, math.min(x, y) + "/" + y + GLMisc.StringText("CS_AutoExportText163"));
		GLMisc.SetActive(sprite_icon, in_enable: false);
		label_price.transform.localPosition = new Vector3(-55f, -480f, 0f);
		GLMisc.SetText(label_desc, gameData.Desc);
		List<VecInt3> list = GLMisc.ParseMultiVec3FromStr_noCache(gameData.Pic);
		if (list.Count > 0)
		{
			int x2 = list.get_Item(0).x;
			int y2 = list.get_Item(0).y;
			_panelType = x2;
			switch (x2)
			{
			case 1:
				RefreshPanel_Character(y2);
				break;
			case 2:
				RefreshPanel_Core(y2);
				break;
			case 3:
			{
				int z = list.get_Item(0).z;
				int cItemId = ((list.Count > 1) ? list.get_Item(1).y : 0);
				int itemNum = ((list.Count > 1) ? list.get_Item(1).z : 0);
				RefreshPanel_Item(y2, z, cItemId, itemNum);
				break;
			}
			case 4:
				RefreshPanel_RareItem_Character(y2);
				break;
			case 5:
				RefreshPanel_RareItem_Core(y2);
				break;
			}
		}
		RefreshRewardBtn();
		GLMisc.ReleaseChildItems(grid_reward.transform);
		List<VecInt2> list2 = GLMisc.ParseMultiVec2FromStr_noCache(gameData.Reward);
		for (int i = 0; i < list2.Count; i++)
		{
			int x3 = list2.get_Item(i).x;
			int y3 = list2.get_Item(i).y;
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(x3);
			if (data == null)
			{
				return;
			}
			UIComponent_item uIComponent = GLMisc.GetUIComponent<UIComponent_item>(Name_UIComponent.UIComponent_item, grid_reward.transform);
			uIComponent.RefreshData(data, (GameObject a) =>
			{
				CommonUI.ShowCommonItemTips(data);
			});
			uIComponent.RefreshCount(y3);
		}
		grid_reward.Reposition();
	}

	public void RefreshRewardBtn()
	{
		if (_currentShopPayExt != null)
		{
			int totalRechargeNum = ctrl_shop.GetTotalRechargeNum();
			int amount_CNY = _currentShopPayExt.Amount_CNY;
			if (ctrl_shop.CheckIsGettedTotalRechargeReward(_currentShopPayExt.ID))
			{
				GLMisc.SetActive(uiObj_btnGet, in_enable: false);
				GLMisc.SetActive(uiObj_btnGetted, in_enable: true);
				GLMisc.SetActive(uiObj_btnNotReach, in_enable: false);
			}
			else if (totalRechargeNum >= amount_CNY)
			{
				GLMisc.SetActive(uiObj_btnGet, in_enable: true);
				GLMisc.SetActive(uiObj_btnGetted, in_enable: false);
				GLMisc.SetActive(uiObj_btnNotReach, in_enable: false);
			}
			else
			{
				GLMisc.SetActive(uiObj_btnGet, in_enable: false);
				GLMisc.SetActive(uiObj_btnGetted, in_enable: false);
				GLMisc.SetActive(uiObj_btnNotReach, in_enable: true);
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_btnGet, in_enable: false);
			GLMisc.SetActive(uiObj_btnGetted, in_enable: false);
			GLMisc.SetActive(uiObj_btnNotReach, in_enable: false);
		}
	}

	public void RefreshPanel_Character(int cItemId)
	{
		GLMisc.SetActive(uiObj_character, in_enable: true);
		GLMisc.SetActive(uiObj_core, in_enable: false);
		GLMisc.SetActive(uiObj_item, in_enable: false);
		GLMisc.SetActive(uiObj_rareItem_character, in_enable: false);
		GLMisc.SetActive(uiObj_rareItem_core, in_enable: false);
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(cItemId);
		if (data == null || data.itemType != 14)
		{
			return;
		}
		int id = (_characterId = DataMisc.GetItemEffectValue(cItemId));
		GameData_Character data2 = Singleton<DataHub>.Get().GetData<GameData_Character>(id);
		if (data2 == null)
		{
			return;
		}
		GLMisc.SetText(label_characterName, data2.name);
		GLMisc.SetUITexture_CharacterView(texture_character, data2.icon);
		int type = GLMisc.ParseStringToInt(data2.element_type);
		Color elementColor = CommonColor.GetElementColor(type);
		GLMisc.SetUI2DSprite_Element(sprite_element, type.ToString());
		GLMisc.SetColor(sprite_element, elementColor);
		GameData_CharacterPlayer data3 = Singleton<DataHub>.Get().GetData<GameData_CharacterPlayer>(id);
		if (data3 != null)
		{
			for (int i = 0; i < character_starList.Length; i++)
			{
				GLMisc.SetActive(character_starList[i], i < data3.buddyStar);
			}
			grid_character.Reposition();
		}
	}

	public void RefreshPanel_Core(int cItemId)
	{
		GLMisc.SetActive(uiObj_character, in_enable: false);
		GLMisc.SetActive(uiObj_core, in_enable: true);
		GLMisc.SetActive(uiObj_item, in_enable: false);
		GLMisc.SetActive(uiObj_rareItem_character, in_enable: false);
		GLMisc.SetActive(uiObj_rareItem_core, in_enable: false);
		_coreId = cItemId;
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(cItemId);
		if (data != null && data.itemType == 102)
		{
			GLMisc.SetUITexture_Core(texture_core, data.icon);
			GLMisc.SetText(label_coreName, data.name);
			GameData_Equip equipDataOfItemCsvId = DataMisc.GetEquipDataOfItemCsvId(cItemId);
			if (equipDataOfItemCsvId != null)
			{
				int charType = equipDataOfItemCsvId.charType;
				GLMisc.SetUI2DSprite_CoreTrait(sprite_trait, charType);
			}
			int rare = data.rare;
			for (int i = 0; i < core_starList.Length; i++)
			{
				GLMisc.SetActive(core_starList[i], rare > i);
			}
			grid_core.Reposition();
		}
	}

	public void RefreshPanel_Item(int cItemId1, int itemNum1, int cItemId2, int itemNum2)
	{
		GLMisc.SetActive(uiObj_character, in_enable: false);
		GLMisc.SetActive(uiObj_core, in_enable: false);
		GLMisc.SetActive(uiObj_item, in_enable: true);
		GLMisc.SetActive(uiObj_rareItem_character, in_enable: false);
		GLMisc.SetActive(uiObj_rareItem_core, in_enable: false);
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(cItemId1);
		if (data != null)
		{
			GLMisc.SetUI2DSprite_Item(sprite_item1, data.icon);
			GLMisc.SetText(label_item1, "x" + itemNum1);
		}
		GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(cItemId2);
		if (data2 != null)
		{
			GLMisc.SetUI2DSprite_Item(sprite_item2, data2.icon);
			GLMisc.SetText(label_item2, "x" + itemNum2);
		}
	}

	public void RefreshPanel_RareItem_Character(int cItemId)
	{
		GLMisc.SetActive(uiObj_character, in_enable: false);
		GLMisc.SetActive(uiObj_core, in_enable: false);
		GLMisc.SetActive(uiObj_item, in_enable: false);
		GLMisc.SetActive(uiObj_rareItem_character, in_enable: true);
		GLMisc.SetActive(uiObj_rareItem_core, in_enable: false);
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(cItemId);
		if (data != null && data.itemType == 14)
		{
			int id = (_characterId = DataMisc.GetItemEffectValue(cItemId));
			GameData_Character data2 = Singleton<DataHub>.Get().GetData<GameData_Character>(id);
			if (data2 != null)
			{
				GLMisc.SetUITexture_CharacterView(texture_rareItem_character, data2.icon);
				GLMisc.SetText(label_rareItemDesc_character, GLMisc.StringText("UI_AddUpRechargeRareItem_" + _currentShopPayExt.ID));
			}
		}
	}

	public void RefreshPanel_RareItem_Core(int cItemId)
	{
		GLMisc.SetActive(uiObj_character, in_enable: false);
		GLMisc.SetActive(uiObj_core, in_enable: false);
		GLMisc.SetActive(uiObj_item, in_enable: false);
		GLMisc.SetActive(uiObj_rareItem_character, in_enable: false);
		GLMisc.SetActive(uiObj_rareItem_core, in_enable: true);
		_coreId = cItemId;
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(cItemId);
		if (data != null && data.itemType == 102)
		{
			GLMisc.SetUITexture_Core(texture_rareItem_core, data.icon);
			GLMisc.SetText(label_rareItemDesc_core, GLMisc.StringText("UI_AddUpRechargeRareItem_" + _currentShopPayExt.ID));
			grid_core.Reposition();
		}
	}

	private void PlayOpenAnim(int type)
	{
		switch (type)
		{
		case 1:
		case 4:
			_animation?.PlayQueued("UI_AddUpRecharge_Character_Open");
			break;
		case 2:
		case 5:
			_animation?.PlayQueued("UI_AddUpRecharge_Core_Open");
			break;
		case 3:
			_animation?.PlayQueued("UI_AddUpRecharge_Item_Open");
			break;
		}
	}

	private void PlayCloseAnim(int type, Action callback = null)
	{
		float delay = 0f;
		string text = "";
		switch (type)
		{
		case 1:
		case 4:
			text = "UI_AddUpRecharge_Character_Close";
			break;
		case 2:
		case 5:
			text = "UI_AddUpRecharge_Core_Close";
			break;
		case 3:
			text = "UI_AddUpRecharge_Item_Close";
			break;
		}
		if (text != "")
		{
			_animation?.Play(text);
			if (_animation.get_Item(text) != null)
			{
				delay = _animation.get_Item(text).length;
			}
		}
		DelayInvokeOnce(delay, callback);
	}

	private void RefreshArrow()
	{
		GLMisc.SetActive(uiObj_arrowLeft, _pageId > 0);
		GLMisc.SetActive(uiObj_arrowRight, _pageId < _pageMax - 1);
	}

	public void CB_ClickLeftBtn()
	{
		_pageId--;
		SwitchPage(_pageId);
	}

	public void CB_ClickRightBtn()
	{
		_pageId++;
		SwitchPage(_pageId);
	}

	public void CB_CharacterView()
	{
		if (_characterId > 0)
		{
			CommonUI.ShowCatalogCharacterView(_characterId);
		}
	}

	public void CB_CoreView()
	{
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(_coreId);
		if (data != null)
		{
			CommonUI.ShowCommonItemTips(data);
		}
	}

	public void CB_ClickGetRewardBtn()
	{
		if (_currentShopPayExt != null)
		{
			Singleton<PayManager>.Get().proto_Shop_PayExtReward(_currentShopPayExt.ID, () =>
			{
				SetDefalutPage();
				SwitchPage(_pageId);
			});
		}
	}

	public void CB_ClickGotoRewardBtn()
	{
		if (_currentShopPayExt != null)
		{
			closeMe();
			HelperGotoUI.Go(34 + ";3;1");
		}
	}

	public void CB_ClickDetailBtn()
	{
		List<GameData_Help> pageHelp = DataMisc.GetPageHelp("UI_AddUpRecharge");
		if (pageHelp != null && pageHelp.Count > 0)
		{
			CommonUI.ShowPageHelp(pageHelp);
		}
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}
}
