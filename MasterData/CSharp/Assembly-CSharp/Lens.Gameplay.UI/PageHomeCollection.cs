using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageHomeCollection")]
public class PageHomeCollection : Page, IEscSystem, IUISystem, ICheckable
{
	protected const string GO_FREE = "go_free";

	protected const string TXT_TIME_FREE = "txt_time_free";

	protected const string TXT_TIME_TITLE = "txt_time_title";

	protected const string GO_WORKING = "go_working";

	protected const string GO_RUNNING = "go_running";

	protected const string TXT_TIME_RUNNING = "txt_time_running";

	protected const string GO_FINISH = "go_finish";

	protected const string GO_BTN_COLLECT_NONE = "go_btn_collect_none";

	protected const string GO_BTN_COLLECT = "go_btn_collect";

	protected const string GO_PAUSE = "go_pause";

	protected const string TXT_PAUSE = "txt_pause";

	protected const string GO_FULL = "go_full";

	protected const string ON_CLICK_COLLECT = "onClick_collect";

	protected const string GO_REWARD_EXP = "goRewardExp";

	protected const string MODULE_HOME_EXP = "moduleHomeExp";

	protected const string TXT_HOME_EXP_GAINS = "txtHomeExpGains";

	protected const string GO_HOME_EXP_GAINS = "goHomeExpGains";

	protected const string TXT_FULL = "txtFull";

	protected const string ON_CLICK_EXP_BUBBLE = "onClickExpBubble";

	protected const string ON_CLICK_BTN_CHANGE_PLAN = "onClickBtnChangePlan";

	protected const string ACTIVE_BTN_CHANGE_PLAN = "activeBtnChangePlan";

	protected const string ACTIVE_SINGLE_PREVIEW = "activeSinglePreview";

	protected const string ACTIVE_MULTI_PREVIEW = "activeMultiPreview";

	protected const string ON_CLICK_MANAGE_BTN = "onClickManageBtn";

	protected const string TXT_BTN = "txtBtn";

	protected GameObjectBinderWrapBool m_goFree;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTimeFree;

	protected GameObjectBinderWrapBool m_txtTimeTitle;

	protected GameObjectBinderWrapBool m_goWorking;

	protected GameObjectBinderWrapBool m_goRunning;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTimeRunning;

	protected GameObjectBinderWrapBool m_goFinish;

	protected GameObjectBinderWrapBool m_goBtnCollectNone;

	protected GameObjectBinderWrapBool m_goBtnCollect;

	protected GameObjectBinderWrapBool m_goPause;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPause;

	protected GameObjectBinderWrapBool m_goFull;

	protected LButtonBinderWrap<UnityAction> m_onClickCollect;

	protected GameObjectBinderWrapBool m_goRewardExp;

	protected UIBindingBinderWrap<ModuleHomeExpLabel> m_moduleHomeExp;

	protected LTextMeshProUGUIBinderWrap<string> m_txtHomeExpGains;

	protected GameObjectBinderWrapBool m_goHomeExpGains;

	protected LTextMeshProUGUIBinderWrap<string> m_txtFull;

	protected LButtonBinderWrap<UnityAction> m_onClickExpBubble;

	protected LButtonBinderWrap<UnityAction> m_onClickBtnChangePlan;

	protected GameObjectBinderWrapBool m_activeBtnChangePlan;

	protected GameObjectBinderWrapBool m_activeSinglePreview;

	protected GameObjectBinderWrapBool m_activeMultiPreview;

	protected LButtonBinderWrap<UnityAction> m_onClickManageBtn;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBtn;

	protected const string RECT_TYPE_REWARD_PREVIEW = "rect_TypeRewardPreview";

	protected const string RECT_MODULE_ACTIVATED_WILD_COLLECTION_INFOS = "rect_moduleActivatedWildCollectionInfos";

	protected const string RECT_MODULE_STATION = "rect_moduleStation";

	protected const string GRID_PREVIEW = "grid_preview";

