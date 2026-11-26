using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageHomeBag")]
public class PageHomeBag : Page, ICheckable, IEscSystem, IUISystem
{
	private struct HomeBagGridItem
	{
		public int BuildId;

		public int BuildLevel;

		public int ItemId;

		public int Num;
	}

	private enum DragAreaType
	{
		Belt = 1,
		Bag
	}

	private enum GamepadOperationType
	{
		Normal,
		BagReplace,
		BeltChoose,
		BeltReplace
	}

	protected const string TXT_TITLE = "txt_title";

	protected const string GRID_BAG_WRAP = "grid_bag_wrap";

	protected const string ENABLED_SCROLL_BAG = "enabled_scrollBag";

	protected const string VERTICAL_NORMALIZED_POSITION = "verticalNormalizedPosition";

	protected const string ACTIVE_EMPTY = "active_empty";

	protected const string TXT_EMPTY = "txt_empty";

	protected const string ACTIVE_BUILD_INFO = "active_buildInfo";

	protected const string ACTIVE_SEED_INFO = "active_seedInfo";

	protected const string MODULE_BUILD_INFO = "module_buildInfo";

	protected const string MODULE_CROP_INFO = "module_cropInfo";

	protected const string MODULE_BELT = "module_belt";

	protected const string IMG_DRAG = "img_drag";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LGridViewBinderModuleWrap<CellBasicItem> m_gridBagWrap;

	protected LGridViewBinderWrapBool m_enabledScrollBag;

	protected LGridViewBinderWrapFloat m_verticalNormalizedPosition;

	protected GameObjectBinderWrapBool m_activeEmpty;

	protected LTextMeshProUGUIBinderWrap<string> m_txtEmpty;

	protected GameObjectBinderWrapBool m_activeBuildInfo;

	protected GameObjectBinderWrapBool m_activeSeedInfo;

	protected UIBindingBinderWrap<ModuleHomeBagBuildInfo> m_moduleBuildInfo;

	protected UIBindingBinderWrap<ModuleHomeBagCropInfo> m_moduleCropInfo;

	protected UIBindingBinderWrap<ModuleHomeBeltPlatform> m_moduleBelt;

	protected LImageBinderWrap<string> m_imgDrag;

	protected const string INPUT_BINDING = "input_binding";

	protected const string NAV_BINDING = "nav_binding";

	protected const string GRID_BAG = "grid_bag";

	protected const string RECT_CONTENT = "rect_content";

	protected const string RECT_DRAG = "rect_drag";

	protected UIInputActionBinding m_inputBinding;

	protected UINavigationBinding m_navBinding;

	protected LGridView m_gridBag;

	protected RectTransform m_rectContent;

	protected RectTransform m_rectDrag;

	public static readonly string PageName = "pageHomeBag";

	private HomeShortcutBarType m_beltType = HomeShortcutBarType.HsbtBuild;

	private readonly List<HomeBagGridItem> m_bagItems = new List<HomeBagGridItem>();

	private readonly List<HomeBagBuildLevelCount> m_sortedLevelCounts = new List<HomeBagBuildLevelCount>();

	private int m_selectIndex;

	private HomeBagGridItem? m_lastTarget;

	private bool m_firstInit = true;

	private bool m_gridOnAddRegistered;

	private const float BAG_SCROLL_SPEED = 3000f;

	private TimerComponent m_timer;

	private HomeStore m_homeStore;

	private IEventDispatcher<EBagEvent>.Listener m_onBagChange;

	private IEventDispatcher<EHomeStoreEvent>.Listener m_onRefreshBuildingBag;

	private bool m_isLongDrag;

	private bool m_isDragging;

	private DragAreaType m_holdType;

	private int m_holdId;

	private ScreenTouch.TouchHandler m_onUIClickHandle;

	private ScreenTouch.TouchHandler m_onUIDragHandle;

	private ScreenTouch.TouchHandler m_onUIDragEndHandle;

	private ScreenTouch.TouchHandler m_onUILongTapStartHandle;

	private ScreenTouch.TouchHandler m_onUILongTapEndHandle;

	private bool m_isFocusBelt;

	private GamepadOperationType m_gamepadOperationType;

	private int m_beltSelectedIdx;

	private int m_bagSelectedIdx;

	private CellIconHomeBelt m_beltCell;

	private CellBasicItem m_bagCell;

	private string m_grpName;

	private int m_tmpIdx;

	private bool m_gamepadBound;

	private const string AREA_BELT = "AreaBelt";

	private const string AREA_BELT_MOBILE = "AreaBeltMobile";

	private const string AREA_BAG = "AreaBag";

