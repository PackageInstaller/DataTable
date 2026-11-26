using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[CSPage("pageWildCollectionBuildingInfo")]
public class PageWildCollectionBuildingInfo : Page
{
	protected const string TXT_NAME = "txt_name";

	protected const string ON_CLICK_CLOSE = "onClick_close";

	protected const string TXT_TITLE = "txt_title";

	protected const string ON_CLICK_UNLOCK = "onClickUnlock";

	protected const string ACTIVE_COST_PART = "activeCostPart";

	protected const string ACTIVE_UNLOCK = "activeUnlock";

	protected const string ACTIVE_UNLOCKED_TXT = "activeUnlockedTxt";

	protected const string TXT_UNLOCKED = "txtUnlocked";

	protected const string TXT_BTN = "txtBtn";

	protected const string ACTIVE_CONDITION_PART = "activeConditionPart";

	protected const string TXT_MATERIAL_NOT_ENOUGH = "txtMaterialNotEnough";

	protected const string ACTIVE_MATERIAL_NOT_ENOUGH = "activeMaterialNotEnough";

	protected const string ACTIVE_MATERIAL_ENOUGH = "activeMaterialEnough";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LButtonBinderWrap<UnityAction> m_onClickClose;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LButtonBinderWrap<UnityAction> m_onClickUnlock;

	protected GameObjectBinderWrapBool m_activeCostPart;

	protected GameObjectBinderWrapBool m_activeUnlock;

	protected GameObjectBinderWrapBool m_activeUnlockedTxt;

	protected LTextMeshProUGUIBinderWrap<string> m_txtUnlocked;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBtn;

	protected GameObjectBinderWrapBool m_activeConditionPart;

	protected LTextMeshProUGUIBinderWrap<string> m_txtMaterialNotEnough;

	protected GameObjectBinderWrapBool m_activeMaterialNotEnough;

	protected GameObjectBinderWrapBool m_activeMaterialEnough;

	protected const string ANIM_PAGE = "animPage";

	protected const string RECT_SCROLL_PART = "rect_ScrollPart";

	protected const string SCROLL_RECT = "scrollRect";

	protected const string LIST_COST = "list_cost";

	protected const string RECT_MODULE_BUFF_INFO = "rect_moduleBuffInfo";

	protected Animation m_animPage;

	protected RectTransform m_rectScrollPart;

	protected LScrollView m_scrollRect;

	protected LList m_listCost;

	protected RectTransform m_rectModuleBuffInfo;

	private int m_curWildCollectionGuid;

	private bool bIsUnlocked;

	private bool bIsMaxLevel;

	private bool bCanUpgrade;

	private int delayRefreshTimerId;

	private TDHomeBuildingCollection m_currentBuildingTpl;

	private ModuleWildCollectionBuffInfo m_moduleBuffInfo;

	private TableComponent<CellWildCollectionCostInfo> m_tableCost;

	private readonly List<RewardData> m_materialList = new List<RewardData>();

	private const string BOTTOM_GROUP_VIEWBACK = "ViewBack";

	private const string BOTTOM_GROUP_BACKONLY = "BackOnly";

	public override void BindComponent()
	{
		base.BindComponent();
		m_animPage = bind.GetComponent<Animation>("animPage");
		m_rectScrollPart = bind.GetComponent<RectTransform>("rect_ScrollPart");
		m_scrollRect = bind.GetComponent<LScrollView>("scrollRect");
		m_listCost = bind.GetComponent<LList>("list_cost");
		m_rectModuleBuffInfo = bind.GetComponent<RectTransform>("rect_moduleBuffInfo");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClick_close", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_onClickUnlock = new LButtonBinderWrap<UnityAction>("onClickUnlock", bind);
		m_activeCostPart = new GameObjectBinderWrapBool("activeCostPart", bind);
		m_activeUnlock = new GameObjectBinderWrapBool("activeUnlock", bind);
		m_activeUnlockedTxt = new GameObjectBinderWrapBool("activeUnlockedTxt", bind);
		m_txtUnlocked = new LTextMeshProUGUIBinderWrap<string>("txtUnlocked", bind);
		m_txtBtn = new LTextMeshProUGUIBinderWrap<string>("txtBtn", bind);
		m_activeConditionPart = new GameObjectBinderWrapBool("activeConditionPart", bind);
		m_txtMaterialNotEnough = new LTextMeshProUGUIBinderWrap<string>("txtMaterialNotEnough", bind);
		m_activeMaterialNotEnough = new GameObjectBinderWrapBool("activeMaterialNotEnough", bind);
		m_activeMaterialEnough = new GameObjectBinderWrapBool("activeMaterialEnough", bind);
	}