	protected const string GRID_OUTPUT = "grid_output";

	protected RectTransform m_rectTypeRewardPreview;

	protected RectTransform m_rectModuleActivatedWildCollectionInfos;

	protected RectTransform m_rectModuleStation;

	protected LGridView m_gridPreview;

	protected LGridView m_gridOutput;

	private uint m_buildGuid;

	private int m_BuildId;

	private uint m_PlanId;

	private bool m_HasMultiPlan;

	private int m_tickTimerId = -1;

	private ModuleStationInfo m_moduleStationInfo;

	private ModuleActivatedWildCollectionInfos m_moduleActivatedWildCollectionInfos;

	private CellHomeCollectionTypeRewardPreview m_cellHomeCollectionTypeRewardPreview;

	private List<LuaTable> m_conditionNodeList;

	private List<CellCollectionPreviewParams> m_CollectionPreviewParamsList = new List<CellCollectionPreviewParams>();

	private List<CellCollectionOutputParams> m_CollectionOutputParamsList = new List<CellCollectionOutputParams>();

	private Dictionary<int, CellCollectionPreview> m_previewCellDict = new Dictionary<int, CellCollectionPreview>();

	private TableComponent<CellCollectionPreview> m_previewCellComp;

	private TableComponent<CellCollectionOutput> m_outputCellComp;

	private TimerComponent timer;

	protected const string INPUT_AREA_MULTI_PREVIEW = "multiPreview";

	private int cacheTimerId = -1;

	private HomeStore store => StoreManager.GetStore<HomeStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectTypeRewardPreview = bind.GetComponent<RectTransform>("rect_TypeRewardPreview");
		m_rectModuleActivatedWildCollectionInfos = bind.GetComponent<RectTransform>("rect_moduleActivatedWildCollectionInfos");
		m_rectModuleStation = bind.GetComponent<RectTransform>("rect_moduleStation");
		m_gridPreview = bind.GetComponent<LGridView>("grid_preview");
		m_gridOutput = bind.GetComponent<LGridView>("grid_output");
		m_goFree = new GameObjectBinderWrapBool("go_free", bind);
		m_txtTimeFree = new LTextMeshProUGUIBinderWrap<string>("txt_time_free", bind);
		m_txtTimeTitle = new GameObjectBinderWrapBool("txt_time_title", bind);
		m_goWorking = new GameObjectBinderWrapBool("go_working", bind);
		m_goRunning = new GameObjectBinderWrapBool("go_running", bind);
		m_txtTimeRunning = new LTextMeshProUGUIBinderWrap<string>("txt_time_running", bind);
		m_goFinish = new GameObjectBinderWrapBool("go_finish", bind);
		m_goBtnCollectNone = new GameObjectBinderWrapBool("go_btn_collect_none", bind);
		m_goBtnCollect = new GameObjectBinderWrapBool("go_btn_collect", bind);
		m_goPause = new GameObjectBinderWrapBool("go_pause", bind);
		m_txtPause = new LTextMeshProUGUIBinderWrap<string>("txt_pause", bind);
		m_goFull = new GameObjectBinderWrapBool("go_full", bind);
		m_onClickCollect = new LButtonBinderWrap<UnityAction>("onClick_collect", bind);
		m_goRewardExp = new GameObjectBinderWrapBool("goRewardExp", bind);
		m_moduleHomeExp = new UIBindingBinderWrap<ModuleHomeExpLabel>("moduleHomeExp", bind, this);
		m_txtHomeExpGains = new LTextMeshProUGUIBinderWrap<string>("txtHomeExpGains", bind);
		m_goHomeExpGains = new GameObjectBinderWrapBool("goHomeExpGains", bind);
		m_txtFull = new LTextMeshProUGUIBinderWrap<string>("txtFull", bind);
		m_onClickExpBubble = new LButtonBinderWrap<UnityAction>("onClickExpBubble", bind);
		m_onClickBtnChangePlan = new LButtonBinderWrap<UnityAction>("onClickBtnChangePlan", bind);
		m_activeBtnChangePlan = new GameObjectBinderWrapBool("activeBtnChangePlan", bind);
		m_activeSinglePreview = new GameObjectBinderWrapBool("activeSinglePreview", bind);
		m_activeMultiPreview = new GameObjectBinderWrapBool("activeMultiPreview", bind);
		m_onClickManageBtn = new LButtonBinderWrap<UnityAction>("onClickManageBtn", bind);
		m_txtBtn = new LTextMeshProUGUIBinderWrap<string>("txtBtn", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleHomeExp.Dispose();
	}

