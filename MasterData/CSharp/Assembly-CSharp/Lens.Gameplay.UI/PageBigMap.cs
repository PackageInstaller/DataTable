using System;
using System.Collections.Generic;
using System.Text;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.MapManager;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Service.Map;
using Gameplay.Modules.Integrate;
using Gameplay.UI.Page.Map.BigMap.Module;
using Gameplay.UI.Page.Map.BigMap.Module.Collection;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Home;
using Lens.Gameplay.KiboArea;
using Lens.Gameplay.Login;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;
using Lens.Gameplay.Tools;
using Lens.Gameplay.UI.Map;
using Lens.Gameplay.UI.Module;
using Lens.Gameplay.UI.Util;
using Lens.Gameplay.UI.worldExplore;
using Lens.Gameplay.UI.worldExplore.ServerData;
using Lens.Gameplay.Utility;
using Protocal.Cs;
using Protocal.ProtoID;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageBigMap")]
public class PageBigMap : Page, IUpdateSystem, IEscSystem, IUISystem, ICheckable, ITopBarRefreshable
{
	private struct DeferredMapNodeGeneration
	{
		public MapNodeBase node;

		public int version;
	}

	[Flags]
	public enum EMapStatus
	{
		None = 0,
		All = 1,
		KiboArena = 2
	}

	internal sealed class BigMapFeatureContext
	{
		private readonly PageBigMap m_Owner;

		internal MapBuilderData MapData => m_Owner.mapData;

		internal RectTransform ImgMap => m_Owner.m_imgMap;

		internal RectTransform MapShowRect => m_Owner.m_mapShowRect;

		internal RectTransform Layer3 => m_Owner.m_layer3;

		internal TimerComponent Timer => m_Owner.m_Timer;

		internal LTextMeshProUGUIBinderWrap<string> Title => m_Owner.m_txtTitle;

		internal RectTransform NoMaskNode => m_Owner.m_noMaskNode;

		internal RectTransform EntityNode => m_Owner.m_entityNode;

		internal RectTransform MapMaskNode => m_Owner.m_mapMaskNode;

		internal RectTransform ModuleMapPointRoot => m_Owner.R_moduleMapPoint;

		internal MapData SelectedData => m_Owner.m_data;

		internal bool InitAllFinished => m_Owner.initAllFinished;

		internal Dictionary<mapSievingType, List<MapNodeBase>> NodeDic => m_Owner.nodeDic;

		internal Dictionary<string, List<MapNodeBase>> AreaBlockDic => m_Owner.areaBlockDic;

		internal PageBigMap Owner => m_Owner;

		internal ModuleMapPoint MapPointModule => m_Owner._moduleMapPoint;

		internal BigMapFeatureContext(PageBigMap owner)
		{
			m_Owner = owner;
		}

		internal RectTransform GetRectTransform(string name)
		{
			return m_Owner.bind.GetComponent<RectTransform>(name);
		}

		internal Transform GetTransform(string name)
		{
			return m_Owner.bind.GetComponent<Transform>(name);
		}

		internal MeshRenderer GetMeshRenderer(string name)
		{
			return m_Owner.bind.GetComponent<MeshRenderer>(name);
		}

		internal Animation GetAnimation(string name)
		{
			return m_Owner.bind.GetComponent<Animation>(name);
		}

		internal UIEffectControl GetUIEffectControl(string name)
		{
			return m_Owner.bind.GetComponent<UIEffectControl>(name);
		}

		internal LDynamicModule GetDynamicModule(string name)
		{
			return m_Owner.bind.Get<LDynamicModule>(name);
		}

		internal GameObjectBinderWrapBool CreateGameObjectBinderWrapBool(string name)
		{
			return new GameObjectBinderWrapBool(name, m_Owner.bind);
		}

		internal RectTransformBinderWrapVector3 CreateRectTransformBinderWrapVector3(string name)
		{
			return new RectTransformBinderWrapVector3(name, m_Owner.bind);
		}

		internal LButtonBinderWrap<UnityAction> CreateLButtonBinderWrap(string name)
		{
			return new LButtonBinderWrap<UnityAction>(name, m_Owner.bind);
		}

		internal List<MapNodeBase> GetNodeList(mapSievingType type)
		{
			return m_Owner.GetNodeList(type);
		}

		internal void ClearNode(mapSievingType type)
		{
			m_Owner.ClearNode(type);
		}

		internal void InsertMapNodeAtDisplayOrder(Transform parent, RectTransform trans, int displayOrder)
		{
			m_Owner.InsertMapNodeAtDisplayOrder(parent, trans, displayOrder);
		}

		internal void ShowChooseOnNode(MapNodeBase node)
		{
			m_Owner.ShowChooseOnNode(node);
		}

		internal void ClearStaticNodeChoose()
		{
			m_Owner.ClearStaticNodeChoose();
		}

		internal void CheckSurroundingNodes(MapNodeBase node, bool fromClick)
		{
			m_Owner.EnsureMapNodeGenerated(node);
			m_Owner.CheckSurroundingNodes(node, fromClick);
		}

		internal void RefreshOverlapMarkIconSuppression()
		{
			m_Owner.RefreshOverlapMarkIconSuppression();
		}

		internal void FocusTargetPoint(Vector3 pos)
		{
			m_Owner.FocusTargetPoint(pos);
		}

		internal void RebuildTraceEdgeOverlay()
		{
			m_Owner.m_traceEdgeOverlayFeature?.Rebuild();
		}

		internal void ShowNodeDetail(MapNodeBase node)
		{
			m_Owner.ShowNodeDetail(node);
		}

		internal void FocusAreaCenter(float[] centerPos)
		{
			m_Owner.FocusAreaCenter(centerPos);
		}

		internal void InitCenterPos()
		{
			m_Owner.InitCenterPos();
		}

		internal void SetMapPosition(Vector3 pos)
		{
			m_Owner.SetMapPosition(pos);
		}

		internal void SetGoBottomRightActive(bool active)
		{
			m_Owner.m_goBottomRight.Value = active;
		}

		internal void SetMapScale(float value)
		{
			m_Owner.SetMapScale(value);
		}

		internal void TriggerMapNode(MapNodeBase node)
		{
			m_Owner.TriggerMapNode(node);
		}

		internal mapSievingType GetFilterRealType(mapSievingType type)
		{
			if (!changeToNpcType.ContainsKey(type))
			{
				return type;
			}
			return mapSievingType.npc;
		}

		internal void GenerateMapNodeWithoutIcons(MapNodeBase node)
		{
			m_Owner.GenerateMapNodeWithoutIcons(node);
		}

		internal void GenerateMapNode(MapNodeBase node)
		{
			m_Owner.GenerateMapNode(node, loadIconsSync: true);
		}

		internal void RefreshAllMapNodeState()
		{
			m_Owner.RefreshAllMapNodeState();
		}
	}

	public class MapData
	{
		public mapSievingType nodeType;

		public int id = -1;

		public int? birthPoint { get; set; }

		public string? exitName { get; set; }

		public WorldConst.EPagBigMapOpenMode? openMode { get; set; }

		public string? param { get; set; }
	}

	public delegate bool HandleDetailModuleGamepadEscCallback();

	private class TransferData
	{
		public uint sceneId;

		public int type;

		public MapNodeBase node;

		public string name;
	}

	private const string VALUE_SLIDER_SCALE = "value_sliderScale";

	private const string GO_RANDOM_DUNGEON_MAP = "go_randomDungeonMap";

	private const string MODULE_RANDOM_DUNGEON_MAP = "module_randomDungeonMap";

	private const string MODULE_MAP_POINT = "moduleMapPoint";

	private const string SCROLL_LIST_TELE = "scrollList_tele";

	private const string GO_TELE_LIST = "go_teleList";

	private const string TXT_TITLE = "txtTitle";

	private const string SHOW_NODE_DETAIL_PANEL = "show_nodeDetailPanel";

	private const string TOGGLE_MODULE = "toggleModule";

	private const string TOGGLE_MODULE_NAME = "toggleModuleName";

	private const string GO_BOTTOM_RIGHT = "go_bottomRight";

	private const string SHOW_CLOSE_PANEL_BTN = "showClosePanelBtn";

	private const string MODULE_MAP_EXPLORE = "moduleMapExplore";

	private const string MODULE_MAP_EXPLORE_SHOW = "moduleMapExplore_show";

	private const string REWARDS_ON = "rewardsOn";

	private const string FINISH_ON = "finishOn";

	private const string PROCESSING_ON = "processingOn";

	private const string PROCESS = "process";

	private const string MAP_EXPLORE_ENTRY = "mapExploreEntry";

	private const string GO_KIBOARENA_LOCK = "go_KiboArenalock";

	private const string IMG_KIBOARENA_LOCKBG = "img_KiboArenalockBg";

	private const string TXT_EXPLORE_LV = "txt_exploreLv";

	private const string TOGGLE_IS_WIDTH_SCENE_BTNS = "toggle_isWidthSceneBtns";

	private const string ON_CLICK_ADD = "onClick_add";

	private const string ON_CLICK_DECREASE = "onClick_decrease";

	private const string ON_CLICK_OPEN_EXPLORE_MODULE = "onClick_openExploreModule";

	private const string ON_CLICK_CLOSE_EXPLORE_MODULE = "onClick_closeExploreModule";

	private const string ON_CLICK_UP_FLOOR = "onClick_upFloor";

	private const string ON_CLICK_MAP_COLLECTION = "onClick_MapCollection";

	private const string ON_CLICK_CLOSE_NODE_DETAIL = "onClick_closeNodeDetail";

	private const string ON_CLICK_WORLD_BUFF = "onClick_worldBuff";

	private const string ON_CLICK_WORLD_BUFF_SW = "onClick_worldBuff_sw";

	private const string ACTIVE_ABBYSLEVELNUM = "active_abbysLevelNum";

	private const string TXT_ABBYSLEVELNUM = "txt_abbysLevelNum";

	private const string BTN_CLICKOPENABBYS = "btn_clickOpenAbbys";

	private const string ONPOINTENTER_ABBYSLEVELNUM = "OnPointEnter_abbysLevelNum";

	private const string ON_CLICK_MAP_KIBOARENA = "onClick_KiboArena";

	private const string ONRIGHTBTN_FILTER = "onClick_RightBtn_Filter";

	private const string ONRIGHTBTN_EXPLORE = "onClick_RightBtn_Explore";

	private const string ONRIGHTBTN_COLLECTION = "onClick_RightBtn_Collection";

	private const string ONRIGHTBTN_UPPER = "onClick_RightBtn_Upper";

	private const string ONLEFTBTN_MODULEMAPLV = "ModuleMapLv";

	private const string ONLEFTBTN_KIBOARENA = "btn_kiboArena";

	private const string MODULEEXPLORETIPS = "moduleExploreTips";

	private const string MODULEMANYKIBOTIPS = "moduleManyKiboTips";

	private const string GO_BTN_KIBOBELL = "Btn_KiboBell";

	private const string BTN_KIBOBELL = "OnClick_KiboBell";

	private GameObjectBinderWrapBool m_go_kiboBell;

	private LButtonBinderWrap<UnityAction> m_onClickkiboBell;

	private LSliderBinderWrap<UnityAction<float>> m_valueSliderScale;

	private GameObjectBinderWrapBool m_goRandomDungeonMap;

	private UIBindingBinderWrap<ModuleRandomDungeonMap> m_moduleRandomDungeonMap;

	private UIBindingBinderWrap<ModuleMapPoint> m_moduleMapPoint;

	private GameObjectBinderWrapBool m_goTeleList;

	private LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	private GameObjectBinderWrapBool m_showNodeDetailPanel;

	private string m_toggleModuleName;

	private LDynamicModule toggleModule;

	private GameObjectBinderWrapBool m_goBottomRight;

	private GameObjectBinderWrapBool m_showClosePanelBtn;

	private UIBindingBinderWrap<ModuleMapExplorePanel> m_moduleMapExplore;

	private GameObjectBinderWrapBool m_moduleMapExploreShow;

	private GameObjectBinderWrapBool m_rewardsOn;

	private GameObjectBinderWrapBool m_finishOn;

	private GameObjectBinderWrapBool m_processingOn;

	private GameObjectBinderWrapBool m_moduleMapExploreClose;

	private LImageBinderWrapFloat m_process;

	private GameObjectBinderWrapBool m_mapExploreEntry;

	private LTextMeshProUGUIBinderWrap<string> m_txtExploreLv;

	private LToggleBinderWrapBool m_toggleIsWidthSceneBtns;

	private ModuleMapLv moduleMapLv;

	private LDynamicModule m_moduleMapExplorePanel;

	private ModuleMapExplorationInfo moduleMapExplorationInfo;

	private LButtonBinderWrap<UnityAction> m_onClickAdd;

	private LButtonBinderWrap<UnityAction> m_onClickDecrease;

	private RectTransform m_onClickOpenExploreModuleNode;

	private LButtonBinderWrap<UnityAction> m_onClickOpenExploreModule;

	private LButtonBinderWrap<UnityAction> m_onClickCloseExploreModuleBtn;

	private LButtonBinderWrap<UnityAction> m_onClickCloseExploreModule;

	private LButtonBinderWrap<UnityAction> m_onClickUpFloor;

	private RectTransform m_onClickMapCollectionNode;

	private LButtonBinderWrap<UnityAction> m_onClickMapCollection;

	private LButtonBinderWrap<UnityAction> m_onClickCloseNodeDetail;

	private LButtonBinderWrap<UnityAction> m_onClickWorldBuff;

	private LButtonBinderWrap<UnityAction> m_onClickWorldBuffSw;

	private GameObjectBinderWrapBool m_activeAbbysLevelNum;

	private LTextMeshProUGUIBinderWrap<string> m_txtAbbysLevelNum;

	private LButtonBinderWrap<UnityAction> m_btnClickOpenAbbys;

	private LButtonBinderWrap<UnityAction> m_btnPointEnterOpenAbbys;

	private LButtonBinderWrap<UnityAction> m_onClickKiboArena;

	private GameObjectBinderWrapBool m_rightbtn_filter;

	private GameObjectBinderWrapBool m_rightbtn_explore;

	private GameObjectBinderWrapBool m_rightbtn_collection;

	private GameObjectBinderWrapBool m_rightbtn_upper;

	private GameObjectBinderWrapBool m_LeftBtn_ModuleMapLv;

	private GameObjectBinderWrapBool m_LeftBtn_KiboArena;

	private GameObjectBinderWrapBool m_goKiboArenaLock;

	private LButtonBinderWrap<UnityAction> m_imgKiboArenaLockBg;

	private UIBindingBinderWrap<ManyKiboAppear> m_manyKiboTips;

	private bool m_hasRightBtnShowSnapshot;

	private bool m_rightBtnFilterSnapshot;

	private bool m_rightBtnExploreSnapshot;

	private bool m_rightBtnCollectionSnapshot;

	private bool m_rightBtnUpperSnapshot;

	private bool m_LeftBtnModuleMapLvSnapshot;

	private bool m_LeftBtnKiboArenaSnapshot;

	private bool m_rightBtnAbbysLevelSnapshot;

	private const string R_ModuleMapPoint = "R_moduleMapPoint";

	private const string BOARD = "board";

	private const string RECT_LEFT_DOWN = "rectLeftDown";

	private const string RECT_RIGHT_UP = "rectRightUp";

	private const string MAP_SHOW_RECT = "mapShowRect";

	private const string LAYER3 = "Layer3";

	private const string SLIDER_SCALE = "slider_scale";

	private const string ENTITY_NODE = "entityNode";

	private const string RECT_SAFE_LD = "rectSafeLd";

	private const string RECT_SAFE_RU = "rectSafeRu";

	private const string INPUT_TEXT = "input_text";

	private const string ANI_TELE_LIST = "aniTeleList";

	private const string IMG_MAP = "imgMap";

	private const string LIST = "list";

	private const string ANI_PAGE = "aniPage";

	private const string L_ANIMATION = "lAnimation";

	private const string DETAIL_PANEL_ANIM = "detailPanelAnim";

	private const string NO_MASK_NODE = "noMaskNode";

	private const string MAP_MASK_NODE = "mapMaskNode";

	private const string HANDLE = "handle";

	private const string R_TRANS_MAP_COLLECTION = "rTransMapCollection";

	private const string REDDOTEXPLORE = "m_reddotExplore";

	private const string ABBYSTOPRIGHTICON = "AbbysTopRightIcon";

	private const string MODULE_MAP_LV = "moduleMapLv";

	private const string GO_KIBOARENA = "go_kiboArena";

	private RectTransform R_moduleMapPoint;

	private RectTransform m_board;

	private RectTransform m_rectLeftDown;

	private RectTransform m_rectRightUp;

	private RectTransform m_mapShowRect;

	private RectTransform m_layer3;

	private LSlider m_sliderScale;

	private RectTransform m_entityNode;

	private RectTransform m_rectSafeLd;

	private RectTransform m_rectSafeRu;

	private LInputField m_inputText;

	private Animation m_aniTeleList;

	private RectTransform m_imgMap;

	private LTableView m_list;

	private Animation m_aniPage;

	private LAnimation m_lAnimation;

	private Animation m_detailPanelAnim;

	private RectTransform m_noMaskNode;

	private RectTransform m_mapMaskNode;

	private Dictionary<Transform, int> m_transToDisplayOrder = new Dictionary<Transform, int>();

	private RectTransform m_handle;

	private RectTransform m_moduleMapLv;

	private RectTransform m_reddotExplore;

	private RectTransform m_reddotKiboArena;

	private Vector2 m_viewportWorldMin;

	private Vector2 m_viewportWorldMax;

	private const int DEFERRED_MAP_NODE_GENERATE_PER_FRAME = 1;

	private readonly Queue<DeferredMapNodeGeneration> m_deferredMapNodeQueue = new Queue<DeferredMapNodeGeneration>();

	private readonly Dictionary<MapNodeBase, int> m_deferredMapNodeVersions = new Dictionary<MapNodeBase, int>();

	private int m_nextDeferredMapNodeVersion;

	private RectTransform m_rTransMapCollection;

	private LImage m_abbysTopRightIcon;

	private EMapStatus _mapStatus;

	private string sharedChoosePrefabPath = "UI/Pages/Map/BigMap/cellMapNodeChoose.prefab";

	private LuaTable _sceneStore = LuaShitManager.GetTable("L_SceneStore");

	private LuaTable _homeStore = LuaShitManager.GetTable("L_HomeStore");

	private LuaTable _petDuelStore = LuaShitManager.GetTable("L_PetDuelStore");

	private LuaTable _guideManager = LuaShitManager.GetTable("L_GuideManager");

	private LuaTable L_UI;

	private MapBuilderData mapData;

	private MapBuilder mapBuilder;

	private Dictionary<mapSievingType, List<MapNodeBase>> nodeDic = new Dictionary<mapSievingType, List<MapNodeBase>>();

	private Dictionary<string, List<MapNodeBase>> areaBlockDic = new Dictionary<string, List<MapNodeBase>>();

	private float mapScale;

	private int areaId;

	private bool fromWorldArea;

	private bool toWorldArea;

	private bool bMovingAnim;

	private MapData m_data;

	private GameObject sharedChooseGo;

	private RectTransform sharedChooseTrans;

	private MapNodeBase currentChooseNode;

	private bool isAccess;

	private bool _pendingRefreshByTypeNodes;

	private int kiBoId;

	private MapNodeBase kiBoNode;

	private int isAccessAreaId;

	private HashSet<int> tempWorldLstId;

	private PageBigMapOptions uiOptions;

	private TimerComponent m_Timer;

	private ModuleMapPoint _moduleMapPoint;

	private AbbysStore m_abbysStore;

	private MapAbbysNode m_mapAbbysNode;

	private int sceneOcTree;

	private MapAirWallNode m_airWallNode;

	private float m_lastAirWallRefreshScale = -1f;

	private const float AreaBlockShowMaxPercent = 0.33f;

	private const float MiniAreaBlockShowMaxPercent = 1f;

	private readonly List<float> m_zoomShowMins = new List<float>(32);

	private readonly List<float> m_zoomShowMaxs = new List<float>(32);

	private bool m_zoomShowBandsReady;

	private BigMapBossFirstChestNodeFeature m_bossFirstChestNodeFeature;

	private BigMapFeatureContext m_bigMapFeatureContext;

	private BigMapPlayerNodeFeature m_playerNodeFeature;

	private BigMapSystemUnlockFeature m_systemUnlockFeature;

	private BigMapCollectionTraceFeature m_collectionTraceFeature;

	private BigMapJourneyTraceFeature m_journeyTraceFeature;

	private BigMapFilterFeature m_filterFeature;

	private BigMapKiboArenaFilterFeature m_kiboArenaFilterFeature;

	private BigMapAreaUnlockFeature m_areaUnlockFeature;

	private BigMapExplorationAreaLightFeature m_explorationAreaLightFeature;

	private BigMapNodeLayerFeature m_nodeLayerFeature;

	private BigMapTraceEdgeOverlayFeature m_traceEdgeOverlayFeature;

	private static readonly Dictionary<mapSievingType, int> changeToNpcType = new Dictionary<mapSievingType, int>
	{
		[mapSievingType.dungeon] = 1,
		[mapSievingType.boss] = 1,
		[mapSievingType.dungeonBoss] = 1,
		[mapSievingType.eliteBoss] = 1,
		[mapSievingType.rebornDoor] = 1,
		[mapSievingType.kiboEgg] = 1,
		[mapSievingType.fish] = 1,
		[mapSievingType.kiboDuel] = 1,
		[mapSievingType.entrustTaskNpc] = 1,
		[mapSievingType.explore] = 1,
		[mapSievingType.areaLevel] = 1,
		[mapSievingType.kiboduelGroup] = 1,
		[mapSievingType.monsterBoss] = 1
	};

	private static readonly Dictionary<mapSievingType, Type> TypeToModuleType = new Dictionary<mapSievingType, Type>
	{
		[mapSievingType.task] = typeof(ModuleMapTaskInfo),
		[mapSievingType.journey] = typeof(ModuleMapJourneyInfo),
		[mapSievingType.fish] = typeof(ModuleMapFishInfo),
		[mapSievingType.dungeon] = typeof(ModuleMapDungeonInfo),
		[mapSievingType.dynamicDungeon] = typeof(ModuleMapDungeonInfo),
		[mapSievingType.boss] = typeof(ModuleMapBossInfoNew),
		[mapSievingType.dungeonBoss] = typeof(ModuleMapBossInfoNew),
		[mapSievingType.eliteBoss] = typeof(ModuleMapEliteBossInfo),
		[mapSievingType.kiboEgg] = typeof(ModuleMapCommonInfo),
		[mapSievingType.kiboGroup] = typeof(ModuleMapKiboInfo),
		[mapSievingType.collection] = typeof(ModuleMapWildCollectionInfo),
		[mapSievingType.kiboDuel] = typeof(ModuleMapKiBoDuelInfo),
		[mapSievingType.specialPet] = typeof(ModuleMapSpecialPetInfo),
		[mapSievingType.homeTrace] = typeof(ModuleMapHomeTraceInfo),
		[mapSievingType.entrustTaskNpc] = typeof(ModuleMapEntrustTaskNpcInfoNew),
		[mapSievingType.wildBuffBuild] = typeof(ModuleMapWildBuffBuildInfo),
		[mapSievingType.mapCollectionItem] = typeof(ModuleMapCommonInfo),
		[mapSievingType.areaLevel] = typeof(ModuleMapAreaLevelInfo),
		[mapSievingType.explore] = typeof(ModuleMapCommonInfo),
		[mapSievingType.kiboduelGroup] = typeof(ModuleMapKiboDuelGroupInfo),
		[mapSievingType.abbys] = typeof(ModuleMapAbbysInfo),
		[mapSievingType.monsterBoss] = typeof(ModuleMapMonsterBossInfo),
		[mapSievingType.manyKiboAppear] = typeof(ModuleMapManyKiboInfo)
	};

	private ModuleMapPointPanelDelete mapPointDelete;

	private bool initAllFinished;

	private bool isJumpFromCatalog;

	private int m_affixBossBigMapSyncSerial;

	private bool m_isMapPointPanelShown;

	private bool m_isMapPointPanelDeleteShown;

	private bool m_isMapPointPanelDeleteChooseMode;

	private const string MapExplorationDynamicModuleName = "ModuleMapExplorationInfo";

	private const string ExploreTipsModuleName = "cellExploreTips";

	private const string ExploreTipsPrefabPath = "UI/Pages/Map/ExplorationMap/cellExploreTips.prefab";

	private const string ExploreOpenCloseAnimationName = "anim_bigmap_close";

	private const string ExploreOpenAnimationName = "anim_bigmap_open";

	private const string ExploreOpenCloseAnimationTimerName = "PageBigMap.ExploreOpenCloseAnimation";

	private const string ExploreTopBarCloseBtnHideSource = "PageBigMap.Explore";

	private const string MythicalPetExploreTipAfterOpenTimerName = "PageBigMap.MythicalPetExploreTipAfterOpen";

	private const string ExplorationModulePrefabPath = "UI/Pages/Map/BigMap/ModuleMapExplorationInfo.prefab";

	private const string ExploreRightPanelOpenSfx = "Play_SFX_System_UI_General_RightPanel_Open";

	private const string ExploreRightPanelCloseSfx = "Play_SFX_System_UI_General_RightPanel_Close";

	private static readonly string[] ExploreStackedOverlayPages = new string[2] { "pageExplore", "pageExplorationRewards" };

	private bool m_IsMapExploreShown;

	private bool m_IsMapExploreModuleLoading;

	private int m_pendingExploreOverlayAreaId;

	private float m_savedMapScaleBeforeExplore = -1f;

	private Vector2 m_savedMapPositionBeforeExplore;

	private bool m_hasSavedMapPositionBeforeExplore;

	private bool m_hasExploreOverlayUiSnapshot;

	private bool m_moduleMapLvVisibleSnapshot;

	private bool m_onClickKiboArenaVisibleSnapshot;

	private bool m_hasMapMaskNodeSnapshot;

	private bool m_mapMaskNodeVisibleSnapshot;

	private bool m_IsExploreTipsModuleLoading;

	private bool m_pendingExploreTipsRefresh;

	private cellExploreTips m_moduleExploreTips;

	private LDynamicModule m_moduleExploreTipsRoot;

	private bool m_isExploreOpenCloseAnimationPlaying;

	private bool m_pendingExploreClose;

	private int m_pendingExploreOpenAnimationAreaId;

	private bool m_playExploreOpenAnimationOnShown;

	private int m_mythicalPetExploreTipUnlockSceneId;

	private int m_mythicalPetExploreTipUnlockWorldAreaId;

	private string m_mythicalPetExploreTipUnlockCondition;

	private bool m_hasMythicalPetExploreTipUnlockCondition;

	private const string GAMEPAD_CURSOR = "gamepadCursor";

	private const string INPUT_BINDING = "inputBinding";

	public const string LEVEL_AREA_NAME = "AreaKiboArenaLevel";

	public const string RIVAL_AREA_NAME = "AreaKiboArenaRival";

	private RectTransform m_gamepadCursor;

	private UIInputActionBinding m_inputActionBinding;

	private const float LSTICK_MOVE_RATIO = 1000f;

	private const float ZOOM_RATIO = 0.6f;

	private const int MAX_LOCK_CNT = 2;

	private Vector2 m_MoveInput = Vector2.zero;

	private float m_ZoomInInput;

	private float m_ZoomOutInput;

	private MapBuilderData.ReachStatus m_LastReachStatus;

	private Vector2 m_CursorMoveSize = Vector2.zero;

	private bool m_IsCollectionShown;

	private bool m_IsCollectionTraceShown;

	private string m_bottomInfoGroupName;

	private int m_SubmitLockCnt;

	private Action m_onGamepadEsc;

	public HandleDetailModuleGamepadEscCallback onDetailModuleGamepadEscCallback;

	private const string GRP_NORMAL = "GroupNormal";

	private const string GRP_OVERLAP = "GroupOverlap";

	private const string GRP_FILTER_OFF = "GroupFilterOff";

	private const string GRP_FILTER_ON = "GroupFilterOn";

	private const string GRP_ADD_MARK = "GroupAddMark";

	private const string GRP_DELETE_MARK_LIST_MODE = "GroupDeleteMarkListMode";

	private const string GRP_DELETE_MARK_MAP_MODE = "GroupDeleteMarkMapMode";

	private const string GRP_COLLECTION = "GroupCollection";

	private const string GRP_NORMAL_WITH_TRACE = "GroupNormalWithTrace";

	private const float PINCH_SPEED = 0.8f;

	private const string PREF_GM_BIGMAP_PINCH_SPEED = "gm_bigmap_pinch_speed";

	private static float s_bigMapPinchSpeedOverride = -1f;

	private bool isScaling;

	private const float GM_LONG_PRESS_SECONDS = 3f;

	private const string TIMER_GM_LONG_PRESS = "gm_bigmap_point_teleport_long_press";

	private int m_gmLongPressToken;

	private bool m_gmLongPressPending;

	private bool m_gmLongPressConsumed;

	private Vector2 m_gmLongPressScreenPos;

	private bool isDragInMapPos;

	private bool m_nativeMapPinchActive;

	private float m_nativeMapPinchDistance;

	private LuaTable _debugActions;

	private List<InteractItemData> m_mapInteractItemDataList;

	private const string SHOW_MAP_INTERACTIVE = "showMapInteractive";

	private const string MODULE_MAP_INTERACTIVE_ROOT = "moduleMapInteractiveRoot";

	private const string MODULE_COMMON_INTERACT_KEY = "moduleCommonInteract";

	private const string MODULE_COMMON_INTERACT_ASSET = "UI/CommonModules/Interact/ModuleCommonInteract";

	private GameObjectBinderWrapBool m_showMapInteractive;

	private LDynamicModule m_moduleMapInteractiveRoot;

	private int m_kiboEggBigMapSyncSerial;

	private int m_manyKiboBigMapSyncSerial;

	private int m_pendingManyKiboWorldMapId;

	private int m_autoFocusedManyKiboWorldMapId;

	private const string NodeDetailTopBarBtnHideSource = "PageBigMap.NodeDetail";

	private const string NodeDetailHideTimerKey = "PageBigMap.NodeDetailHide";

	private bool m_IsDetailPanelShown;

	public Action<bool> onDetailPanelShownChanged;

	private TransferData transferData;

	private PageCommonTipParams m_param;

	public EMapStatus mapStatus
	{
		get
		{
			return _mapStatus;
		}
		set
		{
			if (value == EMapStatus.KiboArena && (m_IsMapExploreShown || m_isExploreOpenCloseAnimationPlaying))
			{
				ClearExploreOpenAnimationState();
				SetExploreShown(isShown: false);
			}
			_mapStatus = value;
			SetRightBtnShow(EMapStatus.All == value);
			switch (value)
			{
			case EMapStatus.KiboArena:
				SetAreaBlockOnlyMode(isOnlyShowAreaBlock: true, new mapSievingType[1] { mapSievingType.kiboduelGroup });
				break;
			case EMapStatus.All:
				SetAreaBlockOnlyMode(isOnlyShowAreaBlock: false);
				break;
			}
			RefreshKiboArenaLock();
			OnRefreshTopBar();
			RefreshAllNodeState();
			RefreshAllNodePos();
			RefreshKiboBell();
		}
	}

