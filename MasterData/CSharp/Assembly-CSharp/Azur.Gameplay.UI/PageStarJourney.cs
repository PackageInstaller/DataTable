using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Journey;
using Azur.Gameplay.Jump;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using DG.Tweening;
using Gameplay.Modules.Integrate;
using Gameplay.UI.Page.Common;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

namespace Azur.Gameplay.UI;

[CSPage("pageStarJourney")]
public class PageStarJourney : Page, IUpdateSystem, IModuleEventSystem<EStarJourenyTask>, IUISystem, ICheckable, ITopBarRefreshable
{
	private sealed class DropAnimationBatch
	{
		private readonly PageStarJourney page;

		private readonly List<CellStarJourneyTarget> cells;

		private int index;

		public int timerId;

		public DropAnimationBatch(PageStarJourney page, List<CellStarJourneyTarget> cells)
		{
			this.page = page;
			this.cells = cells;
		}

		public void PlayNext(float deltaTime)
		{
			if (!page.bOpen || !page.bShow || page.gameObject == null)
			{
				TimerMgr.instance.Stop(timerId);
				page.dropAnimDelayIds.Remove(timerId);
				return;
			}
			CellStarJourneyTarget cellStarJourneyTarget = cells.get_Item(index++);
			if (cellStarJourneyTarget.bOpen && cellStarJourneyTarget.bShow && cellStarJourneyTarget.gameObject != null)
			{
				LScrollView scrollView = (page.isCurRecommad ? page.m_recommandScrollView : page.m_ltableviewJourneyInfoScrollView);
				cellStarJourneyTarget.PlayDropAnimation(page.GetDropAnimFinalPos(), scrollView);
			}
			if (index >= cells.Count)
			{
				page.dropAnimDelayIds.Remove(timerId);
			}
		}
	}

	protected const string ON_SELECT_TAB_RECOMMEND_TAB_GROUP = "on_selectTabRecommendTabGroup";

	protected const string CUR_SELECT_TAB_RECOMMEND_TAB_GROUP = "cur_selectTabRecommendTabGroup";

	protected const string ON_SELECTED_MODULE_MENU_GROUP = "onSelected_moduleMenuGroup";

	protected const string CUR_SELECTED_MODULE_MENU_GROUP = "curSelected_moduleMenuGroup";

	protected const string L_TABLE_VIEW_LEFT_TAB_GROUPS = "lTableView_leftTabGroups";

	protected const string TXT_SUB_TITLE = "txt_subTitle";

	protected const string TXT_CURJOURNEY_TITLE = "txt_curjourneyTitle";

	protected const string TXT_CURJOURNEY_DESC = "txt_curjourneyDesc";

	protected const string IMG_CURJOURNEY = "img_curjourney";

	protected const string BTN_NECCESSARY_LEFT = "btn_neccessary_left";

	protected const string BTN_NECCESSARY_RIGHT = "btn_neccessary_right";

	protected const string OBJ_SUB_TITLE = "obj_subTitle";

	protected const string OBJ_RECOMMAD = "obj_Recommad";

	protected const string OBJ_NORMAL = "obj_Normal";

	protected const string OBJ_REDDOT_LEFT = "obj_reddot_left";

	protected const string OBJ_REDDOT_RIGHT = "obj_reddot_right";

	protected const string OBJ_INFO = "obj_info";

	protected const string OBJ_RECOMMAND_GRID = "obj_recommandGrid";

	protected const string OBJ_INFO_BTNS = "obj_infoBtns";

	protected const string OBJ_UNTRACE_AND_GO_MAP = "obj_untraceAndGoMap";

	protected const string OBJ_TRACE_ANDGO_MAP_LONG = "obj_traceAndgoMapLong";

	protected const string OBJ_COMPLETE = "obj_complete";

	protected const string BTN_TRACE_ANDGO_MAP_MIDDLE = "btn_traceAndgoMapMiddle";

	protected const string BTN_UN_TRACE = "btn_unTrace";

	protected const string BTN_TRACE_ANDGO_MAP_LONG = "btn_traceAndgoMapLong";

	protected const string LLIST_JOURNEY_INFO = "llist_journeyInfo";

	protected const string OBJ_TIPS_BAR = "obj_tipsBar";

	protected const string TXT_TIPS = "txt_tips";

	protected const string RECOMMAND_NECESSARY_LIST_JOURNEY_INFO = "recommand_necessary_list_JourneyInfo";

	protected const string RECOMMAND_UNNECESSARY_LIST_JOURNEY_INFO = "recommand_unnecessary_list_JourneyInfo";

	protected const string ALPHA_SOULESSENCE_PAGE = "alpha_soulessencePage";

	protected const string ON_CLICK_SOUL = "onClick_Soul";

	protected const string OBJ_SOUL_CHECK = "obj_soul_check";

	protected const string OBJ_SOUL_REWARD = "obj_soul_reward";

	protected const string OBJ_SOUL_COMPLETE = "obj_soul_complete";

	protected const string ENABLE_SOUL_BTN = "enableSoulBtn";

	protected const string OBJ_IMG_CLAIMABLE = "obj_imgClaimable";

	protected const string ALPHA_RIGHT = "alpha_right";

	protected const string ALPHA_LEFY_BTN = "alpha_lefyBtn";

	protected const string ON_SELECTED_TAB_JOURNEY_TASK = "onSelectedTab_journeyTask";

	protected const string CUR_SELECTED_JOURNEY_TASK = "curSelected_journeyTask";

	protected const string TXT_SOULESSENCE = "txt_soulessence";

	protected const string TXT_REWARDING = "txt_rewarding";

	protected const string TXT_GAINED = "txt_gained";

	protected const string TXT_BTN_TRACE_NO = "txt_btnTraceNO";

	protected const string OBJ_BTN_TRACE_NO = "obj_btnTraceNo";

	protected const string OBJ_BTN_UN_TRACE = "obj_btnUnTrace";

	protected const string TXT_SUB_TITLE_JOURNEY_REQUIRE = "txt_sub_title_journey_require";

	protected const string TXT_SUB_TITLE_JOURNEY_NOT_REQUIRE = "txt_sub_title_journey_not_require";

	protected const string ALPHA_RECOMMAND_PAGE = "alpha_recommandPage";

	protected const string ALPHA_NORMAL_PAGE = "alpha_normalPage";

	protected const string VX_SCOREADD = "vx_scoreadd";

	protected const string MODULE_SOUL = "module_soul";

	protected const string INTER_RECOMMAND_PAGE = "inter_recommandPage";

	protected const string OBJ_TIP_LOCK = "obj_tip_lock";

	protected const string RIGHT_INTER = "right_inter";

	protected const string LEFT_INTER = "left_inter";

	protected const string IMG_SOUL_ESSENCE3 = "img_soulEssence3";

	protected const string IMG_SOUL_ESSENCE2 = "img_soulEssence2";

	protected const string IMG_SOUL_ESSENCE1 = "img_soulEssence1";

	protected const string MODULE_BEGINNER_GUIDE_ENTER = "moduleBeginnerGuideEnter";

	protected LTabGroupBinderWrap<UnityAction<int>> m_onSelectTabRecommendTabGroup;

	protected LTabGroupBinderWrapInt m_curSelectTabRecommendTabGroup;

	protected LTabGroupBinderWrap<UnityAction<int>> m_onSelectedModuleMenuGroup;

	protected LTabGroupBinderWrapInt m_curSelectedModuleMenuGroup;

	protected LListBinderModuleWrap<CellStarJourneyTab> m_lTableViewLeftTabGroups;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSubTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurjourneyTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurjourneyDesc;

	protected LImageBinderWrap<string> m_imgCurjourney;

	protected LButtonBinderWrap<UnityAction> m_btnNeccessaryLeft;

	protected LButtonBinderWrap<UnityAction> m_btnNeccessaryRight;

	protected GameObjectBinderWrapBool m_objSubTitle;

	protected GameObjectBinderWrapBool m_objRecommad;

	protected GameObjectBinderWrapBool m_objNormal;

	protected GameObjectBinderWrapBool m_objReddotLeft;

	protected GameObjectBinderWrapBool m_objReddotRight;

	protected GameObjectBinderWrapBool m_objInfo;

	protected GameObjectBinderWrapBool m_objRecommandGrid;

	protected GameObjectBinderWrapBool m_objInfoBtns;

	protected GameObjectBinderWrapBool m_objUntraceAndGoMap;

	protected GameObjectBinderWrapBool m_objTraceAndgoMapLong;

	protected GameObjectBinderWrapBool m_objComplete;

	protected LButtonBinderWrap<UnityAction> m_btnTraceAndgoMapMiddle;

	protected LButtonBinderWrap<UnityAction> m_btnUnTrace;

	protected LButtonBinderWrap<UnityAction> m_btnTraceAndgoMapLong;

	protected LListBinderModuleWrap<CellStarJourneyTarget> m_llistJourneyInfo;

	protected GameObjectBinderWrapBool m_objTipsBar;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTips;

	protected LListBinderModuleWrap<CellStarJourneyTarget> m_recommandNecessaryListJourneyInfo;

	protected LListBinderModuleWrap<CellStarJourneyTarget> m_recommandUnnecessaryListJourneyInfo;

	protected CanvasGroupBinderWrapFloat m_alphaSoulessencePage;

	protected LButtonBinderWrap<UnityAction> m_onClickSoul;

	protected GameObjectBinderWrapBool m_objSoulCheck;

	protected GameObjectBinderWrapBool m_objSoulReward;

	protected GameObjectBinderWrapBool m_objSoulComplete;

	protected LButtonBinderWrapBool m_enableSoulBtn;

	protected GameObjectBinderWrapBool m_objImgClaimable;

	protected CanvasGroupBinderWrapFloat m_alphaRight;

	protected CanvasGroupBinderWrapFloat m_alphaLefyBtn;

	protected LTabGroupBinderWrap<UnityAction<int>> m_onSelectedTabJourneyTask;

	protected LTabGroupBinderWrapInt m_curSelectedJourneyTask;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSoulessence;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRewarding;

	protected LTextMeshProUGUIBinderWrap<string> m_txtGained;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBtnTraceNo;

	protected GameObjectBinderWrapBool m_objBtnTraceNo;

	protected GameObjectBinderWrapBool m_objBtnUnTrace;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSubTitleJourneyRequire;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSubTitleJourneyNotRequire;

	protected CanvasGroupBinderWrapFloat m_alphaRecommandPage;

	protected CanvasGroupBinderWrapFloat m_alphaNormalPage;

	protected GameObjectBinderWrapBool m_vxScoreadd;

	protected UIBindingBinderWrap<ModuleTripleFolderEffect> m_moduleSoul;

	protected CanvasGroupBinderWrapBool m_interRecommandPage;

	protected GameObjectBinderWrapBool m_objTipLock;

	protected LButtonBinderWrapBool m_rightInter;

	protected LButtonBinderWrapBool m_leftInter;

	protected LImageBinderWrap<string> m_imgSoulEssence3;

	protected LImageBinderWrap<string> m_imgSoulEssence2;

	protected LImageBinderWrap<string> m_imgSoulEssence1;

	protected List<LImageBinderWrap<string>> m_imgSoulEssenceList;

	protected UIBindingBinderWrap<ModuleBeginnerGuideEnter> m_moduleBeginnerGuideEnter;

	protected const string ANIM_SCORE_ADD = "anim_scoreAdd";

	protected const string ANIM_MAIN_PAGE = "anim_mainPage";

	protected const string ANIM_SOUL_PAGE = "anim_soulPage";

	protected const string ANIM_INFO_PAGE = "anim_InfoPage";

	protected const string ANIM_TXT_CURRENT = "anim_txt_current";

	protected const string RECOMMAND_SCROLL_VIEW = "recommandScrollView";

	protected const string NORMAL_L_LIST = "normal_lList";

	protected const string MODULE_JOURNEY_REWARD_PROGRESS = "moduleJourneyRewardProgress";

	protected const string OFFSET_LTABLE_VIEW = "offset_ltableView";

	protected const string LTABLEVIEW_JOURNEY_INFO_SCROLL_VIEW = "ltableviewJourneyInfoScrollView";

	protected const string RIGHT_GAME_PAD_ICON_ROOT = "rightGamePadIconRoot";

	protected const string LEFT_GAME_PAD_ICON_ROOT = "leftGamePadIconRoot";

	protected Animation m_animScoreAdd;

	protected Animation m_animMainPage;

	protected Animation m_animSoulPage;

	protected Animation m_animInfoPage;

	protected Animation m_animTxtCurrent;

	protected LScrollView m_recommandScrollView;

	protected LList m_normalLList;

	protected RectTransform m_moduleJourneyRewardProgress;

	protected RectTransform m_offsetLtableView;

	protected LScrollView m_ltableviewJourneyInfoScrollView;

	protected RectTransform m_rightGamePadIconRoot;

	protected RectTransform m_leftGamePadIconRoot;

	private int openAnimDelayId = -1;

	private const float openAnimDelayTime = 0.6f;

	private int recommendScrollDelayId = -1;

	private int normalScrollDelayId = -1;

	private const string NAV_AREA_MIDDLE_JOURNEY = "middleJourney";

	private LList m_journeyNavigationList;

	private UINavigationBinding.NavigationArea m_journeyNavigationArea;

	private int m_journeyListRefreshVersion;

	private int m_pendingJourneyFocusVersion = -1;

	private int m_pendingJourneyFocusTab = -1;

	private int m_pendingJourneyFocusChapter = -1;

	private bool m_journeyNavigationListReady;

	private bool m_isSwitchingJourneyTab;

	private const int RecommendScrollRetryMaxCount = 5;

	private const float RecommendScrollRetryInterval = 0.03f;

	private const float RecommendCellShowAnimInterval = 0.03f;

	private const float RecommendRevealSweepExtraDelay = 0.6f;

	private const float FirstEnterAnimLength = 2.2f;

	private const float FirstEnterCellRevealDelay = 1.6f;

	private List<JourneyItem> necessaryJourneyTasks = new List<JourneyItem>();

	private List<JourneyItem> unNecessaryJourneyTasks = new List<JourneyItem>();

	private List<JourneyItem> curNormalJourneyTasks = new List<JourneyItem>();

	private HashSet<string> reddotStringCache = new HashSet<string>();

	private List<int> rewardJourneyTaskIds = new List<int>();

	private readonly List<int> recommendCellShowAnimDelayIds = new List<int>();

	private readonly List<int> normalCellShowAnimDelayIds = new List<int>();

	private readonly List<int> dropAnimDelayIds = new List<int>(2);

	private int recommendRevealSweepDelayId = -1;

	private int normalRevealSweepDelayId = -1;

	private readonly Dictionary<int, CellStarJourneyTarget> necessaryJourneyTargetCells = new Dictionary<int, CellStarJourneyTarget>();

	private readonly Dictionary<int, CellStarJourneyTarget> unNecessaryJourneyTargetCells = new Dictionary<int, CellStarJourneyTarget>();

	private readonly Dictionary<int, CellStarJourneyTarget> normalJourneyTargetCells = new Dictionary<int, CellStarJourneyTarget>();

	private ModuleStarJourneyRewardProgress moduleProgress;

	private int curTab = -1;

	private int curTarget = -1;

	private int curOptionId = -1;

	private int curInfoTarget = -1;

	private int curChapter = -1;

	private int _curChapterIndex;

	private List<int> curChapters = new List<int>();

	private bool isCurRecommad;

	private int bigRewardId = -1;

	private bool isFocus;

	private int initChapter = -1;

	private Tweener progressTween;

	private int rewardReqDelayId = -1;

	private int rewardProgressAnimDelayId = -1;

	private int rewardTargetShowAnimDelayId = -1;

	private float rewardProgressFromValue;

	private bool isClaimingReward;

	private int claimLockTimeoutDelayId = -1;

	private const float ClaimLockTimeoutDuration = 5f;

	private float claimRevealEndTime = -1f;

	private int claimRefreshDelayId = -1;

	private CanvasGroup mainPageInteractGroup;