	public override void Created()
	{
		m_onClickCollect.Add = OnClickCollect;
		m_onClickExpBubble.Add = OnClickExpBubble;
		m_onClickBtnChangePlan.Add = OnClickChangePlan;
		m_onClickManageBtn.Add = OnClick_PetManageBtn;
		m_moduleStationInfo = AddModule<ModuleStationInfo, GameObject>(this, m_rectModuleStation.gameObject);
		m_moduleActivatedWildCollectionInfos = AddModule<ModuleActivatedWildCollectionInfos, GameObject>(this, m_rectModuleActivatedWildCollectionInfos.gameObject);
		m_cellHomeCollectionTypeRewardPreview = AddModule<CellHomeCollectionTypeRewardPreview, GameObject>(this, m_rectTypeRewardPreview.gameObject);
		m_previewCellComp = AddComponent<TableComponent<CellCollectionPreview>>();
		m_outputCellComp = AddComponent<TableComponent<CellCollectionOutput>>();
		LGridView gridPreview = m_gridPreview;
		gridPreview.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(gridPreview.cellOnUseDelegate, new CellOnUseDelegate(OnPreviewCellUse));
		LGridView gridPreview2 = m_gridPreview;
		gridPreview2.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Combine(gridPreview2.cellOnUnuseDelegate, new CellOnUnUseDelegate(OnPreviewCellUnuse));
		LGridView gridOutput = m_gridOutput;
		gridOutput.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(gridOutput.cellOnUseDelegate, new CellOnUseDelegate(OnOutputCellUse));
		LGridView gridOutput2 = m_gridOutput;
		gridOutput2.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Combine(gridOutput2.cellOnUnuseDelegate, new CellOnUnUseDelegate(OnOutputCellUnuse));
		timer = AddComponent<TimerComponent>();
		m_txtFull.Value = TDWordsTable.Get("ui_home_building_homecollection_limit");
		m_txtBtn.Value = TDWordsTable.Get("home_pet_hire_note8");
	}

	public bool Check(UIOptions options)
	{
		if (options is LuaUIOptions luaUIOptions)
		{
			LuaTable luaTable = luaUIOptions.Get<LuaTable>("jumpParams");
			if (luaTable != null)
			{
				if (luaTable.ContainsKey(1))
				{
					int num = luaTable.Get<int>(1);
					foreach (KeyValuePair<uint, HomeCollectBuildData> item in StoreManager.GetStore<HomeStore>().HomeCollectModule.GetAllCollection())
					{
						if (item.Value.HomeCollectionId == num)
						{
							return true;
						}
					}
					AzurWorld.FlymsgManager.ShowNormalMsgByKey("notice_homecollect_jump_losttarget");
				}
				return false;
			}
			uint buildGuid = luaUIOptions.Get<uint>("buildingGuid");
			luaUIOptions.Get<uint>("buildType");
			luaUIOptions.Get<uint>("buildingId");
			return store.HomeCollectModule.GetDataByBuildGuid(buildGuid) != null;
		}
		return false;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (options is LuaUIOptions luaUIOptions)
		{
			LuaTable luaTable = luaUIOptions.Get<LuaTable>("jumpParams");
			if (luaTable != null && luaTable.ContainsKey(1))
			{
				int num = luaTable.Get<int>(1);
				foreach (KeyValuePair<uint, HomeCollectBuildData> item in StoreManager.GetStore<HomeStore>().HomeCollectModule.GetAllCollection())
				{
					HomeCollectBuildData value = item.Value;
					if (value.HomeCollectionId == num)
					{
						m_buildGuid = value.BuildGuid;
						break;
					}
				}
			}
			else
			{
				m_buildGuid = luaUIOptions.Get<uint>("buildingGuid");
				luaUIOptions.Get<uint>("buildType");
				luaUIOptions.Get<uint>("buildingId");
			}
		}
		RegisterEvents();
		RefreshPage();
		if ((bool)navigationBinding)
		{
			navigationBinding.OnInitCompleted += OnNavigationInitCompleted;
		}
	}

