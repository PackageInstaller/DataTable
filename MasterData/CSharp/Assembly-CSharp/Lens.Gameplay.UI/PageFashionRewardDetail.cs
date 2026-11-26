using System;
using System.Collections.Generic;
using System.Text;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageFashionRewardDetail")]
public class PageFashionRewardDetail : Page
{
	protected const string ON_CLICK_CLOSE = "onClick_Close";

	protected const string ON_CLICK_BG_CLOSE = "onClick_BgClose";

	protected const string ACTIVE_OUTFIT_PANEL = "active_outfitPanel";

	protected const string ACTIVE_BATTLE_PANEL = "active_battlePanel";

	protected const string ACTIVE_ACTION_PANEL = "active_actionPanel";

	protected const string ACTIVE_EXTRA_PANEL = "active_extraPanel";

	protected const string ACTIVE_ITEM_PANEL = "active_itemPanel";

	protected const string TXT_OUTFIT_DESC = "txt_outfitDesc";

	protected const string IMG_ACTION = "img_action";

	protected const string TXT_EXTRA_DESC = "txt_extraDesc";

	protected const string LIST_BATTLE_ITEM = "list_battleItem";

	protected const string LIST_POS = "list_pos";

	protected const string CELL_FASHION_BATTLE_LARGE_ITEM = "cellFashionBattleLargeItem";

	protected const string TXT_OUTFIT_LEVEL = "txt_outfitLevel";

	protected const string TXT_EXTRA_LEVEL = "txt_extraLevel";

	protected const string TXT_BATTLE_LEVEL = "txt_battleLevel";

	protected const string TXT_OUTFIT_TITLE = "txt_outfitTitle";

	protected const string TXT_BATTLE_TITLE = "txt_battleTitle";

	protected LButtonBinderWrap<UnityAction> m_onClickClose;

	protected LButtonBinderWrap<UnityAction> m_onClickBgClose;

	protected GameObjectBinderWrapBool m_activeOutfitPanel;

	protected GameObjectBinderWrapBool m_activeBattlePanel;

	protected GameObjectBinderWrapBool m_activeActionPanel;

	protected GameObjectBinderWrapBool m_activeExtraPanel;

	protected GameObjectBinderWrapBool m_activeItemPanel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtOutfitDesc;

	protected LImageBinderWrap<string> m_imgAction;

	protected LTextMeshProUGUIBinderWrap<string> m_txtExtraDesc;

	protected LTableViewBinderWrapTable m_listBattleItem;

	protected LScrollViewBinderWrapFloat m_listPos;

	protected UIBindingBinderWrap<CellFashionBattleItem> m_cellFashionBattleLargeItem;

	private LTextMeshProUGUIBinderWrap<string> m_txtOutfitLevel;

	private LTextMeshProUGUIBinderWrap<string> m_txtExtraLevel;

	private LTextMeshProUGUIBinderWrap<string> m_txtBattleLevel;

	private LTextMeshProUGUIBinderWrap<string> m_txtOutfitTitle;

	private LTextMeshProUGUIBinderWrap<string> m_txtBattleTitle;

	private UnityAction<GameObject, int, bool, CellFashionBattleItem> m_list_battleItem_CellFashionBattleItem_action;

	private TableComponent<CellFashionBattleItem> m_list_battleItemCellFashionBattleItemTable;

	protected const string REWARDS_SCROLL = "rewardsScroll";

	protected LGridView m_rewardsScroll;

	private int m_goodsId = -1;

