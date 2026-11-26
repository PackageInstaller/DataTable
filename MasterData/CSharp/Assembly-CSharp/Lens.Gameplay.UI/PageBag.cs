using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.FunctionModuleForbid;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.SortFilter;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageBag")]
public class PageBag : Page, ICheckable
{
	protected const string SCROLL_LIST_BAG = "scrollList_bag";

	protected const string GO_BAG_TIP = "go_bagTip";

	protected const string GO_BAG_TIP_EMPTY = "go_bagTipEmpty";

	protected const string GO_IMG_DRAG = "go_imgDrag";

	protected const string POS_DRAG = "pos_drag";

	protected const string IMG_DRAG = "img_drag";

	protected const string TXT_DRAG_NUM = "txt_dragNum";

	protected const string GO_SUB_MENU_TYPE = "go_subMenuType";

	protected const string DYNAMIC_BOTTOM = "dynamic_bottom";

	protected const string MODULE_BAGTIP = "module_bagtip";

	protected LGridViewBinderModuleWrap<CellBasicItem> m_scrollListBag;

	protected GameObjectBinderWrapBool m_goBagTip;

	protected GameObjectBinderWrapBool m_goBagTipEmpty;

	protected GameObjectBinderWrapBool m_goImgDrag;

	protected RectTransformBinderWrapVector2 m_posDrag;

	protected LImageBinderWrap<string> m_imgDrag;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDragNum;

	protected GameObjectBinderWrapBool m_goSubMenuType;

	protected UIBindingBinderWrap<ModuleItemTip> m_moduleBagtip;

	protected const string FIRST_TAB_TRANS = "firstTabTrans";

	protected const string SUB_TAB_TRANS = "subTabTrans";

	protected const string MODULE_SORT_FILTER_BLACK_TRANS = "moduleSortFilterBlackTrans";

	protected const string BOTTOM_LAYOUT_ELE = "bottomLayoutEle";

	protected const string BOTTOM_TRANSFORM = "bottomTransform";

	protected const string RECT_BOARD = "rect_board";

	protected const string CONTENT_BAG_LIST = "content_bagList";

	protected const string ANI_TIP_EMPTY = "ani_tipEmpty";

	protected const string ANI_PAGE_BAG = "ani_pageBag";

	protected const string VER_GRID_VIEW_BAG = "verGridView_bag";

	protected RectTransform m_firstTabTrans;

	protected RectTransform m_subTabTrans;

	protected RectTransform m_moduleSortFilterBlackTrans;

	protected LayoutElement m_bottomLayoutEle;

	protected RectTransform m_bottomTransform;

	protected RectTransform m_rectBoard;

	protected RectTransform m_contentBagList;

	protected Animation m_aniTipEmpty;

	protected Animation m_aniPageBag;

	protected LGridView m_verGridViewBag;

	private const string MODULE_KEY_BAG_NUM_BOTTOM = "ModuleBagNumBottom";

	private Dictionary<int, int> m_numLimit;

	private int m_selectBagType = -1;

	private int m_selectSubType = -1;

	private int m_selectItemType = -1;

	private int m_selectItemId;

	private int m_selectIndex = -1;

	private bool m_bShowExpireItems;

	private ulong m_selectGuid;

	private TableComponent<CellBasicItem> m_bagGridComp;

	private LGridView m_bagGridView;

	private ModuleTabListVertical m_firstTabModule;

	private ModuleSubTabList m_subTabModule;

	private LDynamicModule m_snackBagDynamicModule;

	private LDynamicModule m_BagNumBottomDynamicModule;

	private ModuleSortFilterCSharp m_moduleSortFilterCSharp;

	private Animation m_anim;

	private List<int> m_firstTabData = new List<int>();

	private List<int> m_subTabData = new List<int>();

	private SortFilterInstance<CellBasicItemParams> m_accessorySortFilter;

	private SortFilterInstance<CellBasicItemParams> m_spiritronSortFilter;

	private const string PAGE_NAME = "PageBag";

	private int m_lastSelectType = -1;

	private int m_lastTipBagType = -1;

	private ulong m_lastTipGuid;

	private List<CellBasicItemParams> m_allGridData;

	private List<CellBasicItemParams> m_actualData;

	private bool m_firstInit = true;

	private bool m_needRefreshOnShow;

	private bool m_needRefreshAccessoryDataOnShow;

	private const string GRP_NORMAL = "GroupNormal";

	private const string GRP_DETAIL = "GroupDetail";

	private const string AREA_SOURCE = "AreaSource";

	private BottomGamepadCutsEventArgs m_bottomInfoArgs = new BottomGamepadCutsEventArgs();

	private bool m_hasSource;