	public override void RefreshPagePanel()
	{
		uint num = 0u;
		if (options is LuaUIOptions luaUIOptions)
		{
			LuaTable luaTable = luaUIOptions.Get<LuaTable>("jumpParams");
			if (luaTable != null && luaTable.ContainsKey(1))
			{
				int num2 = luaTable.Get<int>(1);
				foreach (KeyValuePair<uint, HomeCollectBuildData> item in StoreManager.GetStore<HomeStore>().HomeCollectModule.GetAllCollection())
				{
					HomeCollectBuildData value = item.Value;
					if (value.HomeCollectionId == num2)
					{
						num = value.BuildGuid;
						break;
					}
				}
			}
			else
			{
				num = luaUIOptions.Get<uint>("buildingGuid");
			}
		}
		if (m_buildGuid != num)
		{
			m_buildGuid = num;
			RefreshPage();
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		HomeCollectBuildData collectionData = GetCollectionData();
		if (collectionData != null && TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetData(collectionData.HomeCollectionId).id == 130021)
		{
			AzurWorld.guideMgr.TryTriggerGuideByParams(3042, 1);
		}
		RefreshPreviewListMask(active: true);
		PlayOpenAudio();
	}

	public override void OnHide()
	{
		base.OnHide();
		RefreshPreviewListMask(active: false);
	}

	public override void OnClose()
	{
		if ((bool)navigationBinding)
		{
			navigationBinding.OnInitCompleted -= OnNavigationInitCompleted;
		}
		UnregisterEvents();
		StopTimer();
		m_previewCellDict.Clear();
		base.OnClose();
	}

	public void OnEsc()
	{
		OnClickClose();
	}

	private void RegisterEvents()
	{
		EventAdapter<EHomeStoreEvent>.instance.Listen(EHomeStoreEvent.HomeHomeCollectRefreshCollection, OnEventRefreshCollection);
		EventAdapter<EHomeStoreEvent>.instance.Listen(EHomeStoreEvent.HomeBuildSync, OnHomeBuildSync);
		EventAdapter<EPetStoreEvent>.instance.Listen(EPetStoreEvent.refreshSatiety, OnRefreshSatiety);
	}

	private void UnregisterEvents()
	{
		EventAdapter<EHomeStoreEvent>.instance.Cancel(EHomeStoreEvent.HomeHomeCollectRefreshCollection, OnEventRefreshCollection);
		EventAdapter<EHomeStoreEvent>.instance.Cancel(EHomeStoreEvent.HomeBuildSync, OnHomeBuildSync);
		EventAdapter<EPetStoreEvent>.instance.Cancel(EPetStoreEvent.refreshSatiety, OnRefreshSatiety);
	}

	private void OnClickClose()
	{
		UIManager.Close(name);
	}

	private void OnClickCollect()
	{
		uint oldLevel = StoreManager.GetStore<HomeStore>().LevelModule.GetCurHomeLevel();
		uint oldExp = StoreManager.GetStore<HomeStore>().LevelModule.GetCurHomeLevelExp();
		store.HomeCollectModule.ReqCollectTarget(m_buildGuid, (int errorCode, object msgData) =>
		{
			AliveVoiceManager.PlayEntityVoice("Home_GatheringComplete", isDefaultHero: true);
			HomeUtil.OnHandleShowReapRewardsPanel(oldLevel, oldExp, msgData, WorldMapBuildType.WmbtHomeCollect);
			InitOutputList(needSort: true);
		}, showRewards: false);
	}

	private void OnClickExpBubble()
	{
		OnClickCollect();
	}

	private void OnClickChangePlan()
	{
		OpenTypeSelectPage();
	}

	private void OnClick_PetManageBtn()
	{
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(170))
		{
			int filterLabor = m_moduleStationInfo.NeedLaborType();
			UIManager.Open("pageHomeLaborManage", new HomePetMgrOption
			{
				FilterLabor = filterLabor
			});
		}
	}

