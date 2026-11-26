using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Shop;
using Lens.Gameplay.UI.ShopContent;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[CSPage("pageHomeFurnitureShop")]
public class PageHomeFurnitureShop : Page, ICheckable, ITopBarRefreshable, IModuleEventSystem<EEvent, int>, IUISystem
{
	protected const string LIST_HERO_HEADS = "listHeroHeads";

	protected const string MODULE_DOT = "module_dot";

	protected const string PRICE_PANEL = "pricePanel";

	protected const string CELL_DORM = "cell_dorm";

	protected const string CELL_CLOTH = "cell_cloth";

	protected const string CELL_HEAD = "cell_head";

	protected const string CELL_HEAD_FRAME = "cell_head_frame";

	protected const string ACTIVE_TIPS = "active_tips";

	protected const string MODULE_PAGE_DETAIL = "modulePageDetail";

	protected const string TXT_HERO_NAME = "txt_hero_name";

	protected const string TXT_GOODS_NAME = "txt_goods_name";

	protected LTableViewBinderWrapTable m_listHeroHeads;

	protected UIBindingBinderWrap<ModuleFurnitureShopPageDot> m_moduleDot;

	protected UIBindingBinderWrap<CellDoublePriceBuy> m_pricePanel;

	protected UIBindingBinderWrap<CellShopRecommendFurniture> m_cellDorm;

	protected UIBindingBinderWrap<CellShopRecommendFurniture> m_cellCloth;

	protected UIBindingBinderWrap<CellShopRecommendFurniture> m_cellHead;

	protected UIBindingBinderWrap<CellShopRecommendFurniture> m_cellHeadFrame;

	protected GameObjectBinderWrapBool m_activeTips;

	protected UIBindingBinderWrap<CellFurnitureShopPageItemDetail> m_modulePageDetail;

	protected LTextMeshProUGUIBinderWrap<string> m_txtHeroName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtGoodsName;

	private UnityAction<GameObject, int, bool, CellFurnitureHead> m_listHeroHeads_CellFurnitureHead_action;

	private TableComponent<CellFurnitureHead> m_listHeroHeadsCellFurnitureHeadTable;

	protected const string DRAG_BTN = "drag_btn";

	protected const string ANIM = "anim";

	protected const string STATUS_CTRL = "statusCtrl";

	protected LDragButton m_dragBtn;

	protected Animation m_anim;

	protected LStatusCtrl m_statusCtrl;

	private const string TOP_BAR_CLOSE_ONLY_OPTION = "topBarCloseOnly";

	private const string HERO_NAVIGATION_RETRY_TIMER = "HeroNavigationSelection";

	private bool m_topBarCloseOnly;

	private TimerComponent m_timer;

	private List<CellFurnitureHeadParams> m_headParamsList;

	private List<TDMallShopHostel> m_shopPageList = new List<TDMallShopHostel>();

	private Dictionary<int, int> m_heroToGoodsDict = new Dictionary<int, int>();

	private int m_selectHeroId;

	private int m_shopId;

	private int m_goodsId;

	private int m_pageCount;

	private int m_currentPageIndex;

	private bool m_isDraging;

	private float normalizedSpeed = 0.5f;

	private int m_activateDormItemId;

	private Vector2 m_lastDragPos;

	private UINavigationBinding.NavigationArea m_heroNavigationArea;

	private UINavigationBinding.NavigationBindingConfig m_heroNavigationConfig;

	private int m_heroNavigationBindingIndex = -1;

	private bool m_pendingHeroNavigationSelection;

	protected readonly Dictionary<int, (string audioKey, string titleIcon, string hexColor, int stateCtrl)> DormConfigs = new Dictionary<int, (string, string, string, int)>
	{
		[107002] = ("Play_SFX_System_UI_DormShop_Menu_Open_107002", "shophostel_dec_title_03", "#556458", 0),
		[101010] = ("Play_SFX_System_UI_DormShop_Menu_Open_101010", "shophostel_dec_title_03_pink", "#B67D8F", 1),
		[104001] = ("Play_SFX_System_UI_DormShop_Menu_Open_101010", "shophostel_dec_title_03_pink", "#B67D8F", 2)
	};

	private ShopStore m_shopStore => StoreManager.GetStore<ShopStore>();