	private int m_heroSkinId;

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
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClick_Close", bind);
		m_onClickBgClose = new LButtonBinderWrap<UnityAction>("onClick_BgClose", bind);
		m_activeOutfitPanel = new GameObjectBinderWrapBool("active_outfitPanel", bind);
		m_activeBattlePanel = new GameObjectBinderWrapBool("active_battlePanel", bind);
		m_activeActionPanel = new GameObjectBinderWrapBool("active_actionPanel", bind);
		m_activeExtraPanel = new GameObjectBinderWrapBool("active_extraPanel", bind);
		m_activeItemPanel = new GameObjectBinderWrapBool("active_itemPanel", bind);
		m_txtOutfitDesc = new LTextMeshProUGUIBinderWrap<string>("txt_outfitDesc", bind);
		m_imgAction = new LImageBinderWrap<string>("img_action", bind);
		m_txtExtraDesc = new LTextMeshProUGUIBinderWrap<string>("txt_extraDesc", bind);
		m_listBattleItem = new LTableViewBinderWrapTable("list_battleItem", bind);
		m_listPos = new LScrollViewBinderWrapFloat("list_pos", bind);
		m_cellFashionBattleLargeItem = new UIBindingBinderWrap<CellFashionBattleItem>("cellFashionBattleLargeItem", bind, this);
		m_txtOutfitLevel = new LTextMeshProUGUIBinderWrap<string>("txt_outfitLevel", bind);
		m_txtExtraLevel = new LTextMeshProUGUIBinderWrap<string>("txt_extraLevel", bind);
		m_txtBattleLevel = new LTextMeshProUGUIBinderWrap<string>("txt_battleLevel", bind);
		m_txtOutfitTitle = new LTextMeshProUGUIBinderWrap<string>("txt_outfitTitle", bind);
		m_txtBattleTitle = new LTextMeshProUGUIBinderWrap<string>("txt_battleTitle", bind);
		m_list_battleItemCellFashionBattleItemTable = AddComponent<TableComponent<CellFashionBattleItem>>();
		m_listBattleItem.SetOnAddAction(AddlistBattleItemAction);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listBattleItem.Dispose();
		m_cellFashionBattleLargeItem.Dispose();
	}

	public override void Created()
	{
		m_cellIconBag = AddComponent<TableComponent<CellIconBag>>();
		m_list_battleItem_CellFashionBattleItem_action = (UnityAction<GameObject, int, bool, CellFashionBattleItem>)Delegate.Combine(m_list_battleItem_CellFashionBattleItem_action, new UnityAction<GameObject, int, bool, CellFashionBattleItem>(OnTabCellSpawn));
		LGridView rewardsScroll = m_rewardsScroll;
		rewardsScroll.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(rewardsScroll.cellOnUseDelegate, new CellOnUseDelegate(OnAddRewardCell));
		m_onClickClose.Add = OnClickClose;
		m_onClickBgClose.Add = OnClickClose;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (options is CommonUIOptions<int> commonUIOptions)
		{
			m_goodsId = commonUIOptions.value;
		}
		m_goodsCfg = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(m_goodsId);
		foreach (RewardData rewardData in RewardUtil.GetRewardDataList(m_goodsCfg.item))
		{
			if (rewardData.itemType == 39)
			{
				m_heroSkinId = rewardData.itemId;
			}
		}
		if (m_heroSkinId != 0)
		{
			m_skinCfg = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(m_heroSkinId);
			InitInfo();
		}
	}

	public void InitInfo()
	{
		InitDesc();
		InitRewardData();
		InitBigCell();
		CalculateRomanNum();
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

	private void OnTabCellSpawn(GameObject go, int index, bool isAnim, CellFashionBattleItem tab)
	{
		tab.SetData(m_skinCfg.shopGradeIcon.get_Item(index).get_Item(0), m_skinCfg.shopGradeTitle.get_Item(index).value);
		m_listBattleItem.Value.SetTableComponent(bAdd: true, index, tab);
	}

	public void InitRewardData()
	{
		List<RewardData> rewardDataList = RewardUtil.GetRewardDataList(m_goodsCfg.item);
		if (rewardDataList.Count <= 1)
		{
			return;
		}
		foreach (RewardData item in rewardDataList)
		{
			if (item.itemType != 39)
			{
				m_extraRewards.Add(item);
			}
		}
		m_rewardsScroll.totalCount = m_extraRewards.Count;
		m_rewardsScroll.ReloadData();
	}

	public void InitBigCell()
	{
		if (m_skinCfg.shopGradeScenebgPic != null && m_skinCfg.shopGradeScenebgPic.Length != 0)
		{
			m_cellFashionBattleLargeItem.Value.SetData(m_skinCfg.shopGradeScenebgPic[0]);
		}
	}

	public void OnAddRewardCell(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		CellIconBag cellIconBag = m_cellIconBag.Spawn(cell.gameObject, id);
		RewardData rewardData = m_extraRewards.get_Item(id);
		cellIconBag.SetGeneralContent(rewardData.itemType, rewardData.itemId, rewardData.itemNum);
	}

	public void InitDesc()
	{
		m_txtOutfitTitle.Value = TDWordsTable.Get("pagecommonTipLarge_1");
		m_txtBattleTitle.Value = TDWordsTable.Get("pagecommonTipLarge_2");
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
		m_activeExtraPanel.Value = m_skinCfg.shopGradeotherDesc != null && m_skinCfg.shopGradeotherDesc.Count > 0 && !CheckLangStringEmpty(m_skinCfg.shopGradeotherDesc.get_Item(0));
		if (m_skinCfg.shopGradeotherDesc != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < m_skinCfg.shopGradeotherDesc.Count; i++)
			{
				stringBuilder.Append(m_skinCfg.shopGradeotherDesc.get_Item(i).value);
				stringBuilder.Append("\n");
			}
			m_txtExtraDesc.Value = stringBuilder.ToString();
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

	public void CalculateRomanNum()
	{
		int num = 0;
		if (m_activeOutfitPanel.Value)
		{
			num++;
			m_txtOutfitLevel.Value = DataConst.Number2Roma.get_Item(num);
		}
		if (m_activeExtraPanel.Value)
		{
			num++;
			m_txtExtraLevel.Value = DataConst.Number2Roma.get_Item(num);
		}
		if (m_activeBattlePanel.Value)
		{
			num++;
			m_txtBattleLevel.Value = DataConst.Number2Roma.get_Item(num);
		}
	}

	public void OnClickClose()
	{
		UIManager.Close(name);
	}
}