	private void RefreshPage(bool needSort = true)
	{
		HomeCollectBuildData collectionData = GetCollectionData();
		if (collectionData != null)
		{
			if (collectionData.BuildId != m_BuildId || collectionData.PlanId != m_PlanId)
			{
				m_BuildId = collectionData.BuildId;
				m_PlanId = collectionData.PlanId;
				m_HasMultiPlan = HasMultiplePlans();
				m_activeBtnChangePlan.Value = m_HasMultiPlan;
				m_activeSinglePreview.Value = !m_HasMultiPlan;
				m_activeMultiPreview.Value = m_HasMultiPlan;
				InitPreviewList();
			}
			InitOutputList(needSort);
			RefreshPauseState();
			m_moduleStationInfo.SetHomeCollectionModule(collectionData.BuildGuid, collectionData.BuildId);
			m_moduleActivatedWildCollectionInfos.SetData(collectionData.HomeCollectionId);
		}
	}

	private HomeCollectBuildData GetCollectionData()
	{
		return store.HomeCollectModule.GetDataByBuildGuid(m_buildGuid);
	}

	public bool HasMultiplePlans()
	{
		HomeCollectBuildData collectionData = GetCollectionData();
		if (collectionData == null)
		{
			return false;
		}
		TDHomeBuildingHomecollection data = TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetData(collectionData.HomeCollectionId);
		if (data.id != 0 && data.planID != null)
		{
			return data.planID.Count > 1;
		}
		return false;
	}

	public void OpenTypeSelectPage()
	{
		if (AzurWorld.HomeMgr != null && AzurWorld.HomeMgr.isInHome)
		{
			PageHomeCollectionTypeSelectOptions pageHomeCollectionTypeSelectOptions = ClassManager.Get<PageHomeCollectionTypeSelectOptions>();
			pageHomeCollectionTypeSelectOptions.buildGuid = m_buildGuid;
			UIManager.Open("pageHomeCollectionTypeSelect", pageHomeCollectionTypeSelectOptions);
		}
		else
		{
			AzurWorld.FlymsgManager.ShowNormalMsgByKey("ui_home_collection_plan_switch_condition_tip");
		}
	}

	private void OnPreviewCellUse(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		CellCollectionPreview cellCollectionPreview = m_previewCellComp.Spawn(cell.gameObject, id);
		if (id < m_CollectionPreviewParamsList.Count)
		{
			CellCollectionPreviewParams data = m_CollectionPreviewParamsList.get_Item(id);
			cellCollectionPreview.SetData(id, data, enableLine: true);
		}
		m_previewCellDict.set_Item(id, cellCollectionPreview);
	}

	private void OnPreviewCellUnuse(LTableViewCell cell)
	{
		int id = cell.id;
		if (m_previewCellDict.TryGetValue(id, out var _))
		{
			m_previewCellComp.Despawn(id);
			m_previewCellDict.Remove(id);
		}
	}

