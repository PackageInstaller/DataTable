using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.SDK;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;
using gcloud_voice;

namespace BlackJack.ProjectU.UI;

public sealed class ChatUITask(string p1) : UITask(p1)
{
	private ChatNetHandlerWrapBase m_netHandler;

	private float m_recordingTime;

	private bool m_realStartRecording;

	private bool m_translateCompleted;

	private bool m_uploadCompleted;

	private string m_fileId;

	private string m_voiceTranslateText;

	private bool m_isTalkButtonDown;

	private bool m_isExitTalkButtonRect;

	private float m_voiceMessageMinTime;

	private float m_voiceMessageMaxTime;

	private PlayerSimpleInfoUITask m_playerSimpleUITask;

	private float m_lastSendWorldChangeMessage;

	private float m_lastCDTime;

	private readonly List<ChatInfo> m_chatItemInfos = new List<ChatInfo>();

	private ChatChannelType m_curChatChannel = ChatChannelType.World;

	private UserSummary m_curWisperChatPlayer;

	private ChatUIController m_mainCtrl;

	private const string OpenChatChannel = "OpenChatChannel";

	private const string OpenChatHandler = "handler";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ChatUILayer",
			m_layerResPath = ConstDefine.m_chatUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ChatUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ChatUIController"),
			m_ctrlName = "ChatUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ChatUITask StartTask(ChatChannelType? p1 = null, ChatNetHandlerWrapBase p2 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(ChatUITask).Name);
		if (p1.HasValue)
		{
			uIIntentCustom.SetParam("OpenChatChannel", (int)p1.Value);
		}
		uIIntentCustom.SetParam("handler", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is ChatUITask result))
		{
			Debug.LogError("start ChatUITask error! ");
			return null;
		}
		return result;
	}

	public static ChatUITask StartPrivateChat(UserSummary p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext && p1 != null)
		{
			projectUPlayerContext.GamePlayer._0024JVd(p1);
		}
		return StartTask(ChatChannelType.Wisper);
	}

	public static void StopUITask()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(ChatUITask).Name, p2: false) is ChatUITask chatUITask)
		{
			if (!chatUITask.m_isOpeningUI)
			{
				chatUITask.Pause();
			}
			else
			{
				chatUITask.m_isNeedCloseOnPostUpdateViewEnd = true;
			}
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalysisUIIntentInfo(p1);
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalysisUIIntentInfo(p1);
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AudioPlayUtility.EnterCurrentUIAndLowerEnvSound();
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnPause()
	{
		if (m_playerSimpleUITask != null)
		{
			m_playerSimpleUITask.ClosePanel();
			m_playerSimpleUITask = null;
		}
		if (m_playerContext != null)
		{
			m_playerContext.SaveChatHistoryData();
		}
		OnClose();
		base.OnPause();
	}

	protected override void OnStop()
	{
		if (m_playerSimpleUITask != null)
		{
			m_playerSimpleUITask.ClosePanel();
			m_playerSimpleUITask = null;
		}
		OnClose();
		base.OnStop();
	}

	private void OnClose()
	{
		MonoSingleton<GVoiceProxy>.Instance.Play(p1: false);
		AudioPlayUtility.SetMuteState(p1: false, p2: false, p3: false, p4: false);
		if (m_realStartRecording)
		{
			m_isTalkButtonDown = false;
			m_realStartRecording = false;
			MonoSingleton<GVoiceProxy>.Instance.Record(p1: false);
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetTalkGroupState(ChatTalkGroupTipType.StopRecord);
			}
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as ChatUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_closeButton", OnCloseButtonClick);
				m_mainCtrl.SetButtonClickListener("m_hideButton", OnCloseButtonClick);
				m_mainCtrl.SetButtonClickListener("m_sendButton", OnSendButtonClick);
			}
		}
	}

	protected override void UpdateView()
	{
		if (m_playerContext == null || m_playerContext.GamePlayer == null)
		{
			return;
		}
		if (!m_netHandler.CanChangeChannel(m_curChatChannel, p2: false))
		{
			m_curChatChannel = ChatChannelType.World;
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_CHAT_PRIVATE, m_playerContext.GetNewMessagePlayerCount(ChatChannelType.Wisper));
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_GUILDCHAT_GUILD, m_playerContext.GamePlayer._0024lVd(ChatChannelType.Guild));
		PlayUIProcess(m_mainCtrl.CreateShowUIProcess(p1: true));
		m_chatItemInfos.Clear();
		switch (m_curChatChannel)
		{
		case ChatChannelType.Team:
		case ChatChannelType.Guild:
		case ChatChannelType.World:
		case ChatChannelType.System:
		case ChatChannelType.Recruit:
			m_chatItemInfos.AddRange(m_netHandler.GetLocalChatInfo(m_curChatChannel));
			m_playerContext.GamePlayer._0024LVd(m_curChatChannel);
			break;
		case ChatChannelType.Wisper:
			m_curWisperChatPlayer = m_playerContext.GamePlayer._0024kVd();
			if (m_curWisperChatPlayer != null)
			{
				m_chatItemInfos.AddRange(m_netHandler.GetLocalChatInfo(m_curChatChannel));
				m_playerContext.GamePlayer._0024LVd(ChatChannelType.Wisper, m_curWisperChatPlayer.UserId);
			}
			m_mainCtrl.UpdateRedPointState(m_playerContext.GetNewMessagePlayerCount(ChatChannelType.Wisper));
			break;
		}
		m_mainCtrl.UpdateChatChannel(m_curChatChannel, m_curWisperChatPlayer);
		m_mainCtrl.UpdateInfo(m_chatItemInfos, 0, p3: true);
		m_mainCtrl.SetTalkGroupVisible(m_netHandler.IsVoiceEnable());
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_CHAT_PRIVATE, m_playerContext.GetNewMessagePlayerCount(ChatChannelType.Wisper));
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_GUILDCHAT_GUILD, m_playerContext.GamePlayer._0024lVd(ChatChannelType.Guild));
		MonoSingleton<GVoiceProxy>.Instance.InitGVoice(m_playerContext.GamePlayer._0024qkD());
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		m_voiceMessageMinTime = (float)ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_VoiceMessageTimeMinDuration) / 1000f;
		m_voiceMessageMaxTime = (float)ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_VoiceMessageTimeMaxDuration) / 1000f;
	}

	protected override void RegisterPlayerContextEvents()
	{
		m_netHandler.RegisterEvents(OnReceiveChatMsg, SendMsgCallBack);
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnChatChannelChange += OnChatChannelChange;
			m_mainCtrl.EventOnChangeWisperChatPlayer += OnChangeWisperChatPlayer;
			m_mainCtrl.EventOnShowPlayerDetail += OnShowPlayerDetailInfo;
			m_mainCtrl.EventOnLinkTextClick += OnLinkTextClick;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnTalkButtonClickDown += OnTalkButtonClickDown;
			m_mainCtrl.EventOnTalkButtonClickUp += OnTalkButtonClickUp;
			m_mainCtrl.EventOnExitTalkButtonClick += OnExitTalkButton;
			m_mainCtrl.EventOnEnterTalkButtonClick += OnEnterTalkButton;
		}
		MonoSingleton<GVoiceProxy>.Instance.OnApplyMessageKeyCompleteEvent += ApplyMessageKeyCompleteEventHandler;
		MonoSingleton<GVoiceProxy>.Instance.OnUploadReccordFileCompleteEvent += UploadReccordFileCompleteEventHandler;
		MonoSingleton<GVoiceProxy>.Instance.OnDownloadRecordFileCompleteEvent += DownloadRecordFileCompleteEventHandler;
		MonoSingleton<GVoiceProxy>.Instance.OnPlayRecordFileCompleteEvent += PlayRecordFileCompleteEventHandler;
		MonoSingleton<GVoiceProxy>.Instance.OnStreamSpeechToTextEvent += StreamSpeechToTextEventHandler;
		Singleton<EventManager>.Instance._0024Wob<UserSummary>(EventID.PlayerSimpleUI_PrivateChat, OnChangeWisperChatPlayer);
	}

	protected override void UnregisterPlayerContextEvents()
	{
		m_netHandler.UnRegisterEvents();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnChatChannelChange -= OnChatChannelChange;
			m_mainCtrl.EventOnChangeWisperChatPlayer -= OnChangeWisperChatPlayer;
			m_mainCtrl.EventOnShowPlayerDetail -= OnShowPlayerDetailInfo;
			m_mainCtrl.EventOnLinkTextClick -= OnLinkTextClick;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnTalkButtonClickDown -= OnTalkButtonClickDown;
			m_mainCtrl.EventOnTalkButtonClickUp -= OnTalkButtonClickUp;
			m_mainCtrl.EventOnExitTalkButtonClick -= OnExitTalkButton;
			m_mainCtrl.EventOnEnterTalkButtonClick -= OnEnterTalkButton;
		}
		MonoSingleton<GVoiceProxy>.Instance.OnApplyMessageKeyCompleteEvent -= ApplyMessageKeyCompleteEventHandler;
		MonoSingleton<GVoiceProxy>.Instance.OnUploadReccordFileCompleteEvent -= UploadReccordFileCompleteEventHandler;
		MonoSingleton<GVoiceProxy>.Instance.OnDownloadRecordFileCompleteEvent -= DownloadRecordFileCompleteEventHandler;
		MonoSingleton<GVoiceProxy>.Instance.OnPlayRecordFileCompleteEvent -= PlayRecordFileCompleteEventHandler;
		MonoSingleton<GVoiceProxy>.Instance.OnStreamSpeechToTextEvent -= StreamSpeechToTextEventHandler;
		Singleton<EventManager>.Instance._0024zob<UserSummary>(EventID.PlayerSimpleUI_PrivateChat, OnChangeWisperChatPlayer);
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_realStartRecording)
		{
			m_mainCtrl.TickMic(m_recordingTime, m_voiceMessageMaxTime);
			m_recordingTime += Time.unscaledDeltaTime;
			if (m_recordingTime >= m_voiceMessageMaxTime)
			{
				m_mainCtrl.SetTalkGroupState(ChatTalkGroupTipType.TimeOut);
				StartToSendVoiceMessage();
			}
		}
	}

	private void OnCloseButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateShowUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnSendButtonClick(UIControllerBase p1)
	{
		if (!(Time.realtimeSinceStartup - m_lastCDTime < 0.5f))
		{
			m_lastCDTime = Time.realtimeSinceStartup;
			string text = CommonUtility.FilterEmoji(m_mainCtrl.GetChatMessage());
			if (string.IsNullOrEmpty(text))
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_Chat_EnemyMessage);
				return;
			}
			if (text.Length > CommonUtility.GetConstValue(ConfigableConstId.ConfigableConstId_ChatMessageMaxLength))
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_Chat_TextTooLong);
				return;
			}
			m_fileId = string.Empty;
			Send(text);
		}
	}

	private void OnChatChannelChange(ChatChannelType p1)
	{
		if (!m_netHandler.CanChangeChannel(p1, p2: true))
		{
			m_mainCtrl.ManualUpdateToggle(m_curChatChannel, p2: false);
			if (Time.realtimeSinceStartup - m_lastCDTime > 0.5f)
			{
				m_lastCDTime = Time.realtimeSinceStartup;
			}
			if (p1 == ChatChannelType.Guild)
			{
				m_playerContext.GamePlayer._0024LVd(ChatChannelType.Guild);
				Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_GUILDCHAT_GUILD, 0);
			}
		}
		else
		{
			m_curChatChannel = p1;
			StartUpdatePipeLine(null, p2: true);
		}
	}

	private void OnChangeWisperChatPlayer(UserSummary p1)
	{
		if (p1 != null)
		{
			m_curWisperChatPlayer = p1;
			m_curChatChannel = ChatChannelType.Wisper;
			m_playerContext.GamePlayer._0024JVd(m_curWisperChatPlayer);
			StartUpdatePipeLine(null, p2: true);
		}
	}

	private void OnTalkButtonClickDown()
	{
		if (!m_isTalkButtonDown && CanSendMessage(p1: true))
		{
			if (m_curChatChannel == ChatChannelType.Wisper && m_curWisperChatPlayer != null && !m_curWisperChatPlayer.Online)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ChatWisperOfflineVoiceTip);
				return;
			}
			m_realStartRecording = false;
			m_isTalkButtonDown = true;
			m_isExitTalkButtonRect = false;
			m_recordingTime = 0f;
			MonoSingleton<GVoiceProxy>.Instance.ApplyMessageKey();
		}
	}

	private void OnTalkButtonClickUp()
	{
		if (!m_realStartRecording)
		{
			m_isTalkButtonDown = false;
			m_isExitTalkButtonRect = false;
		}
		else if (!m_isTalkButtonDown)
		{
			m_realStartRecording = false;
		}
		else if (m_isExitTalkButtonRect)
		{
			m_isTalkButtonDown = false;
			m_realStartRecording = false;
			AudioPlayUtility.SetMuteState(p1: false, p2: false, p3: false, p4: false);
			m_mainCtrl.SetTalkGroupState(ChatTalkGroupTipType.Cancel);
			MonoSingleton<GVoiceProxy>.Instance.Record(p1: false);
		}
		else if (m_recordingTime < m_voiceMessageMinTime)
		{
			m_isTalkButtonDown = false;
			m_realStartRecording = false;
			AudioPlayUtility.SetMuteState(p1: false, p2: false, p3: false, p4: false);
			m_mainCtrl.SetTalkGroupState(ChatTalkGroupTipType.TimeShort);
			MonoSingleton<GVoiceProxy>.Instance.Record(p1: false);
		}
		else
		{
			StartToSendVoiceMessage();
		}
	}

	private void StartToSendVoiceMessage()
	{
		m_isTalkButtonDown = false;
		m_realStartRecording = false;
		AudioPlayUtility.SetMuteState(p1: false, p2: false, p3: false, p4: false);
		m_mainCtrl.SetTalkGroupState(ChatTalkGroupTipType.StopRecord);
		m_uploadCompleted = false;
		m_translateCompleted = false;
		MonoSingleton<GVoiceProxy>.Instance.Record(p1: false);
		MonoSingleton<GVoiceProxy>.Instance.Upload((int)m_curChatChannel);
	}

	private void OnEnterTalkButton()
	{
		if (m_isTalkButtonDown)
		{
			m_isExitTalkButtonRect = false;
			if (m_realStartRecording)
			{
				m_mainCtrl.SetTalkGroupState(ChatTalkGroupTipType.TryResume);
			}
		}
	}

	private void OnExitTalkButton()
	{
		if (m_isTalkButtonDown)
		{
			m_isExitTalkButtonRect = true;
			if (m_realStartRecording)
			{
				m_mainCtrl.SetTalkGroupState(ChatTalkGroupTipType.TryCancel);
			}
		}
	}

	private void ApplyMessageKeyCompleteEventHandler(GCloudVoiceCompleteCode p1)
	{
		if (m_isTalkButtonDown)
		{
			AudioPlayUtility.SetMuteState(p1: true, p2: true, p3: true, p4: true);
			int num = MonoSingleton<GVoiceProxy>.Instance.Record(p1: true);
			switch (num)
			{
			case 0:
				m_realStartRecording = true;
				m_mainCtrl.TickMic(0f, m_voiceMessageMaxTime);
				m_mainCtrl.SetTalkGroupState(ChatTalkGroupTipType.StartRecord);
				break;
			case 12291:
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_ChatTip1));
				MonoSingleton<GVoiceProxy>.Instance.Record(p1: false);
				AudioPlayUtility.SetMuteState(p1: false, p2: false, p3: false, p4: false);
				break;
			default:
			{
				GCloudVoiceErr gCloudVoiceErr = (GCloudVoiceErr)num;
				TipWindowUITask.ShowTipWindow(gCloudVoiceErr.ToString());
				MonoSingleton<GVoiceProxy>.Instance.Record(p1: false);
				AudioPlayUtility.SetMuteState(p1: false, p2: false, p3: false, p4: false);
				break;
			}
			}
		}
	}

	private void UploadReccordFileCompleteEventHandler(GCloudVoiceCompleteCode p1, string p2, string p3)
	{
		if (p1 != GCloudVoiceCompleteCode.GV_ON_UPLOAD_RECORD_DONE)
		{
			TipWindowUITask.ShowTipWindow(p1.ToString());
		}
		m_fileId = p3;
		m_uploadCompleted = true;
		TranslateAndUploadAllCompleted();
	}

	private void StreamSpeechToTextEventHandler(GCloudVoiceCompleteCode p1, int p2, string p3, string p4)
	{
		if (p1 != GCloudVoiceCompleteCode.GV_ON_RSTT_SUCC)
		{
			TipWindowUITask.ShowTipWindow(p1.ToString());
		}
		m_voiceTranslateText = p3;
		m_translateCompleted = true;
		TranslateAndUploadAllCompleted();
	}

	private void DownloadRecordFileCompleteEventHandler(GCloudVoiceCompleteCode p1, string p2, string p3)
	{
		if (p1 != GCloudVoiceCompleteCode.GV_ON_DOWNLOAD_RECORD_DONE)
		{
			TipWindowUITask.ShowTipWindow(p1.ToString());
		}
		MonoSingleton<GVoiceProxy>.Instance.Play(p1: false);
		Singleton<EventManager>.Instance._0024BOb(EventID.VoiceChatMessagePlay, p3);
		MonoSingleton<GVoiceProxy>.Instance.Play(p1: true, (int)m_curChatChannel);
		AudioPlayUtility.SetMuteState(p1: true, p2: true, p3: true, p4: true);
	}

	private void PlayRecordFileCompleteEventHandler(GCloudVoiceCompleteCode p1, string p2)
	{
		Singleton<EventManager>.Instance._0024bOb(EventID.VoiceChatMessageStop);
		AudioPlayUtility.SetMuteState(p1: false, p2: false, p3: false, p4: false);
		MonoSingleton<GVoiceProxy>.Instance.Play(p1: false);
	}

	private void TranslateAndUploadAllCompleted()
	{
		if (m_uploadCompleted && m_translateCompleted)
		{
			m_uploadCompleted = false;
			m_translateCompleted = false;
			Send(m_voiceTranslateText);
		}
	}

	public void ReqLiveAuth(Action p1)
	{
		m_corutineHelper.StartCorutine(SyncReqMicrophone(p1));
	}

	private IEnumerator SyncReqMicrophone(Action p1)
	{
		yield return Application.RequestUserAuthorization(UserAuthorization.Microphone);
		yield return 0;
		yield return Application.RequestUserAuthorization(UserAuthorization.Microphone);
		_ = Microphone.devices;
		yield return 0;
		if (Application.HasUserAuthorization(UserAuthorization.Microphone))
		{
			p1?.Invoke();
		}
	}

	private void ArenaBattleReportPlayBack(ulong p1)
	{
		ArenaBattleReportPlayBackDataReqNetTask arenaBattleReportPlayBackDataReqNetTask = new ArenaBattleReportPlayBackDataReqNetTask(p1);
		arenaBattleReportPlayBackDataReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is ArenaBattleReportPlayBackDataReqNetTask arenaBattleReportPlayBackDataReqNetTask2))
			{
				Debug.LogError("ArenaBattleReportPlayBackDataReqNetTask == null");
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildNetworkTypeError));
			}
			else if (arenaBattleReportPlayBackDataReqNetTask2.IsNetworkError)
			{
				Debug.LogError("ArenaBattleReportPlayBackDataReqNetTask.IsNetworkError");
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024Thb(arenaBattleReportPlayBackDataReqNetTask2.Result));
			}
			else if (arenaBattleReportPlayBackDataReqNetTask2.Result == 0)
			{
				ArenaHelper._0024keb(arenaBattleReportPlayBackDataReqNetTask2.Report, p2: false);
			}
		};
		arenaBattleReportPlayBackDataReqNetTask.Start();
	}

	private void Send(string p1)
	{
		if (!CanSendMessage(p1: true))
		{
			return;
		}
		ChatInfo p2 = (string.IsNullOrEmpty(m_fileId) ? ((ChatInfo)new ChatContentText
		{
			m_contentType = ChatContentType.Text,
			m_text = p1
		}) : ((ChatInfo)new ChatContentVoiceFile
		{
			m_contentType = ChatContentType.VoiceFile,
			m_text = p1,
			m_fileUrl = m_fileId,
			m_duration = Mathf.FloorToInt(Mathf.Clamp(m_recordingTime + 0.5f, 1f, m_voiceMessageMaxTime))
		}));
		switch (m_curChatChannel)
		{
		case ChatChannelType.Wisper:
			if (m_curWisperChatPlayer == null)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_Chat_SelectPrivatePlayer));
				return;
			}
			break;
		case ChatChannelType.System:
		case ChatChannelType.Recruit:
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_Chat_UnavailableChannel));
			return;
		}
		string p3 = ((m_curChatChannel == ChatChannelType.Wisper && m_curWisperChatPlayer != null) ? m_curWisperChatPlayer.UserId : string.Empty);
		m_netHandler.SendChatMsg(m_curChatChannel, p2, p3);
	}

	private void SendMsgCallBack(ChatChannelType p1, string p2, int p3)
	{
		if (p3 == 0)
		{
			m_mainCtrl.ClearAndFocusInputField();
			if (p1 == ChatChannelType.World)
			{
				m_lastSendWorldChangeMessage = Time.realtimeSinceStartup;
			}
		}
	}

	private void AnalysisUIIntentInfo(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			if (uIIntentCustom.TryGetParam("OpenChatChannel", out var p2))
			{
				m_curChatChannel = (ChatChannelType)p2;
			}
			m_netHandler = uIIntentCustom.GetClassParam<ChatNetHandlerWrapBase>("handler");
			if (m_netHandler == null)
			{
				m_netHandler = new ChatNetHandlerWrapNormal();
			}
		}
	}

	private void OnReceiveChatMsg(ChatChannelType p1, ChatInfo p2)
	{
		switch (p1)
		{
		case ChatChannelType.Wisper:
			OnWisperChatMessageNtf(p2);
			break;
		case ChatChannelType.Team:
			OnTeamChannelMessageNtf(p2);
			break;
		case ChatChannelType.Guild:
			OnGuildChannelMessageNtf(p2);
			break;
		case ChatChannelType.World:
			OnChatInWorldChannelMessageNtf(p2);
			break;
		case ChatChannelType.System:
			OnSystemChannelMessageNtf(p2);
			break;
		case ChatChannelType.Recruit:
			OnRecruitChannelMessageNtf(p2);
			break;
		case ChatChannelType.Danmaku:
			break;
		}
	}

	private void OnChatInWorldChannelMessageNtf(ChatInfo p1)
	{
		if (p1 != null)
		{
			bool p2 = p1.m_playerInfo != null && p1.m_playerInfo.UserId == m_playerContext.GamePlayer._0024qkD();
			if (m_curChatChannel == ChatChannelType.World)
			{
				m_chatItemInfos.Add(p1);
				m_mainCtrl.UpdateInfo(m_chatItemInfos, 1, p2);
			}
		}
	}

	private void OnWisperChatMessageNtf(ChatInfo p1)
	{
		if (m_curChatChannel == ChatChannelType.Wisper && (p1.m_playerInfo.UserId == m_playerContext.GamePlayer._0024qkD() || (m_curWisperChatPlayer != null && p1.m_playerInfo.UserId == m_curWisperChatPlayer.UserId)))
		{
			m_chatItemInfos.Add(p1);
			m_mainCtrl.UpdateInfo(m_chatItemInfos, 1);
			m_playerContext.GamePlayer._0024LVd(ChatChannelType.Wisper, m_curWisperChatPlayer.UserId);
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_CHAT_PRIVATE, m_playerContext.GetNewMessagePlayerCount(ChatChannelType.Wisper));
		m_mainCtrl.UpdateRedPointState(m_playerContext.GetNewMessagePlayerCount(ChatChannelType.Wisper));
	}

	private void OnSystemChannelMessageNtf(ChatInfo p1)
	{
		if (p1 != null)
		{
			bool p2 = p1.m_playerInfo != null && p1.m_playerInfo.UserId == m_playerContext.GamePlayer._0024qkD();
			if (m_curChatChannel == ChatChannelType.System)
			{
				m_chatItemInfos.Add(p1);
				m_mainCtrl.UpdateInfo(m_chatItemInfos, 1, p2);
			}
		}
	}

	private void OnRecruitChannelMessageNtf(ChatInfo p1)
	{
		if (p1 != null && m_curChatChannel == ChatChannelType.Recruit)
		{
			m_chatItemInfos.Add(p1);
			m_mainCtrl.UpdateInfo(m_chatItemInfos, 1);
		}
	}

	private void OnGuildChannelMessageNtf(ChatInfo p1)
	{
		if (p1 != null)
		{
			bool p2 = p1.m_playerInfo != null && p1.m_playerInfo.UserId == m_playerContext.GamePlayer._0024qkD();
			if (m_curChatChannel == ChatChannelType.Guild)
			{
				m_chatItemInfos.Add(p1);
				m_mainCtrl.UpdateInfo(m_chatItemInfos, 1, p2);
				m_playerContext.GamePlayer._0024LVd(ChatChannelType.Guild);
			}
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_GUILDCHAT_GUILD, m_playerContext.GamePlayer._0024lVd(ChatChannelType.Guild));
		}
	}

	private void OnTeamChannelMessageNtf(ChatInfo p1)
	{
		if (p1 != null)
		{
			bool p2 = p1.m_playerInfo != null && p1.m_playerInfo.UserId == m_playerContext.GamePlayer._0024qkD();
			if (m_curChatChannel == ChatChannelType.Team)
			{
				m_chatItemInfos.Add(p1);
				m_mainCtrl.UpdateInfo(m_chatItemInfos, 1, p2);
			}
		}
	}

	private void OnShowPlayerDetailInfo(UserSummary p1)
	{
		if (p1.UserId == m_playerContext.GamePlayer._0024qkD() || !(m_playerContext.GamePlayer._0024qkD() != p1.UserId))
		{
			return;
		}
		BusinessCardGetNetTask businessCardGetNetTask = new BusinessCardGetNetTask(p1.UserId);
		businessCardGetNetTask.EventOnStop += (Task task) =>
		{
			if (task is BusinessCardGetNetTask businessCardGetNetTask2)
			{
				if (businessCardGetNetTask2.Result != 0)
				{
					TipWindowUITask.ShowTipWindow(businessCardGetNetTask2.Result, TipWindowUITask.TipType.Normal);
				}
				else
				{
					m_playerSimpleUITask = PlayerSimpleInfoUITask.ShowPlayerSimpleInfoPanel(businessCardGetNetTask2.BusinessCard.Summary, Vector3.zero, PostionType.Left, m_currIntent, PlayerSimpleInfoUITask.PlayerSimpleInfoFromType.Chat);
					if (m_playerSimpleUITask != null)
					{
						m_playerSimpleUITask.EventOnClose += PlayerSimpleInfoUITask_OnClose;
						m_playerSimpleUITask.EventOnBusinessCard += PlayerSimpleInfoUITask_GetBusinessCard;
						m_playerSimpleUITask.EventOnReport += PlayerSimpleInfoUITask_ComplaintPlayer;
					}
				}
			}
		};
		businessCardGetNetTask.Start();
	}

	private void OnLinkTextClick(LinkTextType p1, object p2)
	{
		if (m_playerContext.GamePlayer._0024pzD() || (Singleton<BattleSceneManager>.HasInstance && Singleton<BattleSceneManager>.Instance.Valid))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_Chat_PlayerMutedTip2);
			return;
		}
		switch (p1)
		{
		case LinkTextType.Jump2Guide:
			if (WindowJump.CanOpenJumpFunction(GameFunctionType.GameFunctionType_GuildEvent))
			{
				OnCloseButtonClick(null);
				WindowJumpIntent p4 = new WindowJumpIntent
				{
					m_prevIntent = m_currIntent
				};
				WindowJump.JumpTo(GameFunctionType.GameFunctionType_GuildEvent, p4);
			}
			break;
		case LinkTextType.ArenaReport:
			if (ArenaHelper._0024Neb())
			{
				MessageBox.Show(StringTableId.StringTableId_GuildArenaBattleShared, () =>
				{
					OnCloseButtonClick(null);
					ArenaBattleReportPlayBack((ulong)p2);
				}, null);
			}
			break;
		case LinkTextType.PeakArenaReport:
		{
			PeakArenaBattleReportPlaybackSource p3;
			if (m_curChatChannel == ChatChannelType.Guild)
			{
				p3 = PeakArenaBattleReportPlaybackSource.Guild;
			}
			else
			{
				p3 = (WorldMapTask.IsActive ? PeakArenaBattleReportPlaybackSource.ChatWorldChannel_WorldMap : PeakArenaBattleReportPlaybackSource.ChatWorldChannel_Camp);
			}
			PeakArenaUtils.PlayBackReport((ulong)p2, p3);
			break;
		}
		case LinkTextType.CommonReport:
			MessageBox.Show(StringTableId.StringTableId_GuildArenaBattleShared, () =>
			{
				OnCloseButtonClick(null);
				BattleReportSharedCommonInfo p5 = (BattleReportSharedCommonInfo)p2;
				PeakArenaBattleReportPlaybackSource p6 = (WorldMapTask.IsActive ? PeakArenaBattleReportPlaybackSource.ChatWorldChannel_WorldMap : PeakArenaBattleReportPlaybackSource.ChatWorldChannel_Camp);
				PeakArenaUtils.PlayBackReport(p5, p6);
			}, null);
			break;
		case LinkTextType.GuildRecruit:
			if (GuildUITask.CanOpenGuildPage())
			{
				ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
				bool num = projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null && projectUPlayerContext.GamePlayer._0024szD();
				ulong num2 = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024SzD() : 0);
				ulong result = 0uL;
				ulong.TryParse(p2.ToString(), out result);
				if (!num || num2 == result)
				{
					WindowJump.JumpToGuildWithFade(m_currIntent, GuildPipelineMask.ShowListSearch, p2.ToString());
				}
				else
				{
					TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildInviteJumpHint));
				}
			}
			break;
		}
	}

	private void PlayerSimpleInfoUITask_OnClose(PlayerSimpleInfoUITask p1)
	{
		if (p1 != null && p1 == m_playerSimpleUITask)
		{
			m_playerSimpleUITask.EventOnClose -= PlayerSimpleInfoUITask_OnClose;
			m_playerSimpleUITask.EventOnBusinessCard -= PlayerSimpleInfoUITask_GetBusinessCard;
			m_playerSimpleUITask.EventOnReport -= PlayerSimpleInfoUITask_ComplaintPlayer;
			m_playerSimpleUITask = null;
		}
	}

	private void PlayerSimpleInfoUITask_GetBusinessCard(PlayerSimpleInfoUITask p1, UserSummary p2)
	{
		if (Singleton<BattleManager>.HasInstance)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_InBattleCannotViewPlayerCardTip);
			return;
		}
		p1.ClosePanel();
		Pause();
		PlayerCardUITask.GetBussinessCardAndStartUITask(m_currIntent, p2.UserId);
	}

	private void PlayerSimpleInfoUITask_ComplaintPlayer(PlayerSimpleInfoUITask p1, UserSummary p2)
	{
		if (!LocalConfig.Instance.CanChatComplaint(p2.UserId))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_AlreadyComplaintPlayerTip);
			return;
		}
		p1.ClosePanel();
		ChatReportUITask.StartUITask(p2.UserId);
	}

	private bool CanSendMessage(bool p1)
	{
		if (m_curChatChannel == ChatChannelType.World)
		{
			int num = m_playerContext.GamePlayer._0024wjD();
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WorldAllowChatPlayerLevel);
			if (num < configDataConfigableConstInt)
			{
				CommonUtility.ShowErrorCodeStringInfo(3909);
				return false;
			}
			int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WorldChatIntervalTimeLevelRange1Max);
			int configDataConfigableConstInt3 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WorldChatIntervalTimeLevelRange2Max);
			float num2 = 0f;
			if (num <= configDataConfigableConstInt2)
			{
				num2 = (float)ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WorldChatIntervalTimeLevelRange1) / 1000f;
			}
			else if (num <= configDataConfigableConstInt3)
			{
				num2 = (float)ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WorldChatIntervalTimeLevelRange2) / 1000f;
			}
			if (Time.realtimeSinceStartup - m_lastSendWorldChangeMessage < num2)
			{
				if (p1)
				{
					TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_WorldChannelChatCDTip), Mathf.CeilToInt(num2 - Time.realtimeSinceStartup + m_lastSendWorldChangeMessage)));
				}
				return false;
			}
		}
		if (!m_netHandler.CheckChatInChannel(m_curChatChannel, out var p2))
		{
			if (p1)
			{
				if (p2 == 3900)
				{
					DateTime currServerTime = m_playerContext.GetCurrServerTime();
					DateTime dateTime = m_playerContext.GamePlayer._0024ApD();
					string arg = m_playerContext.GamePlayer._0024bpD();
					TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_Chat_PlayerMutedTip), arg, UIUtility.TimeSpanToString(dateTime - currServerTime)));
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(p2);
				}
			}
			return false;
		}
		return true;
	}

	private void UpdateChatItemSummaryInfoOfWisper()
	{
		if (m_chatItemInfos == null || m_chatItemInfos.Count < 1 || m_curWisperChatPlayer == null)
		{
			return;
		}
		string wisperUid = m_curWisperChatPlayer.UserId;
		ChatInfo chatInfo = m_chatItemInfos.Find((ChatInfo p1) => wisperUid == p1.m_playerInfo.UserId && p1.m_playerInfo.HeadIcon <= 0);
		if (chatInfo == null)
		{
			return;
		}
		GuildNetworkUtil.GetUserSummaryList(wisperUid, (bool p1, List<UserSummary> p2) =>
		{
			if (p2 != null && p2.Count >= 1)
			{
				foreach (ChatInfo chatItemInfo in m_chatItemInfos)
				{
					if (wisperUid == chatItemInfo.m_playerInfo.UserId && chatItemInfo.m_playerInfo.HeadIcon <= 0)
					{
						chatItemInfo.m_playerInfo = p2.get_Item(0);
					}
				}
				m_mainCtrl.UpdateInfo(m_chatItemInfos, 0, p3: true);
			}
		});
	}
}
