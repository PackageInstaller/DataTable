using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Utility;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageCollection")]
public class PageCollection : Page, IEscSystem, IUISystem
{
	private const string GO_FREE = "go_free";

	private const string TXT_TIME_FREE = "txt_time_free";

	private const string TXT_TIME_TITLE = "txt_time_title";

	private const string GO_WORKING = "go_working";

	private const string GO_RUNNING = "go_running";

	private const string TXT_TIME_RUNNING = "txt_time_running";

	private const string GO_FINISH = "go_finish";

	private const string GO_BTN_COLLECT_NONE = "go_btn_collect_none";

	private const string GO_BTN_COLLECT = "go_btn_collect";

	private const string GO_PAUSE = "go_pause";

	private const string TXT_PAUSE = "txt_pause";

	private const string GO_FULL = "go_full";

	private const string TXT_WORK_LIMIT = "txt_workLimit";

	private const string ON_CLICK_CLOSE = "onClick_close";

	private const string ON_CLICK_COLLECT = "onClick_collect";

	private const string GO_HOME_LEVEL_EXP = "go_homeLevelExp";

	private const string TXT_HOME_LEVEL_EXP = "txt_homeLevelExp";

	private GameObjectBinderWrapBool m_goFree;

	private LTextMeshProUGUIBinderWrap<string> m_txtTimeFree;

	private GameObjectBinderWrapBool m_txtTimeTitle;

	private GameObjectBinderWrapBool m_goWorking;

	private GameObjectBinderWrapBool m_goRunning;

	private LTextMeshProUGUIBinderWrap<string> m_txtTimeRunning;

	private GameObjectBinderWrapBool m_goFinish;

	private GameObjectBinderWrapBool m_goBtnCollectNone;

	private GameObjectBinderWrapBool m_goBtnCollect;

	private GameObjectBinderWrapBool m_goPause;

	private LTextMeshProUGUIBinderWrap<string> m_txtPause;

	private GameObjectBinderWrapBool m_goFull;

	private LTextMeshProUGUIBinderWrap<string> m_txtWorkLimit;

	private LButtonBinderWrap<UnityAction> m_onClickClose;

	private LButtonBinderWrap<UnityAction> m_onClickCollect;

	private GameObjectBinderWrapBool m_goHomeLevelExp;

	private LTextMeshProUGUIBinderWrap<string> m_txtHomeLevelExp;

	private const string RECT_MODULE_COLLECTION_STATION_INFO = "rect_moduleCollectionStationInfo";

	private const string RECT_MODULE_STATION = "rect_moduleStation";

	private const string GRID_PREVIEW = "grid_preview";

	private const string GRID_OUTPUT = "grid_output";

	private RectTransform m_rectModuleCollectionStationInfo;

	private RectTransform m_rectModuleStation;

	private LGridView m_gridPreview;

	private LGridView m_gridOutput;

	private int m_collectionGuid;

	private int m_buildingId;

	private int m_tickTimerId = -1;

	private ModuleStationInfo m_moduleStationInfo;

	private ModuleCollectionStationInfo m_moduleCollectionStationInfo;

	private List<LuaTable> m_conditionNodeList;

	private List<CellCollectionPreviewParams> m_CollectionPreviewParamsList = new List<CellCollectionPreviewParams>();

	private List<CellCollectionOutputParams> m_CollectionOutputParamsList = new List<CellCollectionOutputParams>();

	private Dictionary<int, CellCollectionPreview> m_previewCellDict = new Dictionary<int, CellCollectionPreview>();

	private TableComponent<CellCollectionPreview> m_previewCellComp;

	private TableComponent<CellCollectionOutput> m_outputCellComp;

	private TimerComponent timer;

	private HomeStore store => StoreManager.GetStore<HomeStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectModuleCollectionStationInfo = bind.GetComponent<RectTransform>("rect_moduleCollectionStationInfo");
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
		m_txtWorkLimit = new LTextMeshProUGUIBinderWrap<string>("txt_workLimit", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClick_close", bind);
		m_onClickCollect = new LButtonBinderWrap<UnityAction>("onClick_collect", bind);
		m_goHomeLevelExp = new GameObjectBinderWrapBool("go_homeLevelExp", bind);
		m_txtHomeLevelExp = new LTextMeshProUGUIBinderWrap<string>("txt_homeLevelExp", bind);
	}

	public override void Created()
	{
		m_onClickClose.Add = OnClickClose;
		m_onClickCollect.Add = OnClickCollect;
		m_moduleStationInfo = AddModule<ModuleStationInfo, GameObject>(this, m_rectModuleStation.gameObject);
		m_moduleCollectionStationInfo = AddModule<ModuleCollectionStationInfo, GameObject>(this, m_rectModuleCollectionStationInfo.gameObject);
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
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		RegisterEvents();
		if (options is LuaUIOptions luaUIOptions)
		{
			m_collectionGuid = luaUIOptions.Get<int>("guid");
		}
		RefreshPage();
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshPreviewListMask(active: true);
	}

	public override void OnHide()
	{
		base.OnHide();
		RefreshPreviewListMask(active: false);
	}

