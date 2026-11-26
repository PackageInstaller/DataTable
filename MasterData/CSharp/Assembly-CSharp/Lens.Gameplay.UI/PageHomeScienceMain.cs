using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Extensions;
using System.Threading;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.Integrate;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[CSPage("pageHomeScienceMain")]
public class PageHomeScienceMain : Page, IModuleEventSystem<PageHomeScienceMain.E_Event, int>, IUISystem, ITopBarRefreshable
{
	public enum E_Event
	{
		SelectItem
	}

	public struct TechTreeNodeTypeConfig
	{
		public int height;

		public float leftOffset;

		public float rightOffset;
	}

	public enum TechTreeNodeType
	{
		None,
		Tire1Left,
		Tire1Right,
		Tire2,
		Tire3Buff,
		Tire3Product
	}

	public class TechTreeItem
	{
		public int techTreeId;

		public TDHomeTechnologyTree tplTechTree;

		public TechTreeNodeType nodeType;

		public List<int> nextIds;

		public List<int> nextFromPoints;

		public List<int> prevIds;

		public List<int> prevToPoints;

		public int gridX;

		public int gridY;

		public TechTreeItem partTree;
	}

	public struct TechLinkPair : IEquatable<TechLinkPair>
	{
		public int preId;

		public int nextId;