	private void InitPreviewList()
	{
		HomeCollectBuildData collectionData = GetCollectionData();
		if (collectionData == null)
		{
			return;
		}
		if (m_HasMultiPlan)
		{
			m_cellHomeCollectionTypeRewardPreview.SetPreviewData(m_buildGuid, (int)m_PlanId);
			return;
		}
		List<HomeCollectionDropShow> allShowProducts = TDHomeBuildingHomecollectionTable.GetAllShowProducts(collectionData.BuildId, collectionData.PlanId);
		int num = 1;
		m_CollectionPreviewParamsList.Clear();
		for (int i = 0; i < allShowProducts.Count; i++)
		{
			HomeCollectionDropShow homeCollectionDropShow = allShowProducts.get_Item(i);
			TDProductsCollection data = TDBaseTable<TDProductsCollectionTable, TDProductsCollection, int>.GetData(homeCollectionDropShow.productCollectionId);
			int dropUnlockLevelShow = data.dropUnlockLevelShow;
			int dropType = data.dropType;
			string dropShow = data.dropShow;
			List<List<int>> retList = new List<List<int>>();
			dropShow.ToListList(ref retList);
			if (retList.Count <= 0)
			{
				continue;
			}
			List<int> list = retList.get_Item(0);
			int itemType = list.get_Item(0);
			int itemId = list.get_Item(1);
			bool flag = !homeCollectionDropShow.bIsUnlocked;
			string text;
			if (flag)
			{
				if (homeCollectionDropShow.bIsFromWildCollection)
				{
					string value = TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetData(homeCollectionDropShow.homeCollectionWorldId).name.value;
					text = TDWordsTable.Get("ui_home_collection_12", value);
				}
				else
				{
					text = TDWordsTable.Get("ui_moduleCanteenFree_03", dropUnlockLevelShow);
				}
			}
			else
			{
				text = "";
			}
			TDProductsCollectionType data2 = TDBaseTable<TDProductsCollectionTypeTable, TDProductsCollectionType, int>.GetData(dropType);
			bool isShowInOutput = data2.isShowInOutput;
			string value2 = data2.typeName.value;
			string valueOrDefault = data2.icon.GetValueOrDefault(0, "");
			CellCollectionPreviewParams item = new CellCollectionPreviewParams
			{
				itemType = itemType,
				itemId = itemId,
				descStr = (flag ? text : value2),
				bLock = flag,
				unlockLevel = dropUnlockLevelShow,
				sortIndex = num,
				showRare = isShowInOutput,
				rareIcon = valueOrDefault
			};
			m_CollectionPreviewParamsList.Add(item);
			num++;
		}
		m_CollectionPreviewParamsList.Sort((CellCollectionPreviewParams a, CellCollectionPreviewParams b) =>
		{
			int num2 = (a.bLock ? 1 : 0);
			int num3 = (b.bLock ? 1 : 0);
			return (num2 != num3) ? num2.CompareTo(num3) : a.sortIndex.CompareTo(b.sortIndex);
		});
		RefreshPreviewListUI();
	}

	private void RefreshPreviewListUI()
	{
		if (!(m_gridPreview == null))
		{
			m_gridPreview.totalCount = m_CollectionPreviewParamsList.Count;
			m_gridPreview.ReloadData();
		}
	}

	private void RefreshPreviewListMask(bool active)
	{
		foreach (KeyValuePair<int, CellCollectionPreview> item in m_previewCellDict)
		{
			item.Value.SetMaskActive(active);
		}
	}

	private void OnOutputCellUse(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		CellCollectionOutput cellModule = m_outputCellComp.Spawn(cell.gameObject, id);
		UpdateOutPutCellData(id, cellModule);
	}

	private void UpdateOutPutCellData(int index, CellCollectionOutput cellModule)
	{
		if (index < m_CollectionOutputParamsList.Count)
		{
			CellCollectionOutputParams cellCollectionOutputParams = m_CollectionOutputParamsList.get_Item(index);
			bool playAnim = cellCollectionOutputParams.playAnim;
			if (playAnim)
			{
				cellCollectionOutputParams.playAnim = false;
				m_CollectionOutputParamsList.set_Item(index, cellCollectionOutputParams);
			}
			cellModule.SetData(cellCollectionOutputParams, playAnim);
		}
		else
		{
			cellModule.SetEmpty();
		}
	}