	private int firstEnterInteractUnlockDelayId = -1;

	private int enterPageAnimationRecoveryDelayId = -1;

	private string enterPageAnimationName;

	private Action onBeginnerGuideJumpOpened;

	private const float ScoreAddAnimDuration = 0.5f;

	private const float ScoreIntervalTime = 0.06f;

	private const string ANIM_NUMBER_CHANGE = "anim_pagejourney_reward_point_txt";

	private const string ANIM_INFOPAGE_CHANGE = "anim_pagestarjourney_infopage_in";

	private const string ANIM_FIRST_ENTER_ANIM = "anim_pagestarjourney_rewardshow_in";

	private const string ANIM_FIRST_ENTER_ANIM_MOBILE = "anim_pagestarjourney_rewardshow_mobile_in";

	private const string ANIM_ENTER_ANIM = "anim_pagestarjourney_in";

	private const string ANIM_OUT_ANIM = "anim_pagestarjourney_out";

	private bool tabIsActiveByLogic;

	private bool objSoulIsShow;

	private readonly float necessaryPositionY = -73.2f;

	private readonly float necessaryHeight = -78.18f;

	private readonly float unnecessaryPositionY = 10.24f;

	private readonly float unnecessaryHeight = 10.24f;

	private readonly float mobileUnnecessaryPositionY = 10.24f;

	private readonly float mobileUnnecessaryHeight = 10.24f;

	private readonly float mobileNecessaryPositionY = -73.2f;

	private readonly float mobileNecessaryHeight = -78.18f;

	private readonly int _showDropAnimNum = 6;

	private readonly int _showRequiredDropAnimNum = 4;

	private readonly float _dropAnimInterTime = 0.06f;

	private int curChapterIndex
	{
		get
		{
			return _curChapterIndex;
		}
		set
		{
			int num = _curChapterIndex;
			_curChapterIndex = value;
			if (num != _curChapterIndex)
			{
				OnCurChapterIndexChange(num);
			}
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_animScoreAdd = bind.GetComponent<Animation>("anim_scoreAdd");
		m_animMainPage = bind.GetComponent<Animation>("anim_mainPage");
		m_animSoulPage = bind.GetComponent<Animation>("anim_soulPage");
		m_animInfoPage = bind.GetComponent<Animation>("anim_InfoPage");
		m_animTxtCurrent = bind.GetComponent<Animation>("anim_txt_current");
		m_recommandScrollView = bind.GetComponent<LScrollView>("recommandScrollView");
		m_normalLList = bind.GetComponent<LList>("normal_lList");
		m_moduleJourneyRewardProgress = bind.GetComponent<RectTransform>("moduleJourneyRewardProgress");
		m_offsetLtableView = bind.GetComponent<RectTransform>("offset_ltableView");
		m_ltableviewJourneyInfoScrollView = bind.GetComponent<LScrollView>("ltableviewJourneyInfoScrollView");
		m_rightGamePadIconRoot = bind.GetComponent<RectTransform>("rightGamePadIconRoot");
		m_leftGamePadIconRoot = bind.GetComponent<RectTransform>("leftGamePadIconRoot");
		m_onSelectTabRecommendTabGroup = new LTabGroupBinderWrap<UnityAction<int>>("on_selectTabRecommendTabGroup", bind);
		m_curSelectTabRecommendTabGroup = new LTabGroupBinderWrapInt("cur_selectTabRecommendTabGroup", bind);
		m_onSelectedModuleMenuGroup = new LTabGroupBinderWrap<UnityAction<int>>("onSelected_moduleMenuGroup", bind);
		m_curSelectedModuleMenuGroup = new LTabGroupBinderWrapInt("curSelected_moduleMenuGroup", bind);
		m_lTableViewLeftTabGroups = new LListBinderModuleWrap<CellStarJourneyTab>("lTableView_leftTabGroups", bind, this);
		m_txtSubTitle = new LTextMeshProUGUIBinderWrap<string>("txt_subTitle", bind);
		m_txtCurjourneyTitle = new LTextMeshProUGUIBinderWrap<string>("txt_curjourneyTitle", bind);
		m_txtCurjourneyDesc = new LTextMeshProUGUIBinderWrap<string>("txt_curjourneyDesc", bind);
		m_imgCurjourney = new LImageBinderWrap<string>("img_curjourney", bind);
		m_btnNeccessaryLeft = new LButtonBinderWrap<UnityAction>("btn_neccessary_left", bind);
		m_btnNeccessaryRight = new LButtonBinderWrap<UnityAction>("btn_neccessary_right", bind);
		m_objSubTitle = new GameObjectBinderWrapBool("obj_subTitle", bind);
		m_objRecommad = new GameObjectBinderWrapBool("obj_Recommad", bind);
		m_objNormal = new GameObjectBinderWrapBool("obj_Normal", bind);
		m_objReddotLeft = new GameObjectBinderWrapBool("obj_reddot_left", bind);
		m_objReddotRight = new GameObjectBinderWrapBool("obj_reddot_right", bind);
		m_objInfo = new GameObjectBinderWrapBool("obj_info", bind);
		m_objRecommandGrid = new GameObjectBinderWrapBool("obj_recommandGrid", bind);
		m_objInfoBtns = new GameObjectBinderWrapBool("obj_infoBtns", bind);
		m_objUntraceAndGoMap = new GameObjectBinderWrapBool("obj_untraceAndGoMap", bind);
		m_objTraceAndgoMapLong = new GameObjectBinderWrapBool("obj_traceAndgoMapLong", bind);
		m_objComplete = new GameObjectBinderWrapBool("obj_complete", bind);
		m_btnTraceAndgoMapMiddle = new LButtonBinderWrap<UnityAction>("btn_traceAndgoMapMiddle", bind);
		m_btnUnTrace = new LButtonBinderWrap<UnityAction>("btn_unTrace", bind);
		m_btnTraceAndgoMapLong = new LButtonBinderWrap<UnityAction>("btn_traceAndgoMapLong", bind);
		m_llistJourneyInfo = new LListBinderModuleWrap<CellStarJourneyTarget>("llist_journeyInfo", bind, this);
		m_objTipsBar = new GameObjectBinderWrapBool("obj_tipsBar", bind);
		m_txtTips = new LTextMeshProUGUIBinderWrap<string>("txt_tips", bind);
		m_recommandNecessaryListJourneyInfo = new LListBinderModuleWrap<CellStarJourneyTarget>("recommand_necessary_list_JourneyInfo", bind, this);
		m_recommandUnnecessaryListJourneyInfo = new LListBinderModuleWrap<CellStarJourneyTarget>("recommand_unnecessary_list_JourneyInfo", bind, this);
		m_alphaSoulessencePage = new CanvasGroupBinderWrapFloat("alpha_soulessencePage", bind);
		m_onClickSoul = new LButtonBinderWrap<UnityAction>("onClick_Soul", bind);
		m_objSoulCheck = new GameObjectBinderWrapBool("obj_soul_check", bind);
		m_objSoulReward = new GameObjectBinderWrapBool("obj_soul_reward", bind);
		m_objSoulComplete = new GameObjectBinderWrapBool("obj_soul_complete", bind);
		m_enableSoulBtn = new LButtonBinderWrapBool("enableSoulBtn", bind);
		m_objImgClaimable = new GameObjectBinderWrapBool("obj_imgClaimable", bind);
		m_alphaRight = new CanvasGroupBinderWrapFloat("alpha_right", bind);
		m_alphaLefyBtn = new CanvasGroupBinderWrapFloat("alpha_lefyBtn", bind);
		m_onSelectedTabJourneyTask = new LTabGroupBinderWrap<UnityAction<int>>("onSelectedTab_journeyTask", bind);
		m_curSelectedJourneyTask = new LTabGroupBinderWrapInt("curSelected_journeyTask", bind);
		m_txtSoulessence = new LTextMeshProUGUIBinderWrap<string>("txt_soulessence", bind);
		m_txtRewarding = new LTextMeshProUGUIBinderWrap<string>("txt_rewarding", bind);
		m_txtGained = new LTextMeshProUGUIBinderWrap<string>("txt_gained", bind);
		m_txtBtnTraceNo = new LTextMeshProUGUIBinderWrap<string>("txt_btnTraceNO", bind);
		m_objBtnTraceNo = new GameObjectBinderWrapBool("obj_btnTraceNo", bind);
		m_objBtnUnTrace = new GameObjectBinderWrapBool("obj_btnUnTrace", bind);
		m_txtSubTitleJourneyRequire = new LTextMeshProUGUIBinderWrap<string>("txt_sub_title_journey_require", bind);
		m_txtSubTitleJourneyNotRequire = new LTextMeshProUGUIBinderWrap<string>("txt_sub_title_journey_not_require", bind);
		m_alphaRecommandPage = new CanvasGroupBinderWrapFloat("alpha_recommandPage", bind);
		m_alphaNormalPage = new CanvasGroupBinderWrapFloat("alpha_normalPage", bind);
		m_vxScoreadd = new GameObjectBinderWrapBool("vx_scoreadd", bind);
		m_moduleSoul = new UIBindingBinderWrap<ModuleTripleFolderEffect>("module_soul", bind, this);
		m_interRecommandPage = new CanvasGroupBinderWrapBool("inter_recommandPage", bind);
		m_objTipLock = new GameObjectBinderWrapBool("obj_tip_lock", bind);
		m_rightInter = new LButtonBinderWrapBool("right_inter", bind);
		m_leftInter = new LButtonBinderWrapBool("left_inter", bind);
		m_imgSoulEssence3 = new LImageBinderWrap<string>("img_soulEssence3", bind);
		m_imgSoulEssence2 = new LImageBinderWrap<string>("img_soulEssence2", bind);
		m_imgSoulEssence1 = new LImageBinderWrap<string>("img_soulEssence1", bind);
		m_imgSoulEssenceList = new List<LImageBinderWrap<string>> { m_imgSoulEssence1, m_imgSoulEssence2, m_imgSoulEssence3 };
		m_moduleBeginnerGuideEnter = new UIBindingBinderWrap<ModuleBeginnerGuideEnter>("moduleBeginnerGuideEnter", bind, this);
	}

	public override void UnBindComponent()
	{
		ClearJourneyNavigationReset();
		base.UnBindComponent();
		m_lTableViewLeftTabGroups.Dispose();
		m_llistJourneyInfo.Dispose();
		m_recommandNecessaryListJourneyInfo.Dispose();
		m_recommandUnnecessaryListJourneyInfo.Dispose();
		m_moduleSoul.Dispose();
		m_moduleBeginnerGuideEnter.Dispose();
	}

	public override void Created()
	{
		m_onSelectTabRecommendTabGroup.Add = OnRecommandSelectedTab;
		m_onSelectedModuleMenuGroup.Add = OnSelectTabTab;
		m_onSelectedTabJourneyTask.Add = OnJourneyTab;
		m_recommandNecessaryListJourneyInfo.SetOnAddAction(OnNecessaryJourneyGridAction);
		m_recommandUnnecessaryListJourneyInfo.SetOnAddAction(OnUnNecessaryJourneyGridAction);
		m_llistJourneyInfo.SetOnAddAction(OnJourneyTargetAction);
		InitJourneyNavigationReset();
		moduleProgress = AddModule<ModuleStarJourneyRewardProgress, GameObject>(this, m_moduleJourneyRewardProgress.gameObject);
		m_lTableViewLeftTabGroups.SetOnAddAction(OnJourneyTabAction);
		m_btnNeccessaryLeft.Add = OnClickLeft;
		m_btnNeccessaryRight.Add = OnClickRight;
		m_btnTraceAndgoMapMiddle.Add = OnClickJump;
		m_btnTraceAndgoMapLong.Add = OnClickTrace;
		m_onClickSoul.Add = OnClickSoul;
		m_btnUnTrace.Add = OnClickUnTrace;
		AzurWorld.JourneyMgr.RegisterEvent(EJourneyEvent.UpdateJourneyTaskServerData, OnEventJourneyTaskDataChange);
		m_txtSubTitleJourneyRequire.Value = TDWordsTable.GetData("ui_journeytask_required").words.value;
		m_txtSubTitleJourneyNotRequire.Value = TDWordsTable.GetData("ui_journeytask_no_required").words.value;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		RefreshJourneyPage(playEnterAnimation: true);
	}

	private void RefreshJourneyPage(bool playEnterAnimation)
	{
		m_txtSoulessence.Value = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(StoreManager.GetStore<JourneyStore>().GetBigRewardItemId()).name.value;
		m_txtRewarding.Value = TDWordsTable.GetData("ui_journey_big_reward_can_got").words.value;
		m_txtGained.Value = TDWordsTable.GetData("ui_journey_big_reward_desc_got").words.value;
		m_txtBtnTraceNo.Value = TDWordsTable.GetData("ui_novice_task_inprogress").words.value;
		reddotStringCache.Clear();
		isCurRecommad = StoreManager.GetStore<JourneyStore>().IsRecommad();
		m_objRecommad.Value = isCurRecommad;
		m_objNormal.Value = !isCurRecommad;
		moduleProgress.InitData();
		UpdateProgressValue(GetCurrentJourneyProgress());
		if (isCurRecommad)
		{
			RefreshRecommad(playEnterAnimation, playEnterAnimation);
			if (!isFocus)
			{
				RefreshSoulPage(isShowSoul: true, isShowInfo: false);
			}
			inputActionBinding.m_DefaultAreaName = "AreaRecommand";
			navigationBinding.m_DefaultSelectedName = "AreaRecommand";
		}
		else
		{
			RefreshNormal(playEnterAnimation, playEnterAnimation);
		}
		RefreshRewardState();
		StoreManager.GetStore<JourneyStore>().TryToOpenUnlockWindow();
		if (playEnterAnimation)
		{
			PlayEnterPageAnimation();
		}
		RefreshChangeChapterGamePadIcon();
	}

	public override void RefreshPagePanel()
	{
		base.RefreshPagePanel();
		if (onBeginnerGuideJumpOpened != null && status != EUIStatus.PreOpen)
		{
			RefreshJourneyPage(playEnterAnimation: false);
			if (isShowed)
			{
				CompleteBeginnerGuideJump();
			}
		}
	}

	private void CompleteBeginnerGuideJump()
	{
		Action action = onBeginnerGuideJumpOpened;
		onBeginnerGuideJumpOpened = null;
		action?.Invoke();
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		onBeginnerGuideJumpOpened = null;
		isFocus = false;
		if (options != null)
		{
			if (options is LuaUIOptions)
			{
				LuaTable table = (options as LuaUIOptions).table;
				if (table.ContainsKey("onBeginnerGuideJumpOpened"))
				{
					onBeginnerGuideJumpOpened = table.Get<Action>("onBeginnerGuideJumpOpened");
				}
				if (table.ContainsKey("tabId"))
				{
					curTab = table.Get<int>("tabId");
				}
				if (table.ContainsKey("chapterId"))
				{
					initChapter = table.Get<int>("chapterId");
				}
				if (!TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetInstance().HasKey(curTab))
				{
					InitDefaultData();
				}
			}
			else if (options is PageStarJourneyOptions)
			{
				PageStarJourneyOptions pageStarJourneyOptions = options as PageStarJourneyOptions;
				pageStarJourneyOptions.GetAllParam(out var _tabId, out var _chapterId);
				if (pageStarJourneyOptions.journeyTargetId > 0)
				{
					isFocus = true;
					curOptionId = pageStarJourneyOptions.journeyTargetId;
					curTarget = pageStarJourneyOptions.journeyTargetId;
				}
				if (_tabId > 0)
				{
					curTab = _tabId;
				}
				if (_chapterId > 0)
				{
					initChapter = _chapterId;
				}
			}
		}
		else
		{
			curTarget = -1;
			InitDefaultData();
		}
	}

	public bool Check(UIOptions options)
	{
		if (AzurWorld.StoryMgr.IsPlaying)
		{
			return false;
		}
		if (AzurWorld.DungeonMgr.CheckIsDungeonScene())
		{
			return false;
		}
		if (BattleManager.IsInBossBattle())
		{
			return false;
		}
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(57))
		{
			return false;
		}
		return true;
	}

