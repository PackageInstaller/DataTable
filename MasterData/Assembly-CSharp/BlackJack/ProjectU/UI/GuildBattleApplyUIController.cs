using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guild.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleApplyUIController : UIControllerBase
{
	private DateTime m_endTime;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail/NextSeasonStartTimeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_nextSeasonCtrl;

	[AutoBind("./Detail/NextSeasonStartTimeGroup/NoticGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_noticeCtrl;

	[AutoBind("./Detail/BottomGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bottomCtrl;

	[AutoBind("./Detail/TitleGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./BlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./Detail/BottomGroup/AutoSignUp", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_autoSign;

	[AutoBind("./Detail/BottomGroup/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_signBtn;

	[AutoBind("./Detail/BottomGroup/RegisteredGroup/Signed", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_memberSign;

	[AutoBind("./Detail/PlayerInfoGroup/RewardPreviewButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardBtn;

	[AutoBind("./Detail/PlayerInfoGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_guildName;

	[AutoBind("./Detail/PlayerInfoGroup/StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starGroup;

	[AutoBind("./Detail/PlayerInfoGroup/BGGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starBGGroup;

	[AutoBind("./Detail/PlayerInfoGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelName;

	[AutoBind("./Detail/PlayerInfoGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	[AutoBind("./Detail/PlayerInfoGroup/CharImage/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarity;

	[AutoBind("./Detail/PlayerInfoGroup/CharImage/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_head;

	[AutoBind("./Detail/PlayerInfoGroup/CharImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_headFrame;

	[AutoBind("./Detail/NextSeasonStartTimeGroup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeTxt;

	private void OnDisable()
	{
		CancelInvoke();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_stateCtrl, _1 ? "Show" : "Close"));
	}

	public void UpdateView()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IGuild guild = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024mxd() : null);
		if (projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null || guild == null)
		{
			return;
		}
		ConfigDataGuildBattleInfo guildBattleConfig = GuildBattleMainUIUtil.GetGuildBattleConfig();
		DateTime currServerTime = projectUPlayerContext.GetCurrServerTime();
		GuildBattleEntityStaticInfo guildBattleEntityStaticInfo = guild.GetGuildBattleEntityStaticInfo();
		bool num = guildBattleConfig == null || currServerTime < guildBattleConfig.ApplyStartTime || currServerTime > guildBattleConfig.ApplyFinishTime;
		bool flag = !GuildBattleMainUIUtil.HaveCloseNextSeason();
		bool flag2 = GuildBattleMainUIUtil.isMeChairOrViceChair();
		bool flag3 = !num & flag;
		UIUtility.SetPlayerHead(GuildUIUtil.GetChairmanSummaryInfo(), m_head, m_rarity, m_headFrame);
		GuildBattleMainUIUtil.ShowGuildBattleGrade(m_starGroup, m_starBGGroup, m_icon, m_levelName);
		m_guildName.text = guild._0024WAC();
		m_nextSeasonCtrl.SetToUIStateExtra(flag ? "Season" : "NoSeason");
		CancelInvoke();
		if (flag)
		{
			m_endTime = GuildBattleMainUIUtil.GetNextSeasonStartTime();
			TimeSpan timeSpan = m_endTime - currServerTime;
			if (timeSpan.TotalHours > 1.0)
			{
				m_timeTxt.text = UIUtility.TimeSpanToString4(timeSpan);
			}
			else
			{
				InvokeRepeating("UpdateTimeTxt", 0f, 1f);
			}
		}
		if (GuildBattleMainUIUtil.isInvalidStage())
		{
			m_noticeCtrl.SetToUIStateExtra("NotJion");
		}
		else
		{
			m_noticeCtrl.SetActiveSafely(_1: false);
		}
		if (flag2)
		{
			if (flag3)
			{
				m_bottomCtrl.SetToUIStateExtra("AutoSignUp");
				CommonUIStateController component = m_signBtn.GetComponent<CommonUIStateController>();
				if (guildBattleEntityStaticInfo.ApplyInfo.IsApply)
				{
					component.SetToUIStateExtra("Cancel");
				}
				else
				{
					component.SetToUIStateExtra("SignUp");
				}
			}
			else
			{
				m_bottomCtrl.SetToUIStateExtra("Expired");
				m_noticeCtrl.SetToUIStateExtra("CannotCancel");
			}
			m_autoSign.isOn = guildBattleEntityStaticInfo.ApplyInfo.IsAutoApply;
		}
		else
		{
			m_bottomCtrl.SetToUIStateExtra("Registered");
			m_memberSign.SetActiveSafely(guildBattleEntityStaticInfo.ApplyInfo.IsApply);
		}
		m_rewardBtn.SetActiveSafely(GuildBattleMainUIUtil.isInvalidStage());
	}

	private void UpdateTimeTxt()
	{
		DateTime dateTime = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext) ? projectUPlayerContext.GetCurrServerTime() : DateTime.Now);
		TimeSpan timeSpan = m_endTime - dateTime;
		string empty = string.Empty;
		empty = UIUtility.TimeSpanToString4(timeSpan);
		if (string.IsNullOrEmpty(empty))
		{
			empty = "0" + ConfigDataUtils._0024nGb(StringTableId.StringTableId_Time_Second);
		}
		if (null != m_timeTxt)
		{
			m_timeTxt.text = empty;
		}
	}
}
