using System;
using System.Collections.Generic;
using System.Linq.Extensions;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Core;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.HomeCrop;
using Protocal.Cs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.UI;

[CSPage("pageHomeCropBox")]
public class PageHomeCropBox : Page, IEscSystem, IUISystem
{
	public enum EDragAreaType
	{
		None,
		Box,
		Bag
	}

	public enum EQuickSelect
	{
		StartSelect = 1,
		StopSelect,
		GiveHalf
	}

	public enum GamepadOperationType
	{
		Normal,
		BoxSwap
	}

	public class PageHomeCropBoxOptions : UIOptions
	{
		public uint BuildingGuid;
	}

	public delegate bool OnIsSelectedCellSeedItem();

	protected const string GRID_BOX = "grid_box";

	protected const string IMG_DRAG = "img_drag";

	protected const string TXT_BTN = "txt_btn";

	protected const string TXT_NAME = "txt_name";

	protected const string ON_CLICK_SET = "onClick_set";

	protected const string ENABLED_SCROLL_BAG = "enabled_scrollBag";

	protected const string ENABLED_SCROLL_BOX = "enabled_scrollBox";

	protected const string TXT_TIME = "txt_time";

	protected const string TXT_REWARD = "txt_reward";

	protected const string ON_CLICK_AUTO = "onClick_auto";

	protected const string ACTIVE_TIP = "active_tip";

	protected const string OFFSET_TIP = "offset_tip";

	protected const string ON_CLICK_BG = "onClick_bg";

	protected const string ON_CLICK_NODE_MASK = "onClick_nodeMask";

	protected const string GRID_BAG = "grid_bag";

	protected const string ON_CLICK_CONFIRM = "onClick_confirm";

	protected const string TXT_DRAG_NUM = "txt_dragNum";

	protected const string POS_DRAG = "pos_drag";

	protected const string GO_PC_TIP = "go_pcTip";

	protected const string GO_DRAG_TXT = "go_dragTxt";

	protected const string TXT_WATER = "txtWater";

	protected LGridViewBinderModuleWrap<CellIconHomeBox> m_gridBox;

	protected LImageBinderWrap<string> m_imgDrag;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBtn;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LButtonBinderWrap<UnityAction> m_onClickSet;

	protected LTableViewBinderWrapBool m_enabledScrollBag;

	protected LGridViewBinderWrapBool m_enabledScrollBox;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTime;

	protected LTextMeshProUGUIBinderWrap<string> m_txtReward;

	protected LButtonBinderWrap<UnityAction> m_onClickAuto;

	protected GameObjectBinderWrapBool m_activeTip;

	protected RectTransformBinderWrapVector3 m_offsetTip;

	protected LButtonBinderWrap<UnityAction> m_onClickBg;

	protected LButtonBinderWrap<UnityAction> m_onClickNodeMask;

	protected LTableViewBinderWrapTable m_gridBag;

	protected LButtonBinderWrap<UnityAction> m_onClickConfirm;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDragNum;

	protected RectTransformBinderWrapVector2 m_posDrag;

	protected GameObjectBinderWrapBool m_goPcTip;

	protected GameObjectBinderWrapBool m_goDragTxt;

	protected LTextMeshProUGUIBinderWrap<string> m_txtWater;

	private UnityAction<GameObject, int, bool, CellIconHomeBag> m_grid_bag_CellIconHomeBag_action;

	private TableComponent<CellIconHomeBag> m_grid_bagCellIconHomeBagTable;

	protected const string NAV_BINDING = "nav_binding";

	protected const string INPUT_BINDING = "input_binding";

	protected const string GRID_BOX_CONTENT = "grid_boxContent";

	protected const string RECT_CONTENT = "rect_content";

	protected const string RECT_DRAG = "rect_drag";

	protected const string OFFSET = "offset";

	protected const string NODE_NUMBER_TIP = "nodeNumberTip";

	protected const string CROP_SEED_PRIORITY_CHOOSE_MODULE = "cropSeedPriorityChooseModule";

	protected const string MODULE_NUM = "module_num";

	protected const string MODULE_NUM_MOBILE = "module_num_mobile";

	protected const string SEED_RANK_UP_TEXT = "seedRankUpText";

	protected const string SEED_RANK_UP_PROBABILITY_TEXT = "seedRankUpProbabilityText";

	protected const string SEED_RETURN_TEXT = "seedReturnText";

	protected const string SEED_RETURN_PROBABILITY_TEXT = "seedReturnProbabilityText";

	protected UINavigationBinding m_navBinding;

	protected UIInputActionBinding m_inputBinding;

	protected LGridView m_gridBoxContent;

	protected RectTransform m_rectContent;

	protected RectTransform m_rectDrag;

	protected RectTransform m_offset;

	protected RectTransform m_nodeNumberTip;

	protected RectTransform m_cropSeedPriorityChooseModule;

	protected RectTransform m_moduleNum;

	protected RectTransform m_moduleNum_mobile;

	protected LTextMeshProUGUI m_seedRankUpText;

	protected LTextMeshProUGUI m_seedRankUpProbabilityText;

	protected LTextMeshProUGUI m_seedReturnText;

	protected LTextMeshProUGUI m_seedReturnProbabilityText;

	private const int MaxBoxItemCount = 12;

	private const string GRP_BAG = "GroupBag";

	private const string GRP_NUM_TIP = "GroupNumTip";

	private const string GRP_BOX = "GroupBox";

	private const string GRP_BOX_SWAP = "GroupBoxSwap";

	private ModuleSelectNumGrey m_moduleSelectNum;

	private ModuleSelectNumGrey m_moduleSelectNum_mobile;

	private CropSeedPriorityChooseModule m_moduleCropSeedPriorityChoose;

	private TimerComponent m_timer;

	private uint m_buildingGuid;

	private HomeBuildData m_buildingData;

	private HomeBuildAutoData m_autoData;

	private List<BagManager.BagItemData> m_bagItems = new List<BagManager.BagItemData>();

	private List<CommonItem> m_boxItems = new List<CommonItem>();

	private List<Protocal.Cs.CommonItem> m_submitDataList = new List<Protocal.Cs.CommonItem>();

	private Vector2 m_screenToUIPosVector = Vector2.zero;

	private int m_selectIndex = -1;

	private EDragAreaType m_selectType;

	private EDragAreaType m_holdType;

	private EQuickSelect m_selectHoldingType = EQuickSelect.StopSelect;

	private int m_holdIndex = -1;

	private int m_holdNum;

	private CellIconHomeBag m_dragBagCell;

	private CellIconHomeBox m_dragBoxCell;

	private bool m_isShiftImgHold;

	private bool m_isShiftDown;

	private bool m_isQuickSaveHalfDown;

	private bool m_isFocusBag;

	private GamepadOperationType m_gamepadOperationType;

	private bool m_isNumTipShown;

	private HashSet<ulong> m_pendingBoxAnimationItemGuids = new HashSet<ulong>();

	private HashSet<ulong> m_boxAnimationItemGuids = new HashSet<ulong>();

	private HashSet<uint> m_pendingAutoAddBoxItemIds = new HashSet<uint>();