	public override void OnShow()
	{
		base.OnShow();
		StoreManager.GetStore<JourneyStore>().RefreshAllReddot();
		StoreManager.GetStore<JourneyStore>().TryToOpenUnlockWindow();
		TryHealJourneyListConsistency();
		RecoverCellsShowPoseOnReShow();
		CheckEnterPageAnimationRecovery();
		CompleteBeginnerGuideJump();
	}

	public override void OnTopChange()
	{
		base.OnTopChange();
		UIManager.GetTopPage(EUIGroup.Stack);
		TryHealJourneyListConsistency();
	}

	public override void OnHide()
	{
		StopEnterPageAnimationRecovery();
		StopDropAnimDelayTimers();
		base.OnHide();
		UnlockClaimReward();
		UnlockFirstEnterPageInteraction();
		RefreshAllJourneyReddot(forceUpdate: true);
		RemoveOpenAnimDelay();
	}

	public override void OnClose()
	{
		ClearJourneyNavigationReset();
		onBeginnerGuideJumpOpened = null;
		StopEnterPageAnimationRecovery();
		enterPageAnimationName = null;
		base.OnClose();
		StopClaimAnimDelayTimers();
		StopClaimAnimations();
		UnlockClaimReward();
		UnlockFirstEnterPageInteraction();
		if (claimRefreshDelayId != -1)
		{
			TimerMgr.instance.Stop(claimRefreshDelayId);
			claimRefreshDelayId = -1;
		}
		RefreshAllJourneyReddot(forceUpdate: true);
		RemoveOpenAnimDelay();
		m_onSelectTabRecommendTabGroup.Remove = OnRecommandSelectedTab;
		m_onSelectedModuleMenuGroup.Remove = OnSelectTabTab;
		m_onSelectedTabJourneyTask.Remove = OnJourneyTab;
		m_recommandNecessaryListJourneyInfo.SetOnDeleteAction(OnNecessaryJourneyGridAction);
		m_recommandUnnecessaryListJourneyInfo.SetOnDeleteAction(OnUnNecessaryJourneyGridAction);
		m_llistJourneyInfo.SetOnDeleteAction(OnJourneyTargetAction);
		m_recommandNecessaryListJourneyInfo.Dispose();
		m_recommandUnnecessaryListJourneyInfo.Dispose();
		m_llistJourneyInfo.Dispose();
		m_lTableViewLeftTabGroups.Dispose();
		m_btnNeccessaryLeft.Remove = OnClickLeft;
		m_btnNeccessaryRight.Remove = OnClickRight;
		m_btnTraceAndgoMapMiddle.Remove = OnClickJump;
		m_btnTraceAndgoMapLong.Remove = OnClickTrace;
		m_onClickSoul.Remove = OnClickSoul;
		m_btnUnTrace.Remove = OnClickUnTrace;
		AzurWorld.JourneyMgr.UnregisterEvent(EJourneyEvent.UpdateJourneyTaskServerData, OnEventJourneyTaskDataChange);
	}

	public override void Destroy()
	{
		ClearJourneyNavigationReset();
		StopEnterPageAnimationRecovery();
		enterPageAnimationName = null;
		StopDropAnimDelayTimers();
		base.Destroy();
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(ClosePage);
	}

	public void OnModuleEvent(UIEntity sender, EStarJourenyTask eve, BaseModuleEventArgs args = null)
	{
		switch (eve)
		{
		case EStarJourenyTask.CurReward:
			ReqCurPanelReward();
			break;
		case EStarJourenyTask.SelectedTarget:
		{
			StarJourneyArgs obj = args as StarJourneyArgs;
			curTarget = -1;
			RefreshTargetVisible();
			AudioManager.Play("Play_SFX_System_UI_StarJourney_General_Paper_Out_L1");
			if (obj.targetId != curInfoTarget && objSoulIsShow)
			{
				RefreshSoulPage(isShowSoul: false, isShowInfo: true);
			}
			break;
		}
		case EStarJourenyTask.SelectBig:
		{
			StarJourneyArgs starJourneyArgs = args as StarJourneyArgs;
			bigRewardId = starJourneyArgs.itemId;
			RefreshSoulPage(isShowSoul: true, isShowInfo: false);
			break;
		}
		}
	}

	public void OnUpdate(float time)
	{
		if (m_pendingJourneyFocusVersion >= 0)
		{
			TryResetJourneyNavigationSelection();
		}
	}

	private void RefreshTopBar(int tabId)
	{
		List<int> allUnLockChapterByTabId = StoreManager.GetStore<JourneyStore>().GetAllUnLockChapterByTabId(tabId);
		curTab = tabId;
		bool flag = TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetData(curTab).isRequired == 1;
		if (allUnLockChapterByTabId.Count > 0)
		{
			m_txtSubTitle.Value = "";
			m_objSubTitle.Value = true;
			if (!flag)
			{
				m_objSubTitle.Value = false;
			}
			else
			{
				m_txtSubTitle.Value = "";
				m_objSubTitle.Value = true;
			}
			RefreshUnnecessaryJourneyTasksVisible(flag);
			curChapters = allUnLockChapterByTabId;
			if (initChapter <= 0 || !curChapters.Contains(initChapter))
			{
				curChapter = curChapters.get_Item(allUnLockChapterByTabId.Count - 1);
				curChapterIndex = curChapters.Count - 1;
			}
			else
			{
				curChapter = initChapter;
				curChapterIndex = curChapters.IndexOf(curChapter);
			}
			RefreshAllNormalTarget(playAnim: false);
			if (!isFocus)
			{
				ResetJourneyInfoScrollViewPosition();
			}
			m_txtSubTitle.Value = TDBaseTable<TDJourneyChapterTable, TDJourneyChapter, int>.GetData(curChapter).name.value;
			m_alphaRight.Value = 1f;
			m_alphaLefyBtn.Value = 1f;
			m_rightInter.Value = true;
			m_leftInter.Value = true;
			if (curChapterIndex == allUnLockChapterByTabId.Count - 1 || allUnLockChapterByTabId.Count == 1)
			{
				m_rightInter.Value = false;
				m_alphaRight.Value = 0.2f;
			}
			if (curChapterIndex == 0 || allUnLockChapterByTabId.Count == 1)
			{
				m_leftInter.Value = false;
				m_alphaLefyBtn.Value = 0.2f;
			}
			if (curChapters.Count > 1)
			{
				StoreManager.GetStore<JourneyStore>().GetChapterBothSideReddot(curTab, curChapter, out var leftReddot, out var rightReddot);
				m_objReddotLeft.Value = leftReddot;
				m_objReddotRight.Value = rightReddot;
			}
			else
			{
				m_objReddotLeft.Value = false;
				m_objReddotRight.Value = false;
			}
			initChapter = -1;
		}
		else
		{
			MJLog.LogError("tabId:{0}下无chatper数据 请策划检查一下配置", tabId, ELogModule.Journey);
		}
	}

	private void RefreshTargetInfo(int targetId)
	{
		m_moduleBeginnerGuideEnter.Value.OnRefresh(targetId);
		if (targetId <= 0)
		{
			RefreshSoulPage(isShowSoul: true, isShowInfo: false);
			return;
		}
		RefreshSoulPage(isShowSoul: false, isShowInfo: true);
		if (TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().HasKey(targetId))
		{
			curInfoTarget = targetId;
			JourneyDataTarget journeyTargetTask = StoreManager.GetStore<JourneyStore>().GetJourneyTargetTask(curInfoTarget);
			int journeyIdByTargetId = StoreManager.GetStore<JourneyStore>().GetJourneyIdByTargetId(curInfoTarget);
			TDJourneyTaskTarget data = TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetData(curInfoTarget);
			TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(journeyIdByTargetId);
			m_imgCurjourney.Value = data.pic[0];
			m_txtCurjourneyTitle.Value = data.name.value;
			m_txtCurjourneyDesc.Value = data.guideDesc.value;
			m_objInfoBtns.Value = journeyTargetTask.serverJourneyTargetState != JourneyTargetState.COMPLETE;
			m_objComplete.Value = journeyTargetTask.serverJourneyTargetState == JourneyTargetState.COMPLETE;
			bool flag = StoreManager.GetStore<JourneyStore>().CanSetJourneyTrace(curInfoTarget);
			m_objTraceAndgoMapLong.Value = !journeyTargetTask.isTrace & flag;
			m_objUntraceAndGoMap.Value = journeyTargetTask.isTrace;
			TDJourneyTaskTarget data2 = TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetData(curInfoTarget);
			bool flag2 = false;
			if (data2 != null)
			{
				flag2 = data2.jumpId > 0;
			}
			m_objBtnUnTrace.Value = flag2;
			m_objBtnTraceNo.Value = !flag2 & flag;
		}
		else if (!TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().HasKey(targetId))
		{
			MJLog.LogError("journeyTargetId:{0} 在journey_task_target里不存在 请检查一下逻辑", targetId, ELogModule.Journey);
		}
		else
		{
			MJLog.LogError("可能点到了并列任务组上, 看一下预制体是不是没有挡住", ELogModule.Journey);
		}
	}

	private void RefreshRecommad(bool isDelay = false, bool playAnim = true)
	{
		SetRecommandPageAlpha(playAnim ? 0f : 1f);
		RefreshAllRecommandTarget();
		AddOpenAnimDelay(isDelay, playAnim);
		if (!playAnim)
		{
			SetRecommendTargetCellsAlpha(1f);
			RecoverCellsShowEndPose(necessaryJourneyTargetCells, necessaryJourneyTasks.Count);
			RecoverCellsShowEndPose(unNecessaryJourneyTargetCells, unNecessaryJourneyTasks.Count);
		}
	}

	private void RefreshNormal(bool isFirst, bool playAnim = true)
	{
		List<int> unTabIds = StoreManager.GetStore<JourneyStore>().GetUnTabIds();
		necessaryJourneyTargetCells.Clear();
		unNecessaryJourneyTargetCells.Clear();
		m_recommandNecessaryListJourneyInfo.Count = 0;
		m_recommandUnnecessaryListJourneyInfo.Count = 0;
		if (m_lTableViewLeftTabGroups.Count != unTabIds.Count)
		{
			m_lTableViewLeftTabGroups.Count = unTabIds.Count;
		}
		tabIsActiveByLogic = true;
		m_curSelectedModuleMenuGroup.Value = curTab;
		tabIsActiveByLogic = false;
		m_curSelectedJourneyTask.Value = (isFirst ? curOptionId : curTarget);
		if (!isFirst)
		{
			RefreshAllNormalTarget(playAnim);
		}
		AddOpenAnimDelay(isFirst, playAnim);
		if (!playAnim)
		{
			SetNormalTargetCellsAlpha(1f);
			RecoverCellsShowEndPose(normalJourneyTargetCells, curNormalJourneyTasks.Count);
		}
		StoreManager.GetStore<JourneyStore>().RefreshAllReddot();
	}

	private void RefreshAllNormalTarget(bool playAnim = true)
	{
		m_journeyListRefreshVersion++;
		m_journeyNavigationListReady = false;
		if (m_isSwitchingJourneyTab && !isFocus && isShowed && m_journeyNavigationArea != null)
		{
			m_pendingJourneyFocusVersion = m_journeyListRefreshVersion;
			m_pendingJourneyFocusTab = curTab;
			m_pendingJourneyFocusChapter = curChapter;
		}
		else
		{
			m_pendingJourneyFocusVersion = -1;
		}
		RefreshAllJourneyReddot();
		SetNormalPageAlpha(playAnim ? 0f : 1f);
		normalJourneyTargetCells.Clear();
		curNormalJourneyTasks = new List<JourneyItem>(StoreManager.GetStore<JourneyStore>().GetJourneyByChapterId(curChapter));
		bool flag = StoreManager.GetStore<JourneyStore>().IsUnlockJourneyCompletedAll(curTab, out var isAllJourneyCompleted);
		m_objTipsBar.Value = flag;
		m_objTipLock.Value = true;
		if (flag)
		{
			TDJourneyTab data = TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetData(StoreManager.GetStore<JourneyStore>().GetTabByChapter(curChapter));
			if (data.isRequired == 1)
			{
				if (isAllJourneyCompleted)
				{
					m_objTipLock.Value = false;
					m_txtTips.Value = string.Format(TDWordsTable.GetValue("tips_journeytask_tab_complete"), data.name.value);
				}
				else
				{
					StoreManager.GetStore<JourneyStore>().IsLastNecessaryComplete(out var nextTaskId);
					if (nextTaskId > 0)
					{
						TDJourneyTask data2 = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(nextTaskId);
						if (string.IsNullOrEmpty(data2.unlockDescNum.value))
						{
							m_txtTips.Value = data2.unlockDesc.value;
						}
						else
						{
							m_txtTips.Value = string.Format(data2.unlockDesc.value, data2.unlockDescNum.value);
						}
					}
					else
					{
						m_txtTips.Value = "Error";
						MJLog.LogError("理论上逻辑不该走到这里的 journey_task表里必修任务的nextTask，没有都配上 请检查一下表", ELogModule.Journey);
					}
				}
			}
			else if (isAllJourneyCompleted)
			{
				m_objTipLock.Value = false;
				m_txtTips.Value = string.Format(TDWordsTable.GetValue("tips_journeytask_tab_complete"), data.name.value);
			}
			else
			{
				m_txtTips.Value = TDWordsTable.GetValue("tips_journeytask_more_task_unlock");
			}
		}
		SaveReddotNew(curNormalJourneyTasks);
		m_llistJourneyInfo.Count = curNormalJourneyTasks.Count;
	}

	private void RefreshAllRecommandTarget()
	{
		m_journeyListRefreshVersion++;
		m_pendingJourneyFocusVersion = -1;
		necessaryJourneyTasks = new List<JourneyItem>(StoreManager.GetStore<JourneyStore>().GetNecessaryJourney());
		unNecessaryJourneyTasks = new List<JourneyItem>(StoreManager.GetStore<JourneyStore>().GetUnNecessaryJourney());
		reddotStringCache.Clear();
		necessaryJourneyTargetCells.Clear();
		unNecessaryJourneyTargetCells.Clear();
		normalJourneyTargetCells.Clear();
		m_recommandNecessaryListJourneyInfo.Count = necessaryJourneyTasks.Count;
		m_objRecommandGrid.Value = unNecessaryJourneyTasks.Count > 0;
		SaveReddotNew(unNecessaryJourneyTasks);
		m_recommandUnnecessaryListJourneyInfo.Count = unNecessaryJourneyTasks.Count;
		m_llistJourneyInfo.Count = 0;
		m_lTableViewLeftTabGroups.Count = 0;
		bool flag = StoreManager.GetStore<JourneyStore>().RecommandIsCompleteAll(out var _);
		m_objTipsBar.Value = flag;
		if (flag)
		{
			m_txtTips.Value = TDWordsTable.GetValue("tips_journeytask_more_task_unlock");
		}
	}

	private void RefreshUnnecessaryJourneyTasksVisible(bool isNecessary)
	{
		if (isNecessary)
		{
			if (AppConfigManager.IsMobilePlatformForUI)
			{
				m_offsetLtableView.sizeDelta = new Vector2(m_offsetLtableView.sizeDelta.x, mobileNecessaryHeight);
				m_offsetLtableView.anchoredPosition = new Vector2(m_offsetLtableView.anchoredPosition.x, mobileNecessaryPositionY);
			}
			else
			{
				m_offsetLtableView.sizeDelta = new Vector2(m_offsetLtableView.sizeDelta.x, necessaryHeight);
				m_offsetLtableView.anchoredPosition = new Vector2(m_offsetLtableView.anchoredPosition.x, necessaryPositionY);
			}
		}
		else if (AppConfigManager.IsMobilePlatformForUI)
		{
			m_offsetLtableView.sizeDelta = new Vector2(m_offsetLtableView.sizeDelta.x, mobileUnnecessaryHeight);
			m_offsetLtableView.anchoredPosition = new Vector2(m_offsetLtableView.anchoredPosition.x, mobileUnnecessaryPositionY);
		}
		else
		{
			m_offsetLtableView.sizeDelta = new Vector2(m_offsetLtableView.sizeDelta.x, unnecessaryHeight);
			m_offsetLtableView.anchoredPosition = new Vector2(m_offsetLtableView.anchoredPosition.x, unnecessaryPositionY);
		}
	}