	private void OnOutputCellUnuse(LTableViewCell cell)
	{
		int id = cell.id;
		m_outputCellComp.Despawn(id);
	}

	private void InitOutputList(bool needSort)
	{
		List<CollectRewardItem> collectCommonItemRewardList = store.HomeCollectModule.GetCollectCommonItemRewardList(m_buildGuid);
		m_CollectionOutputParamsList.Clear();
		int num = 0;
		foreach (CollectRewardItem item in collectCommonItemRewardList)
		{
			if (!HomeUtil.IsHomeLevelExp((uint)item.itemType, (uint)item.itemId))
			{
				m_CollectionOutputParamsList.Add(new CellCollectionOutputParams(num, item.productId, item.itemType, item.itemId, item.collectNum));
				num++;
			}
		}
		int count = m_CollectionOutputParamsList.Count;
		int maxCollectionLimit = store.HomeCollectModule.GetMaxCollectionLimit(m_BuildId);
		bool value = store.HomeCollectModule.IsBuildCollectFull(m_buildGuid);
		m_goFull.Value = value;
		int num2 = maxCollectionLimit;
		Mathf.CeilToInt((float)maxCollectionLimit / 6f);
		m_gridOutput.disableScroll = false;
		while (m_CollectionOutputParamsList.Count < num2)
		{
			m_CollectionOutputParamsList.Add(new CellCollectionOutputParams(num, 0, 0, 0, 0));
			num++;
		}
		if (m_gridOutput.totalCount != num2 || m_gridOutput.IsReloadingOrRefreshing())
		{
			m_gridOutput.totalCount = num2;
			m_gridOutput.ReloadData();
		}
		else
		{
			for (int i = 0; i < num2; i++)
			{
				if (m_outputCellComp.TryGetCell(i, out var cell))
				{
					UpdateOutPutCellData(i, cell);
				}
			}
		}
		bool flag = count > 0;
		m_goBtnCollect.Value = flag;
		m_goBtnCollectNone.Value = !flag;
		int collectRewardExp = store.HomeCollectModule.GetCollectRewardExp(m_buildGuid);
		m_goRewardExp.Value = (collectRewardExp > 0) & flag;
		m_moduleHomeExp.Value.SetExp(collectRewardExp);
		RefreshExpectExp();
	}

	private void RefreshExpectExp()
	{
		HomeCollectBuildData collectionData = GetCollectionData();
		if (collectionData != null)
		{
			int homeCollectionId = collectionData.HomeCollectionId;
			ulong petGuid = store.GetBuildData(collectionData.BuildGuid)?.petGuid ?? 0;
			int homeCollectionExpGains = TDHomeBuildingHomecollectionTable.GetHomeCollectionExpGains(collectionData.BuildId, petGuid, homeCollectionId, collectionData.PlanId);
			m_goHomeExpGains.Value = true;
			m_txtHomeExpGains.Value = TDWordsTable.Get("per_hour_gains_home_level_exp", homeCollectionExpGains);
		}
	}

	private void RefreshPauseState()
	{
		HomeCollectBuildData collectionData = GetCollectionData();
		if (collectionData != null && collectionData.IsWorking)
		{
			OpenTickTimer();
		}
		else
		{
			StopTimer();
		}
		UpdateWorkingState();
	}

	private void OpenTickTimer()
	{
		if (cacheTimerId == -1)
		{
			cacheTimerId = timer.AddTimer(UpdateTimer, 1f);
		}
	}

	private string GetCanteenText(bool isInCanteen)
	{
		if (!isInCanteen)
		{
			return TDWordsTable.GetValue("notice_pageCollection_04");
		}
		return TDWordsTable.GetValue("notice_pageCollection_03");
	}

	private void StopTimer()
	{
		timer.ClearTimer();
		cacheTimerId = -1;
	}