	private void AddgridBagAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "cellIconHomeBag")
		{
			CellIconHomeBag arg = m_grid_bagCellIconHomeBagTable.Spawn(go, index);
			m_grid_bag_CellIconHomeBag_action?.Invoke(go, index, isAn, arg);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_navBinding = bind.GetComponent<UINavigationBinding>("nav_binding");
		m_inputBinding = bind.GetComponent<UIInputActionBinding>("input_binding");
		m_gridBoxContent = bind.GetComponent<LGridView>("grid_boxContent");
		m_rectContent = bind.GetComponent<RectTransform>("rect_content");
		m_rectDrag = bind.GetComponent<RectTransform>("rect_drag");
		m_offset = bind.GetComponent<RectTransform>("offset");
		m_nodeNumberTip = bind.GetComponent<RectTransform>("nodeNumberTip");
		m_cropSeedPriorityChooseModule = bind.GetComponent<RectTransform>("cropSeedPriorityChooseModule");
		m_moduleNum = bind.GetComponent<RectTransform>("module_num");
		m_moduleNum_mobile = bind.GetComponent<RectTransform>("module_num_mobile");
		m_seedRankUpText = bind.GetComponent<LTextMeshProUGUI>("seedRankUpText");
		m_seedRankUpProbabilityText = bind.GetComponent<LTextMeshProUGUI>("seedRankUpProbabilityText");
		m_seedReturnText = bind.GetComponent<LTextMeshProUGUI>("seedReturnText");
		m_seedReturnProbabilityText = bind.GetComponent<LTextMeshProUGUI>("seedReturnProbabilityText");
		m_gridBox = new LGridViewBinderModuleWrap<CellIconHomeBox>("grid_box", bind, this);
		m_imgDrag = new LImageBinderWrap<string>("img_drag", bind);
		m_txtBtn = new LTextMeshProUGUIBinderWrap<string>("txt_btn", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_onClickSet = new LButtonBinderWrap<UnityAction>("onClick_set", bind);
		m_enabledScrollBag = new LTableViewBinderWrapBool("enabled_scrollBag", bind);
		m_enabledScrollBox = new LGridViewBinderWrapBool("enabled_scrollBox", bind);
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_txtReward = new LTextMeshProUGUIBinderWrap<string>("txt_reward", bind);
		m_onClickAuto = new LButtonBinderWrap<UnityAction>("onClick_auto", bind);
		m_activeTip = new GameObjectBinderWrapBool("active_tip", bind);
		m_offsetTip = new RectTransformBinderWrapVector3("offset_tip", bind);
		m_onClickBg = new LButtonBinderWrap<UnityAction>("onClick_bg", bind);
		m_onClickNodeMask = new LButtonBinderWrap<UnityAction>("onClick_nodeMask", bind);
		m_gridBag = new LTableViewBinderWrapTable("grid_bag", bind);
		m_onClickConfirm = new LButtonBinderWrap<UnityAction>("onClick_confirm", bind);
		m_txtDragNum = new LTextMeshProUGUIBinderWrap<string>("txt_dragNum", bind);
		m_posDrag = new RectTransformBinderWrapVector2("pos_drag", bind);
		m_goPcTip = new GameObjectBinderWrapBool("go_pcTip", bind);
		m_goDragTxt = new GameObjectBinderWrapBool("go_dragTxt", bind);
		m_txtWater = new LTextMeshProUGUIBinderWrap<string>("txtWater", bind);
		m_grid_bagCellIconHomeBagTable = AddComponent<TableComponent<CellIconHomeBag>>();
		m_gridBag.SetOnAddAction(AddgridBagAction);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_gridBox.Dispose();
	}

	public override void Created()
	{
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			m_moduleSelectNum_mobile = AddModule<ModuleSelectNumGrey, GameObject>(this, m_moduleNum_mobile.gameObject);
			m_moduleNum_mobile.gameObject.SetActive(value: true);
			m_moduleNum.gameObject.SetActive(value: false);
		}
		else
		{
			m_moduleSelectNum = AddModule<ModuleSelectNumGrey, GameObject>(this, m_moduleNum.gameObject);
			m_moduleNum_mobile.gameObject.SetActive(value: false);
			m_moduleNum.gameObject.SetActive(value: true);
		}
		m_moduleCropSeedPriorityChoose = AddModule<CropSeedPriorityChooseModule, GameObject>(this, m_cropSeedPriorityChooseModule.gameObject);
		m_timer = AddComponent<TimerComponent>();
		m_onClickSet.Add = OnClick_Set;
		m_onClickAuto.Add = OnClick_Auto;
		m_onClickNodeMask.Add = OnClick_NodeMask;
		m_grid_bag_CellIconHomeBag_action = OnRefreshCellIconHomeBag;
		m_gridBox.SetOnAddAction(OnRefreshCellIconHomeBox);
	}

	public override void OnClose()
	{
		InputManager.GetAction("UI/Submit").Enable();
		m_timer.ClearTimer();
		m_onClickSet.Remove = OnClick_Set;
		m_onClickAuto.Remove = OnClick_Auto;
		m_onClickNodeMask.Remove = OnClick_NodeMask;
		ConfigTouch(isAdd: false);
		RegisterShortCut(isShow: false);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.BagChange, OnEvent_RefreshBag);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeBuildSync, OnEvent_HomeBuildSync);
		InputManager.RemoveAxisListener(InputManager.EInputAxisType.ENavigate, OnUINavigate);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		m_gridBag.Dispose();
		m_bagItems.Clear();
		m_boxItems.Clear();
		m_submitDataList.Clear();
		m_pendingBoxAnimationItemGuids.Clear();
		m_boxAnimationItemGuids.Clear();
		m_pendingAutoAddBoxItemIds.Clear();
		base.OnClose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (options is PageHomeCropBoxOptions pageHomeCropBoxOptions)
		{
			m_buildingGuid = pageHomeCropBoxOptions.BuildingGuid;
		}
		else if (options is LuaUIOptions luaUIOptions)
		{
			m_buildingGuid = (uint)luaUIOptions.Get<int>("buildingGuid");
		}
		m_buildingData = StoreManager.GetStore<HomeStore>().GetBuildData(m_buildingGuid);
		m_autoData = m_buildingData.auto;
		ResetSelectState();
		ResetHoldState();
		m_dragBagCell = null;
		m_dragBoxCell = null;
		m_isShiftImgHold = false;
		m_isShiftDown = false;
		m_isQuickSaveHalfDown = false;
		m_isFocusBag = false;
		m_isNumTipShown = false;
		m_gamepadOperationType = GamepadOperationType.Normal;
		m_screenToUIPosVector = Vector2.zero;
		m_pendingBoxAnimationItemGuids.Clear();
		m_boxAnimationItemGuids.Clear();
		m_pendingAutoAddBoxItemIds.Clear();
		EndDrag();
		RefreshView();
		ShowPCTip();
		ConfigTouch(isAdd: true);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.BagChange, OnEvent_RefreshBag);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeBuildSync, OnEvent_HomeBuildSync);
		InputManager.AddAxisListener(InputManager.EInputAxisType.ENavigate, OnUINavigate);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		AudioManager.Play("Play_SFX_System_UI_General_Parchment_Open_L2");
	}

	public override void OnShow()
	{
		base.OnShow();
		RegisterShortCut(isShow: true);
		ResetGamepadParams();
		SingletonMono<InputManager>.Instance.VirtualMouseInput.leftButtonAction.action.Disable();
		m_timer.AddTimer("PageHomeCropBox_OnUpdateDragPosOfShiftHoldTimer", OnUpdateDragPosOfShiftHoldTimer, 0.1f);
	}

	public override void OnHide()
	{
		InputManager.GetAction("UI/Submit").Enable();
		AudioManager.Play("Play_SFX_System_UI_General_Parchment_Close_L2");
		SingletonMono<InputManager>.Instance.VirtualMouseInput.leftButtonAction.action.Enable();
		base.OnHide();
	}

	private void OnClick_ClosePage()
	{
		UIManager.Close(name);
	}

	private void OnClick_Set()
	{
		if (m_selectType == EDragAreaType.None)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_homeProduction_25"));
			return;
		}
		int itemDataId = GetItemDataId(m_selectType, m_selectIndex);
		if (itemDataId > 0)
		{
			ulong itemDataGuid = GetItemDataGuid(m_selectType, m_selectIndex);
			int itemNum = 0;
			if (MultiPlatformMgr.platform == EPlatform.Standalone)
			{
				m_moduleNum.gameObject.SetActive(value: true);
				m_moduleNum_mobile.gameObject.SetActive(value: false);
				itemNum = m_moduleSelectNum.Num;
			}
			else if (MultiPlatformMgr.platform == EPlatform.Mobile)
			{
				m_moduleNum.gameObject.SetActive(value: false);
				m_moduleNum_mobile.gameObject.SetActive(value: true);
				itemNum = m_moduleSelectNum_mobile.Num;
			}
			OnNetMsgCallback cb = (int errorCode, object msgData) =>
			{
				ResetSelectState();
				RefreshSelect();
			};
			if (m_selectType == EDragAreaType.Box)
			{
				AddPendingBoxItemAnimation(itemDataGuid);
				m_autoData.Req_OperateSeed(HomeOperateAutoWorkType.HoawtDel, (uint)itemDataId, (uint)itemNum, itemDataGuid, cb);
			}
			else
			{
				ulong boxSeedGuid = GetBoxSeedGuid(itemDataId);
				AddPendingBoxItemAnimation(boxSeedGuid);
				m_autoData.Req_OperateSeed(HomeOperateAutoWorkType.HoawtAdd, (uint)itemDataId, (uint)itemNum, boxSeedGuid, cb);
			}
		}
	}

	private void OnClick_Auto()
	{
		List<Protocal.Cs.CommonItem> allSubmitList = GetAllSubmitList();
		if (allSubmitList.Count > 0)
		{
			m_autoData.Req_AutoSelectSeed(allSubmitList);
			ResetSelectState();
			m_gridBag.Value.ScrollToCellImmediate(0);
		}
	}

	private void OnClick_NodeMask()
	{
		if (m_activeTip.Value)
		{
			ResetSelectState();
			RefreshSelect();
		}
	}

	private void OnRefreshCellIconHomeBag(GameObject go, int index, bool isAn, CellIconHomeBag item)
	{
		if (index >= m_bagItems.Count)
		{
			item.RefreshByItem(null, index, null);
		}
		else
		{
			item.RefreshByItem(m_bagItems.get_Item(index), index, OnSelectBagItem);
		}
	}

	private void OnSelectBagItem(int index)
	{
		if (!m_isShiftImgHold && !m_isShiftDown && !TryQuickSaveBagItem(index))
		{
			OnSelectItem(EDragAreaType.Bag, index);
		}
	}

	private void OnRefreshCellIconHomeBox(GameObject obj, int index, bool flag, CellIconHomeBox cell)
	{
		RefreshBoxCell(cell, index);
	}

	private void OnSelectSeedItem(int index)
	{
		if (!m_isShiftImgHold && !m_isShiftDown)
		{
			OnSelectItem(EDragAreaType.Box, index);
		}
	}

	private void OnRemoveSeedItem(int index, CommonItem itemData)
	{
		if (m_isShiftImgHold)
		{
			return;
		}
		if (m_holdType == EDragAreaType.Box && index == m_holdIndex)
		{
			EndDrag();
			return;
		}
		AddPendingBoxItemAnimation(itemData.guid);
		m_autoData.Req_OperateSeed(HomeOperateAutoWorkType.HoawtDel, itemData.itemId, itemData.itemNum, itemData.guid, (int errorCode, object msgData) =>
		{
			ResetSelectState();
			RefreshSelect();
		});
	}

	private bool IsHasSelected()
	{
		return m_holdIndex >= 0;
	}

	private void OnEvent_RefreshBag(EBagEvent bagChange, VarList args)
	{
		RefreshBagItems();
	}

	private void OnEvent_HomeBuildSync(EHomeStoreEvent homeStoreEvent, VarList varList)
	{
		if (IsCurrentBuildingSync(varList))
		{
			PrepareBoxItemAnimation();
			RefreshBoxItems();
			SyncFocusAfterBoxChanged();
		}
	}

	private void SyncFocusAfterBoxChanged()
	{
		if (InputManager.IsEnableGamePad && m_boxItems.Count <= 0 && !m_isFocusBag)
		{
			m_isFocusBag = true;
			InputManager.GetAction("UI/Submit").Enable();
			m_navBinding.SelectArea("AreaBag");
			SetSelectType(EDragAreaType.Bag);
			RefreshBottomTips();
		}
	}

	private void AddPendingBoxItemAnimation(ulong itemGuid)
	{
		if (itemGuid != 0L)
		{
			m_pendingBoxAnimationItemGuids.Add(itemGuid);
		}
	}

	private bool IsCurrentBuildingSync(VarList varList)
	{
		if (varList?.GetObject(0) is List<uint> list)
		{
			return list.Contains(m_buildingGuid);
		}
		return true;
	}

	private void PrepareBoxItemAnimation()
	{
		if (m_pendingBoxAnimationItemGuids.Count <= 0 && m_pendingAutoAddBoxItemIds.Count <= 0)
		{
			return;
		}
		m_boxAnimationItemGuids.Clear();
		for (int i = 0; i < m_autoData.seeds.Count; i++)
		{
			CommonItem commonItem = m_autoData.seeds.get_Item(i);
			if (commonItem.itemNum != 0 && (m_pendingBoxAnimationItemGuids.Contains(commonItem.guid) || m_pendingAutoAddBoxItemIds.Contains(commonItem.itemId)))
			{
				m_boxAnimationItemGuids.Add(commonItem.guid);
			}
		}
		m_pendingBoxAnimationItemGuids.Clear();
		m_pendingAutoAddBoxItemIds.Clear();
	}

	private void SetSelectType(EDragAreaType areaType)
	{
		m_selectType = areaType;
	}

	private void SetSelectIndex(int index)
	{
		m_selectIndex = index;
	}

	private void ResetSelectState()
	{
		m_selectType = EDragAreaType.None;
		m_selectIndex = -1;
	}

	private void SetIsShiftImgHold(bool isHold)
	{
		m_isShiftImgHold = isHold;
	}

	private void ResetHoldState()
	{
		m_holdType = EDragAreaType.None;
		m_holdIndex = -1;
		m_holdNum = 0;
		m_selectHoldingType = EQuickSelect.StopSelect;
	}

	private void RefreshView()
	{
		RefreshBagItems();
		RefreshBoxItems();
	}

	private void RefreshBagItems()
	{
		int snapIndex = m_gridBag.Value.GetSnapIndex();
		m_bagItems.Clear();
		List<BagManager.BagItemData> itemListByBgItemType = AzurWorld.BagMgr.GetItemListByBgItemType(310);
		for (int i = 0; i < itemListByBgItemType.Count; i++)
		{
			BagManager.BagItemData bagItemData = itemListByBgItemType.get_Item(i);
			if (TDHomeSeedsTable.IsSeedSizeSatisfied(bagItemData.itemId))
			{
				m_bagItems.Add(bagItemData);
			}
		}
		snapIndex = Math.Max(0, Math.Min(snapIndex, m_bagItems.Count - 1));
		int num = (int)Math.Max(Math.Ceiling((double)m_bagItems.Count / 4.0) * 4.0, 16.0);
		IReadOnlyList<LTableViewCell> usingCells = m_gridBag.Value.usingCells;
		bool num2 = m_gridBag.Value.totalCount != num || usingCells.Count == 0;
		m_gridBag.Value.totalCount = num;
		if (num2)
		{
			m_gridBag.Value.ReloadData(snapIndex, fillViewRect: true, refreshImmediately: true);
			return;
		}
		for (int j = 0; j < usingCells.Count; j++)
		{
			LTableViewCell lTableViewCell = usingCells.get_Item(j);
			CellIconHomeBag cellByIndex = m_grid_bagCellIconHomeBagTable.GetCellByIndex(lTableViewCell.id);
			if (cellByIndex != null)
			{
				OnRefreshCellIconHomeBag(lTableViewCell.gameObject, lTableViewCell.id, isAn: false, cellByIndex);
			}
		}
	}

	private void RefreshBoxItems()
	{
		m_boxItems.Clear();
		m_boxItems.AddRange(m_autoData.seeds);
		m_gridBoxContent.disableScroll = m_boxItems.Count <= 0;
		if (m_gridBox.Count != 12)
		{
			m_gridBox.Count = 12;
			return;
		}
		foreach (CellIconHomeBox value in m_gridBox.GetCells().Values)
		{
			RefreshBoxCell(value, value.Index);
		}
	}

	private void RefreshBoxCell(CellIconHomeBox cell, int index)
	{
		CommonItem commonItem = ((index < m_boxItems.Count) ? m_boxItems.get_Item(index) : null);
		cell.RefreshByItem(commonItem, index, OnSelectSeedItem, OnRemoveSeedItem, IsHasSelected);
		if (commonItem != null && m_boxAnimationItemGuids.Remove(commonItem.guid))
		{
			cell.PlayItemAnimation();
		}
	}

	private void OnSelectItem(EDragAreaType areaType = EDragAreaType.Bag, int index = -1)
	{
		if (index >= 0 && GetItemDataId(areaType, index) > 0)
		{
			if (m_selectType != areaType || m_selectIndex != index)
			{
				SetSelectType(areaType);
				SetSelectIndex(index);
			}
			else
			{
				ResetSelectState();
			}
			RefreshSelect();
			EndDrag();
		}
	}

	private void RefreshSelect()
	{
		Vector3 tipPos = Vector3.zero;
		foreach (CellIconHomeBag value in m_grid_bagCellIconHomeBagTable.GetCells().Values)
		{
			bool flag = m_selectType == EDragAreaType.Bag && value.Index == m_selectIndex && !value.IsDataNull;
			value.SetSelect(flag);
			if (flag)
			{
				tipPos = value.GetTipPosition();
			}
		}
		foreach (CellIconHomeBox value2 in m_gridBox.GetCells().Values)
		{
			bool flag2 = m_selectType == EDragAreaType.Box && value2.Index == m_selectIndex && value2.ItemData != null;
			value2.SetSelect(flag2);
			if (flag2)
			{
				tipPos = value2.GetTipPosition();
			}
		}
		if (m_selectType != EDragAreaType.None)
		{
			RefreshItemTipPos(tipPos);
		}
		ShowItemTip(m_selectType != EDragAreaType.None);
	}

	private void RefreshItemTipPos(Vector3 tipPos)
	{
		Vector3 targetPos = m_nodeNumberTip.InverseTransformPoint(tipPos);
		targetPos = GetTipLimitPosition(targetPos);
		m_offset.localPosition = targetPos;
	}

	private void ShowItemTip(bool isShow)
	{
		if (!isShow)
		{
			bool value = m_activeTip.Value;
			m_activeTip.Value = false;
			if (value)
			{
				OnTipCloseGamepad();
			}
			return;
		}
		m_activeTip.Value = true;
		OnTipOpenGamepad();
		m_txtBtn.Value = ((m_selectType == EDragAreaType.Box) ? TDWordsTable.GetValue("notice_homeProduction_26") : TDWordsTable.GetValue("notice_homeProduction_27"));
		int itemDataId = GetItemDataId(m_selectType, m_selectIndex);
		if (itemDataId <= 0)
		{
			return;
		}
		TDHomeSeeds configByItemId = TDHomeSeedsTable.GetConfigByItemId(itemDataId);
		if (!(configByItemId == null))
		{
			TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemDataId);
			m_txtName.Value = ((data != null) ? data.name.value : string.Empty);
			Dictionary<int, int> cropCondition = HomeStore.GetStore().HomeBuffModule.GetCropCondition(configByItemId.id);
			(int, int) cropGrowParam = HomeStore.GetStore().HomeBuffModule.GetCropGrowParam(configByItemId.id, cropCondition);
			int num = cropGrowParam.Item1 + cropGrowParam.Item2;
			m_txtTime.Value = TimeUtility.SecondToString(num, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
			m_txtReward.Value = configByItemId.numShow.value;
			m_txtWater.Value = $"{configByItemId.needWater}";
			float cropUpgradeProbabilityOnHarvest = configByItemId.GetCropUpgradeProbabilityOnHarvest();
			m_seedRankUpText.transform.ActiveTrans(cropUpgradeProbabilityOnHarvest > 0f);
			m_seedRankUpProbabilityText.transform.ActiveTrans(cropUpgradeProbabilityOnHarvest > 0f);
			if (cropUpgradeProbabilityOnHarvest > 0f)
			{
				m_seedRankUpText.text = TDWordsTable.Get("home_seed_text_rankup");
				m_seedRankUpProbabilityText.text = cropUpgradeProbabilityOnHarvest.ToString("P2");
			}
			float returnSeedProbabilityOnHarvest = configByItemId.GetReturnSeedProbabilityOnHarvest();
			m_seedReturnText.transform.ActiveTrans(returnSeedProbabilityOnHarvest > 0f);
			m_seedReturnProbabilityText.transform.ActiveTrans(returnSeedProbabilityOnHarvest > 0f);
			if (returnSeedProbabilityOnHarvest > 0f)
			{
				m_seedReturnText.text = TDWordsTable.Get("home_seed_text_return");
				m_seedReturnProbabilityText.text = returnSeedProbabilityOnHarvest.ToString("P2");
			}
			int itemDataNum = GetItemDataNum(m_selectType, m_selectIndex);
			if (!AppConfigManager.IsMobilePlatformForUI)
			{
				m_moduleSelectNum.initModule(null, null, itemDataNum);
			}
			else
			{
				m_moduleSelectNum_mobile.initModule(null, null, itemDataNum);
			}
		}
	}

	private void ShowPCTip(bool isShow = true)
	{
		if (InputManager.IsEnableGamePad)
		{
			m_goPcTip.Value = false;
		}
		else
		{
			m_goPcTip.Value = AppConfigManager.IsPcPlatformForUI & isShow;
		}
	}

	private Vector3 GetTipLimitPosition(Vector3 targetPos)
	{
		float num = m_offset.sizeDelta.x / 2f;
		float num2 = m_nodeNumberTip.rect.width / 2f;
		if (targetPos.x + num > num2)
		{
			targetPos.x = num2 - num;
		}
		else if (num - targetPos.x > num2)
		{
			targetPos.x = num - num2;
		}
		targetPos.y -= 10f;
		return targetPos;
	}

	private void AddSubmitItem(ulong guid, uint itemId, uint itemNum, int itemtype)
	{
		Protocal.Cs.CommonItem commonItem = ProtoFactory.Get<Protocal.Cs.CommonItem>();
		commonItem.guid = guid;
		commonItem.itemid = itemId;
		commonItem.itemnum = itemNum;
		commonItem.itemtype = (uint)itemtype;
		m_submitDataList.Add(commonItem);
	}

	private Protocal.Cs.CommonItem FindSubmitItem(int itemId)
	{
		for (int i = 0; i < m_submitDataList.Count; i++)
		{
			if (m_submitDataList.get_Item(i).itemid == (uint)itemId)
			{
				return m_submitDataList.get_Item(i);
			}
		}
		return null;
	}

	private bool ContainsBoxItem(int itemId)
	{
		for (int i = 0; i < m_boxItems.Count; i++)
		{
			if (m_boxItems.get_Item(i).itemId == (uint)itemId)
			{
				return true;
			}
		}
		return false;
	}

	private List<Protocal.Cs.CommonItem> GetAllSubmitList()
	{
		m_submitDataList.Clear();
		m_pendingAutoAddBoxItemIds.Clear();
		for (int i = 0; i < m_boxItems.Count; i++)
		{
			CommonItem commonItem = m_boxItems.get_Item(i);
			for (int j = 0; j < m_bagItems.Count; j++)
			{
				BagManager.BagItemData bagItemData = m_bagItems.get_Item(j);
				if (bagItemData.itemNum > 0 && bagItemData.itemId == (int)commonItem.itemId)
				{
					Protocal.Cs.CommonItem commonItem2 = FindSubmitItem(bagItemData.itemId);
					if (commonItem2 != null)
					{
						commonItem2.itemnum += (uint)bagItemData.itemNum;
					}
					else if (m_submitDataList.Count < 12)
					{
						AddSubmitItem(commonItem.guid, commonItem.itemId, (uint)bagItemData.itemNum, bagItemData.itemType);
						AddPendingBoxItemAnimation(commonItem.guid);
					}
				}
			}
		}
		for (int k = 0; k < m_bagItems.Count; k++)
		{
			BagManager.BagItemData bagItemData2 = m_bagItems.get_Item(k);
			if (bagItemData2.itemNum > 0 && !ContainsBoxItem(bagItemData2.itemId))
			{
				Protocal.Cs.CommonItem commonItem3 = FindSubmitItem(bagItemData2.itemId);
				if (commonItem3 != null)
				{
					commonItem3.itemnum += (uint)bagItemData2.itemNum;
				}
				else if (m_submitDataList.Count < 12)
				{
					AddSubmitItem(0uL, (uint)bagItemData2.itemId, (uint)bagItemData2.itemNum, bagItemData2.itemType);
					m_pendingAutoAddBoxItemIds.Add((uint)bagItemData2.itemId);
				}
			}
		}
		return m_submitDataList;
	}

	private EDragAreaType GetHoldInfo(GameObject go, out int index)
	{
		index = -1;
		KeyValuePair<GameObject, CellIconHomeBag> keyValuePair = m_grid_bagCellIconHomeBagTable.GetCells().Find((KeyValuePair<GameObject, CellIconHomeBag> x) => x.Value.GetRaycastGo() == go);
		if (keyValuePair.Value != null)
		{
			index = keyValuePair.Value.Index;
			return EDragAreaType.Bag;
		}
		KeyValuePair<GameObject, CellIconHomeBox> keyValuePair2 = m_gridBox.GetCells().Find((KeyValuePair<GameObject, CellIconHomeBox> x) => x.Value.GetRaycastGo() == go);
		if (keyValuePair2.Value != null)
		{
			index = keyValuePair2.Value.Index;
			return EDragAreaType.Box;
		}
		return EDragAreaType.None;
	}

	private CellIconHomeBag GetBagSelected()
	{
		GameObject selectedGo = GamepadUtility.GetCurrentSelectedGameObject();
		return m_grid_bagCellIconHomeBagTable.GetCells().Find((KeyValuePair<GameObject, CellIconHomeBag> x) => x.Value.GetRaycastGo() == selectedGo).Value;
	}

	private CellIconHomeBox GetBoxSelected()
	{
		GameObject selectedGo = GamepadUtility.GetCurrentSelectedGameObject();
		return m_gridBox.GetCells().Find((KeyValuePair<GameObject, CellIconHomeBox> x) => x.Value.GetRaycastGo() == selectedGo).Value;
	}

	private int GetItemDataId(EDragAreaType areaType, int index)
	{
		int num = 0;
		switch (areaType)
		{
		case EDragAreaType.Bag:
			num = ((index < m_bagItems.Count) ? m_bagItems.get_Item(index).itemId : num);
			break;
		case EDragAreaType.Box:
			num = ((index < m_boxItems.Count) ? ((int)m_boxItems.get_Item(index).itemId) : num);
			break;
		}
		return num;
	}

	private ulong GetItemDataGuid(EDragAreaType areaType, int index)
	{
		ulong num = 0uL;
		switch (areaType)
		{
		case EDragAreaType.Bag:
			num = ((index < m_bagItems.Count) ? m_bagItems.get_Item(index).guid : num);
			break;
		case EDragAreaType.Box:
			num = ((index < m_boxItems.Count) ? m_boxItems.get_Item(index).guid : num);
			break;
		}
		return num;
	}

	private ulong GetBoxSeedGuid(int itemId)
	{
		for (int i = 0; i < m_boxItems.Count; i++)
		{
			if (m_boxItems.get_Item(i).itemId == (uint)itemId)
			{
				return m_boxItems.get_Item(i).guid;
			}
		}
		return 0uL;
	}

	private int GetItemDataNum(EDragAreaType areaType, int index)
	{
		int num = 0;
		switch (areaType)
		{
		case EDragAreaType.Bag:
			num = ((index < m_bagItems.Count) ? m_bagItems.get_Item(index).itemNum : num);
			break;
		case EDragAreaType.Box:
			num = ((index < m_boxItems.Count) ? ((int)m_boxItems.get_Item(index).itemNum) : num);
			break;
		}
		return num;
	}

	private void OnUI_TouchHandle(Gesture gesture)
	{
		GameObject go = gesture.go;
		EDragAreaType areaType = GetHoldInfo(go, out var index);
		int targetId = GetItemDataId(areaType, index);
		if (targetId <= 0)
		{
			return;
		}
		CameraManager.uiCamera.ScreenPointToLocalPointInRectangle(m_rectContent, gesture.position.x, gesture.position.y, out var x, out var y);
		AzurWorld.FlymsgManager.StartLongPress(gesture, 0.5f, () =>
		{
			m_holdType = areaType;
			m_holdIndex = index;
			targetId = GetItemDataId(m_holdType, m_holdIndex);
			if (targetId > 0)
			{
				m_enabledScrollBag.Value = false;
				m_enabledScrollBox.Value = false;
				m_rectDrag.SetAnchoredPosition(x, y);
				SetFloatIconEnabled(isEnabled: true, AzurWorld.ItemMgr.getCommonItem(targetId).icon);
				m_goDragTxt.Value = false;
				if (m_holdType == EDragAreaType.Bag)
				{
					PlayBagCellItemDragAnim(m_holdIndex);
				}
			}
		});
	}

	private void OnUI_DragStartHandle(Gesture gesture)
	{
		_ = m_holdIndex;
		_ = 0;
	}

	private void OnUpdateDragPosOfShiftHoldTimer(float deltaTime)
	{
		if (m_isShiftImgHold)
		{
			Vector3 mousePosition = Input.mousePosition;
			m_screenToUIPosVector.x = mousePosition.x;
			m_screenToUIPosVector.y = mousePosition.y;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(m_rectContent, m_screenToUIPosVector, CameraManager.uiCamera, out var localPoint);
			if (m_holdIndex >= 0)
			{
				m_rectDrag.SetAnchoredPosition(localPoint.x, localPoint.y);
			}
		}
	}

	private void OnUI_DragHandle(Gesture gesture)
	{
		CameraManager.uiCamera.ScreenPointToLocalPointInRectangle(m_rectContent, gesture.position.x, gesture.position.y, out var x, out var y);
		m_rectDrag.SetAnchoredPosition(x, y);
	}

	private void OnUI_DragEndHandle(Gesture gesture)
	{
		GameObject currentFirstPickedUIElement = gesture.GetCurrentFirstPickedUIElement();
		if (m_holdIndex >= 0)
		{
			EDragAreaType holdInfo = GetHoldInfo(currentFirstPickedUIElement, out var index);
			if (index >= 0)
			{
				HandleDragEffect(m_holdType, m_holdIndex, holdInfo, index);
			}
		}
		EndDrag();
	}

	private void OnUI_ClickHandle(Gesture gesture)
	{
		GameObject currentFirstPickedUIElement = gesture.GetCurrentFirstPickedUIElement();
		if (HandleDragEffectWhenClick(currentFirstPickedUIElement))
		{
			return;
		}
		GameObject go = gesture.go;
		EDragAreaType holdInfo = GetHoldInfo(go, out var index);
		if (holdInfo != EDragAreaType.Bag)
		{
			return;
		}
		if (m_isShiftDown)
		{
			if (m_holdIndex < 0 && index >= 0 && index != m_holdIndex)
			{
				m_selectHoldingType = EQuickSelect.StartSelect;
			}
			else if (m_holdIndex >= 0 && index < 0)
			{
				m_selectHoldingType = EQuickSelect.StopSelect;
			}
			else if (m_holdIndex >= 0 && index != m_holdIndex)
			{
				m_selectHoldingType = EQuickSelect.StopSelect;
			}
			else if (m_holdIndex >= 0 && index == m_holdIndex)
			{
				m_selectHoldingType = EQuickSelect.GiveHalf;
			}
		}
		if (m_selectHoldingType == EQuickSelect.StartSelect)
		{
			m_holdIndex = index;
			m_holdType = holdInfo;
			int itemDataNum = GetItemDataNum(m_holdType, m_holdIndex);
			m_holdNum = (int)math.ceil((float)itemDataNum / 2f);
			SetIsShiftImgHold(isHold: true);
		}
		else if (m_selectHoldingType == EQuickSelect.StopSelect)
		{
			ResetHoldState();
			SetIsShiftImgHold(isHold: false);
		}
		else if (m_selectHoldingType == EQuickSelect.GiveHalf)
		{
			m_holdNum = (int)math.ceil((float)m_holdNum / 2f);
		}
		if (m_isShiftImgHold)
		{
			int itemDataId = GetItemDataId(m_holdType, m_holdIndex);
			SyncFloatIconPos();
			SetFloatIconEnabled(isEnabled: true, AzurWorld.ItemMgr.getCommonItem(itemDataId).icon);
		}
		else
		{
			SetFloatIconEnabled(isEnabled: false);
		}
	}

	private void EndDrag()
	{
		if (m_holdType == EDragAreaType.Bag && m_holdIndex >= 0)
		{
			PlayBagCellItemEndDragAnim();
		}
		if (!m_isShiftImgHold)
		{
			ResetHoldState();
		}
		SetFloatIconEnabled(isEnabled: false);
		m_enabledScrollBag.Value = true;
		m_enabledScrollBox.Value = true;
	}

	private void ConfigTouch(bool isAdd)
	{
		if (isAdd)
		{
			ScreenTouch.OnUI_Touch += OnUI_TouchHandle;
			ScreenTouch.OnUI_DragStart += OnUI_DragStartHandle;
			ScreenTouch.OnUI_Drag += OnUI_DragHandle;
			ScreenTouch.OnUI_DragEnd += OnUI_DragEndHandle;
			ScreenTouch.OnUI_Click += OnUI_ClickHandle;
		}
		else
		{
			ScreenTouch.OnUI_Touch -= OnUI_TouchHandle;
			ScreenTouch.OnUI_DragStart -= OnUI_DragStartHandle;
			ScreenTouch.OnUI_Drag -= OnUI_DragHandle;
			ScreenTouch.OnUI_DragEnd -= OnUI_DragEndHandle;
			ScreenTouch.OnUI_Click -= OnUI_ClickHandle;
		}
	}

	private bool HandleDragEffect(EDragAreaType fromType, int fromIndex, EDragAreaType toType, int toIndex, int num = 0)
	{
		if (fromType == EDragAreaType.Bag && toType == EDragAreaType.Bag)
		{
			return false;
		}
		if (fromType == EDragAreaType.Bag && toType == EDragAreaType.Box)
		{
			BagManager.BagItemData bagItemData = m_bagItems.get_Item(fromIndex);
			TDHomeSeeds configByItemId = TDHomeSeedsTable.GetConfigByItemId(bagItemData.itemId);
			if (!WorldAdapter.CheckConditionIsComplete(configByItemId.cropUnlockCondition, isGroup: true))
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(WorldAdapter.GetConditionTipDesc(configByItemId.cropUnlockCondition, isGroup: true));
				return false;
			}
			SetIsShiftImgHold(isHold: false);
			ResetHoldState();
			int itemNum = ((num > 0) ? num : bagItemData.itemNum);
			ulong boxSeedGuid = GetBoxSeedGuid(bagItemData.itemId);
			AddPendingBoxItemAnimation(boxSeedGuid);
			m_autoData.Req_OperateSeed(HomeOperateAutoWorkType.HoawtAdd, (uint)bagItemData.itemId, (uint)itemNum, boxSeedGuid, null);
		}
		else if (fromType == EDragAreaType.Box && toType == EDragAreaType.Bag)
		{
			CommonItem commonItem = m_boxItems.get_Item(fromIndex);
			int itemNum2 = ((num > 0) ? num : ((int)commonItem.itemNum));
			AddPendingBoxItemAnimation(commonItem.guid);
			m_autoData.Req_OperateSeed(HomeOperateAutoWorkType.HoawtDel, commonItem.itemId, (uint)itemNum2, commonItem.guid, null);
		}
		else if (fromIndex < m_boxItems.Count && fromIndex >= 0 && toIndex < m_boxItems.Count && toIndex >= 0)
		{
			CommonItem commonItem2 = m_boxItems.get_Item(fromIndex);
			CommonItem commonItem3 = m_boxItems.get_Item(toIndex);
			AddPendingBoxItemAnimation(commonItem2.guid);
			AddPendingBoxItemAnimation(commonItem3.guid);
			m_autoData.Req_ExchangeSeed((uint)commonItem2.guid, (uint)commonItem3.guid);
		}
		return true;
	}

	private bool HandleDragEffectWhenClick(GameObject uiGo)
	{
		if (m_holdType == EDragAreaType.None || m_holdIndex < 0)
		{
			return false;
		}
		EDragAreaType holdInfo = GetHoldInfo(uiGo, out var index);
		if (index < 0 || index == m_holdIndex)
		{
			return false;
		}
		if (HandleDragEffect(m_holdType, m_holdIndex, holdInfo, index, m_holdNum))
		{
			PlayBagCellItemEndDragAnim();
			ResetHoldState();
			SetIsShiftImgHold(isHold: false);
			SetFloatIconEnabled(isEnabled: false);
			m_enabledScrollBag.Value = true;
			m_enabledScrollBox.Value = true;
		}
		return true;
	}

	private void PlayBagCellItemDragAnim(int index)
	{
		CellIconHomeBag cellByIndex = m_grid_bagCellIconHomeBagTable.GetCellByIndex(index);
		if (cellByIndex != null)
		{
			cellByIndex.PlayDragAnim();
			m_dragBagCell = cellByIndex;
		}
		else
		{
			m_dragBagCell = null;
		}
	}

	private void PlayBagCellItemEndDragAnim()
	{
		if (m_dragBagCell != null)
		{
			m_dragBagCell.PlayEndDragAnim();
		}
		m_dragBagCell = null;
	}

	private void SetFloatIconEnabled(bool isEnabled, string iconPath = "")
	{
		if (!string.IsNullOrEmpty(iconPath))
		{
			m_imgDrag.Value = iconPath;
		}
		if (isEnabled)
		{
			m_txtDragNum.Value = m_holdNum.ToString();
			m_goDragTxt.Value = true;
		}
		m_rectDrag.gameObject.ActiveTrans(isEnabled);
	}

	private void SyncFloatIconPos(GameObject go = null)
	{
		GameObject gameObject = ((go != null) ? go : GamepadUtility.GetCurrentSelectedGameObject());
		Vector3 vector = CameraManager.uiCamera.WorldToScreenPoint(gameObject.transform.position);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(m_rectContent, vector, CameraManager.uiCamera, out var localPoint);
		localPoint.y += 80f;
		m_rectDrag.SetAnchoredPosition(localPoint.x, localPoint.y);
	}

	public void OnEsc()
	{
		if (InputManager.IsEnableGamePad && (m_gamepadOperationType != GamepadOperationType.Normal || m_activeTip.Value))
		{
			HandleGamepadEsc();
		}
		else
		{
			OnClick_ClosePage();
		}
	}

	private void OnTipOpenGamepad()
	{
		InputManager.GetAction("UI/Submit").Disable();
		m_navBinding.navigationEnabled = false;
		m_isNumTipShown = true;
		RefreshBottomTips();
	}

	private void OnTipCloseGamepad()
	{
		InputManager.GetAction("UI/Submit").Enable();
		m_navBinding.navigationEnabled = true;
		m_navBinding.SelectArea("AreaBag");
		SetSelectType(EDragAreaType.Bag);
		m_isNumTipShown = false;
		RefreshBottomTips();
	}

	private void OnShortCut_HomeCropShift(bool isPress)
	{
		m_isShiftDown = isPress;
	}

	private void OnShortCut_PageHomeCropBoxSwitchArea(bool isPress)
	{
		if (CheckIsGamepad() && m_gamepadOperationType == GamepadOperationType.Normal && !m_activeTip.Value)
		{
			m_isFocusBag = !m_isFocusBag;
			if (m_isFocusBag)
			{
				InputManager.GetAction("UI/Submit").Enable();
				m_navBinding.SelectArea("AreaBag");
				SetSelectType(EDragAreaType.Bag);
			}
			else
			{
				InputManager.GetAction("UI/Submit").Disable();
				m_navBinding.SelectArea("AreaStorage");
				ResetSelectState();
			}
			RefreshBottomTips();
		}
	}

	private void OnShortCut_PageHomeCropBoxExecute(bool isPress)
	{
		if (CheckIsGamepad() && m_gamepadOperationType == GamepadOperationType.Normal && !m_isFocusBag)
		{
			CellIconHomeBox boxSelected = GetBoxSelected();
			if (boxSelected != null && !boxSelected.IsDataNull)
			{
				boxSelected.TryPerformClickRemoveBtn();
			}
		}
	}

	private bool TryQuickSaveBagItem(int index)
	{
		if (!CheckIsGamepad() || m_gamepadOperationType != GamepadOperationType.Normal || !m_isFocusBag || m_activeTip.Value)
		{
			return false;
		}
		if (index < 0 || index >= m_bagItems.Count)
		{
			return false;
		}
		bool flag = IsQuickSaveAllPressed();
		bool flag2 = m_isQuickSaveHalfDown || IsQuickSaveHalfPressed();
		if (!flag && !flag2)
		{
			return false;
		}
		int num = ((!flag) ? ((int)math.ceil((float)m_bagItems.get_Item(index).itemNum / 2f)) : 0);
		if (!HandleDragEffect(EDragAreaType.Bag, index, EDragAreaType.Box, 1, num))
		{
			return false;
		}
		SetSelectType(EDragAreaType.None);
		return true;
	}

	private static bool IsQuickSaveAllPressed()
	{
		if (InputManager.GetCurrentDevice(includeVirtualMouse: false) is Gamepad gamepad && InputManager.IsEnableGamePad)
		{
			if (!gamepad.rightTrigger.isPressed)
			{
				return gamepad.rightTrigger.ReadValue() > 0.1f;
			}
			return true;
		}
		return false;
	}

	private static bool IsQuickSaveHalfPressed()
	{
		if (InputManager.GetCurrentDevice(includeVirtualMouse: false) is Gamepad gamepad && InputManager.IsEnableGamePad)
		{
			if (!gamepad.rightShoulder.isPressed)
			{
				return gamepad.rightShoulder.ReadValue() > 0.1f;
			}
			return true;
		}
		return false;
	}

	private void OnShortCut_PageHomeCropBoxQuickSaveHalf(bool isPress)
	{
		m_isQuickSaveHalfDown = isPress;
	}

	private void OnShortCut_CommonConfirm(bool isPress)
	{
		if (!CheckIsGamepad() || m_isFocusBag)
		{
			return;
		}
		CellIconHomeBox boxSelected = GetBoxSelected();
		if (boxSelected == null || boxSelected.IsDataNull)
		{
			return;
		}
		if (m_gamepadOperationType == GamepadOperationType.BoxSwap)
		{
			if (m_dragBoxCell != null)
			{
				if (m_dragBoxCell.Index != boxSelected.Index)
				{
					HandleDragEffect(EDragAreaType.Box, m_dragBoxCell.Index, EDragAreaType.Box, boxSelected.Index);
				}
				ClearOperationStatus();
			}
		}
		else
		{
			m_gamepadOperationType = GamepadOperationType.BoxSwap;
			m_dragBoxCell = boxSelected;
			m_dragBoxCell.SetAlpha(0.5f);
			m_holdNum = (int)m_dragBoxCell.ItemData.itemNum;
			SetFloatIconEnabled(isEnabled: true, AzurWorld.ItemMgr.getCommonItem((int)m_dragBoxCell.ItemData.itemId).icon);
			SyncFloatIconPos();
		}
		RefreshBottomTips();
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		ShowPCTip(!InputManager.IsEnableGamePad);
		ClearOperationStatus();
		if (InputManager.IsEnableGamePad && (!m_isFocusBag || m_activeTip.Value))
		{
			InputManager.GetAction("UI/Submit").Disable();
		}
		else
		{
			InputManager.GetAction("UI/Submit").Enable();
		}
	}

	private void OnUINavigate(Vector2 axis)
	{
		if (CheckIsGamepad() && m_gamepadOperationType == GamepadOperationType.BoxSwap)
		{
			SyncFloatIconPos();
		}
	}

	private void RegisterShortCut(bool isShow)
	{
		if (AppConfigManager.IsPcPlatformForUI)
		{
			if (isShow)
			{
				InputManager.AddKeyListener(EInputKeyType.EHomeCropShift, OnShortCut_HomeCropShift);
			}
			else
			{
				InputManager.RemoveKeyListener(EInputKeyType.EHomeCropShift, OnShortCut_HomeCropShift);
			}
		}
		if (AppConfigManager.IsPcPlatformForUI || AppConfigManager.IsMobilePlatformForUI)
		{
			RegisterGamepadShortcut(isShow);
		}
	}

	private void RegisterGamepadShortcut(bool isShow)
	{
		if (isShow)
		{
			InputManager.AddKeyListener(EInputKeyType.EPageHomeCropBoxSwitchArea, OnShortCut_PageHomeCropBoxSwitchArea);
			InputManager.AddKeyListener(EInputKeyType.EPageHomeCropBoxExecute, OnShortCut_PageHomeCropBoxExecute);
			InputManager.AddKeyListener(EInputKeyType.EPageHomeCropBoxQuickSaveHalf, OnShortCut_PageHomeCropBoxQuickSaveHalf);
			InputManager.AddKeyListener(EInputKeyType.ECommonConfirm, OnShortCut_CommonConfirm);
		}
		else
		{
			InputManager.RemoveKeyListener(EInputKeyType.EPageHomeCropBoxSwitchArea, OnShortCut_PageHomeCropBoxSwitchArea);
			InputManager.RemoveKeyListener(EInputKeyType.EPageHomeCropBoxExecute, OnShortCut_PageHomeCropBoxExecute);
			InputManager.RemoveKeyListener(EInputKeyType.EPageHomeCropBoxQuickSaveHalf, OnShortCut_PageHomeCropBoxQuickSaveHalf);
			InputManager.RemoveKeyListener(EInputKeyType.ECommonConfirm, OnShortCut_CommonConfirm);
		}
	}

	private bool CheckIsGamepad()
	{
		bool isEnableGamePad = InputManager.IsEnableGamePad;
		if (!isEnableGamePad)
		{
			ResetGamepadParams();
		}
		return isEnableGamePad;
	}

	private void ResetGamepadParams()
	{
		m_isFocusBag = true;
		m_isNumTipShown = false;
		m_isQuickSaveHalfDown = false;
		m_gamepadOperationType = GamepadOperationType.Normal;
	}

	private void HandleGamepadEsc()
	{
		ShowItemTip(isShow: false);
		if (m_gamepadOperationType != GamepadOperationType.Normal)
		{
			ClearOperationStatus();
			RefreshBottomTips();
		}
	}

	private void ClearOperationStatus()
	{
		m_gamepadOperationType = GamepadOperationType.Normal;
		if (m_isFocusBag)
		{
			m_navBinding.SelectArea("AreaBag");
			SetSelectType(EDragAreaType.Bag);
		}
		else
		{
			m_navBinding.SelectArea("AreaStorage");
			ResetSelectState();
		}
		SetFloatIconEnabled(isEnabled: false);
		m_dragBagCell?.SetAlpha(1f);
		m_dragBoxCell?.SetAlpha(1f);
	}

	private void RefreshBottomTips()
	{
		string text = "";
		if (m_gamepadOperationType == GamepadOperationType.Normal)
		{
			if (m_isNumTipShown)
			{
				text = "GroupNumTip";
			}
			else
			{
				text = ((!m_isFocusBag) ? "GroupBox" : "GroupBag");
			}
		}
		else if (m_gamepadOperationType == GamepadOperationType.BoxSwap)
		{
			text = "GroupBoxSwap";
		}
		if (!string.IsNullOrEmpty(text))
		{
			BottomGamepadCutsEventArgs e = new BottomGamepadCutsEventArgs
			{
				isLuaEvent = true,
				moduleOrPageName = name,
				changeGroupName = text
			};
			e.luaTable = LuaManager.GetLuaEnv().NewTable();
			e.luaTable.Set("moduleOrPageName", name);
			e.luaTable.Set("changeGroupName", text);
			ExternalManager.DispatchEvent(EExternalEventType.BottomGamepadCutsGroupChange, e);
			e.luaTable.Dispose();
		}
	}
}