	public override void OnClose()
	{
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
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnCollectBuildSync, OnCollectBuildSync);
	}

	private void UnregisterEvents()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnCollectBuildSync, OnCollectBuildSync);
	}

	private void OnClickClose()
	{
		UIManager.Close(name);
	}

	private void OnClickCollect()
	{
		StoreManager.GetStore<HomeStore>().HomeCollectModule.ReqCollectTarget((uint)m_collectionGuid, (int code, object data) =>
		{
			if (code == 0)
			{
				AliveVoiceManager.PlayEntityVoice("Home_GatheringComplete", isDefaultHero: true);
				InitOutputList(needSort: true);
			}
		});
	}

	private void RefreshPage(bool needSort = true)
	{
		WorldCollectBuildData collectionData = GetCollectionData();
		if (collectionData != null)
		{
			int buildCollectionId = collectionData.BuildCollectionId;
			if (buildCollectionId != m_buildingId)
			{
				m_moduleCollectionStationInfo.SetCollectionModule(m_collectionGuid);
				InitPreviewList();
				m_buildingId = buildCollectionId;
			}
			InitOutputList(needSort);
			OpenTickTimer();
		}
	}

	private WorldCollectBuildData GetCollectionData()
	{
		return StoreManager.GetStore<HomeStore>().WorldCollectModule.OnGetDataByCollectBuildId(m_collectionGuid);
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
		WorldCollectBuildData collectionData = GetCollectionData();
		if (collectionData == null)
		{
			return;
		}
		int level = TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetData(collectionData.BuildCollectionId).level;
		List<int> showAllProducts = TDHomeBuildingCollectionTable.GetShowAllProducts(m_collectionGuid, level);
		int num = 1;
		m_CollectionPreviewParamsList.Clear();
		float num2 = 0f;
		for (int i = 0; i < showAllProducts.Count; i++)
		{
			TDProductsCollection data = TDBaseTable<TDProductsCollectionTable, TDProductsCollection, int>.GetData(showAllProducts.get_Item(i));
			int dropUnlockLevelShow = data.dropUnlockLevelShow;
			int dropType = data.dropType;
			string dropShow = data.dropShow;
			num2 += CalculateGains(data);
			List<List<int>> retList = new List<List<int>>();
			dropShow.ToListList(ref retList);
			if (retList.Count > 0)
			{
				List<int> list = retList.get_Item(0);
				int itemType = list.get_Item(0);
				int itemId = list.get_Item(1);
				bool flag = level < dropUnlockLevelShow;
				TDProductsCollectionType data2 = TDBaseTable<TDProductsCollectionTypeTable, TDProductsCollectionType, int>.GetData(dropType);
				bool isShowInOutput = data2.isShowInOutput;
				string value = data2.typeName.value;
				string valueOrDefault = data2.icon.GetValueOrDefault(0, "");
				string text = TDWordsTable.Get("ui_moduleCanteenFree_03", dropUnlockLevelShow);
				CellCollectionPreviewParams item = new CellCollectionPreviewParams
				{
					itemType = itemType,
					itemId = itemId,
					descStr = (flag ? text : value),
					bLock = flag,
					unlockLevel = dropUnlockLevelShow,
					sortIndex = num,
					showRare = isShowInOutput,
					rareIcon = valueOrDefault
				};
				m_CollectionPreviewParamsList.Add(item);
				num++;
			}
		}
		m_goHomeLevelExp.Value = num2 != 0f;
		m_txtHomeLevelExp.Value = TDWordsTable.Get("per_hour_gains_home_level_exp", num2);
		m_CollectionPreviewParamsList.Sort((CellCollectionPreviewParams a, CellCollectionPreviewParams b) =>
		{
			int num3 = (a.bLock ? 1 : 0);
			int num4 = (b.bLock ? 1 : 0);
			return (num3 != num4) ? num3.CompareTo(num4) : a.sortIndex.CompareTo(b.sortIndex);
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
		List<CollectRewardItem> collectCommonItemRewardList = store.WorldCollectModule.GetCollectCommonItemRewardList(m_collectionGuid);
		m_CollectionOutputParamsList.Clear();
		int num = 0;
		foreach (CollectRewardItem item in collectCommonItemRewardList)
		{
			m_CollectionOutputParamsList.Add(new CellCollectionOutputParams(num, item.productId, item.itemType, item.itemId, item.collectNum));
			num++;
		}
		int count = m_CollectionOutputParamsList.Count;
		int maxCollectionLimit = store.WorldCollectModule.GetMaxCollectionLimit();
		m_goFull.Value = count >= maxCollectionLimit;
		int b = Mathf.CeilToInt((float)count / 6f);
		b = Mathf.Max(4, b);
		m_gridOutput.disableScroll = b < 4;
		int num2 = Mathf.Min(maxCollectionLimit, b * 6);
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
	}

	private void OpenTickTimer()
	{
		timer.ClearTimer();
		timer.AddTimer(UpdateTimer, 1f);
		UpdateTimer(0f);
	}

	private void StopTimer()
	{
		timer.ClearTimer();
	}

	private void UpdateTimer(float delta)
	{
		WorldCollectBuildData collectionData = GetCollectionData();
		if (collectionData != null)
		{
			bool isWorking = collectionData.IsWorking;
			m_goRunning.Value = isWorking;
			m_goFinish.Value = !isWorking;
			if (isWorking)
			{
				string arg = GameUtil.FillColor(TimeUtility.SecondToString((float)collectionData.GetRemainWorkingTime()), "#E0923E");
				m_txtTimeRunning.Value = TDWordsTable.Get("notice_pageHomeCollectionManage_05", arg);
			}
			m_moduleCollectionStationInfo.UpdateWorkingState();
		}
	}

	private void OnCollectBuildSync(EWorldEvent id, VarList args)
	{
		int num = args.GetInt(0);
		WorldCollectBuildData collectionData = GetCollectionData();
		if (collectionData != null && collectionData.WorldMapId == num)
		{
			RefreshPage();
		}
	}

	private float CalculateGains(TDProductsCollection productTpl)
	{
		if (productTpl.id == 0)
		{
			return 0f;
		}
		int rareDropTime = productTpl.rareDropTime;
		if (rareDropTime == 0)
		{
			return 0f;
		}
		float num = 3600f / (float)rareDropTime;
		return (float)TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetData(productTpl.homeDropId).home_exp * num;
	}
}