	private void AddlistHeroHeadsAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "cellHeroFurnitureHead")
		{
			CellFurnitureHead arg = m_listHeroHeadsCellFurnitureHeadTable.Spawn(go, index);
			m_listHeroHeads_CellFurnitureHead_action?.Invoke(go, index, isAn, arg);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_dragBtn = bind.GetComponent<LDragButton>("drag_btn");
		m_anim = bind.GetComponent<Animation>("anim");
		m_statusCtrl = bind.GetComponent<LStatusCtrl>("statusCtrl");
		m_listHeroHeads = new LTableViewBinderWrapTable("listHeroHeads", bind);
		m_moduleDot = new UIBindingBinderWrap<ModuleFurnitureShopPageDot>("module_dot", bind, this);
		m_pricePanel = new UIBindingBinderWrap<CellDoublePriceBuy>("pricePanel", bind, this);
		m_cellDorm = new UIBindingBinderWrap<CellShopRecommendFurniture>("cell_dorm", bind, this);
		m_cellCloth = new UIBindingBinderWrap<CellShopRecommendFurniture>("cell_cloth", bind, this);
		m_cellHead = new UIBindingBinderWrap<CellShopRecommendFurniture>("cell_head", bind, this);
		m_cellHeadFrame = new UIBindingBinderWrap<CellShopRecommendFurniture>("cell_head_frame", bind, this);
		m_activeTips = new GameObjectBinderWrapBool("active_tips", bind);
		m_modulePageDetail = new UIBindingBinderWrap<CellFurnitureShopPageItemDetail>("modulePageDetail", bind, this);
		m_txtHeroName = new LTextMeshProUGUIBinderWrap<string>("txt_hero_name", bind);
		m_txtGoodsName = new LTextMeshProUGUIBinderWrap<string>("txt_goods_name", bind);
		m_listHeroHeadsCellFurnitureHeadTable = AddComponent<TableComponent<CellFurnitureHead>>();
		m_listHeroHeads.SetOnAddAction(AddlistHeroHeadsAction);
	}

	public override void UnBindComponent()
	{
		UnregisterHeroNavigationEvents();
		m_heroNavigationArea = null;
		m_heroNavigationConfig = null;
		base.UnBindComponent();
		m_moduleDot.Dispose();
		m_pricePanel.Dispose();
		m_cellDorm.Dispose();
		m_cellCloth.Dispose();
		m_cellHead.Dispose();
		m_cellHeadFrame.Dispose();
		m_modulePageDetail.Dispose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_topBarCloseOnly = false;
		int jumpGoodsId = 0;
		if (options is LuaUIOptions { table: not null } luaUIOptions)
		{
			if (luaUIOptions.table.ContainsKey("shopID"))
			{
				m_shopId = luaUIOptions.Get<int>("shopID");
			}
			if (luaUIOptions.table.ContainsKey("goodsId"))
			{
				jumpGoodsId = luaUIOptions.Get<int>("goodsId");
			}
			if (luaUIOptions.table.ContainsKey("topBarCloseOnly"))
			{
				m_topBarCloseOnly = luaUIOptions.Get<bool>("topBarCloseOnly");
			}
		}
		m_shopStore.EnterDormShopIdStaticPoint(m_shopId);
		InitShopData(jumpGoodsId);
		UpdateListPageData();
		ShowPageContent(0);
		OnRegisterEvents();
		ReStartAutoShowPageToIndex();
		PlayDormShopEntryAudio();
		m_shopStore.SetSpecialShop(isEnter: true);
	}

	public bool Check(UIOptions options)
	{
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(4411))
		{
			return false;
		}
		if (options is LuaUIOptions { table: not null } luaUIOptions && luaUIOptions.table.ContainsKey("shopID"))
		{
			int shopId = luaUIOptions.Get<int>("shopID");
			Dictionary<int, int> dormHeroGoods = m_shopStore.GetDormHeroGoods(shopId);
			if (ShopStore.IsShopCanEnter(shopId) && dormHeroGoods.Count > 0)
			{
				return true;
			}
		}
		return false;
	}

	private void InitShopData(int jumpGoodsId = 0)
	{
		m_heroToGoodsDict = m_shopStore.GetDormHeroGoods(m_shopId);
		if (jumpGoodsId > 0)
		{
			m_selectHeroId = GetShopGoodsHeroId(jumpGoodsId);
		}
		InitHeadData();
		AzurWorld.RedDotMgr.MarkDirty("ShopDormGoodsNew");
		int shopGoods = GetShopGoods(m_selectHeroId);
		SetGoodsId(shopGoods);
	}

	private int GetShopGoods(int heroId)
	{
		if (m_heroToGoodsDict == null)
		{
			return -1;
		}
		if (m_heroToGoodsDict.TryGetValue(heroId, out var value))
		{
			return value;
		}
		return -1;
	}

	private int GetShopGoodsHeroId(int goodsId)
	{
		if (m_heroToGoodsDict != null)
		{
			foreach (KeyValuePair<int, int> item in m_heroToGoodsDict)
			{
				if (item.Value == goodsId)
				{
					return item.Key;
				}
			}
		}
		return 0;
	}

	private void SetGoodsId(int goodsId)
	{
		m_goodsId = goodsId;
		m_shopStore.GetGoodsStatus(m_shopId, m_goodsId);
	}

	public override void Created()
	{
		InitHeroNavigation();
		m_timer = AddComponent<TimerComponent>();
		m_listHeroHeads_CellFurnitureHead_action = OnCellFurnitureHeadAdd;
		m_dragBtn.onDragBegin.AddListener(OnDragBegin);
		m_dragBtn.onDragEnd.AddListener(OnDragEnd);
		m_dragBtn.dragCancelClick = true;
	}

	private void OnDragBegin(Vector2 pos)
	{
		m_isDraging = true;
		m_lastDragPos = pos;
	}

	private void OnDragEnd(Vector2 pos)
	{
		m_isDraging = false;
		float num = pos.x - m_lastDragPos.x;
		if (!(Math.Abs(num) < 300f))
		{
			if (num < 0f)
			{
				ShowNextPage();
			}
			else
			{
				ShowPrePage();
			}
			ReStartAutoShowPageToIndex();
		}
	}

	private string GetCellPageReuseIdentifier(int index)
	{
		return "furnitureShopPageItemDetail";
	}

	public override void OnOpen()
	{
		RegisterHeroNavigationEvents();
		Refresh();
		AzurWorld.JumpMgr.LockJumpByCommon(name);
		RegisterGamepadKeys();
	}

	private void OnCellFurnitureHeadAdd(GameObject obj, int index, bool isAnimation, CellFurnitureHead cell)
	{
		if (index >= 0 && index < m_headParamsList.Count)
		{
			CellFurnitureHeadParams cellFurnitureHeadParams = m_headParamsList.get_Item(index);
			cell.SetOptions(cellFurnitureHeadParams);
			cell.OnClickCallback = OnClickFurnitureHeadItem;
			cell.SetSelected(cellFurnitureHeadParams.id == m_selectHeroId);
			TryRestoreHeroNavigationSelection();
		}
	}

	private void OnClickFurnitureHeadItem(int heroId)
	{
		if (m_selectHeroId != heroId)
		{
			m_selectHeroId = heroId;
			SwitchShopContent(m_selectHeroId);
			RefreshCellHeadListSelected();
		}
	}

	public void RefreshCellHeadListSelected()
	{
		int num = SyncHeroSelectionData();
		if (!InputManager.IsEnableGamePad)
		{
			m_pendingHeroNavigationSelection = num >= 0;
		}
		foreach (CellFurnitureHead value in m_listHeroHeadsCellFurnitureHeadTable.GetCells().Values)
		{
			bool selected = value.GetHeroId() == m_selectHeroId;
			value.SetSelected(selected);
		}
	}

	private void SwitchShopContent(int heroId)
	{
		SwitchShopContentByHeroId(heroId);
	}

	private void SwitchShopContentByHeroId(int heroId)
	{
		int shopGoods = GetShopGoods(heroId);
		m_currentPageIndex = 0;
		SetGoodsId(shopGoods);
		UpdateListPageData();
		PlaySwitchHeroPageAnim();
		ShowPageContent(m_currentPageIndex);
		RefreshModuleCostBtn();
		RefreshRewardContent();
		RefreshTips();
		RefreshGoodsDetail();
		ReStartAutoShowPageToIndex();
		PlayDormShopEntryAudio();
	}

	private void PlaySwitchHeroPageAnim()
	{
		m_anim.Stop();
		m_anim.Play("anim_furnitureshopN_change");
	}

	private void Refresh()
	{
		RefreshListHeroHeadUI();
		RefreshModuleCostBtn();
		RefreshRewardContent();
		RefreshTips();
		RefreshGoodsDetail();
	}

	private void RefreshGoodsDetail()
	{
		TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(m_goodsId, showErrorTips: false);
		int index = 0;
		if (DormConfigs.ContainsKey(m_selectHeroId))
		{
			index = DormConfigs.get_Item(m_selectHeroId).Item4;
		}
		m_txtHeroName.Value = TDBaseTable<TDHeroTable, TDHero, int>.GetData(m_selectHeroId).name.value;
		m_txtGoodsName.Value = data.goodsName.value;
		m_statusCtrl.ChangeStatus(index);
	}

	private void RefreshTips()
	{
		Azur.Gameplay.PlayerModule.HeroData heroByConfigId = AzurWorld.heroMgr.GetHeroByConfigId(m_selectHeroId);
		m_activeTips.Value = heroByConfigId == null;
	}

	private void RefreshRewardContent()
	{
		TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(m_goodsId, showErrorTips: false);
		RewardData rewardDataByItemType = data.GetRewardDataByItemType(40);
		if (rewardDataByItemType.itemId > 0)
		{
			m_cellDorm.Value.SetCellData(rewardDataByItemType);
		}
		RewardData rewardDataByItemType2 = data.GetRewardDataByItemType(3);
		if (rewardDataByItemType2.itemId > 0)
		{
			m_cellCloth.Value.SetCellData(rewardDataByItemType2);
		}
		foreach (RewardData item in data.GetRewardDataListByItemType(26))
		{
			TDPlayercardDress data2 = TDBaseTable<TDPlayercardDressTable, TDPlayercardDress, int>.GetData(item.itemId);
			if (data2 != null)
			{
				switch (data2.type)
				{
				case 101:
					m_cellHead.Value.SetCellData(item);
					break;
				case 102:
					m_cellHeadFrame.Value.SetCellData(item);
					break;
				}
			}
		}
	}

	private void RefreshModuleCostBtn()
	{
		if (m_goodsId > 0)
		{
			m_pricePanel.Value.SetData(m_goodsId);
		}
	}

	private void UpdateListPageData()
	{
		m_shopPageList.Clear();
		List<int> shopHostelIdsByHeroId = TDMallShopHostelTable.GetShopHostelIdsByHeroId(m_selectHeroId);
		if (shopHostelIdsByHeroId != null)
		{
			for (int i = 0; i < shopHostelIdsByHeroId.Count; i++)
			{
				m_shopPageList.Add(TDBaseTable<TDMallShopHostelTable, TDMallShopHostel, int>.GetData(shopHostelIdsByHeroId.get_Item(i)));
			}
		}
		m_pageCount = m_shopPageList.Count;
		InitModuleDot();
	}

	private void InitHeadData()
	{
		m_headParamsList = new List<CellFurnitureHeadParams>();
		foreach (KeyValuePair<int, int> item in m_heroToGoodsDict)
		{
			int key = item.Key;
			CellFurnitureHeadParams cellFurnitureHeadParams = new CellFurnitureHeadParams();
			cellFurnitureHeadParams.id = key;
			cellFurnitureHeadParams.goodsId = item.Value;
			cellFurnitureHeadParams.isSoldOut = CheckHeroDormSoldOut(key);
			m_headParamsList.Add(cellFurnitureHeadParams);
		}
		m_headParamsList.Sort((CellFurnitureHeadParams a, CellFurnitureHeadParams b) =>
		{
			int num = a.isSoldOut.CompareTo(b.isSoldOut);
			if (num != 0)
			{
				return num;
			}
			TDMallPayGoods data = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(a.goodsId);
			TDMallPayGoods data2 = TDBaseTable<TDMallPayGoodsTable, TDMallPayGoods, int>.GetData(b.goodsId);
			int num2 = data.order.CompareTo(data2.order);
			return (num2 != 0) ? num2 : a.id.CompareTo(b.id);
		});
		if (m_selectHeroId <= 0 && m_headParamsList.Count > 0)
		{
			m_selectHeroId = m_headParamsList.get_Item(0).id;
		}
		foreach (CellFurnitureHeadParams headParams in m_headParamsList)
		{
			headParams.isSelected = m_selectHeroId == headParams.id;
		}
	}

	private bool CheckHeroDormSoldOut(int heroId)
	{
		int shopGoods = GetShopGoods(heroId);
		if (shopGoods > 0)
		{
			return m_shopStore.GetGoodsStatus(m_shopId, shopGoods) == 2;
		}
		return true;
	}

	private void RefreshListHeroHeadUI()
	{
		m_pendingHeroNavigationSelection = SyncHeroSelectionData() >= 0;
		m_listHeroHeads.Count = m_headParamsList.Count;
		TryRestoreHeroNavigationSelection();
	}

	private void InitModuleDot()
	{
		m_moduleDot.Value.InitModule(m_pageCount, 0);
	}

	private void SetModuleDotSelected(int index)
	{
		m_currentPageIndex = index;
		m_moduleDot.Value.SetSelected(index);
	}

	public override void OnClose()
	{
		UnregisterHeroNavigationEvents();
		UnregisterGamepadKeys();
		base.OnClose();
		m_timer?.ClearTimer();
		OnUnregisterEvents();
		m_shopStore.SetSpecialShop(isEnter: false);
		AzurWorld.JumpMgr.UnlockJumpByCommon(name);
	}

	private void OnRegisterEvents()
	{
		EventAdapter<EHomeDormStoreEvent>.instance.RegisterEvent(EHomeDormStoreEvent.HomeDormSceneItemActivate, OnHomeDormSceneItemActivate);
	}

	private void OnUnregisterEvents()
	{
		EventAdapter<EHomeDormStoreEvent>.instance.UnregisterEvent(EHomeDormStoreEvent.HomeDormSceneItemActivate, OnHomeDormSceneItemActivate);
	}

	private void OnHomeDormSceneItemActivate(EHomeDormStoreEvent eHomeDormStoreEvent, VarList varList)
	{
		int num = (int)varList.GetUint(0);
		if (num > 0 && TDBaseTable<TDHomeDormItemTable, TDHomeDormItem, int>.GetData(num, showErrorTips: false) != null)
		{
			m_activateDormItemId = num;
		}
		if (bind != null)
		{
			m_pricePanel.Value.RefreshSoldStatus();
			RefreshHeadListStatus();
		}
	}

	private void RefreshHeadListStatus()
	{
		foreach (CellFurnitureHead value in m_listHeroHeadsCellFurnitureHeadTable.GetCells().Values)
		{
			value.SetSoldOut(CheckHeroDormSoldOut(value.GetHeroId()));
		}
	}

	private void ReStartAutoShowPageToIndex()
	{
		if (!m_isDraging && m_pageCount != 0)
		{
			StopAutoShowPageToIndex();
			m_timer?.AddTimerOnce("TimerStartAutoShowPageToIndex", (float deltaTime) =>
			{
				OnTimerStartAutoShowPageToIndex();
			}, 10f);
		}
	}

	private void StopAutoShowPageToIndex()
	{
		m_timer?.RemoveTimer("TimerStartAutoShowPageToIndex");
	}

	private void OnTimerStartAutoShowPageToIndex()
	{
		if (bind != null && !m_isDraging)
		{
			ShowNextPage();
			ReStartAutoShowPageToIndex();
		}
	}

	private void ShowPrePage()
	{
		int num = m_currentPageIndex - 1;
		if (num < 0)
		{
			num = m_pageCount - 1;
		}
		ShowPageContent(num, isPaySwitch: true);
		SetModuleDotSelected(num);
	}

	private void ShowNextPage()
	{
		int num = m_currentPageIndex + 1;
		if (num >= m_pageCount)
		{
			num = 0;
		}
		ShowPageContent(num, isPaySwitch: true);
		SetModuleDotSelected(num);
	}

	private void ShowPageContent(int index, bool isPaySwitch = false)
	{
		if (bind != null && index >= 0 && index < m_shopPageList.Count)
		{
			TDMallShopHostel nextData = m_shopPageList.get_Item(index);
			TDMallShopHostel fromData = m_shopPageList.get_Item(m_currentPageIndex);
			m_modulePageDetail.Value.SetCellData(fromData, nextData, isPaySwitch);
		}
	}

	public void OnRefreshTopBar()
	{
		if (m_topBarCloseOnly)
		{
			AzurWorld.IntegrateMgr.TopBarModule?.SetTopBarMainBtnVisible(isShow: false);
			AzurWorld.IntegrateMgr.TopBarModule?.SetTopBarCloseBtnVisible(isShow: true);
		}
	}

	private void ClosePage()
	{
		UIManager.Close(name);
	}

	private void PlayPageCloseAnim()
	{
		if (bind != null)
		{
			m_anim.Play("anim_furnitureshopN_out");
			m_timer?.AddTimerOnce("TimerClose", (float deltaTime) =>
			{
				ClosePage();
			}, 0.4f);
		}
	}

	private void PlayDormShopEntryAudio()
	{
		if (m_selectHeroId > 0 && DormConfigs.ContainsKey(m_selectHeroId))
		{
			string item = DormConfigs.get_Item(m_selectHeroId).Item1;
			GameAudioManager.PlaySound(item);
		}
	}

	public void OnModuleEvent(UIEntity sender, EEvent eve, int args)
	{
		if (eve == EEvent.GoodsUpdate && args == m_goodsId)
		{
			OnGoodsUpdate(m_goodsId);
		}
	}

	private void OnGoodsUpdate(int goodsId)
	{
		m_heroToGoodsDict = m_shopStore.GetDormHeroGoods(m_shopId);
		if (m_heroToGoodsDict == null || m_heroToGoodsDict.Count == 0)
		{
			ClosePage();
			return;
		}
		m_selectHeroId = 0;
		InitHeadData();
		RefreshListHeroHeadUI();
		SwitchShopContentByHeroId(m_selectHeroId);
	}

	private void RegisterGamepadKeys()
	{
		UIPageAreaStateMachine.instance.AddKeyListener(name, "Default", EInputKeyType.EGamepadUI_L2, OnKeyEventL2);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "Default", EInputKeyType.EGamepadUI_R2, OnKeyEventR2);
	}

	private void UnregisterGamepadKeys()
	{
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "Default", EInputKeyType.EGamepadUI_L2, OnKeyEventL2);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "Default", EInputKeyType.EGamepadUI_R2, OnKeyEventR2);
	}

	private void OnKeyEventL2(bool isPress)
	{
		if (bShow)
		{
			ShowPrePage();
			ReStartAutoShowPageToIndex();
		}
	}

	private void OnKeyEventR2(bool isPress)
	{
		if (bShow)
		{
			ShowNextPage();
			ReStartAutoShowPageToIndex();
		}
	}

	private void InitHeroNavigation()
	{
		if (navigationBinding == null || navigationBinding.m_NavigationAreas == null)
		{
			return;
		}
		LTableView value = m_listHeroHeads.Value;
		UINavigationBinding.NavigationArea[] navigationAreas = navigationBinding.m_NavigationAreas;
		foreach (UINavigationBinding.NavigationArea navigationArea in navigationAreas)
		{
			if (navigationArea == null || navigationArea.bindingConfigs == null)
			{
				continue;
			}
			for (int j = 0; j < navigationArea.bindingConfigs.Length; j++)
			{
				UINavigationBinding.NavigationBindingConfig navigationBindingConfig = navigationArea.bindingConfigs[j];
				if (navigationBindingConfig != null && navigationBindingConfig.objectType == ENavigationObjectType.Container)
				{
					GameObject gameObject = navigationBindingConfig.bindObject as GameObject;
					if (gameObject == null && navigationBindingConfig.bindObject is Component component)
					{
						gameObject = component.gameObject;
					}
					if (!(value == null) && !(gameObject != value.gameObject))
					{
						m_heroNavigationArea = navigationArea;
						m_heroNavigationConfig = navigationBindingConfig;
						m_heroNavigationBindingIndex = j;
						navigationArea.skipAutoSubmitOnRestoreSelected = true;
						return;
					}
				}
			}
		}
	}

	private void RegisterHeroNavigationEvents()
	{
		if (m_heroNavigationConfig != null)
		{
			LTableView value = m_listHeroHeads.Value;
			value.refreshCellsFinish = (RefreshCellsFinish)Delegate.Combine(value.refreshCellsFinish, new RefreshCellsFinish(TryRestoreHeroNavigationSelection));
			navigationBinding.OnInitCompleted += TryRestoreHeroNavigationSelection;
			navigationBinding.OnNavAreaChangeDelegate += OnHeroNavigationAreaChanged;
			ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnHeroControlSchemeChanged);
		}
	}

	private void UnregisterHeroNavigationEvents()
	{
		m_pendingHeroNavigationSelection = false;
		m_timer?.RemoveTimer("HeroNavigationSelection");
		if (m_heroNavigationConfig != null)
		{
			if (m_listHeroHeads.Value != null)
			{
				LTableView value = m_listHeroHeads.Value;
				value.refreshCellsFinish = (RefreshCellsFinish)Delegate.Remove(value.refreshCellsFinish, new RefreshCellsFinish(TryRestoreHeroNavigationSelection));
			}
			if (navigationBinding != null)
			{
				navigationBinding.OnInitCompleted -= TryRestoreHeroNavigationSelection;
				navigationBinding.OnNavAreaChangeDelegate -= OnHeroNavigationAreaChanged;
			}
			ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnHeroControlSchemeChanged);
		}
	}

	private void OnHeroNavigationAreaChanged(string areaName)
	{
		if (m_heroNavigationArea != null && areaName == m_heroNavigationArea.areaName)
		{
			TryRestoreHeroNavigationSelection();
		}
	}

	private void OnHeroControlSchemeChanged(BaseEventArgs args)
	{
		TryRestoreHeroNavigationSelection();
	}

	private void OnHeroNavigationSelectionRetry(float deltaTime)
	{
		TryRestoreHeroNavigationSelection();
	}

	private int SyncHeroSelectionData()
	{
		int num = -1;
		for (int i = 0; i < m_headParamsList.Count; i++)
		{
			CellFurnitureHeadParams cellFurnitureHeadParams = m_headParamsList.get_Item(i);
			cellFurnitureHeadParams.isSelected = cellFurnitureHeadParams.id == m_selectHeroId;
			if (cellFurnitureHeadParams.isSelected)
			{
				num = i;
			}
		}
		if (num >= 0 && m_heroNavigationConfig != null)
		{
			m_heroNavigationConfig.defaultSelectedIndex = num;
		}
		return num;
	}

	private void TryRestoreHeroNavigationSelection()
	{
		if (!m_pendingHeroNavigationSelection || !bShow || !isOnTop || !InputManager.IsEnableGamePad || navigationBinding == null || !navigationBinding.IsInitialized || !navigationBinding.navigationEnabled || m_heroNavigationArea == null || !m_heroNavigationArea.navigationEnabled || navigationBinding.currentAreaName != m_heroNavigationArea.areaName || !(UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState) || pageAreaState.pageName != name || pageAreaState.areaName != m_heroNavigationArea.areaName)
		{
			return;
		}
		EventSystem current = EventSystem.current;
		if (current == null)
		{
			return;
		}
		if (current.alreadySelecting)
		{
			m_timer?.AddTimerOnce("HeroNavigationSelection", OnHeroNavigationSelectionRetry, 0f);
			return;
		}
		foreach (CellFurnitureHead value in m_listHeroHeadsCellFurnitureHeadTable.GetCells().Values)
		{
			if (value.GetHeroId() != m_selectHeroId || !value.gameObject.activeInHierarchy)
			{
				continue;
			}
			List<Selectable> cachedSelectables = m_heroNavigationConfig.cachedSelectables;
			for (int i = 0; i < cachedSelectables.Count; i++)
			{
				Selectable selectable = cachedSelectables.get_Item(i);
				if (!(selectable == null) && selectable.isActiveAndEnabled && selectable.interactable && selectable.navigation.mode != Navigation.Mode.None && selectable.transform.IsChildOf(value.gameObject.transform))
				{
					navigationBinding.SetSelectedIndex(m_heroNavigationBindingIndex, i);
					if (current.currentSelectedGameObject == selectable.gameObject)
					{
						m_pendingHeroNavigationSelection = false;
					}
					return;
				}
			}
		}
	}
}