	private WorldExploreStore _worldExploreStore => StoreManager.GetStore<WorldExploreStore>();

	public RectTransform MapShowRect => m_mapShowRect;

	public bool isMapPointPanelShown => m_isMapPointPanelShown;

	public bool isMapPointPanelDeleteShown => m_isMapPointPanelDeleteShown;

	public bool isMapPointPanelDeleteChooseMode
	{
		get
		{
			return m_isMapPointPanelDeleteChooseMode;
		}
		set
		{
			m_isMapPointPanelDeleteChooseMode = value;
			RefreshBottomInfo();
		}
	}

	public bool IsDetailPanelShown => m_IsDetailPanelShown;

	public override void BindComponent()
	{
		base.BindComponent();
		EnsureBigMapFeatures();
		m_reddotKiboArena = bind.GetComponent<RectTransform>("go_kiboArena");
		R_moduleMapPoint = bind.GetComponent<RectTransform>("R_moduleMapPoint");
		m_board = bind.GetComponent<RectTransform>("board");
		m_collectionTraceFeature?.BindComponents();
		m_rectLeftDown = bind.GetComponent<RectTransform>("rectLeftDown");
		m_rectRightUp = bind.GetComponent<RectTransform>("rectRightUp");
		m_mapShowRect = bind.GetComponent<RectTransform>("mapShowRect");
		m_layer3 = bind.uiBinding.GetBindComponent("Layer3").transform as RectTransform;
		m_playerNodeFeature?.BindComponents();
		m_sliderScale = bind.GetComponent<LSlider>("slider_scale");
		m_entityNode = bind.GetComponent<RectTransform>("entityNode");
		m_rectSafeLd = bind.GetComponent<RectTransform>("rectSafeLd");
		m_rectSafeRu = bind.GetComponent<RectTransform>("rectSafeRu");
		m_inputText = bind.GetComponent<LInputField>("input_text");
		m_aniTeleList = bind.GetComponent<Animation>("aniTeleList");
		m_imgMap = bind.GetComponent<RectTransform>("imgMap");
		m_list = bind.GetComponent<LTableView>("list");
		m_aniPage = bind.GetComponent<Animation>("aniPage");
		m_lAnimation = bind.GetComponent<LAnimation>("lAnimation");
		BindNodeDetailComponents();
		m_noMaskNode = bind.GetComponent<RectTransform>("noMaskNode");
		m_mapMaskNode = bind.GetComponent<RectTransform>("mapMaskNode");
		m_handle = bind.GetComponent<RectTransform>("handle");
		m_abbysTopRightIcon = bind.GetComponent<LImage>("AbbysTopRightIcon");
		m_nodeLayerFeature?.BindComponents();
		m_areaUnlockFeature?.BindComponents();
		m_systemUnlockFeature?.BindComponents();
		BindExploreComponents();
		m_go_kiboBell = new GameObjectBinderWrapBool("Btn_KiboBell", bind);
		m_onClickkiboBell = new LButtonBinderWrap<UnityAction>("OnClick_KiboBell", bind);
		m_valueSliderScale = new LSliderBinderWrap<UnityAction<float>>("value_sliderScale", bind);
		m_goRandomDungeonMap = new GameObjectBinderWrapBool("go_randomDungeonMap", bind);
		m_rightbtn_filter = new GameObjectBinderWrapBool("onClick_RightBtn_Filter", bind);
		m_rightbtn_explore = new GameObjectBinderWrapBool("onClick_RightBtn_Explore", bind);
		m_rightbtn_collection = new GameObjectBinderWrapBool("onClick_RightBtn_Collection", bind);
		m_rightbtn_upper = new GameObjectBinderWrapBool("onClick_RightBtn_Upper", bind);
		m_LeftBtn_ModuleMapLv = new GameObjectBinderWrapBool("ModuleMapLv", bind);
		m_LeftBtn_KiboArena = new GameObjectBinderWrapBool("btn_kiboArena", bind);
		m_goKiboArenaLock = new GameObjectBinderWrapBool("go_KiboArenalock", bind);
		m_imgKiboArenaLockBg = new LButtonBinderWrap<UnityAction>("img_KiboArenalockBg", bind);
		m_moduleRandomDungeonMap = new UIBindingBinderWrap<ModuleRandomDungeonMap>("module_randomDungeonMap", bind, this);
		m_moduleMapPoint = new UIBindingBinderWrap<ModuleMapPoint>("moduleMapPoint", bind, this);
		m_goTeleList = new GameObjectBinderWrapBool("go_teleList", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txtTitle", bind);
		m_goBottomRight = new GameObjectBinderWrapBool("go_bottomRight", bind);
		BindMapInteractiveComponents();
		m_filterFeature?.BindComponents();
		m_kiboArenaFilterFeature?.BindComponents();
		m_toggleIsWidthSceneBtns = new LToggleBinderWrapBool("toggle_isWidthSceneBtns", bind);
		m_onClickAdd = new LButtonBinderWrap<UnityAction>("onClick_add", bind);
		m_onClickDecrease = new LButtonBinderWrap<UnityAction>("onClick_decrease", bind);
		m_onClickUpFloor = new LButtonBinderWrap<UnityAction>("onClick_upFloor", bind);
		m_onClickMapCollectionNode = bind.GetComponent<RectTransform>("onClick_MapCollection");
		m_onClickMapCollection = new LButtonBinderWrap<UnityAction>("onClick_MapCollection", bind);
		m_onClickKiboArena = new LButtonBinderWrap<UnityAction>("onClick_KiboArena", bind);
		m_onClickWorldBuff = new LButtonBinderWrap<UnityAction>("onClick_worldBuff", bind);
		m_onClickWorldBuffSw = new LButtonBinderWrap<UnityAction>("onClick_worldBuff_sw", bind);
		m_activeAbbysLevelNum = new GameObjectBinderWrapBool("active_abbysLevelNum", bind);
		m_txtAbbysLevelNum = new LTextMeshProUGUIBinderWrap<string>("txt_abbysLevelNum", bind);
		m_btnClickOpenAbbys = new LButtonBinderWrap<UnityAction>("btn_clickOpenAbbys", bind);
		m_btnPointEnterOpenAbbys = new LButtonBinderWrap<UnityAction>("OnPointEnter_abbysLevelNum", bind);
		m_manyKiboTips = new UIBindingBinderWrap<ManyKiboAppear>("moduleManyKiboTips", bind, this);
		BindGamepadComponents();
	}

	public override void Created()
	{
		m_Timer = AddComponent<TimerComponent>();
		L_UI = LuaShitManager.GetTable("L_UI");
		InitBigMapInputOnCreated();
		InitMethod();
		EnsureBigMapFeatures();
	}

	private void EnsureBigMapFeatures()
	{
		if (m_bigMapFeatureContext == null)
		{
			m_bigMapFeatureContext = new BigMapFeatureContext(this);
		}
		if (m_bossFirstChestNodeFeature == null)
		{
			m_bossFirstChestNodeFeature = new BigMapBossFirstChestNodeFeature(GetNodeList);
		}
		if (m_playerNodeFeature == null)
		{
			m_playerNodeFeature = new BigMapPlayerNodeFeature(m_bigMapFeatureContext);
		}
		if (m_systemUnlockFeature == null)
		{
			m_systemUnlockFeature = new BigMapSystemUnlockFeature(m_bigMapFeatureContext);
		}
		if (m_collectionTraceFeature == null)
		{
			m_collectionTraceFeature = new BigMapCollectionTraceFeature(m_bigMapFeatureContext);
		}
		if (m_journeyTraceFeature == null)
		{
			m_journeyTraceFeature = new BigMapJourneyTraceFeature(m_bigMapFeatureContext);
		}
		if (m_filterFeature == null)
		{
			m_filterFeature = new BigMapFilterFeature(m_bigMapFeatureContext);
		}
		if (m_kiboArenaFilterFeature == null)
		{
			m_kiboArenaFilterFeature = new BigMapKiboArenaFilterFeature(m_bigMapFeatureContext);
		}
		if (m_areaUnlockFeature == null)
		{
			m_areaUnlockFeature = new BigMapAreaUnlockFeature(m_bigMapFeatureContext);
		}
		if (m_explorationAreaLightFeature == null)
		{
			m_explorationAreaLightFeature = new BigMapExplorationAreaLightFeature(m_bigMapFeatureContext);
		}
		if (m_nodeLayerFeature == null)
		{
			m_nodeLayerFeature = new BigMapNodeLayerFeature(m_bigMapFeatureContext);
		}
		if (m_traceEdgeOverlayFeature == null)
		{
			m_traceEdgeOverlayFeature = new BigMapTraceEdgeOverlayFeature(m_bigMapFeatureContext);
		}
	}

	public override void OnPreOpen()
	{
		InitEvent();
		RegisterModule();
		SetOpenOptions();
		InitData();
		InitModule();
		m_systemUnlockFeature?.InitSystem();
		InitTargetCenter();
		OptimizeNodeLoadingByViewport();
		m_traceEdgeOverlayFeature?.Rebuild();
	}

	public override void OnOpen()
	{
		PlayOpenAnimation();
		m_areaUnlockFeature?.PlayUnlockAreaOpenEffect();
		InvokeOpenCallback();
		ScheduleMythicalPetExploreTipAfterOpenAnimation();
	}

	public override void OnShow()
	{
		RefreshKiboArenaLock();
		PlayToWorldAreaAnim();
		RefreshPlayerTargetIndicator();
		ShowGamepadCursorIfNeed();
		RequestManyKiboAppearForCurrentMap();
		RequestAffixBossMapNodesForCurrentMap();
		RequestKiboEggMapNodesForCurrentMap();
		RequestBossRefreshInfosForCurrentMap();
		ScheduleMythicalPetExploreTipAfterOpenAnimation();
	}

	public void OnUpdate(float deltaTime)
	{
		FlushPendingRefreshByTypeNodes();
		UpdateNativeMapPinch();
		UpdateGamepadInput(deltaTime);
		ProcessDeferredMapNodeGeneration();
		RefreshPlayerTargetIndicator();
		m_traceEdgeOverlayFeature?.Refresh();
		RefreshAirWallNodeScaleIfNeed();
		RefreshManyKiboTipsOnUpdate();
	}

	public override void OnClose()
	{
		_pendingRefreshByTypeNodes = false;
		base.OnClose();
		ClearExploreOpenAnimationState();
		StopPlayerNodeOnClose();
		m_areaUnlockFeature?.DestroyUnlockAreaMaskInstanceMaterials();
		DisposeBigMapInputAndEvents();
		HideMapPanelsOnClose();
		DisposeExplorationModuleAsset();
		ClearMap();
		ClearSharedChooseNode();
		ClearViewportWorldBounds();
		m_systemUnlockFeature?.DestroyAllLocker();
		ResetForceShowTaskOnClose();
		ClearTrackKiboPreviewOnClose();
		UnRegisterKiboArenaAreaLevelRedDot();
	}

	private void ClearTrackKiboPreviewOnClose()
	{
		StoreManager.GetStore<MapStore>().ClearPreviewKiboNode();
	}

	private void InitModule()
	{
		InitMapPointModule();
		RegisterExploreRedDot();
		RegisterKiboArenaAreaLevelRedDot();
	}

	private void InitData()
	{
		InitBigMapOpenState();
		InitOpenAnimationState();
		RegisterMapInputs();
		ApplyJumpOptionsIfNeed();
		InitSelectedMapData();
		InitRuntimeStores();
		InitSharedChooseNode();
		InitMap(ResolveOpenAreaId());
	}

	private void InitMap(int areaId)
	{
		InitMapData(areaId);
		if (mapData != null && !(m_imgMap == null))
		{
			ResetMapBuilderIfAreaChanged();
			GenerateMapPaintAndOverlays();
			ConfigureMapBuilderTarget();
			InitMapViewByMapType(areaId);
			InitAllMapNode(areaId);
			SetInitPosition();
			InitMapExplore();
			InitModule();
			RequestAbyssGlobalView();
			InitExplorePanels();
			RequestManyKiboAppearForCurrentMap();
			RequestAffixBossMapNodesForCurrentMap();
			RequestKiboEggMapNodesForCurrentMap();
			RequestBossRefreshInfosForCurrentMap();
			TryShowMythicalPetExploreTip();
		}
	}

	public void PlayOpenAnimation()
	{
		if (fromWorldArea)
		{
			m_lAnimation.AddPlayTask("anim_bigmap_in");
		}
		else
		{
			m_lAnimation.AddPlayTask("anim_bigmap_open");
		}
	}

	private void InvokeOpenCallback()
	{
		if (uiOptions?.openCallback != null)
		{
			uiOptions.openCallback();
		}
	}

	private void PlayToWorldAreaAnim()
	{
		if (toWorldArea)
		{
			toWorldArea = false;
			m_lAnimation.SampleAnimation("anim_bigmap_open");
			m_lAnimation.AddPlayTask("anim_bigmap_in");
		}
	}

	private void RefreshPlayerTargetIndicator()
	{
		m_playerNodeFeature?.CheckSelfPointIsOutScreen();
	}

	private void ShowGamepadCursorIfNeed()
	{
		GamepadOnShow();
	}

	private void UpdateGamepadInput(float deltaTime)
	{
		GamepadUpdate(deltaTime);
	}

	private void RefreshAirWallNodeScaleIfNeed()
	{
		if (m_airWallNode != null && mapData != null && !Mathf.Approximately(m_lastAirWallRefreshScale, mapData.imgScale))
		{
			m_lastAirWallRefreshScale = mapData.imgScale;
			m_airWallNode.RefreshState(mapData);
		}
	}

	private void StopPlayerNodeOnClose()
	{
		m_playerNodeFeature?.StopPlayerEffectLoop();
	}

	private void DisposeBigMapInputAndEvents()
	{
		DisposeEvent();
		UnregisterBigMapShortcutInput();
		UnregisterBigMapMouseScroll();
		UnRegisterTouch();
		UnregisterGamepad();
	}

	private void HideMapPanelsOnClose()
	{
		m_showNodeDetailPanel.Value = false;
		m_moduleMapExploreShow.Value = false;
	}

	private void ClearSharedChooseNode()
	{
		if (sharedChooseGo != null)
		{
			UnityEngine.Object.Destroy(sharedChooseGo);
			sharedChooseGo = null;
			sharedChooseTrans = null;
			currentChooseNode = null;
		}
	}

	private void ClearViewportWorldBounds()
	{
		m_viewportWorldMin = Vector2.zero;
		m_viewportWorldMax = Vector2.zero;
	}

	private void ResetForceShowTaskOnClose()
	{
		AzurWorld.TaskMgr.SetForceShowTaskId(-1);
	}

	private void ClearMap()
	{
		ClearDeferredMapNodeGeneration();
		m_traceEdgeOverlayFeature?.Dispose();
		m_explorationAreaLightFeature?.Hide();
		m_airWallNode?.OnDestroy();
		m_lastAirWallRefreshScale = -1f;
		ClearAllNode();
		if (mapBuilder != null)
		{
			mapBuilder.RemovePaint();
			mapBuilder.OnDestroy();
			mapBuilder = null;
		}
	}

	public RectTransform GetMapShowRect()
	{
		return m_mapShowRect;
	}

	public void SetAreaBlockOnlyMode(bool isOnlyShowAreaBlock)
	{
		m_nodeLayerFeature?.SetAreaBlockOnlyMode(isOnlyShowAreaBlock);
	}

	public void SetAreaBlockOnlyMode(bool isOnlyShowAreaBlock, IEnumerable<mapSievingType> otherNodeTypes)
	{
		m_nodeLayerFeature?.SetAreaBlockOnlyMode(isOnlyShowAreaBlock, otherNodeTypes);
	}

	public void SetAreaBlockOnlyMode(bool isOnlyShowAreaBlock, IEnumerable<int> otherNodeTypes)
	{
		m_nodeLayerFeature?.SetAreaBlockOnlyMode(isOnlyShowAreaBlock, otherNodeTypes);
	}

	public void RebuildMapForArea(int areaId)
	{
		ClearMap();
		InitMap(areaId);
		m_playerNodeFeature?.FocusPlayerPos();
		OptimizeNodeLoadingByViewport();
		CreateMapBG();
		TryShowMythicalPetExploreTip();
	}

	private void ClearAllNode()
	{
		m_nodeLayerFeature?.ClearMovedNodes();
		if (nodeDic != null)
		{
			foreach (KeyValuePair<mapSievingType, List<MapNodeBase>> item in nodeDic)
			{
				ClearNode(item.Key);
			}
		}
		if (_moduleMapPoint != null)
		{
			_moduleMapPoint.ClearSelfNode();
		}
		if (areaBlockDic != null)
		{
			foreach (KeyValuePair<string, List<MapNodeBase>> item2 in areaBlockDic)
			{
				foreach (MapNodeBase item3 in item2.Value)
				{
					if (item3.trans != null)
					{
						m_transToDisplayOrder.Remove(item3.trans);
					}
					item3.OnDestroy();
					ClassManager.Free(item3);
				}
				item2.Value.Clear();
			}
		}
		m_transToDisplayOrder.Clear();
	}

	private void InitTargetCenter()
	{
		Vector3? center = InitMode();
		if (!InitTargetCenterByOpenOptions(center))
		{
			TryFocusTracingKiboGroupNode();
		}
		FinishInitTargetCenter();
	}

	private bool InitTargetCenterByOpenOptions(Vector3? center)
	{
		if (uiOptions == null)
		{
			InitCenter(center);
			return false;
		}
		if (TryFocusAreaPositionOption())
		{
			return true;
		}
		if (TryFocusTaskOption())
		{
			return true;
		}
		if (TryFocusTargetParamOption(center))
		{
			return true;
		}
		if (TryFocusSpecialPetOption())
		{
			return true;
		}
		if (TryFocusJumpParamOption(center))
		{
			return true;
		}
		if (TryFocusHomeTraceOption())
		{
			return true;
		}
		if (TryFocusMythicalPetOption())
		{
			return true;
		}
		if (TryFocusTrackNodeOption())
		{
			return true;
		}
		InitCenter(center);
		return false;
	}

	private bool TryFocusAreaPositionOption()
	{
		if (uiOptions.areaPos == Vector3.zero)
		{
			return false;
		}
		InitCenterPos();
		return true;
	}

	private bool TryFocusTaskOption()
	{
		if (uiOptions.taskId == 0 || uiOptions.areaId == 0)
		{
			return false;
		}
		if (!TriggerFirstNode(mapSievingType.task, (MapNodeBase node) => node.id == uiOptions.taskId && node is MapTaskNode mapTaskNode && !mapTaskNode.isOptional))
		{
			TriggerFirstNode(mapSievingType.task, (MapNodeBase node) => node.id == uiOptions.taskId);
		}
		return true;
	}

	private bool TryFocusTargetParamOption(Vector3? center)
	{
		if (uiOptions.targetParam == null || uiOptions.targetParam.Count <= 0)
		{
			return false;
		}
		foreach (int[] item in uiOptions.targetParam)
		{
			if (item != null && item.Length >= 2)
			{
				mapSievingType nodeType = (mapSievingType)item[0];
				int nodeId = item[1];
				List<MapNodeBase> nodeList = GetNodeList(nodeType);
				if (nodeList == null)
				{
					InitCenter(center);
					return true;
				}
				TriggerFirstNode(nodeList, (MapNodeBase node) => node.id == nodeId);
			}
		}
		return true;
	}

	private bool TryFocusSpecialPetOption()
	{
		if (uiOptions.specialParams.map_id == 0 || uiOptions.areaId == 0)
		{
			return false;
		}
		foreach (MapNodeBase node in GetNodeList(mapSievingType.specialPet))
		{
			if (uiOptions.specialParams.obj_id == node.id)
			{
				TriggerSpecialPetMapNodeInOpen(node);
				break;
			}
		}
		return true;
	}

	private bool TryFocusJumpParamOption(Vector3? center)
	{
		if (uiOptions.jumpParams == null || uiOptions.jumpParams.Count == 0 || !int.TryParse(uiOptions.jumpParams.get_Item(0), out var result))
		{
			return false;
		}
		JumpMapType jumpMapType = (JumpMapType)result;
		if (jumpMapType != JumpMapType.Abbys && jumpMapType != JumpMapType.KiboArena && uiOptions.jumpParams.Count <= 1)
		{
			return false;
		}
		switch (jumpMapType)
		{
		case JumpMapType.Area:
			FocusAreaJumpParam(center);
			break;
		case JumpMapType.Kibo:
			FocusKiboJumpParam();
			break;
		case JumpMapType.Birth:
			FocusBirthJumpParam();
			break;
		case JumpMapType.Abbys:
			JumpMapAbbysInfo();
			break;
		case JumpMapType.KiboArena:
			JumpMapKiboArenaInfo();
			break;
		}
		return true;
	}

	private void FocusAreaJumpParam(Vector3? center)
	{
		if (!CanTriggerAreaJumpTarget())
		{
			return;
		}
		TDWorldFilterMark cfg = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(int.Parse(uiOptions.jumpParams.get_Item(1)));
		mapSievingType mapSievingType2 = (mapSievingType)cfg.markType;
		if (changeToNpcType.ContainsKey(mapSievingType2))
		{
			mapSievingType2 = mapSievingType.npc;
		}
		List<MapNodeBase> nodeList = GetNodeList(mapSievingType2);
		if (nodeList == null)
		{
			InitCenter(center);
			return;
		}
		TriggerFirstNode(nodeList, (MapNodeBase node) => IsAreaJumpTargetNode(node, cfg.posId, cfg.worldmapId));
	}

	private bool CanTriggerAreaJumpTarget()
	{
		if (areaBlockDic == null || !areaBlockDic.ContainsKey("areaMask"))
		{
			return true;
		}
		foreach (MapNodeBase item in areaBlockDic.get_Item("areaMask"))
		{
			if (item is MapAreaMaskNode mapAreaMaskNode && mapAreaMaskNode.areaId == isAccessAreaId && !item.isUnlock)
			{
				return false;
			}
		}
		return true;
	}

	private static bool IsAreaJumpTargetNode(MapNodeBase node, int posId, int worldMapId)
	{
		if (posId <= 0)
		{
			return node.id == worldMapId;
		}
		return node.id == posId;
	}

	private void FocusKiboJumpParam()
	{
		kiBoNode = null;
		if (kiBoId != 0)
		{
			TriggerKiboJumpNode();
		}
		else
		{
			ShowKiboJumpFailTip();
		}
	}

	private void TriggerKiboJumpNode()
	{
		foreach (MapNodeBase node in GetNodeList(mapSievingType.npc))
		{
			if (kiBoId == node.id)
			{
				node.SetShow(isShow: true);
				TriggerMapNode(node);
				CacheKiboNodeIfNeed(node);
				break;
			}
		}
	}

	private void CacheKiboNodeIfNeed(MapNodeBase node)
	{
		if (uiOptions.jumpParams.Count > 1 && int.Parse(uiOptions.jumpParams.get_Item(1)) == 1000)
		{
			kiBoNode = node;
		}
	}

	private void ShowKiboJumpFailTip()
	{
		if (uiOptions.jumpParams.Count > 1)
		{
			string kiboJumpFailMessage = GetKiboJumpFailMessage(int.Parse(uiOptions.jumpParams.get_Item(1)));
			if (!string.IsNullOrEmpty(kiboJumpFailMessage))
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(kiboJumpFailMessage);
			}
		}
	}

	private static string GetKiboJumpFailMessage(int kiboStatus)
	{
		return kiboStatus switch
		{
			1000 => TDWordsTable.GetValue("ui_novicetask_kibotask_tip03"), 
			1 => TDWordsTable.GetValue("ui_novicetask_kibotask_tip01"), 
			2 => TDWordsTable.GetValue("ui_novicetask_kibotask_tip02"), 
			_ => string.Empty, 
		};
	}

	private void FocusBirthJumpParam()
	{
		Vector3 position = TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetData(int.Parse(uiOptions.jumpParams.get_Item(1))).GetPosition();
		InitCenter(position);
	}

	private bool TryFocusHomeTraceOption()
	{
		if (!uiOptions.hasHomeTrace)
		{
			return false;
		}
		TriggerFirstNode(mapSievingType.homeTrace, (MapNodeBase node) => node.type == 98);
		return true;
	}

	private bool TryFocusMythicalPetOption()
	{
		if (!uiOptions.showMythical)
		{
			return false;
		}
		List<MapNodeBase> nodeList = GetNodeList(mapSievingType.mythicalPet);
		if (nodeList != null && nodeList.Count > 0)
		{
			TriggerMapNode(nodeList.get_Item(0));
		}
		return true;
	}

	private bool TryFocusTrackNodeOption()
	{
		if (uiOptions.trackNode == null)
		{
			return false;
		}
		EnsureTrackNodeAreaName(uiOptions.trackNode);
		isJumpFromCatalog = true;
		MapNodeBase mapNodeBase = ResolveTrackNodeOnMap(uiOptions.trackNode);
		TriggerMapNode(mapNodeBase ?? uiOptions.trackNode);
		return true;
	}

	public bool IsCurrentMapScene(int sceneId)
	{
		if (mapData != null)
		{
			return mapData.sceneId == sceneId;
		}
		return false;
	}

