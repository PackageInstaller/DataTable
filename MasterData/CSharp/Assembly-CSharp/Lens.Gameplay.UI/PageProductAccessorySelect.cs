using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageProductAccessorySelect")]
public class PageProductAccessorySelect : Page, ICheckable, IEscSystem, IUISystem
{
	protected const string ITEMS_GRID_V_IEW = "items_gridVIew";

	protected LGridViewBinderModuleWrap<CellIconBag> m_itemsGridView;

	protected const string MODULE_COMMON_TIP_LARGE_TRAN = "moduleCommonTipLargeTran";

	protected const string TRANS_CELL_BASIC_ITEM = "trans_cellBasicItem";

	protected RectTransform m_moduleCommonTipLargeTran;

	protected RectTransform m_transCellBasicItem;

	private ModuleCommonTipBase m_moduleCommonTipBase;

	private int m_difficulty = 1;

	private int m_dungeonOptionId;

	private int m_productNum = 1;

	private TDAccessoryProduct m_tdAccessoryProduct;

	private List<RewardData> m_randomRewardList = new List<RewardData>();

	private int m_selectItemId;

	private int m_selectItemType;

	private int m_heroId;

	private Action<int, int> m_onSelectedCallback;

	private CellIconBag m_cellIconBag;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleCommonTipLargeTran = bind.GetComponent<RectTransform>("moduleCommonTipLargeTran");
		m_transCellBasicItem = bind.GetComponent<RectTransform>("trans_cellBasicItem");
		m_itemsGridView = new LGridViewBinderModuleWrap<CellIconBag>("items_gridVIew", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_itemsGridView.Dispose();
	}

	public override void Created()
	{
		m_itemsGridView.SetOnAddAction(OnGridAccessoryItemAdd);
		m_moduleCommonTipBase = AddModule<ModuleCommonTipBase, GameObject>(this, m_moduleCommonTipLargeTran.gameObject);
		m_cellIconBag = AddModule<CellIconBag, GameObject>(this, m_transCellBasicItem.gameObject);
		InitModuleCommonTip();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		RefreshData();
		RefreshUI();
	}

	public bool Check(UIOptions options)
	{
		if (options == null)
		{
			return false;
		}
		if (options is ProductAccessorySelectOptions { dungeonOptionId: >0, difficulty: >0 })
		{
			return true;
		}
		return false;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_onSelectedCallback = null;
	}

	private void OnGridAccessoryItemAdd(GameObject go, int index, bool isNew, CellIconBag cell)
	{
		if (index >= 0 && index < m_randomRewardList.Count)
		{
			RewardData data = m_randomRewardList.get_Item(index);
			ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(data.itemType, data.itemId);
			_ = itemConfig.quality;
			Action value = () =>
			{
				m_selectItemId = data.itemId;
				m_selectItemType = data.itemType;
				RefreshAccessoryListSelected();
			};
			Action value2 = () =>
			{
			};
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("itemNumTxt", itemConfig.name);
			luaTable.Set("callback", value);
			luaTable.Set("longPressCallback", value2);
			cell.SetDataContent(data.itemType, data.itemId, luaTable);
			cell.SetSelect(m_selectItemId == data.itemId);
		}
	}

	private bool CheckRecommend(int accessoryId)
	{
		return TDAccessoryProductTable.CheckHeroAccessoryRecommend(m_heroId, accessoryId);
	}

	private void InitModuleCommonTip()
	{
		ModuleCommonTipBase.ModuleCommonTipBaseParams moduleCommonTipBaseParams = ClassManager.Get<ModuleCommonTipBase.ModuleCommonTipBaseParams>();
		moduleCommonTipBaseParams.txtTitle = TDWordsTable.GetValue("ui_notice_accessory_product_locate_text");
		moduleCommonTipBaseParams.hideConfirm = false;
		moduleCommonTipBaseParams.hideCancel = false;
		m_moduleCommonTipBase.SetInitModule(moduleCommonTipBaseParams);
		m_moduleCommonTipBase.SetGeneralCallBack(OnClickClose, OnClickConfirm, OnClickClose, OnClickClose);
	}

	private void RefreshData()
	{
		if (options is ProductAccessorySelectOptions productAccessorySelectOptions)
		{
			m_dungeonOptionId = productAccessorySelectOptions.dungeonOptionId;
			m_difficulty = productAccessorySelectOptions.difficulty;
			m_productNum = productAccessorySelectOptions.productNum;
			m_selectItemId = productAccessorySelectOptions.lastSelectItemId;
			m_selectItemType = productAccessorySelectOptions.lastSelectItemType;
			m_heroId = productAccessorySelectOptions.heroId;
			m_onSelectedCallback = productAccessorySelectOptions.onSelectedCallback;
			m_tdAccessoryProduct = TDAccessoryProductTable.GetTDAccessoryProduct(m_dungeonOptionId, m_difficulty);
		}
	}

	private void RefreshUI()
	{
		RefreshCost();
		RefreshAccessoryList();
	}

	private void RefreshCost()
	{
		bool flag = true;
		if (m_tdAccessoryProduct != null)
		{
			List<RewardData> list = DataUtil.ParseRewardConfig(m_tdAccessoryProduct.locateCost);
			if (list != null && list.Count > 0)
			{
				flag = false;
				RewardData rewardData = list.get_Item(0);
				int num = rewardData.itemNum * m_productNum;
				m_cellIconBag.SetGeneralContentWithNoAccess(rewardData.itemType, rewardData.itemId, num);
			}
		}
		m_cellIconBag.SetContentActive(!flag);
	}

	private void RefreshAccessoryList()
	{
		m_randomRewardList.Clear();
		if (m_tdAccessoryProduct != null)
		{
			foreach (RewardData item in DataUtil.ParseDropRewardConfig(m_tdAccessoryProduct.dropId))
			{
				if (item.itemType == 15 || item.itemType == 33)
				{
					m_randomRewardList.Add(item);
				}
			}
			m_randomRewardList.Sort((RewardData a, RewardData b) =>
			{
				TDAccessory tDAccessory = TDAccessoryProduct.GetTDAccessory(a);
				TDAccessory tDAccessory2 = TDAccessoryProduct.GetTDAccessory(b);
				if (tDAccessory.rarity != tDAccessory2.rarity)
				{
					return tDAccessory2.rarity.CompareTo(tDAccessory.rarity);
				}
				return (tDAccessory.setId != tDAccessory2.setId) ? tDAccessory2.setId.CompareTo(tDAccessory.setId) : b.itemId.CompareTo(a.itemId);
			});
			if (m_randomRewardList.Count > 0 && m_selectItemId <= 0)
			{
				m_selectItemId = m_randomRewardList.get_Item(0).itemId;
				m_selectItemType = m_randomRewardList.get_Item(0).itemType;
			}
		}
		m_itemsGridView.Count = m_randomRewardList.Count;
	}

	private void RefreshAccessoryListSelected()
	{
		foreach (CellIconBag item in m_itemsGridView.ModuleTable)
		{
			item.SetSelect(item.GetItemId() == m_selectItemId);
		}
	}

	private void OnClickConfirm()
	{
		if (m_onSelectedCallback != null && m_selectItemId > 0)
		{
			m_onSelectedCallback(m_selectItemId, m_selectItemType);
		}
		ClosePage();
	}

	private void OnClickClose()
	{
		ClosePage();
	}

	private void ClosePage()
	{
		UIManager.Close(name);
	}

	public void OnEsc()
	{
		GameAudioManager.PlaySound("Play_SFX_System_UI_General_Deny_L1");
		ClosePage();
	}
}
