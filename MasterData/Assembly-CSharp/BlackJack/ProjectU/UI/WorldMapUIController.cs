using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.ActivityCamp;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.UI.BackFlow;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WorldMapUIController : UIControllerBase
{
	private int m_lastActivityIntegrationEntryId;

	private int m_isBotGameAssistLogUser = int.MinValue;

	public bool m_isArrDown;

	private AdventureEventLstUIControl m_advevtLstCtrl;

	private NewEventTipUIController m_eventTipCtrl;

	private Transform m_campTipObj;

	public List<ShortCutBtn> mShortCutBtnList = new List<ShortCutBtn>();

	public MultiDropViewCtrl m_unchartMultiDropViewCtrl;

	public MultiDropViewCtrl m_riftMultiDropViewCtrl;

	public Action ActionOnActivityEntryBtnClick;

	private ButtonEx m_activityIntegrationEntryBtn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./MapRoot", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mapRoot;

	[AutoBind("./MapRoot/ScenarioDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_scenarioDummy;

	[AutoBind("./MapRoot/Margin/LeftButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftButtonGroup;

	[AutoBind("./MapRoot/Margin/LeftButtonGroup/UpGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_upGroup;

	[AutoBind("./MapRoot/Margin/LeftButtonGroup/UpGroup/DailyTaskButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_dailyTaskButton;

	[AutoBind("./MapRoot/Margin/LeftButtonGroup/UpGroup/ChatButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_chatButton;

	[AutoBind("./MapRoot/Margin/LeftButtonGroup/UpGroup/FriendButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_friendButton;

	[AutoBind("./MapRoot/Margin/LeftButtonGroup/UpGroup/MailButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_mailButton;

	[AutoBind("./MapRoot/Margin/LeftButtonGroup/UpGroup/OperateActivityButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_operateActivityButton;

	[AutoBind("./MapRoot/Margin/LeftButtonGroup/UpGroup/ArrowDownButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_arrowDownButton;

	[AutoBind("./MapRoot/Margin/LeftButtonGroup/UpGroup/ArrowUpButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_arrowUpButton;

	[AutoBind("./MapRoot/Margin/LeftButtonGroup/UpGroup/ArrowDownButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_arrowDownRedMark;

	[AutoBind("./MapRoot/Margin/LeftButtonGroup/UpGroup/ArrowUpButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_arrowUpRedMark;

	[AutoBind("./MapRoot/Margin/LeftButtonGroup/UpGroup/LeaderboardButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_rankingListButton;

	[AutoBind("./MapRoot/Margin/LeftButtonGroup/UpGroup/BattleReportButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_battleReportButton;

	[AutoBind("./MapRoot/Margin/LeftButtonGroup/UpGroup/InformationButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_webInfoButton;

	[AutoBind("./MapRoot/OpenAniButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_testButton;

	[AutoBind("./MapRoot/PositionButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_resetButton;

	[AutoBind("./MapRoot/PlayerInfoPanel/FramePattern1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_framePattern1;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/ActivityButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_activityButton;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/CustomerServiceButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_customerServiceButton;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/BackFlowButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backFlowButton;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/ReturnEventButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_longTimeBackFlowButton;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/Information", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_chasmButton;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/XianJianButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_xianjianButton;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/XianJianButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_xianjianRed;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/DiTingZhuiJiButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_xuanyuanjianButton;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/BattlePassButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_battlePassButton;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/XuanYuanSwordButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_xuanYuanSwordButton;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/YunShan", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_yuanShanActivityButton;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/ManHuangButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_souShenActivityButton;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/ManHuangButton/NewTag", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_souShenActivityButtonNewChapterTag;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/FreshLevelButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_freshLevelButton;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/FreshLevelButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_freshLevelRed;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/YouJueHunLunButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_buddhaButton;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/YouJueHunLunButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buddhaRed;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/XianJianButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_xianJianredMark;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/GodWeaponButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_goldweaponButton;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/SpeedGrowButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_speedGrowButton;

	[AutoBind("./MapRoot/Margin/MainButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_mainButton;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/BaoQingTianButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_baoQingTianButton;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/BossChallengeButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bossChallengeButton;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/3CButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_3cPreHeatBtn;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/SBSectButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_sbSectBtn;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/Doujiangmixin", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_douJiangBtn;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/ShenYunButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_shenYunBtn;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/ShenYunButton/RedMark", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_shenYunBtnRedMark;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/XunTianJiButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_xunTianJiBtn;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/QuHaiButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_quHaiJiBtn;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/DianCangUnrealSea", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_dianCangUnrealSeaBtn;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/SouShenPvPButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_souShenPvPBtn;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/ShenQueButton", AutoBindAttribute.InitState.NotInit, true)]
	public Button m_shenQueBtn;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/XiYouButton", AutoBindAttribute.InitState.Inactive, true)]
	public Button m_xiyouBtn;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/QingSheButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_qingSheButton;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/SurveyButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_surveyButton;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/SurveyButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_surveyButtonRedMark;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/PriviledgeButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_priviledgeButton;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/TianDiButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_TianDiZhanJiButton;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/QuShuiLiuShangButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_QuShuiLiuShangButton;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/QuShuiLiuShangButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_QuShuiLiuShangRedMark;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/JieyougeButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_lostRewardRetrievalButton;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/JieyougeButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lostRewardRetrievalRedPoint;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/FuYunZhaoLuButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_fuYunZhaoLuActivityButton;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/YunNiButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_yunNiButton;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/YunNiButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_yunNiRedPoint;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/JiuRuCompanionButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_jiuRuCompanionButton;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/JiuRuCompanionButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_jiuRuCompanionRedPoint;

	[AutoBind("./MapRoot/PlayerInfoPanel/NewPlayer", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_newPlayer;

	[AutoBind("./MapRoot/PlayerInfoPanel/NewPlayer/CharImage/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_playerHeadImage;

	[AutoBind("./MapRoot/PlayerInfoPanel/NewPlayer/CharImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_headFrameDummy;

	[AutoBind("./MapRoot/PlayerInfoPanel/NewPlayer/ImageQuality", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageQuality;

	[AutoBind("./MapRoot/PlayerInfoPanel/NewPlayer/LevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./MapRoot/PlayerInfoPanel/NewPlayer/LevelGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_levelBar;

	[AutoBind("./MapRoot/PlayerInfoPanel", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_playerHeadButton;

	[AutoBind("./MapRoot/PlayerInfoPanel/ExpImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_playerHeadExpImage;

	[AutoBind("./MapRoot/DiaryButton/BookCourtButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_diaryButton;

	[AutoBind("./MapRoot/DiaryButton/BookCourtButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_diaryUIState;

	[AutoBind("./MapRoot/DiaryButton/BookCourtButton/Spring2024", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spring2024Dummy;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/FaBaoButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_faBaoLimitOpenButton;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/FaBaoButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_faBaoLimitOpenRedMark;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/DoubleRechargeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_activityDoubleRechargeBtn;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/DoubleRechargeButton/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_activityDoubleRechargeRemainTime;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/DoubleRechargeButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_activityDoubleRedPoint;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/BotGameAssist", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_botGameAssistButton;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/BotGameAssist/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_botGameAssistBtnRed;

	[AutoBind("./MapRoot/PlayerInfoPanel/ActivityButtonGroup/BotGameAssist/BubbleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_botGameAssistLogBtn;

	[AutoBind("./MapRoot/UIHideButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_arrowButton;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/HeroButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn_hero;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/HeroButton/CanSummonTag", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_canSummonTag;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/BagButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn_bag;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/BagButton/LimitTime", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bagBtnState;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/SummonButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn_summon;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/StoreButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn_store;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/GuildButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_guildButton;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/GuildButton/SaoDangButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_guildDynamicSaoBtn;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/FettersButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn_destiny;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/M&RButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn_shz;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/M&RButton", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_btn_shz_redmark;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/M&RButton/MoveTag", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_yidongTag;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/M&RButton/MoveTag/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_yidongText;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/WangDingButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn_compose;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/WangDingButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_composeRedMark;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/ActivityDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_activityIntegrationEntryDummy;

	public Transform m_activityDummyRedPoint;

	[AutoBind("./MapRoot/Margin/RightButtonGroup/RiftButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_timeRiftBtn;

	[AutoBind("./MapRoot/Margin/RightButtonGroup/RiftButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_timeRiftRedMark;

	[AutoBind("./MapRoot/Margin/RightButtonGroup/RiftButton/DoubleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_timeRiftDoubleGroup;

	[AutoBind("./MapRoot/Margin/RightButtonGroup/EventButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_advevtBtn;

	[AutoBind("./MapRoot/Margin/RightButtonGroup/UnchartedButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_unchartedBtn;

	[AutoBind("./MapRoot/Margin/RightButtonGroup/UnchartedButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_unchartedBtnRedMark;

	[AutoBind("./MapRoot/Margin/RightButtonGroup/UnchartedButton/DoubleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_unchartDoubleGroup;

	[AutoBind("./MapRoot/Margin/RightButtonGroup/ArenaButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_arenaButton;

	[AutoBind("./MapRoot/Margin/RightButtonGroup/ArenaButton", AutoBindAttribute.InitState.NotInit, false)]
	public ArenaEntryRedPointComponent m_arenaRedPoint;

	[AutoBind("./MapRoot/Margin/RightButtonGroup/ArenaButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_arenaTxt;

	[AutoBind("./MapRoot/Margin/RightButtonGroup/ArenaButton/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_topArenaTxt;

	[AutoBind("./MapRoot/Margin/RightButtonGroup/ArenaButton/LimitTime", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_countDownTag;

	[AutoBind("./MapRoot/Margin/RightButtonGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rightBgImage;

	[AutoBind("./MapRoot/Margin/RightButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightGroup;

	[AutoBind("./MapRoot/Margin/RightButtonGroup/OldArea", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_jianghuButton;

	[AutoBind("./MapRoot/ChapterPanel", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_curScenarioButton;

	[AutoBind("./MapRoot/ChapterPanel/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_curScenarioText;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/GoWorldMapButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_goWorldMapButton;

	[AutoBind("./MapRoot/Margin/CampButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_campButton;

	[AutoBind("./MapRoot/Margin/CampButton/CampTips", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_campTipsRoot;

	[AutoBind("./MapRoot/WpEvent", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_wpEventRoot;

	[AutoBind("./MapRoot/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_changeCtrl;

	[AutoBind("./MapRoot/ChangeButton/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_changeButton;

	[AutoBind("./MapRoot/SpringFestival", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goSprintEntry;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/HomeButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_homeButton;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/HomeButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_homeRedMark;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/OldWorldButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_oldWorldButton;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/OldWorldButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_oldWorldRedMark;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/HomeButton/HuaJingXianLingButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_huaJingXianLingButton;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/HomeButton/HuaJingXianLingButton/FullState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_huaJingXianLingCtrl;

	[AutoBind("./MapRoot/UnderButtonGroup/ButtonGroup/HomeButton/HuaJingXianLingButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_huaJingXianRedMark;

	[AutoBind("./MapRoot/EraButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_eraObj;

	[AutoBind("./MapRoot/EraButton/EraButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_eraButton;

	[AutoBind("./MapRoot/EraButton/EraButton/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_eraText;

	public WorldUIShowState WorldUIShowState { get; private set; }

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitializeAdventureUI();
		InitEnterScenarioUI();
		m_customerServiceButton.SetActiveSafely(_1: false);
		mShortCutBtnList = GetComponentsInChildren<ShortCutBtn>(includeInactive: true).ToList();
		m_unchartMultiDropViewCtrl = GameObjectUtility.AddControllerToGameObject<MultiDropViewCtrl>(m_unchartDoubleGroup);
		m_riftMultiDropViewCtrl = GameObjectUtility.AddControllerToGameObject<MultiDropViewCtrl>(m_timeRiftDoubleGroup);
	}

	public UIProcess CreateWorldShowState(WorldUIShowState _1, bool _1 = false, bool _1 = false)
	{
		string text = "WorldMap";
		switch (_1)
		{
		case WorldUIShowState.WorldMap:
			text = "WorldMap";
			break;
		case WorldUIShowState.Camp:
			text = "Camp";
			break;
		case WorldUIShowState.WorldMapOut:
			text = "WorldMapOut";
			break;
		case WorldUIShowState.WorldMapIn:
			text = ((!CampMapTask.IsActive) ? "WorldMapIn" : "Camp");
			break;
		}
		WorldUIShowState = _1;
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, text, _1, _1);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	private void InitializeAdventureUI()
	{
		GameObject assetInContainer = GetAssetInContainer<GameObject>("WorldEventListUI");
		if (assetInContainer != null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(assetInContainer);
			gameObject.transform.SetParent(m_wpEventRoot, worldPositionStays: false);
			m_advevtLstCtrl = GameObjectUtility.AddControllerToGameObject<AdventureEventLstUIControl>(gameObject);
			m_advevtLstCtrl.SetButtonClickListener("m_backButton", CloseAdventureLstUI);
			gameObject.SetActiveSafely(_1: false);
		}
	}

	private void CloseAdventureLstUI(UIControllerBase _1)
	{
		CommonUtility.FireWorldMapEnterEnd();
		m_advevtLstCtrl.Hide();
	}

	public void UpdateWayPointEvent()
	{
		int num = m_playerContext.GamePlayer._0024LDD();
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(num);
		bool flag = m_playerContext.GamePlayer._0024dWD(ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_MirrorWayPointEventId1));
		bool flag2 = m_playerContext.GamePlayer._0024dWD(ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_MirrorWayPointEventId2));
		bool flag3 = m_playerContext.GamePlayer._0024dWD(ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_Mirror2WayPointEventId1));
		bool flag4 = m_playerContext.GamePlayer._0024dWD(ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_Mirror2WayPointEventId2));
		if (configDataWayPointChapterInfo != null)
		{
			string text = ConfigDataUtils._0024MGb(configDataWayPointChapterInfo.NameStrKey) + " " + ConfigDataUtils._0024MGb(configDataWayPointChapterInfo.DescStrKey);
			List<ConfigDataWayPointEventInfo> events = configDataWayPointChapterInfo.Events;
			List<ConfigDataWayPointEventInfo> list = events.FindAll((ConfigDataWayPointEventInfo configDataWayPointEventInfo) => m_playerContext.GamePlayer._0024dWD(configDataWayPointEventInfo.ID));
			text = text + " (" + list.Count + "/" + events.Count + ")";
			m_curScenarioText.text = text;
		}
		else if (!flag || !flag2)
		{
			m_curScenarioText.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_MirrorTip1);
		}
		else if ((!flag3 || !flag4) && m_playerContext.GamePlayer._0024cLD(30))
		{
			m_curScenarioText.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_MirrorTip2);
		}
		else
		{
			m_curScenarioText.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_CompleteScenario);
		}
	}

	public void UpdatePlayerInfo()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			string text = projectUPlayerContext.GamePlayer._0024uiD().ToString();
			m_levelText.text = text;
			UIUtility.SetSelfPlayerHeadIcon(projectUPlayerContext.GamePlayer._0024wiD(), m_playerHeadImage, m_imageQuality, m_headFrameDummy.transform);
			string text2 = (CampMapTask.IsActive ? "4th" : "NoneBrown");
			m_newPlayer.SetToUIStateExtra((projectUPlayerContext.GamePlayer._0024xiD() != 1) ? "NormalFrame" : text2);
			if (FestivalUtility.IsOpen() && projectUPlayerContext.GamePlayer._0024xiD() == 1)
			{
				m_newPlayer.SetToUIStateExtra("Spring2024");
			}
			int num = projectUPlayerContext.GamePlayer._0024viD();
			int num2 = ((projectUPlayerContext.GamePlayer._0024ViD() > 0) ? projectUPlayerContext.GamePlayer._0024ViD() : 0);
			float fillAmount = (float)num / (float)num2;
			m_levelBar.fillAmount = fillAmount;
		}
	}

	public void ShowAdventureEvtList()
	{
		if (m_playerContext.GamePlayer._0024ODD().Count == 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_NoAdventureEvent);
		}
		else
		{
			m_advevtLstCtrl.Show();
		}
	}

	public void UpdateAdventureEvtList()
	{
		if (!OldWorldClassicUtil.OldWorldClassicOpen)
		{
			if (m_advevtLstCtrl != null && m_advevtLstCtrl.gameObject.activeSelf)
			{
				m_advevtLstCtrl.UpdateView();
			}
			RedPointComponent component = m_advevtBtn.GetComponent<RedPointComponent>();
			if (component != null)
			{
				component._0024Fpb();
			}
		}
	}

	public void SetBelongTask(UITask _1)
	{
		for (int i = 0; i < mShortCutBtnList.Count; i++)
		{
			mShortCutBtnList.get_Item(i).BelongTask = _1;
		}
	}

	public void UpdateAllRedPoint(bool _1 = false)
	{
		if (m_playerContext.GamePlayer._0024qXD())
		{
			m_activityButton.SetActiveSafely(_1: false);
		}
		DestinyUIUtility.UpdateAllRedPoint();
		FreshActivityUITask.UpdateFreshActivityRedPoint();
		if (WorldMapTask.Instance() != null)
		{
			Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_ADVEVENT, AdventureEventSweepUtils.UsedRandomEventCnt());
		}
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_CHAT_PRIVATE, m_playerContext.GetNewMessagePlayerCount(ChatChannelType.Wisper));
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_GUILDCHAT_GUILD, m_playerContext.GamePlayer._0024jUd(ChatChannelType.Guild));
		UpdateDailyMissionRedPoint();
		UpdateMailRed();
		UpdateFriendRedPoint();
		m_btn_shz_redmark._0024Fpb();
		UpdateCharacterRedPoint(_1);
		UpdateUnchartRedPoint();
		ChasmUIUtil.UpdateRedPoint();
		UpdateGuildRedPoint();
		OperateActivityUIUtil.UpdateRedPoint();
		OperateBackFlowUtil.UpdateRedPoint();
		UpdateWebInfoBtn();
		UpdateComposeRedPoint();
		SelectCardUITask.UpdateRedPoint();
		UpdateCampDiaryRedPointAndState();
		BagUtilty.UpdateRedPoint();
		UpdateCampTipRed();
		m_arenaRedPoint.UpdateRedPoint();
		Singleton<EventManager>.Instance._0024vNb(EventID.WorldMap_UpdateRedPoint);
		UpdateStoreRedPoint();
		UpdatePriviledgeBtnState();
		MiniGameShiLiPoHelper.UpdateXianJianShiLiPoChallengeRedPoint();
		OldRegionUtils.UpdateOldRegionRedPoint();
		UpdateUpAndDownBtnRedPoint();
		UpdateBattleReportRedPoint();
		HomeUtility.UpdateHomeRedPoint();
		MidAutumnActivityUtils.UpdateRedPoint(MidAutumnActivityVersion.OB33);
		NewBossChallengeUtils.UpdateRedPoint();
		RedPointComponent component = m_bossChallengeButton.GetComponent<RedPointComponent>();
		if (component != null)
		{
			component._0024Fpb();
		}
		UpdateJiangHuRedMark();
		GreenSnakeUtils.UpdateRedPoint();
		TianDiZhanJiUtils.UpdateRedPoint();
		BaoQTUtilty.UpdateRedPoint();
		UpdateAllMultiDropMarks();
		OperateLongTimeBackFlowUITask.UpdateRedPoint();
		GaoHuangJunUtils.UpdateRedPoint();
		SBSectHomeUIUtil.UpdateRedMark();
		AppointUtils.UpdateRedPoint();
		XiYouUtils.UpdateRedPoint();
		UpdateHomeBtn();
		RiftReviewUtils.UpdateRedPoint();
		ULRCollectUtils.UpdateRedPoint();
		UpdateActiveEntryDummyRedPoitn();
		PlayerRedPointSettingComponent.RefreashSettingRedPoint();
		UpdateBotGameAssistLogRedPoint();
		UpdateOldWorldRedPoint();
	}

	public void OnEnterWorldUIStateEnd()
	{
		UpdateCampTipRed();
		ShowCampTip();
		UpdateHomeBtn();
	}

	public void UpdateAllMultiDropMarks()
	{
		UpdateUnchartMultiDropMark();
		UpdateRiftMultiDropMark();
	}

	private void UpdateBattleReportRedPoint()
	{
		if (GameStaticVar.gamePlayer._0024UjD()._0024skb(RedPointType.RedPointType_Report))
		{
			BattleReportWallUtil.IsShowBattleReportRedPoint((bool flag) =>
			{
				Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_BATTLEREPORTWALL, flag ? 1 : 0);
			});
		}
	}

	private void UpdateDailyMissionRedPoint()
	{
		MissionUITask.UpdateRedPoint();
		m_dailyTaskButton.GetComponent<RedPointComponent>()._0024Fpb();
	}

	private void UpdateMailRed()
	{
		List<Mail> list = m_playerContext.GamePlayer._0024fxD();
		int num = 0;
		foreach (Mail item in list)
		{
			if (!item._0024ljb() && item._0024QHd())
			{
				num++;
				break;
			}
			if (item.SendTime > LocalUserConfig.Instance.Data.MailEnterTime && !item._0024mjb())
			{
				num++;
				break;
			}
		}
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_MAIL, num);
		m_mailButton.GetComponent<RedPointComponent>()._0024Fpb();
	}

	public void ShowCampTip()
	{
		if (m_campButton != null)
		{
			m_campButton.GetComponent<RedPointComponent>()._0024Fpb();
		}
		if (!(m_campTipObj != null))
		{
			return;
		}
		CommonUIStateController uiState = m_campTipObj.GetComponent<CommonUIStateController>();
		if (uiState != null)
		{
			uiState.SetToUIStateExtra("Show", _1: false, _1: true, delegate
			{
				uiState.SetToUIStateExtra("Standby");
			});
		}
		else
		{
			m_campTipObj.SetActiveSafely(_1: true);
		}
	}

	public void UpdateCampDiaryRedPointAndState()
	{
		CampDiaryUtils.UpdateRedPoint();
		if (m_diaryButton.GetComponent<RedPointComponent>() != null)
		{
			m_diaryButton.GetComponent<RedPointComponent>()._0024Fpb();
		}
		int  = 0;
		if (m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_Diary, out ) && CampMapTask.IsActive)
		{
			bool flag = UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_BambooRoom, _1: false) || UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ShareBook, _1: false) || UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_YiJianLu, _1: false);
			m_diaryUIState.SetToUIStateExtra(flag ? "BookCourt" : "Daliy");
			m_spring2024Dummy.SetActiveSafely(FestivalUtility.IsOpen());
		}
	}

	public void UpdateRiftMultiDropMark()
	{
		if (m_riftMultiDropViewCtrl != null)
		{
			bool item = MultiDropUIHelper.HasAnyRiftMultiDrop().Item1;
			m_riftMultiDropViewCtrl.SetActive(item);
		}
	}

	private void UpdateGuildRedPoint()
	{
		GuildUIRedPoint.UpdateRedPoint();
		UIUtility.RefreshRedComp(m_guildButton.gameObject);
	}

	public void UpdateUnchartRedPoint()
	{
		bool flag = GameStaticVar.gamePlayer._0024UjD()._0024skb(RedPointType.RedPointType_UnnormalStory);
		m_unchartedBtnRedMark.SetActiveSafely(UnchartedUIUtility.NeedShowRootRedMark() & flag);
	}

	public void UpdateUnchartMultiDropMark()
	{
		if (m_unchartMultiDropViewCtrl != null)
		{
			bool item = MultiDropUIHelper.HasAnyUnchartMultiDrop().Item1;
			m_unchartMultiDropViewCtrl.SetActive(item);
		}
	}

	private void UpdateStoreRedPoint()
	{
		StoreUITask.UpdateRedPoint();
		UIUtility.RefreshRedComp(m_btn_store.gameObject);
	}

	private void UpdateCampTipRed()
	{
		m_campTipObj = null;
		if (m_campTipsRoot != null)
		{
			bool  = false;
			bool _2 = false;
			DialogueShowTypeEnum tipType = CampMapTask.GetTipType(ref , ref _2);
			for (int i = 0; i < m_campTipsRoot.transform.childCount; i++)
			{
				m_campTipsRoot.transform.GetChild(i).SetActiveSafely(_1: false);
			}
			Transform campTipObj = null;
			switch (tipType)
			{
			case DialogueShowTypeEnum.DialogueShowTypeEnum_Master:
				campTipObj = m_campTipsRoot.transform.Find("Master");
				break;
			case DialogueShowTypeEnum.DialogueShowTypeEnum_Branch:
				campTipObj = m_campTipsRoot.transform.Find("Branch");
				break;
			default:
				if ()
				{
					campTipObj = m_campTipsRoot.transform.Find("Food");
					break;
				}
				if (_2)
				{
					campTipObj = m_campTipsRoot.transform.Find("Shrine_1");
					break;
				}
				switch (tipType)
				{
				case DialogueShowTypeEnum.DialogueShowTypeEnum_Think:
					campTipObj = m_campTipsRoot.transform.Find("Think");
					break;
				case DialogueShowTypeEnum.DialogueShowTypeEnum_Ask:
					campTipObj = m_campTipsRoot.transform.Find("Ask");
					break;
				case DialogueShowTypeEnum.DialogueShowTypeEnum_Chat:
					campTipObj = m_campTipsRoot.transform.Find("Chat");
					break;
				}
				break;
			}
			m_campTipObj = campTipObj;
		}
		if (m_campTipObj == null)
		{
			if ((Singleton<RedPointSystem>.Instance._0024Ppb(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_DELEGATE)) > 0 && m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_DelegateMission, out var _3)) || (Singleton<RedPointSystem>.Instance._0024Ppb(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_COMPOSE)) > 0 && m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_ItemCompose, out _3)) || (Singleton<RedPointSystem>.Instance._0024Ppb(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_DESTINY)) > 0 && m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_CharacterStargazingUI, out _3)) || Singleton<RedPointSystem>.Instance._0024Ppb(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL)) > 0 || (Singleton<RedPointSystem>.Instance._0024Ppb(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_DIARY)) > 0 && m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_Diary, out _3)) || (Singleton<RedPointSystem>.Instance._0024Ppb(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_STORE)) > 0 && m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_FixedStore, out _3)) || (Singleton<RedPointSystem>.Instance._0024Ppb(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_SELECTCARD)) > 0 && m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_CharacterSelect, out _3)) || (Singleton<RedPointSystem>.Instance._0024Ppb(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_GUILDNEW)) > 0 && m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_Guild, out _3)) || Singleton<RedPointSystem>.Instance._0024Ppb(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_BAG)) > 0 || Singleton<RedPointSystem>.Instance._0024Ppb(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_OLDWORLDCLASSIC)) > 0)
			{
				Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_ENTERCAMP, 1);
			}
			else
			{
				Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_ENTERCAMP, 0);
			}
		}
		else
		{
			Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_ENTERCAMP, 0);
		}
	}

	public void UpdateComposeRedPoint()
	{
		ComposeUtils.UpdateComposeWorldRedPoint();
		if (m_btn_compose.GetComponent<RedPointComponent>() != null)
		{
			m_btn_compose.GetComponent<RedPointComponent>()._0024Fpb();
			int num = Singleton<RedPointSystem>.Instance._0024qpb(RedPointSystem.E_UIList.E_MAIN_COMPOSE_SELECTRECIPE);
			int num2 = Singleton<RedPointSystem>.Instance._0024qpb(RedPointSystem.E_UIList.E_MAIN_COMPOSE_LIANHUA_RECEIPT);
			int num3 = Singleton<RedPointSystem>.Instance._0024qpb(RedPointSystem.E_UIList.E_MAIN_COMPOSE_LIANHUA_Speical);
			if (num + (num2 + num3) == 0)
			{
				m_composeRedMark.SetActiveSafely(_1: false);
			}
		}
	}

	private void UpdateCharacterRedPoint(bool _1 = false)
	{
		CharacterUtil.InitCharGameFuncSel();
		if (_1)
		{
			CharacterUtil.UpdateRedPointOfAllChars();
		}
		if ((bool)m_btn_hero.GetComponent<RedPointComponent>())
		{
			m_btn_hero.GetComponent<RedPointComponent>()._0024Fpb();
		}
	}

	public void UpdateFriendRedPoint()
	{
		int num = m_playerContext.GamePlayer._0024bWd().Count;
		if (num <= 0 && FriendUITask.IsFriendshipGivingFunctionOpen())
		{
			int _2;
			if (m_playerContext.GamePlayer._0024nWd(out var _))
			{
				num = 1;
			}
			else if (m_playerContext.GamePlayer._0024muD(out _2))
			{
				num = 1;
			}
		}
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_FRIEND, num);
		m_friendButton.GetComponent<RedPointComponent>()._0024Fpb();
	}

	private void UpdateJiangHuRedMark()
	{
		JianghuPracticeUtil.UpdateRedMask();
		FlopGameUtils.UpdateRedPoint();
		FaBaoUtility.UpdateRedPoint();
		m_jianghuButton.GetComponent<RedPointComponent>()._0024Fpb();
	}

	public void UpdateWebInfoBtn()
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_WorldMapFold, _1: false))
		{
			m_webInfoButton.SetActiveSafely(WebInfoUIUtil.HaveWebInfo());
			m_webInfoButton.transform.Find("RedMark").SetActiveSafely(WebInfoUIUtil.HaveRedPoint());
		}
		else if (m_isArrDown)
		{
			m_webInfoButton.SetActiveSafely(WebInfoUIUtil.HaveWebInfo());
			m_webInfoButton.transform.Find("RedMark").SetActiveSafely(WebInfoUIUtil.HaveRedPoint());
		}
	}

	public void UpdateUpAndDownBtnRedPoint()
	{
		int num = 0;
		int num2 = 0;
		PlayerBasicRedPointInfo playerBasicRedPointInfo = GameStaticVar.gamePlayer._0024UjD();
		if (playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Info))
		{
			num2 = (WebInfoUIUtil.HaveRedPoint() ? 1 : 0);
			num += num2;
		}
		if (playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Report))
		{
			BattleReportWallUtil.IsShowBattleReportRedPoint((bool flag) =>
			{
				if (flag)
				{
					num2++;
					m_arrowDownRedMark.SetActiveSafely(_1: true);
				}
			});
		}
		int num3 = 0;
		if (playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Mission))
		{
			num2 = GetMainRedNum(RedPointSystem.E_UIList.E_MAIN_MISSION);
			num3 += num2;
		}
		if (playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Mail))
		{
			num2 = GetMainRedNum(RedPointSystem.E_UIList.E_MAIN_MAIL);
			num3 += num2;
		}
		if (playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Friend))
		{
			num2 = GetMainRedNum(RedPointSystem.E_UIList.E_MAIN_FRIEND);
			num3 += num2;
		}
		if (playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Talk))
		{
			num2 = GetMainRedNum(RedPointSystem.E_UIList.E_MAIN_CHAT);
			num3 += num2;
		}
		if (playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_ActivityReward) || playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Activity))
		{
			num2 = GetMainRedNum(RedPointSystem.E_UIList.E_MAIN_OPERATEACTIVITY);
			num3 += num2;
		}
		m_arrowUpRedMark.SetActiveSafely(num3 > 0);
		m_arrowDownRedMark.SetActiveSafely(num > 0);
	}

	private int GetMainRedNum(RedPointSystem.E_UIList _1)
	{
		string text = Singleton<RedPointSystem>.Instance._0024Rpb(_1);
		return Singleton<RedPointSystem>.Instance._0024Ppb(text);
	}

	public void OnWorldUIOpenTip()
	{
		bool flag = true;
		int childCount = m_rightGroup.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			GameObject gameObject = m_rightGroup.transform.GetChild(i).gameObject;
			if (gameObject != m_rightBgImage.gameObject && gameObject.activeSelf)
			{
				flag = false;
			}
		}
		m_rightBgImage.SetActiveSafely(!flag);
	}

	public void InitEnterScenarioUI()
	{
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_newEventUIResPath);
		if (asset != null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset);
			gameObject.transform.SetParent(m_scenarioDummy.transform, worldPositionStays: false);
			m_eventTipCtrl = GameObjectUtility.AddControllerToGameObject<NewEventTipUIController>(gameObject);
			gameObject.SetActiveSafely(_1: false);
		}
	}

	public void ShowNewEvent(int _1, Action _1 = null)
	{
		m_eventTipCtrl.ShowEvent(_1, _1);
	}

	public void ShowUnlockCampOpe(int _1, Action _1 = null)
	{
		m_eventTipCtrl.ShowUnlockCampOpeSubTask(_1, _1);
	}

	public void ShowSurveyButton(int _1)
	{
		m_surveyButton.gameObject.SetActiveSafely(_1 > 0);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		bool flag = _1 > 0 && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null && !projectUPlayerContext.GamePlayer._0024vzd(GameFunctionType.GameFunctionType_Survey, _1);
		m_surveyButtonRedMark.SetActiveSafely(flag);
		if (_1 <= 0 && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null && projectUPlayerContext.GamePlayer._0024Vzd(GameFunctionType.GameFunctionType_Survey))
		{
			projectUPlayerContext.GamePlayer._0024wzd(GameFunctionType.GameFunctionType_Survey);
		}
	}

	public void UpdatePriviledgeBtnState()
	{
		if (Singleton<SDKProxy>.Instance.iOSReview)
		{
			return;
		}
		Dictionary<int, ConfigDataMonthCardInfo> allConfigDataMonthCardInfo = ConfigDataLoader.Instance.GetAllConfigDataMonthCardInfo();
		bool flag = false;
		bool grayState = true;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		foreach (KeyValuePair<int, ConfigDataMonthCardInfo> item in allConfigDataMonthCardInfo)
		{
			MonthCard monthCard = projectUPlayerContext.GamePlayer._0024aZD(item.Key);
			if (monthCard != null)
			{
				flag = true;
				if (monthCard.ExpiredTime >= projectUPlayerContext.GetCurrServerTime())
				{
					grayState = false;
				}
			}
		}
		if (flag)
		{
			m_priviledgeButton.SetActiveSafely(_1: true);
			UIGraphicGrayComponent component = m_priviledgeButton.GetComponent<UIGraphicGrayComponent>();
			if (component != null)
			{
				component.SetGrayState(grayState);
			}
		}
		else
		{
			m_priviledgeButton.SetActiveSafely(_1: false);
		}
	}

	public void UpdateChangeBtn(bool _1)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_WorldMapChange, _1: false))
		{
			m_changeButton.SetActiveSafely(_1: true);
			m_changeCtrl.SetToUIStateExtra(_1 ? "Ming" : "Di", true);
			ConfigDataWorldMapInfo curMapInfo = WorldMapUtil.GetCurMapInfo();
			m_changeCtrl.SetActiveSafely(curMapInfo.Type != WorldMapType.WorldMapType_NewNormal);
			m_changeButton.SetActiveSafely(curMapInfo.Type != WorldMapType.WorldMapType_NewNormal);
		}
		else
		{
			m_changeButton.SetActiveSafely(_1: false);
		}
	}

	public void UpdateArenaBtnState()
	{
		bool flag = PeakArenaUtils.IsFuncOpen(_1: false);
		m_arenaTxt.SetActiveSafely(!flag);
		m_topArenaTxt.SetActiveSafely(flag);
		PeakArenaUtils.RefreshCountDownTagState(m_countDownTag);
	}

	public void UpdateBagBtnState()
	{
		if (SpecificMaterialUtility.HaveTimeLimitItemInBag(out var ) && !string.IsNullOrEmpty() &&  != SpecificMaterialUtility.TimeLimitStateGreen)
		{
			m_bagBtnState.SetActiveSafely(_1: true);
			m_bagBtnState.SetToUIStateExtra();
		}
		else
		{
			m_bagBtnState.SetActiveSafely(_1: false);
		}
	}

	public void UpdateActivtyCampBtnState()
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_QianNv, _1: false))
		{
			m_xianjianButton.SetActiveSafely(_1: false);
			return;
		}
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_QianNv);
		if (activityInfo == null)
		{
			m_xianjianButton.SetActiveSafely(_1: false);
			return;
		}
		if (OperateActivityUIUtil.IsPastActivity(activityInfo._0024pIe()))
		{
			m_xianjianButton.SetActiveSafely(_1: false);
			return;
		}
		if (!OperateActivityUIUtil.IsActivityOpen(activityInfo))
		{
			m_xianjianButton.SetActiveSafely(_1: false);
		}
		else
		{
			m_xianjianButton.SetActiveSafely(_1: true);
		}
		m_xianJianredMark.SetActiveSafely(ActivityCampMapTask.IsActivityQiannvShowRedPoint());
	}

	public void UpdateXuanYuanJianBtnState()
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea, _1: false))
		{
			m_xuanyuanjianButton.SetActiveSafely(_1: false);
			return;
		}
		int num = 22140;
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(num);
		if (activityInfo == null || !activityInfo._0024vIe(m_playerContext.GetCurrServerTime()))
		{
			m_xuanyuanjianButton.SetActiveSafely(_1: false);
			return;
		}
		GameObject gameObject = m_xuanyuanjianButton.gameObject.FindChild("RedMark");
		if (gameObject != null)
		{
			gameObject.SetActiveSafely(UnRealSeaManualUITask_V2.HasCanStartLevel(num));
		}
		m_xuanyuanjianButton.SetActiveSafely(_1: true);
	}

	public void UpdateBattlePassBtnState()
	{
		if (BattlePassUtil.IsBattlePassOpen())
		{
			m_battlePassButton.SetActiveSafely(_1: true);
			BattlePassUITask.UpdateRedPoint();
		}
		else
		{
			m_battlePassButton.SetActiveSafely(_1: false);
		}
	}

	public void UpdateXuanYuanSwordBtnState()
	{
		ILBOperationalActivityBase activityInfo = XuanYuanSwordMainUtil.GetActivityInfo();
		if (activityInfo != null && OperateActivityUIUtil.IsPastActivity(activityInfo._0024pIe()))
		{
			m_xuanYuanSwordButton.SetActiveSafely(_1: false);
		}
		else if (XuanYuanSwordMainUtil.IsXuanYuanSwordOpen())
		{
			XuanYuanSwordMainUtil.RefreshRedPoint();
			m_xuanYuanSwordButton.SetActiveSafely(_1: true);
		}
		else
		{
			m_xuanYuanSwordButton.SetActiveSafely(_1: false);
		}
	}

	public void UpdateYunShanActivityBtnState()
	{
		if (!(m_yuanShanActivityButton == null))
		{
			ILBOperationalActivityBase activityInfo = YunShanBigMapUIUtil.GetActivityInfo();
			if (activityInfo != null && OperateActivityUIUtil.IsPastActivity(activityInfo._0024pIe()))
			{
				m_yuanShanActivityButton.SetActiveSafely(_1: false);
			}
			else if (YunShanBigMapUIUtil.IsYunShanOpen())
			{
				YunShanBigMapUIUtil.RefreshRedPoint();
				m_yuanShanActivityButton.SetActiveSafely(_1: true);
			}
			else
			{
				m_yuanShanActivityButton.SetActiveSafely(_1: false);
			}
		}
	}

	public void UpdateSouShenActivityBtnState()
	{
		if (!(m_souShenActivityButton == null))
		{
			if (SouShenUIUtility.IsSouShenActivityOpen())
			{
				SouShenUIUtility.UpdateRedPoint();
				m_souShenActivityButton.SetActiveSafely(_1: true);
				m_souShenActivityButtonNewChapterTag.SetActiveSafely(SouShenUIUtility.ShowNewChapterTag());
			}
			else
			{
				m_souShenActivityButton.SetActiveSafely(_1: false);
			}
		}
	}

	public void UpdateActivityIntegrationEntryBtnState()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024TYD(OperationalActivityType.OperationalActivityType_ActivityIntegrationEntry).LastOrDefault();
		if (iLBOperationalActivityBase == null || !GameStaticVar.gamePlayer._0024KAe(iLBOperationalActivityBase._0024pIe(), out var _, ActivtyOpenLimitFlag.InOperation) || iLBOperationalActivityBase._0024QIe().ShowPlayerLevel > GameStaticVar.gamePlayer._0024uiD())
		{
			m_activityIntegrationEntryDummy.SetActiveSafely(_1: false);
			return;
		}
		int p = iLBOperationalActivityBase._0024QIe().OperationalActivityParms.get_Item(0).P2;
		if (m_activityIntegrationEntryDummy.transform.childCount > 0 && m_lastActivityIntegrationEntryId != p)
		{
			UnityEngine.Object.DestroyImmediate(m_activityIntegrationEntryDummy.transform.GetChild(0).gameObject);
		}
		if (m_activityIntegrationEntryDummy.transform.childCount == 0)
		{
			GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(ConfigDataLoader.Instance.GetConfigDataIntegrationActivityJump(p).EntrySmallImage), m_activityIntegrationEntryDummy.transform);
			gameObject.name = p.ToString();
			gameObject.transform.SetSiblingIndex(0);
			m_activityIntegrationEntryBtn = gameObject.GetComponent<ButtonEx>();
			m_activityIntegrationEntryBtn.onClick.RemoveAllListeners();
			m_activityIntegrationEntryBtn.AddClickListener(() =>
			{
				if (ActionOnActivityEntryBtnClick != null)
				{
					ActionOnActivityEntryBtnClick();
				}
			});
			m_lastActivityIntegrationEntryId = p;
		}
		m_activityIntegrationEntryDummy.SetActiveSafely(_1: true);
		ActivityIntegrationEntryUtility.UpdateRedPoint();
	}

	public void UpdateYunNiActivityBtnState()
	{
		int activityId = MoziRoadUtils.GetActivityId(MoziType.MoziType_YunNi);
		if (activityId != 0 && MoziRoadUtils.IsActivityOpen(activityId, _1: false))
		{
			m_yunNiButton.SetActiveSafely(_1: true);
			m_yunNiRedPoint.SetActiveSafely(MoziRoadUtils.IsMoziRoadShowRedPoint(activityId));
		}
		else
		{
			m_yunNiButton.SetActiveSafely(_1: false);
		}
	}

	public void UpdateJiuRuCompanionActivityBtnState()
	{
		m_jiuRuCompanionButton.SetActiveSafely(_1: false);
	}

	public void UpdateBuddhaBtnState()
	{
		m_buddhaButton.SetActiveSafely(_1: false);
	}

	public void UpdateFreshLevelBtnState()
	{
		if (!FreshLevelActivityUITask.IsFreshLevelActivityOpen4Worldmap())
		{
			m_freshLevelButton.SetActiveSafely(_1: false);
			return;
		}
		m_freshLevelButton.SetActiveSafely(_1: true);
		m_freshLevelRed.SetActiveSafely(FreshLevelActivityUITask.HaveRedMark());
	}

	public void UpdateQuShuiLiuShangBtnState()
	{
		if (QuShuiLiuShangUIHelper.CheckOpen())
		{
			m_QuShuiLiuShangButton.SetActiveSafely(_1: true);
			m_QuShuiLiuShangRedMark.SetActiveSafely(QuShuiLiuShangUIHelper.HasRedPoint());
		}
		else
		{
			m_QuShuiLiuShangButton.SetActiveSafely(_1: false);
		}
	}

	public void UpdateLostRewardRetrievalButton()
	{
		m_lostRewardRetrievalButton.SetActiveSafely(LostRewardRetrievalUITask.CanRetrieval(out var _));
		m_lostRewardRetrievalRedPoint.SetActiveSafely(LostRewardRetrievalUITask.HaveRedPoint());
	}

	public void UpdateSpeedUpBtnState()
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_NoviceSpeed, _1: false))
		{
			m_speedGrowButton.SetActiveSafely(_1: false);
			return;
		}
		bool flag = m_playerContext.GamePlayer._0024IjD() != null;
		m_speedGrowButton.SetActiveSafely(flag);
	}

	public void UpdateGoldWeaponBtnState()
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea, _1: false))
		{
			m_goldweaponButton.SetActiveSafely(_1: false);
			return;
		}
		int num = 210710;
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(num);
		if (activityInfo == null || !activityInfo._0024vIe(m_playerContext.GetCurrServerTime()))
		{
			m_goldweaponButton.SetActiveSafely(_1: false);
			return;
		}
		GameObject gameObject = m_goldweaponButton.gameObject.FindChild("RedMark");
		if (gameObject != null)
		{
			gameObject.SetActiveSafely(UnRealSeaManualUITask_V2.HasCanStartLevel(num));
		}
		m_goldweaponButton.SetActiveSafely(_1: true);
	}

	public void Update3cPreHeatBtnState()
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea, _1: false))
		{
			m_3cPreHeatBtn.SetActiveSafely(_1: false);
			return;
		}
		int num = 222012;
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(num);
		if (activityInfo == null || !activityInfo._0024vIe(m_playerContext.GetCurrServerTime()))
		{
			m_3cPreHeatBtn.SetActiveSafely(_1: false);
			return;
		}
		GameObject gameObject = m_3cPreHeatBtn.gameObject.FindChild("RedMark");
		if (gameObject != null)
		{
			gameObject.SetActiveSafely(UnRealSeaManualUITask_3CPreHeat.HasCanStartLevel(num));
		}
		m_3cPreHeatBtn.SetActiveSafely(_1: true);
	}

	public void UpdateDouJiangBtnState()
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea, _1: false))
		{
			m_douJiangBtn.SetActiveSafely(_1: false);
			return;
		}
		int num = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_DouJiangYuReActivityId);
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(num);
		if (activityInfo == null || !activityInfo._0024vIe(m_playerContext.GetCurrServerTime()))
		{
			m_douJiangBtn.SetActiveSafely(_1: false);
			return;
		}
		GameObject gameObject = m_douJiangBtn.gameObject.FindChild("RedMark");
		if (gameObject != null)
		{
			gameObject.SetActiveSafely(UnRealSeaManualUITask_V2.HasCanStartLevel(num));
		}
		m_douJiangBtn.SetActiveSafely(_1: true);
	}

	public void UpdateShenYunBtnState()
	{
		m_shenYunBtn.SetActiveSafely(JianghuPracticeUtil.GetLimitOpenInfo() != null);
	}

	public void UpdateXunTianJiBtnState()
	{
		UpdateUnrealSeaButtonState(m_xunTianJiBtn.gameObject, ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_XunTianJiActivityId));
	}

	public void UpdateQuHaiBtnState()
	{
		UpdateUnrealSeaButtonState(m_quHaiJiBtn.gameObject, ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_QuHaiActivityId));
	}

	public void UpdateDianCangUnrealSeaBtnState()
	{
		m_dianCangUnrealSeaBtn.SetActiveSafely(_1: false);
	}

	private void UpdateUnrealSeaButtonState(GameObject _1, int _1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea, _1: false))
		{
			_1.SetActiveSafely(_1: false);
			return;
		}
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(_1);
		if (activityInfo == null || !activityInfo._0024vIe(m_playerContext.GetCurrServerTime()))
		{
			_1.SetActiveSafely(_1: false);
			return;
		}
		GameObject gameObject = _1.gameObject.FindChild("RedMark");
		if (gameObject != null)
		{
			gameObject.SetActiveSafely(UnRealSeaManualUITask.HasCanStartLevel(_1));
		}
		_1.SetActiveSafely(_1: true);
	}

	public void UpdateShenQueBtnState()
	{
		NewPlayerGiftUITask.UpdateRedPoint();
		bool flag = NewPlayerGiftUITask.NeedShowForCurrentUser();
		m_shenQueBtn.SetActiveSafely(flag);
	}

	public void UpdateXiYouBtnState()
	{
		m_xiyouBtn.SetActiveSafely(_1: false);
	}

	public void UpdateSouShenPvPBtnState()
	{
		m_souShenPvPBtn.SetActiveSafely(_1: false);
	}

	public void UpdateSBSectBtnState()
	{
		if (SBSectHomeUIUtil.CheckFunctionIsOff(GameFunctionType.GameFunctionType_SelfBuildSect, _1: false))
		{
			m_sbSectBtn.SetActiveSafely(_1: false);
		}
		else
		{
			m_sbSectBtn.SetActiveSafely(_1: true);
		}
	}

	public void UpdateRiftReviewBtnState()
	{
		RiftReviewUtils.IsActivityOpen();
	}

	public void UpdateShortCutBtn()
	{
		for (int i = 0; i < mShortCutBtnList.Count; i++)
		{
			mShortCutBtnList.get_Item(i).UpdateState();
		}
	}

	public void UpdateArrowState()
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_WorldMapFold, _1: false))
		{
			m_leftButtonGroup.SetToUIStateExtra(m_isArrDown ? "Second" : "First", true);
		}
		else
		{
			m_leftButtonGroup.SetToUIStateExtra("Normal", true);
			Singleton<FunctionOpenManager>.Instance.RefreshGroup(m_leftButtonGroup.gameObject);
		}
		UpdateWebInfoBtn();
	}

	public void UpdateFaBaoLimitOpenBtn()
	{
		bool flag = GameStaticVar.gamePlayer._0024fSD().Any();
		m_faBaoLimitOpenButton.SetActiveSafely(flag);
		if (flag)
		{
			m_faBaoLimitOpenRedMark.SetActiveSafely(FaBaoLimitOpenTipsUITask.IsShowRedPoint());
		}
	}

	public void UpdateBotGameAssistButton()
	{
		BotGameAssistUIUtil.UpdateRedPoint(m_botGameAssistLogBtn.gameObject.activeSelf);
		bool flag = BotGameAssistUIUtil.IsFuncOpen();
		m_botGameAssistButton.SetActiveSafely(flag);
	}

	public void UpdateBotGameAssistLogRedPoint(bool _1 = false)
	{
		if (!BotGameAssistUIUtil.IsFuncOpen() | _1)
		{
			m_botGameAssistLogBtn.SetActiveSafely(_1: false);
		}
		else if (LocalUserConfig.Instance.Data.BotGameAssistLogRecord.isNotShowTip)
		{
			m_botGameAssistLogBtn.SetActiveSafely(_1: false);
		}
		else if (m_isBotGameAssistLogUser != int.MinValue)
		{
			m_botGameAssistLogBtn.SetActiveSafely(m_isBotGameAssistLogUser >= 0 && BotGameAssistHasNewLog());
			if (m_botGameAssistLogBtn.gameObject.activeSelf)
			{
				m_botGameAssistBtnRed.SetActiveSafely(_1: false);
			}
		}
		else
		{
			BotGameAssistGetUserListNetTask botGameAssistGetUserListNetTask = new BotGameAssistGetUserListNetTask();
			botGameAssistGetUserListNetTask.EventOnStop += BotGameAssistGetUserEnd;
			botGameAssistGetUserListNetTask.Start();
		}
	}

	private void BotGameAssistGetUserEnd(Task _1)
	{
		if (!(_1 is BotGameAssistGetUserListNetTask { Result: 0 } botGameAssistGetUserListNetTask))
		{
			return;
		}
		string selfUserId = GameStaticVar.gamePlayer._0024ojD();
		m_isBotGameAssistLogUser = botGameAssistGetUserListNetTask.UserList.FindIndex((BotGameAssistUserInfo botGameAssistUserInfo) => botGameAssistUserInfo._0024yfb() == selfUserId);
		m_botGameAssistLogBtn.SetActiveSafely(_1: false);
		if (m_isBotGameAssistLogUser >= 0)
		{
			m_botGameAssistLogBtn.SetActiveSafely(BotGameAssistHasNewLog());
			if (m_botGameAssistLogBtn.gameObject.activeSelf)
			{
				m_botGameAssistBtnRed.SetActiveSafely(_1: false);
			}
		}
	}

	private bool BotGameAssistHasNewLog()
	{
		List<BotGameAidLogInfo> list = GameStaticVar.gamePlayer._0024aKD();
		LocalUserConfigData data = LocalUserConfig.Instance.Data;
		if (!list.IsNullOrEmpty() && data.BotGameAssistLogRecord.lastId <= list.get_Item(0).Id)
		{
			return true;
		}
		return false;
	}

	private void UpdateOldWorldRedPoint()
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer._0024KCe(GameFunctionType.GameFunctionType_WorldMapFortuitous, out var ))
		{
			Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_OLDWORLDCLASSIC, 1);
			return;
		}
		if (gamePlayer._0024KCe(GameFunctionType.GameFunctionType_Mountain, out ))
		{
			Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_OLDWORLDCLASSIC, 1);
			return;
		}
		if (gamePlayer._0024KCe(GameFunctionType.GameFunctionType_CliqueChallenge, out ))
		{
			Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_OLDWORLDCLASSIC, 1);
			return;
		}
		gamePlayer._0024kCe(out var _, out var _3, out var _);
		if (_3 > 0)
		{
			Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_OLDWORLDCLASSIC, 1);
			return;
		}
		int num = Singleton<RedPointSystem>.Instance._0024qpb(RedPointSystem.E_UIList.E_MAIN_STORE_GOLDSTORE_OldWORLDCLASSIC);
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_OLDWORLDCLASSIC, num);
	}

	public void UpdateDoubleRechargeBtnState()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024tYD().LastOrDefault((ILBOperationalActivityBase iLBOperationalActivityBase2) => iLBOperationalActivityBase2._0024QIe().ActivityClientType == OperationalActivityType.OperationalActivityType_DoubleRecharge);
		if (iLBOperationalActivityBase == null || !OperateActivityUIUtil.IsValidActivity(iLBOperationalActivityBase))
		{
			m_activityDoubleRechargeBtn.SetActiveSafely(_1: false);
			return;
		}
		StoreGiftUtility.GetValidGiftWareItems(StoreId.StoreId_RechargeActivity, out var );
		List<int> second = iLBOperationalActivityBase._0024QIe().OperationalActivityParms.Select((ActivityParam activityParam) => activityParam.P1).ToList();
		if ( == null)
		{
			m_activityDoubleRechargeBtn.SetActiveSafely(_1: false);
			return;
		}
		if (!.Select((GiftWareItemData giftWareItemData) => (giftWareItemData.ItemCfg != null) ? giftWareItemData.ItemCfg.ID : 0).ToList().Intersect(second)
			.Any())
		{
			m_activityDoubleRechargeBtn.SetActiveSafely(_1: false);
			return;
		}
		m_activityDoubleRechargeBtn.SetActiveSafely(_1: true);
		string text = UIUtility.TimeSpanToString(iLBOperationalActivityBase._0024sIe() - GameStaticVar.playerContext.GetCurrServerTime());
		m_activityDoubleRechargeRemainTime.SetTextSafely(text);
		m_activityDoubleRedPoint.SetActiveSafely(!GameStaticVar.gamePlayer._0024Vzd(GameFunctionType.GameFunctionType_DoubleRechargeEntry));
	}

	public void UpdateDelegateMissionBtnState()
	{
		ILBOperationalActivityBase shanHeYiDongActivity = QuShuiLiuShangUIHelper.GetShanHeYiDongActivity();
		bool flag = shanHeYiDongActivity != null && QuShuiLiuShangUIHelper.CheckAndHintEntryActivityOpenCommonLogic(shanHeYiDongActivity, _1: false);
		m_yidongTag.SetActiveSafely(flag);
		if (flag)
		{
			int num = ((shanHeYiDongActivity._0024QIe().OperationalActivityParms.Count > 0) ? shanHeYiDongActivity._0024QIe().OperationalActivityParms.get_Item(0).P1 : 0);
			ConfigDataStringTable configDataStringTable = ConfigDataHelper.ConfigDataLoader.GetConfigDataStringTable(num);
			if (configDataStringTable != null)
			{
				m_yidongText.SetTextSafely(ConfigDataUtils._0024MGb(configDataStringTable.ValueStrKey));
			}
		}
	}

	public void UpdateHeroBtnState()
	{
		ConfigDataHelper.ConfigDataLoader.GetAllConfigDataCharacterStarGrowInfo();
		foreach (BagItem item in GameStaticVar.gamePlayer._0024khD<BagItem>(ItemType.ItemType_CharacterFragment))
		{
			if (!ConfigDataCharacterStarGrowInfo.frag2CharIds.TryGetValue(item.m_itemId, out var value))
			{
				continue;
			}
			foreach (int item2 in value)
			{
				if (GameStaticVar.gamePlayer._0024LMD(item2, out var _))
				{
					m_canSummonTag.SetActiveSafely(_1: true);
					return;
				}
			}
		}
		m_canSummonTag.SetActiveSafely(_1: false);
	}

	public void UpdateFestivalState()
	{
		bool flag = FestivalUtility.IsOpen();
		m_framePattern1.SetToUIStateExtra(flag ? "Show" : "Hide");
		Button[] array = new Button[10] { m_dailyTaskButton, m_mailButton, m_friendButton, m_chatButton, m_operateActivityButton, m_arrowDownButton, m_arrowUpButton, m_battleReportButton, m_rankingListButton, m_webInfoButton };
		SetBtnState(m_goldweaponButton, flag, "Spring2024", "New");
		SetBtnState(m_goWorldMapButton, flag, "Spring2025", "4th");
		string text = (WorldMapTask.IsActive ? "NormalBrown" : "4th");
		bool flag2 = flag && !WorldMapTask.IsActive;
		Button[] array2 = array;
		foreach (Button button in array2)
		{
			SetBtnState(button, flag2, "Spring2024", text);
		}
		SetBtnState(m_arrowDownButton, flag2, "SpringFest", text);
		SetBtnState(m_arrowUpButton, flag2, "SpringFest", text);
		if (m_upGroup.gameObject.activeInHierarchy && m_upGroup.GetUIStateDescByName("SpringFest") != null)
		{
			m_upGroup.SetToUIStateExtra(flag2 ? "SpringFest" : "Normal");
		}
	}

	private void SetBtnState(Button _1, bool _1, string _1, string _1)
	{
		if (_1.gameObject.activeInHierarchy)
		{
			CommonUIStateController component = _1.GetComponent<CommonUIStateController>();
			if ((bool)component)
			{
				component.SetToUIStateExtra((_1 && component.GetUIStateDescByName(_1) != null) ? _1 : _1);
			}
		}
	}

	public void UpdateEraState()
	{
		if (!WorldMapTask.IsActive)
		{
			m_eraObj.SetActiveSafely(_1: false);
			return;
		}
		bool flag = UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_WorldmapTime, _1: false);
		ConfigDataWorldMapInfo curMapInfo = WorldMapUtil.GetCurMapInfo();
		int groupId = curMapInfo.GroupId;
		ConfigDataWorldGroupInfo configDataWorldGroupInfo = ConfigDataLoader.Instance.GetConfigDataWorldGroupInfo(groupId);
		m_eraObj.SetActiveSafely(_1: true);
		m_eraButton.SetActiveSafely(flag);
		bool flag2 = UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_WorldMapChange, _1: false);
		m_changeCtrl.SetActiveSafely((curMapInfo.Type != WorldMapType.WorldMapType_NewNormal) & flag2);
		m_changeButton.SetActiveSafely((curMapInfo.Type != WorldMapType.WorldMapType_NewNormal) & flag2);
		if (configDataWorldGroupInfo != null)
		{
			m_eraText.text = configDataWorldGroupInfo.Name;
		}
	}

	public void UpdateHomeBtn()
	{
		m_homeButton.SetActiveSafely(_1: false);
	}

	private void UpdateActiveEntryDummyRedPoitn()
	{
		ActivityIntegrationEntryUtility.UpdateRedPoint();
		if (m_activityDummyRedPoint == null)
		{
			m_activityDummyRedPoint = m_activityIntegrationEntryDummy.GetComponentsInChildren<Transform>(includeInactive: true).FirstOrDefault((Transform transform) => transform.name == "RedMark");
		}
		if (!GameStaticVar.gamePlayer._0024UjD()._0024skb(RedPointType.RedPointType_Versionpage))
		{
			m_activityDummyRedPoint.SetActiveSafely(_1: false);
		}
		else
		{
			UIUtility.RefreshRedComp(m_activityIntegrationEntryDummy);
		}
	}

	private bool IsHomeBtnShow()
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Home, _1: false))
		{
			return CampMapTask.IsActive;
		}
		return false;
	}
}
