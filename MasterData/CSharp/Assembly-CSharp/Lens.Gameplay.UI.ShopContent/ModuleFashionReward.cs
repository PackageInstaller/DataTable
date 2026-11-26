using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.ShopContent;

public class ModuleFashionReward : UIModule
{
	private const string ACTIVE_OUTFIT_PANEL = "active_outfitPanel";

	private const string ACTIVE_BATTLE_PANEL = "active_battlePanel";

	private const string ACTIVE_ACTION_PANEL = "active_actionPanel";

	private const string ACTIVE_EXTRA_PANEL = "active_extraPanel";

	private const string ACTIVE_ITEM_PANEL = "active_itemPanel";

	private const string ACTIVE_VEHICLE_PANEL = "active_vehiclePanel";

	private const string ACTIVE_VEHICLE_PANEL_ITEM = "active_vehiclePanelItem";

	private const string TXT_OUTFIT_DESC = "txt_outfitDesc";

	private const string TXT_EXTRA_DESC = "txt_extraDesc";

	private const string LIST_BATTLE_ITEM = "list_battleItem";

	private const string LIST_POS = "list_pos";

	private const string IMG_ACTION = "img_action";

	private const string TXT_TITLE = "txt_title";

	protected const string TXT_OUTFIT_TITLE = "txt_outfitTitle";

	protected const string TXT_BATTLE_TITLE = "txt_battleTitle";

	private const string TXT_VEHICLE_Content = "txt_vehivleContent";

	private GameObjectBinderWrapBool m_activeOutfitPanel;

	private GameObjectBinderWrapBool m_activeBattlePanel;

	private GameObjectBinderWrapBool m_activeActionPanel;

	private GameObjectBinderWrapBool m_activeExtraPanel;

	private GameObjectBinderWrapBool m_activeItemPanel;

	private GameObjectBinderWrapBool m_activeVehiclePanel;

	private GameObjectBinderWrapBool m_activeVehiclePanelItem;

	private LTextMeshProUGUIBinderWrap<string> m_txtOutfitDesc;

	private LTextMeshProUGUIBinderWrap<string> m_txtExtraDesc;

	private LTableViewBinderWrapTable m_listBattleItem;

	private LScrollViewBinderWrapFloat m_listPos;

	private LImageBinderWrap<string> m_imgAction;

	private LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	private LTextMeshProUGUIBinderWrap<string> m_txtOutfitTitle;

	private LTextMeshProUGUIBinderWrap<string> m_txtBattleTitle;

	private LTextMeshProUGUIBinderWrap<string> m_txtVehicleContent;

	private UnityAction<GameObject, int, bool, CellFashionBattleItem> m_list_battleItem_CellFashionBattleItem_action;

	private TableComponent<CellFashionBattleItem> m_list_battleItemCellFashionBattleItemTable;

	private const string REWARDS_SCROLL = "rewardsScroll";

	private const string VEHICLE_REWARDS_SCROLL = "vehicleRewardsScroll";

	private LGridView m_rewardsScroll;

	private LGridView m_vehicleRewardsScroll;

	private int m_goodsId = -1;

	private int m_heroSkinId;

	private int m_vehicleId;

	private List<RewardData> m_extraRewards = new List<RewardData>();

	private TDHeroClothing m_skinCfg;

	private TDMallPayGoods m_goodsCfg;

	public TableComponent<CellIconBag> m_cellIconBag;

