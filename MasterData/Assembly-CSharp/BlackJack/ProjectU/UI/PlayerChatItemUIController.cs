using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.SDK;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;
using gcloud_voice;

namespace BlackJack.ProjectU.UI;

public class PlayerChatItemUIController : ChatItemUIController
{
	private bool m_voiceMessagePlaying;

	private bool m_applyMessageKeyEndToDownloadSound;

	[AutoBind("./Info/RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./Info/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_detailInfoButton;

	[AutoBind("./Info/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headIcon;

	[AutoBind("./Info/CharImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_headFrameDummy;

	[AutoBind("./Info/CharImage/LevelImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_level;

	[AutoBind("./Info/InfoGroup/PlayerNameGroup/NameTagDummy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_nameTagDummy;

	[AutoBind("./Info/InfoGroup/PlayerNameGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_name;

	[AutoBind("./Info/InfoGroup/Title", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_titleRoot;

	[AutoBind("./Info/InfoGroup/Title/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_title;

	[AutoBind("./Info/DetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detailGroup;

	[AutoBind("./Info/DetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_detailButton;

	[AutoBind("./Info/Voice", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_voiceGroup;

	[AutoBind("./Info/Voice/PlayButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_voicePlayButton;

	[AutoBind("./Info/Voice/VoiceRoot/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./Info/Voice/VoiceRoot/VioceImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_vioceImage;

	[AutoBind("./Info/Voice/TranslateButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_voiceTranslateButton;

	[AutoBind("./Info/Voice/TextGoup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_voiceTextGroup;

	[AutoBind("./Info/Voice/TextGoup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_voiceText;

	public override void Init(SmallExpressionParseDesc p1, Image p2)
	{
		base.Init(p1, p2);
		Register();
	}

	public override void Clear()
	{
		base.Clear();
		UnRegister();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		UnRegister();
	}

	private void Register()
	{
		Singleton<EventManager>.Instance._0024Wob<string>(EventID.VoiceChatMessagePlay, EventOnVoiceChatMessagePlay);
		Singleton<EventManager>.Instance._0024wob(EventID.VoiceChatMessageStop, EventOnVoiceChatMessageStop);
		MonoSingleton<GVoiceProxy>.Instance.OnApplyMessageKeyCompleteEvent += ApplyMessageKeyCompleteEventHandler;
	}

	private void UnRegister()
	{
		Singleton<EventManager>.Instance._0024zob<string>(EventID.VoiceChatMessagePlay, EventOnVoiceChatMessagePlay);
		Singleton<EventManager>.Instance._0024Yob(EventID.VoiceChatMessageStop, EventOnVoiceChatMessageStop);
		MonoSingleton<GVoiceProxy>.Instance.OnApplyMessageKeyCompleteEvent -= ApplyMessageKeyCompleteEventHandler;
	}

	public override void UpdateView(ChatInfo p1, bool p2, ChatChannelType p3)
	{
		base.UpdateView(p1, p2, p3);
		m_name.text = p1.m_playerInfo.Name;
		UIUtility.SetPlayerNameplate(m_nameTagDummy, p1.m_playerInfo.EquipTitleId);
		m_level.text = p1.m_playerInfo.Level.ToString();
		m_time.text = $"[{p1.m_sendTime.Hour:00}:{p1.m_sendTime.Minute:00}]";
		UIUtility.SetPlayerHeadIcon(p1.m_playerInfo, m_headIcon, m_rarityImage, m_headFrameDummy);
		RegisterClickEvent();
		switch (p3)
		{
		case ChatChannelType.Guild:
		{
			GuildTitle titleByUserId = GuildUIUtil.GetTitleByUserId(p1.m_playerInfo.UserId);
			m_title.text = GuildUIUtil.GetTitleName(titleByUserId);
			m_titleRoot.SetActiveSafely(p2: true);
			break;
		}
		case ChatChannelType.Team:
		{
			ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
			ISectionTeam sectionTeam = null;
			if (projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null)
			{
				sectionTeam = projectUPlayerContext.GamePlayer._0024lDD();
				if (sectionTeam != null)
				{
					string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_TeamLeader);
					string text2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_TeamMember);
					m_title.text = ((sectionTeam._0024Ljd().UserId == p1.m_playerInfo.UserId) ? text : text2);
				}
			}
			m_titleRoot.SetActiveSafely(sectionTeam != null);
			break;
		}
		default:
			m_titleRoot.SetActiveSafely(p2: false);
			break;
		}
	}

	public override void UpdateHeadIcon(UserSummary p1)
	{
		UIUtility.SetPlayerHeadIcon(p1, m_headIcon, m_rarityImage, m_headFrameDummy);
	}

	private void RegisterClickEvent()
	{
		m_contentText.onLinkClick.RemoveAllListeners();
		m_contentText.onLinkClick.AddListener(OnContentEmojiLinkTextClick);
		m_detailInfoButton.OnClick.RemoveAllListeners();
		m_detailInfoButton.OnClick.AddListener(OnClick2ShowDetailInfo);
		m_voicePlayButton.OnClick.RemoveAllListeners();
		m_voicePlayButton.OnClick.AddListener(OnClickPlayVoiceMessage);
		m_voiceTranslateButton.OnClick.RemoveAllListeners();
		m_voiceTranslateButton.OnClick.AddListener(OnClickTranslateVoiceMessage);
	}

	protected override void UpdateChatInfoWithContentType()
	{
		m_applyMessageKeyEndToDownloadSound = false;
		string text = string.Empty;
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null }))
		{
			return;
		}
		switch (m_chatInfo.m_contentType)
		{
		case ChatContentType.Text:
			m_detailGroup.SetActiveSafely(p2: true);
			m_voiceGroup.SetActiveSafely(p2: false);
			text = ((ChatContentText)m_chatInfo).m_text;
			m_contentText.SetContent(text);
			break;
		case ChatContentType.VoiceFile:
			if (m_chatInfo is ChatContentVoiceFile chatContentVoiceFile)
			{
				m_detailGroup.SetActiveSafely(p2: false);
				m_voiceGroup.SetActiveSafely(p2: true);
				m_voiceTranslateButton.SetActiveSafely(p2: false);
				m_voiceTextGroup.SetActiveSafely(p2: true);
				m_vioceImage.SetToUIStateExtra("Pause");
				text = chatContentVoiceFile.m_text;
				m_voiceText.text = chatContentVoiceFile.m_text;
				m_timeText.text = $"{chatContentVoiceFile.m_duration}\"";
			}
			m_contentText.SetContent(text);
			break;
		case ChatContentType.GuildDelegateMission:
			m_detailGroup.SetActiveSafely(p2: true);
			m_voiceGroup.SetActiveSafely(p2: false);
			if (m_chatInfo is ChatContentGuildDelegateMission chatContentGuildDelegateMission)
			{
				ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(chatContentGuildDelegateMission.DelegateMissionId);
				if (configDataDelegateMissionInfo.Type == DelegateType.DelegateType_Normal)
				{
					string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_MountainRiversShare);
					string arg = ConfigDataUtils._0024Shb(configDataDelegateMissionInfo.NameStrKey);
					text = string.Format(format, arg);
				}
				else if (configDataDelegateMissionInfo.Type == DelegateType.DelegateType_Assist)
				{
					string format2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_MountainRiversAssist);
					string arg2 = ConfigDataUtils._0024Shb(configDataDelegateMissionInfo.NameStrKey);
					string arg3 = "";
					int assistActorid = GuildUIUtil.GetAssistActorid(chatContentGuildDelegateMission.DelegateMissionId);
					ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(assistActorid);
					if (configDataCharacterInfo != null)
					{
						arg3 = ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey);
					}
					text = string.Format(format2, arg2, arg3);
				}
				else
				{
					text = ConfigDataUtils._0024thb(StringTableId.StringTableId_UnknownMountainRiverTask);
				}
			}
			m_contentText.SetBattleHeroEquipmentContentText(text);
			break;
		case ChatContentType.GuildHelpDelegateMission:
			m_detailGroup.SetActiveSafely(p2: true);
			m_voiceGroup.SetActiveSafely(p2: false);
			if (m_chatInfo is ChatContentGuildHelpDelegateMission chatContentGuildHelpDelegateMission)
			{
				ConfigDataDelegateMissionInfo configDataDelegateMissionInfo2 = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(chatContentGuildHelpDelegateMission.DelegateMissionId);
				if (configDataDelegateMissionInfo2.Type == DelegateType.DelegateType_Normal)
				{
					text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MountainRiversShare_Success), chatContentGuildHelpDelegateMission.TargetName);
				}
				else if (configDataDelegateMissionInfo2.Type == DelegateType.DelegateType_Assist)
				{
					text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MountainRiversAssist_Success), chatContentGuildHelpDelegateMission.TargetName);
				}
			}
			m_contentText.SetContent(text);
			break;
		case ChatContentType.SharedArenaReport:
			m_detailGroup.SetActiveSafely(p2: true);
			m_voiceGroup.SetActiveSafely(p2: false);
			if (m_chatInfo is ChatContentArenaSharedReport chatContentArenaSharedReport)
			{
				if (chatContentArenaSharedReport.RecordType == BattleRecordType.ArenaBattle)
				{
					text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ArenaShare), chatContentArenaSharedReport.TargetName, chatContentArenaSharedReport.ReportInstanceId);
				}
				else if (chatContentArenaSharedReport.RecordType == BattleRecordType.PeakArena)
				{
					text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaCommonTips_7), chatContentArenaSharedReport.TargetName, chatContentArenaSharedReport.ReportInstanceId);
				}
				else if (chatContentArenaSharedReport.RecordType == BattleRecordType.PeakArenaPlus)
				{
					text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_PeakArenaCommonTips_7), chatContentArenaSharedReport.TargetName, chatContentArenaSharedReport.ReportInstanceId);
				}
			}
			m_contentText.SetBattleHeroEquipmentContentText(text);
			break;
		case ChatContentType.SharedBattleReportCommon:
			m_detailGroup.SetActiveSafely(p2: true);
			m_voiceGroup.SetActiveSafely(p2: false);
			if (m_chatInfo is ChatContentSharedBattleReportCommon chatContentSharedBattleReportCommon)
			{
				if (chatContentSharedBattleReportCommon.Report.BattleType == BattleType.BattleType_SelfBuildSect)
				{
					text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SBSectReportShareTip1), chatContentSharedBattleReportCommon.Report._0024Eid(m_chatInfo.m_playerInfo.UserId), chatContentSharedBattleReportCommon.Report.InstanceId);
				}
				else if (chatContentSharedBattleReportCommon.Report.BattleType == BattleType.BattleType_SouShenPVPFast)
				{
					text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SouShenReportShareTip), chatContentSharedBattleReportCommon.Report._0024Eid(m_chatInfo.m_playerInfo.UserId), chatContentSharedBattleReportCommon.Report.InstanceId);
				}
			}
			m_contentText.SetBattleHeroEquipmentContentText(text);
			break;
		case ChatContentType.GuildRecruit:
			m_detailGroup.SetActiveSafely(p2: true);
			m_voiceGroup.SetActiveSafely(p2: false);
			if (m_chatInfo is ChatContentGuildRecruit chatContentGuildRecruit)
			{
				text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildRecruitChatTip), chatContentGuildRecruit.GuildId, chatContentGuildRecruit.GuildName);
			}
			m_contentText.SetBattleHeroEquipmentContentText(text);
			break;
		case ChatContentType.Voice:
			break;
		}
	}

	private void OnContentEmojiLinkTextClick(string p1)
	{
		switch (m_chatInfo.m_contentType)
		{
		case ChatContentType.GuildDelegateMission:
			if (m_chatInfo is ChatContentGuildDelegateMission && EventOnLinkTextClick != null)
			{
				EventOnLinkTextClick(LinkTextType.Jump2Guide, p1);
			}
			break;
		case ChatContentType.SharedArenaReport:
		{
			if (!(m_chatInfo is ChatContentArenaSharedReport chatContentArenaSharedReport) || !ulong.TryParse(p1, out var result))
			{
				break;
			}
			if (chatContentArenaSharedReport.RecordType == BattleRecordType.ArenaBattle)
			{
				if (EventOnLinkTextClick != null)
				{
					EventOnLinkTextClick(LinkTextType.ArenaReport, result);
				}
			}
			else if (chatContentArenaSharedReport.RecordType == BattleRecordType.PeakArena)
			{
				if (EventOnLinkTextClick != null)
				{
					EventOnLinkTextClick(LinkTextType.PeakArenaReport, result);
				}
			}
			else if (chatContentArenaSharedReport.RecordType == BattleRecordType.PeakArenaPlus && EventOnLinkTextClick != null)
			{
				EventOnLinkTextClick(LinkTextType.PeakArenaReport, result);
			}
			break;
		}
		case ChatContentType.SharedBattleReportCommon:
		{
			if (m_chatInfo is ChatContentSharedBattleReportCommon chatContentSharedBattleReportCommon && ulong.TryParse(p1, out var _) && EventOnLinkTextClick != null)
			{
				EventOnLinkTextClick(LinkTextType.CommonReport, chatContentSharedBattleReportCommon.Report);
			}
			break;
		}
		case ChatContentType.GuildRecruit:
			if (m_chatInfo is ChatContentGuildRecruit && EventOnLinkTextClick != null)
			{
				EventOnLinkTextClick(LinkTextType.GuildRecruit, p1);
			}
			break;
		case ChatContentType.GuildHelpDelegateMission:
		case ChatContentType.VoiceFile:
			break;
		}
	}

	protected void OnClickPlayVoiceMessage()
	{
		if (m_voiceMessagePlaying)
		{
			m_voiceMessagePlaying = false;
			MonoSingleton<GVoiceProxy>.Instance.Play(p1: false);
			AudioPlayUtility.SetMuteState(p1: false, p2: false, p3: false, p4: false);
			m_vioceImage.SetToUIStateExtra("Pause");
		}
		else if (m_chatInfo is ChatContentVoiceFile chatContentVoiceFile && MonoSingleton<GVoiceProxy>.Instance.Download(chatContentVoiceFile.m_fileUrl) == 12291)
		{
			m_applyMessageKeyEndToDownloadSound = true;
			MonoSingleton<GVoiceProxy>.Instance.ApplyMessageKey();
		}
	}

	private void ApplyMessageKeyCompleteEventHandler(GCloudVoiceCompleteCode p1)
	{
		if (m_applyMessageKeyEndToDownloadSound)
		{
			m_applyMessageKeyEndToDownloadSound = false;
			if (m_chatInfo is ChatContentVoiceFile chatContentVoiceFile)
			{
				MonoSingleton<GVoiceProxy>.Instance.Download(chatContentVoiceFile.m_fileUrl);
			}
		}
	}

	protected void OnClickTranslateVoiceMessage()
	{
		if (m_chatInfo is ChatContentVoiceFile)
		{
			m_voiceTextGroup.SetActiveSafely(p2: true);
			m_voiceTranslateButton.SetActiveSafely(p2: false);
		}
	}

	private void EventOnVoiceChatMessagePlay(string p1)
	{
		if (m_chatInfo is ChatContentVoiceFile chatContentVoiceFile && chatContentVoiceFile.m_fileUrl == p1)
		{
			if (m_vioceImage != null)
			{
				m_vioceImage.SetToUIStateExtra("Playing");
			}
			m_voiceMessagePlaying = true;
		}
		else
		{
			if (m_vioceImage != null)
			{
				m_vioceImage.SetToUIStateExtra("Pause");
			}
			m_voiceMessagePlaying = false;
		}
	}

	private void EventOnVoiceChatMessageStop()
	{
		if (m_voiceMessagePlaying)
		{
			m_vioceImage.SetToUIStateExtra("Pause");
			m_voiceMessagePlaying = false;
		}
	}
}