	private void RefreshTargetVisible()
	{
		RefreshTargetCellsVisible(necessaryJourneyTargetCells, m_recommandNecessaryListJourneyInfo.Count);
		RefreshTargetCellsVisible(unNecessaryJourneyTargetCells, m_recommandUnnecessaryListJourneyInfo.Count);
		RefreshTargetCellsVisible(normalJourneyTargetCells, m_llistJourneyInfo.Count);
	}

	private void ResetJourneyInfoScrollViewPosition()
	{
		if (!(m_ltableviewJourneyInfoScrollView == null))
		{
			m_ltableviewJourneyInfoScrollView.StopMovement();
			m_ltableviewJourneyInfoScrollView.verticalNormalizedPosition = 1f;
			if (!(m_ltableviewJourneyInfoScrollView.content == null))
			{
				m_ltableviewJourneyInfoScrollView.content.DOKill();
				Vector2 anchoredPosition = m_ltableviewJourneyInfoScrollView.content.anchoredPosition;
				anchoredPosition.y = 0f;
				m_ltableviewJourneyInfoScrollView.content.anchoredPosition = anchoredPosition;
			}
		}
	}

	private void RefreshSoulPage(bool isShowSoul, bool isShowInfo)
	{
		m_objInfo.Value = isShowInfo;
		if (isShowSoul && !objSoulIsShow)
		{
			curInfoTarget = -1;
			curTarget = -1;
			AudioManager.Play("Play_SFX_System_UI_StarJourney_General_Paper_In_L1");
			m_moduleSoul.Value.SetSoulessenceId(StoreManager.GetStore<JourneyStore>().GetBigRewardItemId());
		}
		else if (!isShowSoul && objSoulIsShow)
		{
			AudioManager.Play("Play_SFX_System_UI_StarJourney_General_Paper_Out_L1");
		}
		m_alphaSoulessencePage.Value = (isShowSoul ? 1f : 0f);
		m_interRecommandPage.Value = (isShowSoul ? true : false);
		if (isShowSoul)
		{
			m_animSoulPage.Play("anim_pagestarjourney_soulessencepage_in");
		}
		objSoulIsShow = isShowSoul;
		if (isShowSoul)
		{
			m_moduleSoul.Value.Resume();
		}
		else
		{
			m_moduleSoul.Value.Pause();
		}
		moduleProgress.SetHasOpenSoul(isShowSoul);
	}

	private void RefreshRewardState()
	{
		switch (StoreManager.GetStore<JourneyStore>().HasBigReward())
		{
		case JourneyStarState.Normal:
			m_objSoulCheck.Value = true;
			m_objSoulReward.Value = false;
			m_objImgClaimable.Value = false;
			m_objSoulComplete.Value = false;
			break;
		case JourneyStarState.Reward:
			m_objSoulCheck.Value = false;
			m_objSoulReward.Value = true;
			m_objImgClaimable.Value = true;
			m_objSoulComplete.Value = false;
			break;
		case JourneyStarState.Complete:
			m_objSoulCheck.Value = false;
			m_objSoulReward.Value = false;
			m_objImgClaimable.Value = false;
			m_objSoulComplete.Value = true;
			break;
		}
	}

	private void RefreshTargetCellsVisible(Dictionary<int, CellStarJourneyTarget> targetCells, int count)
	{
		foreach (KeyValuePair<int, CellStarJourneyTarget> targetCell in targetCells)
		{
			if (targetCell.Key >= 0 && targetCell.Key < count && targetCell.Value != null)
			{
				targetCell.Value.RefreshSelectedState(isSelected: false);
			}
		}
	}

