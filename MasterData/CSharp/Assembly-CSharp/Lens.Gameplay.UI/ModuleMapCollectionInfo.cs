using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Azur.Gameplay.MapManager;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.UI.Page.Map.BigMap.Module.MapNodeInfo;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Module;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleMapCollectionInfo : ModuleMapInfoBase
{
	private const string IMG_ICON = "img_icon";

	private const string TXT_POINT_NAME = "txt_pointName";

	private const string TXT_BUILDING_NAME = "txt_buildingName";

	private const string ALPHA_BUILDING_NAME = "alpha_buildingName";

	private const string TXT_STATUS = "txt_status";

	private const string TXT_DESC = "txt_desc";

	private const string GO_HUNGRY = "go_hungry";

	private const string LIST_REWARD = "list_reward";

	private const string GO_FULL = "go_full";

	private const string IMG_COLLECT = "img_collect";

	private const string IMG_BG = "img_bg";

	private const string GO_NOT_FIXED = "go_notFixed";

	private const string GO_STATUS = "go_status";

	private const string IS_ON_FULL_STATUS = "isOn_fullStatus";

	private const string IS_ON_WORKING = "isOn_working";

	private const string GO_BUILD_INFO = "go_build_info";

	private const string LIST_BUILD_ITEMS = "list_build_items";

	private const string GO_ACQUIRE_INFO = "go_acquire_info";

	private const string LIST_ACQUIRE_ITEMS = "list_acquire_items";

	private const string TXT_BUILD_TITLE = "txt_buildTitle";

	private const string GO_HAMMER = "go_hammer";

	private const string GO_RED_BG = "go_redBg";

	private const string COLOR_HAMMER_HEAD = "color_hammer_head";

	private const string COLOR_HAMMER_STICK = "color_hammer_stick";

	private const string BOTTOM = "bottom";

	private LImageBinderWrap<string> m_imgIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtPointName;

	private LTextMeshProUGUIBinderWrap<string> m_txtBuildingName;

	private CanvasGroupBinderWrapFloat m_alphaBuildingName;

	private LTextMeshProUGUIBinderWrap<string> m_txtStatus;

	private LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	private GameObjectBinderWrapBool m_goHungry;

	private LListBinderModuleWrap<CellBasicItem> m_listReward;

	private GameObjectBinderWrapBool m_goFull;

	private GameObjectBinderWrapBool m_imgCollect;

	private GameObjectBinderWrapBool m_imgBg;

	private GameObjectBinderWrapBool m_goNotFixed;

	private GameObjectBinderWrapBool m_goStatus;

	private GameObjectBinderWrapBool m_isOnFullStatus;

	private GameObjectBinderWrapBool m_isOnWorking;

	private GameObjectBinderWrapBool m_goBuildInfo;

	private LListBinderModuleWrap<CellBasicItem> m_listBuildItems;

	private GameObjectBinderWrapBool m_goAcquireInfo;

	private LListBinderModuleWrap<CellBasicItem> m_listAcquireItems;

	private LTextMeshProUGUIBinderWrap<string> m_txtBuildTitle;

	private GameObjectBinderWrapBool m_goHammer;

	private GameObjectBinderWrapBool m_goRedBg;

	private LImageBinderWrapColor m_colorHammerHead;

	private LImageBinderWrapColor m_colorHammerStick;

	protected UIBindingBinderWrap<CellMapCommonFrameBottom> m_bottom;

	private const string RECT_BG = "rect_bg";

	private const string RECT_ACQUIRE = "rect_acquire";

	private const string SCROLL_RECT_VER_GROUP = "scrollRect_verGroup";

	private const string SCROLL_RECTT_ACQUIRE_LIST = "scrollRectt_acquireList";

	private const string RECT_ACQUIRE_LIST = "rect_acquireList";

	private const string RECT_CONTENT = "rect_Content";

	private const string HAMMER_ANIM = "hammerAnim";

	private RectTransform m_rectBg;

	private RectTransform m_rectAcquire;

	private LScrollView m_scrollRectVerGroup;

	private ScrollRect m_scrollRecttAcquireList;

	private RectTransform m_rectAcquireList;

	private RectTransform m_rectContent;

	private Animation m_hammerAnim;

	private const string TickLeftTimeTimer = "TickLeftTimeTimer";

	private const string RefreshAcquireItemsTimer = "RefreshAcquireItemsTimer";

	private const string RefreshVerticalScrollNextFrameTimer = "RefreshVerticalScrollNextFrame";

	private static readonly Dictionary<MapConst.CollectionStatus, string> s_statusText = new Dictionary<MapConst.CollectionStatus, string>
	{
		{
			MapConst.CollectionStatus.Working,
			string.Empty
		},
		{
			MapConst.CollectionStatus.NotSetPet,
			string.Empty
		},
		{
			MapConst.CollectionStatus.Pause,
			string.Empty
		},
		{
			MapConst.CollectionStatus.UnFixed,
			string.Empty
		},
		{
			MapConst.CollectionStatus.Free,
			string.Empty
		},
		{
			MapConst.CollectionStatus.CanCollect,
			string.Empty
		},
		{
			MapConst.CollectionStatus.Full,
			string.Empty
		}
	};

	private readonly List<CellBasicItemParams> m_rewardItems = new List<CellBasicItemParams>();

	private readonly List<string> m_rewardTexts = new List<string>();

	private readonly List<CellBasicItemParams> m_buildItems = new List<CellBasicItemParams>();

	private readonly List<string> m_buildTexts = new List<string>();

	private readonly List<CellBasicItemParams> m_acquireItems = new List<CellBasicItemParams>();

	private readonly List<string> m_acquireTexts = new List<string>();

	private MapStore m_mapStore;

	private HomeStore m_homeStore;

	private TimerComponent m_timer;

	private int m_collectionId;

	private int m_worldFilterMarkId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectBg = bind.GetComponent<RectTransform>("rect_bg");
		m_rectAcquire = bind.GetComponent<RectTransform>("rect_acquire");
		m_scrollRectVerGroup = bind.GetComponent<LScrollView>("scrollRect_verGroup");
		m_scrollRecttAcquireList = bind.GetComponent<ScrollRect>("scrollRectt_acquireList");
		m_rectAcquireList = bind.GetComponent<RectTransform>("rect_acquireList");
		m_rectContent = bind.GetComponent<RectTransform>("rect_Content");
		m_hammerAnim = bind.GetComponent<Animation>("hammerAnim");
		m_bottom = new UIBindingBinderWrap<CellMapCommonFrameBottom>("bottom", bind, this);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtPointName = new LTextMeshProUGUIBinderWrap<string>("txt_pointName", bind);
		m_txtBuildingName = new LTextMeshProUGUIBinderWrap<string>("txt_buildingName", bind);
		m_alphaBuildingName = new CanvasGroupBinderWrapFloat("alpha_buildingName", bind);
		m_txtStatus = new LTextMeshProUGUIBinderWrap<string>("txt_status", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_goHungry = new GameObjectBinderWrapBool("go_hungry", bind);
		m_listReward = new LListBinderModuleWrap<CellBasicItem>("list_reward", bind, this);
		m_goFull = new GameObjectBinderWrapBool("go_full", bind);
		m_imgCollect = new GameObjectBinderWrapBool("img_collect", bind);
		m_imgBg = new GameObjectBinderWrapBool("img_bg", bind);
		m_goNotFixed = new GameObjectBinderWrapBool("go_notFixed", bind);
		m_goStatus = new GameObjectBinderWrapBool("go_status", bind);
		m_isOnFullStatus = new GameObjectBinderWrapBool("isOn_fullStatus", bind);
		m_isOnWorking = new GameObjectBinderWrapBool("isOn_working", bind);
		m_goBuildInfo = new GameObjectBinderWrapBool("go_build_info", bind);
		m_listBuildItems = new LListBinderModuleWrap<CellBasicItem>("list_build_items", bind, this);
		m_goAcquireInfo = new GameObjectBinderWrapBool("go_acquire_info", bind);
		m_listAcquireItems = new LListBinderModuleWrap<CellBasicItem>("list_acquire_items", bind, this);
		m_txtBuildTitle = new LTextMeshProUGUIBinderWrap<string>("txt_buildTitle", bind);
		m_goHammer = new GameObjectBinderWrapBool("go_hammer", bind);
		m_goRedBg = new GameObjectBinderWrapBool("go_redBg", bind);
		m_colorHammerHead = new LImageBinderWrapColor("color_hammer_head", bind);
		m_colorHammerStick = new LImageBinderWrapColor("color_hammer_stick", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listReward.Dispose();
		m_listBuildItems.Dispose();
		m_listAcquireItems.Dispose();
		m_bottom.Dispose();
	}

	public override void Created()
	{
		base.Created();
		m_mapStore = StoreManager.GetStore<MapStore>();
		m_homeStore = StoreManager.GetStore<HomeStore>();
		m_timer = AddComponent<TimerComponent>();
		m_listReward.SetOnAddAction(OnAddRewardItem);
		m_listBuildItems.SetOnAddAction(OnAddBuildItem);
		m_listAcquireItems.SetOnAddAction(OnAddAcquireItem);
		s_statusText.set_Item(MapConst.CollectionStatus.Working, GameUtil.FillColor(TDWordsTable.GetValue("notice_cellHomeCenterCollection_01"), "#96f9ff"));
		s_statusText.set_Item(MapConst.CollectionStatus.Pause, GameUtil.FillColor(TDWordsTable.GetValue("ui_moduleMapCollectionInfo_01"), "#ffa6a6"));
		s_statusText.set_Item(MapConst.CollectionStatus.Full, GameUtil.FillColor(TDWordsTable.GetValue("ui_moduleMapCollectionInfo_02"), "#ffa6a6"));
	}

	public override void InitModule()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		EventAdapter<EHomeStoreEvent>.instance.Cancel(EHomeStoreEvent.HomeWorldCollectRefreshCollection, OnCollectionRefresh);
		EventAdapter<EHomeStoreEvent>.instance.Listen(EHomeStoreEvent.HomeWorldCollectRefreshCollection, OnCollectionRefresh);
		RefreshView();
	}

	public override void OnClose()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		EventAdapter<EHomeStoreEvent>.instance.Cancel(EHomeStoreEvent.HomeWorldCollectRefreshCollection, OnCollectionRefresh);
		StopAllTimer();
		ClearAllLists();
		base.OnClose();
	}

	public override void Destroy()
	{
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnTraceInfoChanged);
		EventAdapter<EHomeStoreEvent>.instance.Cancel(EHomeStoreEvent.HomeWorldCollectRefreshCollection, OnCollectionRefresh);
		base.Destroy();
	}

	private void RefreshView()
	{
		if (!(Node is MapCollectionNode mapCollectionNode))
		{
			return;
		}
		m_collectionId = mapCollectionNode.GetCollectionId();
		m_worldFilterMarkId = mapCollectionNode.GetWorldFilterMarkId();
		if (m_worldFilterMarkId <= 0)
		{
			MJLog.LogError("collection:{0}, worldFilterMarkId is empty", m_collectionId);
			return;
		}
		TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(m_worldFilterMarkId);
		if (data.id == 0)
		{
			MJLog.LogError("TDWorldFilterMark missing, id:{0}, collectionId:{1}", m_worldFilterMarkId, m_collectionId);
			return;
		}
		MapConst.CollectionStatus collectionStatus = GetCollectionStatus();
		bool isFixed = collectionStatus != MapConst.CollectionStatus.UnFixed;
		TDHomeBuildingCollection currentBuildingTpl = GetCurrentBuildingTpl(isFixed);
		_ = currentBuildingTpl.id;
		StopAllTimer();
		ResetScrollState();
		RefreshBaseInfo(data, currentBuildingTpl, collectionStatus, isFixed);
		RefreshPreviewRewards(currentBuildingTpl);
		RefreshBuildAndAcquireInfo(currentBuildingTpl, isFixed);
		RefreshTraceState();
	}

	private void RefreshBaseInfo(TDWorldFilterMark worldFilterMark, TDHomeBuildingCollection buildingTpl, MapConst.CollectionStatus status, bool isFixed)
	{
		m_imgIcon.Value = GetFirst(worldFilterMark.iconBg);
		m_txtPointName.Value = worldFilterMark.name.value ?? string.Empty;
		m_txtDesc.Value = worldFilterMark.des.value ?? string.Empty;
		if (isFixed)
		{
			string arg = buildingTpl.name.value ?? string.Empty;
			m_txtBuildingName.Value = $"{arg}Lv.{buildingTpl.level}";
			m_alphaBuildingName.Value = 1f;
		}
		else
		{
			m_txtBuildingName.Value = GameUtil.FillColor(TDWordsTable.GetValue("ui_moduleMapCollectionInfo_03"), "#ffffff");
			m_alphaBuildingName.Value = 0.5f;
		}
		bool value = status == MapConst.CollectionStatus.NotSetPet || status == MapConst.CollectionStatus.Working || status == MapConst.CollectionStatus.Pause || status == MapConst.CollectionStatus.Full;
		m_goStatus.Value = value;
		m_goNotFixed.Value = !isFixed;
		m_isOnWorking.Value = status == MapConst.CollectionStatus.Working || status == MapConst.CollectionStatus.Full;
		m_isOnFullStatus.Value = status == MapConst.CollectionStatus.Full;
		m_goHungry.Value = status == MapConst.CollectionStatus.Pause;
		m_goFull.Value = status == MapConst.CollectionStatus.Full;
		m_imgCollect.Value = false;
		m_imgBg.Value = false;
		ApplyStatusVisual(status);
	}

	private void ApplyStatusVisual(MapConst.CollectionStatus status)
	{
		m_goHammer.Value = false;
		m_goRedBg.Value = false;
		switch (status)
		{
		case MapConst.CollectionStatus.Working:
			m_goHammer.Value = true;
			SetHammerColor("#96F9FF");
			UpdateLeftTime();
			StartOrRestartTimer("TickLeftTimeTimer", (float _) =>
			{
				UpdateLeftTime();
			}, 1f);
			if (m_hammerAnim != null)
			{
				m_hammerAnim.Play("anim_bigmap_collection_hammer_loop");
			}
			break;
		case MapConst.CollectionStatus.Full:
			m_goHammer.Value = true;
			m_goRedBg.Value = true;
			SetHammerColor("#ffa6a6");
			m_txtStatus.Value = s_statusText.get_Item(status);
			if (m_hammerAnim != null)
			{
				m_hammerAnim.Stop();
			}
			break;
		default:
		{
			if (m_hammerAnim != null)
			{
				m_hammerAnim.Stop();
			}
			m_txtStatus.Value = (s_statusText.TryGetValue(status, out var value) ? value : string.Empty);
			break;
		}
		}
	}

	private void RefreshPreviewRewards(TDHomeBuildingCollection buildingTpl)
	{
		m_rewardItems.Clear();
		m_rewardTexts.Clear();
		if (buildingTpl.id == 0)
		{
			m_listReward.Count = 0;
			return;
		}
		List<int> showAllProducts = TDHomeBuildingCollectionTable.GetShowAllProducts(m_collectionId, buildingTpl.level);
		for (int i = 0; i < showAllProducts.Count; i++)
		{
			TDProductsCollection data = TDBaseTable<TDProductsCollectionTable, TDProductsCollection, int>.GetData(showAllProducts.get_Item(i));
			if (data.id == 0)
			{
				continue;
			}
			List<RewardData> list = DataUtil.ParseRewardConfig(data.dropShow);
			if (list.Count == 0)
			{
				continue;
			}
			int dropUnlockLevelShow = data.dropUnlockLevelShow;
			if (buildingTpl.level >= dropUnlockLevelShow)
			{
				RewardData rewardData = list.get_Item(0);
				if (rewardData.itemType != 0 && rewardData.itemId != 0)
				{
					ItemManager.ItemConfigData itemConfigData = AzurWorld.ItemMgr?.getItemConfig(rewardData.itemType, rewardData.itemId);
					m_rewardItems.Add(new CellBasicItemParams
					{
						itemType = rewardData.itemType,
						itemId = rewardData.itemId,
						itemNum = 0,
						noReddot = true,
						qualityLineActive = true
					});
					m_rewardTexts.Add(itemConfigData?.name ?? string.Empty);
				}
			}
		}
		m_listReward.Count = m_rewardItems.Count;
	}

	private void RefreshBuildAndAcquireInfo(TDHomeBuildingCollection currentBuildingTpl, bool isFixed)
	{
		if (!isFixed)
		{
			m_acquireItems.Clear();
			m_acquireTexts.Clear();
			RefreshBuildItems(GetBuildTplLevel1(), TDWordsTable.Get("module_map_collection_building_material"));
			m_goAcquireInfo.Value = false;
			m_listAcquireItems.Count = 0;
			SetUnfixedBgSize();
			RefreshVerticalScrollNextFrame();
			return;
		}
		TDHomeBuildingCollection nextLevelTpl = GetNextLevelTpl(currentBuildingTpl);
		if (nextLevelTpl.id != 0)
		{
			RefreshBuildItems(nextLevelTpl, TDWordsTable.Get("module_map_collection_upgrade_material"));
		}
		else
		{
			m_buildItems.Clear();
			m_buildTexts.Clear();
			m_listBuildItems.Count = 0;
			m_goBuildInfo.Value = false;
		}
		RefreshAcquireItems();
		StartOrRestartTimer("RefreshAcquireItemsTimer", (float _) =>
		{
			RefreshAcquireItems();
		}, 1f);
	}

	private void RefreshBuildItems(TDHomeBuildingCollection materialTpl, string title)
	{
		m_buildItems.Clear();
		m_buildTexts.Clear();
		if (materialTpl.id == 0 || string.IsNullOrEmpty(materialTpl.material))
		{
			m_listBuildItems.Count = 0;
			m_goBuildInfo.Value = false;
			return;
		}
		List<RewardData> list = DataUtil.ParseRewardConfig(materialTpl.material);
		for (int i = 0; i < list.Count; i++)
		{
			RewardData rewardData = list.get_Item(i);
			if (rewardData.itemType != 0 && rewardData.itemId != 0 && rewardData.itemNum > 0)
			{
				m_buildItems.Add(new CellBasicItemParams
				{
					itemType = rewardData.itemType,
					itemId = rewardData.itemId,
					itemNum = 0,
					noReddot = true,
					qualityLineActive = true
				});
				m_buildTexts.Add($"{GetOwnItemNum(rewardData.itemType, rewardData.itemId)}/{rewardData.itemNum}");
			}
		}
		m_txtBuildTitle.Value = title;
		m_goBuildInfo.Value = m_buildItems.Count > 0;
		m_listBuildItems.Count = m_buildItems.Count;
	}

	private void RefreshAcquireItems()
	{
		m_acquireItems.Clear();
		m_acquireTexts.Clear();
		List<CollectRewardItem> list = BuildAcquireRewardList();
		if (list.Count == 0)
		{
			m_goAcquireInfo.Value = false;
			m_listAcquireItems.Count = 0;
			RefreshRecSize(0);
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			CollectRewardItem collectRewardItem = list.get_Item(i);
			if (collectRewardItem.itemType != 0 && collectRewardItem.itemId != 0 && collectRewardItem.collectNum > 0)
			{
				m_acquireItems.Add(new CellBasicItemParams
				{
					itemType = collectRewardItem.itemType,
					itemId = collectRewardItem.itemId,
					itemNum = 0,
					noReddot = true,
					qualityLineActive = true
				});
				m_acquireTexts.Add(collectRewardItem.collectNum.ToString());
			}
		}
		int count = m_acquireItems.Count;
		m_goAcquireInfo.Value = count > 0;
		m_listAcquireItems.Count = count;
		RefreshRecSize(count);
	}

	private void RefreshTraceState()
	{
		NodeTargetInfo traceInfo = m_mapStore?.GetCurNodeTargetTracing();
		m_bottom.Value.SetData(new MapCommonFrameBottomData
		{
			Layout = MapCommonFrameBottomLayout.Single,
			PrimaryText = (IsCurrentTraceNode(traceInfo) ? TDWordsTable.GetValue("ui_moduleMapCollectionInfo_05") : TDWordsTable.GetValue("ui_moduleMapCollectionInfo_04")),
			SecondaryText = string.Empty,
			OnClickPrimary = OnClickTrace,
			OnClickSecondary = null
		});
	}

	private void OnClickTrace()
	{
		NodeTargetInfo traceInfo = m_mapStore?.GetCurNodeTargetTracing();
		if (!IsCurrentTraceNode(traceInfo))
		{
			pageBigMap?.ExecuteNodeFunction();
		}
		else
		{
			m_mapStore?.DisposeNodeTarget();
		}
	}

	private void OnTraceInfoChanged(EMapStoreEvent id, VarList args)
	{
		RefreshTraceState();
	}

	private void OnCollectionRefresh(EHomeStoreEvent id, VarList args)
	{
		RefreshView();
	}

	private bool IsCurrentTraceNode(NodeTargetInfo traceInfo)
	{
		if (traceInfo != null && traceInfo.id > 0 && traceInfo.nodeType == Node.type)
		{
			return traceInfo.id == Node.id;
		}
		return false;
	}

	private void OnAddRewardItem(GameObject go, int index, bool isReload, CellBasicItem cell)
	{
		BindCell(m_rewardItems, m_rewardTexts, index, cell);
	}

	private void OnAddBuildItem(GameObject go, int index, bool isReload, CellBasicItem cell)
	{
		BindCell(m_buildItems, m_buildTexts, index, cell);
	}

	private void OnAddAcquireItem(GameObject go, int index, bool isReload, CellBasicItem cell)
	{
		BindCell(m_acquireItems, m_acquireTexts, index, cell);
	}

	private static void BindCell(IReadOnlyList<CellBasicItemParams> dataList, IReadOnlyList<string> textList, int index, CellBasicItem cell)
	{
		if (cell != null && index >= 0 && index < dataList.Count)
		{
			cell.SetDataContent(dataList.get_Item(index), index);
			cell.SetNumInfo((index < textList.Count) ? (textList.get_Item(index) ?? string.Empty) : string.Empty);
		}
	}

	private void RefreshRecSize(int num)
	{
		bool isPcPlatformForUI = AppConfigManager.IsPcPlatformForUI;
		if (num > 0)
		{
			if (isPcPlatformForUI)
			{
				if (num > 4)
				{
					m_scrollRecttAcquireList.enabled = true;
					m_rectBg.sizeDelta = new Vector2(550f, 764f);
					m_rectAcquire.sizeDelta = new Vector2(550f, 265f);
					m_rectAcquireList.sizeDelta = new Vector2(493.63f, 200f);
				}
				else
				{
					m_scrollRecttAcquireList.enabled = false;
					m_rectBg.sizeDelta = new Vector2(550f, 828f);
					m_rectAcquire.sizeDelta = new Vector2(550f, 202f);
					m_rectAcquireList.sizeDelta = new Vector2(493.63f, 160f);
				}
			}
			else
			{
				m_scrollRecttAcquireList.enabled = num > 4;
				m_rectBg.sizeDelta = new Vector2(550f, -560f);
				m_rectAcquire.sizeDelta = new Vector2(550f, 202f);
				m_rectAcquireList.sizeDelta = new Vector2(493.63f, 160f);
			}
		}
		else
		{
			SetBaseBgSize();
		}
		RefreshVerticalScrollState();
		RefreshVerticalScrollNextFrame();
	}

	private void SetBaseBgSize()
	{
		bool isPcPlatformForUI = AppConfigManager.IsPcPlatformForUI;
		m_rectBg.sizeDelta = (isPcPlatformForUI ? new Vector2(550f, 1048f) : new Vector2(550f, -294.4f));
		m_scrollRecttAcquireList.enabled = false;
	}

	private void SetUnfixedBgSize()
	{
		bool isPcPlatformForUI = AppConfigManager.IsPcPlatformForUI;
		m_rectBg.sizeDelta = (isPcPlatformForUI ? new Vector2(550f, 1032f) : new Vector2(550f, -320f));
		m_scrollRecttAcquireList.enabled = false;
	}

	private void ResetScrollState()
	{
		if (m_scrollRectVerGroup != null)
		{
			m_scrollRectVerGroup.verticalNormalizedPosition = 1f;
			m_scrollRectVerGroup.enabled = false;
		}
		if (m_scrollRecttAcquireList != null)
		{
			m_scrollRecttAcquireList.verticalNormalizedPosition = 1f;
			m_scrollRecttAcquireList.enabled = false;
		}
	}

	private void RefreshVerticalScrollState()
	{
		if (!(m_rectContent == null) && !(m_rectBg == null) && !(m_scrollRectVerGroup == null))
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectContent);
			float num = m_rectBg.sizeDelta.y - 100f;
			m_scrollRectVerGroup.enabled = m_rectContent.sizeDelta.y > num;
		}
	}

	private void RefreshVerticalScrollNextFrame()
	{
		if (m_timer == null)
		{
			RefreshVerticalScrollState();
			return;
		}
		StartOrRestartTimer("RefreshVerticalScrollNextFrame", (float _) =>
		{
			RefreshVerticalScrollState();
		}, 0.1f, once: true);
	}

	private void UpdateLeftTime()
	{
		double num = GetCollectBuildData()?.GetRemainWorkingTime() ?? 0.0;
		if (num < 0.0)
		{
			num = 0.0;
		}
		string arg = TimeUtility.SecondToString((float)num);
		string key = TDWordsTable.Get("notice_pageHomeCollectionManage_07", arg);
		m_txtStatus.Value = GameUtil.FillColor(key, "#96f9ff");
	}

	private void SetHammerColor(string colorCode)
	{
		if (!ColorUtility.TryParseHtmlString(colorCode, out var color))
		{
			color = Color.white;
		}
		m_colorHammerHead.Value = color;
		m_colorHammerStick.Value = color;
	}

	private TDHomeBuildingCollection GetCurrentBuildingTpl(bool isFixed)
	{
		if (isFixed)
		{
			WorldCollectBuildData collectBuildData = GetCollectBuildData();
			if (collectBuildData != null && collectBuildData.BuildCollectionId > 0)
			{
				return TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetData(collectBuildData.BuildCollectionId);
			}
		}
		return GetBuildTplLevel1();
	}

	private TDHomeBuildingCollection GetBuildTplLevel1()
	{
		TDHomeCollectionWorld data = TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetData(m_collectionId);
		if (data.id == 0)
		{
			return default;
		}
		return TDHomeBuildingCollectionTable.OnGetConfigByGroupAndLevel(data.groupId, 1);
	}

	private TDHomeBuildingCollection GetNextLevelTpl(TDHomeBuildingCollection currentBuildingTpl)
	{
		if (currentBuildingTpl.id == 0)
		{
			return default;
		}
		int num = TDHomeBuildingCollectionTable.OnGetMaxLevelByCollectGroupId(currentBuildingTpl.groupId);
		if (currentBuildingTpl.level >= num)
		{
			return default;
		}
		return TDHomeBuildingCollectionTable.OnGetConfigByGroupAndLevel(currentBuildingTpl.groupId, currentBuildingTpl.level + 1);
	}

	private WorldCollectBuildData GetCollectBuildData()
	{
		return m_homeStore?.WorldCollectModule?.OnGetDataByCollectBuildId(m_collectionId);
	}

	private MapConst.CollectionStatus GetCollectionStatus()
	{
		WorldCollectBuildData collectBuildData = GetCollectBuildData();
		if (collectBuildData == null || collectBuildData.BuildCollectionId == 0)
		{
			return MapConst.CollectionStatus.UnFixed;
		}
		if (TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetData(collectBuildData.BuildCollectionId).id == 0)
		{
			return MapConst.CollectionStatus.UnFixed;
		}
		return MapConst.CollectionStatus.Working;
	}

	private List<CollectRewardItem> BuildAcquireRewardList()
	{
		List<CollectRewardItem> list = new List<CollectRewardItem>();
		WorldCollectBuildData collectBuildData = GetCollectBuildData();
		if (collectBuildData?.CollectItemList == null || collectBuildData.CollectItemList.Count == 0)
		{
			return list;
		}
		List<Protocal.Cs.CommonItem> list2 = new List<Protocal.Cs.CommonItem>();
		int collectionLatticeLimit = GetCollectionLatticeLimit();
		for (int i = 0; i < collectBuildData.CollectItemList.Count; i++)
		{
			HomeWorldCollectItem homeWorldCollectItem = collectBuildData.CollectItemList.get_Item(i);
			if (homeWorldCollectItem == null || homeWorldCollectItem.ItemType == 0 || homeWorldCollectItem.ItemId == 0 || homeWorldCollectItem.ItemNum <= 0)
			{
				continue;
			}
			if (homeWorldCollectItem.ItemNum <= collectionLatticeLimit)
			{
				list2.Add(CreateCollectProtoItem(homeWorldCollectItem, homeWorldCollectItem.ItemNum));
				continue;
			}
			int num = homeWorldCollectItem.ItemNum % collectionLatticeLimit;
			int num2 = homeWorldCollectItem.ItemNum / collectionLatticeLimit;
			int num3 = ((num == 0) ? num2 : (num2 + 1));
			for (int j = 0; j < num3; j++)
			{
				int itemNum = ((j == num3 - 1 && num != 0) ? num : collectionLatticeLimit);
				list2.Add(CreateCollectProtoItem(homeWorldCollectItem, itemNum));
			}
		}
		List<CommonItem> list3 = DataUtil.ParseRewardConfig(list2, needSort: true);
		for (int k = 0; k < list3.Count; k++)
		{
			CommonItem commonItem = list3.get_Item(k);
			list.Add(new CollectRewardItem
			{
				productId = 0,
				collectNum = (int)commonItem.itemNum,
				itemType = (int)commonItem.itemType,
				itemId = (int)commonItem.itemId
			});
		}
		return list;
	}

	private static int GetOwnItemNum(int itemType, int itemId)
	{
		return AzurWorld.ItemMgr.GetItemNum(itemType, itemId);
	}

	private int GetCollectionLatticeLimit()
	{
		TDGame data = TDGameTable.GetData("COLLECTION_LATTICE_LIMIT");
		if (data.intVal == 0)
		{
			return 999;
		}
		return data.intVal;
	}

	private static Protocal.Cs.CommonItem CreateCollectProtoItem(HomeWorldCollectItem item, int itemNum)
	{
		return new Protocal.Cs.CommonItem
		{
			itemtype = (uint)item.ItemType,
			itemid = (uint)item.ItemId,
			itemnum = (uint)itemNum,
			sortArg1 = (uint)Mathf.Max(item.SortArg1, 0),
			sortArg2 = (uint)Mathf.Max(item.SortArg2, 0)
		};
	}

	private void StartOrRestartTimer(string timerKey, Action<float> callback, float interval, bool once = false)
	{
		if (m_timer == null)
		{
			return;
		}
		if (m_timer.FindTimer(timerKey))
		{
			m_timer.RemoveTimer(timerKey);
		}
		if (once)
		{
			m_timer.AddTimerOnce(timerKey, (float deltaTime) =>
			{
				callback?.Invoke(deltaTime);
			}, interval);
		}
		else
		{
			m_timer.AddTimer(timerKey, (float deltaTime) =>
			{
				callback?.Invoke(deltaTime);
			}, interval);
		}
	}

	private void StopAllTimer()
	{
		m_timer?.RemoveTimer("TickLeftTimeTimer");
		m_timer?.RemoveTimer("RefreshAcquireItemsTimer");
		m_timer?.RemoveTimer("RefreshVerticalScrollNextFrame");
	}

	private void ClearAllLists()
	{
		m_rewardItems.Clear();
		m_rewardTexts.Clear();
		m_buildItems.Clear();
		m_buildTexts.Clear();
		m_acquireItems.Clear();
		m_acquireTexts.Clear();
		m_listReward.Count = 0;
		m_listBuildItems.Count = 0;
		m_listAcquireItems.Count = 0;
	}

	private static string GetFirst(string[] values)
	{
		if (values == null || values.Length == 0)
		{
			return string.Empty;
		}
		return values[0];
	}
}
