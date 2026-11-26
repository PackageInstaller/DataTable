using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using DG.Tweening;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Azur.Gameplay.UI;

public class CellStarJourneyTarget : UIModule
{
	public enum ELengthStyle
	{
		Long,
		LongSub,
		Normal,
		NormalSub
	}

	private class VisibleConfig
	{
		private bool _isRewarding;

		private bool _isCompleted;

		public int subCellCount;

		public bool IsParallelMain { get; set; }

		public bool IsParallelSub { get; set; }

		public bool IsLinearSub { get; set; }

		public bool IsRewarding
		{
			get
			{
				return _isRewarding;
			}
			set
			{
				_isRewarding = value;
			}
		}

		public bool IsCompleted
		{
			get
			{
				return _isCompleted;
			}
			set
			{
				_isCompleted = value;
			}
		}

		public bool IsExecuting { get; set; }

		public bool IsTracing { get; set; }

		public bool IsRecommend { get; set; }

		public bool IsNecessary { get; set; }

		public bool IsSelected { get; set; }

		public bool IsBeginner { get; set; }

		public ELengthStyle LengthSytle
		{
			get
			{
				if (IsBeginner)
				{
					if (!IsParallelSub)
					{
						return ELengthStyle.Long;
					}
					return ELengthStyle.LongSub;
				}
				if (!IsParallelSub)
				{
					return ELengthStyle.Normal;
				}
				return ELengthStyle.NormalSub;
			}
		}

		public bool ShowLinearProgress { get; set; }

		public bool ShowParallelBlock { get; set; }

		public bool ShowRewardButton { get; set; }

		public VisibleConfig()
		{
			IsParallelMain = false;
			IsParallelSub = false;
			IsLinearSub = false;
			IsRewarding = false;
			IsCompleted = false;
			IsExecuting = false;
			IsTracing = false;
			IsRecommend = false;
			IsNecessary = false;
			IsSelected = false;
			IsBeginner = false;
			ShowLinearProgress = false;
			ShowParallelBlock = false;
			ShowRewardButton = false;
			subCellCount = 0;
		}

		public VisibleConfig(bool isParallelMain, bool isParallelSub, bool isLinearSub, bool isRewarding, bool isCompleted, bool isExecuting, bool isTracing, bool showLinearProgress, bool showParallelBlock, bool showRewardButton)
		{
			IsParallelMain = isParallelMain;
			IsParallelSub = isParallelSub;
			IsLinearSub = isLinearSub;
			IsRewarding = isRewarding;
			IsCompleted = isCompleted;
			IsExecuting = isExecuting;
			IsTracing = isTracing;
			ShowLinearProgress = showLinearProgress;
			ShowParallelBlock = showParallelBlock;
			ShowRewardButton = showRewardButton;
		}
	}

	protected const string LIST_REWARD = "list_reward";

	protected const string LIST_LINEAR_PROGRESS = "list_linearProgress";

	protected const string TXT_TASK_TITLE = "txt_taskTitle";

	protected const string TXT_TASK_DESC = "txt_taskDesc";

	protected const string OBJ_LINEAR_PROGRESS = "obj_linearProgress";

	protected const string TAB_TARGET = "tab_target";

	protected const string BLOCK_PARRALE_BLOCK = "block_parraleBlock";

	protected const string OBJ_REWARD = "obj_reward";

	protected const string BTN_REWARD = "btn_reward";

	protected const string TXT_ACCUMULATE = "txt_accumulate";

	protected const string INTERACTABLE = "interactable";

	protected const string COLOR_IMG_BG_LEFT_LINE = "color_imgBgLeftLine";

	protected const string COLOR_IMG_BG_RIGHT_LINE = "color_imgBgRightLine";

	protected const string OBJ_IMG_TITLE_NORMAL = "obj_imgTitleNormal";

	protected const string OBJ_IMG_TITLE_TRACE = "obj_imgTitleTrace";

	protected const string OBJ_IMG_TITLE_COMPLETE = "obj_imgTitleComplete";

	protected const string OBJ_IMG_RECOMMAND_NORMAL = "obj_imgRecommandNormal";

	protected const string OBJ_IMG_RECOMMAND_NECESSARY = "obj_imgRecommandNecessary";

	protected const string OBJ_IMG_RECOMMAND = "obj_imgRecommand";

	protected const string OBJ_IMG_TRACE = "obj_imgTrace";

	protected const string COLOR_TASK_DESC = "color_taskDesc";

	protected const string OBJ_BG_WHITE = "obj_bgWhite";

	protected const string OBJ_BG_YELLOW = "obj_bgYellow";

	protected const string OBJ_QIBO_SHOW = "obj_qiboShow";

	protected const string IMG_QIBO = "img_qibo";

	protected const string OBJ_COMPLETE_MASK1_UNNE = "obj_completeMask1_unne";

	protected const string OBJ_COMPLETE_MASK1_NE = "obj_completeMask1_ne";

	protected const string OBJ_BG_SELECT_UNNE = "obj_bgSelect_unne";

	protected const string OBJ_BG_SELECT_NE = "obj_bgSelect_ne";

	protected const string OBJ_COMPLETE_MASK2 = "obj_completeMask2";

	protected const string OBJ_BG_REWARD_UNNE = "obj_bgReward_unne";

	protected const string OBJ_BG_REWARD_NE = "obj_bgReward_ne";

	protected const string ALPHA_VER_DESC = "alpha_verDesc";

	protected const string ALPHA_TITLE_INFOS = "alpha_titleInfos";

	protected const string OBJ_PARRALE_MAIN1 = "obj_parraleMain1";

	protected const string OBJ_PARRALE_MAIN2 = "obj_parraleMain2";

	protected const string OBJ_LINEAR_AND_SUB1 = "obj_linearAndSub1";

	protected const string OBJ_LINEAR_AND_SUB2 = "obj_linearAndSub2";

	protected const string OBJ_QIBO_EMPTY = "obj_qiboEmpty";

	protected const string OBJ_IMG_RECOMMAND_PA = "obj_imgRecommand_pa";

	protected const string OBJ_IMG_ICON_PA = "obj_imgIcon_pa";

	protected const string BTN_ON_CLICK = "btn_onClick";

	protected const string OBJ_SUB_BG = "obj_subBg";

	protected const string TXT_TASK_TITLE_MAIN = "txt_taskTitleMain";

	protected const string TXT_TASK_PROGRESS_MAIN = "txt_taskProgressMain";

	protected const string COLOR_TXT_TASK_TITLE_NORMAL = "color_txtTaskTitleNormal";

	protected const string ALPHA_TOP = "alpha_top";

	protected const string ALPHA_HOR_MAIN = "alpha_horMain";

	protected const string ALPHA = "alpha";

	protected const string VX_GAIN_NEW1 = "vx_gain_new1";

	protected const string VX_GAIN_NEW2 = "vx_gain_new2";

	protected const string VX_GAIN_NORMAL1 = "vx_gain_normal1";

	protected const string VX_GAIN_NORMAL2 = "vx_gain_normal2";

	protected const string ACTIVE_SCORE_FX = "active_scoreFX";

	protected const string BTN_SELECT_ACTIVE = "btn_select_active";

	protected LListBinderModuleWrap<CellIconCircle> m_listReward;

	protected LListBinderModuleWrap<CellLinearProgress> m_listLinearProgress;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTaskTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTaskDesc;

	protected GameObjectBinderWrapBool m_objLinearProgress;

	protected LTabItemBinderWrapInt m_tabTarget;

	protected GameObjectBinderWrapBool m_blockParraleBlock;

	protected GameObjectBinderWrapBool m_objReward;

	protected LButtonBinderWrap<UnityAction> m_btnReward;

	protected LTextMeshProUGUIBinderWrap<string> m_txtAccumulate;

	protected LTabItemBinderWrapBool m_interactable;

	protected LImageBinderWrapColor m_colorImgBgLeftLine;

	protected LImageBinderWrapColor m_colorImgBgRightLine;

	protected GameObjectBinderWrapBool m_objImgTitleNormal;

	protected GameObjectBinderWrapBool m_objImgTitleTrace;

	protected GameObjectBinderWrapBool m_objImgTitleComplete;

	protected GameObjectBinderWrapBool m_objImgRecommandNormal;

	protected GameObjectBinderWrapBool m_objImgRecommandNecessary;

	protected GameObjectBinderWrapBool m_objImgRecommand;

	protected GameObjectBinderWrapBool m_objImgTrace;

	protected LTextMeshProUGUIBinderWrapColor m_colorTaskDesc;

	protected GameObjectBinderWrapBool m_objBgWhite;

	protected GameObjectBinderWrapBool m_objBgYellow;

	protected GameObjectBinderWrapBool m_objQiboShow;

	protected LImageBinderWrap<string> m_imgQibo;

	protected GameObjectBinderWrapBool m_objCompleteMask1Unne;

	protected GameObjectBinderWrapBool m_objCompleteMask1Ne;

	protected GameObjectBinderWrapBool m_objBgSelectUnne;

	protected GameObjectBinderWrapBool m_objBgSelectNe;

