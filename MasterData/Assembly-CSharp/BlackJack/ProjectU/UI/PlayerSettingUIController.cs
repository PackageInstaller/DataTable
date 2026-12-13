using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class PlayerSettingUIController : UIControllerBase
{
	public enum SettingPanelType
	{
		Basic,
		Battle,
		Push,
		RedPoint
	}

	public PlayerSettingUITask m_ownerTask;

	private SettingPanelType m_settingPanelType;

	[AutoBind("./ToggleState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_toggleState;

	[AutoBind("./Detail/BattlePanel/Detail/BattleSpeedGroup1/OneSpeedToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_speed1ToggleEx;

	[AutoBind("./Detail/BattlePanel/Detail/BattleSpeedGroup1/TwoSpeedToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_speed2ToggleEx;

	[AutoBind("./Detail/BattlePanel/Detail/BattleSpeedGroup1/ThreeSpeedToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_speed3ToggleEx;

	[AutoBind("./Detail/BattlePanel/Detail/BattleAniGroup/OnlySelfToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_battleMineButton;

	[AutoBind("./Detail/BattlePanel/Detail/BattleAniGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_battleCloseButton;

	[AutoBind("./Detail/BattlePanel/Detail/BattleAniGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_battleOpenBUtton;

	[AutoBind("./Detail/BattlePanel/Detail/SpecialAniGroup/OnlySelfToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_specialAniMineButton;

	[AutoBind("./Detail/BattlePanel/Detail/SpecialAniGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_specialAniCloseButton;

	[AutoBind("./Detail/BattlePanel/Detail/SpecialAniGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_specialAniOpenButton;

	[AutoBind("./Detail/BGImages/GMButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_gmOpenButton;

	[AutoBind("./Detail/BasicPanelScrollView/Viewport/Content/BasicPanel/Detail/SaveElectricityGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_fpsClose;

	[AutoBind("./Detail/BasicPanelScrollView/Viewport/Content/BasicPanel/Detail/SaveElectricityGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_fpsOpen;

	[AutoBind("./Detail/BasicPanelScrollView/Viewport/Content/BasicPanel/Detail/SaveElectricityGroup/OnlyfightToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_fpsBattleOpen;

	[AutoBind("./Detail/BasicPanelScrollView/Viewport/Content/BasicPanel/Detail/SaveElectricityGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fpsGroup;

	[AutoBind("./Detail/BasicPanelScrollView/Viewport/Content/BasicPanel/Detail/ResolutionGroup/HighToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_resolutionHigh;

	[AutoBind("./Detail/BasicPanelScrollView/Viewport/Content/BasicPanel/Detail/ResolutionGroup/NormalToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_resolutionNormal;

	[AutoBind("./Detail/BasicPanelScrollView/Viewport/Content/BasicPanel/Detail/PicGroup/LowToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_qualityToggleLow;

	[AutoBind("./Detail/BasicPanelScrollView/Viewport/Content/BasicPanel/Detail/PicGroup/HighToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_qualityToggleHigh;

	[AutoBind("./Detail/BasicPanelScrollView/Viewport/Content/BasicPanel/Detail/PicGroup/MiddleToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_qualityToggleMiddle;

	[AutoBind("./Detail/BasicPanelScrollView/Viewport/Content/BasicPanel/Detail/PicGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_qualityGroup;

	[AutoBind("./Detail/BasicPanelScrollView/Viewport/Content/BasicPanel/Detail/LanguageGroup/Quiet", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_voiceQuietImage;

	[AutoBind("./Detail/BasicPanelScrollView/Viewport/Content/BasicPanel/Detail/LanguageGroup/Sound", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_voiceSoundImage;

	[AutoBind("./Detail/BasicPanelScrollView/Viewport/Content/BasicPanel/Detail/LanguageGroup/Slider", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_voiceSlider;

	[AutoBind("./Detail/BasicPanelScrollView/Viewport/Content/BasicPanel/Detail/SoundEffectGroup/Quiet", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_soundHaveQuietImage;

	[AutoBind("./Detail/BasicPanelScrollView/Viewport/Content/BasicPanel/Detail/SoundEffectGroup/Sound", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_soundHaveImage;

	[AutoBind("./Detail/BasicPanelScrollView/Viewport/Content/BasicPanel/Detail/SoundEffectGroup/Slider", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_soundSlider;

	[AutoBind("./Detail/BasicPanelScrollView/Viewport/Content/BasicPanel/Detail/MusicGroup/Quiet", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_soundQuietImage;

	[AutoBind("./Detail/BasicPanelScrollView/Viewport/Content/BasicPanel/Detail/MusicGroup/Sound", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_soundImage;

	[AutoBind("./Detail/BasicPanelScrollView/Viewport/Content/BasicPanel/Detail/MusicGroup/Slider", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_musicSlider;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgButton;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_quitButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail/BGImages/ToggleGroup/SetUpToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_setUpToggle;

	[AutoBind("./Detail/BGImages/ToggleGroup/BattleToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_battleToggle;

	[AutoBind("./Detail/BGImages/ToggleGroupBack/HeadToggle (1)", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_BattleToggleBG;

	[AutoBind("./Detail/BGImages/ToggleGroup/PropellingToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_propellingToggle;

	[AutoBind("./Detail/BGImages/ToggleGroupBack/HeadToggle (2)", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propellingToggleBG;

	[AutoBind("./Detail/BGImages/ToggleGroup/RedPointToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_redPointToggle;

	[AutoBind("./Detail/BGImages/ToggleGroupBack/HeadToggle (3)", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redPointToggleBG;

	[AutoBind("./Detail/BasicPanelScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_basicPanelScrollView;

	[AutoBind("./Detail/BasicPanelScrollView/Viewport/Content/UploadButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_uploadLogButton;

	[AutoBind("./Detail/NoticPanel/TitleGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_noticeTitleTxt;

	[AutoBind("./Detail/NoticPanel/Detail/CompletedGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_completedGroup;

	[AutoBind("./Detail/NoticPanel/Detail/CompletedGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_completeOpenToggle;

	[AutoBind("./Detail/NoticPanel/Detail/CompletedGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_completeCloseToggle;

	[AutoBind("./Detail/NoticPanel/Detail/OpenGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_openGroup;

	[AutoBind("./Detail/NoticPanel/Detail/OpenGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_guideOpenToggle;

	[AutoBind("./Detail/NoticPanel/Detail/OpenGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_guideCloseToggle;

	[AutoBind("./Detail/BattlePanel/Detail/PredictionGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_predictOpenToggle;

	[AutoBind("./Detail/BattlePanel/Detail/PredictionGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_predictCloseToggle;

	[AutoBind("./Detail/BattlePanel/Detail/RestrainMagnification/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_keZhiOpenToggle;

	[AutoBind("./Detail/BattlePanel/Detail/RestrainMagnification/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_keZhiCloseToggle;

	[AutoBind("./Detail/NoticPanel/Detail/RoastFishGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_roastFishGroup;

	[AutoBind("./Detail/NoticPanel/Detail/RoastFishGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_roastFisOpenToggle;

	[AutoBind("./Detail/NoticPanel/Detail/RoastFishGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_roastFisCloseToggle;

	[AutoBind("./Detail/NoticPanel/Detail/PowerGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_powerGroup;

	[AutoBind("./Detail/NoticPanel/Detail/PowerGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_powerOpenToggle;

	[AutoBind("./Detail/NoticPanel/Detail/PowerGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_powerCloseToggle;

	[AutoBind("./Detail/NoticPanel/PushButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_pushButton;

	[AutoBind("./Detail/NoticPanel/PushButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_pushRedmark;

	[AutoBind("./Detail/NoticPanel/Detail/BeginGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_beginOpenToggle;

	[AutoBind("./Detail/NoticPanel/Detail/BeginGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_beginCloseToggle;

	[AutoBind("./Detail/NoticPanel/Detail/BeginGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_beginGroup;

	[AutoBind("./Detail/BasicPanelScrollView/Viewport/Content/BasicPanel/Detail/ColorWeakGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_colorWeakOpenToggle;

	[AutoBind("./Detail/BasicPanelScrollView/Viewport/Content/BasicPanel/Detail/ColorWeakGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_colorWeakCloseToggle;

	[AutoBind("./Detail/BattlePanel/Detail/PvpGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_pvpGroup;

	[AutoBind("./Detail/BattlePanel/Detail/PvpGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_pvpOpenToggle;

	[AutoBind("./Detail/BattlePanel/Detail/PvpGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_pvpCloseToggle;

	[AutoBind("./Detail/BasicPanelScrollView/Viewport/Content/BasicPanel/Detail/SpeedGroup/Times2Toggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_times2Toggle;

	[AutoBind("./Detail/BasicPanelScrollView/Viewport/Content/BasicPanel/Detail/SpeedGroup/Times1Toggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_times1Toggle;

	[AutoBind("./Detail/RedPointPanel/PresetGroup/AllToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_allOpenToggle;

	[AutoBind("./Detail/RedPointPanel/PresetGroup/OnlyRewardToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_onlyRewardToggle;

	[AutoBind("./Detail/RedPointPanel/PresetGroup/CustomizeToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_customizeToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/LiliianGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_dailyOpenToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/LiliianGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_dailyCloseToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/MailGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_mailOpenToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/MailGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_mailCloseToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/TiandigeGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_guildOpenToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/TiandigeGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_guildCloseToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/ShanhezhiGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_shanHeZhiOpenToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/ShanhezhiGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_shanHeZhiCloseToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/WangdingGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_wangDingOpenToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/WangdingGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_wangDingCloseToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/LiexingGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_lieXingOpenToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/LiexingGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_lieXingCloseToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/JiaoyiGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_storeOpenToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/JiaoyiGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_storeCloseToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/ZhaohuanGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_zhaoHuanOpenToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/ZhaohuanGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_zhaoHuanCloseToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/BeibaoGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bagOpenToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/BeibaoGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bagCloseToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/JiaoseGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_characterOpenToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/JiaoseGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_characterCloseToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/HuodongGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_activityOpenToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/HuodongGroup/RewardToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_activityRewardToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/HuodongGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_activityCloseToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/ShiZhiXiGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_shiZhiXiOpenToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/ShiZhiXiGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_shiZhiXiCloseToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/YiWenGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_yiWenOpenToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/YiWenGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_yiWenCloseToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/JiangHuGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_jiangHuOpenToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/JiangHuGroup/RewardToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_jiangHuRewardToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/JiangHuGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_jiangHuCloseToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/ZhuLuGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_zhuLuOpenToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/ZhuLuGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_zhuLuCloseToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/BoXunGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_boXunOpenToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/BoXunGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_boXunCloseToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/SouShenGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_souShenOpenToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/SouShenGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_souShenCloseToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/ZiXunGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_ziXunOpenToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/ZiXunGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_ziXunCloseToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/DuoChangGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_duoChangOpenToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/DuoChangGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_duoChangCloseToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/QiYuGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_qiYuOpenToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/QiYuGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_qiYuCloseToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/BanBenGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_banBenOpenToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/BanBenGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_banBenCloseToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/HomeGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_homeOpenToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/HomeGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_homeCloseToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/FriendGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_friendOpenToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/FriendGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_friendCloseToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/ChatGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_chatOpenToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/ChatGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_chatCloseToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/ZhanBaoGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_zhanBaoOpenToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/ZhanBaoGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_zhanBaoCloseToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/BookGroup/OpenToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bookOpenToggle;

	[AutoBind("./Detail/RedPointPanel/ScrollRect/Viewport/Content/BookGroup/CloseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bookCloseToggle;

	[AutoBind("./Detail/RedPointPanel/Text01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tipText1;

	[AutoBind("./Detail/RedPointPanel/Text02", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tipText2;

	private bool IsPlayerInfoInit => GameManager.Instance.PlayerContext is ProjectUPlayerContext;

	private bool IsRedPointInfoInit
	{
		get
		{
			if (m_playerBasicRedPointInfo != null)
			{
				return m_playerBasicRedPointInfo.Inited;
			}
			return false;
		}
	}

	public PlayerBasicRedPointInfo m_playerBasicRedPointInfo => m_ownerTask.m_playerRedPointInfo;

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public UIProcess CreateShowUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
		UpdateBasicSetting();
		UpdateBattleSetting();
		UpdatePushSetting();
		UpdateRedPointSetting();
	}

	public void SetPanelChg(SettingPanelType _1)
	{
		if (m_settingPanelType != _1)
		{
			m_settingPanelType = _1;
			UpdatePanelType();
			UpdateView();
		}
	}

	public void CleanCahce()
	{
		m_settingPanelType = SettingPanelType.Basic;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_setUpToggle.onClick.AddListener(() =>
		{
			SetPanelChg(SettingPanelType.Basic);
		});
		m_battleToggle.onClick.AddListener(() =>
		{
			SetPanelChg(SettingPanelType.Battle);
		});
		m_propellingToggle.onClick.AddListener(() =>
		{
			SetPanelChg(SettingPanelType.Push);
		});
		m_redPointToggle.onClick.AddListener(() =>
		{
			SetPanelChg(SettingPanelType.RedPoint);
		});
		GetChildByPath("./Detail/BasicPanelScrollView/Viewport/Content/PrivacySettingButton").GetComponent<ButtonEx>().onClick.AddListener(() =>
		{
			Singleton<SDKProxy>.Instance.PrivacyShow();
		});
		GetChildByPath("./Detail/BasicPanelScrollView/Viewport/Content/PrivacyInitializationButton").GetComponent<ButtonEx>().onClick.AddListener(() =>
		{
			MessageBox.Show("您正在尝试撤回您对隐私政策的授权。\n若确认，您需要重启客户端，并重新确认隐私政策内容后才可进入游戏。", () =>
			{
				Singleton<SDKProxy>.Instance.DoSetExtData(string.Empty, "cleanPrivacy");
				Application.Quit();
			}, null);
		});
		string channelID = Singleton<SDKProxy>.Instance.GetChannelID();
		string text = StringTableId.StringTableId_SettingNoticeTitle0.GetString();
		if (channelID == "2010571001")
		{
			text = StringTableId.StringTableId_SettingNoticeTitle1.GetString();
		}
		m_noticeTitleTxt.SetTextSafely(text);
	}

	private void UpdatePanelType()
	{
		SetBtnSel(m_setUpToggle, m_settingPanelType == SettingPanelType.Basic);
		SetBtnSel(m_battleToggle, m_settingPanelType == SettingPanelType.Battle);
		SetBtnSel(m_propellingToggle, m_settingPanelType == SettingPanelType.Push);
		SetBtnSel(m_redPointToggle, m_settingPanelType == SettingPanelType.RedPoint);
		if (m_settingPanelType == SettingPanelType.Basic)
		{
			m_toggleState.SetToUIStateExtra("Basic");
		}
		else if (m_settingPanelType == SettingPanelType.Battle)
		{
			m_toggleState.SetToUIStateExtra("Battle");
		}
		else if (m_settingPanelType == SettingPanelType.Push)
		{
			m_toggleState.SetToUIStateExtra("Notice");
		}
		else if (m_settingPanelType == SettingPanelType.RedPoint)
		{
			m_toggleState.SetToUIStateExtra("RedPoint");
		}
	}

	private void UpdateBasicSetting()
	{
		m_musicSlider.value = LocalConfig.Instance.Data.MusicVolume;
		m_soundSlider.value = LocalConfig.Instance.Data.SoundVolumn;
		m_voiceSlider.value = LocalConfig.Instance.Data.VoiceVolume;
		SetBtnSel(m_qualityToggleHigh, _1: false);
		SetBtnSel(m_qualityToggleMiddle, _1: false);
		SetBtnSel(m_qualityToggleLow, _1: false);
		switch (Singleton<QualityManager>.Instance.CurrentQuality)
		{
		case QualityManager.EQuality.ELow:
			SetBtnSel(m_qualityToggleLow, _1: true);
			break;
		case QualityManager.EQuality.EMiddle:
			SetBtnSel(m_qualityToggleMiddle, _1: true);
			break;
		case QualityManager.EQuality.EHigh:
			SetBtnSel(m_qualityToggleHigh, _1: true);
			break;
		}
		SetBtnSel(m_fpsClose, _1: false);
		SetBtnSel(m_fpsOpen, _1: false);
		SetBtnSel(m_fpsBattleOpen, _1: false);
		switch (Singleton<QualityManager>.Instance.CurrentFps)
		{
		case QualityManager.EFps.ENormal:
			SetBtnSel(m_fpsClose, _1: true);
			break;
		case QualityManager.EFps.EHigh:
			SetBtnSel(m_fpsOpen, _1: true);
			break;
		case QualityManager.EFps.EBattleHigh:
			SetBtnSel(m_fpsBattleOpen, _1: true);
			break;
		}
		SetBtnSel(m_resolutionHigh, _1: false);
		SetBtnSel(m_resolutionNormal, _1: false);
		switch (Singleton<QualityManager>.Instance.CurrentResolution)
		{
		case QualityManager.EResolution.ENormal:
			SetBtnSel(m_resolutionNormal, _1: true);
			break;
		case QualityManager.EResolution.EHigh:
			SetBtnSel(m_resolutionHigh, _1: true);
			break;
		}
		SetBtnSel(m_colorWeakCloseToggle, !LocalConfig.Instance.Data.GetColorWeakness());
		SetBtnSel(m_colorWeakOpenToggle, LocalConfig.Instance.Data.GetColorWeakness());
	}

	private void UpdateBattleSetting()
	{
		m_battleToggle.SetActiveSafely(IsPlayerInfoInit);
		m_BattleToggleBG.SetActiveSafely(IsPlayerInfoInit);
		SetBtnSel(m_speed1ToggleEx, _1: false);
		SetBtnSel(m_speed2ToggleEx, _1: false);
		SetBtnSel(m_speed3ToggleEx, _1: false);
		SetBtnSel(m_battleMineButton, _1: false);
		SetBtnSel(m_battleCloseButton, _1: false);
		SetBtnSel(m_battleOpenBUtton, _1: false);
		SetBtnSel(m_specialAniMineButton, _1: false);
		SetBtnSel(m_specialAniCloseButton, _1: false);
		SetBtnSel(m_specialAniOpenButton, _1: false);
		SetBtnSel(m_times1Toggle, _1: false);
		SetBtnSel(m_times2Toggle, _1: false);
		if (LocalUserConfig.Instance != null && LocalUserConfig.Instance.Data != null)
		{
			if (LocalUserConfig.Instance.Data.CombatSpeed == 1)
			{
				SetBtnSel(m_speed1ToggleEx, _1: true);
			}
			else if (LocalUserConfig.Instance.Data.CombatSpeed == 2)
			{
				SetBtnSel(m_speed2ToggleEx, _1: true);
			}
			else
			{
				SetBtnSel(m_speed3ToggleEx, _1: true);
			}
			switch (LocalUserConfig.Instance.Data.CombatAniMode)
			{
			case 0:
				SetBtnSel(m_battleOpenBUtton, _1: true);
				break;
			case 1:
				SetBtnSel(m_battleCloseButton, _1: true);
				break;
			case 2:
				SetBtnSel(m_battleMineButton, _1: true);
				break;
			}
			switch (LocalUserConfig.Instance.Data.CombatSpecialAniMode)
			{
			case 0:
				SetBtnSel(m_specialAniOpenButton, _1: true);
				break;
			case 1:
				SetBtnSel(m_specialAniCloseButton, _1: true);
				break;
			case 2:
				SetBtnSel(m_specialAniMineButton, _1: true);
				break;
			}
			SetBtnSel(m_predictOpenToggle, LocalUserConfig.Instance.Data.CombatPredict == 1);
			SetBtnSel(m_predictCloseToggle, LocalUserConfig.Instance.Data.CombatPredict == 0);
			SetBtnSel(m_keZhiOpenToggle, LocalUserConfig.Instance.Data.CombatKeZhi == 1);
			SetBtnSel(m_keZhiCloseToggle, LocalUserConfig.Instance.Data.CombatKeZhi == 0);
			SetBtnSel(m_times1Toggle, LocalUserConfig.Instance.Data.SpeedUp == 0);
			SetBtnSel(m_times2Toggle, LocalUserConfig.Instance.Data.SpeedUp > 0);
		}
		bool flag = true;
		if (m_playerContext != null && m_playerContext.GamePlayer != null)
		{
			flag = m_playerContext.GamePlayer._0024fjD();
		}
		SetBtnSel(m_pvpOpenToggle, flag);
		SetBtnSel(m_pvpCloseToggle, !flag);
	}

	private void UpdatePushSetting()
	{
		m_pushRedmark.SetActiveSafely(PlayerPushSettingUIUtil.HaveRedPoint());
		m_pushButton.SetActiveSafely(PlayerPushSettingUITask.IsShowPushBtn());
		m_propellingToggle.SetActiveSafely(PlayerPushSettingUITask.IsShowPushBtn());
		m_propellingToggleBG.SetActiveSafely(PlayerPushSettingUITask.IsShowPushBtn());
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			IEnumerable<SystemPushType> enumerable = projectUPlayerContext.GamePlayer._0024Gzd();
			SetGroupSelect(m_completedGroup, enumerable != null && enumerable.Contains(SystemPushType.SystemPushType_DelegateMissionCompleted));
			SetGroupSelect(m_openGroup, enumerable != null && enumerable.Contains(SystemPushType.SystemPushType_GuildOptionalMission));
			SetGroupSelect(m_roastFishGroup, enumerable != null && enumerable.Contains(SystemPushType.SystemPushType_FoodEnergy));
			SetGroupSelect(m_powerGroup, enumerable != null && enumerable.Contains(SystemPushType.SystemPushType_EnergyFull));
			SetGroupSelect(m_beginGroup, enumerable != null && enumerable.Contains(SystemPushType.SystemPushType_PeakArenaPlayOff));
		}
	}

	private void UpdateRedPointSetting()
	{
		m_redPointToggle.SetActiveSafely(IsRedPointInfoInit);
		m_redPointToggleBG.SetActiveSafely(IsRedPointInfoInit);
		if (IsRedPointInfoInit)
		{
			SetBtnSel(m_dailyOpenToggle, m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Mission));
			SetBtnSel(m_dailyCloseToggle, !m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Mission));
			SetBtnSel(m_mailOpenToggle, m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Mail));
			SetBtnSel(m_mailCloseToggle, !m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Mail));
			SetBtnSel(m_guildOpenToggle, m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Guild));
			SetBtnSel(m_guildCloseToggle, !m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Guild));
			SetBtnSel(m_shanHeZhiOpenToggle, m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Travel));
			SetBtnSel(m_shanHeZhiCloseToggle, !m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Travel));
			SetBtnSel(m_wangDingOpenToggle, m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Mix));
			SetBtnSel(m_wangDingCloseToggle, !m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Mix));
			SetBtnSel(m_lieXingOpenToggle, m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Star));
			SetBtnSel(m_lieXingCloseToggle, !m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Star));
			SetBtnSel(m_storeOpenToggle, m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Trend));
			SetBtnSel(m_storeCloseToggle, !m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Trend));
			SetBtnSel(m_zhaoHuanOpenToggle, m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Gacha));
			SetBtnSel(m_zhaoHuanCloseToggle, !m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Gacha));
			SetBtnSel(m_bagOpenToggle, m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Bag));
			SetBtnSel(m_bagCloseToggle, !m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Bag));
			SetBtnSel(m_characterOpenToggle, m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Character));
			SetBtnSel(m_characterCloseToggle, !m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Character));
			SetBtnSel(m_activityOpenToggle, m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Activity));
			SetBtnSel(m_activityRewardToggle, m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_ActivityReward) && !m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Activity));
			SetBtnSel(m_activityCloseToggle, !m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Activity) && !m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_ActivityReward));
			SetBtnSel(m_shiZhiXiOpenToggle, m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_ShiStory));
			SetBtnSel(m_shiZhiXiCloseToggle, !m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_ShiStory));
			SetBtnSel(m_yiWenOpenToggle, m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_UnnormalStory));
			SetBtnSel(m_yiWenCloseToggle, !m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_UnnormalStory));
			SetBtnSel(m_jiangHuOpenToggle, m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Society));
			SetBtnSel(m_jiangHuRewardToggle, m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_SocietyReward) && !m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Society));
			SetBtnSel(m_jiangHuCloseToggle, !m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Society) && !m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_SocietyReward));
			SetBtnSel(m_zhuLuOpenToggle, m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_PVP));
			SetBtnSel(m_zhuLuCloseToggle, !m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_PVP));
			SetBtnSel(m_boXunOpenToggle, m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_FakePVP));
			SetBtnSel(m_boXunCloseToggle, !m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_FakePVP));
			SetBtnSel(m_souShenOpenToggle, m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Card));
			SetBtnSel(m_souShenCloseToggle, !m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Card));
			SetBtnSel(m_ziXunOpenToggle, m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Info));
			SetBtnSel(m_ziXunCloseToggle, !m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Info));
			SetBtnSel(m_duoChangOpenToggle, m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_PVPbutton));
			SetBtnSel(m_duoChangCloseToggle, !m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_PVPbutton));
			SetBtnSel(m_qiYuOpenToggle, m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Speical));
			SetBtnSel(m_qiYuCloseToggle, !m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Speical));
			SetBtnSel(m_banBenOpenToggle, m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Versionpage));
			SetBtnSel(m_banBenCloseToggle, !m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Versionpage));
			SetBtnSel(m_homeOpenToggle, m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Home));
			SetBtnSel(m_homeCloseToggle, !m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Home));
			SetBtnSel(m_friendOpenToggle, m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Friend));
			SetBtnSel(m_friendCloseToggle, !m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Friend));
			SetBtnSel(m_chatOpenToggle, m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Talk));
			SetBtnSel(m_chatCloseToggle, !m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Talk));
			SetBtnSel(m_zhanBaoOpenToggle, m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Report));
			SetBtnSel(m_zhanBaoCloseToggle, !m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Report));
			SetBtnSel(m_bookOpenToggle, m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Book));
			SetBtnSel(m_bookCloseToggle, !m_playerBasicRedPointInfo._0024skb(RedPointType.RedPointType_Book));
			if (m_playerBasicRedPointInfo.RedPoints.IsSupersetOf(PlayerSettingUITask.m_allRedPointList))
			{
				SetBtnSel(m_allOpenToggle, _1: true);
				SetBtnSel(m_onlyRewardToggle, _1: false);
				SetBtnSel(m_customizeToggle, _1: false);
				m_customizeToggle.SetActiveSafely(_1: false);
			}
			else if (m_playerBasicRedPointInfo.RedPoints.SetEquals(PlayerSettingUITask.m_onlyRewardRedPointList))
			{
				SetBtnSel(m_allOpenToggle, _1: false);
				SetBtnSel(m_onlyRewardToggle, _1: true);
				SetBtnSel(m_customizeToggle, _1: false);
				m_customizeToggle.SetActiveSafely(_1: false);
			}
			else
			{
				SetBtnSel(m_allOpenToggle, _1: false);
				SetBtnSel(m_onlyRewardToggle, _1: false);
				SetBtnSel(m_customizeToggle, _1: true);
				m_customizeToggle.SetActiveSafely(_1: true);
			}
		}
	}

	private void SetGroupSelect(GameObject _1, bool _1)
	{
		GameObject gameObject = GameObjectUtility.FindChildGameObject_R(_1, "OpenToggle");
		GameObject gameObject2 = GameObjectUtility.FindChildGameObject_R(_1, "CloseToggle");
		SetBtnSel(gameObject, _1);
		SetBtnSel(gameObject2, !_1);
	}

	private void SetBtnSel(Button _1, bool _1)
	{
		CommonUIStateController componentInChildren = _1.GetComponentInChildren<CommonUIStateController>();
		if ((bool)componentInChildren)
		{
			componentInChildren.SetToUIStateExtra(_1 ? "Select" : "Unselect", true);
		}
	}

	private void SetBtnSel(GameObject _1, bool _1)
	{
		CommonUIStateController componentInChildren = _1.GetComponentInChildren<CommonUIStateController>();
		if ((bool)componentInChildren)
		{
			componentInChildren.SetToUIStateExtra(_1 ? "Select" : "Unselect", true);
		}
	}

	public void ResetToTop()
	{
		m_basicPanelScrollView.normalizedPosition = Vector2.one;
	}

	public void SetRedPointSettingTip()
	{
		m_tipText1.SetTextSafely(StringTableId.StringTableId_RedPointSettingTip1.GetString());
		m_tipText2.SetTextSafely(StringTableId.StringTableId_RedPointSettingTip2.GetString());
	}
}