	private void UpdateTimer(float delta)
	{
		UpdateWorkingState();
	}

	private void UpdateWorkingState()
	{
		HomeCollectBuildData collectionData = GetCollectionData();
		if (collectionData == null)
		{
			return;
		}
		ulong petGuid = collectionData.PetGuid;
		PetData petItem = AzurWorld.petMgr.GetPetItem(petGuid);
		bool isWorking = collectionData.IsWorking;
		bool value = m_goFull.Value;
		bool flag = !isWorking && petItem == null;
		bool flag2 = flag && !value;
		m_goFree.Value = flag2;
		m_goWorking.Value = !flag && !value;
		if (petItem != null)
		{
			bool flag3 = store.satietyModule.IsWorkPause(petGuid);
			bool flag4 = !flag3 && petItem.satietyVal < TDGameTable.GetDataByDefaultInt("PET_HOME_TIRED_SATIETY", 0);
			m_goRunning.Value = isWorking && !flag3 && !flag4;
			m_goPause.Value = flag3;
			if (flag3)
			{
				m_txtPause.Value = GetCanteenText(petItem.IsInCanteen());
			}
			else if (flag4)
			{
				m_goPause.Value = true;
				m_txtPause.Value = TDWordsTable.Get("ui_home_collection_13");
			}
			else
			{
				m_txtTimeRunning.Value = TDWordsTable.Get("ui_home_collection_15");
			}
		}
		else
		{
			m_goRunning.Value = isWorking;
			StopTimer();
		}
		UpdateBtnText(flag2);
	}

	private void UpdateBtnText(bool isFree)
	{
		if (isFree)
		{
			m_txtBtn.Value = TDWordsTable.Get("home_pet_hire_note6");
			return;
		}
		bool flag = GetCollectionData().CanReceiveReward();
		m_txtBtn.Value = TDWordsTable.Get(flag ? "home_pet_hire_note8" : "home_pet_hire_note7");
	}

	private void OnHomeBuildSync(EHomeStoreEvent id, VarList args)
	{
		HomeCollectBuildData collectionData = GetCollectionData();
		if (collectionData == null || args == null || args.count == 0 || !(args.GetObject(0) is List<uint> list))
		{
			return;
		}
		foreach (uint item in list)
		{
			if (item == collectionData.BuildGuid)
			{
				RefreshPage();
				break;
			}
		}
	}

	private void OnEventRefreshCollection(EHomeStoreEvent id, VarList args)
	{
		if (args.GetUint(0) == m_buildGuid && m_buildGuid != 0)
		{
			RefreshPage();
		}
	}

	private void OnRefreshSatiety(EPetStoreEvent id, VarList args)
	{
		HomeCollectBuildData collectionData = GetCollectionData();
		if (collectionData == null || args == null || args.count == 0)
		{
			return;
		}
		ulong num = store.GetBuildData(collectionData.BuildGuid)?.petGuid ?? 0;
		if (num == 0L || !(args.GetObject(0) is List<ulong> list))
		{
			return;
		}
		foreach (ulong item in list)
		{
			if (item == num)
			{
				RefreshPauseState();
				RefreshExpectExp();
				break;
			}
		}
	}

	private void OnNavigationInitCompleted()
	{
		if (m_HasMultiPlan)
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "multiPreview", isReplace: true);
		}
	}

	private void PlayOpenAudio()
	{
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(m_buildGuid);
		if (buildData == null)
		{
			HomeUtil.LogError($"采集界面打开音效异常, 无有效建筑数据, buildGuid:{m_buildGuid}");
			return;
		}
		TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)buildData.buildId);
		if (data == null)
		{
			HomeUtil.LogError($"采集界面打开音效异常, buildId:{buildData.buildId} 无建筑配置");
			return;
		}
		string openingSE = data.openingSE;
		HomeUtil.LogDebug("采集界面播放打开音效:" + openingSE);
		AudioManager.Play(openingSE);
	}
}