	private void AddlistBattleItemAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "cellFashionBattleItem")
		{
			CellFashionBattleItem arg = m_list_battleItemCellFashionBattleItemTable.Spawn(go);
			m_list_battleItem_CellFashionBattleItem_action?.Invoke(go, index, isAn, arg);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_rewardsScroll = bind.GetComponent<LGridView>("rewardsScroll");
		m_vehicleRewardsScroll = bind.GetComponent<LGridView>("vehicleRewardsScroll");
		m_activeOutfitPanel = new GameObjectBinderWrapBool("active_outfitPanel", bind);
		m_activeBattlePanel = new GameObjectBinderWrapBool("active_battlePanel", bind);
		m_activeActionPanel = new GameObjectBinderWrapBool("active_actionPanel", bind);
		m_activeExtraPanel = new GameObjectBinderWrapBool("active_extraPanel", bind);
		m_activeItemPanel = new GameObjectBinderWrapBool("active_itemPanel", bind);
		m_activeVehiclePanel = new GameObjectBinderWrapBool("active_vehiclePanel", bind);
		m_activeVehiclePanelItem = new GameObjectBinderWrapBool("active_vehiclePanelItem", bind);
		m_txtOutfitDesc = new LTextMeshProUGUIBinderWrap<string>("txt_outfitDesc", bind);
		m_imgAction = new LImageBinderWrap<string>("img_action", bind);
		m_txtExtraDesc = new LTextMeshProUGUIBinderWrap<string>("txt_extraDesc", bind);
		m_listBattleItem = new LTableViewBinderWrapTable("list_battleItem", bind);
		m_listPos = new LScrollViewBinderWrapFloat("list_pos", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_txtOutfitTitle = new LTextMeshProUGUIBinderWrap<string>("txt_outfitTitle", bind);
		m_txtBattleTitle = new LTextMeshProUGUIBinderWrap<string>("txt_battleTitle", bind);
		m_txtVehicleContent = new LTextMeshProUGUIBinderWrap<string>("txt_vehivleContent", bind);
		m_listBattleItem.SetOnAddAction(AddlistBattleItemAction);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listBattleItem.Dispose();
		LGridView rewardsScroll = m_rewardsScroll;
		rewardsScroll.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(rewardsScroll.cellOnUseDelegate, new CellOnUseDelegate(OnAddRewardCell));
		LGridView vehicleRewardsScroll = m_vehicleRewardsScroll;
		vehicleRewardsScroll.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(vehicleRewardsScroll.cellOnUseDelegate, new CellOnUseDelegate(OnAddRewardCell));
	}

	public override void Created()
	{
		m_cellIconBag = AddComponent<TableComponent<CellIconBag>>();
		m_list_battleItemCellFashionBattleItemTable = AddComponent<TableComponent<CellFashionBattleItem>>();
		m_list_battleItem_CellFashionBattleItem_action = (UnityAction<GameObject, int, bool, CellFashionBattleItem>)Delegate.Combine(m_list_battleItem_CellFashionBattleItem_action, new UnityAction<GameObject, int, bool, CellFashionBattleItem>(OnTabCellSpawn));
		LGridView rewardsScroll = m_rewardsScroll;
		rewardsScroll.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(rewardsScroll.cellOnUseDelegate, new CellOnUseDelegate(OnAddRewardCell));
		LGridView vehicleRewardsScroll = m_vehicleRewardsScroll;
		vehicleRewardsScroll.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(vehicleRewardsScroll.cellOnUseDelegate, new CellOnUseDelegate(OnAddRewardCell));
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_txtOutfitTitle.Value = TDWordsTable.Get("pagecommonTipLarge_1");
		m_txtBattleTitle.Value = TDWordsTable.Get("pagecommonTipLarge_2");
	}

	private void OnTabCellSpawn(GameObject go, int index, bool isAnim, CellFashionBattleItem tab)
	{
		tab.SetData(m_skinCfg.shopGradeIcon.get_Item(index).get_Item(0), m_skinCfg.shopGradeTitle.get_Item(index).value);
		m_listBattleItem.Value.SetTableComponent(bAdd: true, index, tab);
	}

	public void SetData(int goodsId)
	{
		m_goodsId = goodsId;
		m_goodsCfg = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(m_goodsId);
		foreach (RewardData rewardData in RewardUtil.GetRewardDataList(m_goodsCfg.item))
		{
			if (rewardData.itemType == 39)
			{
				m_heroSkinId = rewardData.itemId;
			}
			else if (rewardData.itemType == 41)
			{
				m_vehicleId = rewardData.itemId;
			}
		}
		if (m_heroSkinId != 0)
		{
			m_skinCfg = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(m_heroSkinId);
			InitInfo();
		}
		else if (m_vehicleId != 0)
		{
			InitVehicleInfo();
		}
	}

	public void InitInfo()
	{
		InitDesc();
		InitRewardData();
		m_listPos.Value = 1f;
	}

	public void InitVehicleInfo()
	{
		m_activeOutfitPanel.Value = false;
		m_activeBattlePanel.Value = false;
		m_activeActionPanel.Value = false;
		m_activeExtraPanel.Value = false;
		m_activeItemPanel.Value = false;
		m_activeVehiclePanel.Value = true;
		m_activeVehiclePanelItem.Value = false;
		string value = TDBaseTable<TDVehicleTable, TDVehicle, int>.GetData(m_vehicleId).vehicleshoptag.value;
		value = value.Replace("|", "<color=#3A3C4233>|</color>") ?? "";
		m_txtVehicleContent.Value = value;
		InitRewardData();
		m_listPos.Value = 1f;
	}

	public void InitItemCellData()
	{
		m_activeBattlePanel.Value = false;
		if (m_skinCfg.shopGradeTitle != null && m_skinCfg.shopGradeTitle.Count > 0 && !CheckLangStringEmpty(m_skinCfg.shopGradeTitle.get_Item(0)))
		{
			m_activeBattlePanel.Value = true;
			m_listBattleItem.Count = m_skinCfg.shopGradeTitle.Count;
		}
	}

	public void InitDesc()
	{
		m_activeVehiclePanel.Value = false;
		m_activeOutfitPanel.Value = !CheckLangStringEmpty(m_skinCfg.shopGradeDesc);
		m_txtOutfitDesc.Value = m_skinCfg.shopGradeDesc?.value;
		InitItemCellData();
		m_activeActionPanel.Value = m_skinCfg.shopGradeScenebgPic != null && m_skinCfg.shopGradeScenebgPic.Length != 0;
		ref LImageBinderWrap<string> imgAction = ref m_imgAction;
		object value;
		if (!m_activeActionPanel.Value)
		{
			value = "";
		}
		else
		{
			string[] shopGradeScenebgPic = m_skinCfg.shopGradeScenebgPic;
			value = ((shopGradeScenebgPic != null) ? shopGradeScenebgPic[0] : null);
		}
		imgAction.Value = (string)value;
		if (m_skinCfg.shopGradeotherDesc != null && m_skinCfg.shopGradeotherDesc.Count > 0 && !CheckLangStringEmpty(m_skinCfg.shopGradeotherDesc.get_Item(0)))
		{
			bind.SetLangString("txt_title", m_skinCfg.shopGradeotherDesc.get_Item(0));
		}
		m_activeExtraPanel.Value = m_skinCfg.shopGradeotherDesc != null && m_skinCfg.shopGradeotherDesc.Count > 0 && !CheckLangStringEmpty(m_skinCfg.shopGradeotherDesc.get_Item(0));
		if (m_skinCfg.shopGradeotherDesc != null)
		{
			string text = "";
			for (int i = 0; i < m_skinCfg.shopGradeotherDesc.Count; i++)
			{
				text = text + m_skinCfg.shopGradeotherDesc.get_Item(i).value + "\n";
			}
			m_txtExtraDesc.Value = text;
		}
	}

	public bool CheckLangStringEmpty(LangString desc)
	{
		if (!(desc.langKey.ToString() == desc.value))
		{
			return desc.value == "";
		}
		return true;
	}

	public void InitRewardData()
	{
		m_rewardsScroll.totalCount = 0;
		List<RewardData> rewardDataList = RewardUtil.GetRewardDataList(m_goodsCfg.item);
		if (rewardDataList.Count <= 1)
		{
			return;
		}
		foreach (RewardData item in rewardDataList)
		{
			if (item.itemType != 39 && item.itemType != 41)
			{
				m_extraRewards.Add(item);
			}
		}
		if (m_activeVehiclePanel.Value)
		{
			m_activeVehiclePanelItem.Value = m_extraRewards.Count > 0;
			m_vehicleRewardsScroll.totalCount = m_extraRewards.Count;
			m_vehicleRewardsScroll.ReloadData();
		}
		else
		{
			m_rewardsScroll.totalCount = m_extraRewards.Count;
			m_rewardsScroll.ReloadData();
		}
	}

	public void OnAddRewardCell(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		CellIconBag cellIconBag = m_cellIconBag.Spawn(cell.gameObject, id);
		RewardData rewardData = m_extraRewards.get_Item(id);
		cellIconBag.SetGeneralContent(rewardData.itemType, rewardData.itemId, rewardData.itemNum);
		if (m_activeVehiclePanel.Value)
		{
			m_vehicleRewardsScroll.SetTableComponent(bAdd: true, id, cellIconBag);
		}
		else
		{
			m_rewardsScroll.SetTableComponent(bAdd: true, id, cellIconBag);
		}
	}
}