	private bool IsJourneyItemListChanged(List<JourneyItem> oldItems, List<JourneyItem> newItems)
	{
		if (oldItems == null || newItems == null)
		{
			return oldItems != newItems;
		}
		if (oldItems.Count != newItems.Count)
		{
			return true;
		}
		for (int i = 0; i < oldItems.Count; i++)
		{
			if (IsJourneyItemChanged(oldItems.get_Item(i), newItems.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	private bool IsJourneyItemChanged(JourneyItem oldItem, JourneyItem newItem)
	{
		if (oldItem.journeyId == newItem.journeyId && oldItem.targetId == newItem.targetId && oldItem.type == newItem.type)
		{
			return oldItem.taskType != newItem.taskType;
		}
		return true;
	}

	private bool HasCellsTraceStateChanged(Dictionary<int, CellStarJourneyTarget> targetCells)
	{
		if (targetCells == null || targetCells.Count == 0)
		{
			return false;
		}
		foreach (KeyValuePair<int, CellStarJourneyTarget> targetCell in targetCells)
		{
			CellStarJourneyTarget value = targetCell.Value;
			if (value == null)
			{
				continue;
			}
			int num = value.GetCurTarget();
			if (num > 0)
			{
				JourneyDataTarget journeyTargetTask = StoreManager.GetStore<JourneyStore>().GetJourneyTargetTask(num);
				if (journeyTargetTask != null && value.IsTracing() != journeyTargetTask.isTrace)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool HasCellsDisplayStateChanged(Dictionary<int, CellStarJourneyTarget> targetCells)
	{
		if (targetCells == null || targetCells.Count == 0)
		{
			return false;
		}
		foreach (KeyValuePair<int, CellStarJourneyTarget> targetCell in targetCells)
		{
			if (targetCell.Value != null && targetCell.Value.IsDisplayStateChanged())
			{
				return true;
			}
		}
		return false;
	}

	private void UpdateCellsTraceState(Dictionary<int, CellStarJourneyTarget> targetCells)
	{
		if (targetCells == null || targetCells.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, CellStarJourneyTarget> targetCell in targetCells)
		{
			CellStarJourneyTarget value = targetCell.Value;
			if (value == null)
			{
				continue;
			}
			int num = value.GetCurTarget();
			if (num > 0)
			{
				JourneyDataTarget journeyTargetTask = StoreManager.GetStore<JourneyStore>().GetJourneyTargetTask(num);
				if (journeyTargetTask != null)
				{
					value.RefreshTraceAnimation(journeyTargetTask.isTrace);
				}
			}
		}
	}

	private void SetRecommendTargetCellsAlpha(float alpha)
	{
		SetTargetCellsAlpha(necessaryJourneyTargetCells, necessaryJourneyTasks.Count, alpha);
		SetTargetCellsAlpha(unNecessaryJourneyTargetCells, unNecessaryJourneyTasks.Count, alpha);
	}

	private void SetNormalTargetCellsAlpha(float alpha)
	{
		SetTargetCellsAlpha(normalJourneyTargetCells, curNormalJourneyTasks.Count, alpha);
	}

	private void RecoverCellsShowEndPose(Dictionary<int, CellStarJourneyTarget> cells, int count)
	{
		for (int i = 0; i < count; i++)
		{
			if (cells.TryGetValue(i, out var value))
			{
				value?.EnsureShowEndPose();
			}
		}
	}

	private void RecoverCellsShowPoseOnReShow()
	{
		if (openAnimDelayId == -1 && recommendCellShowAnimDelayIds.Count <= 0 && normalCellShowAnimDelayIds.Count <= 0)
		{
			if (isCurRecommad)
			{
				RecoverCellsShowEndPose(necessaryJourneyTargetCells, necessaryJourneyTasks.Count);
				RecoverCellsShowEndPose(unNecessaryJourneyTargetCells, unNecessaryJourneyTasks.Count);
			}
			else
			{
				RecoverCellsShowEndPose(normalJourneyTargetCells, curNormalJourneyTasks.Count);
			}
		}
	}

	private void SetTargetCellsAlpha(Dictionary<int, CellStarJourneyTarget> targetCells, int count, float alpha)
	{
		for (int i = 0; i < count; i++)
		{
			if (targetCells.TryGetValue(i, out var value))
			{
				value?.SetShowAlpha(alpha);
			}
		}
	}

	private void SaveReddotNew(List<JourneyItem> items)
	{
		reddotStringCache.Clear();
		foreach (JourneyItem item in items)
		{
			string text = string.Empty;
			if (item.taskType == JourneyTaskType.Parallel)
			{
				if (item.type == JourneyItemType.Target)
				{
					text = StoreManager.GetStore<JourneyStore>().GetTargetRedDotNameByParraleTargetId(item.targetId, isNewRedDot: true);
				}
				else if (item.type == JourneyItemType.Task)
				{
					text = StoreManager.GetStore<JourneyStore>().GetJourneyRedDotNameByJourneyTaskId(item.journeyId, isNewRedDot: true);
				}
			}
			else if (item.taskType == JourneyTaskType.Linear)
			{
				text = StoreManager.GetStore<JourneyStore>().GetJourneyRedDotNameByJourneyTaskId(item.journeyId, isNewRedDot: true);
			}
			int tabId = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(item.journeyId).tabId;
			bool flag = false;
			if (TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetInstance().HasKey(tabId))
			{
				flag = TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetData(tabId).isRequired == 1;
			}
			if (!flag && !string.IsNullOrEmpty(text))
			{
				reddotStringCache.Add(text);
			}
		}
	}

	private void RefreshAllJourneyReddot(bool forceUpdate = false)
	{
		Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
		if ((topPage != null && topPage.name == "pageStarJourney") | forceUpdate)
		{
			foreach (string item in reddotStringCache)
			{
				if (!string.IsNullOrEmpty(item))
				{
					AzurWorld.RedDotMgr.MarkNew(item);
				}
			}
		}
		reddotStringCache.Clear();
		RefreshJourneyItemsReddot(curNormalJourneyTasks);
		RefreshJourneyItemsReddot(necessaryJourneyTasks);
		RefreshJourneyItemsReddot(unNecessaryJourneyTasks);
	}

	private void RefreshJourneyItemsReddot(List<JourneyItem> items)
	{
		if (items == null)
		{
			return;
		}
		foreach (JourneyItem item in items)
		{
			if (item.taskType == JourneyTaskType.Parallel && item.type == JourneyItemType.Target)
			{
				StoreManager.GetStore<JourneyStore>().RefreshJourneyRedDot(item.targetId);
			}
			else
			{
				StoreManager.GetStore<JourneyStore>().RefreshJourneyRedDot(item.journeyId);
			}
		}
	}

	private void OnClickUnTrace()
	{
		TDJourneyTaskTarget data = TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetData(curInfoTarget);
		if (data.jumpId > 0)
		{
			TDCommonJump data2 = TDBaseTable<TDCommonJumpTable, TDCommonJump, int>.GetData(data.jumpId);
			if (!string.IsNullOrEmpty(data2.page) && UIManager.IsPageOpeningOrOpened(data2.page))
			{
				return;
			}
		}
		StoreManager.GetStore<JourneyStore>().CancelTraceJourneyTask((int errorCode, object obj) =>
		{
			if (errorCode == 0)
			{
				VarList varList = VarList.Get();
				varList.AddInt(5);
				varList.AddBool(value: false);
				EventAdapter<EMainCityEvents>.instance.Dispatch(EMainCityEvents.ChangeTaskHud, varList);
			}
		});
	}

	private void OnClickTrace()
	{
		if (!StoreManager.GetStore<JourneyStore>().CanSetJourneyTrace(curInfoTarget))
		{
			return;
		}
		StoreManager.GetStore<JourneyStore>().SetTraceJourneyTask(curInfoTarget, (int errorCode, object data) =>
		{
			if (errorCode == 0)
			{
				AudioManager.Play("Play_SFX_System_UI_StarJourney_General_Task_Track_L1");
				TDJourneyTaskTarget data2 = TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetData(curInfoTarget);
				if (data2.jumpId > 0 && !JourneyTraceJumpHelper.TryOpenBigMapFromJourneyTrace(data2))
				{
					AzurWorld.JumpMgr.JumpToCs(data2.jumpId);
				}
				VarList varList = VarList.Get();
				varList.AddInt(5);
				varList.AddBool(value: true);
				EventAdapter<EMainCityEvents>.instance.Dispatch(EMainCityEvents.ChangeTaskHud, varList);
			}
		});
	}

	private void OnClickJump()
	{
		if (TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().HasKey(curInfoTarget))
		{
			TDJourneyTaskTarget data = TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetData(curInfoTarget);
			if (data.jumpId > 0 && !JourneyTraceJumpHelper.TryOpenBigMapFromJourneyTrace(data))
			{
				AzurWorld.JumpMgr.JumpToCs(data.jumpId);
			}
		}
	}

	private void OnClickRight()
	{
		if (0 <= curChapterIndex && curChapterIndex < curChapters.Count)
		{
			m_alphaLefyBtn.Value = 1f;
			m_alphaRight.Value = 1f;
			m_leftInter.Value = true;
			m_rightInter.Value = true;
			curChapterIndex++;
			if (curChapterIndex >= curChapters.Count - 1)
			{
				m_rightInter.Value = false;
				m_alphaRight.Value = 0.2f;
				curChapterIndex = curChapters.Count - 1;
			}
			int num = curChapter;
			curChapter = curChapters.get_Item(curChapterIndex);
			if (num != curChapter)
			{
				AudioManager.Play("Play_SFX_System_UI_StarJourney_General_Click_L1");
				RefreshAllNormalTarget();
				ResetJourneyInfoScrollViewPosition();
				m_txtSubTitle.Value = TDBaseTable<TDJourneyChapterTable, TDJourneyChapter, int>.GetData(curChapter).name.value;
				StoreManager.GetStore<JourneyStore>().GetChapterBothSideReddot(curTab, curChapter, out var leftReddot, out var rightReddot);
				m_objReddotLeft.Value = leftReddot;
				m_objReddotRight.Value = rightReddot;
				PlayNormalTargetShowAnimations();
			}
			if (StoreManager.GetStore<JourneyStore>().HasBigReward() != JourneyStarState.Complete)
			{
				RefreshSoulPage(isShowSoul: true, isShowInfo: false);
				return;
			}
			if (TryGetDefaultNormalJourneyTargetId(curNormalJourneyTasks, out var targetId))
			{
				m_curSelectedJourneyTask.Value = targetId;
				{
					foreach (KeyValuePair<int, CellStarJourneyTarget> normalJourneyTargetCell in normalJourneyTargetCells)
					{
						if (targetId == normalJourneyTargetCell.Value.GetCurTarget())
						{
							normalJourneyTargetCell.Value.RefreshSelectedState(isSelected: true);
						}
					}
					return;
				}
			}
			RefreshSoulPage(isShowSoul: true, isShowInfo: false);
		}
		else
		{
			MJLog.LogError("数据有问题 点击出错 请检查 curChapterIndex:{0}   curChapters.Count:{1}", curChapterIndex, curChapters.Count, ELogModule.Journey);
		}
	}

	private void OnClickLeft()
	{
		if (0 <= curChapterIndex && curChapterIndex < curChapters.Count)
		{
			m_alphaLefyBtn.Value = 1f;
			m_alphaRight.Value = 1f;
			m_leftInter.Value = true;
			m_rightInter.Value = true;
			curChapterIndex--;
			if (curChapterIndex <= 0)
			{
				m_leftInter.Value = false;
				m_alphaLefyBtn.Value = 0.2f;
				curChapterIndex = 0;
			}
			int num = curChapter;
			curChapter = curChapters.get_Item(curChapterIndex);
			if (num != curChapter)
			{
				AudioManager.Play("Play_SFX_System_UI_StarJourney_General_Click_L1");
				RefreshAllNormalTarget();
				ResetJourneyInfoScrollViewPosition();
				m_txtSubTitle.Value = TDBaseTable<TDJourneyChapterTable, TDJourneyChapter, int>.GetData(curChapter).name.value;
				StoreManager.GetStore<JourneyStore>().GetChapterBothSideReddot(curTab, curChapter, out var leftReddot, out var rightReddot);
				m_objReddotLeft.Value = leftReddot;
				m_objReddotRight.Value = rightReddot;
				PlayNormalTargetShowAnimations();
			}
			if (StoreManager.GetStore<JourneyStore>().HasBigReward() != JourneyStarState.Complete)
			{
				RefreshSoulPage(isShowSoul: true, isShowInfo: false);
				return;
			}
			if (TryGetDefaultNormalJourneyTargetId(curNormalJourneyTasks, out var targetId))
			{
				m_curSelectedJourneyTask.Value = targetId;
				{
					foreach (KeyValuePair<int, CellStarJourneyTarget> normalJourneyTargetCell in normalJourneyTargetCells)
					{
						if (targetId == normalJourneyTargetCell.Value.GetCurTarget())
						{
							normalJourneyTargetCell.Value.RefreshSelectedState(isSelected: true);
						}
					}
					return;
				}
			}
			RefreshSoulPage(isShowSoul: true, isShowInfo: false);
		}
		else
		{
			MJLog.LogError("数据有问题 点击出错 请检查 curChapterIndex:{0}   curChapters.Count:{1}", curChapterIndex, curChapters.Count, ELogModule.Journey);
		}
	}

	private void OnClickSoul()
	{
		PageStarSoulEssenceSelectOptions pageStarSoulEssenceSelectOptions = ClassManager.Get<PageStarSoulEssenceSelectOptions>();
		if (bigRewardId > 0)
		{
			pageStarSoulEssenceSelectOptions.itemId = bigRewardId;
			UIManager.Open("pageJourneySoulEssenceSelect", pageStarSoulEssenceSelectOptions);
			return;
		}
		foreach (KeyValuePair<int, TDJourneyPointReward> item in TDBaseTable<TDJourneyPointRewardTable, TDJourneyPointReward, int>.GetInstance())
		{
			if (item.Value.isBigReward == 1)
			{
				pageStarSoulEssenceSelectOptions.itemId = DataUtil.ParseRewardConfig(item.Value.reward).get_Item(0).itemId;
				UIManager.Open("pageJourneySoulEssenceSelect", pageStarSoulEssenceSelectOptions);
				return;
			}
		}
		MJLog.LogError("大奖id为:{0} 请检查一下逻辑", bigRewardId, ELogModule.Journey);
	}

	private void OnSelectTabTab(int tabId)
	{
		m_isSwitchingJourneyTab = !tabIsActiveByLogic;
		try
		{
			if (!tabIsActiveByLogic)
			{
				AudioManager.Play("Play_SFX_System_UI_StarJourney_General_Click_L1");
				SetNormalPageAlpha(0f);
			}
			RefreshTopBar(tabId);
			if (!tabIsActiveByLogic)
			{
				PlayNormalTargetShowAnimations();
			}
			tabIsActiveByLogic = false;
			int targetId;
			if (StoreManager.GetStore<JourneyStore>().HasBigReward() != JourneyStarState.Complete)
			{
				RefreshSoulPage(isShowSoul: true, isShowInfo: false);
			}
			else if (TryGetDefaultNormalJourneyTargetId(curNormalJourneyTasks, out targetId))
			{
				m_curSelectedJourneyTask.Value = targetId;
				foreach (KeyValuePair<int, CellStarJourneyTarget> normalJourneyTargetCell in normalJourneyTargetCells)
				{
					if (targetId == normalJourneyTargetCell.Value.GetCurTarget())
					{
						normalJourneyTargetCell.Value.RefreshSelectedState(isSelected: true);
					}
				}
			}
			else
			{
				RefreshSoulPage(isShowSoul: true, isShowInfo: false);
			}
			isFocus = false;
		}
		finally
		{
			m_isSwitchingJourneyTab = false;
			TryResetJourneyNavigationSelection();
		}
	}

	private void InitJourneyNavigationReset()
	{
		m_journeyNavigationList = m_llistJourneyInfo.bindData.obj as LList;
		m_journeyNavigationArea = navigationBinding?.FindAreaByName("middleJourney");
		if (m_journeyNavigationList != null)
		{
			LList journeyNavigationList = m_journeyNavigationList;
			journeyNavigationList.onLoadCompleteHandler = (Action)Delegate.Combine(journeyNavigationList.onLoadCompleteHandler, new Action(OnJourneyNavigationListLoaded));
		}
	}

	private void ClearJourneyNavigationReset()
	{
		m_pendingJourneyFocusVersion = -1;
		m_journeyListRefreshVersion++;
		m_journeyNavigationListReady = false;
		if (m_journeyNavigationList != null)
		{
			LList journeyNavigationList = m_journeyNavigationList;
			journeyNavigationList.onLoadCompleteHandler = (Action)Delegate.Remove(journeyNavigationList.onLoadCompleteHandler, new Action(OnJourneyNavigationListLoaded));
		}
		m_journeyNavigationList = null;
		m_journeyNavigationArea = null;
	}

	private void OnJourneyNavigationListLoaded()
	{
		m_journeyNavigationListReady = true;
		TryResetJourneyNavigationSelection();
	}

	private void TryResetJourneyNavigationSelection()
	{
		if (m_pendingJourneyFocusVersion < 0 || m_isSwitchingJourneyTab)
		{
			return;
		}
		if (m_pendingJourneyFocusVersion != m_journeyListRefreshVersion || m_pendingJourneyFocusTab != curTab || m_pendingJourneyFocusChapter != curChapter || isCurRecommad)
		{
			m_pendingJourneyFocusVersion = -1;
		}
		else
		{
			if (!m_journeyNavigationListReady || m_journeyNavigationList == null || m_journeyNavigationList.IsFrameLoading() || !bShow || !isOnTop || navigationBinding == null || m_journeyNavigationArea == null || !InputManager.IsEnableGamePad || !navigationBinding.IsInitialized || !navigationBinding.navigationEnabled || !m_journeyNavigationArea.navigationEnabled || navigationBinding.currentAreaName != "middleJourney" || !(UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState) || pageAreaState.pageName != name || pageAreaState.areaName != "middleJourney")
			{
				return;
			}
			EventSystem current = EventSystem.current;
			if (current == null || current.alreadySelecting || UINavigationBinding.NavigationBindingConfig.HasZeroScaleParent(m_journeyNavigationList.transform))
			{
				return;
			}
			LuaTable luaTable = LuaShitManager.GuideManager.DoFunc<LuaTable>("getGuideNavigationGo");
			if (luaTable != null && luaTable.SafeGet<GameObject>("submitGo") != null)
			{
				return;
			}
			if (current.currentSelectedGameObject != null && current.currentSelectedGameObject.transform.IsChildOf(m_journeyNavigationList.transform))
			{
				current.SetSelectedGameObject(null);
			}
			navigationBinding.ResetCurrentArea(0, 0, ignoreRestore: true);
			m_journeyNavigationArea.CurrentSelectableObj = null;
			LSelectable firstJourneyNavigationSelectable = GetFirstJourneyNavigationSelectable();
			if (firstJourneyNavigationSelectable == null)
			{
				if (curNormalJourneyTasks.Count == 0)
				{
					m_pendingJourneyFocusVersion = -1;
				}
				return;
			}
			for (int i = 0; i < m_journeyNavigationArea.bindingConfigs.Length; i++)
			{
				UINavigationBinding.NavigationBindingConfig navigationBindingConfig = m_journeyNavigationArea.bindingConfigs[i];
				int num = navigationBindingConfig.cachedSelectables.IndexOf(firstJourneyNavigationSelectable);
				if (num >= 0)
				{
					m_journeyNavigationArea.defaultSelectedIndex = i;
					navigationBindingConfig.defaultSelectedIndex = num;
					bool skipAutoSubmitOnRestoreSelected = m_journeyNavigationArea.skipAutoSubmitOnRestoreSelected;
					m_journeyNavigationArea.skipAutoSubmitOnRestoreSelected = true;
					try
					{
						navigationBinding.SetSelectedIndex(i, num);
					}
					finally
					{
						m_journeyNavigationArea.skipAutoSubmitOnRestoreSelected = skipAutoSubmitOnRestoreSelected;
					}
					if (current.currentSelectedGameObject == firstJourneyNavigationSelectable.gameObject)
					{
						m_pendingJourneyFocusVersion = -1;
						ResetJourneyInfoScrollViewPosition();
					}
					break;
				}
			}
		}
	}

	private LSelectable GetFirstJourneyNavigationSelectable()
	{
		for (int i = 0; i < curNormalJourneyTasks.Count; i++)
		{
			JourneyItem journeyItem = curNormalJourneyTasks.get_Item(i);
			if (journeyItem.taskType != JourneyTaskType.Parallel || (journeyItem.type == JourneyItemType.Target && journeyItem.targetId > 0))
			{
				if (!normalJourneyTargetCells.TryGetValue(i, out var value) || value == null || value.gameObject == null || !value.gameObject.activeInHierarchy)
				{
					return null;
				}
				LTabItem component = value.gameObject.GetComponent<LTabItem>();
				if (IsJourneyNavigationSelectable(component))
				{
					return component;
				}
				LButton component2 = value.bind.GetComponent<LButton>("btn_select");
				if (IsJourneyNavigationSelectable(component2))
				{
					return component2;
				}
				LButton component3 = value.bind.GetComponent<LButton>("btn_reward");
				if (!IsJourneyNavigationSelectable(component3))
				{
					return null;
				}
				return component3;
			}
		}
		return null;
	}

	private static bool IsJourneyNavigationSelectable(LSelectable selectable)
	{
		if (selectable != null && selectable.isActiveAndEnabled && selectable.interactable && selectable.ShouldBeManaged() && selectable.navigation.mode != Navigation.Mode.None)
		{
			return !UINavigationBinding.NavigationBindingConfig.HasZeroScaleParent(selectable.transform);
		}
		return false;
	}

	private bool TryGetDefaultNormalJourneyTargetId(List<JourneyItem> itemList, out int targetId)
	{
		targetId = -1;
		int num = -1;
		if (itemList == null)
		{
			return false;
		}
		foreach (JourneyItem item in itemList)
		{
			if ((item.type != JourneyItemType.Target && item.taskType == JourneyTaskType.Parallel) || (item.targetId <= 0 && item.type == JourneyItemType.Target && item.taskType == JourneyTaskType.Parallel))
			{
				continue;
			}
			int num2 = -1;
			if (item.taskType == JourneyTaskType.Linear)
			{
				JourneyData joureyDataByJourneyId = StoreManager.GetStore<JourneyStore>().GetJoureyDataByJourneyId(item.journeyId);
				int index;
				if ((index = joureyDataByJourneyId.curCompleteNum) >= joureyDataByJourneyId.sortTargetIds.Count)
				{
					index = joureyDataByJourneyId.sortTargetIds.Count - 1;
				}
				num2 = joureyDataByJourneyId.sortTargetIds.get_Item(index);
			}
			else
			{
				num2 = item.targetId;
			}
			JourneyDataTarget journeyTargetTask = StoreManager.GetStore<JourneyStore>().GetJourneyTargetTask(num2);
			if (journeyTargetTask == null)
			{
				continue;
			}
			if (journeyTargetTask.serverJourneyTargetState == JourneyTargetState.PROGRESS)
			{
				targetId = num2;
				return true;
			}
			if (journeyTargetTask.serverJourneyTargetState != JourneyTargetState.COMPLETE || num > 0)
			{
				continue;
			}
			if (item.taskType == JourneyTaskType.Linear)
			{
				JourneyData joureyDataByJourneyId2 = StoreManager.GetStore<JourneyStore>().GetJoureyDataByJourneyId(item.journeyId);
				int index2;
				if ((index2 = joureyDataByJourneyId2.curCompleteNum) >= joureyDataByJourneyId2.sortTargetIds.Count)
				{
					index2 = joureyDataByJourneyId2.sortTargetIds.Count - 1;
				}
				num2 = joureyDataByJourneyId2.sortTargetIds.get_Item(index2);
			}
			else
			{
				num2 = item.targetId;
			}
			num = num2;
		}
		if (num > 0)
		{
			targetId = num;
			return true;
		}
		return false;
	}

	private void OnJourneyTab(int targetId)
	{
		int num = curInfoTarget;
		RefreshTargetInfo(targetId);
		if (targetId != num)
		{
			PlayInfoPageChangeAnimation();
		}
	}

	private void OnRecommandSelectedTab(int targetId)
	{
		int num = curInfoTarget;
		RefreshTargetInfo(targetId);
		if (targetId != num)
		{
			PlayInfoPageChangeAnimation();
		}
	}

	private void OnJourneyTabAction(GameObject go, int index, bool isReload, CellStarJourneyTab cell)
	{
		List<int> tabIds = StoreManager.GetStore<JourneyStore>().GetTabIds();
		if (cell != null && index >= 0 && index < tabIds.Count)
		{
			cell.InitData(tabIds.get_Item(index));
		}
	}

	private void OnJourneyTargetAction(GameObject go, int index, bool isReload, CellStarJourneyTarget cell)
	{
		if (cell != null && index >= 0 && index < curNormalJourneyTasks.Count)
		{
			cell.InitData(curNormalJourneyTasks.get_Item(index), curTarget);
			normalJourneyTargetCells.set_Item(index, cell);
		}
	}

	private void OnUnNecessaryJourneyGridAction(GameObject go, int index, bool isReload, CellStarJourneyTarget cell)
	{
		if (cell != null && index >= 0 && index < unNecessaryJourneyTasks.Count)
		{
			cell.InitData(unNecessaryJourneyTasks.get_Item(index), curTarget);
			unNecessaryJourneyTargetCells.set_Item(index, cell);
		}
	}

	private void OnNecessaryJourneyGridAction(GameObject go, int index, bool isReload, CellStarJourneyTarget cell)
	{
		if (cell != null && index >= 0 && index < necessaryJourneyTasks.Count)
		{
			cell.InitData(necessaryJourneyTasks.get_Item(index), curTarget);
			necessaryJourneyTargetCells.set_Item(index, cell);
		}
	}

	private void OnEventJourneyTaskDataChange(EJourneyEvent id, VarList args)
	{
		float num = claimRevealEndTime - Time.time;
		if (num > 0f)
		{
			ScheduleRefreshAfterClaimReveal(num);
		}
		else
		{
			RefreshOnJourneyTaskDataChange();
		}
	}

	private void ScheduleRefreshAfterClaimReveal(float waitSeconds)
	{
		if (claimRefreshDelayId != -1)
		{
			TimerMgr.instance.Stop(claimRefreshDelayId);
		}
		claimRefreshDelayId = TimerMgr.instance.Once((float _) =>
		{
			claimRefreshDelayId = -1;
			float num = claimRevealEndTime - Time.time;
			if (num > 0f)
			{
				ScheduleRefreshAfterClaimReveal(num);
			}
			else
			{
				RefreshOnJourneyTaskDataChange();
			}
		}, waitSeconds);
	}

	private void RefreshOnJourneyTaskDataChange()
	{
		StopClaimAnimDelayTimers();
		StopClaimAnimations();
		UnlockClaimReward();
		ShowSwitchBeginnerToNormalPage();
		if (isCurRecommad)
		{
			bool flag = IsJourneyItemListChanged(necessaryJourneyTasks, StoreManager.GetStore<JourneyStore>().GetNecessaryJourney()) || IsJourneyItemListChanged(unNecessaryJourneyTasks, StoreManager.GetStore<JourneyStore>().GetUnNecessaryJourney());
			if (!flag && (HasCellsTraceStateChanged(necessaryJourneyTargetCells) || HasCellsTraceStateChanged(unNecessaryJourneyTargetCells)) && !HasCellsDisplayStateChanged(necessaryJourneyTargetCells) && !HasCellsDisplayStateChanged(unNecessaryJourneyTargetCells))
			{
				UpdateCellsTraceState(necessaryJourneyTargetCells);
				UpdateCellsTraceState(unNecessaryJourneyTargetCells);
			}
			else
			{
				RefreshRecommad(isDelay: false, flag);
			}
			foreach (KeyValuePair<int, CellStarJourneyTarget> necessaryJourneyTargetCell in necessaryJourneyTargetCells)
			{
				if (curInfoTarget == necessaryJourneyTargetCell.Value.GetCurTarget())
				{
					necessaryJourneyTargetCell.Value.RefreshSelectedState(isSelected: true);
					break;
				}
			}
			foreach (KeyValuePair<int, CellStarJourneyTarget> unNecessaryJourneyTargetCell in unNecessaryJourneyTargetCells)
			{
				if (curInfoTarget == unNecessaryJourneyTargetCell.Value.GetCurTarget())
				{
					unNecessaryJourneyTargetCell.Value.RefreshSelectedState(isSelected: true);
					break;
				}
			}
		}
		else
		{
			bool flag2 = !IsJourneyItemListChanged(curNormalJourneyTasks, StoreManager.GetStore<JourneyStore>().GetJourneyByChapterId(curChapter)) && HasCellsTraceStateChanged(normalJourneyTargetCells);
			if (flag2 && !HasCellsDisplayStateChanged(normalJourneyTargetCells))
			{
				UpdateCellsTraceState(normalJourneyTargetCells);
			}
			else
			{
				bool flag3 = isFocus;
				if (flag2)
				{
					isFocus = true;
				}
				RefreshNormal(isFirst: false, playAnim: false);
				if (flag2)
				{
					isFocus = flag3;
				}
			}
			foreach (KeyValuePair<int, CellStarJourneyTarget> normalJourneyTargetCell in normalJourneyTargetCells)
			{
				if (curInfoTarget == normalJourneyTargetCell.Value.GetCurTarget())
				{
					normalJourneyTargetCell.Value.RefreshSelectedState(isSelected: true);
					break;
				}
			}
		}
		moduleProgress.InitData();
		UpdateProgressValue(GetCurrentJourneyProgress());
		RefreshRewardState();
		UpdateCurNewTargetId();
		JourneyDataTarget journeyTargetTask = StoreManager.GetStore<JourneyStore>().GetJourneyTargetTask(curInfoTarget);
		if (journeyTargetTask != null && journeyTargetTask.serverJourneyTargetState == JourneyTargetState.CANREWARD)
		{
			RefreshTargetInfo(-1);
		}
		else
		{
			RefreshTargetInfo(curInfoTarget);
		}
	}

	private void TryHealJourneyListConsistency()
	{
		if (bind != null && !isClaimingReward && !(claimRevealEndTime - Time.time > 0f))
		{
			JourneyStore store = StoreManager.GetStore<JourneyStore>();
			if ((!isCurRecommad) ? (isCurRecommad != store.IsRecommad() || IsJourneyItemListChanged(curNormalJourneyTasks, store.GetJourneyByChapterId(curChapter)) || HasCellsDisplayStateChanged(normalJourneyTargetCells)) : (isCurRecommad != store.IsRecommad() || IsJourneyItemListChanged(necessaryJourneyTasks, store.GetNecessaryJourney()) || IsJourneyItemListChanged(unNecessaryJourneyTasks, store.GetUnNecessaryJourney()) || HasCellsDisplayStateChanged(necessaryJourneyTargetCells) || HasCellsDisplayStateChanged(unNecessaryJourneyTargetCells)))
			{
				RefreshOnJourneyTaskDataChange();
			}
		}
	}

	private void ReqCurPanelReward()
	{
		if (isClaimingReward || !HasAnyClaimableCell())
		{
			return;
		}
		rewardJourneyTaskIds.Clear();
		if (isCurRecommad)
		{
			foreach (JourneyItem necessaryJourneyTask in necessaryJourneyTasks)
			{
				if (TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().HasKey(necessaryJourneyTask.journeyId))
				{
					if (!rewardJourneyTaskIds.Contains(necessaryJourneyTask.journeyId))
					{
						rewardJourneyTaskIds.Add(necessaryJourneyTask.journeyId);
					}
					continue;
				}
				MJLog.LogError("试图发送id为{0} 不存在于的journey_task去领奖 理论上不对的 请检查一下", necessaryJourneyTask.journeyId, ELogModule.Journey);
				return;
			}
			foreach (JourneyItem unNecessaryJourneyTask in unNecessaryJourneyTasks)
			{
				if (TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().HasKey(unNecessaryJourneyTask.journeyId))
				{
					if (!rewardJourneyTaskIds.Contains(unNecessaryJourneyTask.journeyId))
					{
						rewardJourneyTaskIds.Add(unNecessaryJourneyTask.journeyId);
					}
					continue;
				}
				MJLog.LogError("试图发送id为{0} 不存在于的journey_task去领奖 理论上不对的 请检查一下", unNecessaryJourneyTask.journeyId, ELogModule.Journey);
				return;
			}
		}
		else
		{
			foreach (JourneyItem curNormalJourneyTask in curNormalJourneyTasks)
			{
				if (TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetInstance().HasKey(curNormalJourneyTask.journeyId))
				{
					if (!rewardJourneyTaskIds.Contains(curNormalJourneyTask.journeyId))
					{
						rewardJourneyTaskIds.Add(curNormalJourneyTask.journeyId);
					}
					continue;
				}
				MJLog.LogError("试图发送id为{0} 不存在于的journey_task去领奖 理论上不对的 请检查一下", curNormalJourneyTask.journeyId, ELogModule.Journey);
				return;
			}
		}
		if (rewardJourneyTaskIds.Count <= 0)
		{
			return;
		}
		rewardProgressFromValue = GetCurrentJourneyProgress();
		int playVxScoreAddTimes = GetPlayVxScoreAddTimes();
		int num = (isCurRecommad ? (CountRevealCells(necessaryJourneyTargetCells, necessaryJourneyTasks.Count) + CountRevealCells(unNecessaryJourneyTargetCells, unNecessaryJourneyTasks.Count)) : CountRevealCells(normalJourneyTargetCells, curNormalJourneyTasks.Count));
		claimRevealEndTime = Time.time + 0.06f * (float)playVxScoreAddTimes + 1.1f + 0.03f * (float)Mathf.Max(0, num - 1) + 0.7f;
		isClaimingReward = true;
		if (claimLockTimeoutDelayId != -1)
		{
			TimerMgr.instance.Stop(claimLockTimeoutDelayId);
			claimLockTimeoutDelayId = -1;
		}
		claimLockTimeoutDelayId = TimerMgr.instance.Once((float _) =>
		{
			claimLockTimeoutDelayId = -1;
			isClaimingReward = false;
		}, 0.06f * (float)playVxScoreAddTimes + 1.3f + 5f);
		StopClaimAnimDelayTimers();
		PlayParticleVxAnim();
		PlayCurrentRewardCellsClaimAnimation();
		rewardProgressAnimDelayId = TimerMgr.instance.Once((float _) =>
		{
			rewardProgressAnimDelayId = -1;
			float num2 = rewardProgressFromValue;
			foreach (int rewardJourneyTaskId in rewardJourneyTaskIds)
			{
				TDJourneyTask data = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(rewardJourneyTaskId);
				if (data.taskType == 1)
				{
					foreach (int item in data.param)
					{
						JourneyDataTarget journeyTargetTask = StoreManager.GetStore<JourneyStore>().GetJourneyTargetTask(item);
						if (journeyTargetTask != null && journeyTargetTask.serverJourneyTargetState == JourneyTargetState.CANREWARD)
						{
							TDJourneyTaskTarget data2 = TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetData(item);
							if (data2 != null)
							{
								num2 += (float)data2.completePoint;
							}
						}
					}
				}
				else
				{
					JourneyData joureyDataByJourneyId = StoreManager.GetStore<JourneyStore>().GetJoureyDataByJourneyId(rewardJourneyTaskId);
					if (joureyDataByJourneyId != null && joureyDataByJourneyId.state == JourneyTaskState.CANREWARD)
					{
						foreach (int item2 in data.param)
						{
							TDJourneyTaskTarget data3 = TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetData(item2);
							if (data3 != null)
							{
								num2 += (float)data3.completePoint;
							}
						}
					}
				}
			}
			if (num2 > rewardProgressFromValue)
			{
				PlayProgressAnim(num2);
			}
		}, 0.06f * (float)playVxScoreAddTimes + 0.6f);
		rewardTargetShowAnimDelayId = TimerMgr.instance.Once((float _) =>
		{
			rewardTargetShowAnimDelayId = -1;
			ReloadClaimedPanelWithPrediction();
			if (isCurRecommad)
			{
				PlayRecommendTargetShowAnimations();
			}
			else
			{
				PlayNormalTargetShowAnimations();
			}
		}, 0.06f * (float)playVxScoreAddTimes + 1.1f);
		if (rewardReqDelayId != -1)
		{
			TimerMgr.instance.Stop(rewardReqDelayId);
			rewardReqDelayId = -1;
		}
		rewardReqDelayId = TimerMgr.instance.Once((float _) =>
		{
			rewardReqDelayId = -1;
			StoreManager.GetStore<JourneyStore>().GetAllCurrentJourneyTaskReward(rewardJourneyTaskIds);
		}, 0.06f * (float)playVxScoreAddTimes + 1.3f);
	}

	private bool HasAnyClaimableCell()
	{
		if (isCurRecommad)
		{
			if (!HasClaimableCell(necessaryJourneyTargetCells, necessaryJourneyTasks))
			{
				return HasClaimableCell(unNecessaryJourneyTargetCells, unNecessaryJourneyTasks);
			}
			return true;
		}
		return HasClaimableCell(normalJourneyTargetCells, curNormalJourneyTasks);
	}

	private bool HasClaimableCell(Dictionary<int, CellStarJourneyTarget> cells, List<JourneyItem> items)
	{
		if (cells == null || items == null)
		{
			return false;
		}
		for (int i = 0; i < items.Count; i++)
		{
			if (cells.TryGetValue(i, out var value) && value != null && value.CanReward())
			{
				return true;
			}
		}
		return false;
	}

	private int CountRevealCells(Dictionary<int, CellStarJourneyTarget> cells, int itemCount)
	{
		if (cells == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < itemCount; i++)
		{
			if (cells.TryGetValue(i, out var value) && value != null)
			{
				num++;
			}
		}
		return num;
	}

	private void ReloadClaimedPanelWithPrediction()
	{
		JourneyStore store = StoreManager.GetStore<JourneyStore>();
		if (isCurRecommad)
		{
			store.PredictClaimRecommandJourneyItems(rewardJourneyTaskIds, out var necessaryItems, out var unNecessaryItems);
			if (necessaryItems != null && unNecessaryItems != null)
			{
				necessaryJourneyTasks = necessaryItems;
				unNecessaryJourneyTasks = unNecessaryItems;
				necessaryJourneyTargetCells.Clear();
				unNecessaryJourneyTargetCells.Clear();
				m_recommandNecessaryListJourneyInfo.Count = necessaryJourneyTasks.Count;
				m_recommandUnnecessaryListJourneyInfo.Count = unNecessaryJourneyTasks.Count;
				ApplyClaimedStateOptimisticForCells(necessaryJourneyTargetCells);
				ApplyClaimedStateOptimisticForCells(unNecessaryJourneyTargetCells);
			}
		}
		else
		{
			List<JourneyItem> list = store.PredictClaimJourneyItems(curChapter, rewardJourneyTaskIds);
			if (list != null)
			{
				curNormalJourneyTasks = list;
				normalJourneyTargetCells.Clear();
				m_llistJourneyInfo.Count = curNormalJourneyTasks.Count;
				ApplyClaimedStateOptimisticForCells(normalJourneyTargetCells);
			}
		}
	}

	private void ApplyClaimedStateOptimisticForCells(Dictionary<int, CellStarJourneyTarget> cells)
	{
		foreach (KeyValuePair<int, CellStarJourneyTarget> cell in cells)
		{
			CellStarJourneyTarget value = cell.Value;
			if (value != null && value.CanReward() && rewardJourneyTaskIds.Contains(value.GetJourneyId()))
			{
				value.ApplyClaimedStateOptimistic();
			}
		}
	}

	private void StopClaimAnimDelayTimers()
	{
		StopDropAnimDelayTimers();
		if (rewardProgressAnimDelayId != -1)
		{
			TimerMgr.instance.Stop(rewardProgressAnimDelayId);
			rewardProgressAnimDelayId = -1;
		}
		if (rewardTargetShowAnimDelayId != -1)
		{
			TimerMgr.instance.Stop(rewardTargetShowAnimDelayId);
			rewardTargetShowAnimDelayId = -1;
		}
	}

	private void UnlockClaimReward()
	{
		isClaimingReward = false;
		if (claimLockTimeoutDelayId != -1)
		{
			TimerMgr.instance.Stop(claimLockTimeoutDelayId);
			claimLockTimeoutDelayId = -1;
		}
	}

	private void StopClaimAnimations()
	{
		m_vxScoreadd.Value = false;
		if (m_animScoreAdd != null)
		{
			m_animScoreAdd.Stop();
		}
		StopNumberChangeAnim();
		KillProgressTween();
		StopCellsGainAnimation(necessaryJourneyTargetCells);
		StopCellsGainAnimation(unNecessaryJourneyTargetCells);
		StopCellsGainAnimation(normalJourneyTargetCells);
	}

	private void StopCellsGainAnimation(Dictionary<int, CellStarJourneyTarget> cells)
	{
		if (cells == null)
		{
			return;
		}
		foreach (KeyValuePair<int, CellStarJourneyTarget> cell in cells)
		{
			cell.Value?.StopGainAnimation();
		}
	}

	private void InitDefaultData()
	{
		List<int> tabIds = StoreManager.GetStore<JourneyStore>().GetTabIds();
		foreach (int item in tabIds)
		{
			if (!StoreManager.GetStore<JourneyStore>().IsJourneyTabUnlock(item))
			{
				continue;
			}
			if (StoreManager.GetStore<JourneyStore>().IsUnlockJourneyCompletedAll(item, out var _))
			{
				if (item != tabIds.get_Item(tabIds.Count - 1))
				{
					continue;
				}
			}
			curTab = item;
			List<int> allUnLockChapterByTabId = StoreManager.GetStore<JourneyStore>().GetAllUnLockChapterByTabId(item);
			if (allUnLockChapterByTabId.Count > 0)
			{
				curChapter = allUnLockChapterByTabId.get_Item(allUnLockChapterByTabId.Count - 1);
				break;
			}
		}
	}

	private void ShowSwitchBeginnerToNormalPage()
	{
		bool flag = StoreManager.GetStore<JourneyStore>().IsRecommad();
		if (isCurRecommad != flag && !flag)
		{
			m_objRecommad.Value = flag;
			m_objNormal.Value = !flag;
			List<int> allUnLockChapterByTabId = StoreManager.GetStore<JourneyStore>().GetAllUnLockChapterByTabId(curTab);
			if (allUnLockChapterByTabId.Count > 0)
			{
				curChapter = allUnLockChapterByTabId.get_Item(allUnLockChapterByTabId.Count - 1);
			}
		}
		isCurRecommad = flag;
	}

	private void UpdateCurNewTargetId()
	{
		if (curTarget <= 0 || !TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().HasKey(curTarget))
		{
			return;
		}
		JourneyDataTarget journeyTargetTask = StoreManager.GetStore<JourneyStore>().GetJourneyTargetTask(curTarget);
		if (journeyTargetTask == null || journeyTargetTask.serverJourneyTargetState != JourneyTargetState.COMPLETE)
		{
			return;
		}
		int journeyIdByTargetId = StoreManager.GetStore<JourneyStore>().GetJourneyIdByTargetId(curTarget);
		JourneyData joureyDataByJourneyId = StoreManager.GetStore<JourneyStore>().GetJoureyDataByJourneyId(journeyIdByTargetId);
		if (joureyDataByJourneyId.type == JourneyTaskType.Linear)
		{
			curTarget = joureyDataByJourneyId.GetCurTargetId();
			if (isCurRecommad)
			{
				m_curSelectTabRecommendTabGroup.Value = curTarget;
			}
			else
			{
				m_curSelectedJourneyTask.Value = curTarget;
			}
			RefreshAllNormalTarget();
			AddOpenAnimDelay(isDelay: false, playAnim: false);
		}
	}

	private void FocusSelectedNormal()
	{
		List<JourneyItem> journeyByChapterId = StoreManager.GetStore<JourneyStore>().GetJourneyByChapterId(curChapter);
		int journeyIdByTargetId = StoreManager.GetStore<JourneyStore>().GetJourneyIdByTargetId(curTarget);
		if (journeyByChapterId == null || journeyByChapterId.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < journeyByChapterId.Count; i++)
		{
			if (journeyByChapterId.get_Item(i).taskType == JourneyTaskType.Linear)
			{
				if (journeyByChapterId.get_Item(i).journeyId == journeyIdByTargetId)
				{
					break;
				}
			}
			else if (journeyByChapterId.get_Item(i).taskType == JourneyTaskType.Parallel && journeyByChapterId.get_Item(i).type == JourneyItemType.Target && journeyByChapterId.get_Item(i).targetId == curTarget)
			{
				break;
			}
		}
	}

	private void FocusSelectedBeginner()
	{
		necessaryJourneyTasks = StoreManager.GetStore<JourneyStore>().GetNecessaryJourney();
		unNecessaryJourneyTasks = StoreManager.GetStore<JourneyStore>().GetUnNecessaryJourney();
		int journeyIdByTargetId = StoreManager.GetStore<JourneyStore>().GetJourneyIdByTargetId(curTarget);
		bool flag = false;
		if (necessaryJourneyTasks != null && necessaryJourneyTasks.Count > 0)
		{
			for (int i = 0; i < necessaryJourneyTasks.Count; i++)
			{
				if (necessaryJourneyTasks.get_Item(i).taskType == JourneyTaskType.Linear)
				{
					if (necessaryJourneyTasks.get_Item(i).journeyId == journeyIdByTargetId)
					{
						flag = true;
						break;
					}
				}
				else if (necessaryJourneyTasks.get_Item(i).taskType == JourneyTaskType.Parallel && necessaryJourneyTasks.get_Item(i).type == JourneyItemType.Target && necessaryJourneyTasks.get_Item(i).targetId == curTarget)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag || unNecessaryJourneyTasks == null || unNecessaryJourneyTasks.Count <= 0)
		{
			return;
		}
		for (int j = 0; j < unNecessaryJourneyTasks.Count; j++)
		{
			if (unNecessaryJourneyTasks.get_Item(j).taskType == JourneyTaskType.Linear)
			{
				if (unNecessaryJourneyTasks.get_Item(j).journeyId == journeyIdByTargetId)
				{
					break;
				}
			}
			else if (unNecessaryJourneyTasks.get_Item(j).taskType == JourneyTaskType.Parallel && unNecessaryJourneyTasks.get_Item(j).type == JourneyItemType.Target && unNecessaryJourneyTasks.get_Item(j).targetId == curTarget)
			{
				break;
			}
		}
	}

	private void ClosePage()
	{
		PlayClosePageAnimation(() =>
		{
			UIManager.Close(name);
		});
	}

	private void AddOpenAnimDelay(bool isDelay, bool playAnim = true)
	{
		if (openAnimDelayId != -1)
		{
			TimerMgr.instance.Stop(openAnimDelayId);
		}
		if (isDelay)
		{
			openAnimDelayId = TimerMgr.instance.Once((float d) =>
			{
				if (isCurRecommad)
				{
					FocusSelectedBeginner();
					m_curSelectTabRecommendTabGroup.Value = curOptionId;
					if (playAnim)
					{
						ScrollToSelectedRecommendTarget(curOptionId);
					}
					else
					{
						SetRecommandPageAlpha(1f);
					}
				}
				else
				{
					FocusSelectedNormal();
					tabIsActiveByLogic = true;
					m_curSelectedModuleMenuGroup.Value = curTab;
					tabIsActiveByLogic = false;
					m_curSelectedJourneyTask.Value = curOptionId;
					if (playAnim)
					{
						ScrollToSelectedNormalTarget(curOptionId);
					}
					else
					{
						SetNormalPageAlpha(1f);
					}
				}
				curOptionId = -1;
			}, 0.6f);
		}
		else if (isCurRecommad)
		{
			FocusSelectedBeginner();
			m_curSelectTabRecommendTabGroup.Value = curTarget;
			if (playAnim)
			{
				PlayRecommendTargetShowAnimations();
			}
			else
			{
				SetRecommandPageAlpha(1f);
			}
		}
		else
		{
			FocusSelectedNormal();
			if (m_curSelectedModuleMenuGroup.Value == curTab)
			{
				RefreshTopBar(curTab);
				isFocus = false;
				RefreshAllNormalTarget(playAnim);
			}
			else
			{
				tabIsActiveByLogic = true;
				m_curSelectedModuleMenuGroup.Value = curTab;
				tabIsActiveByLogic = false;
			}
			m_curSelectedJourneyTask.Value = curTarget;
			SetNormalPageAlpha(1f);
		}
	}

	private void RemoveOpenAnimDelay()
	{
		if (openAnimDelayId != -1)
		{
			TimerMgr.instance.Stop(openAnimDelayId);
			openAnimDelayId = -1;
		}
		if (recommendScrollDelayId != -1)
		{
			TimerMgr.instance.Stop(recommendScrollDelayId);
			recommendScrollDelayId = -1;
		}
		if (normalScrollDelayId != -1)
		{
			TimerMgr.instance.Stop(normalScrollDelayId);
			normalScrollDelayId = -1;
		}
		ClearRecommendCellShowAnimDelays();
		ClearNormalCellShowAnimDelays();
		SetRecommandPageAlpha(1f);
		SetNormalPageAlpha(1f);
	}

	private void ScrollToSelectedRecommendTarget(int curTargetId, int retryCount = 0)
	{
		if (!isCurRecommad || m_recommandScrollView == null || curTargetId <= 0)
		{
			PlayRecommendTargetShowAnimations();
			return;
		}
		if (TryGetRecommendTargetCell(curTargetId, out var cell))
		{
			RectTransform rect = cell.GetRect();
			if (rect != null)
			{
				ScrollRecommendTargetToTop(rect);
			}
			PlayRecommendTargetShowAnimations();
			return;
		}
		if (retryCount >= 5)
		{
			PlayRecommendTargetShowAnimations();
			return;
		}
		if (recommendScrollDelayId != -1)
		{
			TimerMgr.instance.Stop(recommendScrollDelayId);
		}
		int targetId = curTargetId;
		recommendScrollDelayId = TimerMgr.instance.Once((float d) =>
		{
			recommendScrollDelayId = -1;
			if (!isCurRecommad || targetId != curTargetId)
			{
				PlayRecommendTargetShowAnimations();
			}
			else
			{
				ScrollToSelectedRecommendTarget(retryCount + 1);
			}
		}, 0.03f);
	}

	private void ScrollToSelectedNormalTarget(int curTargetId, int retryCount = 0)
	{
		if (isCurRecommad || m_ltableviewJourneyInfoScrollView == null || curTargetId <= 0)
		{
			PlayNormalTargetShowAnimations();
			return;
		}
		if (TryGetNormalTargetCell(curTargetId, out var cell))
		{
			RectTransform rect = cell.GetRect();
			if (rect != null)
			{
				ScrollNormalTargetToTop(rect);
			}
			PlayNormalTargetShowAnimations();
			return;
		}
		if (retryCount >= 5)
		{
			PlayNormalTargetShowAnimations();
			return;
		}
		if (normalScrollDelayId != -1)
		{
			TimerMgr.instance.Stop(normalScrollDelayId);
		}
		int targetId = curTargetId;
		normalScrollDelayId = TimerMgr.instance.Once((float d) =>
		{
			normalScrollDelayId = -1;
			if (isCurRecommad || targetId != curTargetId)
			{
				PlayNormalTargetShowAnimations();
			}
			else
			{
				ScrollToSelectedNormalTarget(retryCount + 1);
			}
		}, 0.03f);
	}

	private bool TryGetNormalTargetCell(int targetId, out CellStarJourneyTarget cell)
	{
		cell = null;
		int journeyIdByTargetId = StoreManager.GetStore<JourneyStore>().GetJourneyIdByTargetId(targetId);
		if (curNormalJourneyTasks == null || normalJourneyTargetCells == null)
		{
			return false;
		}
		for (int i = 0; i < curNormalJourneyTasks.Count; i++)
		{
			if (IsMatchRecommendTarget(curNormalJourneyTasks.get_Item(i), targetId, journeyIdByTargetId) && normalJourneyTargetCells.TryGetValue(i, out cell) && cell != null)
			{
				return true;
			}
		}
		cell = null;
		return false;
	}

	private bool TryGetRecommendTargetCell(int targetId, out CellStarJourneyTarget cell)
	{
		cell = null;
		int journeyIdByTargetId = StoreManager.GetStore<JourneyStore>().GetJourneyIdByTargetId(targetId);
		if (TryGetRecommendTargetCell(necessaryJourneyTasks, necessaryJourneyTargetCells, targetId, journeyIdByTargetId, out cell))
		{
			return true;
		}
		if (TryGetRecommendTargetCell(unNecessaryJourneyTasks, unNecessaryJourneyTargetCells, targetId, journeyIdByTargetId, out cell))
		{
			return true;
		}
		return false;
	}

	private bool TryGetRecommendTargetCell(List<JourneyItem> journeyItems, Dictionary<int, CellStarJourneyTarget> targetCells, int targetId, int journeyId, out CellStarJourneyTarget cell)
	{
		cell = null;
		if (journeyItems == null || targetCells == null)
		{
			return false;
		}
		for (int i = 0; i < journeyItems.Count; i++)
		{
			if (IsMatchRecommendTarget(journeyItems.get_Item(i), targetId, journeyId) && targetCells.TryGetValue(i, out cell) && cell != null)
			{
				return true;
			}
		}
		cell = null;
		return false;
	}

	private void ScrollRecommendTargetToTop(RectTransform child)
	{
		if (!(m_recommandScrollView == null) && !(child == null))
		{
			RectTransform rectTransform = ((m_recommandScrollView.viewport != null) ? m_recommandScrollView.viewport : m_recommandScrollView.GetComponent<RectTransform>());
			Vector3 vector = rectTransform.InverseTransformPoint(child.position);
			float num = child.rect.yMax + vector.y;
			float yMax = rectTransform.rect.yMax;
			float y = num - yMax;
			m_recommandScrollView.content.localPosition -= new Vector3(0f, y, 0f);
			m_recommandScrollView.StopMovement();
		}
	}

	private static bool IsCellVisibleInScrollView(LScrollView scrollView, RectTransform cellRect)
	{
		if (scrollView == null || cellRect == null)
		{
			return true;
		}
		RectTransform rectTransform = ((scrollView.viewport != null) ? scrollView.viewport : scrollView.GetComponent<RectTransform>());
		Vector3 vector = rectTransform.InverseTransformPoint(cellRect.position);
		float num = vector.y + cellRect.rect.yMax;
		float num2 = vector.y + cellRect.rect.yMin;
		if (num >= rectTransform.rect.yMin)
		{
			return num2 <= rectTransform.rect.yMax;
		}
		return false;
	}

	private static void ForceRebuildScrollLayout(LScrollView scrollView)
	{
		if (!(scrollView == null) && !(scrollView.content == null))
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(scrollView.content);
		}
	}

	private void PlayRecommendTargetShowAnimations()
	{
		SetRecommandPageAlpha(1f);
		ClearRecommendCellShowAnimDelays();
		int animIndex = 0;
		if (HadEnterPage())
		{
			AudioManager.Play("Play_SFX_System_UI_StarJourney_General_Reveal_L1");
		}
		ForceRebuildScrollLayout(m_recommandScrollView);
		QueueRecommendTargetShowAnimations(necessaryJourneyTargetCells, necessaryJourneyTasks.Count, ref animIndex);
		QueueRecommendTargetShowAnimations(unNecessaryJourneyTargetCells, unNecessaryJourneyTasks.Count, ref animIndex);
		ScheduleRecommendRevealEndSweep();
	}

	private void QueueRecommendTargetShowAnimations(Dictionary<int, CellStarJourneyTarget> cells, int count, ref int animIndex)
	{
		for (int i = 0; i < count; i++)
		{
			if (!cells.TryGetValue(i, out var value) || value == null)
			{
				continue;
			}
			if (!IsCellVisibleInScrollView(m_recommandScrollView, value.GetRect()))
			{
				value.SetShowAlpha(1f);
				value.EnsureShowEndPose();
				continue;
			}
			float num = 0.03f * (float)animIndex;
			if (num <= 0f)
			{
				value.PlayShowAnimation();
			}
			else
			{
				CellStarJourneyTarget targetCell = value;
				int timerId = -1;
				timerId = TimerMgr.instance.Once((float _) =>
				{
					recommendCellShowAnimDelayIds.Remove(timerId);
					targetCell?.PlayShowAnimation();
				}, num);
				recommendCellShowAnimDelayIds.Add(timerId);
			}
			animIndex++;
		}
	}

	private void ClearRecommendCellShowAnimDelays()
	{
		for (int i = 0; i < recommendCellShowAnimDelayIds.Count; i++)
		{
			TimerMgr.instance.Stop(recommendCellShowAnimDelayIds.get_Item(i));
		}
		recommendCellShowAnimDelayIds.Clear();
	}

	private void ScheduleRecommendRevealEndSweep()
	{
		if (recommendRevealSweepDelayId != -1)
		{
			TimerMgr.instance.Stop(recommendRevealSweepDelayId);
			recommendRevealSweepDelayId = -1;
		}
		int num = necessaryJourneyTasks.Count + unNecessaryJourneyTasks.Count;
		float interval = 0.03f * (float)Mathf.Max(0, num - 1) + 0.6f;
		recommendRevealSweepDelayId = TimerMgr.instance.Once((float _) =>
		{
			recommendRevealSweepDelayId = -1;
			if (isCurRecommad)
			{
				RecoverCellsShowEndPose(necessaryJourneyTargetCells, necessaryJourneyTasks.Count);
				RecoverCellsShowEndPose(unNecessaryJourneyTargetCells, unNecessaryJourneyTasks.Count);
			}
		}, interval);
	}

	private void SetRecommandPageAlpha(float alpha)
	{
		m_alphaRecommandPage.Value = alpha;
	}

	private void PlayNormalTargetShowAnimations()
	{
		SetNormalPageAlpha(1f);
		ClearNormalCellShowAnimDelays();
		int num = 0;
		if (HadEnterPage())
		{
			AudioManager.Play("Play_SFX_System_UI_StarJourney_General_Reveal_L1");
		}
		SetNormalTargetCellsAlpha(0f);
		ForceRebuildScrollLayout(m_ltableviewJourneyInfoScrollView);
		for (int i = 0; i < curNormalJourneyTasks.Count; i++)
		{
			if (!normalJourneyTargetCells.TryGetValue(i, out var value) || value == null)
			{
				continue;
			}
			if (!IsCellVisibleInScrollView(m_ltableviewJourneyInfoScrollView, value.GetRect()))
			{
				value.SetShowAlpha(1f);
				value.EnsureShowEndPose();
				continue;
			}
			float num2 = 0.03f * (float)num;
			if (num2 <= 0f)
			{
				value.PlayShowAnimation();
			}
			else
			{
				CellStarJourneyTarget targetCell = value;
				int timerId = -1;
				timerId = TimerMgr.instance.Once((float _) =>
				{
					normalCellShowAnimDelayIds.Remove(timerId);
					targetCell?.PlayShowAnimation();
				}, num2);
				normalCellShowAnimDelayIds.Add(timerId);
			}
			num++;
		}
		ScheduleNormalRevealEndSweep();
	}

	private void PlayInfoPageChangeAnimation()
	{
		if (!(m_animInfoPage == null) && m_animInfoPage.enabled && !(m_animInfoPage.get_Item("anim_pagestarjourney_infopage_in") == null))
		{
			m_animInfoPage.Stop();
			m_animInfoPage.Play("anim_pagestarjourney_infopage_in");
		}
	}

	private void InitFirstEnterAnimPic()
	{
		AudioManager.Play("Play_SFX_System_UI_Event_Journey_Open_02");
		List<RewardData> rewardDataList = RewardUtil.GetRewardDataList(TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(StoreManager.GetStore<JourneyStore>().GetBigRewardItemId()).giftBagReward);
		if (rewardDataList.Count >= 3)
		{
			for (int i = 0; i < 3; i++)
			{
				TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(rewardDataList.get_Item(i).itemId);
				LImageBinderWrap<string> lImageBinderWrap = m_imgSoulEssenceList.get_Item(i);
				lImageBinderWrap.Value = data.icon[4];
			}
		}
	}

	private bool HadEnterPage()
	{
		return PlayerPrefsUtility.GetBool($"{AzurWorld.playerMgr.myPlayerId}_firstEnterJourneyPage");
	}

	private void PlayEnterPageAnimation()
	{
		StopEnterPageAnimationRecovery();
		enterPageAnimationName = null;
		if (m_animMainPage == null || !m_animMainPage.enabled)
		{
			return;
		}
		string animation = "anim_pagestarjourney_in";
		string key = $"{AzurWorld.playerMgr.myPlayerId}_firstEnterJourneyPage";
		if (!PlayerPrefsUtility.GetBool(key))
		{
			InitFirstEnterAnimPic();
			animation = (AppConfigManager.IsMobilePlatformForUI ? "anim_pagestarjourney_rewardshow_mobile_in" : "anim_pagestarjourney_rewardshow_in");
			PlayerPrefsUtility.SetBool(key, state: true);
			TimerMgr.instance.Once((float _) =>
			{
				if (isCurRecommad)
				{
					PlayRecommendTargetShowAnimations();
				}
				else
				{
					PlayNormalTargetShowAnimations();
				}
			}, 1.6f);
			LockPageInteractionDuringFirstEnter();
		}
		AnimationState animationState = m_animMainPage.get_Item(animation);
		if (!(animationState == null))
		{
			m_animMainPage.Stop();
			m_animMainPage.Play(animation);
			enterPageAnimationName = animation;
			enterPageAnimationRecoveryDelayId = TimerMgr.instance.Once((float _) =>
			{
				enterPageAnimationRecoveryDelayId = -1;
				CheckEnterPageAnimationRecovery();
			}, animationState.length);
		}
	}

	private void CheckEnterPageAnimationRecovery()
	{
		if (enterPageAnimationRecoveryDelayId != -1 || string.IsNullOrEmpty(enterPageAnimationName) || m_animMainPage == null || !m_animMainPage.gameObject.activeInHierarchy)
		{
			return;
		}
		if (m_animMainPage.IsPlaying(enterPageAnimationName))
		{
			enterPageAnimationRecoveryDelayId = TimerMgr.instance.Once((float _) =>
			{
				enterPageAnimationRecoveryDelayId = -1;
				CheckEnterPageAnimationRecovery();
			}, 0.1f);
		}
		else
		{
			RestoreEnterPageAnimationEndPose();
		}
	}

	private void RestoreEnterPageAnimationEndPose()
	{
		if (!(m_animMainPage == null) && !string.IsNullOrEmpty(enterPageAnimationName))
		{
			AnimationState animationState = m_animMainPage.get_Item(enterPageAnimationName);
			if (!(animationState == null))
			{
				m_animMainPage.Play(enterPageAnimationName);
				animationState.time = animationState.length;
				m_animMainPage.Sample();
				m_animMainPage.Stop();
			}
		}
	}

	private void StopEnterPageAnimationRecovery()
	{
		if (enterPageAnimationRecoveryDelayId != -1)
		{
			TimerMgr.instance.Stop(enterPageAnimationRecoveryDelayId);
			enterPageAnimationRecoveryDelayId = -1;
		}
	}

	private void LockPageInteractionDuringFirstEnter()
	{
		if (mainPageInteractGroup == null)
		{
			mainPageInteractGroup = m_animMainPage.GetComponent<CanvasGroup>();
		}
		if (mainPageInteractGroup == null)
		{
			return;
		}
		mainPageInteractGroup.interactable = false;
		if (firstEnterInteractUnlockDelayId != -1)
		{
			TimerMgr.instance.Stop(firstEnterInteractUnlockDelayId);
		}
		int num = (isCurRecommad ? (necessaryJourneyTasks.Count + unNecessaryJourneyTasks.Count) : curNormalJourneyTasks.Count);
		float interval = Mathf.Max(2.2f, 1.6f + 0.03f * (float)Mathf.Max(0, num - 1) + 0.6f);
		firstEnterInteractUnlockDelayId = TimerMgr.instance.Once((float _) =>
		{
			firstEnterInteractUnlockDelayId = -1;
			if (mainPageInteractGroup != null)
			{
				mainPageInteractGroup.interactable = true;
			}
		}, interval);
	}

	private void UnlockFirstEnterPageInteraction()
	{
		if (firstEnterInteractUnlockDelayId != -1)
		{
			TimerMgr.instance.Stop(firstEnterInteractUnlockDelayId);
			firstEnterInteractUnlockDelayId = -1;
		}
		if (mainPageInteractGroup != null)
		{
			mainPageInteractGroup.interactable = true;
		}
	}

	private void PlayClosePageAnimation(Action callback = null)
	{
		StopEnterPageAnimationRecovery();
		enterPageAnimationName = null;
		if (!(m_animMainPage == null) && m_animMainPage.enabled && !(m_animMainPage.get_Item("anim_pagestarjourney_out") == null))
		{
			m_animMainPage.Stop();
			m_animMainPage.Play("anim_pagestarjourney_out");
			TimerMgr.instance.Once((float _) =>
			{
				callback?.Invoke();
			}, 0.05f);
		}
	}

	private void KillProgressTween()
	{
		if (progressTween != null && progressTween.IsActive())
		{
			progressTween.Kill();
			progressTween = null;
		}
	}

	private int GetCurrentJourneyProgress()
	{
		return StoreManager.GetStore<JourneyStore>().GetCurPointReward();
	}

	private void UpdateProgressValue(float value)
	{
		if (moduleProgress != null)
		{
			moduleProgress.SetProgressValue(value);
		}
	}

	private int GetPlayVxScoreAddTimes()
	{
		int num = 0;
		int num2 = _showDropAnimNum;
		if (TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetData(curTab).isRequired == 1)
		{
			num2 = _showRequiredDropAnimNum;
		}
		for (int i = 0; i < curNormalJourneyTasks.Count; i++)
		{
			if (normalJourneyTargetCells.TryGetValue(i, out var value) && value != null && value.CanReward() && num < num2)
			{
				num++;
			}
		}
		return num;
	}

	private void PlayVxScoreAdd()
	{
		int playAddTimes = GetPlayVxScoreAddTimes();
		if (playAddTimes <= 0)
		{
			return;
		}
		int index = 0;
		TimerMgr.instance.Repeat((float _) =>
		{
			m_vxScoreadd.Value = false;
			m_vxScoreadd.Value = true;
			m_animScoreAdd.Stop();
			m_animScoreAdd.Play();
			index++;
			if (index == playAddTimes)
			{
				TimerMgr.instance.Once(OnPlayVxScoreComplete, 0.5f);
			}
		}, 0.06f, playAddTimes);
	}

	private void OnPlayVxScoreComplete(float d)
	{
		m_vxScoreadd.Value = false;
	}

	private void PlayProgressTween(float fromValue, float toValue)
	{
		KillProgressTween();
		fromValue = Mathf.Max(0f, fromValue);
		toValue = Mathf.Max(0f, toValue);
		if (Mathf.Abs(toValue - fromValue) <= 0f)
		{
			StopNumberChangeAnim();
			UpdateProgressValue(toValue);
			return;
		}
		float num = 0.5f;
		if (num <= 0f)
		{
			StopNumberChangeAnim();
			UpdateProgressValue(toValue);
			return;
		}
		float currentValue = fromValue;
		UpdateProgressValue(fromValue);
		PlayNumberChangeLoop();
		progressTween = DOTween.To(() => currentValue, (float x) =>
		{
			currentValue = x;
			UpdateProgressValue(x);
		}, toValue, num).SetEase(Ease.Linear).OnComplete(() =>
		{
			StopNumberChangeAnim();
			progressTween = null;
			UpdateProgressValue(toValue);
		});
	}

	private void StopNumberChangeAnim()
	{
		if (m_animTxtCurrent != null)
		{
			m_animTxtCurrent.Stop();
		}
	}

	private void PlayNumberChangeLoop()
	{
		if (!(m_animTxtCurrent == null) && m_animTxtCurrent.enabled)
		{
			AnimationClip clip = m_animTxtCurrent.GetClip("anim_pagejourney_reward_point_txt");
			if (clip == null && m_animTxtCurrent.clip != null && m_animTxtCurrent.clip.name == "anim_pagejourney_reward_point_txt")
			{
				clip = m_animTxtCurrent.clip;
				m_animTxtCurrent.AddClip(clip, "anim_pagejourney_reward_point_txt");
			}
			if (!(clip == null))
			{
				m_animTxtCurrent.Stop();
				m_animTxtCurrent.Play("anim_pagejourney_reward_point_txt");
			}
		}
	}

	private void ClearNormalCellShowAnimDelays()
	{
		for (int i = 0; i < normalCellShowAnimDelayIds.Count; i++)
		{
			TimerMgr.instance.Stop(normalCellShowAnimDelayIds.get_Item(i));
		}
		normalCellShowAnimDelayIds.Clear();
	}

	private void ScheduleNormalRevealEndSweep()
	{
		if (normalRevealSweepDelayId != -1)
		{
			TimerMgr.instance.Stop(normalRevealSweepDelayId);
			normalRevealSweepDelayId = -1;
		}
		int count = curNormalJourneyTasks.Count;
		float interval = 0.03f * (float)Mathf.Max(0, count - 1) + 0.6f;
		normalRevealSweepDelayId = TimerMgr.instance.Once((float _) =>
		{
			normalRevealSweepDelayId = -1;
			if (!isCurRecommad)
			{
				RecoverCellsShowEndPose(normalJourneyTargetCells, curNormalJourneyTasks.Count);
			}
		}, interval);
	}

	private void SetNormalPageAlpha(float alpha)
	{
		m_alphaNormalPage.Value = alpha;
	}

	private void PlayCurrentRewardCellsClaimAnimation()
	{
		AudioManager.Play("Play_SFX_System_UI_StarJourney_Reward_Click_L1");
		if (isCurRecommad)
		{
			PlayRewardCellsClaimAnimation(necessaryJourneyTargetCells, necessaryJourneyTasks);
			PlayRewardCellsClaimAnimation(unNecessaryJourneyTargetCells, unNecessaryJourneyTasks);
		}
		else
		{
			PlayRewardCellsClaimAnimation(normalJourneyTargetCells, curNormalJourneyTasks);
		}
	}

	private void PlayRewardCellsClaimAnimation(Dictionary<int, CellStarJourneyTarget> cells, List<JourneyItem> items)
	{
		if (cells == null || items == null)
		{
			return;
		}
		for (int i = 0; i < items.Count; i++)
		{
			if (cells.TryGetValue(i, out var value) && value != null && value.CanReward())
			{
				value.CloseClaimAnim();
				value.RefreshVXState();
				value.PlayGainAnimation();
			}
		}
	}

	private void PlayProgressAnim(float newProgress)
	{
		PlayVxScoreAdd();
		PlayProgressTween(rewardProgressFromValue, newProgress);
		UpdateProgressValue(newProgress);
		RefreshAllCellJourneyBg();
	}

	private void PlayParticleVxAnim()
	{
		StopDropAnimDelayTimers();
		if (isCurRecommad)
		{
			PlayRewardCellsDropAnimation(necessaryJourneyTargetCells, necessaryJourneyTasks);
			PlayRewardCellsDropAnimation(unNecessaryJourneyTargetCells, unNecessaryJourneyTasks);
		}
		else
		{
			PlayRewardCellsDropAnimation(normalJourneyTargetCells, curNormalJourneyTasks);
		}
	}

	private void StopDropAnimDelayTimers()
	{
		for (int i = 0; i < dropAnimDelayIds.Count; i++)
		{
			TimerMgr.instance.Stop(dropAnimDelayIds.get_Item(i));
		}
		dropAnimDelayIds.Clear();
	}

	private void PlayRewardCellsDropAnimation(Dictionary<int, CellStarJourneyTarget> cells, List<JourneyItem> items)
	{
		if (cells == null || items == null)
		{
			return;
		}
		int num = _showDropAnimNum;
		if (TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetData(curTab).isRequired == 1)
		{
			num = _showRequiredDropAnimNum;
		}
		List<CellStarJourneyTarget> list = new List<CellStarJourneyTarget>(num);
		for (int i = 0; i < items.Count; i++)
		{
			if (cells.TryGetValue(i, out var value) && value != null && value.CanReward() && list.Count < num)
			{
				list.Add(value);
			}
		}
		if (list.Count > 0)
		{
			DropAnimationBatch dropAnimationBatch = new DropAnimationBatch(this, list);
			dropAnimationBatch.timerId = TimerMgr.instance.Repeat(dropAnimationBatch.PlayNext, _dropAnimInterTime, list.Count);
			dropAnimDelayIds.Add(dropAnimationBatch.timerId);
		}
	}

	private Vector3 GetDropAnimFinalPos()
	{
		return moduleProgress.GetFinalPos();
	}

	private void ScrollNormalTargetToTop(RectTransform child)
	{
		if (!(m_ltableviewJourneyInfoScrollView == null) && !(child == null))
		{
			RectTransform rectTransform = ((m_ltableviewJourneyInfoScrollView.viewport != null) ? m_ltableviewJourneyInfoScrollView.viewport : m_ltableviewJourneyInfoScrollView.GetComponent<RectTransform>());
			Vector3 vector = rectTransform.InverseTransformPoint(child.position);
			float num = child.rect.yMax + vector.y;
			float yMax = rectTransform.rect.yMax;
			float num2 = num - yMax;
			m_ltableviewJourneyInfoScrollView.content.localPosition -= new Vector3(0f, num2 + 40f, 0f);
			m_ltableviewJourneyInfoScrollView.StopMovement();
		}
	}

	private bool IsMatchRecommendTarget(JourneyItem journeyItem, int targetId, int journeyId)
	{
		if (journeyItem.taskType == JourneyTaskType.Linear)
		{
			return journeyItem.journeyId == journeyId;
		}
		if (journeyItem.taskType == JourneyTaskType.Parallel && journeyItem.type == JourneyItemType.Target)
		{
			return journeyItem.targetId == targetId;
		}
		return false;
	}

	private void RefreshAllCellJourneyBg()
	{
		if (isCurRecommad)
		{
			foreach (KeyValuePair<int, CellStarJourneyTarget> necessaryJourneyTargetCell in necessaryJourneyTargetCells)
			{
				necessaryJourneyTargetCell.Value.RefreshQiboBg();
			}
			{
				foreach (KeyValuePair<int, CellStarJourneyTarget> unNecessaryJourneyTargetCell in unNecessaryJourneyTargetCells)
				{
					unNecessaryJourneyTargetCell.Value.RefreshQiboBg();
				}
				return;
			}
		}
		foreach (KeyValuePair<int, CellStarJourneyTarget> normalJourneyTargetCell in normalJourneyTargetCells)
		{
			normalJourneyTargetCell.Value.RefreshQiboBg();
		}
	}

	private void OnCurChapterIndexChange(int oldValue)
	{
		RefreshChangeChapterGamePadIcon();
	}

	private void RefreshChangeChapterGamePadIcon()
	{
		int num = curChapterIndex + 1;
		m_rightGamePadIconRoot.ActiveTrans(num >= 0 && num < curChapters.Count);
		int num2 = curChapterIndex - 1;
		m_leftGamePadIconRoot.ActiveTrans(num2 >= 0 && num2 < curChapters.Count);
	}
}