	public override void BindComponent()
	{
		base.BindComponent();
		m_inputBinding = bind.GetComponent<UIInputActionBinding>("input_binding");
		m_navBinding = bind.GetComponent<UINavigationBinding>("nav_binding");
		m_gridBag = bind.GetComponent<LGridView>("grid_bag");
		m_rectContent = bind.GetComponent<RectTransform>("rect_content");
		m_rectDrag = bind.GetComponent<RectTransform>("rect_drag");
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_gridBagWrap = new LGridViewBinderModuleWrap<CellBasicItem>("grid_bag_wrap", bind, this);
		m_enabledScrollBag = new LGridViewBinderWrapBool("enabled_scrollBag", bind);
		m_verticalNormalizedPosition = new LGridViewBinderWrapFloat("verticalNormalizedPosition", bind);
		m_activeEmpty = new GameObjectBinderWrapBool("active_empty", bind);
		m_txtEmpty = new LTextMeshProUGUIBinderWrap<string>("txt_empty", bind);
		m_activeBuildInfo = new GameObjectBinderWrapBool("active_buildInfo", bind);
		m_activeSeedInfo = new GameObjectBinderWrapBool("active_seedInfo", bind);
		m_moduleBuildInfo = new UIBindingBinderWrap<ModuleHomeBagBuildInfo>("module_buildInfo", bind, this);
		m_moduleCropInfo = new UIBindingBinderWrap<ModuleHomeBagCropInfo>("module_cropInfo", bind, this);
		m_moduleBelt = new UIBindingBinderWrap<ModuleHomeBeltPlatform>("module_belt", bind, this);
		m_imgDrag = new LImageBinderWrap<string>("img_drag", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_gridBagWrap.Dispose();
		m_moduleBuildInfo.Dispose();
		m_moduleCropInfo.Dispose();
		m_moduleBelt.Dispose();
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		EndDrag();
		m_homeStore = HomeStore.GetStore();
		m_bagItems.Clear();
		ConfigTouch(register: true);
		m_onBagChange = (EBagEvent _, VarList __) =>
		{
			RefreshView();
		};
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.BagChange, m_onBagChange);
		m_onRefreshBuildingBag = (EHomeStoreEvent _, VarList __) =>
		{
			RefreshView();
		};
		m_homeStore.RegisterEvent(EHomeStoreEvent.RefreshBuildingBag, m_onRefreshBuildingBag);
		ResolveBeltType();
		m_firstInit = true;
	}

	public override void OnShow()
	{
		base.OnShow();
		m_isLongDrag = false;
		m_isDragging = false;
		RegisterGamepadShortcuts();
		m_moduleBelt.Value.TryRegisterShortCut(ModuleHomeBeltPlatform.ECtrlShortCutSource.PageHomeBag);
		OnSelectTabId(m_beltType);
		ResetGamepadParams();
	}

	public override void OnHide()
	{
		base.OnHide();
		m_moduleBelt.Value.TryUnRegisterShortCut(ModuleHomeBeltPlatform.ECtrlShortCutSource.PageHomeBag);
		UnregisterGamepadShortcuts();
	}