		public bool Equals(TechLinkPair other)
		{
			if (preId == other.preId)
			{
				return nextId == other.nextId;
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (obj is TechLinkPair other)
			{
				return Equals(other);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(preId, nextId);
		}

		public static bool operator ==(TechLinkPair left, TechLinkPair right)
		{
			return left.Equals(right);
		}

		public static bool operator !=(TechLinkPair left, TechLinkPair right)
		{
			return !(left == right);
		}
	}

	public class TechTreeLine
	{
		public int index;

		public List<TechLinkPair> linkPairs;
	}

	public class TechTreeGroup
	{
		public int posX;

		public bool isEnd;

		public int level;

		public List<TechTreeItem> items;

		public Dictionary<int, TechTreeLine> leftHorizonLine;

		public Dictionary<int, TechTreeLine> rightHorizonLine;

		public Dictionary<int, TechTreeLine> verticleLine;
	}

	public enum SpecialUnlockTaskState
	{
		Pending,
		Running,
		Completed,
		Failed
	}

	public sealed class SpecialUnlockTaskItem
	{
		public string key;

		public Func<CancellationToken, UniTask> operation;

		public bool continueOnError;

		public SpecialUnlockTaskState state;

		public Exception error;
	}

	protected const string LIST_SCIENCE_GROUP = "listScienceGroup";

	protected const string TXT_POINT = "txt_point";

	protected const string TXT_POINT_CNT = "txt_point_cnt";

	protected const string MODULE_RIGHT = "moduleRight";

	protected const string MODULE_COMMON_TAB = "moduleCommonTab";

	protected const string TXT_NAME = "txt_name";

	protected const string TXT_NAME_ENGLISH = "txt_name_english";

	protected const string IMG_POINT_ICON = "img_point_icon";

	protected const string SEARCH_ONCLICK = "searchOnclick";

	protected const string MASK_ACTIVE = "maskActive";

	protected const string PLAYER_LEVEL = "playerLevel";

	protected LScrollFoldBinderModuleWrap<CellScienceTreeGroup> m_listScienceGroup;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPoint;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPointCnt;

	protected UIBindingBinderWrap<ModuleHomeScienceRight> m_moduleRight;

	protected UIBindingBinderWrap<ModuleHomeScienceTabList> m_moduleCommonTab;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNameEnglish;

	protected LImageBinderWrap<string> m_imgPointIcon;

	protected LButtonBinderWrap<UnityAction> m_searchOnclick;

	protected GameObjectBinderWrapBool m_maskActive;

	protected LTextMeshProUGUIBinderWrap<string> m_playerLevel;

	protected const string TABS_ANIM = "tabsAnim";

	protected const string LIST_SCIENCE_ITEM_LIST = "listScienceItemList";

	protected const string SCROLL = "scroll";

	protected const string TRANS_INFO = "transInfo";

	protected const string GROUP_CONTENT_TRANS = "groupContentTrans";

	protected const string RECT_MODULE_END_BAR = "rect_moduleEndBar";

	protected const string ROOT_TRANS = "rootTrans";

	protected const string CELL_POOL = "cellPool";

	protected const string CELL_SCIENCE_LINE = "cellScienceLine";

	protected const string CELL_SCIENCE_ITEM3P = "cellScienceItem3p";

	protected const string CELL_SCIENCE_ITEM3B = "cellScienceItem3b";

	protected const string CELL_SCIENCE_ITEM2 = "cellScienceItem2";

	protected const string CELL_SCIENCE_ITEM1 = "cellScienceItem1";

	protected const string IMG_TYPE_DEC = "imgTypeDec";

	protected const string IMG_DECBLACK = "imgDecblack";

	protected Animation m_tabsAnim;

	protected RectTransform m_listScienceItemList;

	protected LScrollFold m_scroll;

	protected RectTransform m_transInfo;

	protected RectTransform m_groupContentTrans;

	protected RectTransform m_rectModuleEndBar;

	protected RectTransform m_rootTrans;

	protected RectTransform m_cellPool;

	protected RectTransform m_cellScienceLine;

	protected RectTransform m_cellScienceItem3p;

	protected RectTransform m_cellScienceItem3b;

	protected RectTransform m_cellScienceItem2;

	protected RectTransform m_cellScienceItem1;

	protected LImage m_imgTypeDec;

	protected LImage m_imgDecblack;

	public static readonly string Name = "pageHomeScienceMain";

	private const int TopLayer = 15;

	private const string AnimTabClick = "Play_SFX_System_UI_Tech_Tab_Click";

	private const string AnimSelectItem = "Play_SFX_System_UI_Tech_Icon_Choose";

	private const string AnimTipShow = "Play_SFX_System_UI_Tech_Detail_Show";

	private const string AnimSwitch = "Play_SFX_System_UI_TechLine_Switch";

	private const string AnimClose = "Play_SFX_System_UI_TechLine_Close";

	private const string LuaEventRefreshDot = "refreshDot";

	private const string KeyFirstEnterToday = "HomeSciencePage_FirstEnterToday";

	private const float DetailPanelWidth = 556f;

	private const float DetailPanelHeight = 797.1f;

	private const float DetailPanelGap = 10f;

	private const float SearchSelectDelayBuffer = 0.05f;

	private const float STICK_COMMIT_THRESHOLD = 0.8f;

	private const string DEFAULT_AREA_NAME = "Default";

	private const string TIPS_AREA_NAME = "AreaTips";

	private const string SEARCH_AREA_NAME = "SearchArea";

	private static readonly Color ColorLockStar = LuaUtility.ParseHtmlStringColor("#c9bcaf");

	private static readonly Color ColorCanUpgrade = LuaUtility.ParseHtmlStringColor("#A78B71");

	private static readonly Color ColorLevelMax = LuaUtility.ParseHtmlStringColor("#86CA5E");

	public static readonly Dictionary<TechTreeNodeType, TechTreeNodeTypeConfig> techNodeTypeConfigs = new Dictionary<TechTreeNodeType, TechTreeNodeTypeConfig>
	{
		{
			TechTreeNodeType.None,
			new TechTreeNodeTypeConfig
			{
				height = 0,
				leftOffset = 7.5f,
				rightOffset = 7.5f
			}
		},
		{
			TechTreeNodeType.Tire1Left,
			new TechTreeNodeTypeConfig
			{
				height = 6,
				leftOffset = -1f,
				rightOffset = -1f
			}
		},
		{
			TechTreeNodeType.Tire1Right,
			new TechTreeNodeTypeConfig
			{
				height = 6,
				leftOffset = -1f,
				rightOffset = -1f
			}
		},
		{
			TechTreeNodeType.Tire2,
			new TechTreeNodeTypeConfig
			{
				height = 2,
				leftOffset = 71f,
				rightOffset = 71f
			}
		},
		{
			TechTreeNodeType.Tire3Buff,
			new TechTreeNodeTypeConfig
			{
				height = 1,
				leftOffset = 158f,
				rightOffset = 158f
			}
		},
		{
			TechTreeNodeType.Tire3Product,
			new TechTreeNodeTypeConfig
			{
				height = 1,
				leftOffset = 10f,
				rightOffset = 10f
			}
		}
	};

	public UIEntityPrefabPool<CellScienceTreeLine> linePool;

	public UIEntityPrefabPool<CellScienceTreeItem1> node1Pool;

	public UIEntityPrefabPool<CellScienceTreeItem2> node2Pool;

	public UIEntityPrefabPool<CellScienceTreeItem3Buff> node3bPool;

	public UIEntityPrefabPool<CellScienceTreeItem3Product> node3pPool;

	private const int TechTplIdLevelFactor = 1000;

	private readonly Dictionary<int, int> m_tabId2TechType = new Dictionary<int, int>();

	private readonly Dictionary<int, List<TechTreeGroup>> m_listTechnologyTreeItem = new Dictionary<int, List<TechTreeGroup>>();

	private readonly Dictionary<int, TechTreeItem> m_treeItemDic = new Dictionary<int, TechTreeItem>();

	private readonly List<CellScienceTreeGroup.CellScienceTreeGroupData> m_groupDataList = new List<CellScienceTreeGroup.CellScienceTreeGroupData>();

	public Dictionary<int, List<CellScienceTreeItemData>> itemDataByGridX = new Dictionary<int, List<CellScienceTreeItemData>>();

	public Dictionary<int, List<CellScienceTreeLineData>> lineDataByGridX = new Dictionary<int, List<CellScienceTreeLineData>>();

	private LScrollFold m_listScienceGroupList;

	private int m_selectType;

	private int m_selectTreeId;

	private int m_selectProductId;

	private int? m_selectTabId;

	private int? m_selectTechTreeId;

	private bool m_hadPlayTabSound;

	private int m_pendingNodeId;

	private int m_pendingNodeLevel;

	private int m_currencyId;

	private TimerComponent m_timer;

	private bool m_scrollDragHooked;

	private bool m_scrollScreenFitHooked;

	private bool m_isRefreshingScrollScreenFit;

	private int? m_skipRecommendJumpTabId;

	private int m_recommendTechTreeId;

	private int m_CurrentTechType;

	private int m_PlayerLevel;

	private int _eventRefreshCount;

	private Vector2 m_lastCanvasViewSize;

	private int m_lastScreenWidth;

	private int m_lastScreenHeight;

	private ScreenOrientation m_lastOrientation;

	private readonly Vector3[] m_cornersBuffer1 = new Vector3[4];

	private readonly Vector3[] m_cornersBuffer2 = new Vector3[4];

	private readonly List<Canvas> m_canvasBuffer = new List<Canvas>();

	private bool _inOpenAnima = true;

	private bool m_gamePadListenersHooked;

	private bool m_hasCommittedFold;

	private bool m_stickActive;

	private bool m_hasFlipped;

	private Vector2 m_lastRStickAxis;

	private bool m_inputLocked;

	private int m_scienceResetVersion;

	private const float SpaceX = 467.1f;

	private const float SpaceY = 166f;

	private const float TopAlin = 99f;

	private const float VerticalLineOffset = 20f;

	private readonly Queue<SpecialUnlockTaskItem> m_specialUnlockTaskQueue = new Queue<SpecialUnlockTaskItem>();

	private CancellationTokenSource m_specialUnlockCts;

	private bool m_isSpecialUnlockQueueRunning;

	private HashSet<int> _tmpLockNodes = new HashSet<int>();

	private bool m_hasBuildSpecialUnlockShow;

	public int? SelectedTechTreeId => m_selectTechTreeId;

	public int PlayerLevel => m_PlayerLevel;

	public int CurrentTechType => m_CurrentTechType;

	public int RecommendTechTreeId => m_recommendTechTreeId;

	public int SpecialUnlockTaskCount => m_specialUnlockTaskQueue.Count;

	public bool IsSpecialUnlockQueueRunning => m_isSpecialUnlockQueueRunning;

	public HashSet<int> LockNodes => _tmpLockNodes;

	public override void BindComponent()
	{
		base.BindComponent();
		m_tabsAnim = bind.GetComponent<Animation>("tabsAnim");
		m_listScienceItemList = bind.GetComponent<RectTransform>("listScienceItemList");
		m_scroll = bind.GetComponent<LScrollFold>("scroll");
		m_transInfo = bind.GetComponent<RectTransform>("transInfo");
		m_groupContentTrans = bind.GetComponent<RectTransform>("groupContentTrans");
		m_rectModuleEndBar = bind.GetComponent<RectTransform>("rect_moduleEndBar");
		m_rootTrans = bind.GetComponent<RectTransform>("rootTrans");
		m_cellPool = bind.GetComponent<RectTransform>("cellPool");
		m_cellScienceLine = bind.GetComponent<RectTransform>("cellScienceLine");
		m_cellScienceItem3p = bind.GetComponent<RectTransform>("cellScienceItem3p");
		m_cellScienceItem3b = bind.GetComponent<RectTransform>("cellScienceItem3b");
		m_cellScienceItem2 = bind.GetComponent<RectTransform>("cellScienceItem2");
		m_cellScienceItem1 = bind.GetComponent<RectTransform>("cellScienceItem1");
		m_imgTypeDec = bind.GetComponent<LImage>("imgTypeDec");
		m_imgDecblack = bind.GetComponent<LImage>("imgDecblack");
		m_listScienceGroup = new LScrollFoldBinderModuleWrap<CellScienceTreeGroup>("listScienceGroup", bind, this);
		m_txtPoint = new LTextMeshProUGUIBinderWrap<string>("txt_point", bind);
		m_txtPointCnt = new LTextMeshProUGUIBinderWrap<string>("txt_point_cnt", bind);
		m_moduleRight = new UIBindingBinderWrap<ModuleHomeScienceRight>("moduleRight", bind, this);
		m_moduleCommonTab = new UIBindingBinderWrap<ModuleHomeScienceTabList>("moduleCommonTab", bind, this);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtNameEnglish = new LTextMeshProUGUIBinderWrap<string>("txt_name_english", bind);
		m_imgPointIcon = new LImageBinderWrap<string>("img_point_icon", bind);
		m_searchOnclick = new LButtonBinderWrap<UnityAction>("searchOnclick", bind);
		m_maskActive = new GameObjectBinderWrapBool("maskActive", bind);
		m_playerLevel = new LTextMeshProUGUIBinderWrap<string>("playerLevel", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listScienceGroup.Dispose();
		m_moduleRight.Dispose();
		m_moduleCommonTab.Dispose();
	}

	public bool IsRecommendTechTree(int techTreeId)
	{
		if (techTreeId > 0)
		{
			return techTreeId == m_recommendTechTreeId;
		}
		return false;
	}

	public override void Created()
	{
		_inOpenAnima = true;
		m_searchOnclick.Add = OnClickSearch;
		m_listScienceGroup.SetOnAddAction(OnAddScienceGroup);
		m_listScienceGroupList = bind.Get<LScrollFold>("listScienceGroup");
		m_timer = AddComponent<TimerComponent>();
		if (navigationBinding != null)
		{
			navigationBinding.OnInitCompleted += OnNavBindingInitCompleted;
		}
		ModuleHomeScienceRight value = m_moduleRight.Value;
		if (value != null)
		{
			value.CloseRequested += ClearSelect;
			value.PendingNodeSet += OnPendingNodeSet;
			value.PendingNodeUpgrade += PendingNodeUpgrade;
			value.LockingNodesUnlock += LockingNodesUnlock;
		}
		linePool = new UIEntityPrefabPool<CellScienceTreeLine>(this, m_cellScienceLine.gameObject, m_cellPool, new PoolSetting
		{
			maxCacheCount = 20
		});
		node1Pool = new UIEntityPrefabPool<CellScienceTreeItem1>(this, m_cellScienceItem1.gameObject, m_cellPool, new PoolSetting
		{
			maxCacheCount = 2
		});
		node2Pool = new UIEntityPrefabPool<CellScienceTreeItem2>(this, m_cellScienceItem2.gameObject, m_cellPool, new PoolSetting
		{
			maxCacheCount = 4
		});
		node3bPool = new UIEntityPrefabPool<CellScienceTreeItem3Buff>(this, m_cellScienceItem3b.gameObject, m_cellPool, new PoolSetting
		{
			maxCacheCount = 20
		});
		node3pPool = new UIEntityPrefabPool<CellScienceTreeItem3Product>(this, m_cellScienceItem3p.gameObject, m_cellPool, new PoolSetting
		{
			maxCacheCount = 20
		});
	}

	private void OnNavBindingInitCompleted()
	{
		if (m_scroll == null)
		{
			return;
		}
		m_scienceResetVersion++;
		int capturedVersion = m_scienceResetVersion;
		m_timer?.RemoveTimer("ScienceResetNavAfterTab");
		m_timer?.AddTimerOnce("ScienceResetNavAfterTab", (float _) =>
		{
			if (capturedVersion == m_scienceResetVersion && !(navigationBinding == null) && !(m_scroll == null))
			{
				navigationBinding.ClearSelectableObj();
				navigationBinding.ResetCurrentArea();
			}
		}, m_scroll.animTotalTime + 0.05f);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_PlayerLevel = AzurWorld.playerMgr.myPlayerData.baseInfoData.level;
		RegisterEvents();
		RegisterScrollFoldDrag();
		RegisterGamePadListeners();
		ApplyOptions(options);
		InitPage();
		m_timer.AddTimer("Update", OnUpdate);
		if (m_selectTreeId > 0)
		{
			m_maskActive.Value = true;
			m_timer.AddTimerOnce("firstJump", (float dt) =>
			{
				JumpToTechNode(m_selectTreeId, () =>
				{
					m_maskActive.Value = false;
					m_selectTechTreeId = null;
					OnSelectItem(m_selectTreeId, m_selectProductId);
				});
			}, 1.1f);
		}
		GameAudioManager.PlaySound("Play_SFX_System_UI_TechLine_Switch");
	}

	public void OnRefreshTopBar()
	{
		if (options is PageHomeScienceMainOptions { isFromEnterPage: not false })
		{
			AzurWorld.IntegrateMgr.TopBarModule?.SetTopBarMainBtnVisible(isShow: true);
			AzurWorld.IntegrateMgr.TopBarModule?.SetTopBarCloseBtnVisible(isShow: false);
		}
	}

	private bool IsTodayFirstOpen()
	{
		double timestamp = GameUtil.GetLocalUlongVal("HomeSciencePage_FirstEnterToday", 0uL);
		double nowServer = TimeUtility.NowServer;
		if (TimeUtility.IsSameDay(timestamp, nowServer))
		{
			return false;
		}
		GameUtil.SetLocalValue("HomeSciencePage_FirstEnterToday", (ulong)nowServer);
		return true;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		_inOpenAnima = false;
		ResetScrollScreenFitCache();
		m_timer?.AddTimerOnce("ScrollScreenFit", (float _) =>
		{
			TryRefreshScrollRightToScreenEdge(reload: false);
		}, 0f);
	}

	public override void OnClose()
	{
		m_timer?.ClearTimer();
		UnregisterEvents();
		UnregisterScrollFoldDrag();
		UnregisterGamePadListeners();
		SetTipShow(isShow: false);
		ClearCellData();
		m_hadPlayTabSound = false;
		m_skipRecommendJumpTabId = null;
		TechnologyStore.GetStore()?.CallLuaEvent("refreshDot");
		ClearSpecialUnlockTaskQueue(cancelRunningTask: true);
		base.OnClose();
		GameAudioManager.PlaySound("Play_SFX_System_UI_TechLine_Close");
	}

	private void OnUpdate(float dt)
	{
		if (_eventRefreshCount > 0)
		{
			_eventRefreshCount = 0;
			OnEventRefreshData();
		}
		if (m_hasFlipped && !m_hasCommittedFold && m_scroll != null && !m_scroll.isAnimating && !m_inputLocked && Mathf.Abs(m_lastRStickAxis.x) >= 0.8f)
		{
			int direction = ((m_lastRStickAxis.x > 0f) ? 1 : (-1));
			m_scroll.CommitFold(direction);
			LockInput();
			m_hasCommittedFold = true;
			m_timer?.RemoveTimer("RStickContinuousFold");
			m_timer?.AddTimerOnce("RStickContinuousFold", (float d) =>
			{
				m_hasCommittedFold = false;
			}, m_scroll.animTotalTime + 0.05f);
		}
		if (navigationBinding != null && InputManager.IsEnableGamePad && EventSystem.current != null && UIPageAreaStateMachine.instance.IsBindingInCurrentArea(navigationBinding, isPage: true) && (m_scroll == null || !m_scroll.isAnimating))
		{
			GameObject currentSelectedGameObject = EventSystem.current.currentSelectedGameObject;
			if (currentSelectedGameObject == null || !currentSelectedGameObject.activeInHierarchy)
			{
				navigationBinding.SetSelectedIndex(-1);
			}
		}
	}

	private void OnCanvasPreWillRender()
	{
		TryRefreshScrollRightToScreenEdge();
	}

	private void RegisterScrollScreenFitEvents()
	{
		if (!m_scrollScreenFitHooked)
		{
			Canvas.preWillRenderCanvases += OnCanvasPreWillRender;
			m_scrollScreenFitHooked = true;
		}
	}

	private void UnregisterScrollScreenFitEvents()
	{
		if (m_scrollScreenFitHooked)
		{
			Canvas.preWillRenderCanvases -= OnCanvasPreWillRender;
			m_scrollScreenFitHooked = false;
		}
	}

	private Canvas FindRootCanvas(RectTransform rectTransform)
	{
		m_canvasBuffer.Clear();
		rectTransform.GetComponentsInParent(includeInactive: false, m_canvasBuffer);
		if (m_canvasBuffer.Count == 0)
		{
			return null;
		}
		for (int num = m_canvasBuffer.Count - 1; num >= 0; num--)
		{
			if (m_canvasBuffer.get_Item(num).isRootCanvas)
			{
				return m_canvasBuffer.get_Item(num);
			}
		}
		return m_canvasBuffer.get_Item(0);
	}

	private static Vector2 GetCanvasViewSize(Canvas rootCanvas)
	{
		if (rootCanvas == null)
		{
			return new Vector2(Screen.width, Screen.height);
		}
		if (rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay || rootCanvas.renderMode == RenderMode.ScreenSpaceCamera)
		{
			Vector2 renderingDisplaySize = rootCanvas.renderingDisplaySize;
			float scaleFactor = rootCanvas.scaleFactor;
			return new Vector2(renderingDisplaySize.x / scaleFactor, renderingDisplaySize.y / scaleFactor);
		}
		RectTransform component = rootCanvas.GetComponent<RectTransform>();
		if (component != null)
		{
			return component.rect.size;
		}
		return new Vector2(Screen.width, Screen.height);
	}

	private void ResetScrollScreenFitCache()
	{
		m_lastCanvasViewSize = Vector2.zero;
		m_lastScreenWidth = 0;
		m_lastScreenHeight = 0;
	}

	private bool IsScrollRightMisaligned(RectTransform scrollRect, RectTransform canvasRect)
	{
		Vector3[] cornersBuffer = m_cornersBuffer1;
		Vector3[] cornersBuffer2 = m_cornersBuffer2;
		canvasRect.GetWorldCorners(cornersBuffer);
		scrollRect.GetWorldCorners(cornersBuffer2);
		return Mathf.Abs(cornersBuffer[2].x - cornersBuffer2[2].x) > 0.5f;
	}

	private void AdjustScrollRightToScreenEdge()
	{
		if (m_scroll == null)
		{
			return;
		}
		RectTransform rectTransform = m_scroll.transform as RectTransform;
		if (rectTransform == null)
		{
			return;
		}
		RectTransform rectTransform2 = rectTransform.parent as RectTransform;
		if (rectTransform2 == null)
		{
			return;
		}
		Canvas canvas = FindRootCanvas(rectTransform);
		if (!(canvas == null))
		{
			RectTransform rectTransform3 = canvas.transform as RectTransform;
			if (!(rectTransform3 == null))
			{
				Vector3[] cornersBuffer = m_cornersBuffer1;
				Vector3[] cornersBuffer2 = m_cornersBuffer2;
				rectTransform3.GetWorldCorners(cornersBuffer);
				rectTransform2.GetWorldCorners(cornersBuffer2);
				float x = rectTransform2.InverseTransformPoint(cornersBuffer[2]).x;
				float x2 = rectTransform2.InverseTransformPoint(cornersBuffer2[2]).x;
				Vector2 offsetMax = rectTransform.offsetMax;
				offsetMax.x = x - x2;
				rectTransform.offsetMax = offsetMax;
			}
		}
	}

	private void TryRefreshScrollRightToScreenEdge(bool reload = true)
	{
		if (m_isRefreshingScrollScreenFit || m_scroll == null)
		{
			return;
		}
		RectTransform rectTransform = m_scroll.transform as RectTransform;
		if (rectTransform == null)
		{
			return;
		}
		Canvas canvas = FindRootCanvas(rectTransform);
		RectTransform rectTransform2 = ((canvas != null) ? (canvas.transform as RectTransform) : null);
		Vector2 canvasViewSize = GetCanvasViewSize(canvas);
		bool num = m_lastScreenWidth != Screen.width || m_lastScreenHeight != Screen.height || m_lastOrientation != Screen.orientation || m_lastCanvasViewSize != canvasViewSize;
		bool flag = rectTransform2 != null && IsScrollRightMisaligned(rectTransform, rectTransform2);
		if (!num && !flag)
		{
			return;
		}
		m_isRefreshingScrollScreenFit = true;
		try
		{
			m_lastScreenWidth = Screen.width;
			m_lastScreenHeight = Screen.height;
			m_lastOrientation = Screen.orientation;
			m_lastCanvasViewSize = canvasViewSize;
			AdjustScrollRightToScreenEdge();
			if ((m_scroll.totalCount > 0) & reload)
			{
				m_scroll.ReloadData(isReload: true);
			}
		}
		finally
		{
			m_isRefreshingScrollScreenFit = false;
		}
	}

	private void ClearCellData()
	{
		int key;
		foreach (KeyValuePair<int, List<CellScienceTreeItemData>> item in itemDataByGridX)
		{
			item.Deconstruct(out key, out var value);
			List<CellScienceTreeItemData> list = value;
			foreach (CellScienceTreeItemData item2 in list)
			{
				ClassManager.Free(item2);
			}
			list.Clear();
			AzurCollectionPool<List<CellScienceTreeItemData>, CellScienceTreeItemData>.Release(list);
		}
		itemDataByGridX.Clear();
		foreach (KeyValuePair<int, List<CellScienceTreeLineData>> item3 in lineDataByGridX)
		{
			item3.Deconstruct(out key, out var value2);
			List<CellScienceTreeLineData> list2 = value2;
			foreach (CellScienceTreeLineData item4 in list2)
			{
				ClassManager.Free(item4);
			}
			list2.Clear();
			AzurCollectionPool<List<CellScienceTreeLineData>, CellScienceTreeLineData>.Release(list2);
		}
		lineDataByGridX.Clear();
	}

	private void RegisterScrollFoldDrag()
	{
		if (!(m_scroll == null) && !m_scrollDragHooked)
		{
			LScrollFold scroll = m_scroll;
			scroll.onBeginDrag = (Action)Delegate.Combine(scroll.onBeginDrag, new Action(OnScrollFoldBeginDrag));
			m_scrollDragHooked = true;
		}
	}

	private void UnregisterScrollFoldDrag()
	{
		if (!(m_scroll == null) && m_scrollDragHooked)
		{
			LScrollFold scroll = m_scroll;
			scroll.onBeginDrag = (Action)Delegate.Remove(scroll.onBeginDrag, new Action(OnScrollFoldBeginDrag));
			m_scrollDragHooked = false;
		}
	}

	private void RegisterGamePadListeners()
	{
		if (!m_gamePadListenersHooked)
		{
			InputManager.AddAxisListener(InputManager.EInputAxisType.ECommonRStickMove, OnRightStickScroll);
			InputManager.AddKeyListener(EInputKeyType.ECommonPrevTab, OnPrevTab);
			InputManager.AddKeyListener(EInputKeyType.ECommonNextTab, OnNextTab);
			m_gamePadListenersHooked = true;
		}
	}

	private void UnregisterGamePadListeners()
	{
		if (m_gamePadListenersHooked)
		{
			InputManager.RemoveAxisListener(InputManager.EInputAxisType.ECommonRStickMove, OnRightStickScroll);
			InputManager.RemoveKeyListener(EInputKeyType.ECommonPrevTab, OnPrevTab);
			InputManager.RemoveKeyListener(EInputKeyType.ECommonNextTab, OnNextTab);
			m_gamePadListenersHooked = false;
		}
	}

	private void OnPrevTab(bool isPress)
	{
		if ((!(UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState) || !(pageAreaState.areaName != "Default")) && isPress && !m_inputLocked && (!(m_scroll != null) || !m_scroll.isAnimating) && m_selectTabId.HasValue && m_tabId2TechType.Count != 0)
		{
			List<int> list = m_tabId2TechType.Keys.OrderBy((int x) => x).ToList();
			int num = list.IndexOf(m_selectTabId.Value);
			if (num >= 0)
			{
				int index = (num - 1 + list.Count) % list.Count;
				m_moduleCommonTab.Value?.SetSelectTabId(list.get_Item(index));
			}
		}
	}

	private void OnNextTab(bool isPress)
	{
		if ((!(UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState) || !(pageAreaState.areaName != "Default")) && !m_inputLocked && (!(m_scroll != null) || !m_scroll.isAnimating) && m_selectTabId.HasValue && m_tabId2TechType.Count != 0)
		{
			List<int> list = m_tabId2TechType.Keys.OrderBy((int x) => x).ToList();
			int num = list.IndexOf(m_selectTabId.Value);
			if (num >= 0)
			{
				int index = (num + 1) % list.Count;
				m_moduleCommonTab.Value?.SetSelectTabId(list.get_Item(index));
			}
		}
	}

	private void OnRightStickScroll(Vector2 axis)
	{
		if (UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState && pageAreaState.areaName != "Default")
		{
			return;
		}
		m_lastRStickAxis = axis;
		if (m_inputLocked)
		{
			return;
		}
		if (!InputManager.IsEnableGamePad)
		{
			if (m_stickActive)
			{
				m_scroll?.CancelFoldPreview();
				m_stickActive = false;
				m_hasCommittedFold = false;
				m_hasFlipped = false;
			}
			return;
		}
		float num = Mathf.Abs(axis.x);
		int direction = ((axis.x > 0f) ? 1 : (-1));
		if (num == 0f)
		{
			if (m_stickActive && !m_hasFlipped)
			{
				m_scroll?.CancelFoldPreview();
			}
			m_stickActive = false;
			m_hasCommittedFold = false;
			m_hasFlipped = false;
		}
		else if (num >= 0.8f)
		{
			if (!m_hasCommittedFold && (m_scroll == null || !m_scroll.isAnimating))
			{
				m_scroll?.CommitFold(direction);
				LockInput();
				m_hasCommittedFold = true;
				m_hasFlipped = true;
				m_stickActive = false;
				m_timer?.RemoveTimer("RStickContinuousFold");
				m_timer?.AddTimerOnce("RStickContinuousFold", (float dt) =>
				{
					m_hasCommittedFold = false;
				}, (m_scroll != null) ? (m_scroll.animTotalTime + 0.05f) : 0.35f);
			}
		}
		else if (!m_hasFlipped && (!(m_scroll != null) || !m_scroll.isAnimating))
		{
			m_hasCommittedFold = false;
			m_stickActive = true;
			float a = num / 0.8f;
			a = Mathf.Min(a, 0.85f);
			m_scroll?.SetFoldPreview(a, direction);
		}
	}

	public override bool GamepadEsc()
	{
		if (!InputManager.IsEnableGamePad)
		{
			return false;
		}
		if (UIPageAreaStateMachine.instance.CurrentState is PageAreaState { areaName: "AreaTips" } && m_moduleRight.Value != null)
		{
			SetTipShow(isShow: false);
		}
		return base.GamepadEsc();
	}

	private void LockInput()
	{
		m_inputLocked = true;
		m_maskActive.Value = true;
		float interval = ((m_scroll != null) ? (m_scroll.animTotalTime + 0.05f) : 0.35f);
		m_timer?.RemoveTimer("InputLock");
		m_timer?.AddTimerOnce("InputLock", (float _) =>
		{
			m_inputLocked = false;
			m_maskActive.Value = false;
		}, interval);
	}

	private void OnScrollFoldBeginDrag()
	{
		SetTipShow(isShow: false);
	}

	public void OnModuleEvent(UIEntity sender, E_Event eve, int techTreeId)
	{
		if (eve == E_Event.SelectItem)
		{
			OnSelectItem(techTreeId);
		}
	}

	public bool Check(UIOptions options)
	{
		return AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(702);
	}

	private void ApplyOptions(UIOptions option)
	{
		if (option is PageHomeScienceMainOptions pageHomeScienceMainOptions)
		{
			if (pageHomeScienceMainOptions.isTopLayer && m_rootTrans != null)
			{
				m_rootTrans.gameObject.layer = 15;
			}
			if (pageHomeScienceMainOptions.selectTreeId > 0)
			{
				TDHomeTechnologyTree data = TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetData(pageHomeScienceMainOptions.selectTreeId);
				if (data == default(TDHomeTechnologyTree))
				{
					m_selectType = pageHomeScienceMainOptions.selectType;
					return;
				}
				m_selectType = data.category;
				m_selectTreeId = pageHomeScienceMainOptions.selectTreeId;
				m_selectProductId = pageHomeScienceMainOptions.productId;
			}
			else
			{
				m_selectType = pageHomeScienceMainOptions.selectType;
			}
		}
		else
		{
			if (!(option is LuaUIOptions { table: not null, table: var table }))
			{
				return;
			}
			if (table.ContainsKey("selectType"))
			{
				m_selectType = table.Get<int>("selectType");
			}
			if (table.ContainsKey("isTopLayer") && table.Get<bool>("isTopLayer") && m_rootTrans != null)
			{
				m_rootTrans.gameObject.layer = 15;
			}
			if (!table.ContainsKey("selectTreeId"))
			{
				return;
			}
			m_selectTreeId = table.Get<int>("selectTreeId");
			TDHomeTechnologyTree data2 = TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetData(m_selectTreeId);
			if (data2 == default(TDHomeTechnologyTree))
			{
				m_selectTreeId = 0;
				return;
			}
			m_selectType = data2.category;
			if (table.ContainsKey("productId"))
			{
				m_selectProductId = table.Get<int>("productId");
			}
		}
	}

	private void RegisterEvents()
	{
		RegisterScrollScreenFitEvents();
		if (EventAdapter<ETechnologyEvent>.instance == null)
		{
			EventAdapter<ETechnologyEvent>.CreateInstance();
		}
		EventAdapter<ETechnologyEvent>.instance.RegisterEvent(ETechnologyEvent.SyncTechTypeInfo, OnTechnologyEvent);
		EventAdapter<ETechnologyEvent>.instance.RegisterEvent(ETechnologyEvent.SyncTechInfo, OnTechnologyEvent);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshPlayerBaseDataEvent, OnEventPlayerLevelChange);
	}

	private void UnregisterEvents()
	{
		UnregisterScrollScreenFitEvents();
		if (EventAdapter<ETechnologyEvent>.instance != null)
		{
			EventAdapter<ETechnologyEvent>.instance.UnregisterEvent(ETechnologyEvent.SyncTechTypeInfo, OnTechnologyEvent);
			EventAdapter<ETechnologyEvent>.instance.UnregisterEvent(ETechnologyEvent.SyncTechInfo, OnTechnologyEvent);
			AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshPlayerBaseDataEvent, OnEventPlayerLevelChange);
		}
	}

