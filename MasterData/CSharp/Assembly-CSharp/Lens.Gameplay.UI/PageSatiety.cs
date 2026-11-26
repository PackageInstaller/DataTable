using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.UI;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageSatiety")]
public class PageSatiety : CheckBattleStatePageBase, ICheckable
{
	private const string ACTIVE_BAG_CLOSE_MASK = "bagCloseMaskActive";

	private const string ACTIVE_SELECT_CLOSE_MASK = "selectCloseMaskActive";

	private const string ACTIVE_SELECT_NODE = "selectNodeActive";

	private const string ACTIVE_UPGRADE_BTN = "upgradeBtnActive";

	private const string ACTIVE_MAX_NODE = "maxNodeAcitve";

	private const string ACTIVE_LEVEL_NODE = "levelNodeActive";

	private const string ACTIVE_ARROW = "arrowAcitve";

	private const string TXT_BUILDING_NAME = "buildingNameText";

	private const string TXT_BUILDING_LEVEL = "buildingLevelText";

	private const string ACTIVE_CAN_UPGRADE = "active_canUpgrade";

	private const string ACTIVE_SHOW_DOT = "active_showDot";

	private const string IMG_SATIETY_FILL = "satietyImageFill";

	private const string TXT_CURRENT_SATIETY = "currentSatiety";

	private const string TXT_TOTAL_SATIETY = "totalSatiety";

	private const string POS_NUM_SELECT = "numSelectPos";

	private const string POS_ARROW = "arrowPos";

	private const string ACTIVE_RIGHT_BTN = "active_rightBtn";

	private const string ACTIVE_LEFT_BTN = "active_leftBtn";

	private const string BTN_CLICK_CLOSE = "onClick_closeBtn";

	private const string BTN_CLICK_SELECT_NODE_CLOSE_MASK = "onClick_selectNodeCloseMask";

	private const string BTN_CLICK_RIGHT = "onClick_rightBtn";

	private const string BTN_CLICK_LEFT = "onClick_leftBtn";

	private const string BTN_CLICK_AUTO = "onClick_autoBtn";

	private const string BTN_CLICK_UPGRADE = "onClick_upgrade";

	private const string AREA_BAG = "bagArea";

	private const string AREA_ITEM = "itemArea";

	private GameObjectBinderWrapBool m_activeBagCloseMask;

	private GameObjectBinderWrapBool m_activeSelectCloseMask;

	private GameObjectBinderWrapBool m_activeSelectNode;

	private GameObjectBinderWrapBool m_activeMaxNode;

	private GameObjectBinderWrapBool m_activeUpgradeBtn;

	private GameObjectBinderWrapBool m_activeLevelNode;

	private GameObjectBinderWrapBool m_activeArrow;

	private LTextMeshProUGUIBinderWrap<string> m_txtBuildingName;

	private LTextMeshProUGUIBinderWrap<string> m_txtBuildingLevel;

	private GameObjectBinderWrapBool m_activeCanUpgrade;

	private GameObjectBinderWrapBool m_activeShowDot;

	private LImageBinderWrapFloat m_imgSatietyFill;

	private LTextMeshProUGUIBinderWrap<string> m_txtCurrentSatiety;

	private LTextMeshProUGUIBinderWrap<string> m_txtTotalSatiety;

	private RectTransformBinderWrapVector2 m_posNumSelect;

	private RectTransformBinderWrapVector2 m_posArrow;

	private GameObjectBinderWrapBool m_activeRightBtn;

	private GameObjectBinderWrapBool m_activeLeftBtn;

	private LButtonBinderWrap<UnityAction> m_onClickClose;

	private LButtonBinderWrap<UnityAction> m_onClickSelectNodeCloseMask;

	private LButtonBinderWrap<UnityAction> m_onClickRightBtn;

	private LButtonBinderWrap<UnityAction> m_onClickLeftBtn;

	private LButtonBinderWrap<UnityAction> m_onClickAutoBtn;

	private LButtonBinderWrap<UnityAction> m_onClickCheckBtn;

	private LButtonBinderWrap<UnityAction> m_onClickUpgrade;

	private const string LIST_BAG = "bagList";

	private const string LIST_LEFT_ITEM = "leftItemList";

	private const string LIST_DOT = "dotList";

	private const string CELL_RECT = "arrowRect";

	private const string BOARD_RECT = "board";

	private const string CELL_PET_EAT_FINISH_RECT = "rect_cellPetEatFinish";

	private const string ANIM = "anim";

	private Animation m_anim;

	private RectTransform m_arrowRect;

	private RectTransform m_numSelectRect;

	private RectTransform m_boardRect;

	private RectTransform m_cellPetEatFinishRect;

	private TableComponent<CellIconItemSatiety> m_tableIconItemSatietys;

	private TableComponent<CellSatietyItem> m_tableSatietyItems;

	private TableComponent<CellSatietyDot> m_tableSatietyDots;

	private LTableView m_bagList;

	private LList m_leftItemList;

	private LList m_dotList;

	private UINavigationBinding m_navigationBinding;

	private int m_lastClickedItemId;

	private bool m_lastClickedItemDeleted;