	public override void OnClose()
	{
		ConfigTouch(register: false);
		m_isLongDrag = false;
		m_isDragging = false;
		if (m_onBagChange != null)
		{
			EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.BagChange, m_onBagChange);
		}
		if (m_homeStore != null && m_onRefreshBuildingBag != null)
		{
			m_homeStore.UnregisterEvent(EHomeStoreEvent.RefreshBuildingBag, m_onRefreshBuildingBag);
		}
		m_timer?.RemoveTimer("homeBagFirstRefresh");
		m_timer?.RemoveTimer("homeBagRefreshBottomInfo");
		base.OnClose();
	}

	public bool Check(UIOptions options)
	{
		bool flag = AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(703);
		AzurWorld.HomeMgr.BlockModule.GetInteractBlockIdAndGridIdWithPlayerByOffset(out var blockId, out var _);
		TDHomeBlock data = TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetData((int)blockId);
		if (data.id != 0 && data.blockType == 0)
		{
			return HomeUtil.GetIsBlockUnlock((int)blockId) & flag;
		}
		return false;
	}

	public void OnEsc()
	{
		if (InputManager.IsEnableGamePad && (m_gamepadOperationType != GamepadOperationType.Normal || m_isFocusBelt))
		{
			HandleGamepadEsc();
		}
		else
		{
			UIManager.Close(PageName);
		}
	}

	private void ResolveBeltType()
	{
		uint currentInteractBuildGuid = AzurWorld.HomeMgr.GetCurrentInteractBuildGuid();
		int valueOrDefault = (AzurWorld.HomeMgr.GetHomeBuild(currentInteractBuildGuid)?.GetStoreData()?.GetGroupConfig().type).GetValueOrDefault();
		bool flag = valueOrDefault == 15 || valueOrDefault == 19;
		m_beltType = ((!flag) ? HomeShortcutBarType.HsbtBuild : HomeShortcutBarType.HsbtCrop);
	}

	private void OnSelectTabId(HomeShortcutBarType tabId)
	{
		m_beltType = tabId;
		m_selectIndex = -1;
		RefreshView();
		m_verticalNormalizedPosition.Value = 1f;
	}

	private void RefreshView()
	{
		m_txtTitle.Value = ((m_beltType == HomeShortcutBarType.HsbtBuild) ? TDWordsTable.GetValue("notice_homeProduction_14") : TDWordsTable.GetValue("notice_homeProduction_15"));
		BuildBagItemList();
		RefreshBagGrid();
		RefreshBeltModule();
		RefreshSelect();
		if (m_firstInit)
		{
			m_firstInit = false;
			m_timer.AddTimerOnce("homeBagFirstRefresh", (float _) =>
			{
				RefreshView();
			}, 0f);
		}
	}

	private void BuildBagItemList()
	{
		m_bagItems.Clear();
		if (m_beltType == HomeShortcutBarType.HsbtBuild)
		{
			foreach (KeyValuePair<int, HomeBagBuildData> allHomeBagBuildDatum in m_homeStore.GetAllHomeBagBuildData())
			{
				HomeBagBuildData value = allHomeBagBuildDatum.Value;
				if (value.IsValid)
				{
					int num = value.TotalNum - value.UsedNum;
					if (num > 0)
					{
						int stackNum = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(allHomeBagBuildDatum.Key).stackNum;
						if (value.LevelCounts != null && value.LevelCounts.Count > 0)
						{
							m_sortedLevelCounts.Clear();
							m_sortedLevelCounts.AddRange(value.LevelCounts);
							m_sortedLevelCounts.Sort((HomeBagBuildLevelCount a, HomeBagBuildLevelCount b) => b.Level.CompareTo(a.Level));
							for (int num2 = 0; num2 < m_sortedLevelCounts.Count; num2++)
							{
								HomeBagBuildLevelCount homeBagBuildLevelCount = m_sortedLevelCounts.get_Item(num2);
								AddBuildGridItems(allHomeBagBuildDatum.Key, homeBagBuildLevelCount.Level, homeBagBuildLevelCount.Count, stackNum);
							}
						}
						else
						{
							AddBuildGridItems(allHomeBagBuildDatum.Key, 0, num, stackNum);
						}
					}
				}
			}
			return;
		}
		foreach (KeyValuePair<int, BagManager.BagItemData> item in AzurWorld.BagMgr.getAllItem())
		{
			int key = item.Key;
			if (!IsSeedItem(key))
			{
				continue;
			}
			List<int> stackCommonItemData = AzurWorld.BagMgr.GetStackCommonItemData(key);
			for (int num3 = 0; num3 < stackCommonItemData.Count; num3++)
			{
				int num4 = stackCommonItemData.get_Item(num3);
				if (num4 > 0)
				{
					m_bagItems.Add(new HomeBagGridItem
					{
						ItemId = key,
						Num = num4
					});
				}
			}
		}
	}

	private void AddBuildGridItems(int buildId, int buildLevel, int num, int stackNum)
	{
		if (num <= 0)
		{
			return;
		}
		if (stackNum <= 0)
		{
			m_bagItems.Add(new HomeBagGridItem
			{
				BuildId = buildId,
				BuildLevel = buildLevel,
				Num = num
			});
			return;
		}
		while (num > 0)
		{
			m_bagItems.Add(new HomeBagGridItem
			{
				BuildId = buildId,
				BuildLevel = buildLevel,
				Num = Math.Min(stackNum, num)
			});
			num -= stackNum;
		}
	}

	private static bool IsSeedItem(int itemId)
	{
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId);
		if (data.id == 0)
		{
			return false;
		}
		if (data.type != 310)
		{
			return false;
		}
		return TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData(data.subId).id != 0;
	}

	private void RefreshBagGrid()
	{
		int num = (AppConfigManager.IsPcPlatformForUI ? 9 : 8);
		int num2 = Math.Max((int)Math.Ceiling((float)m_bagItems.Count / (float)num) * num, num * 6);
		if (!m_gridOnAddRegistered)
		{
			m_gridOnAddRegistered = true;
			m_gridBagWrap.SetOnAddAction(OnGridBagAdd);
		}
		if (m_gridBagWrap.Count != num2)
		{
			m_gridBagWrap.Count = num2;
			if (m_gridBag != null)
			{
				m_gridBag.NavigationNum = m_bagItems.Count;
			}
		}
		for (int i = 0; i < num2; i++)
		{
			if (m_gridBagWrap.ModuleTable.TryGetCell(i, out var cell))
			{
				RefreshBagCell(cell, i);
			}
		}
	}

	private void OnGridBagAdd(GameObject go, int index, bool isReload, CellBasicItem cell)
	{
		RefreshBagCell(cell, index);
	}

	private void RefreshBagCell(CellBasicItem cell, int index)
	{
		if (index < 0 || index >= m_bagItems.Count)
		{
			CellBasicItemParams data = new CellBasicItemParams
			{
				itemType = 0
			};
			cell.SetDataContent(data, index);
			cell.SetQualityLineActive(m_beltType == HomeShortcutBarType.HsbtBuild);
			cell.setSel(active: false);
			return;
		}
		HomeBagGridItem homeBagGridItem = m_bagItems.get_Item(index);
		CellBasicItemParams cellBasicItemParams = new CellBasicItemParams
		{
			noTip = true,
			qualityLineActive = (m_beltType == HomeShortcutBarType.HsbtBuild)
		};
		int captureIndex = index;
		cellBasicItemParams.callback = (CellBasicItemParams _) =>
		{
			OnSelectItem(captureIndex);
		};
		if (homeBagGridItem.ItemId > 0)
		{
			cellBasicItemParams.itemType = 3;
			cellBasicItemParams.itemId = homeBagGridItem.ItemId;
			cellBasicItemParams.itemNum = homeBagGridItem.Num;
		}
		else if (homeBagGridItem.BuildId > 0)
		{
			cellBasicItemParams.itemType = 13;
			cellBasicItemParams.itemId = homeBagGridItem.BuildId;
			cellBasicItemParams.itemNum = homeBagGridItem.Num;
		}
		cell.SetDataContent(cellBasicItemParams, index);
		cell.setSel(m_selectIndex == index);
	}

	private void RefreshBeltModule()
	{
		ModuleHomeBeltPlatform value = m_moduleBelt.Value;
		if (value != null)
		{
			ModuleHomeBeltPlatformSetBeltParams moduleHomeBeltPlatformSetBeltParams = ClassManager.Get<ModuleHomeBeltPlatformSetBeltParams>();
			moduleHomeBeltPlatformSetBeltParams.OnClickCell = (int _, int __) =>
			{
				OnBeltClick();
			};
			value.SetBelt(m_beltType, isCanSelect: false, isGamepadCanSelect: false, moduleHomeBeltPlatformSetBeltParams);
			value.ShowForEmbeddedPage();
		}
	}

	private void OnBeltClick()
	{
		EndDrag();
	}

	private void OnSelectItem(int index)
	{
		if (index < 0 || index >= m_bagItems.Count)
		{
			return;
		}
		if (InputManager.IsEnableGamePad && m_gridBag != null && index < m_gridBag.contentConstraintCount)
		{
			float num = 0f;
			if (m_gridBagWrap.ModuleTable.TryGetCell(index, out var cell))
			{
				RectTransform rectTransform = cell.gameObject.transform as RectTransform;
				if (rectTransform != null)
				{
					num = Mathf.Abs(rectTransform.rect.height * (1f - rectTransform.localScale.y) * 0.5f);
				}
			}
			m_gridBag.ScrollToCell(index, 3000f, num, LScrollRect.SnapAlign.Start, null, num);
		}
		if (m_selectIndex != index)
		{
			m_selectIndex = index;
			RefreshSelect(forceAni: true);
		}
	}

	private void RefreshSelect(bool forceAni = false)
	{
		if (m_selectIndex < 0 && m_bagItems.Count > 0)
		{
			m_selectIndex = 0;
		}
		m_activeEmpty.Value = m_selectIndex < 0;
		m_txtEmpty.Value = ((m_beltType == HomeShortcutBarType.HsbtBuild) ? TDWordsTable.GetValue("notice_homeProduction_16") : TDWordsTable.GetValue("notice_homeProduction_17"));
		int count = m_gridBagWrap.Count;
		for (int i = 0; i < count; i++)
		{
			if (m_gridBagWrap.ModuleTable.TryGetCell(i, out var cell))
			{
				cell.setSel(m_selectIndex >= 0 && m_selectIndex == cell.m_index && m_selectIndex < m_bagItems.Count);
			}
		}
		HomeBagGridItem? lastTarget = ((m_selectIndex >= 0 && m_selectIndex < m_bagItems.Count) ? new HomeBagGridItem?(m_bagItems.get_Item(m_selectIndex)) : ((HomeBagGridItem?)null));
		m_activeBuildInfo.Value = lastTarget.HasValue && m_beltType == HomeShortcutBarType.HsbtBuild;
		m_activeSeedInfo.Value = lastTarget.HasValue && m_beltType == HomeShortcutBarType.HsbtCrop;
		if (lastTarget.HasValue)
		{
			bool isIn = !m_lastTarget.HasValue;
			HomeBagGridItem value = lastTarget.Value;
			if (m_beltType == HomeShortcutBarType.HsbtBuild)
			{
				m_moduleBuildInfo.Value?.SetBuildId(value.BuildId, value.BuildLevel, isIn, forceAni);
			}
			else
			{
				m_moduleCropInfo.Value?.SetSeedId(value.ItemId, isIn, forceAni);
			}
		}
		m_lastTarget = lastTarget;
	}

	private void ConfigTouch(bool register)
	{
		if (register)
		{
			if (m_onUIClickHandle == null)
			{
				m_onUIClickHandle = OnUIClickHandle;
			}
			if (m_onUIDragHandle == null)
			{
				m_onUIDragHandle = OnUIDragHandle;
			}
			if (m_onUIDragEndHandle == null)
			{
				m_onUIDragEndHandle = OnUIDragEndHandle;
			}
			if (m_onUILongTapStartHandle == null)
			{
				m_onUILongTapStartHandle = OnUILongTapStart;
			}
			if (m_onUILongTapEndHandle == null)
			{
				m_onUILongTapEndHandle = OnUILongTapEnd;
			}
			ScreenTouch.OnUI_Click += m_onUIClickHandle;
			ScreenTouch.OnUI_Drag += m_onUIDragHandle;
			ScreenTouch.OnUI_DragEnd += m_onUIDragEndHandle;
			ScreenTouch.OnUI_LongTapStart += m_onUILongTapStartHandle;
			ScreenTouch.OnUI_LongTapEnd += m_onUILongTapEndHandle;
		}
		else
		{
			if (m_onUIClickHandle != null)
			{
				ScreenTouch.OnUI_Click -= m_onUIClickHandle;
			}
			if (m_onUIDragHandle != null)
			{
				ScreenTouch.OnUI_Drag -= m_onUIDragHandle;
			}
			if (m_onUIDragEndHandle != null)
			{
				ScreenTouch.OnUI_DragEnd -= m_onUIDragEndHandle;
			}
			if (m_onUILongTapStartHandle != null)
			{
				ScreenTouch.OnUI_LongTapStart -= m_onUILongTapStartHandle;
			}
			if (m_onUILongTapEndHandle != null)
			{
				ScreenTouch.OnUI_LongTapEnd -= m_onUILongTapEndHandle;
			}
		}
	}

	private void EndDrag()
	{
		if (!InputManager.IsEnableGamePad)
		{
			m_holdType = (DragAreaType)0;
			m_holdId = 0;
			m_rectDrag.gameObject.ActiveTrans(isActive: false);
			m_enabledScrollBag.Value = true;
		}
	}

	private (DragAreaType type, int id) GetHoldInfo(GameObject go, bool beltTarget)
	{
		if (beltTarget)
		{
			ModuleHomeBeltPlatform value = m_moduleBelt.Value;
			if (value == null)
			{
				return (type: (DragAreaType)0, id: 0);
			}
			int num = value.CheckRaycastGo(go);
			if (num > 0)
			{
				return (type: DragAreaType.Belt, id: num);
			}
		}
		else
		{
			int count = m_gridBagWrap.Count;
			for (int i = 0; i < count; i++)
			{
				if (m_gridBagWrap.ModuleTable.TryGetCell(i, out var cell) && cell.GetRaycastGo() == go)
				{
					return (type: DragAreaType.Bag, id: cell.m_index);
				}
			}
		}
		return (type: (DragAreaType)0, id: 0);
	}

	private void OnUILongTapStart(Gesture gesture)
	{
		if (m_isLongDrag)
		{
			return;
		}
		var (dragAreaType, num) = GetHoldInfo(gesture.go, beltTarget: false);
		switch (dragAreaType)
		{
		case (DragAreaType)0:
			return;
		case DragAreaType.Bag:
			if (num < 0 || num >= m_bagItems.Count)
			{
				return;
			}
			break;
		}
		int[] beltItems = m_homeStore.GetBeltItems(m_beltType);
		if ((dragAreaType == DragAreaType.Belt && (num <= 0 || num >= beltItems.Length || beltItems[num] == 0)) || !ScreenPointToLocal(gesture.position, out var localPos))
		{
			return;
		}
		m_holdType = dragAreaType;
		m_holdId = num;
		if (dragAreaType == DragAreaType.Bag)
		{
			OnSelectItem(num);
			HomeBagGridItem homeBagGridItem = m_bagItems.get_Item(num);
			if (m_beltType == HomeShortcutBarType.HsbtBuild)
			{
				m_imgDrag.Value = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(homeBagGridItem.BuildId).GetBuildIcon();
			}
			else
			{
				ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(3, homeBagGridItem.ItemId);
				m_imgDrag.Value = itemConfig.icon;
			}
			m_rectDrag.gameObject.ActiveTrans(isActive: true);
			m_rectDrag.SetAnchoredPosition(localPos.x, localPos.y);
		}
		m_enabledScrollBag.Value = false;
		m_isLongDrag = true;
	}

	private void OnUILongTapEnd(Gesture gesture)
	{
		OnUIDragEndHandle(gesture);
	}

	private void OnUIClickHandle(Gesture gesture)
	{
		EndDrag();
	}

	private void OnUIDragHandle(Gesture gesture)
	{
		if (m_isLongDrag && ScreenPointToLocal(gesture.position, out var localPos))
		{
			m_rectDrag.SetAnchoredPosition(localPos.x, localPos.y);
		}
	}

	private void OnUIDragEndHandle(Gesture gesture)
	{
		if (m_isLongDrag)
		{
			m_isLongDrag = false;
			GameObject currentFirstPickedUIElement = gesture.GetCurrentFirstPickedUIElement();
			if (m_holdType != 0)
			{
				var (toType, toId) = GetHoldInfo(currentFirstPickedUIElement, beltTarget: true);
				HandleDragEffect(m_holdType, m_holdId, toType, toId);
			}
			EndDrag();
		}
	}

	private void HandleDragEffect(DragAreaType fromType, int fromId, DragAreaType toType, int toId, Action callback = null)
	{
		int[] array = m_homeStore.CloneBeltItems(m_beltType);
		switch (fromType)
		{
		case DragAreaType.Belt:
			if (toType == DragAreaType.Belt && toId > 0)
			{
				SwapBeltSlot(array, fromId, toId);
			}
			else
			{
				SetBeltSlot(array, fromId, 0);
			}
			break;
		case DragAreaType.Bag:
		{
			if (toType != DragAreaType.Belt || toId <= 0)
			{
				break;
			}
			int num = 0;
			if (fromId >= 0 && fromId < m_bagItems.Count)
			{
				HomeBagGridItem homeBagGridItem = m_bagItems.get_Item(fromId);
				num = ((m_beltType == HomeShortcutBarType.HsbtBuild) ? homeBagGridItem.BuildId : homeBagGridItem.ItemId);
			}
			for (int i = 1; i < array.Length; i++)
			{
				if (array[i] == num)
				{
					array[i] = 0;
				}
			}
			SetBeltSlot(array, toId, num);
			break;
		}
		}
		m_homeStore.ReqChangeBelt(m_beltType, array, callback);
	}

	private static void SwapBeltSlot(int[] beltIds, int fromId, int toId)
	{
		int beltSlot = GetBeltSlot(beltIds, fromId);
		int beltSlot2 = GetBeltSlot(beltIds, toId);
		SetBeltSlot(beltIds, fromId, beltSlot2);
		SetBeltSlot(beltIds, toId, beltSlot);
	}

	private static int GetBeltSlot(int[] beltIds, int slotId)
	{
		if (slotId <= 0 || slotId >= beltIds.Length)
		{
			return 0;
		}
		return beltIds[slotId];
	}

	private static void SetBeltSlot(int[] beltIds, int slotId, int value)
	{
		if (slotId > 0 && slotId < beltIds.Length)
		{
			beltIds[slotId] = value;
		}
	}

	private bool ScreenPointToLocal(Vector2 screenPos, out Vector2 localPos)
	{
		return RectTransformUtility.ScreenPointToLocalPointInRectangle(m_rectContent, screenPos, CameraManager.uiCamera, out localPos);
	}

	private void RegisterGamepadShortcuts()
	{
		if (!m_gamepadBound)
		{
			m_gamepadBound = true;
			InputManager.SetGamepadUIInputMap(PageName, isEnable: true);
			InputManager.AddAxisListener(InputManager.EInputAxisType.ENavigate, OnNavigate);
			InputManager.AddKeyListener(EInputKeyType.EItemBarPrevPage, OnItemBarPrevPage);
			InputManager.AddKeyListener(EInputKeyType.EItemBarNextPage, OnItemBarNextPage);
			InputManager.AddKeyListener(EInputKeyType.EItemBarPrevItem, OnItemBarPrevItem);
			InputManager.AddKeyListener(EInputKeyType.EItemBarNextItem, OnItemBarNextItem);
			InputManager.AddKeyListener(EInputKeyType.EPageHomeBagSwitchArea, OnSwitchArea);
			InputManager.AddKeyListener(EInputKeyType.EPageHomeBagPlace, OnPlace);
			InputManager.AddKeyListener(EInputKeyType.ESubmit, OnSubmit);
		}
	}

	private void UnregisterGamepadShortcuts()
	{
		if (m_gamepadBound)
		{
			m_gamepadBound = false;
			InputManager.SetGamepadUIInputMap(PageName, isEnable: false);
			InputManager.RemoveAxisListener(InputManager.EInputAxisType.ENavigate, OnNavigate);
			InputManager.RemoveKeyListener(EInputKeyType.EItemBarPrevPage, OnItemBarPrevPage);
			InputManager.RemoveKeyListener(EInputKeyType.EItemBarNextPage, OnItemBarNextPage);
			InputManager.RemoveKeyListener(EInputKeyType.EItemBarPrevItem, OnItemBarPrevItem);
			InputManager.RemoveKeyListener(EInputKeyType.EItemBarNextItem, OnItemBarNextItem);
			InputManager.RemoveKeyListener(EInputKeyType.EPageHomeBagSwitchArea, OnSwitchArea);
			InputManager.RemoveKeyListener(EInputKeyType.EPageHomeBagPlace, OnPlace);
			InputManager.RemoveKeyListener(EInputKeyType.ESubmit, OnSubmit);
		}
	}

	private void ResetGamepadParams()
	{
		m_isFocusBelt = false;
		m_gamepadOperationType = GamepadOperationType.Normal;
		m_bagSelectedIdx = -1;
	}

	private bool CheckIsGamepad()
	{
		if (!InputManager.IsEnableGamePad)
		{
			ResetGamepadParams();
		}
		return InputManager.IsEnableGamePad;
	}

	private bool CanBeltInput()
	{
		if (CheckIsGamepad() && m_gamepadOperationType != GamepadOperationType.BeltChoose)
		{
			if (!m_isFocusBelt && m_gamepadOperationType != GamepadOperationType.BagReplace)
			{
				return m_gamepadOperationType == GamepadOperationType.BeltReplace;
			}
			return true;
		}
		return false;
	}

	private void OnItemBarPrevPage(bool isPress)
	{
		if (isPress && CanBeltInput())
		{
			m_moduleBelt.Value?.ChangeLastPage();
			RefreshBottomInfo();
		}
	}

	private void OnItemBarNextPage(bool isPress)
	{
		if (isPress && CanBeltInput())
		{
			m_moduleBelt.Value?.ChangeNextPage();
			RefreshBottomInfo();
		}
	}

	private void OnItemBarPrevItem(bool isPress)
	{
		if (isPress && CanBeltInput())
		{
			SyncFloatIconPos();
			RefreshBottomInfo();
		}
	}

	private void OnItemBarNextItem(bool isPress)
	{
		if (isPress && CanBeltInput())
		{
			SyncFloatIconPos();
			RefreshBottomInfo();
		}
	}

	private void OnSwitchArea(bool isPress)
	{
		if (!isPress || !CheckIsGamepad() || m_gamepadOperationType != GamepadOperationType.Normal)
		{
			return;
		}
		m_isFocusBelt = !m_isFocusBelt;
		if (m_isFocusBelt)
		{
			if (AppConfigManager.IsPcPlatformForUI)
			{
				m_navBinding.SelectArea("AreaBelt");
			}
			else if (AppConfigManager.IsMobilePlatformForUI)
			{
				m_navBinding.SelectArea("AreaBeltMobile");
			}
			m_inputBinding.inputEnabled = false;
		}
		else
		{
			m_navBinding.SelectArea("AreaBag");
			m_inputBinding.inputEnabled = true;
		}
		RefreshBottomInfo();
	}

	private void OnPlace(bool isPress)
	{
		if (!isPress || !CheckIsGamepad() || !m_isFocusBelt || (m_gamepadOperationType != GamepadOperationType.Normal && m_gamepadOperationType != GamepadOperationType.BeltReplace))
		{
			return;
		}
		if (m_gamepadOperationType == GamepadOperationType.BeltReplace)
		{
			ClearOperationStatus();
		}
		else
		{
			m_gamepadOperationType = GamepadOperationType.BeltReplace;
			var (num, cellIconHomeBelt) = GetBeltSelectedSlotIndex();
			if (num > 0 && cellIconHomeBelt != null)
			{
				m_beltSelectedIdx = num;
				m_beltCell = cellIconHomeBelt;
				m_beltCell.SetAlpha(0.5f);
				SetFloatIconEnabled(enabled: true, GetBeltCellIcon(cellIconHomeBelt));
				SyncFloatIconPos(cellIconHomeBelt.GetRaycastGo());
			}
		}
		RefreshBottomInfo();
	}

	private void OnSubmit(bool isPress)
	{
		if (CheckIsGamepad())
		{
			switch (m_gamepadOperationType)
			{
			case GamepadOperationType.BagReplace:
				ExecuteBagReplace();
				break;
			case GamepadOperationType.BeltChoose:
				ExecuteBeltChoose();
				break;
			case GamepadOperationType.BeltReplace:
				ExecuteBeltReplace();
				break;
			case GamepadOperationType.Normal:
				ExecuteNormalSubmit();
				break;
			}
		}
	}

	private void ExecuteBagReplace()
	{
		int item = GetBeltSelectedSlotIndex().index;
		if (item > 0 && m_bagSelectedIdx >= 0)
		{
			m_bagCell?.SetAlpha(1f);
			HandleDragEffect(DragAreaType.Bag, m_bagSelectedIdx, DragAreaType.Belt, item, HandleDragCallback);
		}
		ClearOperationStatus();
	}

	private void ExecuteBeltChoose()
	{
		if (m_bagSelectedIdx >= 0 && m_beltSelectedIdx > 0)
		{
			m_beltCell?.SetAlpha(1f);
			HandleDragEffect(DragAreaType.Bag, m_bagSelectedIdx, DragAreaType.Belt, m_beltSelectedIdx, HandleDragCallback);
		}
		ClearOperationStatus();
	}

	private void ExecuteBeltReplace()
	{
		int item = GetBeltSelectedSlotIndex().index;
		if (item > 0 && m_beltSelectedIdx > 0 && item != m_beltSelectedIdx)
		{
			m_beltCell?.SetAlpha(1f);
			m_moduleBelt.Value?.HandleDragEffect(m_beltSelectedIdx, item, HandleDragCallback);
		}
		ClearOperationStatus();
	}

	private void ExecuteNormalSubmit()
	{
		if (m_isFocusBelt)
		{
			var (num, cellIconHomeBelt) = GetBeltSelectedSlotIndex();
			if (num <= 0 || cellIconHomeBelt == null)
			{
				return;
			}
			m_beltSelectedIdx = num;
			m_beltCell = cellIconHomeBelt;
			if (cellIconHomeBelt.IsEmpty())
			{
				m_gamepadOperationType = GamepadOperationType.BeltChoose;
				m_beltCell.SetAlpha(0.5f);
				m_navBinding.SelectArea("AreaBag");
				var (num2, cellBasicItem) = GetBagSelectedIndex();
				if (num2 >= 0 && cellBasicItem != null)
				{
					m_bagSelectedIdx = num2;
					SetFloatIconEnabled(enabled: true, GetBagCellIcon(cellBasicItem));
					SyncFloatIconPos(cellIconHomeBelt.GetRaycastGo());
				}
			}
			else
			{
				HandleDragEffect(DragAreaType.Belt, num, DragAreaType.Bag, 0, HandleDragCallback);
			}
			return;
		}
		var (num3, cellBasicItem2) = GetBagSelectedIndex();
		if (num3 < 0 || cellBasicItem2 == null)
		{
			return;
		}
		int cellItemId = cellBasicItem2.GetCellItemId();
		var (flag, fromId) = m_moduleBelt.Value?.CheckAlreadyInBelt(cellItemId) ?? (false, 0);
		if (!flag)
		{
			var (num4, _) = m_moduleBelt.Value?.GetEmptySlotIndex() ?? (0, null);
			if (num4 > 0)
			{
				HandleDragEffect(DragAreaType.Bag, num3, DragAreaType.Belt, num4, HandleDragCallback);
				return;
			}
			m_gamepadOperationType = GamepadOperationType.BagReplace;
			m_bagCell = cellBasicItem2;
			m_bagCell.SetAlpha(0.5f);
			m_bagSelectedIdx = num3;
			m_navBinding.SelectArea("AreaBelt");
			SetFloatIconEnabled(enabled: true, GetBagCellIcon(cellBasicItem2));
			SyncFloatIconPos();
		}
		else
		{
			HandleDragEffect(DragAreaType.Belt, fromId, DragAreaType.Bag, 0, HandleDragCallback);
		}
	}

	private void HandleGamepadEsc()
	{
		if (m_gamepadOperationType != GamepadOperationType.Normal)
		{
			ClearOperationStatus();
		}
		else if (m_isFocusBelt)
		{
			m_isFocusBelt = false;
			m_navBinding.SelectArea("AreaBag");
			m_inputBinding.inputEnabled = true;
		}
		RefreshBottomInfo();
	}

	private void ClearOperationStatus()
	{
		m_gamepadOperationType = GamepadOperationType.Normal;
		if (m_isFocusBelt)
		{
			if (AppConfigManager.IsMobilePlatformForUI)
			{
				m_navBinding.SelectArea("AreaBeltMobile");
			}
			else if (AppConfigManager.IsPcPlatformForUI)
			{
				m_navBinding.SelectArea("AreaBelt");
			}
		}
		else
		{
			m_navBinding.SelectArea("AreaBag");
		}
		SetFloatIconEnabled(enabled: false);
		m_bagCell?.SetAlpha(1f);
		m_beltCell?.SetAlpha(1f);
	}

	private (int index, CellIconHomeBelt cell) GetBeltSelectedSlotIndex()
	{
		return m_moduleBelt.Value?.GetSelectedSlotIndex() ?? (0, null);
	}

	private (int index, CellBasicItem cell) GetBagSelectedIndex()
	{
		int count = m_gridBagWrap.Count;
		for (int i = 0; i < count; i++)
		{
			if (m_gridBagWrap.ModuleTable.TryGetCell(i, out var cell) && cell.CheckIsSelected())
			{
				return (index: cell.m_index, cell: cell);
			}
		}
		return (index: 0, cell: null);
	}

	private void SetFloatIconEnabled(bool enabled, string icon = null)
	{
		if (!string.IsNullOrEmpty(icon))
		{
			m_imgDrag.Value = icon;
		}
		m_rectDrag.gameObject.ActiveTrans(enabled);
	}

	private void SyncFloatIconPos(GameObject go = null)
	{
		GameObject gameObject = go ?? GamepadUtility.GetCurrentSelectedGameObject();
		if (!(gameObject == null))
		{
			Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(CameraManager.uiCamera, gameObject.transform.position);
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(m_rectContent, screenPoint, CameraManager.uiCamera, out var localPoint))
			{
				localPoint.y += 80f;
				m_rectDrag.SetAnchoredPosition(localPoint.x, localPoint.y);
			}
		}
	}

	private void OnNavigate(Vector2 axis)
	{
		switch (m_gamepadOperationType)
		{
		case GamepadOperationType.BeltChoose:
			var (num, cellBasicItem) = GetBagSelectedIndex();
			if (num >= 0 && cellBasicItem != null && m_bagSelectedIdx != num)
			{
				m_imgDrag.Value = GetBagCellIcon(cellBasicItem);
				m_bagSelectedIdx = num;
				RefreshBottomInfo();
			}
			break;
		case GamepadOperationType.Normal:
		case GamepadOperationType.BagReplace:
		case GamepadOperationType.BeltReplace:
			if (m_isFocusBelt)
			{
				int item = GetBeltSelectedSlotIndex().index;
				if (item > 0 && m_tmpIdx != item)
				{
					m_tmpIdx = item;
					RefreshBottomInfo();
				}
			}
			else
			{
				int item2 = GetBagSelectedIndex().index;
				if (item2 >= 0 && m_tmpIdx != item2)
				{
					m_tmpIdx = item2;
					RefreshBottomInfo();
				}
			}
			break;
		}
	}

	private void RefreshBottomInfo()
	{
		string text = null;
		text = ((!m_isFocusBelt) ? ResolveBagFocusGroupName() : ResolveBeltFocusGroupName());
		if (text != null && text != m_grpName)
		{
			m_grpName = text;
			BottomGamepadCutsEventArgs e = new BottomGamepadCutsEventArgs
			{
				isLuaEvent = true,
				moduleOrPageName = PageName,
				changeGroupName = text
			};
			e.luaTable = LuaManager.GetLuaEnv().NewTable();
			e.luaTable.Set("moduleOrPageName", PageName);
			e.luaTable.Set("changeGroupName", text);
			ExternalManager.DispatchEvent(EExternalEventType.BottomGamepadCutsGroupChange, e);
			e.luaTable.Dispose();
		}
	}

	private string ResolveBeltFocusGroupName()
	{
		switch (m_gamepadOperationType)
		{
		case GamepadOperationType.BeltChoose:
			return "GroupBeltEmptyExecute";
		case GamepadOperationType.BeltReplace:
			return "GroupSwapBelt";
		case GamepadOperationType.Normal:
		{
			CellIconHomeBelt item = GetBeltSelectedSlotIndex().cell;
			if (item != null)
			{
				if (!item.IsEmpty())
				{
					return "GroupBeltExist";
				}
				return "GroupBeltEmpty";
			}
			break;
		}
		}
		return null;
	}

	private string ResolveBagFocusGroupName()
	{
		if (m_gamepadOperationType == GamepadOperationType.BagReplace)
		{
			return "GroupBagFullBeltExecute";
		}
		if (m_gamepadOperationType != GamepadOperationType.Normal)
		{
			return null;
		}
		var (num, cellBasicItem) = GetBagSelectedIndex();
		if (num < 0 || cellBasicItem == null)
		{
			return null;
		}
		int cellItemId = cellBasicItem.GetCellItemId();
		if ((m_moduleBelt.Value?.CheckAlreadyInBelt(cellItemId) ?? (false, 0)).isInBelt)
		{
			return "GroupBagInBelt";
		}
		if ((m_moduleBelt.Value?.GetEmptySlotIndex() ?? (0, null)).index <= 0)
		{
			return "GroupBagFullBelt";
		}
		return "GroupBagNotInBelt";
	}

	private void HandleDragCallback()
	{
		m_timer.AddTimerOnce("homeBagRefreshBottomInfo", (float _) =>
		{
			RefreshBottomInfo();
		}, 0.1f);
	}

	private static string GetBeltCellIcon(CellIconHomeBelt cell)
	{
		if (cell.Item == null)
		{
			return string.Empty;
		}
		if (cell.Item.ItemId > 0)
		{
			return AzurWorld.ItemMgr.getItemConfig(3, cell.Item.ItemId).icon;
		}
		if (cell.Item.BuildId > 0)
		{
			return TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(cell.Item.BuildId).GetBuildIcon();
		}
		return string.Empty;
	}

	private static string GetBagCellIcon(CellBasicItem cell)
	{
		int itemType = cell.data.itemType;
		int itemId = cell.data.itemId;
		return AzurWorld.ItemMgr.getItemConfig(itemType, itemId).icon;
	}
}
