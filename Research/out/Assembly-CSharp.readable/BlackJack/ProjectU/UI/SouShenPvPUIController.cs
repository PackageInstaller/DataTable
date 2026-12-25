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
		GameObject p = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodSkillDescUIPrefab.prefab"), gameObject.transform);
		m_skillDescCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardSkillDetailUIController>(p);
		m_skillDescCtrl.SetActiveSafely(p2: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(int p1, SouShenPVPAlterEffectInfo p2)
	{
		m_alterEffectInfo = p2;
		ConfigDataSouShenPVPConstInfo configDataSouShenPVPConstInfo = ConfigDataLoader.Instance.GetConfigDataSouShenPVPConstInfo(p1);
		DateTime dateTime = Convert.ToDateTime(configDataSouShenPVPConstInfo.PVPStartDate);
		DateTime dateTime2 = Convert.ToDateTime(configDataSouShenPVPConstInfo.PVPEndDate);
		string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_PlayerCardNameTip1);
		m_timeText.text = string.Format(format, dateTime.Month, dateTime.Day, dateTime.Hour, dateTime.Minute, dateTime2.Month, dateTime2.Day, dateTime2.Hour, dateTime2.Minute);
		m_matchTimeText.text = configDataSouShenPVPConstInfo.MatchDesc;
		ConfigDataSouShenPVPAlterEffectInfo configDataSouShenPVPAlterEffectInfo = ConfigDataLoader.Instance.GetConfigDataSouShenPVPAlterEffectInfo(p2.EffectId);
		m_effectNameText.text = configDataSouShenPVPAlterEffectInfo.Name;
		m_effectDescText.text = configDataSouShenPVPAlterEffectInfo.Description;
		if (!string.IsNullOrEmpty(configDataSouShenPVPAlterEffectInfo.Icon))
		{
			m_effectImage.sprite = AssetUtility.GetSprite(configDataSouShenPVPAlterEffectInfo.Icon);
		}
		UpdateAlterEffectTime();
		m_cardEditButton.SetActiveSafely(p2.CardGroupSelectType == SouShenPVPCardGroupSelectType.SouShenPVPCardGroupSelectType_ClientSelectPVECardGroup);
		int weekFirstWinState = GameStaticVar.gamePlayer._0024DFe().PVPInfo.WeekFirstWinState;
		DateTime weekFirstWinDate = GameStaticVar.gamePlayer._0024DFe().PVPInfo.WeekFirstWinDate;
		bool flag = SouShenUIUtility.IsCrossWeek(weekFirstWinDate, GameStaticVar.playerContext.GetCurrServerTime());
		CommonUIStateController rewardButtonStateCtrl = m_rewardButtonStateCtrl;
		string p3;
		if (weekFirstWinState == 1)
		{
			p3 = "CanGet";
		}
		else
		{
			p3 = ((weekFirstWinDate != DateTime.MinValue && !flag) ? "Open" : "Normal");
		}
		rewardButtonStateCtrl.SetToUIStateExtra(p3);
	}

	public void SetPanelState(bool p1, bool p2)
	{
		CommonUIStateController matchButtonStateCtrl = m_matchButtonStateCtrl;
		string p3;
		if (p1)
		{
			p3 = ((!p2) ? "Start" : "Cancel");
		}
		else
		{
			p3 = "None";
		}
		matchButtonStateCtrl.SetToUIStateExtra(p3);
		CommonUIStateController effectGroupStateCtrl = m_effectGroupStateCtrl;
		string p4;
		if (p1)
		{
			p4 = ((!p2) ? "Noraml" : "Search");
		}
		else
		{
			p4 = "Closure";
		}
		effectGroupStateCtrl.SetToUIStateExtra(p4);
		m_bgStateCtrl.SetToUIStateExtra((!p2) ? "Normal" : "Match");
		m_leftButtonGroup.SetActiveSafely(!p2);
		m_backButton.SetActiveSafely(!p2);
		m_cardEditButtonRoot.SetActiveSafely(!p2);
	}

	public void UpdateMatchingTime(int p1, DateTime p2)
	{
		TimeSpan timeSpan = new TimeSpan(0, 0, p1);
		m_expectWaitingTimeText.text = $"{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
		TimeSpan timeSpan2 = GameStaticVar.playerContext.GetCurrServerTime() - p2;
		m_waitedTimeText.text = $"{timeSpan2.Minutes:D2}:{timeSpan2.Seconds:D2}";
	}

	public void UpdateAlterEffectTime()
	{
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (m_alterEffectInfo != null && currServerTime <= m_alterEffectInfo.EndDate)
		{
			TimeSpan p = m_alterEffectInfo.EndDate - currServerTime;
			m_effectLeftTimeText.text = UIUtility.TimeSpanToString(p);
		}
	}

	public void ShowSkillDesc(int p1, SkillTypeEnum p2)
	{
		m_skillDescCtrl.ShowSkillDesc(p1, p2);
	}

	public void ShowBufDesc(int p1)
	{
		m_skillDescCtrl.ShowSingleBufDesc(p1);
	}
}