	private bool m_hasSwitchedPage;

	private bool m_isBuildingMax;

	private int m_buildingGuid;

	private int m_selectItemId;

	private int m_selectNum;

	private int m_foodPageIndex;

	private const int m_bagMaxNum = 10;

	private int m_changeItemId;

	private List<CellSatietyBagItemParams> m_bagItemParams;

	private List<CellSatietyItemParams> m_satietyItemParams;

	private List<CellSatietyDotParams> m_dotParams;

	private List<List<CellSatietyItemParams>> m_foods;

	private HomeStore m_homeStore;

	private const string HOME_TABLE_SORT = "HOME_TABLE_SORT";

	private bool m_tableSortReady;

	private HashSet<int> m_priorityFoodIds = new HashSet<int>();

	private Dictionary<int, (int baseItemId, int rarity, int satietyScore, int itemGrade)> m_foodSortData = new Dictionary<int, (int, int, int, int)>();

	private float m_LastSendTime;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeBagCloseMask = new GameObjectBinderWrapBool("bagCloseMaskActive", bind);
		m_activeSelectCloseMask = new GameObjectBinderWrapBool("selectCloseMaskActive", bind);
		m_activeSelectNode = new GameObjectBinderWrapBool("selectNodeActive", bind);
		m_activeUpgradeBtn = new GameObjectBinderWrapBool("upgradeBtnActive", bind);
		m_activeMaxNode = new GameObjectBinderWrapBool("maxNodeAcitve", bind);
		m_activeLevelNode = new GameObjectBinderWrapBool("levelNodeActive", bind);
		m_activeArrow = new GameObjectBinderWrapBool("arrowAcitve", bind);
		m_txtBuildingName = new LTextMeshProUGUIBinderWrap<string>("buildingNameText", bind);
		m_txtBuildingLevel = new LTextMeshProUGUIBinderWrap<string>("buildingLevelText", bind);
		m_activeCanUpgrade = new GameObjectBinderWrapBool("active_canUpgrade", bind);
		m_activeShowDot = new GameObjectBinderWrapBool("active_showDot", bind);
		m_imgSatietyFill = new LImageBinderWrapFloat("satietyImageFill", bind);
		m_txtCurrentSatiety = new LTextMeshProUGUIBinderWrap<string>("currentSatiety", bind);
		m_txtTotalSatiety = new LTextMeshProUGUIBinderWrap<string>("totalSatiety", bind);
		m_posNumSelect = new RectTransformBinderWrapVector2("numSelectPos", bind);
		m_posArrow = new RectTransformBinderWrapVector2("arrowPos", bind);
		m_activeRightBtn = new GameObjectBinderWrapBool("active_rightBtn", bind);
		m_activeLeftBtn = new GameObjectBinderWrapBool("active_leftBtn", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClick_closeBtn", bind);
		m_onClickSelectNodeCloseMask = new LButtonBinderWrap<UnityAction>("onClick_selectNodeCloseMask", bind);
		m_onClickRightBtn = new LButtonBinderWrap<UnityAction>("onClick_rightBtn", bind);
		m_onClickLeftBtn = new LButtonBinderWrap<UnityAction>("onClick_leftBtn", bind);
		m_onClickAutoBtn = new LButtonBinderWrap<UnityAction>("onClick_autoBtn", bind);
		m_onClickUpgrade = new LButtonBinderWrap<UnityAction>("onClick_upgrade", bind);
		m_arrowRect = bind.GetComponent<RectTransform>("arrowRect");
		m_boardRect = bind.GetComponent<RectTransform>("board");
		m_cellPetEatFinishRect = bind.GetComponent<RectTransform>("rect_cellPetEatFinish");
		m_anim = bind.GetComponent<Animation>("anim");
		m_navigationBinding = bind.GetComponent<UINavigationBinding>("UINavigationBinding");
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
	}

	public override void Created()
	{
		m_tableIconItemSatietys = AddComponent<TableComponent<CellIconItemSatiety>>();
		m_tableSatietyItems = AddComponent<TableComponent<CellSatietyItem>>();
		m_tableSatietyDots = AddComponent<TableComponent<CellSatietyDot>>();
		m_bagList = bind.GetComponent<LTableView>("bagList");
		LTableView bagList = m_bagList;
		bagList.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(bagList.cellOnUseDelegate, new CellOnUseDelegate(OnAddCellBagItem));
		LTableView bagList2 = m_bagList;
		bagList2.refreshCellsFinish = (RefreshCellsFinish)Delegate.Combine(bagList2.refreshCellsFinish, new RefreshCellsFinish(OnBagListRefreshFinish));
		m_leftItemList = bind.GetComponent<LList>("leftItemList");
		m_leftItemList.onAddHandler = OnAddCellSatietyItem;
		m_dotList = bind.GetComponent<LList>("dotList");
		m_dotList.onAddHandler = OnAddCellSatietyDot;
		m_onClickClose.Add = OnBtnCloseClick;
		m_onClickSelectNodeCloseMask.Add = OnBtnSelectMaskCloseClick;
		m_onClickRightBtn.Add = OnBtnRightClick;
		m_onClickLeftBtn.Add = OnBtnLeftClick;
		m_onClickAutoBtn.Add = OnBtnAutoClick;
		m_onClickUpgrade.Add = OnBtnUpgradeClick;
	}