	protected GameObjectBinderWrapBool m_objCompleteMask2;

	protected GameObjectBinderWrapBool m_objBgRewardUnne;

	protected GameObjectBinderWrapBool m_objBgRewardNe;

	protected CanvasGroupBinderWrapFloat m_alphaVerDesc;

	protected CanvasGroupBinderWrapFloat m_alphaTitleInfos;

	protected GameObjectBinderWrapBool m_objParraleMain1;

	protected GameObjectBinderWrapBool m_objParraleMain2;

	protected GameObjectBinderWrapBool m_objLinearAndSub1;

	protected GameObjectBinderWrapBool m_objLinearAndSub2;

	protected GameObjectBinderWrapBool m_objQiboEmpty;

	protected GameObjectBinderWrapBool m_objImgRecommandPa;

	protected GameObjectBinderWrapBool m_objImgIconPa;

	protected LTabItemBinderWrap<UnityAction> m_btnOnClick;

	protected GameObjectBinderWrapBool m_objSubBg;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTaskTitleMain;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTaskProgressMain;

	protected LTextMeshProUGUIBinderWrapColor m_colorTxtTaskTitleNormal;

	protected CanvasGroupBinderWrapFloat m_alphaTop;

	protected CanvasGroupBinderWrapFloat m_alphaHorMain;

	protected CanvasGroupBinderWrapFloat m_alpha;

	protected GameObjectBinderWrapBool m_vxGainNew1;

	protected GameObjectBinderWrapBool m_vxGainNew2;

	protected GameObjectBinderWrapBool m_vxGainNormal1;

	protected GameObjectBinderWrapBool m_vxGainNormal2;

	protected GameObjectBinderWrapBool m_activeScoreFx;

	protected GameObjectBinderWrapBool m_btnSelectActive;

	protected const string CELL_STAR_JOURNEY_TARGET = "CellStarJourneyTarget";

	protected const string BTN_SELECT = "btn_select";

	protected const string RECT_IMG_SCORE = "rect_imgScore";

	protected const string POS_SCORE_FX = "pos_scoreFX";

	protected const string CURVE_IMG_SCORE = "curve_imgScore";

	protected const string ANIM_TITLE_TRACE = "anim_titleTrace";

	protected const string ANIM_OBJ = "animObj";

	protected const string ANIM_STATE = "animState";

	protected const string M_REDDOT_NEW = "mReddotNew";

	protected const string LE_TASK_INFOS = "le_taskInfos";

	protected const string RECT_PROGRESS = "rect_progress";

	protected const string RECT_PROGRESS_BG = "rect_progressBg";

	protected const string LE_ROOT = "le_root";

	protected const string RECT_TASK_INFOS = "rect_taskInfos";

	protected const string RECT_TXT_TASK_DESC = "rect_txtTaskDesc";

	protected const string OFFSET_HEIGHT = "offset_height";

	protected const string RECT_SUB_BG = "rect_subBg";

	protected const string RECT_VER_DESC = "rect_verDesc";

	protected const string VER_DESC = "ver_desc";

	protected const string RECT_IMG_BG_RIGHT_LINE = "rect_imgBgRightLine";

	protected const string RECT_REWARD_LIST = "rect_rewardList";

	protected LTabItem m_cellStarJourneyTarget;

	protected LButton m_cellButton;

	protected LButton m_btnSelect;

	protected RectTransform m_rectImgScore;

	protected RectTransform m_posScoreFx;

	protected LAnimationCurveHolder m_curveImgScore;

	protected Animation m_animTitleTrace;

	protected Animation m_animObj;

	protected Animation m_animState;

	protected RectTransform m_mReddotNew;

	protected LayoutElement m_leTaskInfos;

	protected RectTransform m_rectProgress;

	protected RectTransform m_rectProgressBg;

	protected LayoutElement m_leRoot;

	protected RectTransform m_rectTaskInfos;

	protected RectTransform m_rectTxtTaskDesc;

	protected RectTransform m_offsetHeight;

	protected RectTransform m_rectSubBg;

	protected RectTransform m_rectVerDesc;

	protected VerticalLayoutGroup m_verDesc;

	protected RectTransform m_rectImgBgRightLine;

	protected RectTransform m_rectRewardList;

	private const int THREECLASSICKIBOTYPE = 441;

	private const string SHOW_ANIM_NAME = "anim_cellstarjourney_target_show";

	private const string GAIN_ANIM_NAME = "anim_cellstarjourney_target_clickgain";

	private const string TRACE_IDLE_ANIM_NAME = "anim_cellstarjourney_target_trace_idle";

	private const string TRACE_IN_ANIM_NAME = "anim_cellstarjourney_target_trace_in";

	private const string TRACE_OUT_ANIM_NAME = "anim_cellstarjourney_target_trace_out";

	private CellStarJourneyTargetState curState;

	private List<RewardData> rewards;

	private List<int> sortTargetIds;

	private int curCompleteNum;

	private JourneyItem item;

	private RectTransform rect;

	private int curTargetId = -1;

	private int curSubCount;

	private bool _hasTraceStateInited;

	private bool _lastTraceState;

	private bool _isRewardState;

	private int _hasQiboItemId = -1;

	private AnimationCurve m_dropCurveX;

	private AnimationCurve m_dropCurveY;

	private Tween m_dropTween;

	private CanvasGroup m_titleCanvasGroup;

	private Image m_imgTitleNormal;

	private Image m_imgTitleTrace;

	private CanvasGroup m_taskTitleNormalCanvasGroup;

	private Image m_imgTrace;

	private Image m_imgRecommand;

	private Image m_imgRecommandNormal;

	private CanvasGroup[] m_showLayerCanvasGroups;

	private Image m_imgSubBg;

	private string cacheNewRedDotStr;

	private readonly float normalSubWidth = 973.8f;

	private readonly float normalWidth = 1016.703f;

	private readonly float longWidth = 1360.88f;

	private readonly float longSubWidth = 1319.614f;

	private readonly float mainHeight;

	private readonly float longSubHeight = -4.66f;

	private readonly float subHeight = 7.54f;

	private readonly float longSubBgHeight = 179.6f;

	private readonly float subBgHeight = 179.9308f;

	private readonly float normalParraleTaskInfoWidth = 465.9999f;

	private readonly float longParraleTaskInfoWidth = 810.9456f;

	private readonly float noRecommendWidth = 404.8f;

	private readonly float RecommendWidth = 385.3f;

	private readonly float longNoRecommendWidth = 750.5f;

	private readonly float longRecommendWidth = 730f;

	private readonly float normalSubDescLength = 464.5115f;

	private readonly float normalDescLength = 486.8123f;

	private readonly float longDescLength = 828.55f;

	private readonly float longSubDescLength = 807.892f;

	private readonly float verDescTwicePositionY = -4.2f;

	private readonly float verDescTwiceSpacing = -4.23f;

	private readonly float verDescSinglePositionY = 2.5f;

	private readonly float verDescSingleSpacing = -1f;

	private readonly RectOffset showLinearPadding = new RectOffset(0, 0, 0, 0);

	private readonly RectOffset noshowLinearSinglePadding = new RectOffset(0, 0, 12, 0);

	private readonly RectOffset noshowLinearTwicePadding = new RectOffset(0, 0, 1, 0);

	private readonly float singleRowMaxHeight = 31.83f;

	private readonly Color unnecessaryTitleColor = new Color32(126, 98, 68, byte.MaxValue).toColor();

	private readonly Color necessaryTitleColor = new Color32(109, 82, 53, byte.MaxValue).toColor();

	private readonly Color left_RewardColor = new Color32(221, 192, 152, byte.MaxValue).toColor();

	private readonly Color left_WhiteAndYellowBgColor = new Color32(233, 222, 213, byte.MaxValue).toColor();

	private readonly Color left_parallelMainRewardAndWhiteColor = new Color32(221, 192, 152, byte.MaxValue).toColor();

	private readonly Color left_parallelMainYellowColor = new Color32(176, 154, 138, byte.MaxValue).toColor();

	private readonly Color right_RewardColor = new Color32(221, 192, 152, byte.MaxValue).toColor();

	private readonly Color right_WhiteAndYellowBgColor = new Color32(236, 226, 218, byte.MaxValue).toColor();

	private readonly Color right_parallelMainWhiteAndYellowColor = new Color32(236, 226, 218, byte.MaxValue).toColor();

	private readonly Color descRewardColor = new Color32(190, 116, 77, byte.MaxValue).toColor();

	private readonly Color descNormalColor = new Color32(135, 111, 98, byte.MaxValue).toColor();

	private static readonly string richNormalProgressColor = "#eea270";

	private readonly float imgBgRightLineNormalPositionX = -391.25f;

	private readonly float imgBgRightLineSubPositionX = -369.7955f;

	private readonly float rewardListNormalPositionX = -26.54999f;

	private readonly float rewardListSubPositionX = -5.7455f;

	private string descCache;

	private int progressCurCache;

	private int progressMaxCache;

	private VisibleConfig _visibleConfig = new VisibleConfig();