	public override void BindComponent()
	{
		base.BindComponent();
		m_firstTabTrans = bind.GetComponent<RectTransform>("firstTabTrans");
		m_subTabTrans = bind.GetComponent<RectTransform>("subTabTrans");
		m_moduleSortFilterBlackTrans = bind.GetComponent<RectTransform>("moduleSortFilterBlackTrans");
		m_bottomLayoutEle = bind.GetComponent<LayoutElement>("bottomLayoutEle");
		m_bottomTransform = bind.GetComponent<RectTransform>("bottomTransform");
		m_rectBoard = bind.GetComponent<RectTransform>("rect_board");
		m_contentBagList = bind.GetComponent<RectTransform>("content_bagList");
		m_aniTipEmpty = bind.GetComponent<Animation>("ani_tipEmpty");
		m_aniPageBag = bind.GetComponent<Animation>("ani_pageBag");
		m_verGridViewBag = bind.GetComponent<LGridView>("verGridView_bag");
		m_scrollListBag = new LGridViewBinderModuleWrap<CellBasicItem>("scrollList_bag", bind, this);
		m_goBagTip = new GameObjectBinderWrapBool("go_bagTip", bind);
		m_goBagTipEmpty = new GameObjectBinderWrapBool("go_bagTipEmpty", bind);
		m_goImgDrag = new GameObjectBinderWrapBool("go_imgDrag", bind);
		m_posDrag = new RectTransformBinderWrapVector2("pos_drag", bind);
		m_imgDrag = new LImageBinderWrap<string>("img_drag", bind);
		m_txtDragNum = new LTextMeshProUGUIBinderWrap<string>("txt_dragNum", bind);
		m_goSubMenuType = new GameObjectBinderWrapBool("go_subMenuType", bind);
		m_moduleBagtip = new UIBindingBinderWrap<ModuleItemTip>("module_bagtip", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_scrollListBag.Dispose();
		m_moduleBagtip.Dispose();
	}

	private int GetColumnNum()
	{
		if (!AppConfigManager.IsPcPlatformForUI)
		{
			return 8;
		}
		return 9;
	}

	private int GetMinLineNum()
	{
		if (!AppConfigManager.IsPcPlatformForUI)
		{
			return 5;
		}
		return 6;
	}

	public bool Check(UIOptions options)
	{
		if (AzurWorld.DungeonMgr.CheckIsDungeonScene())
		{
			return false;
		}
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(13))
		{
			return false;
		}
		if (AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.Bag, isRefuseReq: true))
		{
			return false;
		}
		if (LuaShitManager.PlayerManager.DoFunc<bool>("inKiBoTransformMainControl"))
		{
			string value = TDWordsTable.GetValue("notice_transform_03");
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
			return false;
		}
		return true;
	}

	public override void Created()
	{
		m_bagGridComp = AddComponent<TableComponent<CellBasicItem>>();
		m_bagGridView = bind.Get<LGridView>("scrollList_bag");
		LGridView bagGridView = m_bagGridView;
		bagGridView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(bagGridView.cellOnUseDelegate, new CellOnUseDelegate(AddBagCell));
		m_BagNumBottomDynamicModule = bind.Get<LDynamicModule>("dynamic_bottom");
		m_BagNumBottomDynamicModule.AddToggleModuleDef("ModuleBagNumBottom", "UI/Pages/Bag/moduleBagNumBottom");
		m_firstTabModule = AddModule<ModuleTabListVertical, GameObject>(this, m_firstTabTrans.gameObject);
		m_subTabModule = AddModule<ModuleSubTabList, GameObject>(this, m_subTabTrans.gameObject);
		m_anim = bind.GetComponent<Animation>("ani_pageBag");
		m_moduleSortFilterCSharp = AddModule<ModuleSortFilterCSharp, GameObject>(this, m_moduleSortFilterBlackTrans.gameObject);
		initNumLimit();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (options is LuaUIOptions luaUIOptions)
		{
			if (luaUIOptions.table != null && luaUIOptions.table.ContainsKey("bagType"))
			{
				m_selectBagType = luaUIOptions.Get<int>("bagType");
			}
			LuaTable luaTable = luaUIOptions.Get<LuaTable>("jumpParams");
			if (luaTable != null)
			{
				if (luaTable.ContainsKey(1))
				{
					m_selectBagType = luaTable.Get<int>(1);
				}
				if (luaTable.ContainsKey(2))
				{
					m_selectSubType = luaTable.Get<int>(2);
				}
			}
		}
		else if (options is PageBagOptions pageBagOptions)
		{
			m_selectBagType = pageBagOptions.jumpType;
		}
		initMenu();
		updateBagListData();
		refreshUI();
		m_needRefreshOnShow = false;
		m_needRefreshAccessoryDataOnShow = false;
		checkExpiredItems();
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.BagChange, onEvent_refreshBag);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.BagScanChange, onEvent_refreshScanState);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.AccessoryPartChange, onEvent_refreshAccessory);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.SoulEssenceChange, onEvent_refreshSoulEssence);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.ExpiredItemsChange, onEvent_refreshExpiredItems);
		UIManager.RegisterEvent(EUIStatus.Closed, OnPageClosed);
		BindGamepadEvents();
		LuaTable table = LuaShitManager.GetTable("L_PetStore");
		if (table != null && table.Get<LuaTable>("event") != null)
		{
			table.DoAction<string, Action<int>>("listenCallFunc", "removePetEgg", onEvent_refreshPetEgg);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (m_needRefreshOnShow && (!m_needRefreshAccessoryDataOnShow || !UIManager.IsPageShowed("pageAccessoryStrength")))
		{
			m_needRefreshOnShow = false;
			if (m_needRefreshAccessoryDataOnShow)
			{
				updateBagListData();
				m_needRefreshAccessoryDataOnShow = false;
			}
			refreshUI(keepScrollPosition: true);
		}
	}

	public override void OnHide()
	{
		m_needRefreshOnShow = true;
		base.OnHide();
	}

	public override void OnTopChange()
	{
		base.OnTopChange();
		if (isOnTop && !isHidden && m_needRefreshAccessoryDataOnShow && !UIManager.IsPageShowed("pageAccessoryStrength"))
		{
			RefreshDeferredAccessoryData();
		}
	}

	private void OnPageClosed(EUIStatus status, VarList args)
	{
		if (args != null && !(args.GetString(0) != "pageAccessoryStrength") && m_needRefreshAccessoryDataOnShow && isShowed && isOnTop)
		{
			RefreshDeferredAccessoryData();
		}
	}

	private void RefreshDeferredAccessoryData()
	{
		m_needRefreshOnShow = false;
		updateBagListData();
		m_needRefreshAccessoryDataOnShow = false;
		refreshUI(keepScrollPosition: true);
	}

	public override void OnClose()
	{
		ClearCurrentBagEquipRedDots();
		LGridView bagGridView = m_bagGridView;
		bagGridView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(bagGridView.cellOnUseDelegate, new CellOnUseDelegate(AddBagCell));
		m_bagGridView.onCellUse.RemoveListener(OnBagTabCellLoaded);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.BagChange, onEvent_refreshBag);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.BagScanChange, onEvent_refreshScanState);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.SoulEssenceChange, onEvent_refreshSoulEssence);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.AccessoryPartChange, onEvent_refreshAccessory);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.ExpiredItemsChange, onEvent_refreshExpiredItems);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClosed);
		UnbindGamepadEvents();
		LuaTable table = LuaShitManager.GetTable("L_PetStore");
		if (table != null)
		{
			table.DoAction<string, Action<int>>("unListenCallFunc", "removePetEgg", onEvent_refreshPetEgg);
		}
		base.OnClose();
	}

	private void initNumLimit()
	{
		m_numLimit = new Dictionary<int, int>();
		m_numLimit.set_Item(1, TDGameTable.GetData("BAG_LIMIT_SOULESSENCE").intVal);
		m_numLimit.set_Item(2, TDGameTable.GetData("BAG_LIMIT_ACCESSORY").intVal);
		m_numLimit.set_Item(6, TDGameTable.GetData("PET_EGG_LIMITS").intVal);
	}

	private void checkExpiredItems()
	{
		ExpireChange expiredItems = AzurWorld.BagMgr.getExpiredItems();
		if (expiredItems != null && expiredItems.expireItems != null && expiredItems.expireItems.Count != 0)
		{
			List<CellBasicItemParams> list = new List<CellBasicItemParams>();
			List<CellBasicItemParams> list2 = new List<CellBasicItemParams>();
			for (int i = 0; i < expiredItems.expireItems.Count; i++)
			{
				Protocal.Cs.CommonItem commonItem = expiredItems.expireItems.get_Item(i);
				CellBasicItemParams item = new CellBasicItemParams
				{
					itemType = 3,
					itemId = (int)commonItem.itemid,
					itemNum = (int)Mathf.Max(1f, commonItem.itemnum),
					guid = commonItem.guid,
					deadTime = TimeUtility.NowServer
				};
				list.Add(item);
			}
			for (int j = 0; j < expiredItems.rewards.rewards.Count; j++)
			{
				Protocal.Cs.CommonItem commonItem2 = expiredItems.rewards.rewards.get_Item(j);
				CellBasicItemParams item2 = new CellBasicItemParams
				{
					itemType = (int)commonItem2.itemtype,
					itemId = (int)commonItem2.itemid,
					itemNum = (int)Mathf.Max(1f, commonItem2.itemnum)
				};
				list2.Add(item2);
			}
			m_bShowExpireItems = true;
			pageBagExpiredTipUIOptions pageBagExpiredTipUIOptions2 = new pageBagExpiredTipUIOptions
			{
				itemList = list,
				rewardList = list2,
				closeCallBack = () =>
				{
					m_bShowExpireItems = false;
					updateBagListData();
					refreshUI();
					refreshTabLimit();
				}
			};
			UIManager.Open("pageBagExpiredTip", pageBagExpiredTipUIOptions2);
			AzurWorld.BagMgr.ClearExpireItem();
		}
	}

	private void onEvent_refreshExpiredItems(EBagEvent events, VarList varList)
	{
		checkExpiredItems();
	}

	public void updateSubMenuType()
	{
		resetSelectData();
		initSortFilterModule();
		initSubMenuType();
		refreshNumLimit();
	}

	public void initSortFilterModule()
	{
		if (TDBaseTable<TDCommonItemBagTypeTable, TDCommonItemBagType, int>.GetData(m_selectBagType, showErrorTips: false).sortFilter != 1)
		{
			m_moduleSortFilterCSharp.gameObject.SetActive(value: false);
			return;
		}
		m_moduleSortFilterCSharp.gameObject.SetActive(value: true);
		Action action = () =>
		{
			resetSelectData();
			updateBagListData();
			refreshUI();
		};
		if (m_accessorySortFilter == null)
		{
			m_accessorySortFilter = SortFilterManager.Instance.CreateInstance(132, (CellBasicItemParams info) => new SortFilterIdentity(info.itemType, info.itemId, (long)info.guid), action, action);
		}
		if (m_spiritronSortFilter == null)
		{
			m_spiritronSortFilter = SortFilterManager.Instance.CreateInstance(131, (CellBasicItemParams info) => new SortFilterIdentity(info.itemType, info.itemId, (long)info.guid), action, action);
		}
		if (m_selectBagType == 2 && m_accessorySortFilter != null)
		{
			m_accessorySortFilter.ResetSortFilter(m_moduleSortFilterCSharp);
		}
		else if (m_selectBagType == 1 && m_spiritronSortFilter != null)
		{
			m_spiritronSortFilter.ResetSortFilter(m_moduleSortFilterCSharp);
		}
	}

	public void updateBagListData()
	{
		GetBagData();
		findSelIndex();
		RefreshGridSelectState();
	}

	public void refreshUI(bool keepScrollPosition = false)
	{
		refreshGridList(keepScrollPosition);
		refreshNumLimit();
	}

	private void GetBagData()
	{
		if (m_selectBagType == 1)
		{
			m_actualData = GetSoulEssenceDataList();
		}
		else if (m_selectBagType == 2)
		{
			m_actualData = GetAccessoryDataList();
		}
		else if (m_selectBagType == 5)
		{
			m_actualData = GetTaskPropDataList();
		}
		else if (m_selectBagType == 6)
		{
			m_actualData = GetPetEggDataList();
		}
		else
		{
			m_actualData = GetCommonItemDataList(m_selectBagType, m_selectSubType);
		}
		int columnNum = GetColumnNum();
		int minLineNum = GetMinLineNum();
		int num = ((m_actualData != null) ? m_actualData.Count : 0);
		int val = (int)Math.Ceiling((double)num / (double)columnNum);
		val = Math.Max(minLineNum, val);
		m_allGridData = new List<CellBasicItemParams>();
		int num2 = val * columnNum;
		int scanUsingItemId = AzurWorld.BagMgr.getScanUsingItemId();
		for (int i = 0; i < num2; i++)
		{
			CellBasicItemParams cellBasicItemParams = new CellBasicItemParams();
			if (m_actualData != null && i < num)
			{
				CellBasicItemParams cellBasicItemParams2 = m_actualData.get_Item(i);
				if (cellBasicItemParams2 != null && cellBasicItemParams2.itemType != 0 && cellBasicItemParams2.itemId != 0)
				{
					cellBasicItemParams = cellBasicItemParams2;
					cellBasicItemParams.index = i;
					cellBasicItemParams.bUsing = scanUsingItemId == cellBasicItemParams.itemId;
					if (cellBasicItemParams.callback == null)
					{
						cellBasicItemParams.callback = onClick_BagItem;
					}
				}
			}
			m_allGridData.Add(cellBasicItemParams);
		}
	}

	public void onClick_BagItem(CellBasicItemParams item)
	{
		if (!IsSameSelectTarget(item.guid, item.itemId, m_selectGuid, m_selectItemId))
		{
			if (m_selectBagType == 6)
			{
				AudioManager.Play("Play_SFX_System_UI_Bag_Egg_Click");
			}
			else
			{
				AudioManager.Play("Play_SFX_System_UI_Bag_Item_Click");
			}
			setSelectInfo(item.itemType, item.guid, item.itemId, item.index);
			setBagListActive();
			updateTip();
		}
	}

	public void refreshGridList(bool keepScrollPosition = false)
	{
		bool flag = m_actualData == null || m_actualData.Count == 0;
		int num = ((m_bagGridView != null) ? m_bagGridView.totalCount : 0);
		bool num2 = keepScrollPosition && num > 0 && !flag && m_bagGridView != null;
		int value = 0;
		Vector2 vector = Vector2.zero;
		if (num2)
		{
			value = GetBagGridScrollOffset();
			vector = m_bagGridView.content.anchoredPosition;
		}
		m_goBagTip.Value = !flag;
		m_goBagTipEmpty.Value = flag;
		int lastSelectType = m_lastSelectType;
		m_lastSelectType = m_selectBagType;
		m_verGridViewBag.IsRefreshType = !m_firstInit;
		m_firstInit = false;
		m_bagGridView.totalCount = m_allGridData.Count;
		m_bagGridView.NavigationNum = m_actualData?.Count ?? 0;
		if (num2)
		{
			value = Mathf.Clamp(value, 0, Mathf.Max(0, m_allGridData.Count - 1));
			m_bagGridView.ReloadData(value, fillViewRect: false, refreshImmediately: true);
			m_bagGridView.contentAnchoredPosition = vector;
		}
		else
		{
			m_bagGridView.ReloadData();
		}
		if (flag)
		{
			resetSelectData();
			resetTipAnimState();
			if (lastSelectType != m_selectBagType && m_aniTipEmpty != null)
			{
				m_aniTipEmpty.Stop();
				m_aniTipEmpty.Play("anim_Nbag_tipempty_in");
				m_goBagTip.Value = false;
			}
		}
		else
		{
			m_goBagTip.Value = true;
			setBagListActive();
			updateTip();
		}
	}

	private void ResetBagFocusAfterTabChange()
	{
		m_bagGridView.onCellUse.RemoveListener(OnBagTabCellLoaded);
		if (InputManager.IsEnableGamePad)
		{
			if (!m_bagGridView.needReload && m_bagGridView.usingCells.Count > 0 && m_bagGridView.usingCells.get_Item(0).id == 0)
			{
				OnBagTabCellLoaded(0);
			}
			else
			{
				m_bagGridView.onCellUse.AddListener(OnBagTabCellLoaded);
			}
		}
	}

	private void OnBagTabCellLoaded(int cellIndex)
	{
		if (cellIndex != 0)
		{
			return;
		}
		m_bagGridView.onCellUse.RemoveListener(OnBagTabCellLoaded);
		if (!InputManager.IsEnableGamePad || navigationBinding == null || !navigationBinding.navigationEnabled || !isOnTop || isHidden || navigationBinding.currentAreaName != "Default" || !(UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState) || pageAreaState.pageName != name || pageAreaState.areaName != "Default")
		{
			return;
		}
		UINavigationBinding.NavigationArea navigationArea = navigationBinding.FindAreaByName("Default");
		if (navigationArea == null)
		{
			return;
		}
		bool skipAutoSubmitOnRestoreSelected = navigationArea.skipAutoSubmitOnRestoreSelected;
		navigationArea.skipAutoSubmitOnRestoreSelected = true;
		try
		{
			navigationBinding.ResetCurrentArea(0, 0);
		}
		finally
		{
			navigationArea.skipAutoSubmitOnRestoreSelected = skipAutoSubmitOnRestoreSelected;
		}
	}

	private int GetBagGridScrollOffset()
	{
		int num = Mathf.Max(1, m_bagGridView.contentConstraintCount);
		int bagGridScrollOffsetFromContentPos = GetBagGridScrollOffsetFromContentPos(num);
		if (bagGridScrollOffsetFromContentPos > 0)
		{
			return bagGridScrollOffsetFromContentPos;
		}
		IReadOnlyList<LTableViewCell> usingCells = m_bagGridView.usingCells;
		if (usingCells == null || usingCells.Count == 0)
		{
			return 0;
		}
		return usingCells.get_Item(0).id / num * num;
	}

	private int GetBagGridScrollOffsetFromContentPos(int columnCount)
	{
		RectTransform content = m_bagGridView.content;
		if (content == null)
		{
			return 0;
		}
		GridLayoutGroup component = content.GetComponent<GridLayoutGroup>();
		if (component == null)
		{
			return 0;
		}
		float num = component.cellSize.y + component.spacing.y;
		if (num <= 0f)
		{
			return 0;
		}
		float num2 = content.anchoredPosition.y - (float)component.padding.top;
		if (num2 <= 0.01f)
		{
			return 0;
		}
		int num3 = Mathf.FloorToInt(num2 / num) * columnCount;
		if (m_allGridData != null && m_allGridData.Count > 0)
		{
			num3 = Mathf.Clamp(num3, 0, Mathf.Max(0, m_allGridData.Count - 1));
		}
		return num3;
	}

	public void findSelIndex()
	{
		if (m_allGridData == null || m_allGridData.Count == 0)
		{
			return;
		}
		if (!HasValidSelection())
		{
			SelectFirstValidGridCell();
			return;
		}
		int num = -1;
		for (int i = 0; i < m_allGridData.Count; i++)
		{
			CellBasicItemParams cellBasicItemParams = m_allGridData.get_Item(i);
			if (IsValidGridCell(cellBasicItemParams) && IsSameSelectTarget(cellBasicItemParams.guid, cellBasicItemParams.itemId, m_selectGuid, m_selectItemId))
			{
				num = i;
				break;
			}
		}
		if (num >= 0)
		{
			m_selectIndex = num;
		}
		else
		{
			SelectFirstValidGridCell();
		}
	}

	public void setBagListActive()
	{
		RefreshGridSelectState();
		if (m_bagGridComp == null)
		{
			return;
		}
		foreach (CellBasicItem value in m_bagGridComp.GetCells().Values)
		{
			if (value != null)
			{
				bool sel = IsSameSelectTarget(value.GetCellGuid(), value.GetCellItemId(), m_selectGuid, m_selectItemId);
				value.setSel(sel);
			}
		}
	}

	public void AddBagCell(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		if (id >= 0 && id < m_allGridData.Count)
		{
			CellBasicItemParams cellBasicItemParams = m_allGridData.get_Item(id);
			cellBasicItemParams.bSel = IsSameSelectTarget(cellBasicItemParams.guid, cellBasicItemParams.itemId, m_selectGuid, m_selectItemId);
			m_bagGridComp.Spawn(cell.gameObject).SetDataContent(cellBasicItemParams, id);
		}
	}

	private void onEvent_refreshSoulEssence(EBagEvent events, VarList varList)
	{
		if (m_selectBagType != 1)
		{
			return;
		}
		int count = m_actualData.Count;
		updateBagListData();
		if (varList.GetBool(0) || count != m_actualData.Count)
		{
			refreshUI(m_selectGuid != 0);
			return;
		}
		object obj = varList.GetObject(1);
		HashSet<ulong> hashSet = null;
		if (obj is List<uint> { Count: >0 } list)
		{
			hashSet = new HashSet<ulong>(list.Count);
			for (int i = 0; i < list.Count; i++)
			{
				hashSet.Add(list.get_Item(i));
			}
		}
		else if (obj is List<ulong> { Count: >0 } list2)
		{
			hashSet = new HashSet<ulong>(list2);
		}
		else if (obj is List<int> { Count: >0 } list3)
		{
			hashSet = new HashSet<ulong>(list3.Count);
			for (int j = 0; j < list3.Count; j++)
			{
				hashSet.Add((ulong)list3.get_Item(j));
			}
		}
		if (hashSet == null || hashSet.Count <= 0)
		{
			return;
		}
		foreach (CellBasicItem value in m_bagGridComp.GetCells().Values)
		{
			ulong cellGuid = value.GetCellGuid();
			if (hashSet.Contains(cellGuid))
			{
				value.SetDataContent(m_allGridData.get_Item(value.m_index), value.m_index);
				if (cellGuid == m_selectGuid)
				{
					updateTip();
				}
			}
		}
	}

	private void onEvent_refreshAccessory(EBagEvent events, VarList varList)
	{
		if (m_selectBagType != 2)
		{
			return;
		}
		if (UIManager.IsPageShowed("pageAccessoryStrength"))
		{
			m_needRefreshOnShow = true;
			m_needRefreshAccessoryDataOnShow = true;
			return;
		}
		int count = m_actualData.Count;
		updateBagListData();
		if (varList.GetBool(0) || count != m_actualData.Count)
		{
			refreshUI(m_selectGuid != 0);
			return;
		}
		object obj = varList.GetObject(1);
		if (obj is List<ulong> { Count: >0 } list)
		{
			HashSet<ulong> hashSet = new HashSet<ulong>(list);
			{
				foreach (CellBasicItem value in m_bagGridComp.GetCells().Values)
				{
					ulong cellGuid = value.GetCellGuid();
					if (hashSet.Contains(cellGuid))
					{
						value.SetDataContent(m_allGridData.get_Item(value.m_index), value.m_index);
						if (cellGuid == m_selectGuid)
						{
							updateTip();
						}
					}
				}
				return;
			}
		}
		if (!(obj is List<int> { Count: >0 } list2))
		{
			return;
		}
		HashSet<ulong> hashSet2 = new HashSet<ulong>();
		for (int i = 0; i < list2.Count; i++)
		{
			hashSet2.Add((ulong)list2.get_Item(i));
		}
		foreach (CellBasicItem value2 in m_bagGridComp.GetCells().Values)
		{
			ulong cellGuid2 = value2.GetCellGuid();
			if (hashSet2.Contains(cellGuid2))
			{
				value2.SetDataContent(m_allGridData.get_Item(value2.m_index), value2.m_index);
				if (cellGuid2 == m_selectGuid)
				{
					updateTip();
				}
			}
		}
	}

	private void onEvent_refreshPetEgg(int eggId)
	{
		if (m_selectBagType == 6)
		{
			updateBagListData();
			refreshUI();
		}
	}

	private List<CellBasicItemParams> GetSoulEssenceDataList()
	{
		List<CellBasicItemParams> soulEssenceDataList = AzurWorld.BagMgr.GetSoulEssenceDataList();
		if (m_spiritronSortFilter != null)
		{
			return m_spiritronSortFilter.Execute(soulEssenceDataList);
		}
		return soulEssenceDataList;
	}

	private List<CellBasicItemParams> GetAccessoryDataList()
	{
		int? selectSubType = ((m_selectSubType > 0) ? new int?(m_selectSubType) : ((int?)null));
		List<CellBasicItemParams> accessoryDataList = AzurWorld.BagMgr.GetAccessoryDataList(selectSubType);
		if (m_accessorySortFilter != null)
		{
			return m_accessorySortFilter.Execute(accessoryDataList);
		}
		return accessoryDataList;
	}

	private void ClearCurrentBagEquipRedDots()
	{
		if (m_selectBagType == 2)
		{
			int accessoryType = 0;
			if (m_selectSubType > 0)
			{
				TDCommonTab data = TDBaseTable<TDCommonTabTable, TDCommonTab, int>.GetData(m_selectSubType);
				if (data != null)
				{
					accessoryType = data.value;
				}
			}
			AzurWorld.AccessoryMgr.ClearAccessoryItemRedDotsByType(accessoryType);
		}
		else if (m_selectBagType == 1)
		{
			AzurWorld.SoulEssenceMgr.ClearAllSoulEssenceItemRedDots();
		}
	}

	private List<CellBasicItemParams> GetTaskPropDataList()
	{
		return AzurWorld.BagMgr.GetTaskPropDataList();
	}

	private List<CellBasicItemParams> GetPetEggDataList()
	{
		return AzurWorld.BagMgr.GetPetEggDataList();
	}

	private List<CellBasicItemParams> GetCommonItemDataList(int bagType, int subType)
	{
		int? bagType2 = ((bagType > 0) ? new int?(bagType) : ((int?)null));
		int? subType2 = ((subType > 0) ? new int?(subType) : ((int?)null));
		List<CellBasicItemParams> commonItemDataList = AzurWorld.BagMgr.GetCommonItemDataList(bagType2, subType2);
		if (commonItemDataList == null || commonItemDataList.Count == 0)
		{
			return commonItemDataList ?? new List<CellBasicItemParams>();
		}
		switch (bagType)
		{
		case 3:
			commonItemDataList.Sort((CellBasicItemParams a, CellBasicItemParams b) =>
			{
				TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(a.itemId);
				TDCommonItem data2 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(b.itemId);
				int num = data.type.CompareTo(data2.type);
				if (num != 0)
				{
					return num;
				}
				if (data.type == 410)
				{
					int num2 = 0;
					int value = 0;
					if (data.subId > 0)
					{
						num2 = TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetData(data.subId).rarityOrder;
					}
					if (data2.subId > 0)
					{
						value = TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetData(data2.subId).rarityOrder;
					}
					num = -num2.CompareTo(value);
					if (num != 0)
					{
						return num;
					}
				}
				else
				{
					num = -data.rarity.CompareTo(data2.rarity);
					if (num != 0)
					{
						return num;
					}
				}
				num = a.itemId.CompareTo(b.itemId);
				return (num != 0) ? num : a.guid.CompareTo(b.guid);
			});
			break;
		case 4:
			commonItemDataList.Sort((CellBasicItemParams a, CellBasicItemParams b) =>
			{
				TDFood data = TDBaseTable<TDFoodTable, TDFood, int>.GetData(a.itemId, showErrorTips: false);
				TDFood data2 = TDBaseTable<TDFoodTable, TDFood, int>.GetData(b.itemId, showErrorTips: false);
				int num = ((data != null) ? data.foodType : 0);
				int value = ((data2 != null) ? data2.foodType : 0);
				int num2 = num.CompareTo(value);
				if (num2 != 0)
				{
					return num2;
				}
				num2 = a.itemId.CompareTo(b.itemId);
				return (num2 != 0) ? num2 : a.guid.CompareTo(b.guid);
			});
			break;
		case 7:
			commonItemDataList.Sort((CellBasicItemParams a, CellBasicItemParams b) =>
			{
				TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(a.itemId);
				TDCommonItem data2 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(b.itemId);
				int num = data.type.CompareTo(data2.type);
				if (num != 0)
				{
					return num;
				}
				num = -data.rarity.CompareTo(data2.rarity);
				if (num != 0)
				{
					return num;
				}
				num = a.itemId.CompareTo(b.itemId);
				return (num != 0) ? num : a.guid.CompareTo(b.guid);
			});
			break;
		}
		return commonItemDataList;
	}

	public void resetSelectData()
	{
		setSelectInfo(0, 0uL, 0, -1);
		m_contentBagList.anchoredPosition = Vector2.zero;
	}

	public void setSelectInfo(int itemType, ulong guid, int itemId, int index)
	{
		if (itemType != m_selectItemType || guid != m_selectGuid || itemId != m_selectItemId || index != m_selectIndex)
		{
			m_selectItemType = itemType;
			m_selectGuid = guid;
			m_selectItemId = itemId;
			m_selectIndex = index;
			RefreshGridSelectState();
		}
	}

	private void RefreshGridSelectState()
	{
		if (m_allGridData == null)
		{
			return;
		}
		for (int i = 0; i < m_allGridData.Count; i++)
		{
			CellBasicItemParams cellBasicItemParams = m_allGridData.get_Item(i);
			if (cellBasicItemParams != null)
			{
				cellBasicItemParams.bSel = IsSameSelectTarget(cellBasicItemParams.guid, cellBasicItemParams.itemId, m_selectGuid, m_selectItemId);
			}
		}
	}

	private void SelectFirstValidGridCell()
	{
		if (m_allGridData == null)
		{
			return;
		}
		for (int i = 0; i < m_allGridData.Count; i++)
		{
			CellBasicItemParams cellBasicItemParams = m_allGridData.get_Item(i);
			if (IsValidGridCell(cellBasicItemParams))
			{
				m_selectIndex = i;
				m_selectItemType = cellBasicItemParams.itemType;
				m_selectGuid = cellBasicItemParams.guid;
				m_selectItemId = cellBasicItemParams.itemId;
				return;
			}
		}
		m_selectItemType = 0;
		m_selectGuid = 0uL;
		m_selectItemId = 0;
		m_selectIndex = -1;
	}

	private static bool IsValidGridCell(CellBasicItemParams cellData)
	{
		if (cellData != null)
		{
			return cellData.itemId > 0;
		}
		return false;
	}

	private bool HasValidSelection()
	{
		if (m_selectItemId <= 0)
		{
			return m_selectGuid != 0;
		}
		return true;
	}

	private static bool IsSameSelectTarget(ulong cellGuid, int cellItemId, ulong selectGuid, int selectItemId)
	{
		if (selectItemId <= 0 && selectGuid == 0L)
		{
			return false;
		}
		if (selectGuid != 0 && cellGuid != 0)
		{
			return cellGuid == selectGuid;
		}
		if (selectItemId > 0)
		{
			return cellItemId == selectItemId;
		}
		return false;
	}

	public void SwitchToBagType(int bagType)
	{
		if (bagType > 0 && bagType != m_selectBagType)
		{
			m_selectBagType = bagType;
			m_selectSubType = -1;
			m_firstTabData.Clear();
			initMenu();
			updateBagListData();
			refreshUI();
		}
	}

	private void initMenu()
	{
		LuaTable tpl = LuaShitManager.GetTpl("getCommonItemBagTypeTpl");
		LuaTable luaTable = tpl.DoFunc<LuaTable>("getSortTplList");
		int t = 1;
		int num = 0;
		int length = luaTable.Length;
		for (int i = 1; i <= length; i++)
		{
			LuaTable t2 = luaTable.Get<LuaTable>(i);
			LuaTable luaTable2 = tpl.DoFunc<LuaTable, LuaTable>("getUnlockCondition", t2);
			LuaTable table = LuaShitManager.GetTable("L_ConditionManager");
			if (table != null && luaTable2 != null && table.DoFunc<LuaTable, bool>("singleIsComplete", luaTable2))
			{
				num++;
				int num2 = tpl.DoFunc<LuaTable, int>("getId", t2);
				if (m_selectBagType == num2)
				{
					t = num;
				}
				if (num == 1 && m_selectBagType == -1)
				{
					m_selectBagType = num2;
					t = 1;
				}
				int item = tpl.DoFunc<LuaTable, int>("getTabId", t2);
				m_firstTabData.Add(item);
			}
		}
		LuaTable luaTable3 = LuaManager.GetLuaEnv().NewTable();
		for (int j = 0; j < m_firstTabData.Count; j++)
		{
			luaTable3.Set(j + 1, m_firstTabData.get_Item(j));
		}
		LuaTable luaTable4 = LuaManager.GetLuaEnv().NewTable();
		for (int k = 0; k < m_firstTabData.Count; k++)
		{
			if (m_firstTabData.get_Item(k) == 1003 || m_firstTabData.get_Item(k) == 1004)
			{
				luaTable4.Set(k + 1, AzurWorld.BagMgr.IsHasLimitItembyType(TDCommonItemBagTypeTable.getIdByTabId(m_firstTabData.get_Item(k))));
			}
			else
			{
				luaTable4.Set(k + 1, value: false);
			}
		}
		m_firstTabModule.scriptObject.DoAction<LuaTable, Action<int>, int, object, LuaTable>("setData", luaTable3, (int tab) =>
		{
			int idByTabId = TDCommonItemBagTypeTable.getIdByTabId(tab);
			if (idByTabId != m_selectBagType)
			{
				ClearCurrentBagEquipRedDots();
				m_selectBagType = idByTabId;
				m_selectSubType = -1;
				updateSubMenuType();
				updateBagListData();
				refreshUI();
				ResetBagFocusAfterTabChange();
				if (m_anim != null)
				{
					m_anim.Stop();
					m_anim.Play("anim_bag_change");
				}
				AudioManager.Play("Play_SFX_System_UI_Bag_Tab_Click");
			}
		}, t, null, luaTable4);
		updateSubMenuType();
	}

	private void initSubMenuType()
	{
		m_subTabData = TDCommonItemBagTypeTable.getSubTypeById(m_selectBagType);
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		if (m_subTabData != null)
		{
			for (int i = 0; i < m_subTabData.Count; i++)
			{
				luaTable.Set(i + 1, m_subTabData.get_Item(i));
			}
		}
		bool flag = m_subTabData != null && m_subTabData.Count > 0;
		if (!flag)
		{
			m_selectSubType = -1;
		}
		else if (m_selectSubType == -1)
		{
			m_selectSubType = m_subTabData.get_Item(0);
		}
		m_goSubMenuType.Value = flag;
		int t = 1;
		if (!flag)
		{
			return;
		}
		int count = m_subTabData.Count;
		for (int j = 0; j < count; j++)
		{
			if (m_subTabData.get_Item(j) == m_selectSubType)
			{
				t = j + 1;
				break;
			}
		}
		LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
		for (int k = 0; k < count; k++)
		{
			if (m_selectBagType == 3 || m_selectBagType == 4)
			{
				luaTable2.Set(k + 1, AzurWorld.BagMgr.IsHasLimitItembyType(m_selectBagType, m_subTabData.get_Item(k)));
			}
			else
			{
				luaTable2.Set(k + 1, value: false);
			}
		}
		m_subTabModule.scriptObject.DoAction<LuaTable, Action<int>, int, object, bool, LuaTable>("setData", luaTable, (int tab) =>
		{
			if (m_selectSubType != tab)
			{
				ClearCurrentBagEquipRedDots();
				resetSelectData();
				m_selectSubType = ((tab < 0) ? (-1) : tab);
				updateBagListData();
				refreshUI();
				ResetBagFocusAfterTabChange();
				m_aniPageBag.Stop();
				m_aniPageBag.Play("anim_bag_change_ZB");
			}
		}, t, null, t5: true, luaTable2);
	}

	public void refreshTabLimit()
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		for (int i = 0; i < m_firstTabData.Count; i++)
		{
			if (m_firstTabData.get_Item(i) == 1003 || m_firstTabData.get_Item(i) == 1004)
			{
				luaTable.Set(i + 1, AzurWorld.BagMgr.IsHasLimitItembyType(TDCommonItemBagTypeTable.getIdByTabId(m_firstTabData.get_Item(i))));
			}
			else
			{
				luaTable.Set(i + 1, value: false);
			}
		}
		m_firstTabModule.scriptObject.DoAction("refreshLimitInfo", luaTable);
		LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
		for (int j = 0; j < m_subTabData.Count; j++)
		{
			if (m_selectBagType == 3 || m_selectBagType == 4)
			{
				luaTable2.Set(j + 1, AzurWorld.BagMgr.IsHasLimitItembyType(m_selectBagType, m_subTabData.get_Item(j)));
			}
			else
			{
				luaTable2.Set(j + 1, value: false);
			}
		}
		m_subTabModule.scriptObject.DoAction("refreshLimitInfo", luaTable2);
	}

	public void refreshNumLimit()
	{
		int numLimit = 0;
		if (m_numLimit != null && m_numLimit.TryGetValue(m_selectBagType, out var value))
		{
			numLimit = value;
		}
		bool needShowNumLimit = numLimit > 0;
		int hasNum = 0;
		if (!needShowNumLimit)
		{
			m_BagNumBottomDynamicModule.SetCurrentModule(null);
			m_bottomTransform.localScale = Vector3.zero;
			m_bottomLayoutEle.ignoreLayout = true;
			return;
		}
		if (m_selectBagType == 2)
		{
			hasNum = AzurWorld.AccessoryMgr.getAccessoryTotalNum();
		}
		else if (m_selectBagType == 1)
		{
			hasNum = AzurWorld.SoulEssenceMgr.getSoulEssenceListCount();
		}
		else if (m_selectBagType == 6)
		{
			LuaTable table = LuaShitManager.GetTable("L_PetStore");
			if (table != null)
			{
				hasNum = table.DoFunc<int>("getUnhatchEggNum");
			}
		}
		m_bottomTransform.localScale = Vector3.one;
		m_bottomLayoutEle.ignoreLayout = false;
		m_BagNumBottomDynamicModule.SetCurrentModuleByKey(this, "ModuleBagNumBottom", ELPrefabLoadType.ForceSync, (ModuleBagNumBottom module) =>
		{
			if (module != null)
			{
				ModuleBagNumBottomParams data = new ModuleBagNumBottomParams
				{
					needShowNumLimit = needShowNumLimit,
					hasNum = hasNum,
					numLimit = numLimit,
					showSmelt = (m_selectBagType == 2),
					showDecompose = (m_selectBagType == 1)
				};
				module.refreshLimit(data);
			}
		});
	}

	public void updateTip()
	{
		m_goBagTip.Value = true;
		if (m_selectBagType > 0 && m_selectItemId > 0)
		{
			ModuleItemTipParams moduleItemTipParams = ClassManager.Get<ModuleItemTipParams>();
			moduleItemTipParams.itemId = m_selectItemId;
			moduleItemTipParams.guid = m_selectGuid;
			moduleItemTipParams.itemType = m_selectItemType;
			moduleItemTipParams.showExchangeView = true;
			ConfigureBagTipUseCallback(moduleItemTipParams);
			m_moduleBagtip.Value.InitModule(moduleItemTipParams);
			if (m_lastTipBagType < 0 || m_lastTipBagType != m_selectBagType)
			{
				m_moduleBagtip.Value.PlayTipInAnim();
				m_lastTipBagType = m_selectBagType;
				m_lastTipGuid = m_selectGuid;
			}
			else if (m_lastTipGuid != m_selectGuid)
			{
				m_moduleBagtip.Value.PlayTipChangeAnim();
				m_lastTipGuid = m_selectGuid;
			}
			RefreshButtonCuts();
		}
	}

	private void resetTipAnimState()
	{
		m_lastTipBagType = -1;
		m_lastTipGuid = 0uL;
	}

	private void ConfigureBagTipUseCallback(ModuleItemTipParams tipParams)
	{
		tipParams.setUseCallBack = null;
		if (tipParams.itemType != 3)
		{
			return;
		}
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(tipParams.itemId, showErrorTips: false);
		if (data.id == tipParams.itemId && data.useType == 14)
		{
			tipParams.setUseCallBack = () =>
			{
				UIManager.Close("PageBag");
			};
		}
	}

	public void onEvent_refreshBag(EBagEvent events, VarList varList)
	{
		if (!m_bShowExpireItems)
		{
			updateBagListData();
			refreshUI(keepScrollPosition: true);
			refreshTabLimit();
		}
	}

	public void onEvent_refreshScanState(EBagEvent events, VarList varList)
	{
		for (int i = 0; i < m_allGridData.Count; i++)
		{
			CellBasicItemParams cellBasicItemParams = m_allGridData.get_Item(i);
			if (cellBasicItemParams.itemId == varList.GetInt(0))
			{
				cellBasicItemParams.bUsing = !varList.GetBool(2);
			}
			if (cellBasicItemParams.itemId == varList.GetInt(1))
			{
				cellBasicItemParams.bUsing = varList.GetBool(2);
			}
		}
		foreach (CellBasicItem value in m_bagGridComp.GetCells().Values)
		{
			if (value.GetCellItemId() == varList.GetInt(0))
			{
				value.setScanUsingState(!varList.GetBool(2));
			}
			if (value.GetCellItemId() == varList.GetInt(1))
			{
				value.setScanUsingState(varList.GetBool(2));
			}
		}
		updateTip();
	}

	private void BindGamepadEvents()
	{
		UIPageAreaStateMachine.instance.AddKeyListener(name, "Default", EInputKeyType.ESubmit, OnSelectSource);
	}

	private void UnbindGamepadEvents()
	{
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "Default", EInputKeyType.ESubmit, OnSelectSource);
	}

	private void OnSelectSource(bool isPressed)
	{
		if (m_selectBagType > 0 && m_selectItemId > 0 && m_hasSource)
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "AreaSource");
		}
	}

	private void RefreshButtonCuts()
	{
		if (m_selectBagType > 0 && m_selectItemId > 0)
		{
			m_bottomInfoArgs.moduleOrPageName = name;
			m_hasSource = HasSource();
			if ((bool)inputActionBinding)
			{
				inputActionBinding.SetBottomCutsGroupInitName(m_hasSource ? "GroupDetail" : "GroupNormal", "Default", bDispatchEvent: true);
			}
		}
	}

	private bool HasSource()
	{
		bool flag = false;
		switch (m_selectItemType)
		{
		case 15:
		{
			flag |= AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(71);
			bool flag4 = flag;
			List<int> wayList = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(m_selectItemId).GetWayList();
			flag = flag4 & (wayList != null && wayList.Count > 0);
			break;
		}
		case 3:
		{
			flag |= AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(71);
			bool flag3 = flag;
			List<int> wayList = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(m_selectItemId).GetWayList();
			flag = flag3 & (wayList != null && wayList.Count > 0);
			break;
		}
		case 24:
		{
			flag |= AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(71);
			bool flag2 = flag;
			List<int> wayList = TDBaseTable<TDCollectionToolTable, TDCollectionTool, int>.GetData(m_selectItemId).GetWayList();
			flag = flag2 & (wayList != null && wayList.Count > 0);
			break;
		}
		}
		return flag;
	}
}