	public override void Created()
	{
		m_moduleBuffInfo = AddModule<ModuleWildCollectionBuffInfo, GameObject>(this, m_rectModuleBuffInfo.gameObject);
		m_tableCost = AddComponent<TableComponent<CellWildCollectionCostInfo>>();
		LList listCost = m_listCost;
		listCost.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listCost.onAddHandler, new Action<GameObject, int, bool>(OnList_AddCost));
		LList listCost2 = m_listCost;
		listCost2.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Combine(listCost2.onDeleteHandler, new Action<GameObject, int, bool>(OnList_DeleteCost));
		m_onClickClose.Add = OnClickClose;
		m_onClickUnlock.Add = OnClickUnlock;
		m_txtUnlocked.Value = TDWordsTable.Get("ui_home_collection_10");
		m_activeConditionPart.Value = false;
		m_txtBtn.Value = TDWordsTable.Get("ui_home_collection_6");
		m_txtMaterialNotEnough.Value = TDWordsTable.Get("ui_home_collection_7");
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (options is WildCollectionBuildingInfoOptions wildCollectionBuildingInfoOptions)
		{
			m_curWildCollectionGuid = wildCollectionBuildingInfoOptions.wildCollectionGuid;
		}
		RefreshView();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterEvents();
	}

	public override void OnShow()
	{
		base.OnShow();
	}

	public override void OnClose()
	{
		if (delayRefreshTimerId != 0)
		{
			TimerMgr.instance.Stop(delayRefreshTimerId);
			delayRefreshTimerId = 0;
		}
		m_curWildCollectionGuid = 0;
		m_currentBuildingTpl = default;
		m_materialList.Clear();
		UnRegisterEvents();
		base.OnClose();
	}

	private void CheckPlayRefreshAnim()
	{
		if (m_curWildCollectionGuid == 0)
		{
			return;
		}
		WorldCollectBuildData worldCollectBuildData = (StoreManager.GetStore<HomeStore>()?.WorldCollectModule)?.OnGetDataByCollectBuildId(m_curWildCollectionGuid);
		if (worldCollectBuildData != null && worldCollectBuildData.BuildCollectionId > 0 && !bIsUnlocked)
		{
			if (delayRefreshTimerId == 0)
			{
				m_animPage.Play("anim_buildingInfo_unlock");
				delayRefreshTimerId = TimerMgr.instance.Once((float delta) =>
				{
					delayRefreshTimerId = 0;
					RefreshView();
				}, 0.18f);
			}
		}
		else
		{
			RefreshView();
		}
	}

	private void RefreshView()
	{
		if (m_curWildCollectionGuid == 0)
		{
			return;
		}
		HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = StoreManager.GetStore<HomeStore>()?.WorldCollectModule;
		WorldCollectBuildData worldCollectBuildData = homeStoreModule_WorldCollect?.OnGetDataByCollectBuildId(m_curWildCollectionGuid);
		bIsUnlocked = worldCollectBuildData != null && worldCollectBuildData.BuildCollectionId > 0;
		if ((bool)inputActionBinding)
		{
			string groupName = (bIsUnlocked ? "BackOnly" : "ViewBack");
			inputActionBinding.SetBottomCutsGroupInitName(groupName, "Default", bDispatchEvent: true);
		}
		int num = (bIsUnlocked ? homeStoreModule_WorldCollect.OnGetCurLevelByCollectBuildId(m_curWildCollectionGuid) : 0);
		_ = bIsUnlocked;
		TDHomeCollectionWorld data = TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetData(m_curWildCollectionGuid);
		int groupId = data.groupId;
		bIsMaxLevel = bIsUnlocked && num >= TDHomeBuildingCollectionTable.OnGetMaxLevelByCollectGroupId(groupId);
		int level = 1;
		TDHomeBuildingCollection nextBuildingTpl = (m_currentBuildingTpl = TDHomeBuildingCollectionTable.OnGetConfigByGroupAndLevel(groupId, level));
		if (m_currentBuildingTpl.id != 0)
		{
			m_txtTitle.Value = (bIsUnlocked ? TDWordsTable.Get("ui_home_collection_9") : TDWordsTable.Get("ui_home_collection_5"));
			m_txtName.Value = data.localName.value + data.name.value;
			m_moduleBuffInfo.SetData(m_currentBuildingTpl.id, bIsUnlocked);
			m_activeCostPart.Value = !bIsUnlocked;
			m_activeUnlock.Value = !bIsUnlocked;
			m_activeUnlockedTxt.Value = bIsUnlocked;
			if (!bIsUnlocked)
			{
				RefreshMaterialPreview(nextBuildingTpl);
			}
			int num2 = (bIsUnlocked ? 700 : 450);
			m_rectScrollPart.sizeDelta = new Vector2(m_rectScrollPart.sizeDelta.x, num2);
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectModuleBuffInfo);
			bool flag = m_rectModuleBuffInfo.rect.height > (float)num2;
			m_scrollRect.vertical = flag;
			if (!flag)
			{
				m_rectModuleBuffInfo.SetAnchoredPosition(m_rectModuleBuffInfo.anchoredPosition.x, 0f);
			}
		}
	}

	private void RefreshMaterialPreview(TDHomeBuildingCollection nextBuildingTpl)
	{
		if (nextBuildingTpl.id == 0 || string.IsNullOrEmpty(nextBuildingTpl.material))
		{
			return;
		}
		m_materialList.Clear();
		List<RewardData> list = DataUtil.ParseRewardConfig(nextBuildingTpl.material);
		bCanUpgrade = true;
		foreach (RewardData item in list)
		{
			if (AzurWorld.ItemMgr.GetItemNum(item.itemType, item.itemId) < item.itemNum)
			{
				bCanUpgrade = false;
			}
		}
		m_materialList.AddRange(list);
		m_listCost.totalCount = m_materialList.Count;
		m_listCost.ReloadData();
		m_activeMaterialEnough.Value = !bIsUnlocked && bCanUpgrade;
		m_activeMaterialNotEnough.Value = !bIsUnlocked && !bCanUpgrade;
	}

	private void OnClickClose()
	{
		UIManager.Close(name);
	}

	private void OnList_AddCost(GameObject go, int index, bool isAnim)
	{
		CellWildCollectionCostInfo cellWildCollectionCostInfo = m_tableCost.Spawn(go, index);
		m_listCost.SetTableComponent(bAdd: true, index, cellWildCollectionCostInfo);
		cellWildCollectionCostInfo.SetData(m_materialList.get_Item(index));
	}

	private void OnList_DeleteCost(GameObject go, int index, bool isAnim)
	{
		m_tableCost.Despawn(index);
	}

	private void OnClickUnlock()
	{
		if (bCanUpgrade && m_curWildCollectionGuid != 0 && StoreManager.GetStore<HomeStore>().HomeCollectModule.CheckCanFixCollectionBuilding((uint)m_curWildCollectionGuid))
		{
			StoreManager.GetStore<HomeStore>().HomeCollectModule.ReqBuildCollect((uint)m_curWildCollectionGuid, 0u, null);
		}
	}

	private void RegisterEvents()
	{
		EventAdapter<EHomeStoreEvent>.instance.Listen(EHomeStoreEvent.HomeWorldCollectRefreshCollection, OnCollectionRefresh);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESyncBagInfo, OnItemOrCurrencyRefresh);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshPlayerAttributeChangeEvent, OnItemOrCurrencyRefresh);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "Default", EInputKeyType.ESubmit, OnKeyEventUnlock);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "Default", EInputKeyType.EGamepadUI_TouchPad, OnKeyEventToggleTip);
	}

	private void UnRegisterEvents()
	{
		EventAdapter<EHomeStoreEvent>.instance.Cancel(EHomeStoreEvent.HomeWorldCollectRefreshCollection, OnCollectionRefresh);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESyncBagInfo, OnItemOrCurrencyRefresh);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshPlayerAttributeChangeEvent, OnItemOrCurrencyRefresh);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "Default", EInputKeyType.ESubmit, OnKeyEventUnlock);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "Default", EInputKeyType.EGamepadUI_TouchPad, OnKeyEventToggleTip);
	}

	private void OnCollectionRefresh(EHomeStoreEvent id, VarList args)
	{
		if (m_curWildCollectionGuid != 0 && args.GetObject(0) is List<int> list && list.IndexOf(m_curWildCollectionGuid) != -1)
		{
			CheckPlayRefreshAnim();
		}
	}

	private void OnItemOrCurrencyRefresh(EPlayerEvent id, VarList args)
	{
		if (!bIsUnlocked && m_currentBuildingTpl.id != 0)
		{
			RefreshMaterialPreview(m_currentBuildingTpl);
		}
	}

	private void OnKeyEventUnlock(bool isPress)
	{
		if (m_moduleBuffInfo.IsInfoBtnClickable)
		{
			OnClickUnlock();
		}
	}

	private void OnKeyEventToggleTip(bool isPress)
	{
		if (m_moduleBuffInfo.IsInfoBtnClickable)
		{
			m_moduleBuffInfo.ToggleInfoBtn();
		}
	}
}