	private void OnTechnologyEvent(ETechnologyEvent id, VarList args)
	{
		_eventRefreshCount++;
	}

	private void OnEventPlayerLevelChange(EPlayerEvent id, VarList args = null)
	{
		if (AzurWorld.playerMgr.myPlayerData.baseInfoData.level != m_PlayerLevel)
		{
			m_PlayerLevel = AzurWorld.playerMgr.myPlayerData.baseInfoData.level;
			_eventRefreshCount++;
		}
	}

	private void InitPage()
	{
		m_listTechnologyTreeItem.Clear();
		m_treeItemDic.Clear();
		m_recommendTechTreeId = 0;
		InitTabs();
		SetTipShow(isShow: false);
	}

	private void InitTabs()
	{
		m_tabId2TechType.Clear();
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, TDHomeTechnologyType> item in TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>.GetInstance())
		{
			TDHomeTechnologyType value = item.Value;
			int num = value.categroy + 600;
			list.Add(num);
			m_tabId2TechType.set_Item(num, value.categroy);
		}
		list.Sort();
		List<string> list2 = new List<string>(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			int num2 = m_tabId2TechType.get_Item(list.get_Item(i));
			list2.Add($"HomeTechnologyType_{num2}");
		}
		m_moduleCommonTab.Value?.SetData(list, OnSelectTabItem, m_selectType, list2);
		if (list.Count > 0)
		{
			int value2 = ((m_selectType > 0) ? (m_selectType - 1) : 0);
			value2 = Mathf.Clamp(value2, 0, list.Count - 1);
			OnSelectTabItem(list.get_Item(value2));
		}
	}