	private void OnBtnCloseClick()
	{
		Azur.Gameplay.UI.UIManager.Close(name);
	}

	private void OnBtnSelectMaskCloseClick()
	{
		SetSelectNodeActive(isActive: false);
	}

	private void OnBtnRightClick()
	{
		ChangePageIndex(isRight: true);
		RefreshPageTurning();
		m_hasSwitchedPage = true;
		if (m_navigationBinding != null && UIPageAreaStateMachine.instance.IsCurrentArea(name, "itemArea"))
		{
			m_navigationBinding.SetSelectedIndex(0);
		}
	}

	private void OnBtnLeftClick()
	{
		ChangePageIndex(isRight: false);
		RefreshPageTurning();
		m_hasSwitchedPage = true;
		if (m_navigationBinding != null && UIPageAreaStateMachine.instance.IsCurrentArea(name, "itemArea"))
		{
			m_navigationBinding.SetSelectedIndex(0);
		}
	}

	private void OnGamepadL1(bool isPress)
	{
		LButton lButton = m_onClickLeftBtn.bindData.obj as LButton;
		if (lButton != null)
		{
			lButton.TryPlayAudio(LTriggerAudioType.CLICK);
			lButton.onClick?.Invoke();
		}
	}

	private void OnGamepadR1(bool isPress)
	{
		LButton lButton = m_onClickRightBtn.bindData.obj as LButton;
		if (lButton != null)
		{
			lButton.TryPlayAudio(LTriggerAudioType.CLICK);
			lButton.onClick?.Invoke();
		}
	}

	private void OnSwitchToItemArea(bool isPress)
	{
		if (m_foods != null && m_foods.Count != 0)
		{
			int num = -1;
			if (m_hasSwitchedPage)
			{
				m_hasSwitchedPage = false;
				num = 0;
			}
			UIPageAreaStateMachine.instance.ReplaceArea(name, "itemArea", num, num);
		}
	}

