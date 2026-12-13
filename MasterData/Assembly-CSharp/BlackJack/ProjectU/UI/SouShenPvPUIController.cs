using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenPvPUIController : UIControllerBase
{
	private SouShenPVPAlterEffectInfo m_alterEffectInfo;

	private SouShenCardSkillDetailUIController m_skillDescCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/RightButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_matchButtonStateCtrl;

	[AutoBind("./Root/BGGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bgStateCtrl;

	[AutoBind("./Root/RightButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_matchButton;

	[AutoBind("./Root/LowerRightButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardEditButtonRoot;

	[AutoBind("./Root/LowerRightButton/EditButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cardEditButton;

	[AutoBind("./Root/LowerLeftButton/BattleReportButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_battleReportButton;

	[AutoBind("./Root/LowerLeftButton/FristWinButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardButton;

	[AutoBind("./Root/LowerLeftButton/FristWinButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rewardButtonStateCtrl;

	[AutoBind("./Root/BackGroup/ButtonImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/MiddleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_effectGroupStateCtrl;

	[AutoBind("./Root/MiddleGroup/RuleGroup/BGImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_effectDescText;

	[AutoBind("./Root/MiddleGroup/TimeReminder/TimeGroup/TimeText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_effectLeftTimeText;

	[AutoBind("./Root/MiddleGroup/TimeReminder/TopicText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_effectNameText;

	[AutoBind("./Root/MiddleGroup/LimitedTime", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./Root/MiddleGroup/Countdown/Circle/TextGroup/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_expectWaitingTimeText;

	[AutoBind("./Root/MiddleGroup/Countdown/Circle/AlreadyUsedUp", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_waitedTimeText;

	[AutoBind("./Root/OverallName/TipsButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./Root/LowerLeftButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftButtonGroup;

	[AutoBind("./Root/MiddleGroup/MiddleGroup/CardImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_effectImage;

	[AutoBind("./Root/MiddleGroup/TimeGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_matchTimeText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodSkillDescUIPrefab.prefab"), base.gameObject.transform);
		m_skillDescCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardSkillDetailUIController>(gameObject);
		m_skillDescCtrl.SetActiveSafely(_1: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanel(int _1, SouShenPVPAlterEffectInfo _1)
	{
		m_alterEffectInfo = _1;
		ConfigDataSouShenPVPConstInfo configDataSouShenPVPConstInfo = ConfigDataLoader.Instance.GetConfigDataSouShenPVPConstInfo(_1);
		DateTime dateTime = Convert.ToDateTime(configDataSouShenPVPConstInfo.PVPStartDate);
		DateTime dateTime2 = Convert.ToDateTime(configDataSouShenPVPConstInfo.PVPEndDate);
		string format = ConfigDataUtils._0024nGb(StringTableId.StringTableId_PlayerCardNameTip1);
		m_timeText.text = string.Format(format, dateTime.Month, dateTime.Day, dateTime.Hour, dateTime.Minute, dateTime2.Month, dateTime2.Day, dateTime2.Hour, dateTime2.Minute);
		m_matchTimeText.text = configDataSouShenPVPConstInfo.MatchDesc;
		ConfigDataSouShenPVPAlterEffectInfo configDataSouShenPVPAlterEffectInfo = ConfigDataLoader.Instance.GetConfigDataSouShenPVPAlterEffectInfo(_1.EffectId);
		m_effectNameText.text = configDataSouShenPVPAlterEffectInfo.Name;
		m_effectDescText.text = configDataSouShenPVPAlterEffectInfo.Description;
		if (!string.IsNullOrEmpty(configDataSouShenPVPAlterEffectInfo.Icon))
		{
			m_effectImage.sprite = AssetUtility.GetSprite(configDataSouShenPVPAlterEffectInfo.Icon);
		}
		UpdateAlterEffectTime();
		m_cardEditButton.SetActiveSafely(_1.CardGroupSelectType == SouShenPVPCardGroupSelectType.SouShenPVPCardGroupSelectType_ClientSelectPVECardGroup);
		int weekFirstWinState = GameStaticVar.gamePlayer._0024vee().PVPInfo.WeekFirstWinState;
		DateTime weekFirstWinDate = GameStaticVar.gamePlayer._0024vee().PVPInfo.WeekFirstWinDate;
		bool flag = SouShenUIUtility.IsCrossWeek(weekFirstWinDate, GameStaticVar.playerContext.GetCurrServerTime());
		CommonUIStateController rewardButtonStateCtrl = m_rewardButtonStateCtrl;
		string text;
		if (weekFirstWinState == 1)
		{
			text = "CanGet";
		}
		else
		{
			text = ((weekFirstWinDate != DateTime.MinValue && !flag) ? "Open" : "Normal");
		}
		rewardButtonStateCtrl.SetToUIStateExtra(text);
	}

	public void SetPanelState(bool _1, bool _1)
	{
		CommonUIStateController matchButtonStateCtrl = m_matchButtonStateCtrl;
		string text;
		if (_1)
		{
			text = ((!_1) ? "Start" : "Cancel");
		}
		else
		{
			text = "None";
		}
		matchButtonStateCtrl.SetToUIStateExtra(text);
		CommonUIStateController effectGroupStateCtrl = m_effectGroupStateCtrl;
		string text2;
		if (_1)
		{
			text2 = ((!_1) ? "Noraml" : "Search");
		}
		else
		{
			text2 = "Closure";
		}
		effectGroupStateCtrl.SetToUIStateExtra(text2);
		m_bgStateCtrl.SetToUIStateExtra((!_1) ? "Normal" : "Match");
		m_leftButtonGroup.SetActiveSafely(!_1);
		m_backButton.SetActiveSafely(!_1);
		m_cardEditButtonRoot.SetActiveSafely(!_1);
	}

	public void UpdateMatchingTime(int _1, DateTime _1)
	{
		TimeSpan timeSpan = new TimeSpan(0, 0, _1);
		m_expectWaitingTimeText.text = $"{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
		TimeSpan timeSpan2 = GameStaticVar.playerContext.GetCurrServerTime() - _1;
		m_waitedTimeText.text = $"{timeSpan2.Minutes:D2}:{timeSpan2.Seconds:D2}";
	}

	public void UpdateAlterEffectTime()
	{
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (m_alterEffectInfo != null && currServerTime <= m_alterEffectInfo.EndDate)
		{
			TimeSpan timeSpan = m_alterEffectInfo.EndDate - currServerTime;
			m_effectLeftTimeText.text = UIUtility.TimeSpanToString(timeSpan);
		}
	}

	public void ShowSkillDesc(int _1, SkillTypeEnum _1)
	{
		m_skillDescCtrl.ShowSkillDesc(_1, _1);
	}

	public void ShowBufDesc(int _1)
	{
		m_skillDescCtrl.ShowSingleBufDesc(_1);
	}
}