	public static void ShowExplorePetTrackConfirm(int petId)
	{
		PageBigMap page = Azur.Gameplay.UI.UIManager.GetPage<PageBigMap>("pageBigMap");
		if (page?.mapData != null && page.mapData.sceneId != AzurWorld.Instance.CurWorldId)
		{
			MapCollectionTraceFlow.RequestKiboTransfer(petId, page.mapData.sceneId, page);
			return;
		}
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_explore_text_04");
		pageCommonTipParams.confirmCallback = () =>
		{
			AzurWorld.MapMgr.TrackKiboOnOpenedMap(petId);
		};
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	public void FocusOpenedTrackKiboNode()
	{
		if (mapData == null || nodeDic == null)
		{
			return;
		}
		ClearNode(mapSievingType.kiboGroup);
		List<MapNodeBase> mapNodeListByType = AzurWorld.MapMgr.GetMapNodeListByType(mapData.sceneId, mapSievingType.kiboGroup, isBigMap: true);
		if (!nodeDic.ContainsKey(mapSievingType.kiboGroup))
		{
			nodeDic.set_Item(mapSievingType.kiboGroup, new List<MapNodeBase>());
		}
		nodeDic.get_Item(mapSievingType.kiboGroup).AddRange(mapNodeListByType);
		if (initAllFinished)
		{
			for (int i = 0; i < mapNodeListByType.Count; i++)
			{
				GenerateMapNode(mapNodeListByType.get_Item(i), loadIconsSync: true);
			}
			RefreshOverlapMarkIconSuppression();
		}
		if (mapNodeListByType.Count == 0)
		{
			return;
		}
		KiboTrackNodeInfo previewKiboNode = StoreManager.GetStore<MapStore>().GetPreviewKiboNode();
		MapNodeBase mapNodeBase = null;
		for (int j = 0; j < mapNodeListByType.Count; j++)
		{
			if (previewKiboNode == null || (mapNodeListByType.get_Item(j) is MapKiboNode mapKiboNode && mapKiboNode.id == previewKiboNode.id && mapKiboNode.petId == previewKiboNode.petId))
			{
				mapNodeBase = mapNodeListByType.get_Item(j);
				break;
			}
		}
		if (mapNodeBase != null)
		{
			isJumpFromCatalog = true;
			EnsureTrackNodeAreaName(mapNodeBase);
			TriggerMapNode(mapNodeBase);
		}
	}

	private MapNodeBase ResolveTrackNodeOnMap(MapNodeBase trackNode)
	{
		if (trackNode == null)
		{
			return null;
		}
		MapNodeBase mapNodeBase = FindTrackNodeInList(GetNodeList((mapSievingType)trackNode.type), trackNode);
		if (mapNodeBase != null)
		{
			return mapNodeBase;
		}
		if (trackNode.type == 90)
		{
			return FindTrackNodeInList(GetNodeList(mapSievingType.explore), trackNode);
		}
		return null;
	}

	private static MapNodeBase FindTrackNodeInList(List<MapNodeBase> nodeList, MapNodeBase trackNode)
	{
		if (nodeList == null)
		{
			return null;
		}
		for (int i = 0; i < nodeList.Count; i++)
		{
			if (nodeList.get_Item(i).id == trackNode.id && nodeList.get_Item(i).type == trackNode.type && (!(trackNode is MapKiboNode mapKiboNode) || !(nodeList.get_Item(i) is MapKiboNode mapKiboNode2) || mapKiboNode.petId == mapKiboNode2.petId))
			{
				return nodeList.get_Item(i);
			}
		}
		return null;
	}

	private static void EnsureTrackNodeAreaName(MapNodeBase trackNode)
	{
		if (trackNode.mapAreaName == null && trackNode.sceneId != 0)
		{
			trackNode.mapAreaName = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(trackNode.sceneId).city.value;
		}
	}

	private void TryFocusTracingKiboGroupNode()
	{
		if (isJumpFromCatalog)
		{
			return;
		}
		NodeTargetInfo curNodeTargetTracing = StoreManager.GetStore<MapStore>().GetCurNodeTargetTracing();
		if (curNodeTargetTracing == null || curNodeTargetTracing.id <= 0 || curNodeTargetTracing.nodeType != 42)
		{
			return;
		}
		List<MapNodeBase> nodeList = GetNodeList(mapSievingType.kiboGroup);
		if (nodeList != null && nodeList.Count > 0)
		{
			MapKiboNode mapKiboNode = nodeList.get_Item(0) as MapKiboNode;
			if (mapData != null && mapKiboNode.sceneId == mapData.sceneId)
			{
				isJumpFromCatalog = true;
				TriggerMapNode(mapKiboNode);
			}
		}
	}

	private void FinishInitTargetCenter()
	{
		m_filterFeature?.SetFilterButtonActive(active: true);
		CreateMapBG();
	}

	private bool TriggerFirstNode(mapSievingType nodeType, Func<MapNodeBase, bool> predicate)
	{
		return TriggerFirstNode(GetNodeList(nodeType), predicate);
	}

	private bool TriggerFirstNode(List<MapNodeBase> nodeList, Func<MapNodeBase, bool> predicate)
	{
		if (nodeList == null)
		{
			return false;
		}
		foreach (MapNodeBase node in nodeList)
		{
			if (predicate(node))
			{
				TriggerMapNode(node);
				return true;
			}
		}
		return false;
	}

	private List<MapNodeBase> GetNodeList(mapSievingType nodeType)
	{
		if (nodeDic == null || !nodeDic.ContainsKey(nodeType))
		{
			return new List<MapNodeBase>();
		}
		return nodeDic.get_Item(nodeType);
	}

	private void InitCenterPos()
	{
		if (mapData != null && TDWorldFilterMarkTable.TryGetSwitchLockMarkWorldPos(mapData.sceneId, out var worldPos))
		{
			FocusTargetPoint(worldPos);
		}
	}

	private void FocusTargetPoint(Vector3 pos)
	{
		FocusAreaCenter(new float[3] { pos.x, pos.y, pos.z });
	}

	private void InitMapPointModule()
	{
		_moduleMapPoint = AddModule<ModuleMapPoint, GameObject>(this, R_moduleMapPoint.gameObject);
		float scale = ((mapData.imgScale > 0.0001f) ? (1f / mapData.imgScale) : 1f);
		_moduleMapPoint.InitModule(mapData.m_areaId, m_rectSafeLd, m_rectSafeRu, scale, mapData);
	}

	private void InitEvent()
	{
		AzurWorld.areaManager.RegisterEvent(WorldAreaEventDefine.MapAreaChanged, OnEventMapAreaChanged);
		_sceneStore.DoStoreListenCallFunc("refreshPoint", OnEventRefreshTransferNode);
		_homeStore.DoStoreListenCallFunc("syncHomeContentUnlock", OnEventRefreshHomeAreaNode);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshNodeTrace, OnEventRefreshNodeTraceState);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshExploreNodeTrace, OnEventRefreshNodeTraceState);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshByTypeNodes, OnEventRefreshByTypeNodes);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshMythicalPet, OnEventRefreshMythicalPetNode);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshMythicalPetExploreTip, OnEventRefreshMythicalPetExploreTip);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnServerDayChange, OnServerDayChangeForMythicalPetExploreTip);
		BindManyKiboAreaEvents();
		m_bossFirstChestNodeFeature?.BindEvents();
		m_collectionTraceFeature?.BindEvents();
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.SetCurrentTracedTask, RefreshTaskNodeState);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskServerDataSync, RefreshTaskNodeState);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskBeginStart, RefreshTaskNodeState);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskExecuteOver, RefreshTaskNodeState);
		m_journeyTraceFeature?.BindEvents();
		m_traceEdgeOverlayFeature?.BindEvents();
		_petDuelStore.DoStoreListenCallFunc("refresh_recordInfo", RefreshPetDuelNodeState);
		_worldExploreStore?.Listen(EWorldExploreStoreEvent.ExplorationSync, OnWorldExploreStoreChanged);
		_worldExploreStore?.Listen(EWorldExploreStoreEvent.MapExploreReward, OnWorldExploreStoreChanged);
		_guideManager.DoMgrAddListenerFunc<object>("RefreshWorldMarkFilter", OnRefreshWorldMarkFilter);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnWorldLevelChange, OnWorldLevelChange);
		EventAdapter<ESystemUnlockEvent>.instance?.Listen(ESystemUnlockEvent.UpdateSystem, OnSystemUnlockUpdated);
		AzurWorld.abbysManager.RegisterEvent(EAbbysEvents.RotationUpdate, OnRotationUpdate);
	}

	private void DisposeEvent()
	{
		AzurWorld.areaManager.UnregisterEvent(WorldAreaEventDefine.MapAreaChanged, OnEventMapAreaChanged);
		_sceneStore.DoStoreUnListenCallFunc("refreshPoint", OnEventRefreshTransferNode);
		_homeStore.DoStoreUnListenCallFunc("syncHomeContentUnlock", OnEventRefreshHomeAreaNode);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshNodeTrace, OnEventRefreshNodeTraceState);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshExploreNodeTrace, OnEventRefreshNodeTraceState);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshByTypeNodes, OnEventRefreshByTypeNodes);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshMythicalPet, OnEventRefreshMythicalPetNode);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshMythicalPetExploreTip, OnEventRefreshMythicalPetExploreTip);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnServerDayChange, OnServerDayChangeForMythicalPetExploreTip);
		UnbindManyKiboAreaEvents();
		m_bossFirstChestNodeFeature?.UnbindEvents();
		m_collectionTraceFeature?.UnbindEvents();
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.SetCurrentTracedTask, RefreshTaskNodeState);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskServerDataSync, RefreshTaskNodeState);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskBeginStart, RefreshTaskNodeState);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskExecuteOver, RefreshTaskNodeState);
		m_journeyTraceFeature?.UnbindEvents();
		m_traceEdgeOverlayFeature?.UnbindEvents();
		_petDuelStore.DoStoreUnListenCallFunc("refresh_recordInfo", RefreshPetDuelNodeState);
		_worldExploreStore?.UnListen(EWorldExploreStoreEvent.ExplorationSync, OnWorldExploreStoreChanged);
		_worldExploreStore?.UnListen(EWorldExploreStoreEvent.MapExploreReward, OnWorldExploreStoreChanged);
		_guideManager.DoMgrRemoveListenerFunc<object>("RefreshWorldMarkFilter", OnRefreshWorldMarkFilter);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnWorldLevelChange, OnWorldLevelChange);
		EventAdapter<ESystemUnlockEvent>.instance?.Cancel(ESystemUnlockEvent.UpdateSystem, OnSystemUnlockUpdated);
		AzurWorld.abbysManager.UnregisterEvent(EAbbysEvents.RotationUpdate, OnRotationUpdate);
	}

	private bool IsKiboArenaTaskAccepted()
	{
		TaskStore store = StoreManager.GetStore<TaskStore>();
		if (!store.IsExecuteTask(206047))
		{
			return store.IsFinishTask(206047);
		}
		return true;
	}

	private void RefreshKiboArenaLock()
	{
		bool flag = IsKiboArenaTaskAccepted();
		bool flag2 = !AzurWorld.IntegrateMgr.SystemUnlockModule.Check(1010);
		m_LeftBtn_KiboArena.Value = flag && _mapStatus != EMapStatus.KiboArena;
		m_goKiboArenaLock.Value = flag & flag2;
	}

	private void OnSystemUnlockUpdated(ESystemUnlockEvent id, VarList args)
	{
		if (args == null)
		{
			return;
		}
		int num = args.GetInt(0);
		switch (num)
		{
		case 1010:
			RefreshKiboArenaLock();
			return;
		case 311:
			if (mapData != null && moduleMapLv != null)
			{
				moduleMapLv.RefreshByMapId(mapData.sceneId);
				return;
			}
			break;
		}
		if (num == 511)
		{
			RefreshKiboBell();
		}
	}

	private void OnWorldExploreStoreChanged(EWorldExploreStoreEvent eventId, VarList args)
	{
		InitMapExplore();
		if (eventId != EWorldExploreStoreEvent.MapExploreReward)
		{
			moduleMapExplorationInfo?.RefreshPageData();
			RefreshAreaBlockExplorationDisplay();
		}
	}

	private void RefreshAreaBlockExplorationDisplay()
	{
		if (areaBlockDic == null || !areaBlockDic.TryGetValue("areaBlock", out var value))
		{
			return;
		}
		foreach (MapNodeBase item in value)
		{
			if (item is MapAreaBlockNode mapAreaBlockNode)
			{
				mapAreaBlockNode.RefreshExplorationDisplay(m_IsMapExploreShown);
			}
		}
	}

	private void OnEventRefreshNodeTraceState(EMapStoreEvent id, VarList args)
	{
		RefreshNodeTraceState();
	}

	private void OnEventRefreshByTypeNodes(EMapStoreEvent id, VarList args)
	{
		_pendingRefreshByTypeNodes = true;
	}

	private void FlushPendingRefreshByTypeNodes()
	{
		if (_pendingRefreshByTypeNodes && mapData != null)
		{
			_pendingRefreshByTypeNodes = false;
			SyncAffixBossRelatedBigMapNodes();
			RefreshAllNodeState();
			RefreshAllNodePos();
			RefreshNodeTraceState();
			RefreshOverlapMarkIconSuppression();
		}
	}

	private void SyncAffixBossRelatedBigMapNodes()
	{
		SyncDynamicBigMapNodesByMarkType(mapSievingType.eliteBoss);
		SyncDynamicBigMapNodesByMarkType(mapSievingType.rebornDoor);
		SyncDynamicBigMapNodesByMarkType(mapSievingType.kiboEgg);
	}

	private void SyncDynamicBigMapNodesByMarkType(mapSievingType markType)
	{
		if (mapData == null || nodeDic == null || !nodeDic.TryGetValue(mapSievingType.npc, out var value))
		{
			return;
		}
		List<MapNodeBase> mapNodeListByMarkType = AzurWorld.MapMgr.GetMapNodeListByMarkType(mapData.sceneId, markType, isBigMap: true);
		Dictionary<int, MapNodeBase> dictionary = new Dictionary<int, MapNodeBase>();
		if (mapNodeListByMarkType != null)
		{
			for (int i = 0; i < mapNodeListByMarkType.Count; i++)
			{
				MapNodeBase mapNodeBase = mapNodeListByMarkType.get_Item(i);
				int key = MapNodeBase.CalculatingMapNodeId(mapNodeBase.id, mapNodeBase.type);
				if (dictionary.ContainsKey(key))
				{
					ClassManager.Free(mapNodeBase);
				}
				else
				{
					dictionary.Add(key, mapNodeBase);
				}
			}
		}
		for (int num = value.Count - 1; num >= 0; num--)
		{
			MapNodeBase mapNodeBase2 = value.get_Item(num);
			if (mapNodeBase2.type == (int)markType)
			{
				int key2 = MapNodeBase.CalculatingMapNodeId(mapNodeBase2.id, mapNodeBase2.type);
				if (dictionary.TryGetValue(key2, out var value2))
				{
					mapNodeBase2.ApplyQueryData(value2);
					ClassManager.Free(value2);
					dictionary.Remove(key2);
				}
				else
				{
					m_nodeLayerFeature?.RemoveMovedNode(mapNodeBase2);
					if (mapNodeBase2.trans != null)
					{
						m_transToDisplayOrder.Remove(mapNodeBase2.trans);
					}
					mapNodeBase2.OnDestroy();
					ClassManager.Free(mapNodeBase2);
					value.RemoveAt(num);
				}
			}
		}
		if (dictionary.Count == 0)
		{
			return;
		}
		foreach (MapNodeBase value3 in dictionary.Values)
		{
			value.Add(value3);
			if (initAllFinished)
			{
				if (IsNodeInViewport(value3))
				{
					GenerateMapNode(value3, loadIconsSync: true);
				}
				else
				{
					AddDeferredMapNode(value3);
				}
			}
		}
	}

	private void SyncRebornDoorBigMapNodes()
	{
		SyncDynamicBigMapNodesByMarkType(mapSievingType.rebornDoor);
	}

	private void SyncMythicalPetBigMapNodesFromStore()
	{
		if (mapData == null || nodeDic == null)
		{
			return;
		}
		ClearNode(mapSievingType.mythicalPet);
		List<MapNodeBase> mapNodeListByType = AzurWorld.MapMgr.GetMapNodeListByType(mapData.sceneId, mapSievingType.mythicalPet, isBigMap: true);
		if (!nodeDic.ContainsKey(mapSievingType.mythicalPet))
		{
			nodeDic.set_Item(mapSievingType.mythicalPet, new List<MapNodeBase>());
		}
		nodeDic.get_Item(mapSievingType.mythicalPet).AddRange(mapNodeListByType);
		if (!initAllFinished)
		{
			return;
		}
		foreach (MapNodeBase item in mapNodeListByType)
		{
			GenerateMapNodeWithoutIcons(item);
		}
		RefreshAllNodePos(refreshNodeState: false);
		RefreshOverlapMarkIconSuppression();
	}

	private void OnEventRefreshMythicalPetNode(EMapStoreEvent id, VarList args)
	{
		SyncMythicalPetBigMapNodesFromStore();
	}

	private void OnEventRefreshMythicalPetExploreTip(EMapStoreEvent id, VarList args)
	{
		TryShowMythicalPetExploreTip();
	}

	private void OnServerDayChangeForMythicalPetExploreTip(EWorldEvent id, VarList args)
	{
		TryShowMythicalPetExploreTip();
	}

	private void OnWorldLevelChange(EWorldEvent eventId, VarList args)
	{
		foreach (KeyValuePair<mapSievingType, List<MapNodeBase>> item in nodeDic)
		{
			foreach (MapNodeBase item2 in item.Value)
			{
				if (item2 is MapNode mapNode && !(mapNode.trans == null))
				{
					mapNode.RefreshView();
				}
			}
		}
		if (mapData != null && moduleMapLv != null)
		{
			moduleMapLv.RefreshByMapId(mapData.sceneId);
		}
	}

	private void OnEventMapAreaChanged(WorldAreaEventDefine id, VarList args)
	{
		int num = args.GetInt(0);
		InitMap(num);
		OptimizeNodeLoadingByViewport();
	}

	private void OnEventRefreshTransferNode()
	{
		RefreshAllNodeLockState(mapSievingType.transfer);
		RefreshAllNodeLockState(mapSievingType.subTransfer);
	}

	private void OnEventRefreshHomeAreaNode()
	{
		RefreshAllNodeLockState(mapSievingType.homeArea);
	}

	private void RefreshTaskNodeState(ETaskEvent type, VarList deleteList)
	{
		RefreshKiboArenaLock();
		List<MapNodeBase> nodeList = GetNodeList(mapSievingType.task);
		if (nodeList != null)
		{
			foreach (MapNodeBase item in nodeList)
			{
				if (!(item.trans == null))
				{
					item.RefreshState(mapData);
					item.RefreshNodeTraceState();
				}
			}
		}
		m_traceEdgeOverlayFeature?.Rebuild();
	}

	private void RefreshPetDuelNodeState()
	{
		List<MapNodeBase> nodeList = GetNodeList(mapSievingType.npc);
		if (nodeList != null)
		{
			foreach (MapNodeBase item in nodeList)
			{
				if (!(item.trans == null))
				{
					item.RefreshState(mapData);
				}
			}
		}
		RefreshOverlapMarkIconSuppression();
	}

	private void InitBigMapOpenState()
	{
		m_toggleIsWidthSceneBtns.Value = ResolutionUtility.CheckSuperWidthScreen() || AppConfigManager.IsMobilePlatformForUI;
		fromWorldArea = false;
		toWorldArea = false;
		m_playerNodeFeature?.InitData();
	}

	private void InitOpenAnimationState()
	{
		if (uiOptions != null && string.IsNullOrEmpty(uiOptions.ani))
		{
			m_lAnimation.SampleAnimation("anim_bigmap_in");
			return;
		}
		m_lAnimation.SampleAnimation("anim_bigmap_open");
		fromWorldArea = true;
	}

	private void RegisterMapInputs()
	{
		RegisterTouch();
		RegisterGamepad();
		mapScale = 0f;
		RegisterBigMapMouseScroll();
		RegisterBigMapShortcutInput();
	}

	private void ApplyJumpOptionsIfNeed()
	{
		if (uiOptions?.jumpParams == null || uiOptions.jumpParams.Count == 0 || !int.TryParse(uiOptions.jumpParams.get_Item(0), out var result))
		{
			return;
		}
		JumpMapType jumpMapType = (JumpMapType)result;
		if (jumpMapType == JumpMapType.Abbys || uiOptions.jumpParams.Count > 1)
		{
			switch (jumpMapType)
			{
			case JumpMapType.Area:
				ApplyAreaJumpOption();
				break;
			case JumpMapType.Kibo:
				ApplyKiboJumpOption();
				break;
			default:
				_ = 3;
				break;
			}
		}
	}

	private void ApplyAreaJumpOption()
	{
		TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(int.Parse(uiOptions.jumpParams.get_Item(1)));
		int worldId = data.worldId;
		int worldmapId = data.worldmapId;
		int num = AzurWorld.WorldMapMgr.GetItemAreaId(worldId, worldmapId);
		if (num <= 0)
		{
			num = TDWorldAreaTable.GetAllAreaNoMainArea(worldId).get_Item(0);
		}
		uiOptions.areaId = num;
		isAccess = true;
		isAccessAreaId = num;
	}

	private void ApplyKiboJumpOption()
	{
		tempWorldLstId = new HashSet<int>();
		ShowKiBo(0, uiOptions);
	}

	private void InitSelectedMapData()
	{
		m_data = new MapData();
		m_data.birthPoint = uiOptions?.birthPoint;
		m_data.exitName = uiOptions?.exitName;
		m_data.openMode = uiOptions?.openModule;
		m_data.param = uiOptions?.unlockParam;
	}

	private void InitRuntimeStores()
	{
		m_abbysStore = StoreManager.GetStore<AbbysStore>();
		MapStore store = StoreManager.GetStore<MapStore>();
		if (uiOptions?.trackNode is MapKiboNode { type: 42 } mapKiboNode)
		{
			store.SetPreviewKiboNode(mapKiboNode);
		}
		else
		{
			store.ClearPreviewKiboNode();
		}
	}

	private int ResolveOpenAreaId()
	{
		if (uiOptions != null && uiOptions.areaId != 0)
		{
			return uiOptions.areaId;
		}
		int mapAreaId = AzurWorld.areaManager.GetMapAreaId();
		if (mapAreaId > 0)
		{
			return mapAreaId;
		}
		if (RebornDoorBigMapOverride.TryGetOpenAreaId(out var result))
		{
			return result;
		}
		return mapAreaId;
	}

	private void ShowKiBo(int worldId, PageBigMapOptions options)
	{
		int mapSceneId = AzurWorld.areaManager.GetMapSceneId();
		int num = ((worldId != 0) ? worldId : mapSceneId);
		int num2 = int.Parse(options.jumpParams.get_Item(1));
		List<MapNodeBase> mapNodeListByType = AzurWorld.MapMgr.GetMapNodeListByType(num, mapSievingType.kiboduelGroup, isBigMap: true);
		float num3 = float.MaxValue;
		Vector3 vector = Vector3.zero;
		EntityHandle playerMainControl = AzurWorld.playerMgr.myPlayerData.GetPlayerMainControl(isMainHero: true);
		if (playerMainControl != null && playerMainControl.entity != null && playerMainControl.entity.transform != null)
		{
			vector = playerMainControl.entity.transform.position;
		}
		foreach (MapNodeBase item in mapNodeListByType)
		{
			if (!(item is MapKiboDuelGroupNode mapKiboDuelGroupNode) || !IsKiboUnLockArea(mapKiboDuelGroupNode.id, mapKiboDuelGroupNode.sceneId, num))
			{
				continue;
			}
			bool isNotCondition = mapKiboDuelGroupNode.GetIsNotCondition();
			if ((num2 == 1) & isNotCondition)
			{
				kiBoId = mapKiboDuelGroupNode.id;
				break;
			}
			if ((num2 == 2) & isNotCondition)
			{
				kiBoId = mapKiboDuelGroupNode.id;
				break;
			}
			if (num2 == 1000)
			{
				if (vector == Vector3.zero)
				{
					kiBoId = mapKiboDuelGroupNode.id;
					break;
				}
				float num4 = Vector3.Distance(vector, mapKiboDuelGroupNode.configPos);
				if (num4 < num3)
				{
					num3 = num4;
					kiBoId = mapKiboDuelGroupNode.id;
				}
			}
		}
		if (kiBoId == 0)
		{
			tempWorldLstId.Add(num);
			int sceneIdByType = TDWorldFilterMark.GetSceneIdByType(tempWorldLstId, mapSievingType.kiboduelGroup);
			if (sceneIdByType != 0)
			{
				ShowKiBo(sceneIdByType, options);
			}
		}
		else
		{
			List<int> allArea = TDWorldAreaTable.GetAllArea(num);
			if (allArea != null && allArea.Count > 0)
			{
				uint num5 = (uint)allArea.get_Item(0);
				options.areaId = (int)num5;
			}
		}
	}

	public bool Check(UIOptions options)
	{
		if (ModuleMiniMapUnlock.IsPrologueLikeScene())
		{
			return false;
		}
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.checkAndTip(30))
		{
			return false;
		}
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.checkAndTip(31))
		{
			return false;
		}
		int num = 0;
		if (options != null && options is PageBigMapOptions pageBigMapOptions)
		{
			num = pageBigMapOptions.areaId;
		}
		if (num == 0)
		{
			num = AzurWorld.areaManager.GetAreaId();
		}
		bool flag = RebornDoorBigMapOverride.TryGetOpenAreaId(out var num2);
		if ((num <= 0) & flag)
		{
			num = num2;
		}
		if (num <= 0)
		{
			string value = TDWordsTable.GetValue("notice_pageBigMap_01");
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
			return false;
		}
		if (AzurWorld.DungeonMgr.CheckIsDungeonScene() && !flag)
		{
			string value2 = TDWordsTable.GetValue("notice_pageBigMap_01");
			AzurWorld.FlymsgManager.ShowNormalMsg(value2);
			return false;
		}
		return true;
	}

	private bool IsKiboUnLockArea(int cityId, int worldId, int sceneId)
	{
		bool result = true;
		List<MapNodeBase> mapAreaMask = AzurWorld.MapMgr.GetMapAreaMask(sceneId);
		int num = AzurWorld.WorldMapMgr.GetItemAreaId(worldId, cityId);
		if (num <= 0)
		{
			num = TDWorldAreaTable.GetAllAreaNoMainArea(worldId).get_Item(0);
		}
		foreach (MapNodeBase item in mapAreaMask)
		{
			if (item is MapAreaMaskNode mapAreaMaskNode && mapAreaMaskNode.areaId == num && !item.isUnlock)
			{
				result = false;
			}
		}
		for (int i = 0; i < mapAreaMask.Count; i++)
		{
			ClassManager.Free(mapAreaMask.get_Item(i));
		}
		return result;
	}

	private void InitSharedChooseNode()
	{
		sharedChooseGo = PrefabManager.Instance.Instantiate(sharedChoosePrefabPath, m_entityNode.transform);
		sharedChooseGo.SetActive(value: false);
		sharedChooseTrans = sharedChooseGo.GetComponent<RectTransform>();
		currentChooseNode = null;
	}

	private void ShowChooseOnNode(MapNodeBase mapNode)
	{
		if (!(sharedChooseGo == null) && mapNode != null)
		{
			currentChooseNode = mapNode;
			mapNode.SetChoose(sharedChooseTrans);
		}
	}

	private void HideChooseNode()
	{
		if (!(sharedChooseGo == null))
		{
			sharedChooseGo.SetActive(value: false);
			sharedChooseTrans.SetParent(m_entityNode.transform);
			currentChooseNode = null;
		}
	}

	internal void ClearStaticNodeChoose()
	{
		if (m_data.nodeType != mapSievingType.none)
		{
			HideChooseNode();
			m_data.nodeType = mapSievingType.none;
		}
	}

	private void ResetMapBuilderIfAreaChanged()
	{
		if (mapBuilder != null && mapBuilder.GetData().m_areaId != mapData.m_areaId)
		{
			mapBuilder.RemovePaint();
			mapBuilder = null;
		}
	}

	private void GenerateMapPaintAndOverlays()
	{
		mapData.isBigMap = true;
		if (mapBuilder == null)
		{
			mapBuilder = AzurWorld.MapMgr.CreateMapBuilder(mapData);
		}
		mapBuilder.Paint(m_imgMap);
		if (m_airWallNode == null)
		{
			m_airWallNode = new MapAirWallNode();
		}
		m_airWallNode.Generate((m_mapMaskNode != null) ? m_mapMaskNode : m_imgMap, mapData);
	}

	private void ConfigureMapBuilderTarget()
	{
		TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(mapData.m_areaId);
		if (data != null && mapData.isStream && TDWorldAreaTable.GetIsCut(data) && m_mapShowRect != null)
		{
			mapBuilder.SetTargetTrans(m_mapShowRect);
		}
	}

	private void InitMapViewByMapType(int areaId)
	{
		if (false)
		{
			SetRandomDungeonMapInit();
		}
		else
		{
			SetMapInit(areaId);
		}
	}

	private void RequestAbyssGlobalView()
	{
		m_abbysStore.ReqAbyssGlobalView(OnEvent_OpenAbbysMapInfo);
	}

	private void OnRotationUpdate(EAbbysEvents id, VarList args)
	{
		RequestAbyssGlobalView();
	}

	private void OnEvent_OpenAbbysMapInfo(int errorCode, object msgData)
	{
		if (errorCode <= 0 && msgData != null)
		{
			RefreshAbyssTopRightEntry();
		}
	}

	private void RefreshAbyssTopRightEntry()
	{
		AbyssModeType abyssEntranceProgressMode = m_abbysStore.GetAbyssEntranceProgressMode(preferRotationMode: true);
		m_txtAbbysLevelNum.Value = m_abbysStore.GetAbyssModeProgressText(abyssEntranceProgressMode);
		m_abbysTopRightIcon.LoadSprite(m_abbysStore.GetAbyssEntryIconPath(abyssEntranceProgressMode));
	}

	private void SetMapInit(int areaId)
	{
		if (TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(mapData.m_areaId) != null)
		{
			mapScale = TDGameExtend.floatVal(TDGameTable.GetData("MAP_ENTER_SCALE"));
			mapData.CheckResolutionRatio();
			SetMapScale(mapScale);
		}
		TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(areaId);
		m_txtTitle.Value = data.name.value;
		bool flag = _sceneStore.DoFunc<int, bool>("getPointIsUnlock", 10053);
		m_activeAbbysLevelNum.Value = (StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(1700) && TDAreaTable.GetAreaTableBySceneId(mapData.sceneId) != default(TDArea)) & flag;
		RefreshAbyssTopRightEntry();
		if (!(data != null))
		{
			return;
		}
		int sceneId = data.sceneId;
		_ = data.id;
		foreach (KeyValuePair<int, TDArea> item in TDBaseTable<TDAreaTable, TDArea, int>.GetInstance())
		{
			TDArea value = item.Value;
			if (value.sceneId == sceneId)
			{
				m_txtTitle.Value = value.areaName.value;
				return;
			}
		}
		m_txtTitle.Value = data.name.value;
	}

	private void SetRandomDungeonMapInit()
	{
		TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(AzurWorld.DungeonMgr.DungeonID);
		if (data != null)
		{
			m_txtTitle.Value = data.name.value;
		}
		m_moduleRandomDungeonMap.Value?.InitModule(AzurWorld.Instance.CurWorldId);
		if (m_imgMap != null)
		{
			m_imgMap.sizeDelta = mapData.imgSize;
		}
	}

	private void SetInitPosition()
	{
		if (m_data.birthPoint.HasValue && m_data.birthPoint != 0)
		{
			TDWorldBorthpos data = TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetData(m_data.birthPoint.Value);
			if (data != null)
			{
				List<float> borthPoint = data.borthPoint;
				Vector3 mapPosition = mapData.WorldToLocal(new Vector3(borthPoint.get_Item(0), borthPoint.get_Item(1), borthPoint.get_Item(2)));
				SetMapPosition(mapPosition);
			}
		}
	}

	private void InitMapData(int areaId)
	{
		if (areaId <= 0)
		{
			mapData = null;
			return;
		}
		TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(areaId);
		int num = areaId;
		if (data != null && string.IsNullOrEmpty(data.areaMap))
		{
			List<int> allAreaNoMainArea = TDWorldAreaTable.GetAllAreaNoMainArea(data.sceneId);
			if (allAreaNoMainArea != null && allAreaNoMainArea.Count > 0)
			{
				allAreaNoMainArea.Sort();
				num = allAreaNoMainArea.get_Item(0);
			}
		}
		mapData = AzurWorld.MapMgr.CreateMapData(num);
		mapData.isStream = true;
		mapData.isBigMap = true;
		m_playerNodeFeature?.SetMapDirection(new Vector3(0f, 0f, 0f - mapData.mapDirection));
		if (m_mapShowRect != null)
		{
			Rect rect = m_mapShowRect.rect;
			mapData.SetShowSize(rect.width / 2f, rect.height / 2f);
		}
		if (m_imgMap != null)
		{
			m_imgMap.sizeDelta = mapData.imgSize;
			m_imgMap.SetScale(mapData.imgScale, mapData.imgScale, mapData.imgScale);
			m_imgMap.anchoredPosition = Vector2.zero;
		}
	}

	private void InitMethod()
	{
		m_onClickAdd.Add = () =>
		{
			m_sliderScale.value = math.clamp(mapData.sliderValue + 0.01f, 0f, 1f);
		};
		m_onClickDecrease.Add = () =>
		{
			m_sliderScale.value = math.clamp(mapData.sliderValue - 0.01f, 0f, 1f);
		};
		BindExploreActions();
		m_onClickUpFloor.Add = () =>
		{
			toWorldArea = true;
			m_aniPage.Play("anim_bigmap_out");
			NewOrResetTimer("toWorldAreaMap", (float go) =>
			{
				LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
				luaTable.Set("ani", "anim_AreaMap_FromBig");
				L_UI.DoAction("open", "pageWorldAreaMap", luaTable);
			}, 0.26f);
		};
		bind.GetComponent<LSlider>("slider_scale").onValueChanged.AddListener((float value) =>
		{
			mapScale = value;
			SetMapScale(mapScale);
		});
		BindFilterActions();
		BindKiboArenaFilterActions();
		m_onClickMapCollection.Add = () =>
		{
			PageMapCollectionOptions pageMapCollectionOptions = ClassManager.Get<PageMapCollectionOptions>();
			pageMapCollectionOptions.sceneId = mapData.sceneId;
			pageMapCollectionOptions.parentCs = this;
			Azur.Gameplay.UI.UIManager.Open("pageMapCollection", pageMapCollectionOptions);
		};
		m_onClickKiboArena.Add = () =>
		{
			mapStatus = EMapStatus.KiboArena;
		};
		m_imgKiboArenaLockBg.Add = AzurWorld.KiboArenaSystemMgr.OnClick_kiboLock;
		BindNodeDetailActions();
		m_onClickWorldBuff.Add = () =>
		{
			L_UI.DoAction("open", "pageWorldBuff");
		};
		m_onClickWorldBuffSw.Add = () =>
		{
			L_UI.DoAction("open", "pageWorldBuff");
		};
		m_playerNodeFeature?.BindActions();
		m_btnClickOpenAbbys.Add = () =>
		{
			if (mapData.sceneId == 100)
			{
				JumpMapAbbysInfo();
			}
			else
			{
				List<string> jumpParams = new List<string> { "4" };
				PageBigMapOptions pageBigMapOptions = ClassManager.Get<PageBigMapOptions>();
				pageBigMapOptions.areaId = 100000;
				pageBigMapOptions.jumpParams = jumpParams;
				Azur.Gameplay.UI.UIManager.Open("pageMapCutin", pageBigMapOptions);
			}
		};
		m_btnPointEnterOpenAbbys.Add = () =>
		{
			AudioManager.Play("Play_SFX_System_UI_General_Item_Glance_L1");
		};
		BindKiboBellActions();
	}

	private void JumpMapAbbysInfo()
	{
		List<MapNodeBase> list = nodeDic.get_Item(mapSievingType.abbys);
		if (mapData.sceneId == 100)
		{
			AzurWorld.MapMgr.mapStore.m_mapAbbysNode = list.get_Item(0) as MapAbbysNode;
		}
		if (AzurWorld.MapMgr.mapStore.m_mapAbbysNode != null)
		{
			EnsureMapNodeGenerated(AzurWorld.MapMgr.mapStore.m_mapAbbysNode);
			bool needCheckMask = AzurWorld.MapMgr.CheckIsNoMaskNode(mapSievingType.abbys);
			CheckSurroundingNodes(AzurWorld.MapMgr.mapStore.m_mapAbbysNode, needCheckMask);
		}
	}

	private void JumpMapKiboArenaInfo()
	{
		int duelId = -1;
		if (uiOptions.jumpParams.Count > 1)
		{
			duelId = int.Parse(uiOptions.jumpParams.get_Item(1));
		}
		OnClickKiboArenaButton(duelId);
	}

	private void RegisterModule()
	{
		toggleModule.AddToggleModuleDef("moduleMapPointPanel", "UI/Pages/Map/BigMap/moduleMapPointPanel");
		RegisterMapInteractiveModule();
	}

	public void SetOpenOptions()
	{
		uiOptions = new PageBigMapOptions();
		if (options is PageBigMapOptions)
		{
			uiOptions = options as PageBigMapOptions;
		}
		else if (options is LuaUIOptions luaUIOptions && options is LuaUIOptions luaUIOptions2)
		{
			if (luaUIOptions.table.ContainsKey("areaId"))
			{
				uiOptions.areaId = luaUIOptions2.Get<int>("areaId");
			}
			if (luaUIOptions.table.ContainsKey("areaPos"))
			{
				List<float> list = luaUIOptions2.Get<List<float>>("areaPos");
				uiOptions.areaPos = new Vector3(list.get_Item(0), list.get_Item(1), list.get_Item(2));
			}
			if (luaUIOptions.table.ContainsKey("openCallback"))
			{
				uiOptions.openCallback = luaUIOptions2.Get<Action>("openCallback");
			}
			if (luaUIOptions.table.ContainsKey("exitName"))
			{
				uiOptions.exitName = luaUIOptions2.Get<string>("exitName");
			}
			if (luaUIOptions.table.ContainsKey("ani"))
			{
				uiOptions.ani = luaUIOptions2.Get<string>("ani");
			}
			if (luaUIOptions.table.ContainsKey("taskId"))
			{
				uiOptions.taskId = luaUIOptions2.Get<int>("taskId");
			}
			if (luaUIOptions.table.ContainsKey("openMode"))
			{
				uiOptions.openModule = luaUIOptions2.Get<WorldConst.EPagBigMapOpenMode>("openMode");
			}
			if (luaUIOptions.table.ContainsKey("hasHomeTrace"))
			{
				uiOptions.hasHomeTrace = luaUIOptions2.Get<bool>("hasHomeTrace");
			}
			if (luaUIOptions.table.ContainsKey("showMythical"))
			{
				uiOptions.showMythical = luaUIOptions2.Get<bool>("showMythical");
			}
			if (luaUIOptions.table.ContainsKey("unLockParam"))
			{
				uiOptions.unlockParam = luaUIOptions2.Get<string>("unLockParam");
			}
			if (luaUIOptions.table.ContainsKey("specialParams"))
			{
				uiOptions.specialParams = luaUIOptions2.Get<PageBigMapOptions.SpecialParams>("specialParams");
			}
			if (luaUIOptions.table.ContainsKey("openMode"))
			{
				uiOptions.openModule = luaUIOptions2.Get<WorldConst.EPagBigMapOpenMode>("openMode");
			}
			if (luaUIOptions.table.ContainsKey("jumpParams"))
			{
				uiOptions.jumpParams = luaUIOptions2.Get<List<string>>("jumpParams");
			}
			if (luaUIOptions.table.ContainsKey("trackNode"))
			{
				LuaTable luaTable = luaUIOptions2.Get<LuaTable>("trackNode");
				switch (luaTable.Get<int>("type"))
				{
				case 42:
				{
					MapKiboNode mapKiboNode = AzurWorld.MapMgr.CreateMapNode(mapSievingType.kiboGroup) as MapKiboNode;
					mapKiboNode.InitDataFromLuaTable(luaTable);
					uiOptions.trackNode = mapKiboNode;
					break;
				}
				case 11:
				case 26:
					foreach (MapNodeBase item in AzurWorld.MapMgr.GetAllNpcNode(luaTable.Get<int>("sceneId")))
					{
						if (item.id == luaTable.Get<int>("id"))
						{
							uiOptions.trackNode = item;
						}
					}
					break;
				}
			}
		}
		areaId = uiOptions.areaId;
	}

	public void SetMapScale(float value, bool areaBlocksOnly = false)
	{
		if (mapData != null && mapBuilder != null && !(m_imgMap == null))
		{
			value = math.clamp(value, 0f, 1f);
			float percent = mapData.GetPercent();
			mapData.SetSlider(value);
			mapBuilder.OnSlider(mapData.imgScale);
			m_sliderScale.SetValueWithoutNotify(value);
			float x = m_imgMap.localScale.x;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(m_imgMap, mapData.showSize, CameraManager.uiCamera, out var localPoint);
			Vector2 vector = localPoint * (x - mapData.imgScale);
			m_imgMap.SetScale(mapData.imgScale, mapData.imgScale, mapData.imgScale);
			SetMapPosition(vector);
			bool refreshNodeState = areaBlocksOnly || HasZoomShowBandChanged(percent, mapData.GetPercent());
			RefreshAllNodePos(refreshNodeState, areaBlocksOnly);
			if (_moduleMapPoint != null)
			{
				_moduleMapPoint.SetScale(mapData);
			}
			m_airWallNode?.RefreshState(mapData);
		}
	}

	public void OnEsc()
	{
		if (IsFilterModuleOn())
		{
			HideFilterModule();
		}
		else if (!HandleGamepadBack())
		{
			if (IsKiboArenaFilterModuleOn())
			{
				HideKiboArenaFilterModule();
			}
			else
			{
				Azur.Gameplay.UI.UIManager.Close(name);
			}
		}
	}

	public void OnClickKiboArenaButton(int duelId)
	{
		mapStatus = EMapStatus.KiboArena;
		OpenKiboArenaFilterModuleByDuelId(duelId, switchArea: true);
	}

	private void BindFilterActions()
	{
		m_filterFeature?.BindActions();
	}

	private bool IsFilterModuleOn()
	{
		if (m_filterFeature != null)
		{
			return m_filterFeature.IsFilterModuleOn();
		}
		return false;
	}

	private void HideFilterModule()
	{
		m_filterFeature?.HideFilterModule();
	}

	public void RefreshMarksByFilter(Dictionary<float, bool> filters)
	{
		m_filterFeature?.RefreshMarksByFilter(filters);
	}

	private void OnRefreshWorldMarkFilter(object data)
	{
		m_filterFeature?.OnRefreshWorldMarkFilter(data);
	}

	private void RegisterKiboArenaAreaLevelRedDot()
	{
		AzurWorld.RedDotMgr?.BindRedDotRenderer("KiboDuelAreaLevelReward_KiboArena", new RedDotRenderConfig(m_reddotKiboArena, new Vector2(-28f, -28f)));
	}

	private void UnRegisterKiboArenaAreaLevelRedDot()
	{
		AzurWorld.RedDotMgr?.UnBindRedDotRenderer("KiboDuelAreaLevelReward_KiboArena");
	}

	private void BindKiboArenaFilterActions()
	{
		m_kiboArenaFilterFeature?.BindActions();
	}

	private bool IsKiboArenaFilterModuleOn()
	{
		if (m_kiboArenaFilterFeature != null)
		{
			return m_kiboArenaFilterFeature.IsKiboArenaFilterModuleOn();
		}
		return false;
	}

	private void HideKiboArenaFilterModule()
	{
		m_kiboArenaFilterFeature?.HideKiboArenaFilterModule();
		mapStatus = EMapStatus.All;
		if (m_IsDetailPanelShown)
		{
			OnClick_CloseNodeDetail();
		}
	}

	public void RefreshKiboArenaMarksByFilter()
	{
		m_kiboArenaFilterFeature?.RefreshKiboArenaMarksByFilter();
		mapStatus = EMapStatus.KiboArena;
	}

	public void RefresKiboArenaMarksItem()
	{
		m_kiboArenaFilterFeature?.RefresKiboArenaMarksItem();
	}

	public void TriggerKiboDuelNodeClick(int id, int duelId, bool isclick)
	{
		m_kiboArenaFilterFeature?.TriggerKiboDuelNodeClick(id, duelId, isclick);
	}

	public void OpenKiboArenaFilterModuleByDuelId(int duelId, bool switchArea = false)
	{
		m_kiboArenaFilterFeature?.OpenKiboArenaFilterModuleByDuelId(duelId, switchArea);
	}

	public void PlayCutAnimation(bool isIn)
	{
		string animation = (isIn ? "anim_bigmap_in" : "anim_bigmap_out");
		m_aniPage.Play(animation);
	}

	private Vector3? InitMode()
	{
		return m_areaUnlockFeature?.InitMode();
	}

	private void SetMapPosition(Vector3 pos)
	{
		if (!bMovingAnim && mapData != null && !(m_imgMap == null))
		{
			Vector2 anchoredPosition = m_imgMap.anchoredPosition;
			anchoredPosition.x += pos.x;
			anchoredPosition.y += pos.y;
			anchoredPosition = mapData.ClampImgPos(anchoredPosition);
			m_imgMap.anchoredPosition = anchoredPosition;
		}
	}

	private void RefreshAllNodePos(bool refreshNodeState = true, bool areaBlocksOnly = false)
	{
		if (mapData == null)
		{
			return;
		}
		if (!areaBlocksOnly && nodeDic != null)
		{
			foreach (KeyValuePair<mapSievingType, List<MapNodeBase>> item in nodeDic)
			{
				foreach (MapNodeBase item2 in item.Value)
				{
					if (!(item2.trans == null))
					{
						item2.RefreshPosByMapData(mapData);
						if (refreshNodeState)
						{
							item2.RefreshState(mapData);
						}
					}
				}
			}
		}
		if (areaBlockDic != null)
		{
			foreach (KeyValuePair<string, List<MapNodeBase>> item3 in areaBlockDic)
			{
				foreach (MapNodeBase item4 in item3.Value)
				{
					item4.RefreshPosByMapData(mapData);
					if (refreshNodeState)
					{
						item4.RefreshState(mapData);
					}
				}
			}
		}
		m_playerNodeFeature?.RefreshPlayerNodePos();
		if (!areaBlocksOnly && refreshNodeState)
		{
			RefreshOverlapMarkIconSuppression();
		}
	}

	private bool HasZoomShowBandChanged(float lastPercent, float percent)
	{
		EnsureZoomShowBands();
		for (int i = 0; i < m_zoomShowMins.Count; i++)
		{
			float num = m_zoomShowMins.get_Item(i);
			if (lastPercent >= num != percent >= num)
			{
				return true;
			}
		}
		for (int j = 0; j < m_zoomShowMaxs.Count; j++)
		{
			float num2 = m_zoomShowMaxs.get_Item(j);
			if (lastPercent <= num2 != percent <= num2)
			{
				return true;
			}
		}
		return false;
	}

	private void EnsureZoomShowBands()
	{
		if (m_zoomShowBandsReady)
		{
			return;
		}
		m_zoomShowBandsReady = true;
		m_zoomShowMins.Clear();
		m_zoomShowMaxs.Clear();
		foreach (KeyValuePair<int, TDWorldFilter> item in TDBaseTable<TDWorldFilterTable, TDWorldFilter, int>.GetInstance())
		{
			IReadOnlyList<int> resizingShowList = item.Value.ResizingShowList;
			if (resizingShowList != null && resizingShowList.Count >= 2)
			{
				m_zoomShowMins.Add((float)resizingShowList.get_Item(0) / 100f);
				m_zoomShowMaxs.Add((float)resizingShowList.get_Item(1) / 100f);
			}
		}
		m_zoomShowMaxs.Add(0.33f);
		m_zoomShowMaxs.Add(1f);
	}

	private void RefreshOverlapMarkIconSuppression()
	{
		if (mapData != null && nodeDic != null)
		{
			MapOverlapMarkIconUtil.ApplyAndRefreshVisuals(nodeDic, mapData);
		}
	}

	private void CacheViewportWorldBounds()
	{
		if (m_imgMap == null || mapData == null)
		{
			m_viewportWorldMin = Vector2.zero;
			m_viewportWorldMax = Vector2.zero;
			return;
		}
		float num = (float)Screen.width / mapData.imgScale;
		float num2 = (float)Screen.height / mapData.imgScale;
		Vector2 vector = -m_imgMap.anchoredPosition / mapData.imgScale;
		float num3 = num * 0.5f;
		float num4 = num2 * 0.5f;
		Vector3 position = new Vector3(vector.x - num3, vector.y - num4, 0f);
		Vector3 position2 = new Vector3(vector.x + num3, vector.y + num4, 0f);
		Vector3 vector2 = m_imgMap.TransformPoint(position);
		Vector3 vector3 = m_imgMap.TransformPoint(position2);
		m_viewportWorldMin = new Vector2(vector2.x, vector2.y);
		m_viewportWorldMax = new Vector2(vector3.x, vector3.y);
	}

	private void OptimizeNodeLoadingByViewport()
	{
		if (nodeDic == null)
		{
			return;
		}
		CacheViewportWorldBounds();
		ClearDeferredMapNodeGeneration();
		foreach (KeyValuePair<mapSievingType, List<MapNodeBase>> item in nodeDic)
		{
			if (item.Key == mapSievingType.mapCollectionItem)
			{
				continue;
			}
			foreach (MapNodeBase item2 in item.Value)
			{
				if (item2 == null)
				{
					continue;
				}
				if (item2.trans != null)
				{
					if (item2 is MapNode mapNode)
					{
						if (IsNodeInViewport(item2))
						{
							mapNode.LoadIconsSync();
						}
						else
						{
							mapNode.LoadIconsAsync();
						}
					}
				}
				else if (IsNodeInViewport(item2))
				{
					GenerateMapNode(item2, loadIconsSync: true);
				}
				else
				{
					AddDeferredMapNode(item2);
				}
			}
		}
		initAllFinished = true;
		RefreshOverlapMarkIconSuppression();
		m_traceEdgeOverlayFeature?.Rebuild();
	}

	private bool IsNodeInViewport(MapNodeBase node)
	{
		if (m_viewportWorldMin == Vector2.zero && m_viewportWorldMax == Vector2.zero)
		{
			return true;
		}
		Vector3 vector;
		if (node.trans != null)
		{
			vector = node.trans.position;
		}
		else
		{
			Transform transform = (AzurWorld.MapMgr.CheckIsNoMaskNode((mapSievingType)node.type) ? m_noMaskNode : m_entityNode);
			if (transform == null || mapData == null)
			{
				return true;
			}
			vector = transform.TransformPoint(mapData.WorldToLocal(node.GetNodePos()));
		}
		if (vector.x >= m_viewportWorldMin.x && vector.x <= m_viewportWorldMax.x && vector.y >= m_viewportWorldMin.y)
		{
			return vector.y <= m_viewportWorldMax.y;
		}
		return false;
	}

	private void AddDeferredMapNode(MapNodeBase node)
	{
		int num = ++m_nextDeferredMapNodeVersion;
		m_deferredMapNodeVersions.set_Item(node, num);
		m_deferredMapNodeQueue.Enqueue(new DeferredMapNodeGeneration
		{
			node = node,
			version = num
		});
	}

	private void ProcessDeferredMapNodeGeneration()
	{
		int num = 0;
		while (num < 1 && m_deferredMapNodeQueue.Count > 0)
		{
			DeferredMapNodeGeneration deferredMapNodeGeneration = m_deferredMapNodeQueue.Dequeue();
			if (deferredMapNodeGeneration.node != null && m_deferredMapNodeVersions.TryGetValue(deferredMapNodeGeneration.node, out var value) && value == deferredMapNodeGeneration.version)
			{
				m_deferredMapNodeVersions.Remove(deferredMapNodeGeneration.node);
				GenerateMapNode(deferredMapNodeGeneration.node, loadIconsSync: false);
				num++;
			}
		}
		if (num > 0 && m_deferredMapNodeVersions.Count == 0)
		{
			RefreshOverlapMarkIconSuppression();
			m_traceEdgeOverlayFeature?.Rebuild();
		}
	}

	private void ClearDeferredMapNodeGeneration()
	{
		m_deferredMapNodeQueue.Clear();
		m_deferredMapNodeVersions.Clear();
	}

	private void GenerateMapNode(MapNodeBase node, bool loadIconsSync)
	{
		GenerateMapNodeWithoutIcons(node);
		if (!(node?.trans == null) && node is MapNode mapNode)
		{
			if (loadIconsSync)
			{
				mapNode.LoadIconsSync();
			}
			else
			{
				mapNode.LoadIconsAsync();
			}
		}
	}

	private void EnsureMapNodeGenerated(MapNodeBase node)
	{
		if (node?.trans == null)
		{
			GenerateMapNode(node, loadIconsSync: true);
		}
	}

	private void InitAllMapNode(int areaId)
	{
		if (mapData != null)
		{
			ClearDeferredMapNodeGeneration();
			initAllFinished = false;
			InitMapNodeData();
			InitAreaBlockData();
			ShowAccessAreaLockedTipIfNeed();
			CacheAbbysNodeForMapJump();
			RefreshCollectionTraceOnInit();
			GenerateAreaBlockNodes();
			m_nodeLayerFeature?.RefreshAreaBlockOnlyMode();
			RefreshAllMapNodeState();
		}
	}

	private void InitMapNodeData()
	{
		if (nodeDic != null)
		{
			foreach (KeyValuePair<mapSievingType, List<MapNodeBase>> item in nodeDic)
			{
				ClearNode(item.Key);
			}
		}
		nodeDic = AzurWorld.MapMgr.GetMapNodeDic(mapData.sceneId, isBigMap: true);
		m_journeyTraceFeature?.AddNodesFromCurrentTraceInfo();
	}

	private void InitAreaBlockData()
	{
		int sceneId = mapData.sceneId;
		EnsureAreaBlockList("areaBlock");
		EnsureAreaBlockList("miniAreaBlock");
		EnsureAreaBlockList("sceneBorderTransfer");
		EnsureAreaBlockList("areaMask");
		EnsureAreaBlockList("areaBoundary");
		areaBlockDic.set_Item("areaBlock", AzurWorld.MapMgr.GetMapAreaBlockList(sceneId, areaBlockDic.get_Item("areaBlock")));
		areaBlockDic.set_Item("miniAreaBlock", AzurWorld.MapMgr.GetMiniAreaBlockList(sceneId, areaBlockDic.get_Item("miniAreaBlock")));
		areaBlockDic.set_Item("sceneBorderTransfer", AzurWorld.MapMgr.GetAllSceneBorderTransferNode(sceneId, areaBlockDic.get_Item("sceneBorderTransfer")));
		areaBlockDic.set_Item("areaMask", AzurWorld.MapMgr.GetMapAreaMask(sceneId, areaBlockDic.get_Item("areaMask")));
		areaBlockDic.set_Item("areaBoundary", AzurWorld.MapMgr.GetMapAreaBoundary(mapData.m_areaId, areaBlockDic.get_Item("areaBoundary")));
	}

	private void EnsureAreaBlockList(string key)
	{
		if (!areaBlockDic.ContainsKey(key))
		{
			areaBlockDic.set_Item(key, new List<MapNodeBase>());
		}
	}

	private void ShowAccessAreaLockedTipIfNeed()
	{
		if (!isAccess)
		{
			return;
		}
		isAccess = false;
		foreach (MapNodeBase item in areaBlockDic.get_Item("areaMask"))
		{
			if (item is MapAreaMaskNode mapAreaMaskNode && mapAreaMaskNode.areaId == isAccessAreaId && !item.isUnlock)
			{
				string value = TDWordsTable.GetValue("notice_commonjump_lock_map");
				AzurWorld.FlymsgManager.ShowNormalMsg(value);
			}
		}
	}

	private void GenerateAllMapNodesWithoutIcons()
	{
		foreach (KeyValuePair<mapSievingType, List<MapNodeBase>> item in nodeDic)
		{
			if (item.Key == mapSievingType.mapCollectionItem)
			{
				continue;
			}
			foreach (MapNodeBase item2 in item.Value)
			{
				GenerateMapNodeWithoutIcons(item2);
			}
		}
	}

	internal void GenerateMapNodeWithoutIcons(MapNodeBase node)
	{
		if (node == null)
		{
			return;
		}
		m_deferredMapNodeVersions.Remove(node);
		if (node.trans != null)
		{
			return;
		}
		node.mapAreaName = m_txtTitle.Value;
		bool isNoMaskNode = AzurWorld.MapMgr.CheckIsNoMaskNode((mapSievingType)node.type);
		Transform transform = (isNoMaskNode ? m_noMaskNode.transform : m_entityNode.transform);
		node.GenerateWithoutIcons(transform);
		InsertMapNodeAtDisplayOrder(transform, node.trans, MapNodeDisplayOrderUtil.GetDisplayOrderForMapNode(node));
		bool num;
		if (currentChooseNode == null)
		{
			if (node.id != m_data.id)
			{
				goto IL_0118;
			}
			num = node.type == (int)m_data.nodeType;
		}
		else
		{
			num = node == currentChooseNode;
		}
		if (num)
		{
			ShowChooseOnNode(node);
		}
		goto IL_0118;
		IL_0118:
		node.AddClick(() =>
		{
			CheckSurroundingNodes(node, isNoMaskNode);
		});
		node.SetIsBigMap(isBigMap: true);
		node.RefreshPosByMapData(mapData);
		node.RefreshLockState();
		node.RefreshState(mapData);
		node.RefreshNodeTraceState();
		m_nodeLayerFeature?.RefreshGeneratedMapNode(node);
	}

	private void CacheAbbysNodeForMapJump()
	{
		List<MapNodeBase> list = nodeDic.get_Item(mapSievingType.abbys);
		if (list.Count != 0)
		{
			m_mapAbbysNode = list.get_Item(0) as MapAbbysNode;
		}
	}

	private void RefreshCollectionTraceOnInit()
	{
		m_collectionTraceFeature?.RefreshCollectionTrace(beforeRefresh: true);
	}

	private void GenerateAreaBlockNodes()
	{
		RefreshMapMaskNodeVisibility();
		foreach (KeyValuePair<string, List<MapNodeBase>> item in areaBlockDic)
		{
			foreach (MapNodeBase item2 in item.Value)
			{
				GenerateAreaBlockNode(item2);
			}
		}
	}

	private void RefreshMapMaskNodeVisibility()
	{
		bool flag = mapData != null && MapAirWallNode.HasConfig(mapData.m_areaId);
		if (areaBlockDic.get_Item("areaMask").Count == 0 && !flag)
		{
			if (m_mapMaskNode != null)
			{
				m_mapMaskNode.gameObject.SetActive(value: false);
			}
		}
		else if (m_mapMaskNode != null)
		{
			m_mapMaskNode.gameObject.SetActive(value: true);
		}
	}

	private void GenerateAreaBlockNode(MapNodeBase node)
	{
		m_nodeLayerFeature?.GenerateAreaBlockNode(node);
	}

	internal void RefreshAllMapNodeState()
	{
		RefreshAllNodeLockState();
		RefreshAllNodeState();
		RefreshAllNodePos();
		RefreshNodeTraceState();
	}

	private void InsertMapNodeAtDisplayOrder(Transform parent, RectTransform trans, int displayOrder)
	{
		if (!(trans == null))
		{
			m_transToDisplayOrder.set_Item((Transform)trans, displayOrder);
			MapNodeDisplayOrderUtil.InsertAtDisplayOrder(parent, trans, displayOrder, (Transform t) => m_transToDisplayOrder.TryGetValue(t, out var value) ? value : 0);
		}
	}

	private void ClearNode(mapSievingType nodeType)
	{
		if (!nodeDic.ContainsKey(nodeType))
		{
			return;
		}
		List<MapNodeBase> list = nodeDic.get_Item(nodeType);
		if (list == null)
		{
			return;
		}
		foreach (MapNodeBase item in list)
		{
			m_deferredMapNodeVersions.Remove(item);
			m_nodeLayerFeature?.RemoveMovedNode(item);
			if (item.trans != null)
			{
				m_transToDisplayOrder.Remove(item.trans);
			}
			item.OnDestroy();
			ClassManager.Free(item);
		}
		nodeDic.get_Item(nodeType).Clear();
	}

	public void SetRightBtnShow(bool isShow)
	{
		if (!isShow)
		{
			SaveRightBtnShowSnapshot();
			SetRightBtnShowInternal(filter: false, explore: false, collection: false, upper: false, mapLv: false, kiboArena: false, abbysLevel: false);
		}
		else if (m_hasRightBtnShowSnapshot)
		{
			SetRightBtnShowInternal(m_rightBtnFilterSnapshot, m_rightBtnExploreSnapshot, m_rightBtnCollectionSnapshot, m_rightBtnUpperSnapshot, m_LeftBtnModuleMapLvSnapshot, m_LeftBtnKiboArenaSnapshot, m_rightBtnAbbysLevelSnapshot);
			m_hasRightBtnShowSnapshot = false;
		}
		else
		{
			SetRightBtnShowInternal(filter: true, explore: true, collection: true, upper: true, mapLv: true, kiboArena: true, abbysLevel: true);
		}
	}

	private void SaveRightBtnShowSnapshot()
	{
		if (!m_hasRightBtnShowSnapshot)
		{
			m_rightBtnFilterSnapshot = ((GameObject)m_rightbtn_filter.bindData.obj).activeSelf;
			m_rightBtnExploreSnapshot = ((GameObject)m_rightbtn_explore.bindData.obj).activeSelf;
			m_rightBtnCollectionSnapshot = ((GameObject)m_rightbtn_collection.bindData.obj).activeSelf;
			m_rightBtnUpperSnapshot = ((GameObject)m_rightbtn_upper.bindData.obj).activeSelf;
			m_LeftBtnModuleMapLvSnapshot = ((GameObject)m_LeftBtn_ModuleMapLv.bindData.obj).activeSelf;
			m_LeftBtnKiboArenaSnapshot = ((GameObject)m_LeftBtn_KiboArena.bindData.obj).activeSelf;
			m_rightBtnAbbysLevelSnapshot = ((GameObject)m_activeAbbysLevelNum.bindData.obj).activeSelf;
			m_hasRightBtnShowSnapshot = true;
		}
	}

	private void SetRightBtnShowInternal(bool filter, bool explore, bool collection, bool upper, bool mapLv, bool kiboArena, bool abbysLevel)
	{
		m_rightbtn_filter.Value = filter;
		m_rightbtn_explore.Value = explore;
		m_rightbtn_collection.Value = collection;
		m_rightbtn_upper.Value = upper;
		m_LeftBtn_ModuleMapLv.Value = mapLv;
		m_LeftBtn_KiboArena.Value = kiboArena && IsKiboArenaTaskAccepted();
		m_activeAbbysLevelNum.Value = abbysLevel;
	}

	public void RefreshMapFxEffectNodes()
	{
		if (mapData == null || nodeDic == null || m_entityNode == null)
		{
			return;
		}
		ClearNode(mapSievingType.mapFxEffect);
		List<MapNodeBase> list = AzurWorld.MapMgr.GetMapNodeListByType(mapData.sceneId, mapSievingType.mapFxEffect, isBigMap: true) ?? new List<MapNodeBase>();
		nodeDic.set_Item(mapSievingType.mapFxEffect, list);
		foreach (MapNodeBase node in list)
		{
			node.mapAreaName = m_txtTitle.Value;
			bool isNoMaskNode = AzurWorld.MapMgr.CheckIsNoMaskNode((mapSievingType)node.type);
			Transform transform = ((isNoMaskNode && m_noMaskNode != null) ? m_noMaskNode.transform : m_entityNode.transform);
			node.GenerateWithoutIcons(transform);
			InsertMapNodeAtDisplayOrder(transform, node.trans, MapNodeDisplayOrderUtil.GetDisplayOrderForMapNode(node));
			node.AddClick(() =>
			{
				CheckSurroundingNodes(node, isNoMaskNode);
			});
		}
		m_nodeLayerFeature?.RefreshAreaBlockOnlyMode();
		RefreshAllNodeState();
		RefreshAllNodePos();
		RefreshNodeTraceState();
	}

	private void RefreshAllNodeLockState(mapSievingType? mapType = null)
	{
		if (mapType.HasValue)
		{
			List<MapNodeBase> nodeList = GetNodeList(mapType.Value);
			if (nodeList != null)
			{
				foreach (MapNodeBase item in nodeList)
				{
					if (!(item.trans == null))
					{
						item.RefreshLockState();
					}
				}
			}
			if (mapType.Value != mapSievingType.transfer || !areaBlockDic.ContainsKey("areaMask"))
			{
				return;
			}
			{
				foreach (MapNodeBase item2 in areaBlockDic.get_Item("areaMask"))
				{
					item2.RefreshLockState();
				}
				return;
			}
		}
		if (nodeDic != null)
		{
			foreach (KeyValuePair<mapSievingType, List<MapNodeBase>> item3 in nodeDic)
			{
				foreach (MapNodeBase item4 in item3.Value)
				{
					if (!(item4.trans == null))
					{
						item4.RefreshLockState();
					}
				}
			}
		}
		if (!areaBlockDic.ContainsKey("areaMask"))
		{
			return;
		}
		foreach (MapNodeBase item5 in areaBlockDic.get_Item("areaMask"))
		{
			item5.RefreshLockState();
		}
	}

	private void RefreshAllNodeState()
	{
		if (mapData == null)
		{
			return;
		}
		if (nodeDic != null)
		{
			foreach (KeyValuePair<mapSievingType, List<MapNodeBase>> item in nodeDic)
			{
				foreach (MapNodeBase item2 in item.Value)
				{
					if (!(item2.trans == null))
					{
						item2.SetIsBigMap(isBigMap: true);
						item2.RefreshState(mapData);
					}
				}
			}
		}
		if (areaBlockDic != null)
		{
			foreach (KeyValuePair<string, List<MapNodeBase>> item3 in areaBlockDic)
			{
				foreach (MapNodeBase item4 in item3.Value)
				{
					item4.SetIsBigMap(isBigMap: true);
					item4.RefreshState(mapData);
				}
			}
		}
		m_airWallNode?.RefreshState(mapData);
	}

	private void RefreshNodeTraceState()
	{
		if (nodeDic == null)
		{
			return;
		}
		foreach (KeyValuePair<mapSievingType, List<MapNodeBase>> item in nodeDic)
		{
			foreach (MapNodeBase item2 in item.Value)
			{
				if (!(item2.trans == null))
				{
					item2.RefreshState(mapData);
					item2.RefreshNodeTraceState();
				}
			}
		}
		if (StoreManager.GetStore<MapStore>().GetCurNodeTargetTracing() == null)
		{
			ClearNode(mapSievingType.homeTrace);
		}
		if (StoreManager.GetStore<MapStore>().GetExploreNodeTargetTracings().Count == 0)
		{
			ClearNode(mapSievingType.explore);
		}
		m_traceEdgeOverlayFeature?.Rebuild();
	}

	private void SetCurStaticNode(MapNodeBase mapNode, bool skipMapPan = false)
	{
		if (mapNode == null || mapData == null)
		{
			return;
		}
		EnsureMapNodeGenerated(mapNode);
		int num = mapNode.type;
		m_showNodeDetailPanel.Value = false;
		if (m_data.nodeType != mapSievingType.none)
		{
			if (changeToNpcType.ContainsKey(m_data.nodeType) && changeToNpcType.get_Item(m_data.nodeType) == 1)
			{
				m_data.nodeType = mapSievingType.npc;
			}
			HideChooseNode();
		}
		if (changeToNpcType.ContainsKey((mapSievingType)num) && changeToNpcType.get_Item((mapSievingType)num) == 1)
		{
			num = 3;
		}
		if (!skipMapPan)
		{
			float[] pos = new float[3]
			{
				mapNode.configPos.x,
				mapNode.configPos.y,
				mapNode.configPos.z
			};
			FocusAreaCenter(pos, 0.3f);
		}
		m_data.nodeType = (mapSievingType)num;
		m_data.id = mapNode.id;
		if (m_data.nodeType != mapSievingType.none)
		{
			ShowChooseOnNode(mapNode);
		}
		PlayNodeAudio((mapSievingType)num);
	}

	private void FocusAreaCenter(float[] pos, float duration = 0.5f)
	{
		if (mapData != null && !(m_imgMap == null))
		{
			Vector3 point = new Vector3(pos[0], pos[1], pos[2]);
			Vector3 vector = mapData.WorldToLocal(point) * mapData.imgScale;
			_ = m_imgMap.anchoredPosition;
			Vector2 imgPos = new Vector2(0f - vector.x, 0f - vector.y);
			imgPos = mapData.ClampImgPos(imgPos);
			bMovingAnim = true;
			m_imgMap.anchoredPosition = imgPos;
			bMovingAnim = false;
		}
	}

	private void FocusMapOnMapShowLocalPoint(Vector2 localInMapShowRect)
	{
		if (mapData != null && !(m_imgMap == null) && !(m_mapShowRect == null))
		{
			Vector3 worldPoint = m_mapShowRect.TransformPoint(new Vector3(localInMapShowRect.x, localInMapShowRect.y, 0f));
			Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(CameraManager.uiCamera, worldPoint);
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(m_imgMap, screenPoint, CameraManager.uiCamera, out var localPoint))
			{
				Vector3 vector = mapData.LocalToWorld(localPoint);
				FocusAreaCenter(new float[3] { vector.x, vector.y, vector.z }, 0.3f);
			}
		}
	}

	private void PlayNodeAudio(mapSievingType nodeType)
	{
		switch (nodeType)
		{
		case mapSievingType.collection:
		case mapSievingType.dungeon:
			GameAudioManager.PlaySound("Play_SFX_System_UI_Map_Resource_Click");
			break;
		case mapSievingType.npc:
			GameAudioManager.PlaySound("Play_SFX_System_UI_Map_Task_Click");
			break;
		}
	}

	private bool HandleTempTriggerMapNode(MapNodeBase mapNode)
	{
		Dictionary<int, (float[], float)> dictionary = new Dictionary<int, (float[], float)>();
		dictionary.set_Item(200940, (new float[3] { -242.866f, 106.22f, -188.999f }, 0.35f));
		Dictionary<int, (float[], float)> dictionary2 = dictionary;
		if (!dictionary2.ContainsKey(mapNode.id))
		{
			return false;
		}
		(float[], float) tuple = dictionary2.get_Item(mapNode.id);
		if (tuple.Item2 > 0f)
		{
			SetMapScale(tuple.Item2);
		}
		if (tuple.Item1 != null && tuple.Item1.Length >= 3)
		{
			FocusAreaCenter(tuple.Item1, 0.3f);
		}
		return true;
	}

	private void TriggerSpecialPetMapNodeInOpen(MapNodeBase mapNode)
	{
		if (mapNode.type != 35)
		{
			SetCurStaticNode(mapNode);
			ShowNodeDetail(mapNode);
		}
	}

	private void InitCenter(Vector3? center)
	{
		if (center.HasValue)
		{
			FocusTargetPoint(center.Value);
		}
		else
		{
			m_playerNodeFeature?.FocusPlayerPos();
		}
	}

	private void CreateMapBG()
	{
		if (!HaveLockArea())
		{
			MapData data = m_data;
			if (data == null || data.openMode != WorldConst.EPagBigMapOpenMode.UnlockAreaMask)
			{
				return;
			}
		}
		GameObject gameObject = PrefabManager.Instance.Instantiate("UI/Pages/Map/BigMap/MapBG.prefab", m_board);
		if (gameObject != null)
		{
			gameObject.transform.SetSiblingIndex(1);
			gameObject.name = "MapBG";
		}
	}

	public void OnRefreshTopBar()
	{
		bool flag = mapStatus == EMapStatus.KiboArena;
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseBtnVisible(!flag);
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarMainBtnVisible(flag);
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseBtnHidden("PageBigMap.Explore", m_IsMapExploreShown);
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseBtnHidden("PageBigMap.NodeDetail", m_IsDetailPanelShown);
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarMainBtnHidden("PageBigMap.NodeDetail", m_IsDetailPanelShown);
		m_kiboArenaFilterFeature?.GetFilterModule()?.RefreshTopBarMainBtnHidden();
		if (flag)
		{
			AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(HideKiboArenaFilterModule);
			AzurWorld.IntegrateMgr.TopBarModule.SetTopBarBackName(TDWordsTable.GetValue("ui_repeat_event_titile"));
		}
		else
		{
			AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(dealClose);
			AzurWorld.IntegrateMgr.TopBarModule.SetTopBarBackName(TDWordsTable.GetValue("ui_map_title"));
		}
	}

	private void dealClose()
	{
		m_aniPage.Play("anim_bigmap_close");
		float length = m_aniPage.GetClip("anim_bigmap_close").length;
		m_showNodeDetailPanel.Value = false;
		NewOrResetTimer("dealClose", (float go) =>
		{
			Azur.Gameplay.UI.UIManager.Close("pageBigMap");
		}, length);
	}

	private void RefreshChooseByNodeType(mapSievingType nodeType, int selectedNodeId)
	{
		List<MapNodeBase> nodeList = GetNodeList(nodeType);
		if (nodeList == null)
		{
			return;
		}
		foreach (MapNodeBase item in nodeList)
		{
			if (item.id == selectedNodeId)
			{
				ShowChooseOnNode(item);
				break;
			}
		}
	}

	private bool HaveLockArea()
	{
		if (areaBlockDic == null || !areaBlockDic.ContainsKey("areaMask"))
		{
			return false;
		}
		foreach (MapNodeBase item in areaBlockDic.get_Item("areaMask"))
		{
			if (!item.isUnlock)
			{
				return true;
			}
		}
		return false;
	}

	private void RequestAffixBossMapNodesForCurrentMap(Action onCompleted = null)
	{
		if (mapData == null)
		{
			return;
		}
		int sceneId = mapData.sceneId;
		int syncSerial = ++m_affixBossBigMapSyncSerial;
		StoreManager.GetStore<MapStore>().SyncAffixBossMapNodesForSceneAsync(sceneId, () =>
		{
			if (mapData != null && mapData.sceneId == sceneId && syncSerial == m_affixBossBigMapSyncSerial)
			{
				onCompleted?.Invoke();
			}
		});
	}

	private void RequestBossRefreshInfosForCurrentMap()
	{
		if (mapData != null)
		{
			AzurWorld.service.map.RequestRemoteBossRefreshInfos(mapData.sceneId);
		}
	}

	public void CloseBatchDelete()
	{
		ActiveDetailPanel(show: false);
		_moduleMapPoint.SetNoClearSelection(noClearSelection: false);
		_moduleMapPoint.InitMarkPoint();
		_moduleMapPoint.RefreshSelfMarkState(mapData.getFilter(), isReverse: true);
		ModuleMapPointPanelDelete.DeleteModule(this);
		mapPointDelete = null;
	}

	public void SetMarkPanelPos(bool isNew, uint guid, int markId, object posInfo = null)
	{
		if (m_data.nodeType != mapSievingType.none)
		{
			OnClick_CloseNodeDetail();
		}
		ActiveDetailPanel(show: true);
		toggleModule.SetCurrentModuleByKey(this, "moduleMapPointPanel", ELPrefabLoadType.ForceSync, (ModuleMapPointPanel module) =>
		{
			if (module != null)
			{
				WorldConst.bigMapModule module2 = WorldConst.bigMapModule.freedom;
				module.InitModule(mapData.m_areaId, module2);
				bool bDiffMap = mapData.sceneId != AzurWorld.Instance.CurWorldId;
				if (isNew && posInfo != null && posInfo is LuaTable luaTable)
				{
					LuaTable luaTable2 = luaTable.Get<LuaTable>("markPos");
					LuaTable luaTable3 = luaTable.Get<LuaTable>("worldPos");
					if (luaTable2 != null && luaTable3 != null)
					{
						Vector2 pos = new Vector2(luaTable2.Get<float>("x"), luaTable2.Get<float>("y"));
						Vector3 worldPos = new Vector3(luaTable3.Get<float>("x"), luaTable3.Get<float>("y"), luaTable3.Get<float>("z"));
						module.SetMark(pos, worldPos);
					}
				}
				module.SetMarkPanelPos(isNew, guid, markId, bDiffMap);
				m_toggleModuleName = "moduleMapPointPanel";
			}
		});
	}

	public void RefreshMarkIconClient(int id)
	{
		if (_moduleMapPoint != null)
		{
			_moduleMapPoint.RefreshMarkIconClient(id);
		}
	}

	public void ClosePointPanel()
	{
		AzurWorld.MapMgr.SetEnableMark(enable: true);
		if (_moduleMapPoint != null)
		{
			_moduleMapPoint.InitMarkPoint();
			Dictionary<int, bool> filter = mapData.GetFilter();
			_moduleMapPoint.RefreshSelfMarkState(filter, isReverse: true);
		}
	}

	private void ChoiceCustomMark(Vector2 position)
	{
		if (AzurWorld.MapMgr.GetEnableMark() && !(m_imgMap == null) && mapData != null)
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(m_imgMap, position, CameraManager.uiCamera, out var localPoint);
			Vector2 vector = localPoint;
			Vector3 worldPos = mapData.LocalToWorld(vector);
			worldPos.y = 0f;
			float areaHeight = TDWorldAreaTable.GetAreaHeight(TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(mapData.m_areaId));
			float y = (NavMeshManager.VerticalSamplePositionNavmesh(worldPos, areaHeight, out var hitPosition) ? hitPosition.y : 0f);
			GameAudioManager.PlaySound("Play_SFX_System_UI_Map_General_Click");
			if (_moduleMapPoint != null)
			{
				_moduleMapPoint.SetMark(vector, new Vector3(worldPos.x, y, worldPos.z));
			}
		}
	}

	public void OpenBatchDelete(Transform transform)
	{
		if (m_toggleModuleName == "moduleMapPointPanel" && toggleModule.GetCurrentUIModule() is ModuleMapPointPanel moduleMapPointPanel)
		{
			moduleMapPointPanel.RevertChange();
		}
		toggleModule.SetCurrentModule(null);
		m_toggleModuleName = "";
		if (_moduleMapPoint != null)
		{
			_moduleMapPoint.SetNoClearSelection(noClearSelection: true);
			_moduleMapPoint.InitMarkPoint();
			Dictionary<int, bool> filter = mapData.GetFilter();
			_moduleMapPoint.RefreshSelfMarkState(filter, isReverse: true);
		}
		mapPointDelete = ModuleMapPointPanelDelete.CreateModule(this, transform);
		m_showClosePanelBtn.Value = false;
		m_showClosePanelBtn.Value = false;
		uint num = 0u;
		if (_moduleMapPoint != null)
		{
			num = _moduleMapPoint.GetCurGuid();
		}
		int mainAreaId = mapData.m_areaId;
		ChangeMarkArea(mainAreaId);
		if (mapPointDelete != null)
		{
			MapStore store = StoreManager.GetStore<MapStore>();
			int rootMainAreaId = TDWorldAreaTable.GetRootMainAreaId(mainAreaId);
			int markCount = store.GetMarkByMapId((uint)rootMainAreaId)?.Count ?? 0;
			mapPointDelete.SetMapArea(mapData.sceneId, mainAreaId, markCount);
			if (num != 0)
			{
				mapPointDelete.ToggleSeletedNode((int)num);
			}
		}
	}

	private bool IsWholeMap(int areaId)
	{
		List<int> allAreaNoMainArea = TDWorldAreaTable.GetAllAreaNoMainArea(mapData.sceneId);
		if (allAreaNoMainArea == null || allAreaNoMainArea.Count == 0)
		{
			return false;
		}
		int num = 0;
		int num2 = 0;
		foreach (int item in allAreaNoMainArea)
		{
			TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(item);
			if (!(data == null))
			{
				bool flag = data.mainArea != 0;
				List<float> mapSize = data.mapSize;
				if (!flag && mapSize != null && mapSize.Count > 0)
				{
					num++;
					num2 = item;
				}
			}
		}
		if (num != 1)
		{
			return false;
		}
		return num2 == areaId;
	}

	public void ChangeMarkArea(int areaId)
	{
		bool flag = IsWholeMap(areaId);
		if (!flag)
		{
			TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(areaId);
			if (data != null)
			{
				List<float> areaPos = data.areaPos;
				Vector3 mapPosition = mapData.WorldToLocal(new Vector3(areaPos.get_Item(0), areaPos.get_Item(1), areaPos.get_Item(2))) * mapData.imgScale;
				Vector2 anchoredPosition = m_imgMap.anchoredPosition;
				mapPosition.x = 0f - mapPosition.x - anchoredPosition.x;
				mapPosition.y = 0f - mapPosition.y - anchoredPosition.y;
				SetMapPosition(mapPosition);
				float enterScale = data.enterScale;
				SetMapScale(enterScale);
			}
		}
		if (_moduleMapPoint != null)
		{
			LuaTable areaPoints = _moduleMapPoint.GetAreaPoints(mapData.sceneId, (!flag) ? areaId : 0);
			if (mapPointDelete != null && areaPoints != null)
			{
				mapPointDelete.SetMarkTypeTable(areaPoints);
			}
		}
	}

	public void SelectMark(uint guid, bool isSelected)
	{
		_moduleMapPoint.SetChoosePoint(guid, isSelected);
	}

	private void BindExploreComponents()
	{
		m_moduleMapLv = bind.GetComponent<RectTransform>("moduleMapLv");
		m_moduleMapExplorePanel = bind.GetComponent<LDynamicModule>("moduleMapExplore");
		m_reddotExplore = bind.GetComponent<RectTransform>("m_reddotExplore");
		m_moduleMapExploreShow = new GameObjectBinderWrapBool("moduleMapExplore_show", bind);
		m_rewardsOn = new GameObjectBinderWrapBool("rewardsOn", bind);
		m_finishOn = new GameObjectBinderWrapBool("finishOn", bind);
		m_processingOn = new GameObjectBinderWrapBool("processingOn", bind);
		m_process = new LImageBinderWrapFloat("process", bind);
		m_mapExploreEntry = new GameObjectBinderWrapBool("mapExploreEntry", bind);
		m_txtExploreLv = new LTextMeshProUGUIBinderWrap<string>("txt_exploreLv", bind);
		m_onClickOpenExploreModule = new LButtonBinderWrap<UnityAction>("onClick_openExploreModule", bind);
		m_onClickCloseExploreModule = new LButtonBinderWrap<UnityAction>("onClick_closeExploreModule", bind);
		m_moduleExploreTipsRoot = bind.GetComponent<LDynamicModule>("moduleExploreTips");
		if (m_moduleExploreTipsRoot == null)
		{
			MJLog.LogError("PageBigMap: bind moduleExploreTips missing on pageBigMap", ELogModule.UIMgr);
		}
	}

	private void BindExploreActions()
	{
		m_onClickOpenExploreModule.Add = () =>
		{
			PlayExploreOpenSequence();
		};
		m_onClickCloseExploreModule.Add = () =>
		{
			PlayExploreCloseSequence();
		};
	}

	private void PlayExploreOpenSequence(int preferredAreaId = 0)
	{
		if (mapStatus != EMapStatus.KiboArena && !m_isExploreOpenCloseAnimationPlaying)
		{
			CloseNodeDetailSidePanel();
			m_isExploreOpenCloseAnimationPlaying = true;
			m_pendingExploreClose = false;
			m_pendingExploreOpenAnimationAreaId = preferredAreaId;
			m_aniPage.Play("anim_bigmap_close");
			AnimationClip clip = m_aniPage.GetClip("anim_bigmap_close");
			NewOrResetTimer("PageBigMap.ExploreOpenCloseAnimation", (float _) =>
			{
				OnExploreTransitionAnimationEnd();
			}, clip.length);
			AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseBtnHidden("PageBigMap.Explore", hidden: true);
		}
	}

	private void PlayExploreCloseSequence()
	{
		if (!m_isExploreOpenCloseAnimationPlaying && m_IsMapExploreShown)
		{
			m_isExploreOpenCloseAnimationPlaying = true;
			m_pendingExploreClose = true;
			m_aniPage.Play("anim_bigmap_close");
			AnimationClip clip = m_aniPage.GetClip("anim_bigmap_close");
			NewOrResetTimer("PageBigMap.ExploreOpenCloseAnimation", (float _) =>
			{
				OnExploreTransitionAnimationEnd();
			}, clip.length);
		}
	}

	private void OnExploreTransitionAnimationEnd()
	{
		if (m_isExploreOpenCloseAnimationPlaying)
		{
			if (m_pendingExploreClose)
			{
				ClearExploreOpenAnimationState();
				SetExploreShown(isShown: false);
				m_aniPage.Play("anim_bigmap_open");
			}
			else
			{
				int pendingExploreOpenAnimationAreaId = m_pendingExploreOpenAnimationAreaId;
				ClearExploreOpenAnimationState();
				m_playExploreOpenAnimationOnShown = true;
				SetExploreShown(isShown: true, pendingExploreOpenAnimationAreaId);
				TryPlayExploreOpenAnimationOnShown();
			}
		}
	}

	private void ClearExploreOpenAnimationState()
	{
		if (m_Timer != null)
		{
			m_Timer.RemoveTimer("PageBigMap.ExploreOpenCloseAnimation");
			m_Timer.RemoveTimer("PageBigMap.MythicalPetExploreTipAfterOpen");
		}
		m_isExploreOpenCloseAnimationPlaying = false;
		m_pendingExploreClose = false;
		m_pendingExploreOpenAnimationAreaId = 0;
		m_playExploreOpenAnimationOnShown = false;
	}

	private void TryPlayExploreOpenAnimationOnShown()
	{
		if (m_playExploreOpenAnimationOnShown && m_IsMapExploreShown && moduleMapExplorationInfo != null)
		{
			m_playExploreOpenAnimationOnShown = false;
			m_aniPage.Play("anim_bigmap_open");
		}
	}

	private void RegisterExploreRedDot()
	{
		string id = $"WorldExplore_{mapData.sceneId}";
		AzurWorld.RedDotMgr?.RegistRedDot(id, m_reddotExplore?.gameObject);
	}

	private void EnsureExploreTipsModule(Action<cellExploreTips> onReady = null)
	{
		if (m_moduleExploreTips != null)
		{
			onReady?.Invoke(m_moduleExploreTips);
			return;
		}
		if (m_IsExploreTipsModuleLoading)
		{
			m_pendingExploreTipsRefresh = true;
			return;
		}
		if (m_moduleExploreTipsRoot == null)
		{
			MJLog.LogError("PageBigMap: moduleExploreTips LDynamicModule missing, skip cellExploreTips", ELogModule.UIMgr);
			onReady?.Invoke(null);
			return;
		}
		m_IsExploreTipsModuleLoading = true;
		m_moduleExploreTipsRoot.SetCurrentModule(this, "cellExploreTips", "UI/Pages/Map/ExplorationMap/cellExploreTips.prefab", ELPrefabLoadType.ForceSync, (cellExploreTips module) =>
		{
			m_IsExploreTipsModuleLoading = false;
			if (module == null)
			{
				onReady?.Invoke(null);
			}
			else
			{
				m_moduleExploreTips = module;
				onReady?.Invoke(module);
				if (m_pendingExploreTipsRefresh)
				{
					m_pendingExploreTipsRefresh = false;
					RefreshExploreTipsContent(module);
				}
			}
		}, autoHideOthers: false);
	}

	private void TryShowMythicalPetExploreTip()
	{
		if (mapData == null)
		{
			return;
		}
		if (!ShouldShowMythicalPetExploreTip())
		{
			if (m_moduleExploreTips != null)
			{
				SetExploreTipsVisible(visible: false, m_moduleExploreTips);
			}
		}
		else if (m_moduleExploreTips != null)
		{
			RefreshExploreTipsContent(m_moduleExploreTips);
		}
		else
		{
			EnsureExploreTipsModule(RefreshExploreTipsContent);
		}
	}

	private void ScheduleMythicalPetExploreTipAfterOpenAnimation()
	{
		string text = (fromWorldArea ? "anim_bigmap_in" : "anim_bigmap_open");
		float delayTime = 0f;
		if (m_lAnimation != null)
		{
			Animation component = m_lAnimation.GetComponent<Animation>();
			if (component != null)
			{
				AnimationState animationState = component.get_Item(text);
				if (animationState != null)
				{
					delayTime = animationState.length;
				}
			}
		}
		NewOrResetTimer("PageBigMap.MythicalPetExploreTipAfterOpen", (float _) =>
		{
			TryShowMythicalPetExploreTip();
		}, delayTime);
	}

	private void RefreshExploreTipsContent(cellExploreTips module)
	{
		if (module != null)
		{
			if (!ShouldShowMythicalPetExploreTip())
			{
				SetExploreTipsVisible(visible: false, module);
				return;
			}
			int sceneId = mapData.sceneId;
			module.SetDataContent(sceneId);
			SetExploreTipsVisible(visible: true, module);
		}
	}

	private bool ShouldShowMythicalPetExploreTip()
	{
		if (!m_mapExploreEntry.Value)
		{
			return false;
		}
		if (!IsExploreMapUnlocked(mapData.sceneId, mapData.m_areaId))
		{
			return false;
		}
		return StoreManager.GetStore<MapStore>().CanShowMythicalPetExploreTip(mapData.sceneId);
	}

	private bool IsExploreMapUnlocked(int sceneId, int worldAreaId)
	{
		if (sceneId != m_mythicalPetExploreTipUnlockSceneId || worldAreaId != m_mythicalPetExploreTipUnlockWorldAreaId)
		{
			m_mythicalPetExploreTipUnlockSceneId = sceneId;
			m_mythicalPetExploreTipUnlockWorldAreaId = worldAreaId;
			m_mythicalPetExploreTipUnlockCondition = null;
			m_hasMythicalPetExploreTipUnlockCondition = false;
			foreach (KeyValuePair<int, TDArea> item in TDBaseTable<TDAreaTable, TDArea, int>.GetInstance())
			{
				TDArea value = item.Value;
				if (value.rowOffset != 0 && value.sceneId == sceneId && value.exploreMap == 1 && value.worldAreaId == worldAreaId)
				{
					m_mythicalPetExploreTipUnlockCondition = value.unlockCondition;
					m_hasMythicalPetExploreTipUnlockCondition = true;
					break;
				}
			}
		}
		if (!m_hasMythicalPetExploreTipUnlockCondition)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(m_mythicalPetExploreTipUnlockCondition))
		{
			return WorldAdapter.CheckConditionIsComplete(m_mythicalPetExploreTipUnlockCondition, isGroup: true);
		}
		return true;
	}

	private void SetExploreTipsVisible(bool visible, cellExploreTips module = null)
	{
		cellExploreTips cellExploreTips2 = module ?? m_moduleExploreTips;
		if (cellExploreTips2 == null)
		{
			return;
		}
		if (!visible)
		{
			cellExploreTips2.gameObject.SetActive(value: false);
			return;
		}
		if (m_moduleExploreTipsRoot != null)
		{
			if (m_moduleExploreTipsRoot.currentModuleName == "cellExploreTips" && !cellExploreTips2.gameObject.activeSelf)
			{
				m_moduleExploreTipsRoot.SetCurrentModule(null);
			}
			m_moduleExploreTipsRoot.SetCurrentModule("cellExploreTips", "UI/Pages/Map/ExplorationMap/cellExploreTips.prefab", autoHideOthers: false);
		}
		if (!cellExploreTips2.gameObject.activeSelf)
		{
			cellExploreTips2.gameObject.SetActive(value: true);
		}
	}

	private void InitExplorePanels()
	{
		moduleMapLv = AddModule<ModuleMapLv, GameObject>(this, m_moduleMapLv.gameObject);
		moduleMapLv.RefreshByMapId(mapData.sceneId);
		if (m_IsMapExploreShown)
		{
			if (m_moduleMapLv != null)
			{
				m_moduleMapLv.gameObject.SetActive(value: false);
			}
			m_go_kiboBell.Value = false;
			m_moduleMapExploreShow.Value = true;
		}
		else
		{
			SetExploreShown(isShown: false);
		}
	}

	public void SelectExploreOverlayArea(int areaId)
	{
		if (mapStatus != EMapStatus.KiboArena && areaId > 0)
		{
			if (!m_IsMapExploreShown)
			{
				OpenExploreOverlayArea(areaId);
			}
			else if (moduleMapExplorationInfo == null)
			{
				m_pendingExploreOverlayAreaId = areaId;
				EnsureMapExplorationDynamicModule();
			}
			else
			{
				moduleMapExplorationInfo.SelectExploreArea(areaId);
			}
		}
	}

	private void OpenExploreOverlayArea(int areaId)
	{
		if (TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(areaId, showErrorTips: false).rowOffset != 0 && ModuleMapExplorationInfo.IsExploreSubAreaId(areaId) && MapExplorationProgressUtil.HasExploreConfig(areaId))
		{
			SetExploreShown(isShown: true, areaId);
		}
	}

	public void SwitchExploreOverlayArea(int areaId)
	{
		if (areaId <= 0)
		{
			return;
		}
		TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(areaId, showErrorTips: false);
		if (data.rowOffset != 0)
		{
			if (!m_IsMapExploreShown)
			{
				RebuildMapForArea(areaId);
				FocusExploreArea(areaId);
			}
			else if (mapData != null && mapData.sceneId == data.sceneId)
			{
				ApplyExploreAreaSwitchState(areaId);
			}
			else
			{
				SwitchExploreArea(areaId);
			}
		}
	}

	public void SwitchExploreArea(int areaId)
	{
		if (areaId <= 0)
		{
			return;
		}
		if (!m_IsMapExploreShown)
		{
			RebuildMapForArea(areaId);
			FocusExploreArea(areaId);
			return;
		}
		TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(areaId, showErrorTips: false);
		if (data.rowOffset != 0)
		{
			if (mapData != null && mapData.sceneId == data.sceneId)
			{
				ApplyExploreAreaSwitchState(areaId);
				return;
			}
			ClearMap();
			InitMap(areaId);
			OptimizeNodeLoadingByViewport();
			CreateMapBG();
			ApplyExploreAreaSwitchState(areaId);
			TryShowMythicalPetExploreTip();
		}
	}

	private void ApplyExploreAreaSwitchState(int areaId)
	{
		HideExploreOverlayUi();
		SetAreaBlockOnlyMode(isOnlyShowAreaBlock: true);
		SetMapScale(0f, areaBlocksOnly: true);
		SetExplorationAreaMaskShown(isShown: true, areaId);
		FocusExploreArea(areaId);
		m_moduleMapExploreShow.Value = true;
		SetCloseExploreButtonVisible(visible: true);
	}

	private void EnsureMapExplorationDynamicModule()
	{
		if (moduleMapExplorationInfo == null && !m_IsMapExploreModuleLoading)
		{
			if (m_moduleMapExplorePanel == null)
			{
				MJLog.LogError("PageBigMap: moduleMapExplore LDynamicModule missing, skip ModuleMapExplorationInfo", ELogModule.UIMgr);
				return;
			}
			m_IsMapExploreModuleLoading = true;
			m_moduleMapExplorePanel.SetCurrentModule<ModuleMapExplorationInfo>(this, "ModuleMapExplorationInfo", "UI/Pages/Map/BigMap/ModuleMapExplorationInfo.prefab", ELPrefabLoadType.ForceSync, OnMapExplorationModuleReady);
		}
	}

	private void OnMapExplorationModuleReady(ModuleMapExplorationInfo module)
	{
		m_IsMapExploreModuleLoading = false;
		if (module != null)
		{
			moduleMapExplorationInfo = module;
			module.SetPageParent(this);
			if (m_IsMapExploreShown)
			{
				m_moduleMapExploreShow.Value = true;
				int mapExploreOverlayData = ((m_pendingExploreOverlayAreaId > 0) ? m_pendingExploreOverlayAreaId : GetCurrentExploreSubAreaId());
				m_pendingExploreOverlayAreaId = 0;
				module.SetMapExploreOverlayData(mapExploreOverlayData);
				TryPlayExploreOpenAnimationOnShown();
			}
		}
	}

	private void DisposeExplorationModuleAsset()
	{
	}

	private void InitMapExplore()
	{
		if (mapData == null)
		{
			return;
		}
		List<TDExplore> dataByMapId = TDExploreTable.GetDataByMapId(mapData.sceneId);
		bool flag = dataByMapId != null && dataByMapId.Count > 0;
		if (m_hasRightBtnShowSnapshot)
		{
			m_rightBtnExploreSnapshot = flag;
			SetRightBtnShow(isShow: false);
		}
		else
		{
			m_mapExploreEntry.Value = flag;
		}
		if (!flag)
		{
			return;
		}
		if (!flag)
		{
			m_rewardsOn.Value = false;
			m_finishOn.Value = false;
			m_processingOn.Value = true;
			m_process.Value = 0f;
			m_txtExploreLv.Value = TDWordsTable.Get("ui_explore_text_01", "lv1");
			return;
		}
		ExplorationMapInfoData explorationMapInfoData = ((_worldExploreStore != null) ? _worldExploreStore.GetExploreInfo(mapData.sceneId) : new ExplorationMapInfoData
		{
			mapId = mapData.sceneId,
			lv = 0,
			exp = 0,
			time = 0
		});
		int num = 1;
		int num2 = Mathf.Max(0, explorationMapInfoData.lv);
		m_txtExploreLv.Value = TDWordsTable.Get("ui_explore_text_01", $"lv{num2}");
		List<TDExploreMapReward> rewardsByMapId = TDExploreMapRewardTable.GetRewardsByMapId(mapData.sceneId);
		int num3 = ((rewardsByMapId != null && rewardsByMapId.Count > 0) ? rewardsByMapId.get_Item(rewardsByMapId.Count - 1).exploreLevel : 0);
		if (num3 > 0 && num2 >= num3)
		{
			num = 3;
		}
		else
		{
			int nextLevelUpExpByMapId = TDExploreMapRewardTable.GetNextLevelUpExpByMapId(mapData.sceneId, num2);
			if (nextLevelUpExpByMapId > 0)
			{
				m_process.Value = (float)explorationMapInfoData.exp / (float)nextLevelUpExpByMapId;
			}
		}
		List<int> list = new List<int>();
		if (rewardsByMapId != null)
		{
			foreach (TDExploreMapReward item in rewardsByMapId)
			{
				if (item.exploreLevel <= num2)
				{
					list.Add(item.id);
				}
			}
		}
		if (list.Count > 0)
		{
			WorldExploreStore worldExploreStore = _worldExploreStore;
			if (worldExploreStore != null && worldExploreStore.GetExploreHaveRewards(list, mapData.sceneId))
			{
				num = 2;
			}
		}
		m_rewardsOn.Value = num == 2;
		m_finishOn.Value = num == 3;
		m_processingOn.Value = num == 1;
	}

	private void SetExploreShown(bool isShown, int preferredAreaId = 0)
	{
		if (isShown && mapStatus == EMapStatus.KiboArena)
		{
			return;
		}
		bool isMapExploreShown = m_IsMapExploreShown;
		m_IsMapExploreShown = isShown;
		if (isMapExploreShown != isShown)
		{
			AudioManager.Play(isShown ? "Play_SFX_System_UI_General_RightPanel_Open" : "Play_SFX_System_UI_General_RightPanel_Close");
		}
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseBtnHidden("PageBigMap.Explore", isShown);
		RefreshGamepadCursorVisible();
		SetCloseExploreButtonVisible(isShown);
		RefreshGamepadInputActionBinding();
		if (!isShown)
		{
			m_pendingExploreOverlayAreaId = 0;
			m_moduleMapExploreShow.Value = false;
			SetExplorationAreaMaskShown(isShown: false);
			SetAreaBlockOnlyMode(isOnlyShowAreaBlock: false);
			RestoreExploreOverlayUi();
			RestoreExploreMapView();
			onDetailPanelShownChanged?.Invoke(obj: false);
			ClearExploreGamepadAreas();
			return;
		}
		CloseNodeDetailSidePanel();
		HideExploreOverlayUi();
		SaveExploreMapView();
		SetAreaBlockOnlyMode(isOnlyShowAreaBlock: true);
		SetMapScale(0f, areaBlocksOnly: true);
		int num = ResolveExploreOverlayAreaId(preferredAreaId);
		SetExplorationAreaMaskShown(isShown: true, num);
		FocusExploreArea(num);
		if (moduleMapExplorationInfo == null)
		{
			m_pendingExploreOverlayAreaId = num;
			EnsureMapExplorationDynamicModule();
			onDetailPanelShownChanged?.Invoke(obj: true);
		}
		else
		{
			m_moduleMapExploreShow.Value = true;
			moduleMapExplorationInfo.SetMapExploreOverlayData(num);
			onDetailPanelShownChanged?.Invoke(obj: true);
		}
	}

	private void ClearExploreGamepadAreas()
	{
		UIPageAreaStateMachine areaSm = UIPageAreaStateMachine.instance;
		RemoveExploreArea("AreaExplorationChooseMap");
		RemoveExploreArea("AreaExplorationNav");
		if (!areaSm.HasPageAreaInStack(name) && Azur.Gameplay.UI.UIManager.GetPageStatus(name) == EUIStatus.Showed && m_inputActionBinding != null && m_inputActionBinding.isActiveAndEnabled)
		{
			areaSm.PushArea(name, "Default");
		}
		if (areaSm.IsCurrentArea(name, "Default"))
		{
			RefreshGamepadInputActionBinding();
			RefreshBottomInfo();
		}
		void RemoveExploreArea(string areaName)
		{
			PageAreaState pageAreaState = areaSm.GetPageAreaState(name, areaName);
			if (pageAreaState != null && areaSm.Contains(pageAreaState))
			{
				areaSm.Remove(pageAreaState);
			}
		}
	}

	private int ResolveExploreOverlayAreaId(int preferredAreaId)
	{
		if (mapData == null)
		{
			return 0;
		}
		if (preferredAreaId > 0)
		{
			int defaultExploreSubAreaId = ModuleMapExplorationInfo.GetDefaultExploreSubAreaId(mapData.sceneId, preferredAreaId);
			if (defaultExploreSubAreaId > 0)
			{
				return defaultExploreSubAreaId;
			}
		}
		return GetCurrentExploreSubAreaId();
	}

	private void HideExploreOverlayUi()
	{
		SaveExploreOverlayUiSnapshot();
		if (m_moduleMapLv != null)
		{
			m_moduleMapLv.gameObject.SetActive(value: false);
		}
		Component component = m_onClickKiboArena.bindData.obj as Component;
		if (component != null)
		{
			component.gameObject.SetActive(value: false);
		}
		m_go_kiboBell.Value = false;
	}

	private void RestoreExploreOverlayUi()
	{
		if (m_hasExploreOverlayUiSnapshot)
		{
			if (m_moduleMapLv != null)
			{
				m_moduleMapLv.gameObject.SetActive(m_moduleMapLvVisibleSnapshot);
			}
			Component component = m_onClickKiboArena.bindData.obj as Component;
			if (component != null)
			{
				component.gameObject.SetActive(m_onClickKiboArenaVisibleSnapshot);
			}
			m_hasExploreOverlayUiSnapshot = false;
			RefreshKiboBell();
		}
	}

	private void SaveExploreOverlayUiSnapshot()
	{
		if (!m_hasExploreOverlayUiSnapshot)
		{
			if (m_moduleMapLv != null)
			{
				m_moduleMapLvVisibleSnapshot = m_moduleMapLv.gameObject.activeSelf;
			}
			Component component = m_onClickKiboArena.bindData.obj as Component;
			if (component != null)
			{
				m_onClickKiboArenaVisibleSnapshot = component.gameObject.activeSelf;
			}
			m_hasExploreOverlayUiSnapshot = true;
		}
	}

	private void SetCloseExploreButtonVisible(bool visible)
	{
		Component component = m_onClickCloseExploreModule.bindData.obj as Component;
		if (component != null)
		{
			component.gameObject.SetActive(value: false);
		}
	}

	private bool HandleExploreMapPanelClick(Gesture gesture)
	{
		if (!m_IsMapExploreShown || gesture == null)
		{
			return false;
		}
		if (IsExploreStackedOverlayPageOpen())
		{
			return false;
		}
		if (!IsClickOnMapContentLayer(gesture))
		{
			return false;
		}
		if (TryResolveExploreAreaBlockClick(gesture, out var num))
		{
			SelectExploreOverlayArea(num);
			return true;
		}
		PlayExploreCloseSequence();
		return true;
	}

	private static bool IsExploreStackedOverlayPageOpen()
	{
		for (int i = 0; i < ExploreStackedOverlayPages.Length; i++)
		{
			if (Azur.Gameplay.UI.UIManager.IsPageShowed(ExploreStackedOverlayPages[i]))
			{
				return true;
			}
		}
		return false;
	}

	private bool IsClickOnMapContentLayer(Gesture gesture)
	{
		if (gesture.go == null || m_imgMap == null)
		{
			return false;
		}
		Transform transform = gesture.go.transform;
		if (!(transform == m_imgMap))
		{
			return transform.IsChildOf(m_imgMap);
		}
		return true;
	}

	private bool TryResolveExploreAreaBlockClick(Gesture gesture, out int areaId)
	{
		areaId = 0;
		if (gesture.go == null || areaBlockDic == null || !areaBlockDic.TryGetValue("areaBlock", out var value))
		{
			return false;
		}
		Transform transform = gesture.go.transform;
		while (transform != null)
		{
			foreach (MapNodeBase item in value)
			{
				if (item is MapAreaBlockNode mapAreaBlockNode && !(mapAreaBlockNode.go == null) && !(transform != mapAreaBlockNode.go.transform))
				{
					if (mapAreaBlockNode.id <= 0 || !ModuleMapExplorationInfo.IsExploreSubAreaId(mapAreaBlockNode.id) || !MapExplorationProgressUtil.HasExploreConfig(mapAreaBlockNode.id))
					{
						return false;
					}
					areaId = mapAreaBlockNode.id;
					return true;
				}
			}
			if (m_imgMap != null && transform == m_imgMap)
			{
				break;
			}
			transform = transform.parent;
		}
		return false;
	}

	private void SetExplorationAreaMaskShown(bool isShown, int selectedAreaId = 0)
	{
		if (isShown)
		{
			SaveMapMaskNodeSnapshot();
			RefreshMapMaskNodeVisibility();
			if (m_mapMaskNode != null && HasExplorationAreaMaskToShow(selectedAreaId))
			{
				m_mapMaskNode.gameObject.SetActive(value: true);
			}
		}
		else
		{
			RestoreMapMaskNodeVisibility();
		}
		ApplyExplorationAreaLight(isShown, selectedAreaId);
	}

	private void ApplyExplorationAreaLight(bool isShown, int selectedAreaId)
	{
		if (!isShown)
		{
			m_explorationAreaLightFeature?.Hide();
		}
		else if (m_explorationAreaLightFeature != null)
		{
			if (!m_explorationAreaLightFeature.IsShown)
			{
				m_explorationAreaLightFeature.Show(selectedAreaId);
			}
			else
			{
				m_explorationAreaLightFeature.SwitchSelection(selectedAreaId);
			}
		}
	}

	private bool HasExplorationAreaMaskToShow(int selectedAreaId)
	{
		if (areaBlockDic == null || !areaBlockDic.TryGetValue("areaMask", out var value))
		{
			return false;
		}
		foreach (MapNodeBase item in value)
		{
			if (item is MapAreaMaskNode mapAreaMaskNode && mapAreaMaskNode.go != null && IsAreaMaskForArea(mapAreaMaskNode, selectedAreaId))
			{
				return true;
			}
		}
		return false;
	}

	private bool IsAreaMaskForArea(MapAreaMaskNode maskNode, int areaId)
	{
		if (maskNode != null && areaId > 0)
		{
			return maskNode.areaId == areaId;
		}
		return false;
	}

	private void SaveMapMaskNodeSnapshot()
	{
		if (!m_hasMapMaskNodeSnapshot && !(m_mapMaskNode == null))
		{
			m_mapMaskNodeVisibleSnapshot = m_mapMaskNode.gameObject.activeSelf;
			m_hasMapMaskNodeSnapshot = true;
		}
	}

	private void RestoreMapMaskNodeVisibility()
	{
		if (m_hasMapMaskNodeSnapshot && m_mapMaskNode != null)
		{
			m_mapMaskNode.gameObject.SetActive(m_mapMaskNodeVisibleSnapshot);
			m_hasMapMaskNodeSnapshot = false;
		}
		else
		{
			RefreshMapMaskNodeVisibility();
		}
	}

	public void FocusExploreArea(int areaId)
	{
		if (mapData == null || m_imgMap == null || areaId <= 0)
		{
			return;
		}
		TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(areaId, showErrorTips: false);
		if (data.rowOffset != 0)
		{
			List<float> list = data.enterFocusPoint;
			if (list == null || list.Count < 3)
			{
				list = data.areaPos;
			}
			if (list != null && list.Count >= 3)
			{
				FocusAreaCenter(new float[3]
				{
					list.get_Item(0),
					list.get_Item(1),
					list.get_Item(2)
				}, 0.3f);
			}
		}
	}

	private int GetCurrentExploreSubAreaId()
	{
		if (mapData == null)
		{
			return 0;
		}
		int preferredAreaId = 0;
		if (mapData.sceneId == AzurWorld.Instance.CurWorldId)
		{
			preferredAreaId = AzurWorld.areaManager.GetSubAreaId();
		}
		return ModuleMapExplorationInfo.GetDefaultExploreSubAreaId(mapData.sceneId, preferredAreaId);
	}

	private int GetExploreFocusAreaId()
	{
		return GetCurrentExploreSubAreaId();
	}

	private void SaveExploreMapView()
	{
		m_savedMapScaleBeforeExplore = mapScale;
		if (m_imgMap != null)
		{
			m_savedMapPositionBeforeExplore = m_imgMap.anchoredPosition;
			m_hasSavedMapPositionBeforeExplore = true;
		}
	}

	private void RestoreExploreMapView()
	{
		if (m_savedMapScaleBeforeExplore >= 0f)
		{
			SetMapScale(m_savedMapScaleBeforeExplore);
			m_savedMapScaleBeforeExplore = -1f;
		}
		if (m_hasSavedMapPositionBeforeExplore && !(m_imgMap == null) && mapData != null)
		{
			m_imgMap.anchoredPosition = mapData.ClampImgPos(m_savedMapPositionBeforeExplore);
			m_hasSavedMapPositionBeforeExplore = false;
		}
	}

	private int GetCurrentFirstWorldAreaId()
	{
		if (mapData == null)
		{
			return 0;
		}
		int sceneId = mapData.sceneId;
		int num = sceneId * 1000;
		List<int> allArea = TDWorldAreaTable.GetAllArea(sceneId);
		if (allArea == null)
		{
			return 0;
		}
		int num2 = int.MaxValue;
		foreach (int item in allArea)
		{
			if (item > num && item < num2)
			{
				num2 = item;
			}
		}
		if (num2 >= int.MaxValue)
		{
			return 0;
		}
		return num2;
	}

	private void RegisterGamepad()
	{
		_ = name;
		m_LastReachStatus = new MapBuilderData.ReachStatus();
		InputManager.AddAxisListener(InputManager.EInputAxisType.ECommonLStickMove, OnLStickMove);
		InputManager.AddSingleAxisListener(InputManager.EInputSingleAxisType.EBigMapInputZoomIn, OnZoomIn);
		InputManager.AddSingleAxisListener(InputManager.EInputSingleAxisType.EBigMapInputZoomOut, OnZoomOut);
		InputManager.AddKeyListener(EInputKeyType.EBigMapInputReturnToPlayer, OnReturnToPlayer);
		InputManager.AddKeyListener(EInputKeyType.ESubmit, OnSubmit);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		UIPageAreaStateMachine.instance.OnPostStateChange -= OnGamepadAreaStateChanged;
		UIPageAreaStateMachine.instance.OnPostStateChange += OnGamepadAreaStateChanged;
		SingletonMono<InputManager>.Instance.VirtualMouseInput.leftButtonAction.action.Disable();
	}

	private void UnregisterGamepad()
	{
		InputManager.RemoveAxisListener(InputManager.EInputAxisType.ECommonLStickMove, OnLStickMove);
		InputManager.RemoveSingleAxisListener(InputManager.EInputSingleAxisType.EBigMapInputZoomIn, OnZoomIn);
		InputManager.RemoveSingleAxisListener(InputManager.EInputSingleAxisType.EBigMapInputZoomOut, OnZoomOut);
		InputManager.RemoveKeyListener(EInputKeyType.EBigMapInputReturnToPlayer, OnReturnToPlayer);
		InputManager.RemoveKeyListener(EInputKeyType.ESubmit, OnSubmit);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		UIPageAreaStateMachine.instance.OnPostStateChange -= OnGamepadAreaStateChanged;
		SingletonMono<InputManager>.Instance.VirtualMouseInput.leftButtonAction.action.Enable();
	}

	private void BindGamepadComponents()
	{
		m_gamepadCursor = bind.GetComponent<RectTransform>("gamepadCursor");
		m_inputActionBinding = bind.GetComponent<UIInputActionBinding>("inputBinding");
	}

	private void OnLStickMove(Vector2 data)
	{
		if (CanGamepadInput())
		{
			m_MoveInput = -data;
		}
	}

	private void GamepadOnShow()
	{
		RefreshGamepadCursorVisible();
		m_CursorMoveSize = m_gamepadCursor.parent.GetComponent<RectTransform>().rect.size - m_gamepadCursor.rect.size;
	}

	private void GamepadUpdate(float deltaTime)
	{
		if ((bool)EventSystem.current && EventSystem.current.currentSelectedGameObject != null)
		{
			GameObject currentSelectedGameObject = EventSystem.current.currentSelectedGameObject;
			Selectable component = currentSelectedGameObject.GetComponent<Selectable>();
			if (component != null && component.navigation.mode == Navigation.Mode.None && currentSelectedGameObject.GetComponent<InputField>() == null && currentSelectedGameObject.GetComponent<TMP_InputField>() == null)
			{
				EventSystem.current.SetSelectedGameObject(null);
			}
		}
		if (!CanGamepadInput())
		{
			ClearInputs();
		}
		if (m_SubmitLockCnt < 2)
		{
			m_SubmitLockCnt++;
			return;
		}
		DoMove(deltaTime);
		DoZoom(deltaTime);
	}

	private void DoMove(float deltaTime)
	{
		if (!(m_MoveInput.sqrMagnitude < 0.0001f) && !isScaling)
		{
			CancelGmLongPress();
			GamepadMapMove(m_MoveInput * (deltaTime * 1000f));
		}
	}

	private void GamepadMapMoveAxis(float pos, float offset, float moveSize, bool reachPositive, bool reachNegative, out bool cursorMove, out float newPos, out float mapOffset)
	{
		float num = 0f - offset;
		cursorMove = false;
		if (reachPositive & reachNegative)
		{
			cursorMove = true;
		}
		else if (reachPositive)
		{
			if (pos > 0f || num > 0f)
			{
				cursorMove = true;
			}
		}
		else if (reachNegative)
		{
			if (pos < 0f || num < 0f)
			{
				cursorMove = true;
			}
		}
		else if ((pos < 0f && num > 0f) || (pos > 0f && num < 0f))
		{
			cursorMove = true;
		}
		newPos = 0f;
		mapOffset = 0f;
		if (cursorMove)
		{
			newPos = pos + num;
			float min = 0f;
			float max = 0f;
			if (reachPositive)
			{
				max = moveSize * 0.5f;
			}
			if (reachNegative)
			{
				min = (0f - moveSize) * 0.5f;
			}
			if (!reachPositive && !reachNegative)
			{
				if (num > 0f)
				{
					min = (0f - moveSize) * 0.5f;
				}
				else if (num < 0f)
				{
					max = moveSize * 0.5f;
				}
			}
			newPos = Mathf.Clamp(newPos, min, max);
		}
		else
		{
			mapOffset = offset;
		}
	}

	private void GamepadMapMove(Vector2 offset)
	{
		if (bMovingAnim || mapData == null || !m_imgMap)
		{
			return;
		}
		Vector2 anchoredPosition = m_gamepadCursor.anchoredPosition;
		GamepadMapMoveAxis(anchoredPosition.x, offset.x, m_CursorMoveSize.x, m_LastReachStatus.right, m_LastReachStatus.left, out var cursorMove, out var newPos, out var mapOffset);
		GamepadMapMoveAxis(anchoredPosition.y, offset.y, m_CursorMoveSize.y, m_LastReachStatus.up, m_LastReachStatus.down, out var cursorMove2, out var newPos2, out var mapOffset2);
		if (cursorMove | cursorMove2)
		{
			if (cursorMove)
			{
				anchoredPosition.x = newPos;
			}
			if (cursorMove2)
			{
				anchoredPosition.y = newPos2;
			}
			m_gamepadCursor.anchoredPosition = anchoredPosition;
		}
		Vector2 vector = m_imgMap.anchoredPosition;
		if (!cursorMove || !cursorMove2)
		{
			vector.x += mapOffset;
			vector.y += mapOffset2;
			vector = mapData.ClampImgPos(vector, ref m_LastReachStatus);
			m_imgMap.anchoredPosition = vector;
		}
		if (cursorMove & cursorMove2)
		{
			mapData.ClampImgPos(vector, ref m_LastReachStatus);
		}
	}

	private void DoZoom(float deltaTime)
	{
		if (!m_showMapInteractive.Value && !m_showClosePanelBtn.Value && !m_moduleMapExploreShow.Value && !IsFilterModuleOn())
		{
			float num = m_ZoomOutInput - m_ZoomInInput;
			if (!(Mathf.Abs(num) < 0.0001f))
			{
				mapScale += num * 0.6f * deltaTime;
				mapScale = math.clamp(mapScale, 0f, 1f);
				SetMapScale(mapScale);
			}
		}
	}

	private void OnZoomIn(float singleAxis)
	{
		if (CanGamepadInput())
		{
			m_ZoomInInput = singleAxis;
		}
	}

	private void OnZoomOut(float singleAxis)
	{
		if (CanGamepadInput())
		{
			m_ZoomOutInput = singleAxis;
		}
	}

	private void OnControlSchemeChange(Lens.Gameplay.Modules.BigWorld.BaseEventArgs param)
	{
		RefreshGamepadCursorVisible();
	}

	private void OnSubmit(bool isPress)
	{
		if ((isPress || InputManager.IsEnableGamePad) && CanGamepadInput())
		{
			Vector2 pos = CameraManager.uiCamera.WorldToScreenPoint(m_gamepadCursor.position);
			ScreenTouch.SimulateTouch(pos);
			TimerMgr.instance.Once((float _) =>
			{
				GamepadUtility.SimulateClick(pos);
			}, 0.016f);
			m_SubmitLockCnt = 0;
		}
	}

	private void ClearInputs()
	{
		m_MoveInput = Vector2.zero;
		m_ZoomInInput = 0f;
		m_ZoomOutInput = 0f;
	}

	private bool HandleGamepadBack()
	{
		bool flag = false;
		bool flag2 = false;
		if (m_IsMapExploreShown)
		{
			flag2 = onDetailModuleGamepadEscCallback();
			if (onDetailModuleGamepadEscCallback == null || !flag2)
			{
				SetExploreShown(isShown: false);
			}
			flag = true;
		}
		if (m_showMapInteractive.Value)
		{
			CloseInteractive();
			flag = true;
		}
		if (m_isMapPointPanelShown)
		{
			flag = true;
		}
		else if (m_isMapPointPanelDeleteShown)
		{
			flag = true;
		}
		else if (m_IsDetailPanelShown)
		{
			flag2 = onDetailModuleGamepadEscCallback();
			if (onDetailModuleGamepadEscCallback == null || !flag2)
			{
				OnClick_CloseNodeDetail();
			}
			flag = true;
		}
		m_onGamepadEsc?.Invoke();
		if (flag && !flag2)
		{
			RefreshBottomInfo();
		}
		return flag;
	}

	private bool CanGamepadInput()
	{
		return ((!m_IsDetailPanelShown & !m_IsMapExploreShown & (m_filterFeature == null || !m_filterFeature.isModuleOpened) & !m_IsCollectionShown & !m_isMapPointPanelShown & !m_isMapPointPanelDeleteShown & !m_showMapInteractive.Value) | m_isMapPointPanelDeleteChooseMode) & name.Equals(Azur.Gameplay.UI.UIManager.GetTopPage(EUIGroup.Stack)?.name) & (UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState && pageAreaState.areaName == "Default");
	}

	private void OnGamepadAreaStateChanged(TransitionReason reason)
	{
		if (reason != TransitionReason.Pushed && InputManager.IsEnableGamePad && (bool)m_inputActionBinding && m_inputActionBinding.isActiveAndEnabled && Azur.Gameplay.UI.UIManager.GetTopPage(EUIGroup.Stack) == this && UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState && !(pageAreaState.pageName != name) && !(pageAreaState.areaName != "Default"))
		{
			RefreshGamepadInputActionBinding();
		}
	}

	public void RefreshGamepadInputActionBinding()
	{
		if (!(UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState) || (!(pageAreaState.areaName != "Default") && !(pageAreaState.pageName != name)))
		{
			m_inputActionBinding.inputEnabled = CanGamepadInput() && !m_isMapPointPanelDeleteChooseMode;
			m_inputActionBinding.inputIconEnabled = m_inputActionBinding.inputEnabled;
		}
	}

	private void OnReturnToPlayer(bool isPress)
	{
		if (isPress && CanGamepadInput())
		{
			m_playerNodeFeature.FocusPlayerPos();
			Vector2 playerScreenPos = m_playerNodeFeature.GetPlayerScreenPos();
			RectTransformUtility.ScreenPointToLocalPointInRectangle(m_gamepadCursor.parent as RectTransform, playerScreenPos, CameraManager.uiCamera, out var localPoint);
			m_gamepadCursor.anchoredPosition = localPoint;
		}
	}

	public void RefreshBottomInfo()
	{
		m_bottomInfoGroupName = "GroupNormal";
		if (m_IsDetailPanelShown)
		{
			if (m_isMapPointPanelShown)
			{
				m_bottomInfoGroupName = "GroupAddMark";
			}
			else if (m_isMapPointPanelDeleteShown)
			{
				if (m_isMapPointPanelDeleteChooseMode)
				{
					m_bottomInfoGroupName = "GroupDeleteMarkMapMode";
				}
				else
				{
					m_bottomInfoGroupName = "GroupDeleteMarkListMode";
				}
			}
		}
		else if (!m_IsMapExploreShown)
		{
			BigMapFilterFeature filterFeature = m_filterFeature;
			if (filterFeature != null && filterFeature.isModuleOpened)
			{
				m_bottomInfoGroupName = (m_filterFeature.CheckIsCurrentCellChecked() ? "GroupFilterOff" : "GroupFilterOn");
			}
			else if (m_IsCollectionShown)
			{
				m_bottomInfoGroupName = "GroupCollection";
			}
			else if (m_IsCollectionTraceShown)
			{
				m_bottomInfoGroupName = "GroupNormalWithTrace";
			}
		}
		inputActionBinding.SetBottomCutsGroupInitName(m_bottomInfoGroupName, "Default", bDispatchEvent: true);
	}

	public void SetIsCollectionShown(bool isShown)
	{
		m_IsCollectionShown = isShown;
		RefreshGamepadInputActionBinding();
		RefreshBottomInfo();
	}

	public void SetIsCollectionTraceShown(bool isShown)
	{
		m_IsCollectionTraceShown = isShown;
		RefreshGamepadInputActionBinding();
		RefreshBottomInfo();
	}

	public void SetIsMapPointPanelShown(bool isShown)
	{
		m_isMapPointPanelShown = isShown;
		RefreshGamepadInputActionBinding();
		RefreshBottomInfo();
	}

	public void SetIsMapPointPanelDeleteShown(bool isShown)
	{
		m_isMapPointPanelDeleteShown = isShown;
		if (!isShown)
		{
			m_isMapPointPanelDeleteChooseMode = false;
		}
		RefreshGamepadInputActionBinding();
		RefreshBottomInfo();
	}

	public void RefreshGamepadCursorVisible()
	{
		m_gamepadCursor.gameObject.SetActive(InputManager.IsEnableGamePad && !m_IsMapExploreShown);
	}

	public void AddOnGamepadEscHandler(Action callback)
	{
		m_onGamepadEsc = (Action)System.Delegate.Combine(m_onGamepadEsc, callback);
	}

	public void DeleteOnGamepadEscHandler(Action callback = null)
	{
		if (callback != null)
		{
			m_onGamepadEsc = (Action)System.Delegate.Remove(m_onGamepadEsc, callback);
		}
		else
		{
			m_onGamepadEsc = null;
		}
	}

	private static bool IsCtrlKeyPressed()
	{
		if (!Input.GetKey(KeyCode.LeftControl))
		{
			return Input.GetKey(KeyCode.RightControl);
		}
		return true;
	}

	private void InitBigMapInputOnCreated()
	{
		_debugActions = GetOrRequireDebugActions();
		if (PlayerPrefsUtility.HasKey("gm_bigmap_pinch_speed"))
		{
			s_bigMapPinchSpeedOverride = Mathf.Clamp(PlayerPrefsUtility.GetFloat("gm_bigmap_pinch_speed", 0.8f, forceNoEncrypt: true), 0f, 10f);
		}
	}

	public static float GetBigMapPinchSpeed()
	{
		if (!(s_bigMapPinchSpeedOverride >= 0f))
		{
			return 0.8f;
		}
		return s_bigMapPinchSpeedOverride;
	}

	public static void SetBigMapPinchSpeed(float speed, bool save = true)
	{
		s_bigMapPinchSpeedOverride = Mathf.Clamp(speed, 0f, 10f);
		if (save)
		{
			PlayerPrefsUtility.SetFloat("gm_bigmap_pinch_speed", s_bigMapPinchSpeedOverride, forceNoEncrypt: true);
		}
	}

	private bool IsMapPointTeleportEnabled()
	{
		if (_debugActions == null)
		{
			_debugActions = GetOrRequireDebugActions();
		}
		if (_debugActions == null)
		{
			return false;
		}
		try
		{
			return _debugActions.Get<bool>("enableMapPointTeleport");
		}
		catch
		{
			return false;
		}
	}

	private static LuaTable GetOrRequireDebugActions()
	{
		try
		{
			LuaEnv luaEnv = LuaManager.GetLuaEnv();
			if (luaEnv == null)
			{
				return null;
			}
			LuaTable luaTable = (luaEnv.Global.Get<LuaTable>("package")?.Get<LuaTable>("loaded"))?.Get<LuaTable>("debug.debugActions");
			if (luaTable != null)
			{
				return luaTable;
			}
			LuaFunction luaFunction = luaEnv.Global.Get<LuaFunction>("require");
			if (luaFunction == null)
			{
				return null;
			}
			object[] array = luaFunction.Call("debug.debugActions");
			if (array != null && array.Length != 0)
			{
				return array[0] as LuaTable;
			}
		}
		catch
		{
		}
		return null;
	}

	private void MouseScrollWheelHandle(float dv)
	{
		if (!m_showMapInteractive.Value && !m_showClosePanelBtn.Value && !m_moduleMapExploreShow.Value && !IsFilterModuleOn() && IsMapContentAtPosition(Input.mousePosition))
		{
			mapScale += ((dv > 0f) ? 0.05f : ((dv < 0f) ? (-0.05f) : 0f));
			mapScale = math.clamp(mapScale, 0f, 1f);
			SetMapScale(mapScale);
		}
	}

	private bool IsMapContentAtPosition(Vector2 position)
	{
		GameObject firstUIElement = ScreenTouch.instance.center.GetFirstUIElement(position, out var isOverScrollView);
		if (isOverScrollView || firstUIElement == null)
		{
			return false;
		}
		Transform transform = firstUIElement.transform;
		if (!(transform == m_imgMap))
		{
			return transform.IsChildOf(m_imgMap);
		}
		return true;
	}

	private void RegisterBigMapMouseScroll()
	{
		if (!AppConfigManager.IsMobilePlatformForUI)
		{
			InputManager.AddSingleAxisListener(InputManager.EInputSingleAxisType.EMainMouseScroll, MouseScrollWheelHandle);
		}
	}

	private void UnregisterBigMapMouseScroll()
	{
		if (!AppConfigManager.IsMobilePlatformForUI)
		{
			InputManager.RemoveSingleAxisListener(InputManager.EInputSingleAxisType.EMainMouseScroll, MouseScrollWheelHandle);
		}
	}

	private void RegisterBigMapShortcutInput()
	{
		InputManager.AddKeyListener(EInputKeyType.EMainOpenMap, OnMainOpenMapClose);
	}

	private void UnregisterBigMapShortcutInput()
	{
		InputManager.RemoveKeyListener(EInputKeyType.EMainOpenMap, OnMainOpenMapClose);
	}

	private void OnMainOpenMapClose(bool isPress)
	{
		if (isPress)
		{
			OnEsc();
		}
	}

	private void RegisterTouch()
	{
		ScreenTouch.OnUI_Click += on_clickHandle;
		ScreenTouch.OnUI_Touch += onUI_touchHandle;
		ScreenTouch.OnUI_TouchEnd += onUI_touchEndHandle;
		ScreenTouch.OnUI_DragStart += onUI_dragStartHandle;
		ScreenTouch.OnUI_Drag += onUI_dragHandle;
		ScreenTouch.OnUI_DragEnd += onUI_dragEndHandle;
	}

	private void UnRegisterTouch()
	{
		ResetNativeMapPinch();
		ScreenTouch.OnUI_Click -= on_clickHandle;
		ScreenTouch.OnUI_Touch -= onUI_touchHandle;
		ScreenTouch.OnUI_TouchEnd -= onUI_touchEndHandle;
		ScreenTouch.OnUI_DragStart -= onUI_dragStartHandle;
		ScreenTouch.OnUI_Drag -= onUI_dragHandle;
		ScreenTouch.OnUI_DragEnd -= onUI_dragEndHandle;
	}

	private void onUI_touchHandle(Gesture gesture)
	{
		if (AppConfigManager.IsPcPlatformForUI || m_data.openMode == WorldConst.EPagBigMapOpenMode.UnlockHomeArea || mapPointDelete != null || !IsMapPointTeleportEnabled() || gesture == null || gesture.go != m_imgMap.gameObject)
		{
			return;
		}
		if (isScaling)
		{
			CancelGmLongPress();
			return;
		}
		m_gmLongPressPending = true;
		m_gmLongPressConsumed = false;
		m_gmLongPressScreenPos = gesture.position;
		m_gmLongPressToken++;
		int token = m_gmLongPressToken;
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("position", gesture.position);
		luaTable.Set("radius", gesture.radius);
		if (m_Timer.FindTimer("gm_bigmap_point_teleport_long_press"))
		{
			return;
		}
		m_Timer.AddTimer("gm_bigmap_point_teleport_long_press", (float _) =>
		{
			if (m_gmLongPressPending && token == m_gmLongPressToken)
			{
				m_gmLongPressPending = false;
				GetGmPointTeleport();
			}
		}, 3f);
	}

	private void GetGmPointTeleport()
	{
		if (GmPointTeleport(m_gmLongPressScreenPos))
		{
			m_gmLongPressConsumed = true;
		}
	}

	private void onUI_touchEndHandle(Gesture gesture)
	{
		CancelGmLongPress();
	}

	private void CancelGmLongPress()
	{
		bool num = m_Timer != null && m_Timer.FindTimer("gm_bigmap_point_teleport_long_press");
		m_gmLongPressPending = false;
		if (num)
		{
			m_Timer.RemoveTimer("gm_bigmap_point_teleport_long_press");
		}
	}

	private void onUI_dragStartHandle(Gesture gesture)
	{
		CancelGmLongPress();
		if (gesture.go == null)
		{
			return;
		}
		if (!(gesture.go == m_imgMap.gameObject) && !(gesture.go.GetComponent<LMaskImage>() != null))
		{
			isDragInMapPos = false;
			return;
		}
		if (m_showMapInteractive.Value)
		{
			CloseInteractive();
		}
		isDragInMapPos = true;
	}

	private void onUI_dragHandle(Gesture gesture)
	{
		if (isScaling)
		{
			return;
		}
		CancelGmLongPress();
		if (gesture.go == null)
		{
			return;
		}
		if (!(gesture.go == m_imgMap.gameObject) && !(gesture.go.GetComponent<LMaskImage>() != null))
		{
			isDragInMapPos = false;
		}
		else if (isDragInMapPos)
		{
			Vector2 deltaPosition = gesture.deltaPosition;
			SetMapPosition(deltaPosition);
			if (_moduleMapPoint != null)
			{
				_moduleMapPoint.OnMapDrag();
			}
		}
	}

	private void onUI_dragEndHandle(Gesture gesture)
	{
		CancelGmLongPress();
		if (!(gesture.go == null))
		{
			if (gesture.go == m_imgMap.gameObject)
			{
				_ = 1;
			}
			else
				_ = gesture.go.GetComponent<LMaskImage>() != null;
			isDragInMapPos = false;
		}
	}

	private void UpdateNativeMapPinch()
	{
		if (AppConfigManager.IsPcPlatformForUI)
		{
			ResetNativeMapPinch();
			return;
		}
		if (Input.touchCount < 2 || mapData == null || m_imgMap == null || m_mapShowRect == null)
		{
			ResetNativeMapPinch();
			return;
		}
		Touch touch = Input.GetTouch(0);
		Touch touch2 = Input.GetTouch(1);
		if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled || touch2.phase == TouchPhase.Ended || touch2.phase == TouchPhase.Canceled)
		{
			ResetNativeMapPinch();
			return;
		}
		Vector2 position = touch.position;
		Vector2 position2 = touch2.position;
		bool flag = RectTransformUtility.RectangleContainsScreenPoint(m_mapShowRect, position, CameraManager.uiCamera);
		bool flag2 = RectTransformUtility.RectangleContainsScreenPoint(m_mapShowRect, position2, CameraManager.uiCamera);
		if (!flag || !flag2)
		{
			ResetNativeMapPinch();
			return;
		}
		if (!IsMapContentAtPosition(position) || !IsMapContentAtPosition(position2))
		{
			ResetNativeMapPinch();
			return;
		}
		if (m_showMapInteractive.Value || m_showClosePanelBtn.Value || m_moduleMapExploreShow.Value || IsFilterModuleOn())
		{
			ResetNativeMapPinch();
			return;
		}
		CancelGmLongPress();
		float num = Vector2.Distance(position, position2);
		if (!m_nativeMapPinchActive || touch.phase == TouchPhase.Began || touch2.phase == TouchPhase.Began)
		{
			m_nativeMapPinchActive = true;
			m_nativeMapPinchDistance = num;
			isScaling = true;
			return;
		}
		float num2 = num - m_nativeMapPinchDistance;
		m_nativeMapPinchDistance = num;
		if (!Mathf.Approximately(num2, 0f))
		{
			float num3 = Mathf.Max(1f, Mathf.Min(Screen.width, Screen.height));
			float bigMapPinchSpeed = GetBigMapPinchSpeed();
			mapScale = math.clamp(mapScale + num2 * bigMapPinchSpeed / num3, 0f, 1f);
			SetMapScale(mapScale);
		}
	}

	private void ResetNativeMapPinch()
	{
		if (m_nativeMapPinchActive)
		{
			m_nativeMapPinchActive = false;
			m_nativeMapPinchDistance = 0f;
			isScaling = false;
		}
	}

	private void on_clickHandle(Gesture gesture)
	{
		if (isScaling || m_data.openMode == WorldConst.EPagBigMapOpenMode.UnlockHomeArea)
		{
			return;
		}
		if (mapPointDelete != null)
		{
			if (gesture != null && m_imgMap != null && gesture.go == m_imgMap.gameObject)
			{
				CloseBatchDelete();
			}
			return;
		}
		if (m_showMapInteractive.Value)
		{
			if (gesture != null && IsClickOnMapContentLayer(gesture) && !InputManager.IsEnableGamePad)
			{
				CloseInteractive();
			}
			return;
		}
		if (gesture.go != m_imgMap.gameObject)
		{
			HandleExploreMapPanelClick(gesture);
			return;
		}
		BigMapNodeLayerFeature nodeLayerFeature = m_nodeLayerFeature;
		if (nodeLayerFeature != null && nodeLayerFeature.IsAreaBlockOnlyMode)
		{
			HandleExploreMapPanelClick(gesture);
		}
		else if (m_gmLongPressConsumed)
		{
			m_gmLongPressConsumed = false;
		}
		else if (AppConfigManager.IsPcPlatformForUI && IsMapPointTeleportEnabled() && IsCtrlKeyPressed())
		{
			GmPointTeleport(gesture.position);
		}
		else
		{
			ChoiceCustomMark(gesture.position);
		}
	}

	private bool GmPointTeleport(Vector2 position)
	{
		if (!IsMapPointTeleportEnabled())
		{
			return false;
		}
		if (m_imgMap == null || mapData == null)
		{
			return false;
		}
		RectTransformUtility.ScreenPointToLocalPointInRectangle(m_imgMap, position, CameraManager.uiCamera, out var localPoint);
		Vector2 vector = localPoint;
		Vector3 vector2 = mapData.LocalToWorld(vector);
		vector2.y = 0f;
		TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(mapData.m_areaId);
		float num = ((data != null) ? data.height : 0f);
		if (!NavMeshManager.VerticalSamplePosition(vector2 + new Vector3(0f, num, 0f), out var hitPosition, -1, (int)(num * 20f), 0.05f))
		{
			Vector3 mainControlPosition = AzurWorld.playerMgr.myPlayerData.mainControlPosition;
			hitPosition = vector2;
			hitPosition.y = mainControlPosition.y;
		}
		Vector3 vector3 = hitPosition;
		GMCommand gMCommand = new GMCommand
		{
			command = Encoding.UTF8.GetBytes("SameMapTeleport")
		};
		gMCommand.args.Add(Encoding.UTF8.GetBytes((vector3.x * 100f).ToString()));
		gMCommand.args.Add(Encoding.UTF8.GetBytes((vector3.y * 100f).ToString()));
		gMCommand.args.Add(Encoding.UTF8.GetBytes((vector3.z * 100f).ToString()));
		NetManager.SendMessage(CSProtoIDType.CSProtoGMCommand, gMCommand);
		return true;
	}

	private void ReleaseMapInteractItemDataList()
	{
		if (m_mapInteractItemDataList != null && m_mapInteractItemDataList.Count != 0)
		{
			for (int i = 0; i < m_mapInteractItemDataList.Count; i++)
			{
				ClassManager.Free(m_mapInteractItemDataList.get_Item(i));
			}
			m_mapInteractItemDataList.Clear();
		}
	}

	private void BindMapInteractiveComponents()
	{
		m_showMapInteractive = new GameObjectBinderWrapBool("showMapInteractive", bind);
		m_moduleMapInteractiveRoot = bind.Get<LDynamicModule>("moduleMapInteractiveRoot");
		m_moduleMapInteractiveRoot.isTileChildeNode = false;
		m_moduleMapInteractiveRoot.forceUseUnload = true;
	}

	private void RegisterMapInteractiveModule()
	{
		m_moduleMapInteractiveRoot.AddToggleModuleDef("moduleCommonInteract", "UI/CommonModules/Interact/ModuleCommonInteract");
	}

	private void CheckSurroundingNodes(MapNodeBase mapNode, bool needCheckMask)
	{
		if (mapPointDelete != null || mapData == null || m_mapShowRect == null || mapNode.trans == null)
		{
			return;
		}
		if (_mapStatus == EMapStatus.KiboArena)
		{
			TriggerMapNode(mapNode);
			return;
		}
		int sceneId = mapData.sceneId;
		if (needCheckMask)
		{
			List<TDWorldFilterMark> listDataBySceneId = TDWorldFilterMarkTable.GetListDataBySceneId(sceneId, 2);
			Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
			if (listDataBySceneId != null && listDataBySceneId.Count > 0)
			{
				foreach (TDWorldFilterMark item in listDataBySceneId)
				{
					int posId = item.posId;
					bool value = _sceneStore.DoFunc<int, bool>("getPointIsUnlock", posId);
					int worldId = item.worldId;
					int worldmapId = item.worldmapId;
					int itemAreaId = AzurWorld.WorldMapMgr.GetItemAreaId(worldId, worldmapId);
					dictionary.set_Item(itemAreaId, value);
				}
			}
			int num = -1;
			num = ((mapNode.GetWorldMapId() == int.MinValue) ? AzurWorld.WorldMapMgr.GetItemAreaIdWithPos(sceneId, mapNode.configPos) : AzurWorld.WorldMapMgr.GetItemAreaId(sceneId, mapNode.GetWorldMapId()));
			if (dictionary.ContainsKey(num) && !dictionary.get_Item(num))
			{
				TriggerMapNode(mapNode);
				return;
			}
		}
		Vector2 nodeScreenPos = mapNode.GetNodeScreenPos(m_mapShowRect);
		List<MapNodeBase> list = new List<MapNodeBase>();
		if (nodeDic != null)
		{
			foreach (KeyValuePair<mapSievingType, List<MapNodeBase>> item2 in nodeDic)
			{
				foreach (MapNodeBase item3 in item2.Value)
				{
					if (item3.trans == null || (item3.id == mapNode.id && item3.type == mapNode.type))
					{
						continue;
					}
					Vector2 nodeScreenPos2 = item3.GetNodeScreenPos(m_mapShowRect);
					if (nodeScreenPos2 != Vector2.negativeInfinity)
					{
						float num2 = nodeScreenPos.x - nodeScreenPos2.x;
						float num3 = nodeScreenPos.y - nodeScreenPos2.y;
						if (num2 * num2 + num3 * num3 <= 4225f && item3.CheckShow(mapData))
						{
							list.Add(item3);
						}
					}
				}
			}
		}
		List<InteractionCustomMark> list2 = new List<InteractionCustomMark>();
		if (_moduleMapPoint != null)
		{
			List<InteractionCustomMark> list3 = _moduleMapPoint.CheckStaticNodeRange(nodeScreenPos, m_mapShowRect);
			if (list3 != null)
			{
				list2 = list3;
			}
		}
		if (list.Count == 0 && list2.Count == 0)
		{
			TriggerMapNode(mapNode);
			return;
		}
		List<NodeInteractionData> list4 = new List<NodeInteractionData>();
		foreach (MapNodeBase v in list)
		{
			list4.Add(new NodeInteractionData
			{
				type = v.type,
				nodeData = v,
				onClick = () =>
				{
					CloseInteractive();
					TriggerMapNode(v);
				}
			});
		}
		foreach (InteractionCustomMark item4 in list2)
		{
			uint capturedGuid = item4.guid;
			int capturedMarkId = item4.markId;
			int type = item4.type;
			list4.Add(new NodeInteractionData
			{
				type = type,
				nodeData = item4,
				onClick = () =>
				{
					CloseInteractive();
					if (_moduleMapPoint != null)
					{
						_moduleMapPoint.RefreshChoosePoint(capturedGuid, capturedMarkId);
					}
					SetMarkPanelPos(isNew: false, capturedGuid, capturedMarkId);
				}
			});
		}
		SortNodeLayer(list4);
		list4.Insert(0, new NodeInteractionData
		{
			type = mapNode.type,
			nodeData = mapNode,
			onClick = () =>
			{
				CloseInteractive();
				TriggerMapNode(mapNode);
			}
		});
		FocusMapOnMapShowLocalPoint(nodeScreenPos);
		SetCurStaticNode(mapNode, skipMapPan: true);
		SetInteractiveShown(isShown: true);
		RefreshInteractive(list4);
	}

	private void SortNodeLayer(List<NodeInteractionData> nodeList)
	{
		nodeList.Sort((NodeInteractionData a, NodeInteractionData b) =>
		{
			TDWorldFilter data = TDBaseTable<TDWorldFilterTable, TDWorldFilter, int>.GetData(a.type);
			TDWorldFilter data2 = TDBaseTable<TDWorldFilterTable, TDWorldFilter, int>.GetData(b.type);
			if (data != null && data2 != null)
			{
				int sort = data.sort;
				return data2.sort.CompareTo(sort);
			}
			return (data == null) ? 1 : (-1);
		});
	}

	private InteractItemData BuildMapInteractItemData(NodeInteractionData data)
	{
		InteractItemData interactItemData = ClassManager.Get<InteractItemData>();
		if (data == null)
		{
			interactItemData.noReddot = true;
			return interactItemData;
		}
		if (data.nodeData is InteractionCustomMark interactionCustomMark)
		{
			interactItemData.txt_content = interactionCustomMark.notes ?? string.Empty;
			interactItemData.icon = interactionCustomMark.icon ?? string.Empty;
			interactItemData.noReddot = true;
			return interactItemData;
		}
		if (data.nodeData is MapNodeBase { name: var empty } mapNodeBase)
		{
			if (empty == null)
			{
				empty = string.Empty;
			}
			string txt_content = empty;
			string icon = mapNodeBase.iconPath ?? string.Empty;
			bool flag = data.type == 11;
			bool flag2 = data.type == 96;
			bool flag3 = data.type == 26;
			bool num = flag | flag2 | flag3;
			bool flag4 = (num ? (!AzurWorld.MapMgr.IsUnLockBossNodeByID(mapNodeBase.id)) : (!mapNodeBase.isUnLock));
			if (num & flag4)
			{
				int key = 9701;
				if (flag2)
				{
					key = 9702;
				}
				else if (flag3)
				{
					key = 9800;
				}
				TDWorldFilterMark data2 = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(key);
				if (data2 != null)
				{
					txt_content = data2.name.value;
					if (data2.mapMaskIcon != null && data2.mapMaskIcon.Length != 0 && !string.IsNullOrEmpty(data2.mapMaskIcon[0]))
					{
						icon = data2.mapMaskIcon[0];
					}
					else if (data2.icon != null && data2.icon.Length != 0)
					{
						icon = data2.icon[0];
					}
				}
			}
			interactItemData.txt_content = txt_content;
			interactItemData.icon = icon;
			interactItemData.bLock = flag4;
			interactItemData.allowClickWhenLocked = true;
			interactItemData.noReddot = true;
			return interactItemData;
		}
		interactItemData.noReddot = true;
		return interactItemData;
	}

	private void RefreshInteractive(List<NodeInteractionData> datas)
	{
		ReleaseMapInteractItemDataList();
		if (m_mapInteractItemDataList == null)
		{
			m_mapInteractItemDataList = new List<InteractItemData>();
		}
		List<InteractItemData> interactDatas = m_mapInteractItemDataList;
		if (datas != null)
		{
			for (int i = 0; i < datas.Count; i++)
			{
				InteractItemData item = BuildMapInteractItemData(datas.get_Item(i));
				interactDatas.Add(item);
			}
		}
		m_moduleMapInteractiveRoot.SetCurrentModuleByKey(this, "moduleCommonInteract", ELPrefabLoadType.ForceSync, (ModuleCommonInteract module) =>
		{
			module?.setData(3, 0, interactDatas, (int index) =>
			{
				if (datas != null && index >= 0 && index < datas.Count)
				{
					datas.get_Item(index)?.onClick?.Invoke();
				}
			});
		});
	}

	private void SetInteractiveShown(bool isShown)
	{
		m_showMapInteractive.Value = isShown;
		RefreshGamepadInputActionBinding();
	}

	private void CloseInteractive()
	{
		HideInteractive();
		SetInteractiveShown(isShown: false);
		if (m_data.nodeType != mapSievingType.none)
		{
			HideChooseNode();
			m_data.nodeType = mapSievingType.none;
		}
		else if (_moduleMapPoint != null)
		{
			_moduleMapPoint.RefreshAllPoints();
		}
	}

	public void CheckSelfPointSurroundingNodes(Vector2 uiPos, List<InteractionCustomMark> surroundingSelfNodes, InteractionCustomMark curSelfNode)
	{
		if (mapPointDelete != null)
		{
			mapPointDelete.ToggleSeletedNode((int)curSelfNode.guid);
			return;
		}
		Vector2 localInMapShowRect = uiPos;
		List<MapNodeBase> list = new List<MapNodeBase>();
		foreach (KeyValuePair<mapSievingType, List<MapNodeBase>> item in nodeDic)
		{
			foreach (MapNodeBase item2 in item.Value)
			{
				Vector2 nodeScreenPos = item2.GetNodeScreenPos(m_mapShowRect);
				if (nodeScreenPos != Vector2.negativeInfinity)
				{
					float num = localInMapShowRect.x - nodeScreenPos.x;
					float num2 = localInMapShowRect.y - nodeScreenPos.y;
					if (num * num + num2 * num2 <= 4225f)
					{
						list.Add(item2);
					}
				}
			}
		}
		if (list.Count == 0 && surroundingSelfNodes.Count == 0)
		{
			uint guid = curSelfNode.guid;
			int markId = curSelfNode.markId;
			SetMarkPanelPos(isNew: false, guid, markId);
			return;
		}
		FocusMapOnMapShowLocalPoint(localInMapShowRect);
		List<NodeInteractionData> list2 = new List<NodeInteractionData>();
		foreach (MapNodeBase v in list)
		{
			list2.Add(new NodeInteractionData
			{
				type = v.type,
				nodeData = v,
				onClick = () =>
				{
					CloseInteractive();
					TriggerMapNode(v);
				}
			});
		}
		foreach (InteractionCustomMark surroundingSelfNode in surroundingSelfNodes)
		{
			uint guid2 = surroundingSelfNode.guid;
			int markId2 = surroundingSelfNode.markId;
			int type = surroundingSelfNode.type;
			uint capturedGuid = guid2;
			int capturedMarkId = markId2;
			list2.Add(new NodeInteractionData
			{
				type = type,
				nodeData = surroundingSelfNode,
				onClick = () =>
				{
					CloseInteractive();
					_moduleMapPoint?.RefreshChoosePoint(capturedGuid, capturedMarkId);
					SetMarkPanelPos(isNew: false, capturedGuid, capturedMarkId);
				}
			});
		}
		SortNodeLayer(list2);
		uint guid3 = curSelfNode.guid;
		int markId3 = curSelfNode.markId;
		int type2 = curSelfNode.type;
		uint capturedCurGuid = guid3;
		int capturedCurMarkId = markId3;
		list2.Insert(0, new NodeInteractionData
		{
			type = type2,
			nodeData = curSelfNode,
			onClick = () =>
			{
				CloseInteractive();
				_moduleMapPoint?.RefreshChoosePoint(capturedCurGuid, capturedCurMarkId);
				SetMarkPanelPos(isNew: false, capturedCurGuid, capturedCurMarkId);
			}
		});
		SetInteractiveShown(isShown: true);
		RefreshInteractive(list2);
	}

	private void HideInteractive()
	{
		ReleaseMapInteractItemDataList();
		m_moduleMapInteractiveRoot.SetCurrentModule(null);
	}

	private void RequestKiboEggMapNodesForCurrentMap(Action onCompleted = null)
	{
		if (mapData == null)
		{
			return;
		}
		int sceneId = mapData.sceneId;
		int syncSerial = ++m_kiboEggBigMapSyncSerial;
		StoreManager.GetStore<MapStore>().SyncKiboEggMapNodesForSceneAsync(sceneId, () =>
		{
			if (mapData != null && mapData.sceneId == sceneId && syncSerial == m_kiboEggBigMapSyncSerial)
			{
				onCompleted?.Invoke();
			}
		});
	}

	public void SwitchToManyKiboAppearScene(int worldAreaId, int sceneId)
	{
		if (mapData.sceneId != sceneId)
		{
			m_autoFocusedManyKiboWorldMapId = 0;
			RebuildMapForArea(worldAreaId);
		}
	}

	private void SelectManyKiboAppearNode(int worldMapId)
	{
		m_pendingManyKiboWorldMapId = worldMapId;
		RefreshManyKiboAppearView();
	}

	private void BindManyKiboAreaEvents()
	{
		EventAdapter<EKiboAreaEvent>.instance.Listen(EKiboAreaEvent.syncKiboAreaData, OnKiboAreaServerDataChanged);
		EventAdapter<EKiboAreaEvent>.instance.Listen(EKiboAreaEvent.massKiboIncrementalModify, OnMassKiboIncrementalModify);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshManyKiboAppear, OnEventRefreshManyKiboAppear);
	}

	private void UnbindManyKiboAreaEvents()
	{
		EventAdapter<EKiboAreaEvent>.instance.Cancel(EKiboAreaEvent.syncKiboAreaData, OnKiboAreaServerDataChanged);
		EventAdapter<EKiboAreaEvent>.instance.Cancel(EKiboAreaEvent.massKiboIncrementalModify, OnMassKiboIncrementalModify);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshManyKiboAppear, OnEventRefreshManyKiboAppear);
		m_autoFocusedManyKiboWorldMapId = 0;
		m_pendingManyKiboWorldMapId = 0;
	}

	private void OnEventRefreshManyKiboAppear(EMapStoreEvent id, VarList args)
	{
		RefreshManyKiboAppearView();
	}

	private void OnKiboAreaServerDataChanged(EKiboAreaEvent eventId, VarList args)
	{
		if (mapData != null)
		{
			RequestManyKiboAppearForCurrentMap();
		}
	}

	private void OnMassKiboIncrementalModify(EKiboAreaEvent eventId, VarList args)
	{
		if (mapData == null)
		{
			return;
		}
		int worldMapId = args.GetInt(0);
		if (AzurWorld.KiboAreaManager.GetKiboAreaData(mapData.sceneId, worldMapId) != null)
		{
			RequestManyKiboAppearForCurrentMap(() =>
			{
				SelectManyKiboAppearNode(worldMapId);
			});
		}
	}

	private void RefreshManyKiboAppearView()
	{
		TryShowManyKiboTips();
		RefreshManyKiboAppearNodes();
		RefreshKiboBell();
	}

	private void RequestManyKiboAppearForCurrentMap(Action onCompleted = null)
	{
		if (mapData == null)
		{
			return;
		}
		int sceneId = mapData.sceneId;
		int syncSerial = ++m_manyKiboBigMapSyncSerial;
		StoreManager.GetStore<MapStore>().SyncManyKiboAppearForSceneAsync(sceneId, () =>
		{
			if (mapData != null && mapData.sceneId == sceneId && syncSerial == m_manyKiboBigMapSyncSerial)
			{
				onCompleted?.Invoke();
			}
		});
	}

	private void TryShowManyKiboTips()
	{
		if (mapData == null)
		{
			return;
		}
		MapStore store = StoreManager.GetStore<MapStore>();
		store.RemoveExpiredManyKiboAppears();
		ManyKiboAppearData activeManyKiboAppear = store.GetActiveManyKiboAppear(mapData.sceneId);
		if (activeManyKiboAppear == null)
		{
			SetManyKiboTipsVisible(visible: false);
			RefreshKiboBell();
			return;
		}
		ManyKiboAppear value = m_manyKiboTips.Value;
		if (value != null)
		{
			value.SetDataContent(activeManyKiboAppear);
			SetManyKiboTipsVisible(visible: true);
			RefreshKiboBell();
		}
	}

	private void RefreshManyKiboTipsOnUpdate()
	{
		if (mapData != null && isShowed && StoreManager.GetStore<MapStore>().GetActiveManyKiboAppear(mapData.sceneId) == null)
		{
			SetManyKiboTipsVisible(visible: false);
			RefreshKiboBell();
		}
	}

	private void BindKiboBellActions()
	{
		m_onClickkiboBell.Add = OnClickKiboBell;
	}

	private void OnClickKiboBell()
	{
		Azur.Gameplay.UI.UIManager.Open("pageManyKiboAppear");
	}

	private bool ShouldShowKiboBell()
	{
		return false;
	}

	private void RefreshKiboBell()
	{
		m_go_kiboBell.Value = !m_IsMapExploreShown && mapStatus != EMapStatus.KiboArena && ShouldShowKiboBell();
	}

	private void RefreshManyKiboAppearNodes()
	{
		if (mapData == null || nodeDic == null || m_entityNode == null)
		{
			return;
		}
		ClearNode(mapSievingType.manyKiboAppear);
		List<MapNodeBase> list = AzurWorld.MapMgr.GetMapNodeListByType(mapData.sceneId, mapSievingType.manyKiboAppear, isBigMap: true) ?? new List<MapNodeBase>();
		nodeDic.set_Item(mapSievingType.manyKiboAppear, list);
		MapNodeBase mapNodeBase = null;
		foreach (MapNodeBase node in list)
		{
			node.mapAreaName = m_txtTitle.Value;
			bool isNoMaskNode = AzurWorld.MapMgr.CheckIsNoMaskNode((mapSievingType)node.type);
			Transform transform = ((isNoMaskNode && m_noMaskNode != null) ? m_noMaskNode.transform : m_entityNode.transform);
			node.GenerateWithoutIcons(transform);
			InsertMapNodeAtDisplayOrder(transform, node.trans, MapNodeDisplayOrderUtil.GetDisplayOrderForMapNode(node));
			node.SetIsBigMap(isBigMap: true);
			node.RefreshLockState();
			node.RefreshState(mapData);
			node.RefreshPosByMapData(mapData);
			node.RefreshNodeTraceState();
			m_nodeLayerFeature?.RefreshGeneratedMapNode(node);
			if (node.id == m_data.id && node.type == (int)m_data.nodeType)
			{
				ShowChooseOnNode(node);
			}
			if (m_pendingManyKiboWorldMapId > 0 && node.id == m_pendingManyKiboWorldMapId)
			{
				m_data.nodeType = mapSievingType.manyKiboAppear;
				m_data.id = node.id;
				ShowChooseOnNode(node);
				mapNodeBase = node;
				m_pendingManyKiboWorldMapId = 0;
			}
			node.AddClick(() =>
			{
				CheckSurroundingNodes(node, isNoMaskNode);
			});
		}
		m_traceEdgeOverlayFeature?.Rebuild();
		if (mapNodeBase != null && mapNodeBase.id != m_autoFocusedManyKiboWorldMapId)
		{
			m_autoFocusedManyKiboWorldMapId = mapNodeBase.id;
			FocusTargetPoint(mapNodeBase.configPos);
		}
	}

	private void SetManyKiboTipsVisible(bool visible)
	{
		ManyKiboAppear value = m_manyKiboTips.Value;
		if (value != null && !(value.gameObject == null))
		{
			value.gameObject.SetActive(visible);
		}
	}

	private void BindNodeDetailComponents()
	{
		m_detailPanelAnim = bind.GetComponent<Animation>("detailPanelAnim");
		m_showNodeDetailPanel = new GameObjectBinderWrapBool("show_nodeDetailPanel", bind);
		toggleModule = bind.Get<LDynamicModule>("toggleModule");
		m_showClosePanelBtn = new GameObjectBinderWrapBool("showClosePanelBtn", bind);
		m_onClickCloseNodeDetail = new LButtonBinderWrap<UnityAction>("onClick_closeNodeDetail", bind);
	}

	private void BindNodeDetailActions()
	{
		m_onClickCloseNodeDetail.Add = OnClick_CloseNodeDetail;
	}

	private void SyncKiboArenaFilterSelection(MapNodeBase mapNode)
	{
		if (mapStatus == EMapStatus.KiboArena && IsKiboArenaFilterModuleOn() && mapNode is MapKiboDuelGroupNode mapKiboDuelGroupNode)
		{
			ModuleMapKiboArenaFilter moduleMapKiboArenaFilter = m_kiboArenaFilterFeature?.GetFilterModule();
			if (moduleMapKiboArenaFilter != null)
			{
				_ = mapKiboDuelGroupNode.param;
				int selectedDuelId = mapKiboDuelGroupNode.selectedDuelId;
				moduleMapKiboArenaFilter.SelectByDuelId(selectedDuelId);
			}
		}
	}

	private void TriggerMapNode(MapNodeBase mapNode)
	{
		if (mapNode.type != 35)
		{
			if (m_IsMapExploreShown)
			{
				SetExploreShown(isShown: false);
			}
			SetCurStaticNode(mapNode);
			ShowNodeDetail(mapNode);
			mapNode.ClearRedDot();
			SyncKiboArenaFilterSelection(mapNode);
		}
	}

	private void ShowNodeDetail(MapNodeBase node)
	{
		transferData = null;
		int sceneId = ((node.sceneId != 0) ? node.sceneId : AzurWorld.Instance.CurWorldId);
		string text = node.name;
		ActiveDetailPanel(show: true);
		Type type;
		if (TypeToModuleType.ContainsKey((mapSievingType)node.type))
		{
			type = TypeToModuleType.get_Item((mapSievingType)node.type);
		}
		else
		{
			type = typeof(ModuleMapCommonInfo);
			if (node.type == 2)
			{
				node = node as MapTransferNode;
			}
		}
		RegisterToggleModule(type, m_toggleModuleName = type.Name, node);
		transferData = new TransferData
		{
			sceneId = (uint)sceneId,
			type = node.type,
			node = node,
			name = text
		};
		if (isJumpFromCatalog)
		{
			isJumpFromCatalog = false;
		}
	}

	private void RegisterToggleModule(Type moduleType, string moduleName, MapNodeBase node)
	{
		string prefabPath = "UI/Pages/Map/BigMap/" + moduleName;
		if (moduleType == typeof(ModuleMapTaskInfo))
		{
			prefabPath = "UI/Pages/Map/BigMap/moduleMapTaskInfo";
			RegisterCSharpModuleInternal<ModuleMapTaskInfo>(moduleName, prefabPath, node);
		}
		else if (moduleType == typeof(ModuleMapJourneyInfo))
		{
			prefabPath = "UI/Pages/Map/BigMap/ModuleMapJourneyInfo";
			RegisterCSharpModuleInternal<ModuleMapJourneyInfo>(moduleName, prefabPath, node);
		}
		else if (moduleType == typeof(ModuleMapFishInfo))
		{
			prefabPath = "UI/Pages/Map/BigMap/moduleMapFishInfo";
			RegisterCSharpModuleInternal<ModuleMapFishInfo>(moduleName, prefabPath, node);
		}
		else if (moduleType == typeof(ModuleMapDungeonInfo))
		{
			prefabPath = "UI/Pages/Map/BigMap/moduleMapDungeonInfo";
			RegisterCSharpModuleInternal<ModuleMapDungeonInfo>(moduleName, prefabPath, node);
		}
		else if (moduleType == typeof(ModuleMapBossInfoNew))
		{
			prefabPath = "UI/Pages/Map/BigMap/ModuleMapBossInfo";
			RegisterCSharpModuleInternal<ModuleMapBossInfoNew>(moduleName, prefabPath, node as MapBossNode);
		}
		else if (moduleType == typeof(ModuleMapEliteBossInfo))
		{
			prefabPath = "UI/Pages/Map/BigMap/ModuleMapEliteBossInfo";
			RegisterCSharpModuleInternal<ModuleMapEliteBossInfo>(moduleName, prefabPath, node as MapEliteBossNode);
		}
		else if (moduleType == typeof(ModuleMapKiboInfo))
		{
			prefabPath = "UI/Pages/Map/BigMap/moduleMapKiboInfo";
			RegisterCSharpModuleInternal<ModuleMapKiboInfo>(moduleName, prefabPath, node);
		}
		else if (moduleType == typeof(ModuleMapWildCollectionInfo))
		{
			prefabPath = "UI/Pages/Map/BigMap/moduleMapWildCollectionInfo";
			RegisterCSharpModuleInternal<ModuleMapWildCollectionInfo>(moduleName, prefabPath, node);
		}
		else if (moduleType == typeof(ModuleMapKiBoDuelInfo))
		{
			prefabPath = "UI/Pages/Map/BigMap/moduleMapKiBoDuelInfo";
			RegisterCSharpModuleInternal<ModuleMapKiBoDuelInfo>(moduleName, prefabPath, node);
		}
		else if (moduleType == typeof(ModuleMapSpecialPetInfo))
		{
			RegisterCSharpModuleInternal<ModuleMapSpecialPetInfo>(moduleName, prefabPath, node);
		}
		else if (moduleType == typeof(ModuleMapHomeTraceInfo))
		{
			RegisterCSharpModuleInternal<ModuleMapHomeTraceInfo>(moduleName, prefabPath, node);
		}
		else if (moduleType == typeof(ModuleMapEntrustTaskNpcInfoNew))
		{
			prefabPath = "UI/Pages/Map/BigMap/moduleMapEntrustTaskNpcInfo";
			RegisterCSharpModuleInternal<ModuleMapEntrustTaskNpcInfoNew>(moduleName, prefabPath, node as MapEntrustTaskNode);
		}
		else if (moduleType == typeof(ModuleMapWildBuffBuildInfo))
		{
			RegisterCSharpModuleInternal<ModuleMapWildBuffBuildInfo>(moduleName, prefabPath, node);
		}
		else if (moduleType == typeof(ModuleMapAreaLevelInfo))
		{
			prefabPath = "UI/Pages/Map/BigMap/moduleMapAreaLevelInfo";
			RegisterCSharpModuleInternal<ModuleMapAreaLevelInfo>(moduleName, prefabPath, node);
		}
		else if (moduleType == typeof(ModuleMapExplorationInfo))
		{
			RegisterCSharpModuleInternal<ModuleMapExplorationInfo>(moduleName, prefabPath, node);
		}
		else if (moduleType == typeof(ModuleMapCommonInfo))
		{
			prefabPath = "UI/Pages/Map/BigMap/moduleMapCommonInfo";
			RegisterCSharpModuleInternal<ModuleMapCommonInfo>(moduleName, prefabPath, node);
		}
		else if (moduleType == typeof(ModuleMapKiboDuelGroupInfo))
		{
			RegisterCSharpModuleInternal<ModuleMapKiboDuelGroupInfo>(moduleName, prefabPath, node);
		}
		else if (moduleType == typeof(ModuleMapAbbysInfo))
		{
			RegisterCSharpModuleInternal<ModuleMapAbbysInfo>(moduleName, prefabPath, node);
		}
		else if (moduleType == typeof(ModuleMapMonsterBossInfo))
		{
			prefabPath = "UI/Pages/Map/BigMap/moduleMapMonsterBossInfo";
			RegisterCSharpModuleInternal<ModuleMapMonsterBossInfo>(moduleName, prefabPath, node);
		}
		else if (moduleType == typeof(ModuleMapManyKiboInfo))
		{
			prefabPath = "UI/Pages/Map/BigMap/moduleMapManyKiboInfo";
			RegisterCSharpModuleInternal<ModuleMapManyKiboInfo>(moduleName, prefabPath, node);
		}
		else
		{
			Debug.LogError("未知的模块类型: " + moduleType.Name);
		}
	}

	private void RegisterModuleInternal<T>(string moduleName, string prefabPath, MapNodeBase node) where T : UILuaModule, new()
	{
		toggleModule.RegisterModule(this, moduleName, prefabPath, ELPrefabLoadType.ForceSync, (T module) =>
		{
			if (module != null && module.scriptObject != null)
			{
				module.scriptObject.Get<LuaFunction>("initModule")?.Action(module.scriptObject, node);
			}
		});
		toggleModule.SetModuleActive(moduleName, active: true);
	}

	private void RegisterCSharpModuleInternal<T>(string moduleName, string prefabPath, MapNodeBase node) where T : ModuleMapInfoBase, new()
	{
		toggleModule.RegisterModule(this, moduleName, prefabPath, ELPrefabLoadType.ForceSync, (T module) =>
		{
			module.SetNode(node);
			module.SetPageParent(this);
			module.InitModule();
		});
		toggleModule.SetModuleActive(moduleName, active: true);
	}

	private void CloseNodeDetailSidePanel()
	{
		if (!m_IsDetailPanelShown && string.IsNullOrEmpty(m_toggleModuleName))
		{
			m_showNodeDetailPanel.Value = false;
			return;
		}
		if (m_toggleModuleName == "moduleMapPointPanel" && toggleModule.GetCurrentUIModule() is ModuleMapPointPanel moduleMapPointPanel)
		{
			moduleMapPointPanel.RevertChange();
			ClosePointPanel();
			SetIsMapPointPanelShown(isShown: false);
		}
		OnClick_CloseNodeDetail();
		toggleModule.SetCurrentModule(null);
		m_toggleModuleName = string.Empty;
		m_showNodeDetailPanel.Value = false;
	}

	public void ActiveDetailPanel(bool show)
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseBtnHidden("PageBigMap.NodeDetail", show);
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarMainBtnHidden("PageBigMap.NodeDetail", show);
		if (show)
		{
			StopTimer("PageBigMap.NodeDetailHide");
			if (m_IsMapExploreShown)
			{
				SetExploreShown(isShown: false);
			}
			if (mapPointDelete != null)
			{
				CloseBatchDelete();
			}
			m_showNodeDetailPanel.Value = true;
			m_showClosePanelBtn.Value = true;
			m_detailPanelAnim.Stop();
			m_detailPanelAnim.Play("anim_bigmap_tip_in");
			GameAudioManager.PlaySound("Play_SFX_System_UI_Map_Detail_Open");
			m_IsDetailPanelShown = true;
			onDetailPanelShownChanged?.Invoke(obj: true);
		}
		else
		{
			m_detailPanelAnim.Stop();
			m_showClosePanelBtn.Value = false;
			m_detailPanelAnim.Play("anim_bigmap_tip_out");
			GameAudioManager.PlaySound("Play_SFX_System_UI_Map_Detail_Close");
			AnimationClip clip = m_detailPanelAnim.GetClip("anim_bigmap_tip_out");
			NewOrResetTimer("PageBigMap.NodeDetailHide", (float _) =>
			{
				if (!m_IsDetailPanelShown)
				{
					m_showNodeDetailPanel.Value = false;
				}
			}, (clip != null) ? clip.length : 0f);
			m_IsDetailPanelShown = false;
			RefreshBottomInfo();
			onDetailPanelShownChanged?.Invoke(obj: false);
		}
		RefreshGamepadInputActionBinding();
	}

	private void OnClick_CloseNodeDetail()
	{
		ActiveDetailPanel(show: false);
		if (m_data.nodeType != mapSievingType.none)
		{
			HideChooseNode();
			m_data.nodeType = mapSievingType.none;
		}
		else if (_moduleMapPoint != null)
		{
			_moduleMapPoint.InitMarkPoint();
			Dictionary<int, bool> filter = mapData.GetFilter();
			_moduleMapPoint.RefreshSelfMarkState(filter, isReverse: true);
			_moduleMapPoint.RefreshAllPoints();
		}
		if (kiBoNode != null)
		{
			kiBoNode.SetShow(isShow: false);
			kiBoNode = null;
		}
		ClearKiboArenaNpcSelection();
		PopGamepadAreaStackToDefault();
		RefreshBottomInfo();
	}

	private void PopGamepadAreaStackToDefault()
	{
		UIPageAreaStateMachine instance = UIPageAreaStateMachine.instance;
		if (!instance.IsCurrentArea(name, "Default"))
		{
			PageAreaState pageAreaState = instance.GetPageAreaState(name, "Default");
			if (pageAreaState != null && instance.Contains(pageAreaState))
			{
				instance.PopUntil(pageAreaState);
			}
		}
	}

	private void ClearKiboArenaNpcSelection()
	{
		if (mapStatus == EMapStatus.KiboArena && IsKiboArenaFilterModuleOn())
		{
			(m_kiboArenaFilterFeature?.GetFilterModule())?.ClearNpcSelection();
		}
	}

	public void ExecuteNodeFunction()
	{
		if (transferData == null)
		{
			return;
		}
		uint sceneId = transferData.sceneId;
		MapNodeBase node = transferData.node;
		if (node.type == 2 || node.type == 201)
		{
			if (node.isUnlock)
			{
				int num = 0;
				LuaTableExtension.DoAction<uint, int, uint, Action>(t2: (node.type != 201) ? node.id : TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(node.id).posId, tab: _sceneStore, key: "transferToPoint", t1: sceneId, t3: LoginManager.lineId, t4: () =>
				{
					Azur.Gameplay.UI.UIManager.Close(name);
				});
				return;
			}
			if (sceneId == AzurWorld.Instance.CurWorldId)
			{
				if (node.type == 33)
				{
					StoreManager.GetStore<TaskStore>().SetTraceTask(node.id);
				}
				else
				{
					StoreManager.GetStore<MapStore>().SetNodeTargetTracing(sceneId, node);
				}
				return;
			}
			string txtContent = TDWordsTable.Get("ui_chuansong_des_1", node.mapAreaName);
			PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
			pageCommonTipParams.txtContent = txtContent;
			pageCommonTipParams.confirmCallback = () =>
			{
				if (node.type == 33)
				{
					StoreManager.GetStore<TaskStore>().SetTraceTask(node.id);
				}
				else
				{
					StoreManager.GetStore<MapStore>().SetNodeTargetTracing(sceneId, node);
				}
				_sceneStore.DoAction<uint, int, uint, Action>("transferToPoint", sceneId, node.id, LoginManager.lineId, () =>
				{
					Azur.Gameplay.UI.UIManager.Close(name);
				});
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
			return;
		}
		Dictionary<mapSievingType, int> canTelePortNodeEnum = AzurWorld.MapMgr.GetCanTelePortNodeEnum();
		if (canTelePortNodeEnum.ContainsKey((mapSievingType)node.type) && canTelePortNodeEnum.get_Item((mapSievingType)node.type) == 1)
		{
			bool flag = AzurWorld.MapMgr.IsTransferBoss((mapSievingType)node.type);
			bool flag2 = (flag ? AzurWorld.MapMgr.IsBossTransferUnlocked(node) : node.isUnlock);
			int t = (flag ? node.bossPosId : node.id);
			if (flag2)
			{
				_sceneStore.DoAction<uint, int, uint, Action>("transferToPoint", sceneId, t, LoginManager.lineId, () =>
				{
					Azur.Gameplay.UI.UIManager.Close(name);
				});
			}
			else
			{
				TraceNodeLogic(sceneId, node);
			}
		}
		else
		{
			TraceNodeLogic(sceneId, node);
		}
	}

	private void TraceNodeLogic(uint sceneId, MapNodeBase node)
	{
		if (TryShowNearbyTransferTip(sceneId, node))
		{
			return;
		}
		MapNodeBase nearestNode = GetNearestNode(sceneId, node);
		if (sceneId == AzurWorld.Instance.CurWorldId)
		{
			if (node.type == 33)
			{
				StoreManager.GetStore<TaskStore>().SetTraceTask(node.id);
			}
			else
			{
				SetNodeTraceByType(sceneId, node);
			}
			return;
		}
		if (nearestNode == null)
		{
			string value = TDWordsTable.GetValue("bigworld_unlock_zhuizong");
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
			return;
		}
		string txtContent = TDWordsTable.Get("ui_chuansong_des_1", node.mapAreaName);
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtContent = txtContent;
		pageCommonTipParams.confirmCallback = () =>
		{
			if (node.type == 33)
			{
				StoreManager.GetStore<TaskStore>().SetTraceTask(node.id);
			}
			else
			{
				SetNodeTraceByType(sceneId, node);
			}
			_sceneStore.DoAction<uint, int, uint, Action>("transferToPoint", sceneId, nearestNode.id, LoginManager.lineId, () =>
			{
				Azur.Gameplay.UI.UIManager.Close(name);
			});
		};
		m_param = pageCommonTipParams;
		m_Timer.AddTimer("waiteOpenTransportCommonTip", (float deltaTime) =>
		{
			if (isShowed)
			{
				GameUtil.ShowCommonTip(m_param);
				m_param = null;
				m_Timer.RemoveTimer("waiteOpenTransportCommonTip");
			}
		}, 0.1f);
	}

	private void SetNodeTraceByType(uint sceneId, MapNodeBase node)
	{
		if (node != null)
		{
			MapStore store = StoreManager.GetStore<MapStore>();
			if (MapStore.IsIndependentItemTraceType(node.type))
			{
				store.SetExploreNodeTargetTracing(sceneId, node);
			}
			else
			{
				store.SetNodeTargetTracing(sceneId, node);
			}
		}
	}

	private bool TryShowNearbyTransferTip(uint sceneId, MapNodeBase node)
	{
		if (node == null)
		{
			return false;
		}
		if (node.type != 44 && node.type != 11 && node.type != 96)
		{
			return false;
		}
		bool flag = AzurWorld.MapMgr.IsTransferBoss((mapSievingType)node.type);
		TDWorldFilterMark data = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(node.filterMarkId);
		bool flag2 = data != null && data.bossPosId > 0;
		bool flag3 = node.isUnlock;
		if (flag)
		{
			int id = ((node.worldMapId > 0) ? node.worldMapId : node.id);
			flag3 = flag2 && AzurWorld.MapMgr.CheckPointIsUnlock(node.bossPosId) && AzurWorld.MapMgr.IsBossDiscoveredForDetailButton(id);
		}
		if (flag3 & flag2)
		{
			return false;
		}
		MapNodeBase nearestNode = GetNearestUnlockedTransferNodeInScene(sceneId, node);
		if (nearestNode == null)
		{
			nearestNode = AzurWorld.MapMgr.GetMainBorthNode(sceneId);
		}
		if (nearestNode == null)
		{
			return false;
		}
		SetNodeTraceByType(sceneId, node);
		string value = TDWordsTable.GetValue("notice_task_goto");
		value = ((sceneId != AzurWorld.Instance.CurWorldId) ? TDWordsTable.Get("ui_chuansong_des_1", node.mapAreaName) : TDWordsTable.GetValue("notice_task_goto"));
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtContent = value;
		pageCommonTipParams.confirmCallback = () =>
		{
			_sceneStore.DoAction<uint, int, uint, Action>("transferToPoint", sceneId, nearestNode.id, LoginManager.lineId, () =>
			{
				Azur.Gameplay.UI.UIManager.Close(name);
			});
		};
		if (sceneId == AzurWorld.Instance.CurWorldId)
		{
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
		else
		{
			m_param = pageCommonTipParams;
			m_Timer.AddTimer("waiteOpenTransportCommonTip", (float deltaTime) =>
			{
				if (isShowed)
				{
					GameUtil.ShowCommonTip(m_param);
					m_param = null;
					m_Timer.RemoveTimer("waiteOpenTransportCommonTip");
				}
			}, 0.1f);
		}
		return true;
	}

	public void TeleportNodeLogic()
	{
		TeleportNodeLogicInternal(traceTarget: false);
	}

	public void TeleportAndTraceNodeLogic()
	{
		TeleportNodeLogicInternal(traceTarget: true);
	}

	private void TeleportNodeLogicInternal(bool traceTarget)
	{
		if (transferData == null)
		{
			return;
		}
		uint sceneId = transferData.sceneId;
		MapNodeBase node = transferData.node;
		MapNodeBase nearestNode = null;
		if (node.type == 34 || node.type == 33)
		{
			node = GetTaskTeleportTargetNode(sceneId, node, out sceneId);
			int taskId = ((node.type != 34) ? node.id : ((node as MapTaskNpcNode)?.taskId ?? 0));
			int num = TryGetTaskStaticTransferPoint(taskId);
			if (num > 0)
			{
				TDWorldBorthpos data = TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetData(num);
				if (data.id != 0 && data.cityId == (int)sceneId && _sceneStore.DoFunc<int, bool>("getPointIsUnlock", num))
				{
					nearestNode = new MapTransferNode();
					nearestNode.id = num;
					nearestNode.sceneId = (int)sceneId;
				}
			}
			if (nearestNode == null)
			{
				nearestNode = GetNearestUnlockedTransferNodeInScene(sceneId, node);
				if (nearestNode == null)
				{
					nearestNode = AzurWorld.MapMgr.GetMainBorthNode(sceneId);
				}
			}
		}
		else
		{
			nearestNode = GetNearestNode(sceneId, node);
		}
		if (nearestNode == null)
		{
			string value = TDWordsTable.GetValue("bigworld_unlock_zhuizong");
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
			return;
		}
		string txtContent = ((sceneId != AzurWorld.Instance.CurWorldId) ? TDWordsTable.Get("ui_chuansong_des_1", node.mapAreaName) : TDWordsTable.GetValue("notice_task_goto"));
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtContent = txtContent;
		pageCommonTipParams.confirmCallback = () =>
		{
			if (traceTarget)
			{
				SetNodeTraceByType(sceneId, node);
			}
			_sceneStore.DoAction<uint, int, uint, Action, object, bool>("transferToPoint", sceneId, nearestNode.id, LoginManager.lineId, null, null, t6: true);
		};
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private MapNodeBase GetTaskTeleportTargetNode(uint defaultSceneId, MapNodeBase node, out uint targetSceneId)
	{
		targetSceneId = defaultSceneId;
		if (!(node is MapTaskNode { taskTraceSceneId: >0, taskTracePos: var vector } mapTaskNode))
		{
			return node;
		}
		bool flag = mapTaskNode.hasTaskTracePos && IsTaskTracePositionValid(vector);
		if (!flag && mapTaskNode.taskTraceBirthId > 0)
		{
			TDWorldBorthpos data = TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetData(mapTaskNode.taskTraceBirthId);
			if (data.id != 0 && data.cityId == mapTaskNode.taskTraceSceneId)
			{
				vector = data.birthPoint;
				flag = true;
			}
		}
		if (!flag)
		{
			return node;
		}
		targetSceneId = (uint)mapTaskNode.taskTraceSceneId;
		string mapAreaName = node.mapAreaName;
		if (targetSceneId != defaultSceneId)
		{
			TDWorldCity data2 = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(mapTaskNode.taskTraceSceneId);
			if (data2.id != 0)
			{
				mapAreaName = data2.city.value;
			}
		}
		return new MapTaskNode(node.type)
		{
			id = node.id,
			entityId = node.entityId,
			configPos = vector,
			iconPath = node.iconPath,
			iconBg = node.iconBg,
			filterMarkId = node.filterMarkId,
			isShow = node.isShow,
			isUnlock = node.isUnlock,
			showLocation = node.showLocation,
			locationIndex = node.locationIndex,
			birthPosId = mapTaskNode.taskTraceBirthId,
			sceneId = mapTaskNode.taskTraceSceneId,
			param = node.param,
			cityId = node.cityId,
			worldMapId = node.worldMapId,
			desc = node.desc,
			name = node.name,
			mapAreaName = mapAreaName,
			iconBgResize = node.iconBgResize,
			probabilityVal = node.probabilityVal,
			hideNode = node.hideNode,
			overlapIconSuppressed = node.overlapIconSuppressed,
			showRange = mapTaskNode.showRange,
			curShowRange = mapTaskNode.curShowRange,
			triggerRangeSqr = mapTaskNode.triggerRangeSqr,
			hideButExist = mapTaskNode.hideButExist,
			taskTraceMergeId = mapTaskNode.taskTraceMergeId,
			taskTraceSceneId = mapTaskNode.taskTraceSceneId,
			taskTraceBirthId = mapTaskNode.taskTraceBirthId,
			taskTracePos = mapTaskNode.taskTracePos,
			hasTaskTracePos = mapTaskNode.hasTaskTracePos
		};
	}

	private bool IsTaskTracePositionValid(Vector3 pos)
	{
		if (pos != Vector3.zero)
		{
			return pos != Vector3.negativeInfinity;
		}
		return false;
	}

	private int TryGetTaskStaticTransferPoint(int taskId)
	{
		if (taskId <= 0)
		{
			return 0;
		}
		TaskActiveMetadata taskActiveMetadata = AzurWorld.TaskMgr.TryGetLoadedTaskMetadata(taskId);
		if (taskActiveMetadata == null || taskActiveMetadata.otherData == null || taskActiveMetadata.otherData.Count == 0)
		{
			return 0;
		}
		List<int> taskExecuteNodeIdList = AzurWorld.TaskMgr.GetTaskExecuteNodeIdList(taskId);
		if (taskExecuteNodeIdList == null || taskExecuteNodeIdList.Count == 0)
		{
			return 0;
		}
		foreach (TaskNodeStaticBaseData otherDatum in taskActiveMetadata.otherData)
		{
			if (otherDatum.dataStaticType != 540020 || !(otherDatum is TaskNodeTransposData { taskKeepList: not null } taskNodeTransposData))
			{
				continue;
			}
			foreach (int taskKeep in taskNodeTransposData.taskKeepList)
			{
				if (taskExecuteNodeIdList.Contains(taskKeep))
				{
					return taskNodeTransposData.transPoint;
				}
			}
		}
		return 0;
	}

	private MapNodeBase GetNearestNode(uint sceneId, MapNodeBase node)
	{
		List<MapNodeBase> list = new List<MapNodeBase>();
		List<MapNodeBase> allTransferNode = AzurWorld.MapMgr.GetAllTransferNode((int)sceneId, isBigMap: true);
		foreach (MapNodeBase item in AzurWorld.MapMgr.GetAllSubTransferNode((int)sceneId, isBigMap: true))
		{
			if (item.isUnlock && IsTransferPointInScene(sceneId, item))
			{
				list.Add(item);
			}
		}
		foreach (MapNodeBase item2 in allTransferNode)
		{
			if (item2.isUnlock && IsTransferPointInScene(sceneId, item2))
			{
				list.Add(item2);
			}
		}
		MapNodeBase mapNodeBase = null;
		if (list.Count > 0)
		{
			foreach (MapNodeBase item3 in list)
			{
				if (mapNodeBase == null)
				{
					mapNodeBase = item3;
				}
				else
				{
					float num = Vector3.Distance(item3.configPos, node.configPos);
					float num2 = Vector3.Distance(mapNodeBase.configPos, node.configPos);
					if (num < num2)
					{
						mapNodeBase = item3;
					}
				}
			}
			return mapNodeBase;
		}
		if (list.Count == 0)
		{
			mapNodeBase = AzurWorld.MapMgr.GetMainBorthNode(sceneId);
			if (mapNodeBase != null)
			{
				return mapNodeBase;
			}
		}
		return GetNearestVoidTransferNode(sceneId, node);
	}

	private MapNodeBase GetNearestUnlockedTransferNodeInScene(uint sceneId, MapNodeBase node)
	{
		List<MapNodeBase> list = new List<MapNodeBase>();
		List<MapNodeBase> allTransferNode = AzurWorld.MapMgr.GetAllTransferNode((int)sceneId, isBigMap: true);
		foreach (MapNodeBase item in AzurWorld.MapMgr.GetAllSubTransferNode((int)sceneId, isBigMap: true))
		{
			if (item.isUnlock && IsTransferPointInScene(sceneId, item))
			{
				list.Add(item);
			}
		}
		foreach (MapNodeBase item2 in allTransferNode)
		{
			if (item2.isUnlock && IsTransferPointInScene(sceneId, item2))
			{
				list.Add(item2);
			}
		}
		MapNodeBase mapNodeBase = null;
		foreach (MapNodeBase item3 in list)
		{
			if (mapNodeBase == null)
			{
				mapNodeBase = item3;
				continue;
			}
			float num = Vector3.Distance(item3.configPos, node.configPos);
			float num2 = Vector3.Distance(mapNodeBase.configPos, node.configPos);
			if (num < num2)
			{
				mapNodeBase = item3;
			}
		}
		return mapNodeBase;
	}

	private MapNodeBase GetNearestVoidTransferNode(uint sceneId, MapNodeBase node)
	{
		MapNodeBase mapNodeBase = null;
		List<MapNodeBase> voidTransferNode = AzurWorld.MapMgr.GetVoidTransferNode(sceneId);
		if (voidTransferNode != null)
		{
			foreach (MapNodeBase item in voidTransferNode)
			{
				if (mapNodeBase == null)
				{
					mapNodeBase = item;
					continue;
				}
				float num = Vector3.Distance(item.configPos, node.configPos);
				float num2 = Vector3.Distance(mapNodeBase.configPos, node.configPos);
				if (num < num2)
				{
					mapNodeBase = item;
				}
			}
		}
		return mapNodeBase;
	}

	private MapNodeBase GetNearestNodeInScene(uint sceneId, MapNodeBase node)
	{
		List<MapNodeBase> list = new List<MapNodeBase>();
		List<MapNodeBase> allTransferNode = AzurWorld.MapMgr.GetAllTransferNode((int)sceneId, isBigMap: true);
		foreach (MapNodeBase item in AzurWorld.MapMgr.GetAllSubTransferNode((int)sceneId, isBigMap: true))
		{
			if (item.isUnlock && IsTransferPointInScene(sceneId, item))
			{
				list.Add(item);
			}
		}
		foreach (MapNodeBase item2 in allTransferNode)
		{
			if (item2.isUnlock && IsTransferPointInScene(sceneId, item2))
			{
				list.Add(item2);
			}
		}
		MapNodeBase mapNodeBase = null;
		if (list.Count > 0)
		{
			foreach (MapNodeBase item3 in list)
			{
				if (mapNodeBase == null)
				{
					mapNodeBase = item3;
				}
				else
				{
					float num = Vector3.Distance(item3.configPos, node.configPos);
					float num2 = Vector3.Distance(mapNodeBase.configPos, node.configPos);
					if (num < num2)
					{
						mapNodeBase = item3;
					}
				}
			}
			return mapNodeBase;
		}
		if (list.Count == 0)
		{
			mapNodeBase = AzurWorld.MapMgr.GetMainBorthNode(sceneId);
			if (mapNodeBase != null)
			{
				return mapNodeBase;
			}
		}
		return GetNearestVoidTransferNodeInScene(sceneId, node);
	}

	private MapNodeBase GetNearestVoidTransferNodeInScene(uint sceneId, MapNodeBase node)
	{
		MapNodeBase mapNodeBase = null;
		List<MapNodeBase> voidTransferNode = AzurWorld.MapMgr.GetVoidTransferNode(sceneId);
		if (voidTransferNode != null)
		{
			foreach (MapNodeBase item in voidTransferNode)
			{
				if (!IsTransferPointInScene(sceneId, item))
				{
					continue;
				}
				if (mapNodeBase == null)
				{
					mapNodeBase = item;
					continue;
				}
				float num = Vector3.Distance(item.configPos, node.configPos);
				float num2 = Vector3.Distance(mapNodeBase.configPos, node.configPos);
				if (num < num2)
				{
					mapNodeBase = item;
				}
			}
		}
		return mapNodeBase;
	}

	public bool TransferToCollectionScene(int sceneId, Vector3 anchorPos, Action<object, int> onResult)
	{
		MapNode mapNode = ClassManager.Get<MapNode>();
		mapNode.configPos = anchorPos;
		MapNodeBase nearestNode = GetNearestNode((uint)sceneId, mapNode);
		ClassManager.Free(mapNode);
		if (nearestNode == null)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("bigworld_unlock_zhuizong"));
			return false;
		}
		_sceneStore.DoAction("transferToPoint", (uint)sceneId, nearestNode.id, LoginManager.lineId, onResult);
		return true;
	}

	private bool IsTransferPointInScene(uint sceneId, MapNodeBase node)
	{
		if (node == null || node.id <= 0)
		{
			return false;
		}
		TDWorldBorthpos data = TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetData(node.id);
		if (data.id != 0)
		{
			return data.cityId == (int)sceneId;
		}
		return false;
	}
}