	private void OnSelectTabItem(int tabId)
	{
		bool jumpToRecommend = true;
		if (m_skipRecommendJumpTabId.HasValue)
		{
			jumpToRecommend = m_skipRecommendJumpTabId.Value != tabId;
			m_skipRecommendJumpTabId = null;
		}
		SelectTabInternal(tabId, jumpToRecommend);
	}

	private void SelectTabInternal(int tabId, bool jumpToRecommend)
	{
		if (m_inputLocked || (m_selectTabId.HasValue && m_selectTabId.Value == tabId))
		{
			return;
		}
		if (m_hadPlayTabSound)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_Tech_Tab_Click");
		}
		m_hadPlayTabSound = true;
		m_selectTabId = tabId;
		m_selectTechTreeId = null;
		int currentTechType = m_CurrentTechType;
		int num = (m_tabId2TechType.TryGetValue(tabId, out var value) ? value : 0);
		if (num > 0)
		{
			ClearSpecialUnlockTaskQueue(cancelRunningTask: true);
			bool flag = BuildSpecialUnlockShow(num);
			TDCurrency data = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(205);
			m_imgPointIcon.Value = data.icon.GetValueOrDefault(0);
			TDHomeTechnologyType data2 = TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>.GetData(currentTechType);
			if (data2.categroy > 0)
			{
				m_imgDecblack.LoadSprite(data2.typeBg.GetValueOrDefault(0), isAtlas: false);
			}
			UpdateScienceTree(num, jumpToRecommend && !flag);
			RefreshTabInfo(num);
			SetTipShow(isShow: false);
			if (!flag && currentTechType != num && navigationBinding != null && m_scroll != null)
			{
				ResetGamepadHandle();
			}
			RunSpecialUnlockTaskQueue().Forget();
		}
	}

	private void OnSelectItem(int techTreeId, int productId = 0)
	{
		if (m_selectTechTreeId.HasValue && m_selectTechTreeId.Value == techTreeId)
		{
			SetTipShow(isShow: false);
			return;
		}
		int oldTechTreeId = m_selectTechTreeId.GetValueOrDefault();
		m_selectTechTreeId = techTreeId;
		SelectByParent(techTreeId, oldTechTreeId);
		if (techTreeId > 0)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_Tech_Icon_Choose");
		}
		if (TryGetSelectedItemRect(techTreeId, out var rect) && !IsTargetFullyInViewport(rect) && m_scroll != null && m_scroll.FoldLeftOnce())
		{
			m_timer?.AddTimerOnce("HomeScienceFoldShowDetail", (float _) =>
			{
				if (m_selectTechTreeId.HasValue && m_selectTechTreeId.Value == techTreeId)
				{
					SelectByParent(techTreeId, oldTechTreeId);
					ShowPageTechnologyDetail(techTreeId, productId);
				}
			}, m_scroll.animTotalTime);
		}
		else
		{
			ShowPageTechnologyDetail(techTreeId, productId);
		}
	}

	private void ClearSelect()
	{
		int lastTechTreeId = (m_selectTechTreeId.HasValue ? m_selectTechTreeId.Value : 0);
		m_selectTechTreeId = null;
		SelectByParent(0, lastTechTreeId);
	}

	private void SelectByParent(int techTreeId, int lastTechTreeId)
	{
		if (m_listScienceGroupList == null)
		{
			return;
		}
		foreach (var item in EnumerateActiveGroupCells())
		{
			item.cell.SelectByParent(techTreeId, lastTechTreeId);
		}
	}

	private void ShowPageTechnologyDetail(int techTreeId, int productId = 0)
	{
		if (techTreeId > 0)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_Tech_Detail_Show");
		}
		SetTipShow(isShow: true, techTreeId, productId);
		UpdateDetailPanelPosition(techTreeId);
	}

	private void SetTipShow(bool isShow, int techTreeId = 0, int productId = 0)
	{
		ModuleHomeScienceRight value = m_moduleRight.Value;
		if (value == null)
		{
			return;
		}
		if (isShow && techTreeId > 0)
		{
			value.Open(techTreeId, productId);
			if (UIPageAreaStateMachine.instance.CurrentState is PageAreaState { areaName: "Default" })
			{
				UIPageAreaStateMachine.instance.RequireSwitchArea(name, "AreaTips");
			}
		}
		else
		{
			value.Close();
		}
	}

	private bool TryGetSelectedItemRect(int techTreeId, out RectTransform rect)
	{
		rect = null;
		foreach (var item2 in EnumerateActiveGroupCells())
		{
			if (item2.cell != null && item2.cell.TryGetItem(techTreeId, out var item) && item != null && item.data.type != TechTreeNodeType.Tire1Left)
			{
				rect = item.gameObject.transform as RectTransform;
				return rect != null;
			}
		}
		return false;
	}

	private bool IsTargetFullyInViewport(RectTransform target)
	{
		if (target == null || m_scroll == null || m_scroll.viewport == null)
		{
			return true;
		}
		RectTransform viewport = m_scroll.viewport;
		Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(viewport, target);
		Rect rect = viewport.rect;
		return bounds.max.x <= rect.xMax;
	}

	private Bounds GetRectTransformSelfBounds(RectTransform rootRect, RectTransform target)
	{
		Vector3[] cornersBuffer = m_cornersBuffer1;
		target.GetWorldCorners(cornersBuffer);
		Vector3 vector = rootRect.InverseTransformPoint(cornersBuffer[0]);
		Vector3 vector2 = vector;
		for (int i = 1; i < cornersBuffer.Length; i++)
		{
			Vector3 rhs = rootRect.InverseTransformPoint(cornersBuffer[i]);
			vector = Vector3.Min(vector, rhs);
			vector2 = Vector3.Max(vector2, rhs);
		}
		Bounds result = default;
		result.SetMinMax(vector, vector2);
		return result;
	}

	private void UpdateDetailPanelPosition(int techTreeId)
	{
		ModuleHomeScienceRight value = m_moduleRight.Value;
		if (value == null || !TryGetSelectedItemRect(techTreeId, out var rect))
		{
			return;
		}
		RectTransform rectTransform = value.gameObject.transform as RectTransform;
		if (rectTransform == null)
		{
			return;
		}
		rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 556f);
		RectTransform rectTransform2 = ((m_rootTrans != null) ? m_rootTrans : (rectTransform.parent as RectTransform));
		if (!(rectTransform2 == null))
		{
			Bounds rectTransformSelfBounds = GetRectTransformSelfBounds(rectTransform2, rect);
			float xMin = rectTransform2.rect.xMin;
			float xMax = rectTransform2.rect.xMax;
			float num = xMax - rectTransformSelfBounds.max.x;
			float num2 = rectTransformSelfBounds.min.x - xMin;
			Vector2 pivot = rectTransform.pivot;
			float x;
			if (num >= 566f)
			{
				x = rectTransformSelfBounds.max.x + 10f + 556f * pivot.x;
			}
			else if (num2 >= 566f)
			{
				x = rectTransformSelfBounds.min.x - 10f - 556f * (1f - pivot.x);
			}
			else
			{
				x = ((!(num >= num2)) ? Mathf.Max(xMin + 556f * pivot.x, rectTransformSelfBounds.min.x - 10f - 556f * (1f - pivot.x)) : Mathf.Min(xMax - 556f * (1f - pivot.x), rectTransformSelfBounds.max.x + 10f + 556f * pivot.x));
			}
			float value2 = rectTransformSelfBounds.center.y - (pivot.y - 0.25f) * 797.1f;
			value2 = Math.Clamp(value2, -231f, 196f);
			Vector2 anchoredPosition = rectTransform.anchoredPosition;
			anchoredPosition.x = x;
			anchoredPosition.y = value2;
			rectTransform.anchoredPosition = anchoredPosition;
		}
	}

	private void OnEventRefreshData()
	{
		if (m_selectTabId.HasValue)
		{
			int num = (m_tabId2TechType.TryGetValue(m_selectTabId.Value, out var value) ? value : 0);
			if (num > 0)
			{
				UpdateScienceTree(num, jump: false);
				RefreshTabInfo(num);
			}
		}
	}

	private void RefreshTabInfo(int technologyType)
	{
		TechnologyStore store = TechnologyStore.GetStore();
		if (store?.getTechTypeInfo(technologyType) != null)
		{
			TDHomeTechnologyType data = TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>.GetData(technologyType);
			if (!(data == default(TDHomeTechnologyType)))
			{
				m_playerLevel.Value = $"Lv.{m_PlayerLevel}";
				m_txtName.Value = data.technologyName.ToString();
				m_txtNameEnglish.Value = data.english;
				m_imgTypeDec.LoadSprite(data.typeBg.GetValueOrDefault(0), isAtlas: false);
				m_currencyId = 205;
				TDCurrency data2 = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(m_currencyId);
				m_txtPoint.Value = ((data2 != default(TDCurrency)) ? data2.name.ToString() : string.Empty);
				m_txtPointCnt.Value = store.TechnologyPoint.ToString();
			}
		}
	}

	private void OnClickPoint()
	{
		if (m_currencyId > 0)
		{
			LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", 10, m_currencyId);
		}
	}

	private void OnClickSearch()
	{
		UIManager.Open("PageScienceSearch", new PageScienceSearchOptions
		{
			jumpCallBack = OnSearchJumpToTechNode
		});
	}

	private void OnSearchJumpToTechNode(int techTreeId, int productId)
	{
		JumpToTechNode(techTreeId, () =>
		{
			if (UIPageAreaStateMachine.instance.CurrentState is PageAreaState { areaName: "SearchArea" })
			{
				UIPageAreaStateMachine.instance.Pop();
			}
			if ((bool)navigationBinding)
			{
				navigationBinding.ClearSelectableObj();
			}
			m_selectTechTreeId = null;
			OnSelectItem(techTreeId, productId);
		});
	}

	private void JumpToTechNode(int techTreeId, Action callback = null, bool ignoreShowQueue = false)
	{
		if (techTreeId <= 0)
		{
			return;
		}
		TDHomeTechnologyTree data = TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetData(techTreeId);
		if (data == default(TDHomeTechnologyTree))
		{
			return;
		}
		OnSelectItem(0);
		int num = data.category + 600;
		bool flag = m_selectTabId.HasValue && m_selectTabId.Value == num;
		if (!flag)
		{
			m_skipRecommendJumpTabId = num;
			m_moduleCommonTab.Value?.SetSelectTabId(num);
		}
		if (!ignoreShowQueue)
		{
			bool num2;
			if (!flag)
			{
				if (IsSpecialUnlockQueueRunning)
				{
					goto IL_00ca;
				}
				num2 = SpecialUnlockTaskCount > 0;
			}
			else
			{
				num2 = BuildSpecialUnlockShow(data.category);
			}
			if (num2)
			{
				goto IL_00ca;
			}
		}
		bool flag2 = true;
		if (TryGetSelectedItemRect(techTreeId, out var rect))
		{
			flag2 = !IsTargetFullyInViewport(rect);
		}
		if (flag2 && m_treeItemDic.TryGetValue(techTreeId, out var value))
		{
			int index = Mathf.Max(0, value.gridX - 1);
			m_scroll?.ScrollToIndex(index, needAnim: true);
		}
		if (flag2 && m_scroll != null)
		{
			m_timer?.AddTimerOnce("HomeScienceJumpToTechNode", (float _) =>
			{
				callback?.Invoke();
			}, m_scroll.animTotalTime + 0.05f);
		}
		else
		{
			callback?.Invoke();
		}
		return;
		IL_00ca:
		EnqueueSpecialUnlockTask($"JumpToTechNode{techTreeId}", async (CancellationToken token) =>
		{
			await WaitJumpToTechNodeAsync(techTreeId, token);
			callback?.Invoke();
		});
		if (!IsSpecialUnlockQueueRunning)
		{
			RunSpecialUnlockTaskQueue().Forget();
		}
	}

	private void UpdateScienceTree(int technologyType, bool jump)
	{
		if (bind == null)
		{
			return;
		}
		bool flag = false;
		if (technologyType != m_CurrentTechType)
		{
			ClearCellData();
			flag = true;
		}
		m_CurrentTechType = technologyType;
		if (!m_listTechnologyTreeItem.TryGetValue(technologyType, out var value))
		{
			value = BuildTreeItems(technologyType);
			m_listTechnologyTreeItem.set_Item(technologyType, value);
		}
		m_recommendTechTreeId = GetRecommendTechTreeId(value);
		BuildTreeCellData(flag);
		bool flag2 = !jump;
		if (flag || !flag2 || m_groupDataList.Count == 0)
		{
			SetGroupData(value);
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_groupContentTrans);
		}
		RefreshActiveGroupCells(flag);
		if (jump)
		{
			int firstSelectId = GetFirstSelectId(technologyType);
			if (firstSelectId > 0 && m_treeItemDic.TryGetValue(firstSelectId, out var value2))
			{
				int gridX = value2.gridX;
				m_scroll?.ScrollToIndex(gridX - 1, needAnim: true);
			}
		}
	}

	private int GetRecommendTechTreeId(List<TechTreeGroup> treeItems)
	{
		TechnologyStore store = TechnologyStore.GetStore();
		if (store == null || treeItems == null || treeItems.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (TechTreeGroup treeItem in treeItems)
		{
			if (treeItem == null || treeItem.items == null || treeItem.items.Count == 0 || treeItem.level > m_PlayerLevel)
			{
				continue;
			}
			foreach (TechTreeItem item in treeItem.items)
			{
				if (item != null && !(item.tplTechTree == default(TDHomeTechnologyTree)) && item.tplTechTree.isRecommend == 1 && (item.nodeType == TechTreeNodeType.Tire2 || item.nodeType == TechTreeNodeType.Tire3Buff) && store.GetTechnologyNodeStatus(item.techTreeId) != TechnologyNodeStatus.MaxLevel)
				{
					num = item.techTreeId;
					break;
				}
			}
			if (num > 0)
			{
				break;
			}
		}
		return num;
	}

	private List<TechTreeGroup> BuildTreeItems(int technologyType)
	{
		Dictionary<int, TechTreeItem> dictionary = new Dictionary<int, TechTreeItem>();
		Dictionary<int, TechTreeGroup> dictionary2 = new Dictionary<int, TechTreeGroup>();
		foreach (KeyValuePair<int, TDHomeTechnologyTree> item in TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetInstance())
		{
			TDHomeTechnologyTree value = item.Value;
			if (value.category != technologyType)
			{
				continue;
			}
			TechTreeItem techTreeItem = new TechTreeItem
			{
				techTreeId = value.id,
				tplTechTree = value,
				nextIds = ((value.posttechnologyTypeId != null) ? new List<int>(value.posttechnologyTypeId) : new List<int>()),
				nextFromPoints = ((value.posttechnologyFromIndex != null) ? new List<int>(value.posttechnologyFromIndex) : new List<int>()),
				prevIds = ((value.pretechnologyTypeId != null) ? new List<int>(value.pretechnologyTypeId) : new List<int>()),
				prevToPoints = ((value.pretechnologyToIndex != null) ? new List<int>(value.pretechnologyToIndex) : new List<int>()),
				gridX = value.locationX,
				gridY = value.locationY
			};
			dictionary.set_Item(techTreeItem.techTreeId, techTreeItem);
			switch (value.nodeType)
			{
			case 1:
			{
				techTreeItem.nodeType = TechTreeNodeType.Tire1Left;
				TechTreeItem techTreeItem2 = (techTreeItem.partTree = new TechTreeItem
				{
					techTreeId = value.id,
					nodeType = TechTreeNodeType.Tire1Right,
					tplTechTree = value,
					nextIds = ((value.posttechnologyTypeId != null) ? new List<int>(value.posttechnologyTypeId) : new List<int>()),
					nextFromPoints = ((value.posttechnologyFromIndex != null) ? new List<int>(value.posttechnologyFromIndex) : new List<int>()),
					prevIds = ((value.pretechnologyTypeId != null) ? new List<int>(value.pretechnologyTypeId) : new List<int>()),
					prevToPoints = ((value.pretechnologyToIndex != null) ? new List<int>(value.pretechnologyToIndex) : new List<int>()),
					gridX = value.locationX + 1,
					gridY = value.locationY,
					partTree = techTreeItem
				});
				dictionary.set_Item(techTreeItem2.techTreeId, techTreeItem2);
				if (!dictionary2.TryGetValue(value.locationX + 1, out var value2))
				{
					value2 = new TechTreeGroup
					{
						posX = value.locationX + 1,
						level = 0,
						items = new List<TechTreeItem>()
					};
					dictionary2.set_Item(value.locationX + 1, value2);
				}
				value2.items.Add(techTreeItem2);
				break;
			}
			case 2:
				techTreeItem.nodeType = TechTreeNodeType.Tire2;
				break;
			case 3:
			{
				TDHomeTechnology data = TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetData(TechnologyStore.GetStore().GetTechnologyTplId(techTreeItem.techTreeId, 1));
				if (data.buffId != null && data.buffId.Count > 0)
				{
					techTreeItem.nodeType = TechTreeNodeType.Tire3Buff;
				}
				else
				{
					techTreeItem.nodeType = TechTreeNodeType.Tire3Product;
				}
				break;
			}
			}
			if (!dictionary2.TryGetValue(value.locationX, out var value3))
			{
				int level = 0;
				if (techTreeItem.nodeType != TechTreeNodeType.Tire1Left && techTreeItem.nodeType != TechTreeNodeType.Tire1Right)
				{
					TDHomeTechnology data2 = TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetData(TechnologyStore.GetStore().GetTechnologyTplId(techTreeItem.techTreeId, 1));
					if (data2.unlockCondi1 != null && data2.unlockCondi1.Count > 0 && data2.unlockCondi1.get_Item(0).get_Item(0) == 2004)
					{
						level = data2.unlockCondi1.get_Item(0).get_Item(1);
					}
				}
				value3 = new TechTreeGroup
				{
					posX = value.locationX,
					level = level,
					items = new List<TechTreeItem>()
				};
				dictionary2.set_Item(value.locationX, value3);
			}
			value3.items.Add(techTreeItem);
		}
		BuildLinkLines(dictionary, dictionary2);
		List<TechTreeGroup> list = dictionary2.Values.ToList();
		list.Sort((TechTreeGroup a, TechTreeGroup b) => a.posX.CompareTo(b.posX));
		int num;
		for (num = 0; num < list.Count - 1; num++)
		{
			int posX = list.get_Item(num).posX;
			int num2 = list.get_Item(num + 1).posX - posX;
			if (num2 > 1)
			{
				for (int num3 = 1; num3 < num2; num3++)
				{
					list.Insert(num + num3, new TechTreeGroup
					{
						posX = posX + num3,
						items = new List<TechTreeItem>()
					});
				}
			}
			num += num2 - 1;
		}
		foreach (KeyValuePair<int, TechTreeItem> item2 in dictionary)
		{
			TechTreeItem value4 = item2.Value;
			m_treeItemDic.set_Item(value4.techTreeId, value4);
		}
		if (list.Count > 0 && list.Count % 2 == 1)
		{
			TechTreeGroup techTreeGroup = list.get_Item(list.Count - 1);
			list.Add(new TechTreeGroup
			{
				posX = techTreeGroup.posX + 1,
				items = new List<TechTreeItem>(),
				isEnd = false
			});
		}
		return list;
	}

	private void BuildLinkLines(Dictionary<int, TechTreeItem> itemDic, Dictionary<int, TechTreeGroup> groupDict)
	{
		foreach (KeyValuePair<int, TechTreeItem> item in itemDic)
		{
			TechTreeItem value = item.Value;
			if (value.nodeType == TechTreeNodeType.Tire1Left)
			{
				continue;
			}
			List<int> nextIds = value.nextIds;
			List<int> nextFromPoints = value.nextFromPoints;
			int gridX = value.gridX;
			for (int i = 0; i < nextIds.Count; i++)
			{
				int num = nextIds.get_Item(i);
				int pointIndex = nextFromPoints.get_Item(i);
				TechTreeNodeType nodeType = value.nodeType;
				int lineIndex = GetLineIndex(nodeType, value.gridY, pointIndex);
				if (itemDic.TryGetValue(num, out var value2))
				{
					int index = value2.prevIds.IndexOf(value.techTreeId);
					int pointIndex2 = value2.prevToPoints.get_Item(index);
					TechTreeNodeType nodeType2 = value2.nodeType;
					int num2 = ((nodeType2 == TechTreeNodeType.Tire1Right) ? (value2.gridX - 1) : value2.gridX);
					int lineIndex2 = GetLineIndex(nodeType2, value2.gridY, pointIndex2);
					EnsureGroupLines(groupDict, gridX);
					EnsureGroupLines(groupDict, num2);
					TechTreeGroup techTreeGroup = groupDict.get_Item(gridX);
					TechTreeGroup techTreeGroup2 = groupDict.get_Item(num2);
					AddTechTreeLineData(techTreeGroup.rightHorizonLine, lineIndex, value.techTreeId, num);
					AddTechTreeLineData(techTreeGroup2.leftHorizonLine, lineIndex2, value.techTreeId, num);
					for (int j = gridX + 1; j < num2; j++)
					{
						EnsureGroupLines(groupDict, j);
						TechTreeGroup techTreeGroup3 = groupDict.get_Item(j);
						AddTechTreeLineData(techTreeGroup3.leftHorizonLine, lineIndex2, value.techTreeId, num);
						AddTechTreeLineData(techTreeGroup3.rightHorizonLine, lineIndex2, value.techTreeId, num);
					}
					for (int k = lineIndex; k < lineIndex2; k++)
					{
						AddTechTreeLineData(techTreeGroup.verticleLine, k, value.techTreeId, num);
					}
					for (int l = lineIndex2; l < lineIndex; l++)
					{
						AddTechTreeLineData(techTreeGroup.verticleLine, l, value.techTreeId, num);
					}
				}
				else
				{
					MJLog.LogError("不存在的连接科技节点:{0}", num, ELogModule.UIMgr);
				}
			}
		}
	}

	private void EnsureGroupLines(Dictionary<int, TechTreeGroup> groupDict, int posX)
	{
		if (!groupDict.TryGetValue(posX, out var value))
		{
			value = new TechTreeGroup
			{
				posX = posX,
				leftHorizonLine = new Dictionary<int, TechTreeLine>(),
				rightHorizonLine = new Dictionary<int, TechTreeLine>(),
				verticleLine = new Dictionary<int, TechTreeLine>()
			};
			groupDict.set_Item(posX, value);
			return;
		}
		TechTreeGroup techTreeGroup = value;
		if (techTreeGroup.leftHorizonLine == null)
		{
			techTreeGroup.leftHorizonLine = new Dictionary<int, TechTreeLine>();
		}
		techTreeGroup = value;
		if (techTreeGroup.rightHorizonLine == null)
		{
			techTreeGroup.rightHorizonLine = new Dictionary<int, TechTreeLine>();
		}
		techTreeGroup = value;
		if (techTreeGroup.verticleLine == null)
		{
			techTreeGroup.verticleLine = new Dictionary<int, TechTreeLine>();
		}
	}

	private void AddTechTreeLineData(Dictionary<int, TechTreeLine> lineDict, int index, int preId, int nextId)
	{
		if (!lineDict.TryGetValue(index, out var value))
		{
			value = new TechTreeLine
			{
				index = index,
				linkPairs = new List<TechLinkPair>()
			};
			lineDict.set_Item(index, value);
		}
		value.linkPairs.Add(new TechLinkPair
		{
			preId = preId,
			nextId = nextId
		});
	}

	private int GetLineIndex(TechTreeNodeType type, int posY, int pointIndex)
	{
		int result = 0;
		switch (type)
		{
		case TechTreeNodeType.Tire1Left:
		case TechTreeNodeType.Tire1Right:
		case TechTreeNodeType.Tire2:
			result = (posY - 1) * 2 + pointIndex;
			break;
		case TechTreeNodeType.Tire3Buff:
		case TechTreeNodeType.Tire3Product:
			result = (posY - 1) * 2 + pointIndex;
			break;
		}
		return result;
	}

	private void SetGroupData(List<TechTreeGroup> treeItems)
	{
		m_groupDataList.Clear();
		for (int i = 0; i < treeItems.Count; i++)
		{
			m_groupDataList.Add(new CellScienceTreeGroup.CellScienceTreeGroupData
			{
				gridX = i + 1,
				group = treeItems.get_Item(i)
			});
		}
		m_listScienceGroup.Count = m_groupDataList.Count;
	}

	private void BuildTreeCellData(bool rebuild = true)
	{
		foreach (TechTreeGroup item in m_listTechnologyTreeItem.get_Item(m_CurrentTechType))
		{
			BuildCellItemData(item, rebuild);
			BuildCellLineData(item, rebuild);
		}
	}

	private void BuildCellItemData(TechTreeGroup group, bool rebuild = true)
	{
		if (!itemDataByGridX.TryGetValue(group.posX, out var value))
		{
			value = AzurCollectionPool<List<CellScienceTreeItemData>, CellScienceTreeItemData>.Get();
			value.Clear();
			itemDataByGridX.set_Item(group.posX, value);
		}
		if (rebuild)
		{
			if (group.items == null)
			{
				return;
			}
			foreach (TechTreeItem item in group.items)
			{
				CellScienceTreeItemData cellScienceTreeItemData = ClassManager.Get<CellScienceTreeItemData>();
				cellScienceTreeItemData.gridX = group.posX;
				cellScienceTreeItemData.gridY = item.gridY;
				cellScienceTreeItemData.techTreeId = item.techTreeId;
				cellScienceTreeItemData.type = item.nodeType;
				switch (item.nodeType)
				{
				case TechTreeNodeType.Tire1Left:
				case TechTreeNodeType.Tire1Right:
					cellScienceTreeItemData.anchoredPosition = Vector2.zero;
					break;
				case TechTreeNodeType.Tire2:
					cellScienceTreeItemData.anchoredPosition = new Vector2(0f, -99f - (float)(item.gridY - 1) * 166f);
					break;
				case TechTreeNodeType.Tire3Buff:
				case TechTreeNodeType.Tire3Product:
					cellScienceTreeItemData.anchoredPosition = new Vector2(0f, -99f - (float)(item.gridY - 1) * 166f);
					break;
				}
				value.Add(cellScienceTreeItemData);
			}
		}
		TechnologyStore store = TechnologyStore.GetStore();
		foreach (CellScienceTreeItemData item2 in value)
		{
			item2.level = store.getCurTechnologyLevelById(item2.techTreeId);
			item2.isOpened = store.getCurTechnologyFirstOpenById(item2.techTreeId);
			if (item2.type == TechTreeNodeType.Tire1Left || item2.type == TechTreeNodeType.Tire1Right)
			{
				item2.IsNode1Lock = !item2.isOpened;
			}
			else
			{
				if (!m_listTechnologyTreeItem.TryGetValue(m_CurrentTechType, out var value2))
				{
					continue;
				}
				int num = 0;
				foreach (TechTreeGroup item3 in value2)
				{
					if (group.posX == item3.posX)
					{
						break;
					}
					if (item3.items == null)
					{
						continue;
					}
					foreach (TechTreeItem item4 in item3.items)
					{
						if (item4.nodeType == TechTreeNodeType.Tire1Left || item4.nodeType == TechTreeNodeType.Tire1Right)
						{
							num = item4.techTreeId;
							break;
						}
					}
				}
				if (num != 0)
				{
					bool curTechnologyFirstOpenById = store.getCurTechnologyFirstOpenById(num);
					item2.IsNode1Lock = !curTechnologyFirstOpenById;
				}
			}
		}
	}

	private void BuildCellLineData(TechTreeGroup group, bool rebuild = true)
	{
		if (!lineDataByGridX.TryGetValue(group.posX, out var value))
		{
			value = AzurCollectionPool<List<CellScienceTreeLineData>, CellScienceTreeLineData>.Get();
			value.Clear();
			lineDataByGridX.set_Item(group.posX, value);
		}
		if (!rebuild)
		{
			return;
		}
		value.Clear();
		Dictionary<int, TechTreeNodeType> dictionary = AzurCollectionPool<Dictionary<int, TechTreeNodeType>, KeyValuePair<int, TechTreeNodeType>>.Get();
		dictionary.Clear();
		if (group.items != null)
		{
			foreach (TechTreeItem item in group.items)
			{
				TechTreeNodeTypeConfig techTreeNodeTypeConfig = techNodeTypeConfigs.get_Item(item.nodeType);
				for (int i = item.gridY; i < item.gridY + techTreeNodeTypeConfig.height - 1; i++)
				{
					dictionary.set_Item(i * 2 - 1, item.nodeType);
					dictionary.set_Item(i * 2, item.nodeType);
				}
				dictionary.set_Item((item.gridY - 1) * 2, item.nodeType);
			}
		}
		for (int j = 0; j < 11; j++)
		{
			TechTreeLine value2 = null;
			TechTreeLine value3 = null;
			TechTreeLine value4 = null;
			TechTreeLine value5 = null;
			group.leftHorizonLine?.TryGetValue(j, out value2);
			group.rightHorizonLine?.TryGetValue(j, out value3);
			group.verticleLine?.TryGetValue(j - 1, out value4);
			group.verticleLine?.TryGetValue(j, out value5);
			TechTreeNodeTypeConfig techTreeNodeTypeConfig2 = techNodeTypeConfigs.get_Item(TechTreeNodeType.None);
			if (dictionary.TryGetValue(j, out var value6))
			{
				techTreeNodeTypeConfig2 = techNodeTypeConfigs.get_Item(value6);
			}
			if (value2 != null && techTreeNodeTypeConfig2.leftOffset >= 0f)
			{
				CellScienceTreeLineData cellScienceTreeLineData = ClassManager.Get<CellScienceTreeLineData>();
				cellScienceTreeLineData.lineId = 100 + j;
				cellScienceTreeLineData.type = 1;
				cellScienceTreeLineData.anchoredPosition = new Vector2(0f, 0f - ((float)(j + 1) * 166f / 2f + 99f));
				cellScienceTreeLineData.length = Math.Max(233.55f - techTreeNodeTypeConfig2.leftOffset, 0f);
				cellScienceTreeLineData.techLinkPairs = new List<TechLinkPair>(value2.linkPairs);
				cellScienceTreeLineData.hasStar = value6 == TechTreeNodeType.None;
				value.Add(cellScienceTreeLineData);
				List<CellScienceTreeLineData> list = lineDataByGridX.get_Item(group.posX - 1);
				if (list != null)
				{
					List<TechTreeGroup> list2 = m_listTechnologyTreeItem.get_Item(m_CurrentTechType);
					int num = list2.IndexOf(group);
					TechTreeGroup techTreeGroup = ((num - 1 >= 0) ? list2.get_Item(num - 1) : null);
					if (techTreeGroup != null)
					{
						TechTreeLine value7 = null;
						TechTreeLine value8 = null;
						techTreeGroup.verticleLine?.TryGetValue(j - 1, out value7);
						techTreeGroup.verticleLine?.TryGetValue(j, out value8);
						if (value7 != null || value8 != null)
						{
							CellScienceTreeLineData cellScienceTreeLineData2 = ClassManager.Get<CellScienceTreeLineData>();
							cellScienceTreeLineData2.lineId = 400 + j;
							cellScienceTreeLineData2.type = 1;
							cellScienceTreeLineData2.anchoredPosition = new Vector2(447.1f, 0f - ((float)(j + 1) * 166f / 2f + 99f));
							cellScienceTreeLineData2.length = 20f;
							cellScienceTreeLineData2.techLinkPairs = new List<TechLinkPair>(value2.linkPairs);
							list.Add(cellScienceTreeLineData2);
						}
					}
				}
			}
			if (value3 != null && techTreeNodeTypeConfig2.rightOffset >= 0f)
			{
				CellScienceTreeLineData cellScienceTreeLineData3 = ClassManager.Get<CellScienceTreeLineData>();
				float num2 = ((value4 != null || value5 != null) ? 20f : 0f);
				cellScienceTreeLineData3.lineId = 200 + j;
				cellScienceTreeLineData3.type = 1;
				cellScienceTreeLineData3.anchoredPosition = new Vector2(233.55f + techTreeNodeTypeConfig2.rightOffset, 0f - ((float)(j + 1) * 166f / 2f + 99f));
				cellScienceTreeLineData3.length = Math.Max(233.55f - techTreeNodeTypeConfig2.rightOffset - num2, 0f);
				cellScienceTreeLineData3.techLinkPairs = new List<TechLinkPair>(value3.linkPairs);
				value.Add(cellScienceTreeLineData3);
			}
			if (value5 != null && techTreeNodeTypeConfig2.rightOffset >= 0f)
			{
				CellScienceTreeLineData cellScienceTreeLineData4;
				if (value4 != null && value4.linkPairs.SequenceEqual(value5.linkPairs))
				{
					cellScienceTreeLineData4 = value.get_Item(value.Count - 1);
					cellScienceTreeLineData4.length += 83f;
					continue;
				}
				cellScienceTreeLineData4 = ClassManager.Get<CellScienceTreeLineData>();
				cellScienceTreeLineData4.lineId = 300 + j;
				cellScienceTreeLineData4.type = 2;
				cellScienceTreeLineData4.anchoredPosition = new Vector2(447.1f, 0f - ((float)(j + 1) * 166f / 2f + 99f));
				cellScienceTreeLineData4.length = 83f;
				cellScienceTreeLineData4.techLinkPairs = new List<TechLinkPair>(value5.linkPairs);
				value.Add(cellScienceTreeLineData4);
			}
		}
		AzurCollectionPool<Dictionary<int, TechTreeNodeType>, KeyValuePair<int, TechTreeNodeType>>.Release(dictionary);
	}

	private void RefreshActiveGroupCells(bool needRebuild)
	{
		foreach (var item in EnumerateActiveGroupCells())
		{
			ApplyGroupDataToCell(item.index, item.cell, needRebuild);
		}
	}

	private void ApplyGroupDataToCell(int index, CellScienceTreeGroup cell, bool needRebuild)
	{
		if (cell != null && index >= 0 && index < m_groupDataList.Count)
		{
			cell.Refresh(m_groupDataList.get_Item(index), needRebuild);
		}
	}

	private IEnumerable<(int index, CellScienceTreeGroup cell)> EnumerateActiveGroupCells()
	{
		if (m_listScienceGroupList == null || m_listScienceGroupList.tableComponent == null)
		{
			yield break;
		}
		foreach (KeyValuePair<int, UIModule> item2 in m_listScienceGroupList.tableComponent)
		{
			if (item2.Value is CellScienceTreeGroup item)
			{
				yield return (index: item2.Key, cell: item);
			}
		}
	}

	private int GetFirstSelectId(int technologyType)
	{
		TechnologyStore store = TechnologyStore.GetStore();
		TechnologyTypeInfoData technologyTypeInfoData = store?.getTechTypeInfo(technologyType);
		if (!m_listTechnologyTreeItem.TryGetValue(technologyType, out var value))
		{
			return 0;
		}
		if (store.GetValidActivatedTechnologyNumByType(technologyType) == technologyTypeInfoData.list.Count)
		{
			return 0;
		}
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < value.Count; i++)
		{
			TechTreeGroup techTreeGroup = value.get_Item(i);
			foreach (TechTreeItem item in techTreeGroup.items)
			{
				if (item.nodeType == TechTreeNodeType.Tire3Product)
				{
					continue;
				}
				int techTreeId = item.techTreeId;
				int num3;
				int num4;
				if (store == null)
				{
					num3 = 0;
				}
				else
				{
					num3 = store.getCurTechnologyLevelById(techTreeId);
					if (num3 != 0)
					{
						num4 = store?.getCurTechnologyMaxLevelById(techTreeId) ?? 0;
						goto IL_00a1;
					}
				}
				num4 = 1;
				goto IL_00a1;
				IL_00a1:
				int num5 = num4;
				if (num3 >= num5 && techTreeGroup.posX > num)
				{
					num = techTreeGroup.posX;
					num2 = techTreeId;
					break;
				}
			}
		}
		if (num2 > 0)
		{
			return num2;
		}
		if (value.Count <= 3 || value.get_Item(2).items.Count <= 0)
		{
			return 0;
		}
		return value.get_Item(2).items.get_Item(0).techTreeId;
	}

	private void SetPendingNode(int nodeId, int level, bool clear = false)
	{
		if (clear)
		{
			_tmpLockNodes.Clear();
		}
		m_pendingNodeId = nodeId;
		m_pendingNodeLevel = level;
		if (nodeId > 0 && level == 0 && m_treeItemDic.TryGetValue(nodeId, out var value))
		{
			_tmpLockNodes.TryAddRange(value.nextIds);
		}
	}

	private void PendingNodeUpgrade()
	{
		m_pendingNodeId = 0;
		m_pendingNodeLevel = 0;
	}

	private void OnPendingNodeSet(int nodeId, int level)
	{
		SetPendingNode(nodeId, level);
	}

	private bool TryGetPendingLeftmostUnlockedNodeId(out int techTreeId)
	{
		techTreeId = 0;
		TechnologyStore store = TechnologyStore.GetStore();
		if (store == null || !m_listTechnologyTreeItem.TryGetValue(m_CurrentTechType, out var value))
		{
			return false;
		}
		int num = int.MaxValue;
		foreach (TechTreeGroup item in value)
		{
			if (item.items == null)
			{
				continue;
			}
			foreach (TechTreeItem item2 in item.items)
			{
				if (_tmpLockNodes.Contains(item2.techTreeId) && item2.nodeType != TechTreeNodeType.Tire1Left)
				{
					TechnologyNodeStatus technologyNodeStatus = store.GetTechnologyNodeStatus(item2.techTreeId);
					if (technologyNodeStatus != TechnologyNodeStatus.Locked && technologyNodeStatus != TechnologyNodeStatus.Closed && item2.gridX < num)
					{
						num = item2.gridX;
						techTreeId = item2.techTreeId;
					}
				}
			}
		}
		return techTreeId > 0;
	}

	private void FinishLockingNodesUnlock()
	{
		_tmpLockNodes.Clear();
		UpdateScienceTree(m_CurrentTechType, jump: false);
	}

	private void LockingNodesUnlock()
	{
		if (_tmpLockNodes.Count == 0 || !TryGetPendingLeftmostUnlockedNodeId(out var techTreeId) || TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetData(techTreeId) == default(TDHomeTechnologyTree))
		{
			FinishLockingNodesUnlock();
		}
		else
		{
			JumpToTechNode(techTreeId, FinishLockingNodesUnlock, ignoreShowQueue: true);
		}
	}

	private void OnAddScienceGroup(GameObject go, int index, bool isReload, CellScienceTreeGroup cell)
	{
		if (index >= 0 && index < m_groupDataList.Count)
		{
			ApplyGroupDataToCell(index, cell, isReload);
		}
	}

	private void ResetGamepadHandle()
	{
		LockInput();
		if (m_scienceResetVersion == 0)
		{
			return;
		}
		m_scienceResetVersion++;
		int capturedVersion = m_scienceResetVersion;
		m_timer?.RemoveTimer("ScienceResetNavAfterTab");
		m_timer?.AddTimerOnce("ScienceResetNavAfterTab", (float _) =>
		{
			if (capturedVersion == m_scienceResetVersion && !(navigationBinding == null) && !(m_scroll == null))
			{
				navigationBinding.ClearSelectableObj();
				navigationBinding.ResetCurrentArea();
				m_scroll.ReloadData();
				SelectTopVisibleScienceItem();
			}
		}, m_scroll.animTotalTime + 0.05f);
	}

	private void SelectTopVisibleScienceItem()
	{
		if (!InputManager.IsEnableGamePad || navigationBinding.currentAreaName != "Default" || !UIPageAreaStateMachine.instance.IsBindingInCurrentArea(navigationBinding, isPage: true))
		{
			return;
		}
		List<Selectable> cachedSelectables = navigationBinding.FindAreaByName("Default").bindingConfigs[0].cachedSelectables;
		Selectable selectable = null;
		Vector3 vector = Vector3.zero;
		foreach (Selectable item in cachedSelectables)
		{
			if (item == null || !item.isActiveAndEnabled || !item.interactable || item.navigation.mode == Navigation.Mode.None)
			{
				continue;
			}
			RectTransform rectTransform = (RectTransform)item.transform;
			if (rectTransform.GetVisibleInViewport(m_scroll.viewport) == RectVisibleEdges.All)
			{
				Vector3 vector2 = m_scroll.viewport.InverseTransformPoint(rectTransform.position);
				bool flag = Mathf.Approximately(vector2.y, vector.y);
				if (selectable == null || (!flag && vector2.y > vector.y) || (flag && vector2.x < vector.x))
				{
					selectable = item;
					vector = vector2;
				}
			}
		}
		if (selectable != null)
		{
			navigationBinding.TrySetCurrentSelectableObj(selectable.gameObject);
		}
	}

	public void EnqueueSpecialUnlockTask(string key, Func<CancellationToken, UniTask> operation, bool continueOnError = false)
	{
		if (operation != null)
		{
			m_specialUnlockTaskQueue.Enqueue(new SpecialUnlockTaskItem
			{
				key = key,
				operation = operation,
				continueOnError = continueOnError,
				state = SpecialUnlockTaskState.Pending
			});
		}
	}

	public void ClearSpecialUnlockTaskQueue(bool cancelRunningTask = false)
	{
		m_hasBuildSpecialUnlockShow = false;
		if (cancelRunningTask)
		{
			m_specialUnlockCts?.Cancel();
		}
		m_specialUnlockTaskQueue.Clear();
	}

	public async UniTask RunSpecialUnlockTaskQueue()
	{
		if (m_isSpecialUnlockQueueRunning || m_specialUnlockTaskQueue.Count == 0)
		{
			m_hasBuildSpecialUnlockShow = false;
			return;
		}
		m_maskActive.Value = true;
		m_isSpecialUnlockQueueRunning = true;
		m_specialUnlockCts?.Cancel();
		m_specialUnlockCts?.Dispose();
		m_specialUnlockCts = new CancellationTokenSource();
		CancellationToken token = m_specialUnlockCts.Token;
		try
		{
			while (m_specialUnlockTaskQueue.Count > 0)
			{
				SpecialUnlockTaskItem item = m_specialUnlockTaskQueue.Dequeue();
				item.state = SpecialUnlockTaskState.Running;
				try
				{
					await item.operation(token);
					item.state = SpecialUnlockTaskState.Completed;
				}
				catch (OperationCanceledException)
				{
					item.state = SpecialUnlockTaskState.Failed;
					item.error = null;
					break;
				}
				catch (Exception error)
				{
					item.state = SpecialUnlockTaskState.Failed;
					item.error = error;
					if (!item.continueOnError)
					{
						break;
					}
				}
			}
		}
		finally
		{
			m_hasBuildSpecialUnlockShow = false;
			m_isSpecialUnlockQueueRunning = false;
			m_maskActive.Value = false;
			if (navigationBinding != null && m_scroll != null)
			{
				ResetGamepadHandle();
			}
		}
	}

	private bool BuildSpecialUnlockShow(int type)
	{
		if (m_hasBuildSpecialUnlockShow)
		{
			return SpecialUnlockTaskCount > 0;
		}
		m_hasBuildSpecialUnlockShow = true;
		TechnologyTypeInfoData techTypeInfo = TechnologyStore.GetStore().getTechTypeInfo(type);
		List<TechnologyData> value;
		using (AzurCollectionPool<List<TechnologyData>, TechnologyData>.Get(out value))
		{
			foreach (TechnologyData item2 in techTypeInfo.list)
			{
				if (item2.NeedUnlockShow)
				{
					value.Add(item2);
				}
			}
			if (value.Count == 0)
			{
				return false;
			}
			value.Sort((TechnologyData a, TechnologyData b) =>
			{
				TDHomeTechnologyTree treeTpl = a.treeTpl;
				TDHomeTechnologyTree treeTpl2 = b.treeTpl;
				return (treeTpl.locationX == treeTpl2.locationX) ? (treeTpl.locationY - treeTpl2.locationY) : (treeTpl.locationX - treeTpl2.locationX);
			});
			if (_inOpenAnima)
			{
				EnqueueSpecialUnlockTask("Delay", async (CancellationToken token) =>
				{
					await UniTask.Delay(1200, ignoreTimeScale: false, PlayerLoopTiming.Update, token);
				});
			}
			foreach (TechnologyData item in value)
			{
				EnqueueSpecialUnlockTask($"JumpToTechNodeInternal{item.subType}", async (CancellationToken token) =>
				{
					await WaitJumpToTechNodeAsync(item.subType, token);
				});
				EnqueueSpecialUnlockTask($"UnlockShow{item.subType}", async (CancellationToken token) =>
				{
					await UnlockShowAsync(item.subType, token);
				});
			}
			return true;
		}
	}

	private UniTask WaitJumpToTechNodeAsync(int techTreeId, CancellationToken token)
	{
		UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
		CancellationTokenRegistration registration = default;
		if (token.CanBeCanceled)
		{
			registration = token.Register(() =>
			{
				registration.Dispose();
				tcs.TrySetCanceled(token);
			});
		}
		JumpToTechNode(techTreeId, () =>
		{
			registration.Dispose();
			tcs.TrySetResult(result: true);
		}, ignoreShowQueue: true);
		return tcs.Task;
	}

	private async UniTask UnlockShowAsync(int techTreeId, CancellationToken token)
	{
		TDHomeTechnologyTree data = TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetData(techTreeId);
		_tmpLockNodes.TryAddRange(data.posttechnologyTypeId);
		TechnologyStore.GetStore().ReqTechnologyFirstOpen(techTreeId);
		if (data.nodeType != 1)
		{
			await UniTask.Delay(500, ignoreTimeScale: false, PlayerLoopTiming.Update, token);
		}
		else
		{
			await UniTask.Delay(750, ignoreTimeScale: false, PlayerLoopTiming.Update, token);
		}
		_tmpLockNodes.Clear();
		EventAdapter<ETechnologyEvent>.instance.DispatchEvent(ETechnologyEvent.SyncTechInfo);
	}
}