	private void OnBtnAutoClick()
	{
		long cur = 0L;
		long max = 0L;
		m_homeStore.satietyModule.GetBuildingSatiety(m_buildingGuid, ref cur, ref max);
		if (cur >= max)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_home_building_foodenough"));
			return;
		}
		List<Protocal.Cs.CommonItem> list = new List<Protocal.Cs.CommonItem>();
		List<BagManager.BagItemData> bagFoodItemList = m_homeStore.satietyModule.GetBagFoodItemList();
		SortCanteenBagItems(bagFoodItemList);
		foreach (BagManager.BagItemData item in bagFoodItemList)
		{
			long num = max - cur;
			if (num <= 0)
			{
				break;
			}
			TDFood data = TDBaseTable<TDFoodTable, TDFood, int>.GetData(item.itemId);
			if (!(data != null))
			{
				continue;
			}
			int satietyScore = data.satietyScore;
			if (satietyScore <= 0)
			{
				continue;
			}
			int foodBuffAdded = m_homeStore.satietyModule.GetFoodBuffAdded();
			long num2 = 0L;
			if (foodBuffAdded > 0)
			{
				num2 = Math.Max(1, satietyScore * foodBuffAdded / 10000);
			}
			long num3 = satietyScore + num2;
			if (num3 > 0)
			{
				int num4 = Mathf.Min((int)(num / num3), item.itemNum);
				if (num4 > 0)
				{
					Protocal.Cs.CommonItem commonItem = ProtoFactory.Get<Protocal.Cs.CommonItem>();
					commonItem.itemtype = 3u;
					commonItem.itemid = (uint)item.itemId;
					commonItem.itemnum = (uint)num4;
					list.Add(commonItem);
					cur += num3 * num4;
				}
			}
		}
		if (list.Count <= 0)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_petdiningtable_tips_0"));
		}
		else
		{
			SendMessageAddPetFood((uint)m_buildingGuid, 1u, list, isAuto: true);
		}
	}

	private void OnBtnUpgradeClick()
	{
		if (m_isBuildingMax)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_home_manage_13"));
			return;
		}
		LuaUIOptions luaOptions = Azur.Gameplay.UI.UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.table.Set("keepCamera", value: true);
		luaOptions.table.Set("guid", m_buildingGuid);
		Azur.Gameplay.UI.UIManager.Open("pageBuildingUpgrade", luaOptions);
	}

	public new bool Check(UIOptions options)
	{
		return true;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (options is LuaUIOptions { table: not null } luaUIOptions && luaUIOptions.table.ContainsKey("buildingGuid"))
		{
			m_buildingGuid = luaUIOptions.Get<int>("buildingGuid");
		}
		m_activeUpgradeBtn.Value = false;
		m_homeStore = StoreManager.GetStore<HomeStore>();
		m_foodPageIndex = 0;
		m_tableSortReady = false;
		m_bagItemParams = new List<CellSatietyBagItemParams>();
		m_satietyItemParams = new List<CellSatietyItemParams>();
		m_dotParams = new List<CellSatietyDotParams>();
		m_foods = new List<List<CellSatietyItemParams>>();
		EventAdapter<EHomeStoreEvent>.instance.Listen(EHomeStoreEvent.HomeBuildSync, OnEventHomeBuildSync);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.BagChange, onEventRefreshBag);
		LuaTable table = LuaShitManager.GetTable("L_HomeStore");
		if (table != null && table.Get<LuaTable>("event") != null)
		{
			table.DoAction<string, Action<LuaTable>>("listenCallFunc", "refreshPetEatFinishList", onEventPetEatFinish);
		}
		UIPageAreaStateMachine.instance.AddKeyListener(name, "bagArea", EInputKeyType.EGamepadUI_L1, OnGamepadL1);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "bagArea", EInputKeyType.EGamepadUI_R1, OnGamepadR1);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "itemArea", EInputKeyType.EGamepadUI_L1, OnGamepadL1);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "itemArea", EInputKeyType.EGamepadUI_R1, OnGamepadR1);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "bagArea", EInputKeyType.EGamepadUI_DpadUp, OnSwitchToItemArea);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "bagArea", EInputKeyType.EGamepadUI_LStickUp, OnSwitchToItemArea);
	}

	public override void OnClose()
	{
		m_homeStore = null;
		Lens.Gameplay.Modules.BigWorld.UI.UIManager.SetUIRoot(showState: true);
		m_bagList?.ClearCells();
		m_bagList = null;
		EventAdapter<EHomeStoreEvent>.instance.Cancel(EHomeStoreEvent.HomeBuildSync, OnEventHomeBuildSync);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.BagChange, onEventRefreshBag);
		LuaTable table = LuaShitManager.GetTable("L_HomeStore");
		if (table != null)
		{
			table.DoAction<string, Action<LuaTable>>("unListenCallFunc", "refreshPetEatFinishList", onEventPetEatFinish);
		}
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "bagArea", EInputKeyType.EGamepadUI_L1, OnGamepadL1);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "bagArea", EInputKeyType.EGamepadUI_R1, OnGamepadR1);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "itemArea", EInputKeyType.EGamepadUI_L1, OnGamepadL1);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "itemArea", EInputKeyType.EGamepadUI_R1, OnGamepadR1);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "bagArea", EInputKeyType.EGamepadUI_DpadUp, OnSwitchToItemArea);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "bagArea", EInputKeyType.EGamepadUI_LStickUp, OnSwitchToItemArea);
		base.OnClose();
	}

	private void OnEventHomeBuildSync(EHomeStoreEvent id, VarList args)
	{
		RefreshPage();
		HandleGamepadFocus_ItemArea();
	}

	public void onEventRefreshBag(EBagEvent events, VarList varList)
	{
		RefreshBagList();
	}

	private void onEventPetEatFinish(LuaTable eventData)
	{
		if (eventData != null && eventData.ContainsKey("petGuid") && eventData.ContainsKey("foodId"))
		{
			int t = eventData.Get<int>("petGuid");
			int t2 = eventData.Get<int>("foodId");
			LuaShitManager.FlyMsgManager.DoFunc<int, int, string>("showPetEatFinishMsg", t, t2);
		}
	}

	public override void OnOpen()
	{
		Lens.Gameplay.Modules.BigWorld.UI.UIManager.SetUIRoot(showState: false);
		if (m_anim != null)
		{
			m_anim.Play("anim_pagesatiety_loop");
		}
		RefreshPage();
		RefreshBagList();
	}

	private void OnAddCellBagItem(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		if (id >= 0 && id < m_bagItemParams.Count)
		{
			CellSatietyBagItemParams dataContent = m_bagItemParams.get_Item(id);
			CellIconItemSatiety cellIconItemSatiety = m_tableIconItemSatietys.Spawn(cell.gameObject);
			cellIconItemSatiety.SetDataContent(dataContent);
			cellIconItemSatiety.OnClickItemCallback = OnClickBagItem;
		}
	}

	private void OnAddCellSatietyItem(GameObject go, int index, bool _)
	{
		if (index >= 0 && index < m_satietyItemParams.Count)
		{
			CellSatietyItemParams dataContent = m_satietyItemParams.get_Item(index);
			CellSatietyItem cellSatietyItem = m_tableSatietyItems.Spawn(go);
			cellSatietyItem.SetDataContent(dataContent);
			cellSatietyItem.OnClickCallback = OnClickSatietyItem;
			cellSatietyItem.OnRemoveCallback = OnClickRemoveSatietyItem;
		}
	}

	private void OnAddCellSatietyDot(GameObject go, int index, bool _)
	{
		if (index >= 0 && index < m_dotParams.Count)
		{
			CellSatietyDotParams dataContent = m_dotParams.get_Item(index);
			m_tableSatietyDots.Spawn(go).SetDataContent(dataContent);
		}
	}

	private void OnClickBagItem(CellSatietyBagItemParams cellData)
	{
		if (InputManager.IsEnableGamePad)
		{
			m_lastClickedItemId = cellData.itemId;
			m_lastClickedItemDeleted = true;
		}
		int maxFoodCanUseNum = m_homeStore.satietyModule.GetMaxFoodCanUseNum(m_buildingGuid, cellData.itemId);
		if (maxFoodCanUseNum == 0)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_home_building_foodenough"));
			return;
		}
		long cur = 0L;
		long max = 0L;
		m_homeStore.satietyModule.GetBuildingSatiety(m_buildingGuid, ref cur, ref max);
		if (cur >= max)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_home_building_foodenough"));
			return;
		}
		m_selectNum = maxFoodCanUseNum;
		m_selectItemId = cellData.itemId;
		int curBuildMaxNum = GetCurBuildMaxNum(1, m_selectItemId);
		if (curBuildMaxNum < m_selectNum)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_common_lackItem"));
			m_selectNum = ((curBuildMaxNum <= 0) ? 1 : curBuildMaxNum);
			return;
		}
		Protocal.Cs.CommonItem commonItem = ProtoFactory.Get<Protocal.Cs.CommonItem>();
		commonItem.itemtype = 3u;
		commonItem.itemid = (uint)m_selectItemId;
		commonItem.itemnum = (uint)m_selectNum;
		List<Protocal.Cs.CommonItem> list = new List<Protocal.Cs.CommonItem>();
		list.Add(commonItem);
		SendMessageAddPetFood((uint)m_buildingGuid, 1u, list);
		RefreshBagListSelectState();
	}

	private void OnClickSatietyItem(CellSatietyItemParams cellData)
	{
		RemoveFoodAllByItem(cellData);
	}

	private void OnClickRemoveSatietyItem(CellSatietyItemParams cellData)
	{
		RemoveFoodAllByItem(cellData);
	}

	private void ChangePageIndex(bool isRight)
	{
		if (m_foods == null || m_foods.Count == 0)
		{
			return;
		}
		if (isRight)
		{
			if (m_foodPageIndex >= m_foods.Count - 1)
			{
				return;
			}
			m_foodPageIndex++;
		}
		else
		{
			if (m_foodPageIndex <= 0)
			{
				return;
			}
			m_foodPageIndex--;
		}
		SetFoodList();
	}

	private void RefreshBuildingInfo()
	{
		if (m_buildingGuid <= 0)
		{
			return;
		}
		uint num = StoreManager.GetStore<HomeStore>().GetBuildData((uint)m_buildingGuid)?.buildId ?? 0;
		if (num != 0)
		{
			TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)num);
			int groupId = data.groupId;
			if (groupId != 0)
			{
				TDHomeBuildingGroup data2 = TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetData(groupId);
				m_txtBuildingName.Value = data2.name.ToString();
				bool flag = data.nextLevel == 0;
				m_txtBuildingLevel.Value = string.Format("Lv.", data.level);
				m_activeUpgradeBtn.Value = !flag;
				m_activeMaxNode.Value = flag;
				m_activeLevelNode.Value = !flag;
				m_activeCanUpgrade.Value = !flag && WorldAdapter.CanBuildUpgrade(num);
				m_isBuildingMax = flag;
			}
		}
	}

	private void RefreshPage()
	{
		RefreshBuildingInfo();
		RefreshBuildSatiety();
		RefreshFoodListData();
		RefreshPageTurning();
	}

	private void RefreshBagListSelectState()
	{
		foreach (CellIconItemSatiety value in m_tableIconItemSatietys.GetCells().Values)
		{
			bool isSelect = value.GetItemId() == m_selectItemId;
			value.ChangeSelect(isSelect);
		}
	}

	private void SetSelectNodeActive(bool isActive)
	{
		m_activeSelectNode.Value = isActive;
		m_activeSelectCloseMask.Value = isActive;
		m_activeArrow.Value = isActive;
		foreach (CellIconItemSatiety value in m_tableIconItemSatietys.GetCells().Values)
		{
			bool isSelect = isActive && value.GetItemId() == m_selectItemId;
			value.ChangeSelect(isSelect);
		}
	}

	private void RefreshBuildSatiety()
	{
		long cur = 0L;
		long max = 0L;
		m_homeStore.satietyModule.GetBuildingSatiety(m_buildingGuid, ref cur, ref max);
		float num = (float)cur / (float)max;
		string arg;
		if (num <= 0.2f)
		{
			arg = "#ff7e6d";
		}
		else
		{
			arg = ((!(num <= 0.5f)) ? "#96f9ff" : "#ffd65b");
		}
		m_txtCurrentSatiety.Value = $"<color={arg}>{cur.ToString()}</color>";
		m_txtTotalSatiety.Value = $"/{max}";
		m_imgSatietyFill.Value = num;
	}

	private void HandleGamepadFocus_ItemArea()
	{
		if (InputManager.IsEnableGamePad)
		{
			long cur = 0L;
			long max = 0L;
			m_homeStore.satietyModule.GetBuildingSatiety(m_buildingGuid, ref cur, ref max);
			if (cur <= 0 && !UIPageAreaStateMachine.instance.IsCurrentArea(name, "bagArea"))
			{
				UIPageAreaStateMachine.instance.RequireSwitchArea(name, "bagArea", isReplace: true);
			}
			else if (!UIPageAreaStateMachine.instance.IsCurrentArea(name, "bagArea"))
			{
				m_navigationBinding?.SetSelectedIndex(0);
			}
		}
	}

	private void HandleGamepadFocus_BagArea()
	{
		if (InputManager.IsEnableGamePad)
		{
			if (m_lastClickedItemDeleted && UIPageAreaStateMachine.instance.IsCurrentArea(name, "bagArea"))
			{
				m_navigationBinding?.ResetCurrentArea();
			}
			m_lastClickedItemDeleted = false;
			m_lastClickedItemId = 0;
		}
	}

	private void OnBagListRefreshFinish()
	{
		if (m_lastClickedItemId > 0)
		{
			HandleGamepadFocus_BagArea();
		}
	}

	private void RefreshBagList()
	{
		m_bagItemParams.Clear();
		foreach (BagManager.BagItemData bagFoodItem in m_homeStore.satietyModule.GetBagFoodItemList())
		{
			CellSatietyBagItemParams cellSatietyBagItemParams = new CellSatietyBagItemParams();
			int itemId = bagFoodItem.itemId;
			TDFood data = TDBaseTable<TDFoodTable, TDFood, int>.GetData(itemId);
			TDCommonItem data2 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId);
			cellSatietyBagItemParams.itemId = itemId;
			cellSatietyBagItemParams.itemNum = bagFoodItem.itemNum;
			cellSatietyBagItemParams.itemType = 3;
			cellSatietyBagItemParams.itemName = ((data2 != null) ? data2.name.ToString() : "");
			cellSatietyBagItemParams.satietyScore = ((data != null) ? data.satietyScore : 0);
			cellSatietyBagItemParams.isEmpty = false;
			m_bagItemParams.Add(cellSatietyBagItemParams);
			if (m_lastClickedItemId > 0 && itemId == m_lastClickedItemId)
			{
				m_lastClickedItemDeleted = false;
			}
		}
		SortCanteenBagParams(m_bagItemParams);
		int count = m_bagItemParams.Count;
		int num = 10 - count;
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				CellSatietyBagItemParams cellSatietyBagItemParams2 = new CellSatietyBagItemParams();
				cellSatietyBagItemParams2.isEmpty = true;
				m_bagItemParams.Add(cellSatietyBagItemParams2);
			}
		}
		m_bagList.totalCount = m_bagItemParams.Count;
		m_bagList.ReloadData();
	}

	private void RefreshFoodListData()
	{
		m_foods.Clear();
		List<CommonItem> petCanteenFoods = m_homeStore.satietyModule.GetPetCanteenFoods(m_buildingGuid);
		if (petCanteenFoods != null)
		{
			List<CellSatietyItemParams> list = new List<CellSatietyItemParams>();
			foreach (CommonItem item in petCanteenFoods)
			{
				CellSatietyItemParams cellSatietyItemParams = new CellSatietyItemParams();
				cellSatietyItemParams.buildGuid = m_buildingGuid;
				cellSatietyItemParams.itemId = (int)item.itemId;
				cellSatietyItemParams.itemNum = (int)item.itemNum;
				cellSatietyItemParams.itemType = (int)item.itemType;
				list.Add(cellSatietyItemParams);
			}
			SortCanteenPlacedFoods(list);
			m_foods = SplitFoods(list);
			if (m_changeItemId > 0)
			{
				m_foodPageIndex = FindSelectedFoodPage(m_foods, m_changeItemId);
			}
		}
		SetFoodList();
	}

	private int FindSelectedFoodPage(List<List<CellSatietyItemParams>> foods, int selectItemId)
	{
		for (int i = 0; i < foods.Count; i++)
		{
			foreach (CellSatietyItemParams item in foods.get_Item(i))
			{
				if (item.itemId == selectItemId)
				{
					return i;
				}
			}
		}
		return 0;
	}

	private void SetFoodList()
	{
		int num = 6;
		m_satietyItemParams = new List<CellSatietyItemParams>();
		if (m_foodPageIndex < m_foods.Count && m_foods.get_Item(m_foodPageIndex).Count > 0)
		{
			m_satietyItemParams = m_foods.get_Item(m_foodPageIndex);
		}
		m_leftItemList.totalCount = num;
		int num2 = num - m_satietyItemParams.Count;
		if (num2 > 0)
		{
			for (int i = 0; i < num2; i++)
			{
				CellSatietyItemParams cellSatietyItemParams = new CellSatietyItemParams();
				cellSatietyItemParams.isEmpty = true;
				m_satietyItemParams.Add(cellSatietyItemParams);
			}
		}
		m_leftItemList.totalCount = num;
		m_leftItemList.ReloadData();
		RefreshPageTurning();
	}

	private List<List<CellSatietyItemParams>> SplitFoods(List<CellSatietyItemParams> foods)
	{
		int num = 6;
		List<List<CellSatietyItemParams>> list = new List<List<CellSatietyItemParams>>();
		List<CellSatietyItemParams> list2 = new List<CellSatietyItemParams>();
		int num2 = 0;
		foreach (CellSatietyItemParams food in foods)
		{
			list2.Add(food);
			num2++;
			if (num2 == num)
			{
				list.Add(list2);
				list2 = new List<CellSatietyItemParams>();
				num2 = 0;
			}
		}
		if (list2.Count > 0)
		{
			list.Add(list2);
		}
		return list;
	}

	private int GetCurBuildMaxNum(int operateType, int itemId)
	{
		if (itemId <= 0)
		{
			return 0;
		}
		int result = 0;
		switch (operateType)
		{
		case 1:
			result = m_homeStore.satietyModule.GetMaxFoodCanUseNum(m_buildingGuid, itemId);
			break;
		case 0:
			result = m_homeStore.satietyModule.GetMaxFoodCanRemoveNum(m_buildingGuid, itemId);
			break;
		}
		return result;
	}

	private void RemoveFoodAllByItem(CellSatietyItemParams cellData)
	{
		m_selectItemId = cellData.itemId;
		m_selectNum = cellData.itemNum;
		int curBuildMaxNum = GetCurBuildMaxNum(0, m_selectItemId);
		if (curBuildMaxNum < m_selectNum)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_common_lackItem"));
			m_selectNum = ((curBuildMaxNum <= 0) ? 1 : curBuildMaxNum);
			return;
		}
		Protocal.Cs.CommonItem commonItem = ProtoFactory.Get<Protocal.Cs.CommonItem>();
		commonItem.itemtype = 3u;
		commonItem.itemid = (uint)m_selectItemId;
		commonItem.itemnum = (uint)m_selectNum;
		List<Protocal.Cs.CommonItem> list = new List<Protocal.Cs.CommonItem>();
		list.Add(commonItem);
		SendMessageAddPetFood((uint)m_buildingGuid, 0u, list);
	}

	private void SendMessageAddPetFood(uint buildGuid, uint operateType, List<Protocal.Cs.CommonItem> items, bool isAuto = false)
	{
		if ((double)m_LastSendTime + 1.38 > (double)Time.realtimeSinceStartup)
		{
			return;
		}
		m_LastSendTime = Time.realtimeSinceStartup;
		CSAddPetFood cSAddPetFood = ProtoFactory.Get<CSAddPetFood>();
		foreach (Protocal.Cs.CommonItem item in items)
		{
			cSAddPetFood.items.Add(item);
		}
		cSAddPetFood.buildGuid = buildGuid;
		cSAddPetFood.operateType = operateType;
		int itemId = (int)items.get_Item(0).itemid;
		NetManager.SendMessage(CSProtoIDType.CSProtoAddPetFood, cSAddPetFood, (int errorCode, object rspData) =>
		{
			if (errorCode == 0)
			{
				if (isAuto)
				{
					AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_home_building_foodputfinish"));
				}
				_ = operateType;
				m_changeItemId = itemId;
				RefreshPage();
			}
		});
	}

	private void RefreshPageTurning()
	{
		if (m_foods == null || m_foods.Count <= m_foodPageIndex)
		{
			return;
		}
		int count = m_foods.Count;
		if (count >= 2)
		{
			if (m_foodPageIndex <= 0)
			{
				m_activeLeftBtn.Value = false;
				m_activeRightBtn.Value = true;
			}
			else if (m_foodPageIndex >= count - 1)
			{
				m_activeLeftBtn.Value = true;
				m_activeRightBtn.Value = false;
			}
			else
			{
				m_activeLeftBtn.Value = true;
				m_activeRightBtn.Value = true;
			}
			m_activeShowDot.Value = true;
		}
		else
		{
			m_activeLeftBtn.Value = false;
			m_activeRightBtn.Value = false;
			m_activeShowDot.Value = false;
		}
		if (m_dotParams == null)
		{
			m_dotParams = new List<CellSatietyDotParams>();
		}
		else
		{
			m_dotParams.Clear();
		}
		for (int i = 0; i < count; i++)
		{
			CellSatietyDotParams cellSatietyDotParams = new CellSatietyDotParams();
			cellSatietyDotParams.isWhite = m_foodPageIndex == i;
			cellSatietyDotParams.itemIndex = i;
			m_dotParams.Add(cellSatietyDotParams);
		}
		m_dotList.totalCount = m_dotParams.Count;
		m_dotList.ReloadData();
	}

	private void SortCanteenPlacedFoods(List<CellSatietyItemParams> items)
	{
		if (items != null && items.Count > 1)
		{
			EnsureTableSort();
			items.Sort(ComparePlacedFood);
		}
	}

	private int ComparePlacedFood(CellSatietyItemParams a, CellSatietyItemParams b)
	{
		int itemIdA = a?.itemId ?? 0;
		int itemIdB = b?.itemId ?? 0;
		return CompareFoodItemId(itemIdA, itemIdB);
	}

	private void SortCanteenBagParams(List<CellSatietyBagItemParams> items)
	{
		if (items != null && items.Count > 1)
		{
			EnsureTableSort();
			items.Sort(CompareBagParams);
		}
	}

	private int CompareBagParams(CellSatietyBagItemParams a, CellSatietyBagItemParams b)
	{
		int itemIdA = a?.itemId ?? 0;
		int itemIdB = b?.itemId ?? 0;
		return CompareFoodItemId(itemIdA, itemIdB);
	}

	private void SortCanteenBagItems(List<BagManager.BagItemData> items)
	{
		if (items != null && items.Count > 1)
		{
			EnsureTableSort();
			items.Sort(CompareBagItems);
		}
	}

	private int CompareBagItems(BagManager.BagItemData a, BagManager.BagItemData b)
	{
		int itemIdA = a?.itemId ?? 0;
		int itemIdB = b?.itemId ?? 0;
		return CompareFoodItemId(itemIdA, itemIdB);
	}

	private int CompareFoodItemId(int itemIdA, int itemIdB)
	{
		if (itemIdA == itemIdB)
		{
			return 0;
		}
		(int, int, int, int) foodSortData = GetFoodSortData(itemIdA);
		(int, int, int, int) foodSortData2 = GetFoodSortData(itemIdB);
		int num = ((!m_priorityFoodIds.Contains(foodSortData.Item1)) ? 1 : 0);
		int value = ((!m_priorityFoodIds.Contains(foodSortData2.Item1)) ? 1 : 0);
		int num2 = num.CompareTo(value);
		if (num2 != 0)
		{
			return num2;
		}
		num2 = foodSortData.Item2.CompareTo(foodSortData2.Item2);
		if (num2 != 0)
		{
			return num2;
		}
		num2 = foodSortData.Item3.CompareTo(foodSortData2.Item3);
		if (num2 != 0)
		{
			return num2;
		}
		num2 = foodSortData2.Item1.CompareTo(foodSortData.Item1);
		if (num2 != 0)
		{
			return num2;
		}
		num2 = foodSortData.Item4.CompareTo(foodSortData2.Item4);
		if (num2 == 0)
		{
			return itemIdB.CompareTo(itemIdA);
		}
		return num2;
	}

	private (int baseItemId, int rarity, int satietyScore, int itemGrade) GetFoodSortData(int itemId)
	{
		if (m_foodSortData.TryGetValue(itemId, out (int, int, int, int) value))
		{
			return value;
		}
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId, showErrorTips: false);
		TDFood data2 = TDBaseTable<TDFoodTable, TDFood, int>.GetData(itemId, showErrorTips: false);
		value = (itemId, (data != null) ? data.rarity : int.MaxValue, (data2 != null) ? data2.satietyScore : int.MaxValue, (data != null) ? data.itemGrade : 0);
		m_foodSortData.Add(itemId, value);
		return value;
	}

	private void EnsureTableSort()
	{
		if (m_tableSortReady)
		{
			return;
		}
		m_priorityFoodIds.Clear();
		m_foodSortData.Clear();
		TDGame data = TDGameTable.GetData("HOME_TABLE_SORT");
		if (data.rowOffset != 0)
		{
			IReadOnlyList<int> listVal = data.listVal;
			if (listVal != null)
			{
				for (int i = 0; i < listVal.Count; i++)
				{
					if (listVal.get_Item(i) > 0)
					{
						m_priorityFoodIds.Add(listVal.get_Item(i));
					}
				}
			}
		}
		foreach (KeyValuePair<int, TDProductsMultiQuality> item in TDBaseTable<TDProductsMultiQualityTable, TDProductsMultiQuality, int>.GetInstance())
		{
			int productIdByGrade = TDProductsMultiQualityTable.GetProductIdByGrade(item.Key, 1);
			if (productIdByGrade <= 0)
			{
				continue;
			}
			int commonItemIdByProductId = TDProductsMultiQualityTable.GetCommonItemIdByProductId(productIdByGrade);
			if (commonItemIdByProductId <= 0)
			{
				continue;
			}
			TDCommonItem data2 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(commonItemIdByProductId, showErrorTips: false);
			TDFood data3 = TDBaseTable<TDFoodTable, TDFood, int>.GetData(commonItemIdByProductId, showErrorTips: false);
			if (data2 == null || data3 == null)
			{
				continue;
			}
			List<int> allProductIds = TDProductsMultiQualityTable.GetAllProductIds(item.Key);
			if (allProductIds == null)
			{
				continue;
			}
			int rarity = data2.rarity;
			int satietyScore = data3.satietyScore;
			for (int j = 0; j < allProductIds.Count; j++)
			{
				int commonItemIdByProductId2 = TDProductsMultiQualityTable.GetCommonItemIdByProductId(allProductIds.get_Item(j));
				if (commonItemIdByProductId2 <= 0)
				{
					continue;
				}
				TDCommonItem data4 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(commonItemIdByProductId2, showErrorTips: false);
				if (!(data4 == null))
				{
					m_foodSortData.set_Item(commonItemIdByProductId2, (commonItemIdByProductId, rarity, satietyScore, data4.itemGrade));
					if (m_priorityFoodIds.Contains(commonItemIdByProductId2))
					{
						m_priorityFoodIds.Add(commonItemIdByProductId);
					}
				}
			}
		}
		m_tableSortReady = true;
	}
}