	private readonly Dictionary<CellStarJourneyTargetState, VisibleConfig> s_visibleConfigMap = new Dictionary<CellStarJourneyTargetState, VisibleConfig>
	{
		{
			CellStarJourneyTargetState.LinearExecuting,
			new VisibleConfig(isParallelMain: false, isParallelSub: false, isLinearSub: true, isRewarding: false, isCompleted: false, isExecuting: true, isTracing: false, showLinearProgress: true, showParallelBlock: false, showRewardButton: false)
		},
		{
			CellStarJourneyTargetState.LinearReward,
			new VisibleConfig(isParallelMain: false, isParallelSub: false, isLinearSub: true, isRewarding: true, isCompleted: false, isExecuting: false, isTracing: false, showLinearProgress: true, showParallelBlock: false, showRewardButton: true)
		},
		{
			CellStarJourneyTargetState.LinearComplete,
			new VisibleConfig(isParallelMain: false, isParallelSub: false, isLinearSub: true, isRewarding: false, isCompleted: true, isExecuting: false, isTracing: false, showLinearProgress: true, showParallelBlock: false, showRewardButton: false)
		},
		{
			CellStarJourneyTargetState.ParraleSubExecuting,
			new VisibleConfig(isParallelMain: false, isParallelSub: true, isLinearSub: false, isRewarding: false, isCompleted: false, isExecuting: true, isTracing: false, showLinearProgress: false, showParallelBlock: false, showRewardButton: false)
		},
		{
			CellStarJourneyTargetState.ParraleSubReward,
			new VisibleConfig(isParallelMain: false, isParallelSub: true, isLinearSub: false, isRewarding: true, isCompleted: false, isExecuting: false, isTracing: false, showLinearProgress: false, showParallelBlock: false, showRewardButton: true)
		},
		{
			CellStarJourneyTargetState.ParraleSubComplete,
			new VisibleConfig(isParallelMain: false, isParallelSub: true, isLinearSub: false, isRewarding: false, isCompleted: true, isExecuting: false, isTracing: false, showLinearProgress: false, showParallelBlock: false, showRewardButton: false)
		},
		{
			CellStarJourneyTargetState.ParraleExecuting,
			new VisibleConfig(isParallelMain: true, isParallelSub: false, isLinearSub: false, isRewarding: false, isCompleted: false, isExecuting: true, isTracing: false, showLinearProgress: false, showParallelBlock: true, showRewardButton: false)
		},
		{
			CellStarJourneyTargetState.ParraleReward,
			new VisibleConfig(isParallelMain: true, isParallelSub: false, isLinearSub: false, isRewarding: true, isCompleted: false, isExecuting: false, isTracing: false, showLinearProgress: false, showParallelBlock: true, showRewardButton: true)
		},
		{
			CellStarJourneyTargetState.ParraleComplete,
			new VisibleConfig(isParallelMain: true, isParallelSub: false, isLinearSub: false, isRewarding: false, isCompleted: true, isExecuting: false, isTracing: false, showLinearProgress: false, showParallelBlock: true, showRewardButton: false)
		}
	};

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellStarJourneyTarget = bind.GetComponent<LTabItem>("CellStarJourneyTarget");
		m_cellButton = bind.GetComponent<LButton>("btn_reward");
		m_btnSelect = bind.GetComponent<LButton>("btn_select");
		m_rectImgScore = bind.GetComponent<RectTransform>("rect_imgScore");
		m_posScoreFx = bind.GetComponent<RectTransform>("pos_scoreFX");
		m_curveImgScore = bind.GetComponent<LAnimationCurveHolder>("curve_imgScore");
		m_animTitleTrace = bind.GetComponent<Animation>("anim_titleTrace");
		m_animObj = bind.GetComponent<Animation>("animObj");
		m_animState = bind.GetComponent<Animation>("animState");
		m_mReddotNew = bind.GetComponent<RectTransform>("mReddotNew");
		m_leTaskInfos = bind.GetComponent<LayoutElement>("le_taskInfos");
		m_rectProgress = bind.GetComponent<RectTransform>("rect_progress");
		m_rectProgressBg = bind.GetComponent<RectTransform>("rect_progressBg");
		m_leRoot = bind.GetComponent<LayoutElement>("le_root");
		m_rectTaskInfos = bind.GetComponent<RectTransform>("rect_taskInfos");
		m_rectTxtTaskDesc = bind.GetComponent<RectTransform>("rect_txtTaskDesc");
		m_offsetHeight = bind.GetComponent<RectTransform>("offset_height");
		m_rectSubBg = bind.GetComponent<RectTransform>("rect_subBg");
		m_rectVerDesc = bind.GetComponent<RectTransform>("rect_verDesc");
		m_verDesc = bind.GetComponent<VerticalLayoutGroup>("ver_desc");
		m_rectImgBgRightLine = bind.GetComponent<RectTransform>("rect_imgBgRightLine");
		m_rectRewardList = bind.GetComponent<RectTransform>("rect_rewardList");
		if (m_animTitleTrace != null)
		{
			Transform transform = m_animTitleTrace.transform;
			m_titleCanvasGroup = transform.GetComponent<CanvasGroup>();
			Transform transform2 = transform.Find("titleBg/imgTitleNormal");
			if (transform2 != null)
			{
				m_imgTitleNormal = transform2.GetComponent<Image>();
			}
			Transform transform3 = transform.Find("titleBg/imgTitleTrace");
			if (transform3 != null)
			{
				m_imgTitleTrace = transform3.GetComponent<Image>();
			}
			Transform transform4 = transform.Find("titleInfos/hor_title/text_taskTitleNormal");
			if (transform4 != null)
			{
				m_taskTitleNormalCanvasGroup = transform4.GetComponent<CanvasGroup>();
			}
			Transform transform5 = transform.Find("titleInfos/imgTrace");
			if (transform5 != null)
			{
				m_imgTrace = transform5.GetComponent<Image>();
			}
			Transform transform6 = transform.Find("titleInfos/hor_title/le_imgRecommand/imgRecommand");
			if (transform6 != null)
			{
				m_imgRecommand = transform6.GetComponent<Image>();
			}
			Transform transform7 = transform.Find("titleInfos/hor_title/le_imgRecommand/imgRecommandNormal");
			if (transform7 != null)
			{
				m_imgRecommandNormal = transform7.GetComponent<Image>();
			}
		}
		if (m_animObj != null)
		{
			Transform transform8 = m_animObj.transform;
			string[] array = new string[6] { "offset_height/bottomLayer", "offset_height/postMiddleLayer", "offset_height/bottomLayer/obj_parraleMain1/special_qibo", "offset_height/middleLayer", "offset_height/middleLayer/obj_parraleMain2/taskInfos/hor/le_imgRecommand", "offset_height/middleLayer/obj_parraleMain2/taskInfos/hor/le_imgIcon" };
			m_showLayerCanvasGroups = new CanvasGroup[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				Transform transform9 = transform8.Find(array[i]);
				if (transform9 != null)
				{
					m_showLayerCanvasGroups[i] = transform9.GetComponent<CanvasGroup>();
				}
			}
			Transform transform10 = transform8.Find("offset_height/subBg");
			if (transform10 != null)
			{
				m_imgSubBg = transform10.GetComponent<Image>();
			}
		}
		m_listReward = new LListBinderModuleWrap<CellIconCircle>("list_reward", bind, this);
		m_listLinearProgress = new LListBinderModuleWrap<CellLinearProgress>("list_linearProgress", bind, this);
		m_txtTaskTitle = new LTextMeshProUGUIBinderWrap<string>("txt_taskTitle", bind);
		m_txtTaskDesc = new LTextMeshProUGUIBinderWrap<string>("txt_taskDesc", bind);
		m_objLinearProgress = new GameObjectBinderWrapBool("obj_linearProgress", bind);
		m_tabTarget = new LTabItemBinderWrapInt("tab_target", bind);
		m_blockParraleBlock = new GameObjectBinderWrapBool("block_parraleBlock", bind);
		m_objReward = new GameObjectBinderWrapBool("obj_reward", bind);
		m_btnReward = new LButtonBinderWrap<UnityAction>("btn_reward", bind);
		m_txtAccumulate = new LTextMeshProUGUIBinderWrap<string>("txt_accumulate", bind);
		m_interactable = new LTabItemBinderWrapBool("interactable", bind);
		m_colorImgBgLeftLine = new LImageBinderWrapColor("color_imgBgLeftLine", bind);
		m_colorImgBgRightLine = new LImageBinderWrapColor("color_imgBgRightLine", bind);
		m_objImgTitleNormal = new GameObjectBinderWrapBool("obj_imgTitleNormal", bind);
		m_objImgTitleTrace = new GameObjectBinderWrapBool("obj_imgTitleTrace", bind);
		m_objImgTitleComplete = new GameObjectBinderWrapBool("obj_imgTitleComplete", bind);
		m_objImgRecommandNormal = new GameObjectBinderWrapBool("obj_imgRecommandNormal", bind);
		m_objImgRecommandNecessary = new GameObjectBinderWrapBool("obj_imgRecommandNecessary", bind);
		m_objImgRecommand = new GameObjectBinderWrapBool("obj_imgRecommand", bind);
		m_objImgTrace = new GameObjectBinderWrapBool("obj_imgTrace", bind);
		m_colorTaskDesc = new LTextMeshProUGUIBinderWrapColor("color_taskDesc", bind);
		m_objBgWhite = new GameObjectBinderWrapBool("obj_bgWhite", bind);
		m_objBgYellow = new GameObjectBinderWrapBool("obj_bgYellow", bind);
		m_objQiboShow = new GameObjectBinderWrapBool("obj_qiboShow", bind);
		m_imgQibo = new LImageBinderWrap<string>("img_qibo", bind);
		m_objCompleteMask1Unne = new GameObjectBinderWrapBool("obj_completeMask1_unne", bind);
		m_objCompleteMask1Ne = new GameObjectBinderWrapBool("obj_completeMask1_ne", bind);
		m_objBgSelectUnne = new GameObjectBinderWrapBool("obj_bgSelect_unne", bind);
		m_objBgSelectNe = new GameObjectBinderWrapBool("obj_bgSelect_ne", bind);
		m_objCompleteMask2 = new GameObjectBinderWrapBool("obj_completeMask2", bind);
		m_objBgRewardUnne = new GameObjectBinderWrapBool("obj_bgReward_unne", bind);
		m_objBgRewardNe = new GameObjectBinderWrapBool("obj_bgReward_ne", bind);
		m_alphaVerDesc = new CanvasGroupBinderWrapFloat("alpha_verDesc", bind);
		m_alphaTitleInfos = new CanvasGroupBinderWrapFloat("alpha_titleInfos", bind);
		m_objParraleMain1 = new GameObjectBinderWrapBool("obj_parraleMain1", bind);
		m_objParraleMain2 = new GameObjectBinderWrapBool("obj_parraleMain2", bind);
		m_objLinearAndSub1 = new GameObjectBinderWrapBool("obj_linearAndSub1", bind);
		m_objLinearAndSub2 = new GameObjectBinderWrapBool("obj_linearAndSub2", bind);
		m_objQiboEmpty = new GameObjectBinderWrapBool("obj_qiboEmpty", bind);
		m_objImgRecommandPa = new GameObjectBinderWrapBool("obj_imgRecommand_pa", bind);
		m_objImgIconPa = new GameObjectBinderWrapBool("obj_imgIcon_pa", bind);
		m_btnOnClick = new LTabItemBinderWrap<UnityAction>("btn_onClick", bind);
		m_objSubBg = new GameObjectBinderWrapBool("obj_subBg", bind);
		m_txtTaskTitleMain = new LTextMeshProUGUIBinderWrap<string>("txt_taskTitleMain", bind);
		m_txtTaskProgressMain = new LTextMeshProUGUIBinderWrap<string>("txt_taskProgressMain", bind);
		m_colorTxtTaskTitleNormal = new LTextMeshProUGUIBinderWrapColor("color_txtTaskTitleNormal", bind);
		m_alphaTop = new CanvasGroupBinderWrapFloat("alpha_top", bind);
		m_alphaHorMain = new CanvasGroupBinderWrapFloat("alpha_horMain", bind);
		m_alpha = new CanvasGroupBinderWrapFloat("alpha", bind);
		m_vxGainNew1 = new GameObjectBinderWrapBool("vx_gain_new1", bind);
		m_vxGainNew2 = new GameObjectBinderWrapBool("vx_gain_new2", bind);
		m_vxGainNormal1 = new GameObjectBinderWrapBool("vx_gain_normal1", bind);
		m_vxGainNormal2 = new GameObjectBinderWrapBool("vx_gain_normal2", bind);
		m_activeScoreFx = new GameObjectBinderWrapBool("active_scoreFX", bind);
		m_btnSelectActive = new GameObjectBinderWrapBool("btn_select_active", bind);
	}

	public override void UnBindComponent()
	{
		StopDropAnimation();
		base.UnBindComponent();
		m_listReward.Dispose();
		m_listLinearProgress.Dispose();
		m_titleCanvasGroup = null;
		m_imgTitleNormal = null;
		m_imgTitleTrace = null;
		m_taskTitleNormalCanvasGroup = null;
		m_imgTrace = null;
		m_imgRecommand = null;
		m_imgRecommandNormal = null;
		m_showLayerCanvasGroups = null;
		m_imgSubBg = null;
	}

	public override void Created()
	{
		_hasQiboItemId = -1;
		m_listReward.SetOnAddAction(OnRewardAdd);
		m_listLinearProgress.SetOnAddAction(OnLinearProgressAdd);
		m_btnReward.Add = OnReward;
		m_btnOnClick.Add = OnSelected;
		m_dropCurveX = m_curveImgScore.curves.get_Item(0);
		m_dropCurveY = m_curveImgScore.curves.get_Item(1);
		m_cellButton.onSelected.AddListener(OnSelectCell);
		m_cellButton.onDeselected.AddListener(OnDeselectCell);
		m_btnSelect.onSelected.AddListener(OnSelectCell);
		m_btnSelect.onDeselected.AddListener(OnDeselectCell);
		m_cellStarJourneyTarget.onSelected.AddListener(OnSelectCell);
		m_cellStarJourneyTarget.onDeselected.AddListener(OnDeselectCell);
	}

	public void InitData(JourneyItem journeyItem, int currentSelected)
	{
		_hasQiboItemId = -1;
		item = journeyItem;
		rect = gameObject.GetComponent<RectTransform>();
		JourneyTaskType taskType = journeyItem.taskType;
		JourneyItemType type = journeyItem.type;
		m_interactable.Value = true;
		m_objQiboShow.Value = false;
		m_objQiboEmpty.Value = true;
		bool isNecessary = false;
		bool isRecommend = false;
		bool isTracing = false;
		int num = 0;
		curTargetId = -1;
		switch (taskType)
		{
		case JourneyTaskType.Parallel:
			switch (type)
			{
			case JourneyItemType.Task:
			{
				m_interactable.Value = false;
				m_btnSelectActive.Value = true;
				m_tabTarget.Value = 0;
				TDJourneyTask data3 = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(journeyItem.journeyId);
				JourneyData joureyDataByJourneyId2 = StoreManager.GetStore<JourneyStore>().GetJoureyDataByJourneyId(journeyItem.journeyId);
				JourneyTaskState state = joureyDataByJourneyId2.state;
				rewards = DataUtil.ParseRewardConfig(data3.taskReward);
				m_listReward.Count = rewards.Count;
				m_listLinearProgress.Count = 0;
				m_txtTaskTitle.Value = data3.title.value;
				m_txtTaskTitleMain.Value = data3.title.value;
				descCache = "";
				progressCurCache = joureyDataByJourneyId2.curProgressNum;
				progressMaxCache = joureyDataByJourneyId2.needCompleteNum;
				switch (state)
				{
				case JourneyTaskState.EXECUTING:
					curState = CellStarJourneyTargetState.ParraleExecuting;
					break;
				case JourneyTaskState.CANREWARD:
					curState = CellStarJourneyTargetState.ParraleReward;
					break;
				case JourneyTaskState.GAINED:
					curState = CellStarJourneyTargetState.ParraleComplete;
					break;
				}
				isNecessary = joureyDataByJourneyId2.isNecessary;
				isRecommend = joureyDataByJourneyId2.isRecommand;
				num = joureyDataByJourneyId2.sortTargetIds.Count;
				break;
			}
			case JourneyItemType.Target:
			{
				curTargetId = journeyItem.targetId;
				m_tabTarget.Value = journeyItem.targetId;
				TDJourneyTaskTarget data2 = TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetData(journeyItem.targetId);
				JourneyDataTarget journeyTargetTask2 = StoreManager.GetStore<JourneyStore>().GetJourneyTargetTask(journeyItem.targetId);
				JourneyTargetState serverJourneyTargetState2 = journeyTargetTask2.serverJourneyTargetState;
				m_txtAccumulate.Value = data2.completePoint.ToString();
				rewards = DataUtil.ParseRewardConfig(data2.reward);
				m_listReward.Count = rewards.Count;
				m_listLinearProgress.Count = 0;
				m_txtTaskTitle.Value = data2.name.value;
				descCache = data2.desc.value;
				progressCurCache = journeyTargetTask2.journeyTargetProgressNum;
				progressMaxCache = journeyTargetTask2.journeyTargetMaxNum;
				switch (serverJourneyTargetState2)
				{
				case JourneyTargetState.PROGRESS:
					curState = CellStarJourneyTargetState.ParraleSubExecuting;
					break;
				case JourneyTargetState.CANREWARD:
					curState = CellStarJourneyTargetState.ParraleSubReward;
					break;
				case JourneyTargetState.COMPLETE:
					curState = CellStarJourneyTargetState.ParraleSubComplete;
					break;
				default:
					MJLog.LogError("journey_task_target id:{0} 无状态 请检查一下逻辑", journeyItem.targetId, ELogModule.Journey);
					break;
				}
				isTracing = journeyTargetTask2.isTrace;
				isNecessary = journeyTargetTask2.isNecessary;
				isRecommend = journeyTargetTask2.isRecommand;
				break;
			}
			}
			break;
		case JourneyTaskType.Linear:
		{
			JourneyData joureyDataByJourneyId = StoreManager.GetStore<JourneyStore>().GetJoureyDataByJourneyId(journeyItem.journeyId);
			curCompleteNum = joureyDataByJourneyId.curCompleteNum;
			int index = curCompleteNum;
			if (curCompleteNum >= joureyDataByJourneyId.sortTargetIds.Count)
			{
				index = joureyDataByJourneyId.sortTargetIds.Count - 1;
			}
			int num2 = (curTargetId = joureyDataByJourneyId.sortTargetIds.get_Item(index));
			TDJourneyTaskTarget data = TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetData(num2);
			JourneyDataTarget journeyTargetTask = StoreManager.GetStore<JourneyStore>().GetJourneyTargetTask(num2);
			JourneyTargetState serverJourneyTargetState = journeyTargetTask.serverJourneyTargetState;
			m_txtAccumulate.Value = data.completePoint.ToString();
			m_tabTarget.Value = num2;
			rewards = DataUtil.ParseRewardConfig(data.reward);
			sortTargetIds = joureyDataByJourneyId.sortTargetIds;
			m_listReward.Count = ((rewards != null) ? rewards.Count : 0);
			m_listLinearProgress.Count = sortTargetIds.Count;
			m_txtTaskTitle.Value = data.name.value;
			descCache = data.desc.value;
			progressCurCache = journeyTargetTask.journeyTargetProgressNum;
			progressMaxCache = journeyTargetTask.journeyTargetMaxNum;
			switch (serverJourneyTargetState)
			{
			case JourneyTargetState.PROGRESS:
				curState = CellStarJourneyTargetState.LinearExecuting;
				break;
			case JourneyTargetState.CANREWARD:
				curState = CellStarJourneyTargetState.LinearReward;
				break;
			case JourneyTargetState.COMPLETE:
				curState = CellStarJourneyTargetState.LinearComplete;
				break;
			default:
				MJLog.LogError("journey_task_target id:{0} 无状态 请检查一下逻辑", journeyItem.targetId, ELogModule.Journey);
				break;
			}
			isTracing = journeyTargetTask.isTrace;
			isNecessary = journeyTargetTask.isNecessary;
			isRecommend = journeyTargetTask.isRecommand;
			break;
		}
		}
		bool isBeginner = StoreManager.GetStore<JourneyStore>().IsRecommad();
		_visibleConfig.IsBeginner = isBeginner;
		_visibleConfig.IsNecessary = isNecessary;
		_visibleConfig.IsRecommend = isRecommend;
		_visibleConfig.IsTracing = isTracing;
		curSubCount = num;
		ApplyState(curState, curSubCount, m_listLinearProgress.Count);
		_isRewardState = curState == CellStarJourneyTargetState.LinearReward || curState == CellStarJourneyTargetState.ParraleSubReward || curState == CellStarJourneyTargetState.ParraleReward;
		RefreshRewardState(curState);
		RefreshSelectedState(currentSelected > 0 && currentSelected == curTargetId);
		UpdateRedDots();
		SetCellAlpha(0f);
		EnsureShowLayersEndPose();
		RefreshTraceAnimation(isTracing, playAnim: false);
	}

	private void OnLinearProgressAdd(GameObject go, int index, bool isReload, CellLinearProgress cell)
	{
		if (cell != null && index >= 0 && index < sortTargetIds.Count)
		{
			int num = index + 1;
			if (curCompleteNum >= num)
			{
				cell.SetState(0);
			}
			else
			{
				cell.SetState(1);
			}
		}
	}

	private void OnRewardAdd(GameObject go, int index, bool isReload, CellIconCircle cell)
	{
		if (cell == null || index < 0 || index >= rewards.Count)
		{
			return;
		}
		RewardData rewardData = rewards.get_Item(index);
		int type = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(rewardData.itemId).type;
		if (441 == type)
		{
			rewardData = StoreManager.GetStore<JourneyStore>().GetQiboSelectedResult(rewardData.itemId, rewardData.itemNum, out var hasQibo, out var texPath);
			if (hasQibo && !string.IsNullOrEmpty(texPath))
			{
				_hasQiboItemId = rewardData.itemId;
				m_objQiboShow.Value = true;
				m_objQiboEmpty.Value = false;
				m_imgQibo.Value = texPath;
			}
		}
		cell.SetGeneralContent(rewardData.itemType, rewardData.itemId, new CellIconCircle.CellIconCircleParams
		{
			itemNum = rewardData.itemNum,
			hideReduceNum = true
		});
	}

	private void OnReward()
	{
		StarJourneyArgs args = ClassManager.Get<StarJourneyArgs>();
		Emit(EStarJourenyTask.CurReward, (BaseModuleEventArgs)args);
		AudioManager.Play("Play_SFX_System_UI_Event_Journey_Click");
		AudioManager.Play("Play_SFX_System_UI_Event_Journey_Focus");
	}

	private void OnSelected()
	{
		if (!_visibleConfig.IsParallelMain)
		{
			StarJourneyArgs starJourneyArgs = ClassManager.Get<StarJourneyArgs>();
			starJourneyArgs.targetId = curTargetId;
			Emit(EStarJourenyTask.SelectedTarget, (BaseModuleEventArgs)starJourneyArgs);
			RefreshSelectedState(isSelected: true);
			AudioManager.Play("Play_SFX_System_UI_Event_Journey_Click");
		}
	}

	public int GetCurTarget()
	{
		return curTargetId;
	}

	public int GetJourneyId()
	{
		return item.journeyId;
	}

	public RectTransform GetRect()
	{
		return rect;
	}

	public bool CanReward()
	{
		return _isRewardState;
	}

	public bool IsTracing()
	{
		return _lastTraceState;
	}

	public bool IsDisplayStateChanged()
	{
		if (item.journeyId <= 0)
		{
			return false;
		}
		if (item.taskType == JourneyTaskType.Parallel)
		{
			if (item.type == JourneyItemType.Task)
			{
				JourneyData joureyDataByJourneyId = StoreManager.GetStore<JourneyStore>().GetJoureyDataByJourneyId(item.journeyId);
				if (joureyDataByJourneyId == null)
				{
					return false;
				}
				return joureyDataByJourneyId.state == JourneyTaskState.CANREWARD != _isRewardState;
			}
			JourneyDataTarget journeyTargetTask = StoreManager.GetStore<JourneyStore>().GetJourneyTargetTask(item.targetId);
			if (journeyTargetTask == null)
			{
				return false;
			}
			return journeyTargetTask.serverJourneyTargetState == JourneyTargetState.CANREWARD != _isRewardState;
		}
		if (item.taskType == JourneyTaskType.Linear)
		{
			JourneyData joureyDataByJourneyId2 = StoreManager.GetStore<JourneyStore>().GetJoureyDataByJourneyId(item.journeyId);
			if (joureyDataByJourneyId2 == null || joureyDataByJourneyId2.sortTargetIds == null || joureyDataByJourneyId2.sortTargetIds.Count == 0)
			{
				return false;
			}
			int num = joureyDataByJourneyId2.curCompleteNum;
			if (num >= joureyDataByJourneyId2.sortTargetIds.Count)
			{
				num = joureyDataByJourneyId2.sortTargetIds.Count - 1;
			}
			int num2 = joureyDataByJourneyId2.sortTargetIds.get_Item(num);
			if (num2 != curTargetId)
			{
				return true;
			}
			JourneyDataTarget journeyTargetTask2 = StoreManager.GetStore<JourneyStore>().GetJourneyTargetTask(num2);
			if (journeyTargetTask2 == null)
			{
				return false;
			}
			return journeyTargetTask2.serverJourneyTargetState == JourneyTargetState.CANREWARD != _isRewardState;
		}
		return false;
	}

	public void PlayShowAnimation()
	{
		SetCellAlpha(1f);
		EnsureShowLayersEndPose();
		if (!(m_animObj == null) && m_animObj.enabled && !m_animObj.isPlaying)
		{
			AnimationState animationState = m_animObj.get_Item("anim_cellstarjourney_target_show");
			if (!(animationState == null))
			{
				animationState.time = 0f;
				animationState.speed = 1f;
				m_animObj.Stop();
				m_animObj.Play("anim_cellstarjourney_target_show");
			}
		}
	}

	public void PlayGainAnimation()
	{
		if (!(m_animState == null) && m_animState.enabled && !m_animState.isPlaying)
		{
			AnimationState animationState = m_animState.get_Item("anim_cellstarjourney_target_clickgain");
			if (!(animationState == null))
			{
				animationState.time = 0f;
				animationState.speed = 1f;
				animationState.wrapMode = WrapMode.Once;
				m_animState.wrapMode = WrapMode.Once;
				m_animState.Stop();
				m_animState.Play("anim_cellstarjourney_target_clickgain");
			}
		}
	}

	public void StopGainAnimation()
	{
		if (!(m_animState == null) && m_animState.enabled && !(m_animState.get_Item("anim_cellstarjourney_target_clickgain") == null))
		{
			m_animState.Stop();
		}
	}

	public void ApplyClaimedStateOptimistic()
	{
		switch (curState)
		{
		default:
			return;
		case CellStarJourneyTargetState.LinearReward:
			curState = CellStarJourneyTargetState.LinearComplete;
			break;
		case CellStarJourneyTargetState.ParraleSubReward:
			curState = CellStarJourneyTargetState.ParraleSubComplete;
			break;
		case CellStarJourneyTargetState.ParraleReward:
			curState = CellStarJourneyTargetState.ParraleComplete;
			break;
		}
		ApplyState(curState, curSubCount, m_listLinearProgress.Count);
		RefreshRewardState(curState);
	}

	public void EnsureShowEndPose()
	{
		EnsureShowLayersEndPose();
		if (!(m_animObj == null) && m_animObj.enabled && !m_animObj.isPlaying)
		{
			AnimationState animationState = m_animObj.get_Item("anim_cellstarjourney_target_show");
			if (!(animationState == null))
			{
				m_animObj.Stop();
				animationState.wrapMode = WrapMode.ClampForever;
				animationState.enabled = true;
				animationState.weight = 1f;
				animationState.speed = 0f;
				animationState.time = animationState.length;
				m_animObj.Sample();
				animationState.enabled = false;
				SetCellAlpha(1f);
			}
		}
	}

	public void PlayDropAnimation(Vector3 finalPos, LScrollView scrollView = null)
	{
		if (!bOpen || !bShow || gameObject == null || m_posScoreFx == null || m_rectImgScore == null)
		{
			return;
		}
		StopDropAnimation();
		AudioManager.Play("Play_SFX_System_UI_Event_Point_Appear");
		Vector3 position = m_rectImgScore.position;
		if (scrollView != null)
		{
			RectTransform rectTransform = ((scrollView.viewport != null) ? scrollView.viewport : scrollView.GetComponent<RectTransform>());
			Vector3 position2 = rectTransform.InverseTransformPoint(position);
			Rect rect = rectTransform.rect;
			if (position2.x < rect.xMin || position2.x > rect.xMax || position2.y < rect.yMin || position2.y > rect.yMax)
			{
				position2.x = Mathf.Clamp(position2.x, rect.xMin, rect.xMax);
				position2.y = rect.yMax;
				position = rectTransform.TransformPoint(position2);
			}
		}
		m_posScoreFx.position = position;
		m_activeScoreFx.Value = true;
		Sequence sequence = DOTween.Sequence();
		sequence.Join(m_posScoreFx.DOMoveX(finalPos.x, 0.7f).SetEase(m_dropCurveX));
		sequence.Join(m_posScoreFx.DOMoveY(finalPos.y, 0.7f).SetEase(m_dropCurveY));
		sequence.AppendCallback(OnDropAnimationCollected);
		sequence.OnKill(OnDropAnimationKilled);
		m_dropTween = sequence;
	}

	private void StopDropAnimation()
	{
		Tween dropTween = m_dropTween;
		m_dropTween = null;
		if (dropTween != null && dropTween.IsActive())
		{
			dropTween.OnKill(null);
			dropTween.Kill();
		}
		if (gameObject != null && m_posScoreFx != null && m_activeScoreFx.Value)
		{
			m_activeScoreFx.Value = false;
		}
	}

	private void OnDropAnimationCollected()
	{
		m_activeScoreFx.Value = false;
		AudioManager.Play("Play_SFX_System_UI_Event_Point_Collect");
	}

	private void OnDropAnimationKilled()
	{
		m_dropTween = null;
	}

	public void InitTraceAnimationState(bool isTracing)
	{
		_lastTraceState = isTracing;
		_visibleConfig.IsTracing = isTracing;
		_hasTraceStateInited = true;
	}

	public void RefreshTraceAnimation(bool isTracing, bool playAnim = true)
	{
		if (!_hasTraceStateInited)
		{
			InitTraceAnimationState(isTracing);
			return;
		}
		if (_lastTraceState == isTracing)
		{
			EnsureShowLayersEndPose();
			return;
		}
		_lastTraceState = isTracing;
		_visibleConfig.IsTracing = isTracing;
		ApplyTitleVisual(_visibleConfig);
		ApplyTraceVisual(_visibleConfig);
		if (!playAnim)
		{
			EnsureShowLayersEndPose();
		}
		else if (isTracing)
		{
			PlayTraceAnimation("anim_cellstarjourney_target_trace_in");
		}
		else
		{
			PlayTraceAnimation("anim_cellstarjourney_target_trace_out");
		}
	}

	private void PlayTraceAnimation(string animName)
	{
		if (!(m_animTitleTrace == null) && m_animTitleTrace.enabled)
		{
			m_animTitleTrace.Stop();
			AnimationState animationState = m_animTitleTrace.get_Item(animName);
			if (!(animationState == null))
			{
				animationState.time = 0f;
				animationState.speed = 1f;
				animationState.wrapMode = ((!(animName == "anim_cellstarjourney_target_trace_idle")) ? WrapMode.Once : WrapMode.Loop);
				m_animTitleTrace.wrapMode = animationState.wrapMode;
				m_animTitleTrace.Play(animName);
			}
		}
	}

	public void EnsureShowLayersEndPose()
	{
		if (m_animTitleTrace != null && m_animTitleTrace.enabled && m_animTitleTrace.isPlaying)
		{
			return;
		}
		if (m_animTitleTrace != null && m_animTitleTrace.enabled)
		{
			m_animTitleTrace.Stop();
		}
		if (m_showLayerCanvasGroups != null)
		{
			for (int i = 0; i < m_showLayerCanvasGroups.Length; i++)
			{
				if (m_showLayerCanvasGroups[i] != null)
				{
					m_showLayerCanvasGroups[i].alpha = 1f;
				}
			}
		}
		if (m_imgSubBg != null)
		{
			Color color = m_imgSubBg.color;
			color.a = 26f / 255f;
			m_imgSubBg.color = color;
		}
		if (m_titleCanvasGroup != null)
		{
			m_titleCanvasGroup.alpha = 1f;
		}
		if (m_imgTitleNormal != null)
		{
			Color color2 = m_imgTitleNormal.color;
			color2.a = 1f;
			m_imgTitleNormal.color = color2;
			m_imgTitleNormal.rectTransform.localScale = Vector3.one;
		}
		if (m_imgTitleTrace != null)
		{
			Color color3 = m_imgTitleTrace.color;
			color3.a = 1f;
			m_imgTitleTrace.color = color3;
			m_imgTitleTrace.rectTransform.localScale = Vector3.one;
		}
		if (m_taskTitleNormalCanvasGroup != null)
		{
			m_taskTitleNormalCanvasGroup.alpha = 1f;
		}
		if (m_imgTrace != null)
		{
			Color color4 = m_imgTrace.color;
			color4.a = 1f;
			m_imgTrace.color = color4;
			m_imgTrace.rectTransform.localScale = Vector3.one;
		}
		if (m_imgRecommand != null)
		{
			Color color5 = m_imgRecommand.color;
			color5.a = 1f;
			m_imgRecommand.color = color5;
			m_imgRecommand.rectTransform.localScale = Vector3.one;
		}
		if (m_imgRecommandNormal != null)
		{
			Color color6 = m_imgRecommandNormal.color;
			color6.a = 1f;
			m_imgRecommandNormal.color = color6;
			m_imgRecommandNormal.rectTransform.localScale = Vector3.one;
		}
	}

	public void SetShowAlpha(float alpha)
	{
		SetCellAlpha(alpha);
	}

	private void SetCellAlpha(float alpha)
	{
		m_alpha.Value = alpha;
	}

	public void CloseClaimAnim()
	{
		m_objBgRewardNe.Value = false;
		m_objBgRewardUnne.Value = false;
	}

	private void UpdateRedDots()
	{
		if (item.taskType == JourneyTaskType.Parallel)
		{
			if (item.type == JourneyItemType.Target)
			{
				cacheNewRedDotStr = StoreManager.GetStore<JourneyStore>().GetTargetRedDotNameByParraleTargetId(item.targetId, isNewRedDot: true);
			}
			else if (item.type == JourneyItemType.Task)
			{
				cacheNewRedDotStr = StoreManager.GetStore<JourneyStore>().GetJourneyRedDotNameByJourneyTaskId(item.journeyId, isNewRedDot: true);
			}
		}
		else if (item.taskType == JourneyTaskType.Linear)
		{
			cacheNewRedDotStr = StoreManager.GetStore<JourneyStore>().GetJourneyRedDotNameByJourneyTaskId(item.journeyId, isNewRedDot: true);
		}
		int tabId = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(item.journeyId).tabId;
		bool flag = false;
		if (TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetInstance().HasKey(tabId))
		{
			flag = TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetData(tabId).isRequired == 1;
		}
		if (curTargetId == 4050402)
		{
			Debug.LogError($"4050402的New:{cacheNewRedDotStr}  {!AzurWorld.RedDotMgr.HaveNew(cacheNewRedDotStr)}");
		}
		m_mReddotNew.gameObject.SetActive(!AzurWorld.RedDotMgr.HaveNew(cacheNewRedDotStr) && !flag);
	}

	public void RefreshQiboBg()
	{
		if (_hasQiboItemId > 0)
		{
			StoreManager.GetStore<JourneyStore>().GetQiboSelectedResult(_hasQiboItemId, 0, out var hasQibo, out var texPath);
			if (hasQibo && !string.IsNullOrEmpty(texPath))
			{
				m_imgQibo.Value = texPath;
			}
		}
	}

	public string TryGetMarkNew()
	{
		if (cacheNewRedDotStr != null)
		{
			return cacheNewRedDotStr;
		}
		return string.Empty;
	}

	private void RemoveRedDots()
	{
		cacheNewRedDotStr = null;
	}

	public override void OnHide()
	{
		StopDropAnimation();
		base.OnHide();
	}

	public override void Destroy()
	{
		StopDropAnimation();
		base.Destroy();
	}

	public override void OnClose()
	{
		StopDropAnimation();
		base.OnClose();
		_hasQiboItemId = -1;
		m_listReward.Dispose();
		m_listLinearProgress.Dispose();
		m_btnReward.Remove = OnReward;
		m_btnOnClick.Remove = OnSelected;
		RemoveRedDots();
		m_cellButton.onSelected.RemoveListener(OnSelectCell);
		m_cellButton.onDeselected.RemoveListener(OnDeselectCell);
		m_btnSelect.onSelected.RemoveListener(OnSelectCell);
		m_btnSelect.onDeselected.RemoveListener(OnDeselectCell);
		m_cellStarJourneyTarget.onSelected.RemoveListener(OnSelectCell);
		m_cellStarJourneyTarget.onDeselected.RemoveListener(OnDeselectCell);
	}

	private void OnSelectCell()
	{
		if ((bool)navigationBinding)
		{
			navigationBinding.enabled = true;
		}
		if ((bool)inputActionBinding)
		{
			inputActionBinding.enabled = true;
		}
	}

	private void OnDeselectCell()
	{
		if (!UIPageAreaStateMachine.instance.isPushing)
		{
			if ((bool)navigationBinding)
			{
				navigationBinding.enabled = false;
			}
			if ((bool)inputActionBinding)
			{
				inputActionBinding.enabled = false;
			}
		}
	}

	private void ApplyState(CellStarJourneyTargetState state, int subCount = 0, int linearProgressCount = 0)
	{
		if (!s_visibleConfigMap.TryGetValue(state, out var value))
		{
			MJLog.LogError("CellStarJourneyTarget ApplyState 找不到配置: {0}", ELogModule.Journey);
			return;
		}
		_visibleConfig.IsParallelMain = value.IsParallelMain;
		_visibleConfig.IsParallelSub = value.IsParallelSub;
		_visibleConfig.IsLinearSub = value.IsLinearSub;
		_visibleConfig.IsRewarding = value.IsRewarding;
		_visibleConfig.IsCompleted = value.IsCompleted;
		_visibleConfig.IsExecuting = value.IsExecuting;
		_visibleConfig.ShowLinearProgress = value.ShowLinearProgress && linearProgressCount > 1;
		_visibleConfig.ShowParallelBlock = value.ShowParallelBlock;
		_visibleConfig.ShowRewardButton = value.ShowRewardButton;
		_visibleConfig.subCellCount = subCount;
		ApplyVisualState(_visibleConfig);
		ApplyTextState(_visibleConfig);
		ApplyLayoutState(_visibleConfig);
		ApplyBgState(_visibleConfig);
		ApplyProgressState(_visibleConfig);
		InitVXState();
	}

	private void ApplyVisualState(VisibleConfig config)
	{
		ApplyVisibility(config);
		ApplyTitleVisual(config);
		ApplyLineDecoration(config);
		ApplyRecommendVisual(config);
		ApplyTraceVisual(config);
		ApplyBackgroundVisual(config);
		ApplyParallelHeaderVisual(config);
	}

	private void ApplyVisibility(VisibleConfig config)
	{
		m_blockParraleBlock.Value = config.ShowParallelBlock;
		m_objReward.Value = config.ShowRewardButton;
		m_cellStarJourneyTarget.SetShouldBeManaged(!m_objReward.Value);
		m_btnSelectActive.Value = !m_objReward.Value && !m_interactable.Value;
		m_objLinearProgress.Value = config.ShowLinearProgress;
		bool value = config.IsLinearSub || config.IsParallelSub;
		m_objLinearAndSub1.Value = value;
		m_objLinearAndSub2.Value = value;
		m_objParraleMain1.Value = config.IsParallelMain;
		m_objParraleMain2.Value = config.IsParallelMain;
		float value2 = (config.IsCompleted ? 0.5f : 1f);
		m_alphaTitleInfos.Value = value2;
		m_alphaVerDesc.Value = value2;
		m_alphaTop.Value = value2;
		m_alphaHorMain.Value = value2;
	}

	private void ApplyTitleVisual(VisibleConfig config)
	{
		m_objImgTitleComplete.Value = config.IsCompleted;
		m_objImgTitleTrace.Value = config.IsTracing;
		m_objImgTitleNormal.Value = !config.IsTracing;
		m_colorTxtTaskTitleNormal.Value = (config.IsNecessary ? necessaryTitleColor : unnecessaryTitleColor);
	}

	private void ApplyLineDecoration(VisibleConfig config)
	{
		if (config.IsParallelMain)
		{
			if (config.IsNecessary && !config.IsCompleted)
			{
				m_colorImgBgLeftLine.Value = left_parallelMainYellowColor;
			}
			else
			{
				m_colorImgBgLeftLine.Value = left_parallelMainRewardAndWhiteColor;
			}
		}
		else if (config.IsRewarding)
		{
			m_colorImgBgLeftLine.Value = left_RewardColor;
		}
		else
		{
			m_colorImgBgLeftLine.Value = left_WhiteAndYellowBgColor;
		}
		if (config.IsParallelMain)
		{
			if (config.IsRewarding)
			{
				m_colorImgBgRightLine.Value = right_RewardColor;
			}
			else
			{
				m_colorImgBgRightLine.Value = right_parallelMainWhiteAndYellowColor;
			}
		}
		else if (config.IsRewarding)
		{
			m_colorImgBgRightLine.Value = right_RewardColor;
		}
		else
		{
			m_colorImgBgRightLine.Value = right_WhiteAndYellowBgColor;
		}
		if (config.IsParallelSub)
		{
			m_rectImgBgRightLine.anchoredPosition = new Vector2(imgBgRightLineSubPositionX, m_rectImgBgRightLine.anchoredPosition.y);
			m_rectRewardList.anchoredPosition = new Vector2(rewardListSubPositionX, m_rectRewardList.anchoredPosition.y);
		}
		else
		{
			m_rectImgBgRightLine.anchoredPosition = new Vector2(imgBgRightLineNormalPositionX, m_rectImgBgRightLine.anchoredPosition.y);
			m_rectRewardList.anchoredPosition = new Vector2(rewardListNormalPositionX, m_rectRewardList.anchoredPosition.y);
		}
	}

	private void ApplyRecommendVisual(VisibleConfig config)
	{
		m_objImgRecommand.Value = (config.IsRecommend && !config.IsBeginner) || (config.IsNecessary && !config.IsParallelSub);
		m_objImgRecommandNormal.Value = !config.IsNecessary && !config.IsBeginner;
		m_objImgRecommandNecessary.Value = config.IsNecessary && !config.IsParallelSub;
	}

	private void ApplyTraceVisual(VisibleConfig config)
	{
		m_objImgTrace.Value = config.IsTracing;
	}

	private void ApplyBackgroundVisual(VisibleConfig config)
	{
		m_objBgYellow.Value = config.IsNecessary && (config.IsParallelMain || config.IsLinearSub) && !config.IsCompleted;
		m_objBgWhite.Value = !m_objBgYellow.Value;
		m_objCompleteMask1Ne.Value = config.IsCompleted;
		m_objBgRewardNe.Value = config.IsRewarding;
		m_objBgSelectNe.Value = config.IsSelected;
		m_objCompleteMask1Unne.Value = config.IsCompleted;
		m_objBgRewardUnne.Value = config.IsRewarding;
		m_objBgSelectUnne.Value = config.IsSelected;
		m_objCompleteMask2.Value = config.IsCompleted;
	}

	private void ApplyParallelHeaderVisual(VisibleConfig config)
	{
		m_objImgIconPa.Value = !config.IsRecommend && !config.IsNecessary;
		m_objImgRecommandPa.Value = config.IsRecommend || config.IsNecessary;
		m_leTaskInfos.minWidth = GetParallelHeaderWidth(config);
	}

	private void ApplyTextState(VisibleConfig config)
	{
		ApplyTaskDescription(config);
	}

	private void ApplyTaskDescription(VisibleConfig config)
	{
		string text = BuildProgressText(config);
		m_txtTaskDesc.Value = descCache + text;
		m_txtTaskProgressMain.Value = text;
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectTxtTaskDesc);
		if (m_rectTxtTaskDesc.rect.height > singleRowMaxHeight)
		{
			m_rectVerDesc.anchoredPosition = new Vector2(m_rectVerDesc.anchoredPosition.x, verDescTwicePositionY);
			m_verDesc.spacing = verDescTwiceSpacing;
			if (!config.ShowLinearProgress)
			{
				m_verDesc.padding = noshowLinearTwicePadding;
			}
			else
			{
				m_verDesc.padding = showLinearPadding;
			}
		}
		else
		{
			m_rectVerDesc.anchoredPosition = new Vector2(m_rectVerDesc.anchoredPosition.x, verDescSinglePositionY);
			m_verDesc.spacing = verDescSingleSpacing;
			if (!config.ShowLinearProgress)
			{
				m_verDesc.padding = noshowLinearSinglePadding;
			}
			else
			{
				m_verDesc.padding = showLinearPadding;
			}
		}
		m_colorTaskDesc.Value = GetTaskDescColor(config);
	}

	private string BuildProgressText(VisibleConfig config)
	{
		if (!config.IsParallelMain && config.IsRewarding)
		{
			return BuildPlainDescProgressText2();
		}
		if (!config.IsParallelMain)
		{
			return BuildPlainDescProgressText();
		}
		if (progressCurCache > 0 && config.IsParallelMain)
		{
			return BuildHighlightProgressText();
		}
		return BuildPlainProgressText();
	}

	private string BuildPlainDescProgressText2()
	{
		return StringTool.Format(" ({1}/{2})", richNormalProgressColor, progressCurCache, progressMaxCache);
	}

	private string BuildPlainDescProgressText()
	{
		return StringTool.Format("<color={0}> ({1}/{2})</color>", richNormalProgressColor, progressCurCache, progressMaxCache);
	}

	private string BuildPlainProgressText()
	{
		return StringTool.Format("{0}/{1}", progressCurCache, progressMaxCache);
	}

	private string BuildHighlightProgressText()
	{
		return StringTool.Format("<color={0}>{1}</color>/{2}", richNormalProgressColor, progressCurCache, progressMaxCache);
	}

	private Color GetTaskDescColor(VisibleConfig config)
	{
		if (!config.IsRewarding)
		{
			return descNormalColor;
		}
		return descRewardColor;
	}

	private void ApplyLayoutState(VisibleConfig config)
	{
		ApplyRootLayout(config);
		ApplyTaskInfoLayout(config);
		ApplyTaskDescLayout(config);
	}

	private void ApplyRootLayout(VisibleConfig config)
	{
		switch (config.LengthSytle)
		{
		case ELengthStyle.Long:
			m_leRoot.preferredWidth = longWidth;
			m_offsetHeight.anchoredPosition = new Vector2(0f, mainHeight);
			break;
		case ELengthStyle.LongSub:
			m_leRoot.preferredWidth = longSubWidth;
			m_offsetHeight.anchoredPosition = new Vector2(0f, longSubHeight);
			break;
		case ELengthStyle.NormalSub:
			m_leRoot.preferredWidth = normalSubWidth;
			m_offsetHeight.anchoredPosition = new Vector2(0f, subHeight);
			break;
		default:
			m_leRoot.preferredWidth = normalWidth;
			m_offsetHeight.anchoredPosition = new Vector2(0f, mainHeight);
			break;
		}
	}

	private void ApplyTaskInfoLayout(VisibleConfig config)
	{
		float taskInfoWidth = GetTaskInfoWidth(config.LengthSytle);
		m_rectTaskInfos.sizeDelta = new Vector2(taskInfoWidth, m_rectTaskInfos.sizeDelta.y);
	}

	private void ApplyTaskDescLayout(VisibleConfig config)
	{
		float taskDescWidth = GetTaskDescWidth(config.LengthSytle);
		m_rectTxtTaskDesc.sizeDelta = new Vector2(taskDescWidth, m_rectTxtTaskDesc.sizeDelta.y);
	}

	private float GetTaskInfoWidth(ELengthStyle lengthStyle)
	{
		return lengthStyle switch
		{
			ELengthStyle.Long => longParraleTaskInfoWidth, 
			_ => normalParraleTaskInfoWidth, 
		};
	}

	private float GetTaskDescWidth(ELengthStyle lengthStyle)
	{
		return lengthStyle switch
		{
			ELengthStyle.Long => longDescLength, 
			ELengthStyle.LongSub => longSubDescLength, 
			ELengthStyle.NormalSub => normalDescLength, 
			_ => normalDescLength, 
		};
	}

	private float GetParallelHeaderWidth(VisibleConfig config)
	{
		if (config.LengthSytle == ELengthStyle.Long || config.LengthSytle == ELengthStyle.LongSub)
		{
			if (!config.IsRecommend)
			{
				return longNoRecommendWidth;
			}
			return longRecommendWidth;
		}
		if (!config.IsRecommend)
		{
			return noRecommendWidth;
		}
		return RecommendWidth;
	}

	private void ApplyBgState(VisibleConfig config)
	{
		m_objSubBg.Value = config.subCellCount > 0;
		if (config.subCellCount > 0)
		{
			if (config.IsBeginner)
			{
				m_rectSubBg.sizeDelta = new Vector2(m_rectSubBg.sizeDelta.x, 169.4144f + (float)config.subCellCount * longSubBgHeight);
			}
			else
			{
				m_rectSubBg.sizeDelta = new Vector2(m_rectSubBg.sizeDelta.x, 169.4144f + (float)config.subCellCount * subBgHeight);
			}
		}
	}

	private void ApplyProgressState(VisibleConfig config)
	{
		ApplyProgressBar(config);
	}

	private void ApplyProgressBar(VisibleConfig config)
	{
		if (progressMaxCache <= 0)
		{
			m_rectProgress.anchoredPosition = Vector2.zero;
			return;
		}
		float num = 1f - Mathf.Clamp01((float)progressCurCache / (float)progressMaxCache);
		float width = m_rectProgressBg.rect.width;
		m_rectProgress.anchoredPosition = new Vector2((0f - num) * width, 0f);
	}

	private void RefreshRewardState(CellStarJourneyTargetState state)
	{
		CellIconCircle.STATE rewardCellState = GetRewardCellState(state);
		foreach (CellIconCircle item in m_listReward.ModuleTable)
		{
			item.RefreshState(rewardCellState);
		}
	}

	private CellIconCircle.STATE GetRewardCellState(CellStarJourneyTargetState state)
	{
		switch (state)
		{
		case CellStarJourneyTargetState.LinearReward:
		case CellStarJourneyTargetState.ParraleSubReward:
		case CellStarJourneyTargetState.ParraleReward:
			return CellIconCircle.STATE.CLAIMABLE;
		case CellStarJourneyTargetState.LinearComplete:
		case CellStarJourneyTargetState.ParraleSubComplete:
		case CellStarJourneyTargetState.ParraleComplete:
			return CellIconCircle.STATE.CLAIMED;
		default:
			return CellIconCircle.STATE.NORMAL;
		}
	}

	public void RefreshVXState()
	{
		ApplyVXState(_visibleConfig);
	}

	private void ApplyVXState(VisibleConfig config)
	{
		m_vxGainNew1.Value = config.IsRewarding && config.IsBeginner && (config.IsParallelMain || config.IsLinearSub);
		m_vxGainNew2.Value = config.IsRewarding && config.IsBeginner && config.IsParallelSub;
		m_vxGainNormal1.Value = config.IsRewarding && !config.IsBeginner && (config.IsParallelMain || config.IsLinearSub);
		m_vxGainNormal2.Value = config.IsRewarding && !config.IsBeginner && config.IsParallelSub;
	}

	private void InitVXState()
	{
		m_vxGainNew1.Value = false;
		m_vxGainNew2.Value = false;
		m_vxGainNormal1.Value = false;
		m_vxGainNormal2.Value = false;
	}

	private void ApplySpecialState(CellStarJourneyTargetState state)
	{
		switch (state)
		{
		case CellStarJourneyTargetState.LinearExecuting:
		case CellStarJourneyTargetState.LinearReward:
		case CellStarJourneyTargetState.LinearComplete:
		case CellStarJourneyTargetState.ParraleSubExecuting:
		case CellStarJourneyTargetState.ParraleSubReward:
		case CellStarJourneyTargetState.ParraleSubComplete:
		case CellStarJourneyTargetState.ParraleExecuting:
		case CellStarJourneyTargetState.ParraleReward:
		case CellStarJourneyTargetState.ParraleComplete:
			return;
		}
		MJLog.LogError("CellStarJourneyTarget ApplySpecialState 未处理状态: {0}", ELogModule.Journey);
	}

	public void RefreshSelectedState(bool isSelected)
	{
		if (isSelected != _visibleConfig.IsSelected)
		{
			if (_visibleConfig == null)
			{
				MJLog.LogError("CellStarJourneyTarget RefreshSelectedState _visibleConfig 为空", ELogModule.Journey);
				return;
			}
			_visibleConfig.IsSelected = isSelected;
			ApplyBackgroundVisual(_visibleConfig);
		}
	}
}
