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
		m_customerServiceButton.SetActiveSafely(p2: false);
		mShortCutBtnList = GetComponentsInChildren<ShortCutBtn>(includeInactive: true).ToList();
		m_unchartMultiDropViewCtrl = GameObjectUtility.AddControllerToGameObject<MultiDropViewCtrl>(m_unchartDoubleGroup);
		m_riftMultiDropViewCtrl = GameObjectUtility.AddControllerToGameObject<MultiDropViewCtrl>(m_timeRiftDoubleGroup);
	}

	public UIProcess CreateWorldShowState(WorldUIShowState p1, bool p2 = false, bool p3 = false)
	{
		string p4 = "WorldMap";
		switch (p1)
		{
		case WorldUIShowState.WorldMap:
			p4 = "WorldMap";
			break;
		case WorldUIShowState.Camp:
			p4 = "Camp";
			break;
		case WorldUIShowState.WorldMapOut:
			p4 = "WorldMapOut";
			break;
		case WorldUIShowState.WorldMapIn:
			p4 = ((!CampMapTask.IsActive) ? "WorldMapIn" : "Camp");
			break;
		}
		WorldUIShowState = p1;
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p4, p2, p3);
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
			gameObject.SetActiveSafely(p2: false);
		}
	}

	private void CloseAdventureLstUI(UIControllerBase p1)
	{
		CommonUtility.FireWorldMapEnterEnd();
		m_advevtLstCtrl.Hide();
	}

	public void UpdateWayPointEvent()
	{
		int p = m_playerContext.GamePlayer._0024NED();
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(p);
		bool flag = m_playerContext.GamePlayer._0024fXD(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_MirrorWayPointEventId1));
		bool flag2 = m_playerContext.GamePlayer._0024fXD(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_MirrorWayPointEventId2));
		bool flag3 = m_playerContext.GamePlayer._0024fXD(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_Mirror2WayPointEventId1));
		bool flag4 = m_playerContext.GamePlayer._0024fXD(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_Mirror2WayPointEventId2));
		if (configDataWayPointChapterInfo != null)
		{
			string text = ConfigDataUtils._0024Shb(configDataWayPointChapterInfo.NameStrKey) + " " + ConfigDataUtils._0024Shb(configDataWayPointChapterInfo.DescStrKey);
			List<ConfigDataWayPointEventInfo> events = configDataWayPointChapterInfo.Events;
			List<ConfigDataWayPointEventInfo> list = events.FindAll((ConfigDataWayPointEventInfo configDataWayPointEventInfo) => m_playerContext.GamePlayer._0024fXD(configDataWayPointEventInfo.ID));
			text = text + " (" + list.Count + "/" + events.Count + ")";
			m_curScenarioText.text = text;
		}
		else if (!flag || !flag2)
		{
			m_curScenarioText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MirrorTip1);
		}
		else if ((!flag3 || !flag4) && m_playerContext.GamePlayer._0024eMD(30))
		{
			m_curScenarioText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_MirrorTip2);
		}
		else
		{
			m_curScenarioText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_CompleteScenario);
		}
	}

	public void UpdatePlayerInfo()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			string text = projectUPlayerContext.GamePlayer._0024wjD().ToString();
			m_levelText.text = text;
			UIUtility.SetSelfPlayerHeadIcon(projectUPlayerContext.GamePlayer._0024yjD(), m_playerHeadImage, m_imageQuality, m_headFrameDummy.transform);
			string text2 = (CampMapTask.IsActive ? "4th" : "NoneBrown");
			m_newPlayer.SetToUIStateExtra((projectUPlayerContext.GamePlayer._0024zjD() != 1) ? "NormalFrame" : text2);
			if (FestivalUtility.IsOpen() && projectUPlayerContext.GamePlayer._0024zjD() == 1)
			{
				m_newPlayer.SetToUIStateExtra("Spring2024");
			}
			int num = projectUPlayerContext.GamePlayer._0024xjD();
			int num2 = ((projectUPlayerContext.GamePlayer._0024XjD() > 0) ? projectUPlayerContext.GamePlayer._0024XjD() : 0);
			float fillAmount = (float)num / (float)num2;
			m_levelBar.fillAmount = fillAmount;
		}
	}

	public void ShowAdventureEvtList()
	{
		if (m_playerContext.GamePlayer._0024QED().Count == 0)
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
				component._0024nPb();
			}
		}
	}

	public void SetBelongTask(UITask p1)
	{
		for (int i = 0; i < mShortCutBtnList.Count; i++)
		{
			mShortCutBtnList.get_Item(i).BelongTask = p1;
		}
	}

	public void UpdateAllRedPoint(bool p1 = false)
	{
		if (m_playerContext.GamePlayer._0024sYD())
		{
			m_activityButton.SetActiveSafely(p2: false);
		}
		DestinyUIUtility.UpdateAllRedPoint();
		FreshActivityUITask.UpdateFreshActivityRedPoint();
		if (WorldMapTask.Instance() != null)
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_ADVEVENT, AdventureEventSweepUtils.UsedRandomEventCnt());
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_CHAT_PRIVATE, m_playerContext.GetNewMessagePlayerCount(ChatChannelType.Wisper));
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_GUILDCHAT_GUILD, m_playerContext.GamePlayer._0024lVd(ChatChannelType.Guild));
		UpdateDailyMissionRedPoint();
		UpdateMailRed();
		UpdateFriendRedPoint();
		m_btn_shz_redmark._0024nPb();
		UpdateCharacterRedPoint(p1);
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
		Singleton<EventManager>.Instance._0024bOb(EventID.WorldMap_UpdateRedPoint);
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
			component._0024nPb();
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
		if (GameStaticVar.gamePlayer._0024WkD()._0024yKb(RedPointType.RedPointType_Report))
		{
			BattleReportWallUtil.IsShowBattleReportRedPoint((bool p1) =>
			{
				Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_BATTLEREPORTWALL, p1 ? 1 : 0);
			});
		}
	}

	private void UpdateDailyMissionRedPoint()
	{
		MissionUITask.UpdateRedPoint();
		m_dailyTaskButton.GetComponent<RedPointComponent>()._0024nPb();
	}

	private void UpdateMailRed()
	{
		List<Mail> list = m_playerContext.GamePlayer._0024hyD();
		int num = 0;
		foreach (Mail item in list)
		{
			if (!item._0024rJb() && item._0024SId())
			{
				num++;
				break;
			}
			if (item.SendTime > LocalUserConfig.Instance.Data.MailEnterTime && !item._0024sJb())
			{
				num++;
				break;
			}
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_MAIL, num);
		m_mailButton.GetComponent<RedPointComponent>()._0024nPb();
	}

	public void ShowCampTip()
	{
		if (m_campButton != null)
		{
			m_campButton.GetComponent<RedPointComponent>()._0024nPb();
		}
		if (!(m_campTipObj != null))
		{
			return;
		}
		CommonUIStateController uiState = m_campTipObj.GetComponent<CommonUIStateController>();
		if (uiState != null)
		{
			uiState.SetToUIStateExtra("Show", p2: false, p3: true, (bool p1) =>
			{
				uiState.SetToUIStateExtra("Standby");
			});
		}
		else
		{
			m_campTipObj.SetActiveSafely(p2: true);
		}
	}

	public void UpdateCampDiaryRedPointAndState()
	{
		CampDiaryUtils.UpdateRedPoint();
		if (m_diaryButton.GetComponent<RedPointComponent>() != null)
		{
			m_diaryButton.GetComponent<RedPointComponent>()._0024nPb();
		}
		int p = 0;
		if (m_playerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_Diary, out p) && CampMapTask.IsActive)
		{
			bool flag = UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_BambooRoom, p2: false) || UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ShareBook, p2: false) || UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_YiJianLu, p2: false);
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
		bool flag = GameStaticVar.gamePlayer._0024WkD()._0024yKb(RedPointType.RedPointType_UnnormalStory);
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
			bool p = false;
			bool p2 = false;
			DialogueShowTypeEnum tipType = CampMapTask.GetTipType(ref p, ref p2);
			for (int i = 0; i < m_campTipsRoot.transform.childCount; i++)
			{
				m_campTipsRoot.transform.GetChild(i).SetActiveSafely(p2: false);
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
				if (p)
				{
					campTipObj = m_campTipsRoot.transform.Find("Food");
					break;
				}
				if (p2)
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
			if ((Singleton<RedPointSystem>.Instance._0024xPb(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_DELEGATE)) > 0 && m_playerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_DelegateMission, out var p3)) || (Singleton<RedPointSystem>.Instance._0024xPb(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_COMPOSE)) > 0 && m_playerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_ItemCompose, out p3)) || (Singleton<RedPointSystem>.Instance._0024xPb(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_DESTINY)) > 0 && m_playerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_CharacterStargazingUI, out p3)) || Singleton<RedPointSystem>.Instance._0024xPb(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_CHARACTER_POOL)) > 0 || (Singleton<RedPointSystem>.Instance._0024xPb(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_DIARY)) > 0 && m_playerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_Diary, out p3)) || (Singleton<RedPointSystem>.Instance._0024xPb(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_STORE)) > 0 && m_playerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_FixedStore, out p3)) || (Singleton<RedPointSystem>.Instance._0024xPb(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_SELECTCARD)) > 0 && m_playerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_CharacterSelect, out p3)) || (Singleton<RedPointSystem>.Instance._0024xPb(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_GUILDNEW)) > 0 && m_playerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_Guild, out p3)) || Singleton<RedPointSystem>.Instance._0024xPb(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_BAG)) > 0 || Singleton<RedPointSystem>.Instance._0024xPb(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_OLDWORLDCLASSIC)) > 0)
			{
				Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_ENTERCAMP, 1);
			}
			else
			{
				Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_ENTERCAMP, 0);
			}
		}
		else
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_ENTERCAMP, 0);
		}
	}

	public void UpdateComposeRedPoint()
	{
		ComposeUtils.UpdateComposeWorldRedPoint();
		if (m_btn_compose.GetComponent<RedPointComponent>() != null)
		{
			m_btn_compose.GetComponent<RedPointComponent>()._0024nPb();
			int num = Singleton<RedPointSystem>.Instance._0024XPb(RedPointSystem.E_UIList.E_MAIN_COMPOSE_SELECTRECIPE);
			int num2 = Singleton<RedPointSystem>.Instance._0024XPb(RedPointSystem.E_UIList.E_MAIN_COMPOSE_LIANHUA_RECEIPT);
			int num3 = Singleton<RedPointSystem>.Instance._0024XPb(RedPointSystem.E_UIList.E_MAIN_COMPOSE_LIANHUA_Speical);
			if (num + (num2 + num3) == 0)
			{
				m_composeRedMark.SetActiveSafely(p2: false);
			}
		}
	}

	private void UpdateCharacterRedPoint(bool p1 = false)
	{
		CharacterUtil.InitCharGameFuncSel();
		if (p1)
		{
			CharacterUtil.UpdateRedPointOfAllChars();
		}
		if ((bool)m_btn_hero.GetComponent<RedPointComponent>())
		{
			m_btn_hero.GetComponent<RedPointComponent>()._0024nPb();
		}
	}

	public void UpdateFriendRedPoint()
	{
		int num = m_playerContext.GamePlayer._0024dXd().Count;
		if (num <= 0 && FriendUITask.IsFriendshipGivingFunctionOpen())
		{
			int p2;
			if (m_playerContext.GamePlayer._0024pXd(out var _))
			{
				num = 1;
			}
			else if (m_playerContext.GamePlayer._0024ovD(out p2))
			{
				num = 1;
			}
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_FRIEND, num);
		m_friendButton.GetComponent<RedPointComponent>()._0024nPb();
	}

	private void UpdateJiangHuRedMark()
	{
		JianghuPracticeUtil.UpdateRedMask();
		FlopGameUtils.UpdateRedPoint();
		FaBaoUtility.UpdateRedPoint();
		m_jianghuButton.GetComponent<RedPointComponent>()._0024nPb();
	}

	public void UpdateWebInfoBtn()
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_WorldMapFold, p2: false))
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
		PlayerBasicRedPointInfo playerBasicRedPointInfo = GameStaticVar.gamePlayer._0024WkD();
		if (playerBasicRedPointInfo._0024yKb(RedPointType.RedPointType_Info))
		{
			num2 = (WebInfoUIUtil.HaveRedPoint() ? 1 : 0);
			num += num2;
		}
		if (playerBasicRedPointInfo._0024yKb(RedPointType.RedPointType_Report))
		{
			BattleReportWallUtil.IsShowBattleReportRedPoint((bool p1) =>
			{
				if (p1)
				{
					num2++;
					m_arrowDownRedMark.SetActiveSafely(p2: true);
				}
			});
		}
		int num3 = 0;
		if (playerBasicRedPointInfo._0024yKb(RedPointType.RedPointType_Mission))
		{
			num2 = GetMainRedNum(RedPointSystem.E_UIList.E_MAIN_MISSION);
			num3 += num2;
		}
		if (playerBasicRedPointInfo._0024yKb(RedPointType.RedPointType_Mail))
		{
			num2 = GetMainRedNum(RedPointSystem.E_UIList.E_MAIN_MAIL);
			num3 += num2;
		}
		if (playerBasicRedPointInfo._0024yKb(RedPointType.RedPointType_Friend))
		{
			num2 = GetMainRedNum(RedPointSystem.E_UIList.E_MAIN_FRIEND);
			num3 += num2;
		}
		if (playerBasicRedPointInfo._0024yKb(RedPointType.RedPointType_Talk))
		{
			num2 = GetMainRedNum(RedPointSystem.E_UIList.E_MAIN_CHAT);
			num3 += num2;
		}
		if (playerBasicRedPointInfo._0024yKb(RedPointType.RedPointType_ActivityReward) || playerBasicRedPointInfo._0024yKb(RedPointType.RedPointType_Activity))
		{
			num2 = GetMainRedNum(RedPointSystem.E_UIList.E_MAIN_OPERATEACTIVITY);
			num3 += num2;
		}
		m_arrowUpRedMark.SetActiveSafely(num3 > 0);
		m_arrowDownRedMark.SetActiveSafely(num > 0);
	}

	private int GetMainRedNum(RedPointSystem.E_UIList p1)
	{
		string p2 = Singleton<RedPointSystem>.Instance._0024zPb(p1);
		return Singleton<RedPointSystem>.Instance._0024xPb(p2);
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
			gameObject.SetActiveSafely(p2: false);
		}
	}

	public void ShowNewEvent(int p1, Action p2 = null)
	{
		m_eventTipCtrl.ShowEvent(p1, p2);
	}

	public void ShowUnlockCampOpe(int p1, Action p2 = null)
	{
		m_eventTipCtrl.ShowUnlockCampOpeSubTask(p1, p2);
	}

	public void ShowSurveyButton(int p1)
	{
		m_surveyButton.gameObject.SetActiveSafely(p1 > 0);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		bool p2 = p1 > 0 && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null && !projectUPlayerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_Survey, p1);
		m_surveyButtonRedMark.SetActiveSafely(p2);
		if (p1 <= 0 && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null && projectUPlayerContext.GamePlayer._0024XaD(GameFunctionType.GameFunctionType_Survey))
		{
			projectUPlayerContext.GamePlayer._0024yaD(GameFunctionType.GameFunctionType_Survey);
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
			MonthCard monthCard = projectUPlayerContext.GamePlayer._0024cAe(item.Key);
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
			m_priviledgeButton.SetActiveSafely(p2: true);
			UIGraphicGrayComponent component = m_priviledgeButton.GetComponent<UIGraphicGrayComponent>();
			if (component != null)
			{
				component.SetGrayState(grayState);
			}
		}
		else
		{
			m_priviledgeButton.SetActiveSafely(p2: false);
		}
	}

	public void UpdateChangeBtn(bool p1)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_WorldMapChange, p2: false))
		{
			m_changeButton.SetActiveSafely(p2: true);
			m_changeCtrl.SetToUIStateExtra(p1 ? "Ming" : "Di", p2: true);
			ConfigDataWorldMapInfo curMapInfo = WorldMapUtil.GetCurMapInfo();
			m_changeCtrl.SetActiveSafely(curMapInfo.Type != WorldMapType.WorldMapType_NewNormal);
			m_changeButton.SetActiveSafely(curMapInfo.Type != WorldMapType.WorldMapType_NewNormal);
		}
		else
		{
			m_changeButton.SetActiveSafely(p2: false);
		}
	}

	public void UpdateArenaBtnState()
	{
		bool flag = PeakArenaUtils.IsFuncOpen(p1: false);
		m_arenaTxt.SetActiveSafely(!flag);
		m_topArenaTxt.SetActiveSafely(flag);
		PeakArenaUtils.RefreshCountDownTagState(m_countDownTag);
	}

	public void UpdateBagBtnState()
	{
		if (SpecificMaterialUtility.HaveTimeLimitItemInBag(out var p) && !string.IsNullOrEmpty(p) && p != SpecificMaterialUtility.TimeLimitStateGreen)
		{
			m_bagBtnState.SetActiveSafely(p2: true);
			m_bagBtnState.SetToUIStateExtra(p);
		}
		else
		{
			m_bagBtnState.SetActiveSafely(p2: false);
		}
	}

	public void UpdateActivtyCampBtnState()
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_QianNv, p2: false))
		{
			m_xianjianButton.SetActiveSafely(p2: false);
			return;
		}
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_QianNv);
		if (activityInfo == null)
		{
			m_xianjianButton.SetActiveSafely(p2: false);
			return;
		}
		if (OperateActivityUIUtil.IsPastActivity(activityInfo._0024eke()))
		{
			m_xianjianButton.SetActiveSafely(p2: false);
			return;
		}
		if (!OperateActivityUIUtil.IsActivityOpen(activityInfo))
		{
			m_xianjianButton.SetActiveSafely(p2: false);
		}
		else
		{
			m_xianjianButton.SetActiveSafely(p2: true);
		}
		m_xianJianredMark.SetActiveSafely(ActivityCampMapTask.IsActivityQiannvShowRedPoint());
	}

	public void UpdateXuanYuanJianBtnState()
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea, p2: false))
		{
			m_xuanyuanjianButton.SetActiveSafely(p2: false);
			return;
		}
		int p = 22140;
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(p);
		if (activityInfo == null || !activityInfo._0024kke(m_playerContext.GetCurrServerTime()))
		{
			m_xuanyuanjianButton.SetActiveSafely(p2: false);
			return;
		}
		GameObject gameObject = m_xuanyuanjianButton.gameObject.FindChild("RedMark");
		if (gameObject != null)
		{
			gameObject.SetActiveSafely(UnRealSeaManualUITask_V2.HasCanStartLevel(p));
		}
		m_xuanyuanjianButton.SetActiveSafely(p2: true);
	}

	public void UpdateBattlePassBtnState()
	{
		if (BattlePassUtil.IsBattlePassOpen())
		{
			m_battlePassButton.SetActiveSafely(p2: true);
			BattlePassUITask.UpdateRedPoint();
		}
		else
		{
			m_battlePassButton.SetActiveSafely(p2: false);
		}
	}

	public void UpdateXuanYuanSwordBtnState()
	{
		ILBOperationalActivityBase activityInfo = XuanYuanSwordMainUtil.GetActivityInfo();
		if (activityInfo != null && OperateActivityUIUtil.IsPastActivity(activityInfo._0024eke()))
		{
			m_xuanYuanSwordButton.SetActiveSafely(p2: false);
		}
		else if (XuanYuanSwordMainUtil.IsXuanYuanSwordOpen())
		{
			XuanYuanSwordMainUtil.RefreshRedPoint();
			m_xuanYuanSwordButton.SetActiveSafely(p2: true);
		}
		else
		{
			m_xuanYuanSwordButton.SetActiveSafely(p2: false);
		}
	}

	public void UpdateYunShanActivityBtnState()
	{
		if (!(m_yuanShanActivityButton == null))
		{
			ILBOperationalActivityBase activityInfo = YunShanBigMapUIUtil.GetActivityInfo();
			if (activityInfo != null && OperateActivityUIUtil.IsPastActivity(activityInfo._0024eke()))
			{
				m_yuanShanActivityButton.SetActiveSafely(p2: false);
			}
			else if (YunShanBigMapUIUtil.IsYunShanOpen())
			{
				YunShanBigMapUIUtil.RefreshRedPoint();
				m_yuanShanActivityButton.SetActiveSafely(p2: true);
			}
			else
			{
				m_yuanShanActivityButton.SetActiveSafely(p2: false);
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
				m_souShenActivityButton.SetActiveSafely(p2: true);
				m_souShenActivityButtonNewChapterTag.SetActiveSafely(SouShenUIUtility.ShowNewChapterTag());
			}
			else
			{
				m_souShenActivityButton.SetActiveSafely(p2: false);
			}
		}
	}

	public void UpdateActivityIntegrationEntryBtnState()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024VZD(OperationalActivityType.OperationalActivityType_ActivityIntegrationEntry).LastOrDefault();
		if (iLBOperationalActivityBase == null || !GameStaticVar.gamePlayer._0024MBe(iLBOperationalActivityBase._0024eke(), out var _, ActivtyOpenLimitFlag.InOperation) || iLBOperationalActivityBase._0024Fke().ShowPlayerLevel > GameStaticVar.gamePlayer._0024wjD())
		{
			m_activityIntegrationEntryDummy.SetActiveSafely(p2: false);
			return;
		}
		int p2 = iLBOperationalActivityBase._0024Fke().OperationalActivityParms.get_Item(0).P2;
		if (m_activityIntegrationEntryDummy.transform.childCount > 0 && m_lastActivityIntegrationEntryId != p2)
		{
			UnityEngine.Object.DestroyImmediate(m_activityIntegrationEntryDummy.transform.GetChild(0).gameObject);
		}
		if (m_activityIntegrationEntryDummy.transform.childCount == 0)
		{
			GameObject gameObject = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(ConfigDataLoader.Instance.GetConfigDataIntegrationActivityJump(p2).EntrySmallImage), m_activityIntegrationEntryDummy.transform);
			gameObject.name = p2.ToString();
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
			m_lastActivityIntegrationEntryId = p2;
		}
		m_activityIntegrationEntryDummy.SetActiveSafely(p2: true);
		ActivityIntegrationEntryUtility.UpdateRedPoint();
	}

	public void UpdateYunNiActivityBtnState()
	{
		int activityId = MoziRoadUtils.GetActivityId(MoziType.MoziType_YunNi);
		if (activityId != 0 && MoziRoadUtils.IsActivityOpen(activityId, p2: false))
		{
			m_yunNiButton.SetActiveSafely(p2: true);
			m_yunNiRedPoint.SetActiveSafely(MoziRoadUtils.IsMoziRoadShowRedPoint(activityId));
		}
		else
		{
			m_yunNiButton.SetActiveSafely(p2: false);
		}
	}

	public void UpdateJiuRuCompanionActivityBtnState()
	{
		m_jiuRuCompanionButton.SetActiveSafely(p2: false);
	}

	public void UpdateBuddhaBtnState()
	{
		m_buddhaButton.SetActiveSafely(p2: false);
	}

	public void UpdateFreshLevelBtnState()
	{
		if (!FreshLevelActivityUITask.IsFreshLevelActivityOpen4Worldmap())
		{
			m_freshLevelButton.SetActiveSafely(p2: false);
			return;
		}
		m_freshLevelButton.SetActiveSafely(p2: true);
		m_freshLevelRed.SetActiveSafely(FreshLevelActivityUITask.HaveRedMark());
	}

	public void UpdateQuShuiLiuShangBtnState()
	{
		if (QuShuiLiuShangUIHelper.CheckOpen())
		{
			m_QuShuiLiuShangButton.SetActiveSafely(p2: true);
			m_QuShuiLiuShangRedMark.SetActiveSafely(QuShuiLiuShangUIHelper.HasRedPoint());
		}
		else
		{
			m_QuShuiLiuShangButton.SetActiveSafely(p2: false);
		}
	}

	public void UpdateLostRewardRetrievalButton()
	{
		m_lostRewardRetrievalButton.SetActiveSafely(LostRewardRetrievalUITask.CanRetrieval(out var _));
		m_lostRewardRetrievalRedPoint.SetActiveSafely(LostRewardRetrievalUITask.HaveRedPoint());
	}

	public void UpdateSpeedUpBtnState()
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_NoviceSpeed, p2: false))
		{
			m_speedGrowButton.SetActiveSafely(p2: false);
			return;
		}
		bool p = m_playerContext.GamePlayer._0024KkD() != null;
		m_speedGrowButton.SetActiveSafely(p);
	}

	public void UpdateGoldWeaponBtnState()
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea, p2: false))
		{
			m_goldweaponButton.SetActiveSafely(p2: false);
			return;
		}
		int p = 210710;
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(p);
		if (activityInfo == null || !activityInfo._0024kke(m_playerContext.GetCurrServerTime()))
		{
			m_goldweaponButton.SetActiveSafely(p2: false);
			return;
		}
		GameObject gameObject = m_goldweaponButton.gameObject.FindChild("RedMark");
		if (gameObject != null)
		{
			gameObject.SetActiveSafely(UnRealSeaManualUITask_V2.HasCanStartLevel(p));
		}
		m_goldweaponButton.SetActiveSafely(p2: true);
	}

	public void Update3cPreHeatBtnState()
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea, p2: false))
		{
			m_3cPreHeatBtn.SetActiveSafely(p2: false);
			return;
		}
		int p = 222012;
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(p);
		if (activityInfo == null || !activityInfo._0024kke(m_playerContext.GetCurrServerTime()))
		{
			m_3cPreHeatBtn.SetActiveSafely(p2: false);
			return;
		}
		GameObject gameObject = m_3cPreHeatBtn.gameObject.FindChild("RedMark");
		if (gameObject != null)
		{
			gameObject.SetActiveSafely(UnRealSeaManualUITask_3CPreHeat.HasCanStartLevel(p));
		}
		m_3cPreHeatBtn.SetActiveSafely(p2: true);
	}

	public void UpdateDouJiangBtnState()
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea, p2: false))
		{
			m_douJiangBtn.SetActiveSafely(p2: false);
			return;
		}
		int p = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_DouJiangYuReActivityId);
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(p);
		if (activityInfo == null || !activityInfo._0024kke(m_playerContext.GetCurrServerTime()))
		{
			m_douJiangBtn.SetActiveSafely(p2: false);
			return;
		}
		GameObject gameObject = m_douJiangBtn.gameObject.FindChild("RedMark");
		if (gameObject != null)
		{
			gameObject.SetActiveSafely(UnRealSeaManualUITask_V2.HasCanStartLevel(p));
		}
		m_douJiangBtn.SetActiveSafely(p2: true);
	}

	public void UpdateShenYunBtnState()
	{
		m_shenYunBtn.SetActiveSafely(JianghuPracticeUtil.GetLimitOpenInfo() != null);
	}

	public void UpdateXunTianJiBtnState()
	{
		UpdateUnrealSeaButtonState(m_xunTianJiBtn.gameObject, ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_XunTianJiActivityId));
	}

	public void UpdateQuHaiBtnState()
	{
		UpdateUnrealSeaButtonState(m_quHaiJiBtn.gameObject, ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_QuHaiActivityId));
	}

	public void UpdateDianCangUnrealSeaBtnState()
	{
		m_dianCangUnrealSeaBtn.SetActiveSafely(p2: false);
	}

	private void UpdateUnrealSeaButtonState(GameObject p1, int p2)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea, p2: false))
		{
			p1.SetActiveSafely(p2: false);
			return;
		}
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(p2);
		if (activityInfo == null || !activityInfo._0024kke(m_playerContext.GetCurrServerTime()))
		{
			p1.SetActiveSafely(p2: false);
			return;
		}
		GameObject gameObject = p1.gameObject.FindChild("RedMark");
		if (gameObject != null)
		{
			gameObject.SetActiveSafely(UnRealSeaManualUITask.HasCanStartLevel(p2));
		}
		p1.SetActiveSafely(p2: true);
	}

	public void UpdateShenQueBtnState()
	{
		NewPlayerGiftUITask.UpdateRedPoint();
		bool p = NewPlayerGiftUITask.NeedShowForCurrentUser();
		m_shenQueBtn.SetActiveSafely(p);
	}

	public void UpdateXiYouBtnState()
	{
		m_xiyouBtn.SetActiveSafely(p2: false);
	}

	public void UpdateSouShenPvPBtnState()
	{
		m_souShenPvPBtn.SetActiveSafely(p2: false);
	}

	public void UpdateSBSectBtnState()
	{
		if (SBSectHomeUIUtil.CheckFunctionIsOff(GameFunctionType.GameFunctionType_SelfBuildSect, p2: false))
		{
			m_sbSectBtn.SetActiveSafely(p2: false);
		}
		else
		{
			m_sbSectBtn.SetActiveSafely(p2: true);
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
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_WorldMapFold, p2: false))
		{
			m_leftButtonGroup.SetToUIStateExtra(m_isArrDown ? "Second" : "First", p2: true);
		}
		else
		{
			m_leftButtonGroup.SetToUIStateExtra("Normal", p2: true);
			Singleton<FunctionOpenManager>.Instance.RefreshGroup(m_leftButtonGroup.gameObject);
		}
		UpdateWebInfoBtn();
	}

	public void UpdateFaBaoLimitOpenBtn()
	{
		bool flag = GameStaticVar.gamePlayer._0024hTD().Any();
		m_faBaoLimitOpenButton.SetActiveSafely(flag);
		if (flag)
		{
			m_faBaoLimitOpenRedMark.SetActiveSafely(FaBaoLimitOpenTipsUITask.IsShowRedPoint());
		}
	}

	public void UpdateBotGameAssistButton()
	{
		BotGameAssistUIUtil.UpdateRedPoint(m_botGameAssistLogBtn.gameObject.activeSelf);
		bool p = BotGameAssistUIUtil.IsFuncOpen();
		m_botGameAssistButton.SetActiveSafely(p);
	}

	public void UpdateBotGameAssistLogRedPoint(bool p1 = false)
	{
		if (!BotGameAssistUIUtil.IsFuncOpen() | p1)
		{
			m_botGameAssistLogBtn.SetActiveSafely(p2: false);
		}
		else if (LocalUserConfig.Instance.Data.BotGameAssistLogRecord.isNotShowTip)
		{
			m_botGameAssistLogBtn.SetActiveSafely(p2: false);
		}
		else if (m_isBotGameAssistLogUser != int.MinValue)
		{
			m_botGameAssistLogBtn.SetActiveSafely(m_isBotGameAssistLogUser >= 0 && BotGameAssistHasNewLog());
			if (m_botGameAssistLogBtn.gameObject.activeSelf)
			{
				m_botGameAssistBtnRed.SetActiveSafely(p2: false);
			}
		}
		else
		{
			BotGameAssistGetUserListNetTask botGameAssistGetUserListNetTask = new BotGameAssistGetUserListNetTask();
			botGameAssistGetUserListNetTask.EventOnStop += BotGameAssistGetUserEnd;
			botGameAssistGetUserListNetTask.Start();
		}
	}

	private void BotGameAssistGetUserEnd(Task p1)
	{
		if (!(p1 is BotGameAssistGetUserListNetTask { Result: 0 } botGameAssistGetUserListNetTask))
		{
			return;
		}
		string selfUserId = GameStaticVar.gamePlayer._0024qkD();
		m_isBotGameAssistLogUser = botGameAssistGetUserListNetTask.UserList.FindIndex((BotGameAssistUserInfo botGameAssistUserInfo) => botGameAssistUserInfo._0024egb() == selfUserId);
		m_botGameAssistLogBtn.SetActiveSafely(p2: false);
		if (m_isBotGameAssistLogUser >= 0)
		{
			m_botGameAssistLogBtn.SetActiveSafely(BotGameAssistHasNewLog());
			if (m_botGameAssistLogBtn.gameObject.activeSelf)
			{
				m_botGameAssistBtnRed.SetActiveSafely(p2: false);
			}
		}
	}

	private bool BotGameAssistHasNewLog()
	{
		List<BotGameAidLogInfo> list = GameStaticVar.gamePlayer._0024cLD();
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
		if (gamePlayer._0024tDe(GameFunctionType.GameFunctionType_WorldMapFortuitous, out var p))
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_OLDWORLDCLASSIC, 1);
			return;
		}
		if (gamePlayer._0024tDe(GameFunctionType.GameFunctionType_Mountain, out p))
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_OLDWORLDCLASSIC, 1);
			return;
		}
		if (gamePlayer._0024tDe(GameFunctionType.GameFunctionType_CliqueChallenge, out p))
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_OLDWORLDCLASSIC, 1);
			return;
		}
		gamePlayer._0024SDe(out var _, out var p3, out var _);
		if (p3 > 0)
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_OLDWORLDCLASSIC, 1);
			return;
		}
		int p5 = Singleton<RedPointSystem>.Instance._0024XPb(RedPointSystem.E_UIList.E_MAIN_STORE_GOLDSTORE_OldWORLDCLASSIC);
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_OLDWORLDCLASSIC, p5);
	}

	public void UpdateDoubleRechargeBtnState()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024vZD().LastOrDefault((ILBOperationalActivityBase iLBOperationalActivityBase2) => iLBOperationalActivityBase2._0024Fke().ActivityClientType == OperationalActivityType.OperationalActivityType_DoubleRecharge);
		if (iLBOperationalActivityBase == null || !OperateActivityUIUtil.IsValidActivity(iLBOperationalActivityBase))
		{
			m_activityDoubleRechargeBtn.SetActiveSafely(p2: false);
			return;
		}
		StoreGiftUtility.GetValidGiftWareItems(StoreId.StoreId_RechargeActivity, out var p);
		List<int> second = iLBOperationalActivityBase._0024Fke().OperationalActivityParms.Select((ActivityParam activityParam) => activityParam.P1).ToList();
		if (p == null)
		{
			m_activityDoubleRechargeBtn.SetActiveSafely(p2: false);
			return;
		}
		if (!p.Select((GiftWareItemData giftWareItemData) => (giftWareItemData.ItemCfg != null) ? giftWareItemData.ItemCfg.ID : 0).ToList().Intersect(second)
			.Any())
		{
			m_activityDoubleRechargeBtn.SetActiveSafely(p2: false);
			return;
		}
		m_activityDoubleRechargeBtn.SetActiveSafely(p2: true);
		string p2 = UIUtility.TimeSpanToString(iLBOperationalActivityBase._0024hke() - GameStaticVar.playerContext.GetCurrServerTime());
		m_activityDoubleRechargeRemainTime.SetTextSafely(p2);
		m_activityDoubleRedPoint.SetActiveSafely(!GameStaticVar.gamePlayer._0024XaD(GameFunctionType.GameFunctionType_DoubleRechargeEntry));
	}

	public void UpdateDelegateMissionBtnState()
	{
		ILBOperationalActivityBase shanHeYiDongActivity = QuShuiLiuShangUIHelper.GetShanHeYiDongActivity();
		bool flag = shanHeYiDongActivity != null && QuShuiLiuShangUIHelper.CheckAndHintEntryActivityOpenCommonLogic(shanHeYiDongActivity, p2: false);
		m_yidongTag.SetActiveSafely(flag);
		if (flag)
		{
			int p = ((shanHeYiDongActivity._0024Fke().OperationalActivityParms.Count > 0) ? shanHeYiDongActivity._0024Fke().OperationalActivityParms.get_Item(0).P1 : 0);
			ConfigDataStringTable configDataStringTable = ConfigDataHelper.ConfigDataLoader.GetConfigDataStringTable(p);
			if (configDataStringTable != null)
			{
				m_yidongText.SetTextSafely(ConfigDataUtils._0024Shb(configDataStringTable.ValueStrKey));
			}
		}
	}

	public void UpdateHeroBtnState()
	{
		ConfigDataHelper.ConfigDataLoader.GetAllConfigDataCharacterStarGrowInfo();
		foreach (BagItem item in GameStaticVar.gamePlayer._0024miD<BagItem>(ItemType.ItemType_CharacterFragment))
		{
			if (!ConfigDataCharacterStarGrowInfo.frag2CharIds.TryGetValue(item.m_itemId, out var value))
			{
				continue;
			}
			foreach (int item2 in value)
			{
				if (GameStaticVar.gamePlayer._0024NND(item2, out var _))
				{
					m_canSummonTag.SetActiveSafely(p2: true);
					return;
				}
			}
		}
		m_canSummonTag.SetActiveSafely(p2: false);
	}

	public void UpdateFestivalState()
	{
		bool flag = FestivalUtility.IsOpen();
		m_framePattern1.SetToUIStateExtra(flag ? "Show" : "Hide");
		Button[] array = new Button[10] { m_dailyTaskButton, m_mailButton, m_friendButton, m_chatButton, m_operateActivityButton, m_arrowDownButton, m_arrowUpButton, m_battleReportButton, m_rankingListButton, m_webInfoButton };
		SetBtnState(m_goldweaponButton, flag, "Spring2024", "New");
		SetBtnState(m_goWorldMapButton, flag, "Spring2025", "4th");
		string p = (WorldMapTask.IsActive ? "NormalBrown" : "4th");
		bool flag2 = flag && !WorldMapTask.IsActive;
		Button[] array2 = array;
		foreach (Button p2 in array2)
		{
			SetBtnState(p2, flag2, "Spring2024", p);
		}
		SetBtnState(m_arrowDownButton, flag2, "SpringFest", p);
		SetBtnState(m_arrowUpButton, flag2, "SpringFest", p);
		if (m_upGroup.gameObject.activeInHierarchy && m_upGroup.GetUIStateDescByName("SpringFest") != null)
		{
			m_upGroup.SetToUIStateExtra(flag2 ? "SpringFest" : "Normal");
		}
	}

	private void SetBtnState(Button p1, bool p2, string p3, string p4)
	{
		if (p1.gameObject.activeInHierarchy)
		{
			CommonUIStateController component = p1.GetComponent<CommonUIStateController>();
			if ((bool)component)
			{
				component.SetToUIStateExtra((p2 && component.GetUIStateDescByName(p3) != null) ? p3 : p4);
			}
		}
	}

	public void UpdateEraState()
	{
		if (!WorldMapTask.IsActive)
		{
			m_eraObj.SetActiveSafely(p2: false);
			return;
		}
		bool p = UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_WorldmapTime, p2: false);
		ConfigDataWorldMapInfo curMapInfo = WorldMapUtil.GetCurMapInfo();
		int groupId = curMapInfo.GroupId;
		ConfigDataWorldGroupInfo configDataWorldGroupInfo = ConfigDataLoader.Instance.GetConfigDataWorldGroupInfo(groupId);
		m_eraObj.SetActiveSafely(p2: true);
		m_eraButton.SetActiveSafely(p);
		bool flag = UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_WorldMapChange, p2: false);
		m_changeCtrl.SetActiveSafely((curMapInfo.Type != WorldMapType.WorldMapType_NewNormal) & flag);
		m_changeButton.SetActiveSafely((curMapInfo.Type != WorldMapType.WorldMapType_NewNormal) & flag);
		if (configDataWorldGroupInfo != null)
		{
			m_eraText.text = configDataWorldGroupInfo.Name;
		}
	}

	public void UpdateHomeBtn()
	{
		m_homeButton.SetActiveSafely(p2: false);
	}

	private void UpdateActiveEntryDummyRedPoitn()
	{
		ActivityIntegrationEntryUtility.UpdateRedPoint();
		if (m_activityDummyRedPoint == null)
		{
			m_activityDummyRedPoint = m_activityIntegrationEntryDummy.GetComponentsInChildren<Transform>(includeInactive: true).FirstOrDefault((Transform p1) => p1.name == "RedMark");
		}
		if (!GameStaticVar.gamePlayer._0024WkD()._0024yKb(RedPointType.RedPointType_Versionpage))
		{
			m_activityDummyRedPoint.SetActiveSafely(p2: false);
		}
		else
		{
			UIUtility.RefreshRedComp(m_activityIntegrationEntryDummy);
		}
	}

	private bool IsHomeBtnShow()
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Home, p2: false))
		{
			return CampMapTask.IsActive;
		}
		return false;
	}
}
