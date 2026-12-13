using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ChatUIController : UIControllerBase
{
	private ChatChannelType m_channelType;

	private int m_newMessageCount;

	private EmotionGroupUIController m_emotionGroupUIController;

	private WisperBoxUIController m_wisperBoxUIController;

	private bool m_inputFieldIsFocused;

	private bool m_isRaiseToggleEvent = true;

	private readonly List<ChatInfo> m_chatItemInfos = new List<ChatInfo>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected SmallExpressionParseDesc m_smallExpressionDesc;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_commonUIState;

	[AutoBind("./BGButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_closeButton;

	[AutoBind("./Margin/Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_hideButton;

	[AutoBind("./Margin/Detail/ChatListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected EasyObjectPool m_listItemPool;

	[AutoBind("./Margin/Detail/ChatListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected ChatLoopVerticalScrollRect m_loopScrollView;

	[AutoBind("./Margin/Detail/ChatListScrollView/Viewport", AutoBindAttribute.InitState.NotInit, false)]
	protected RectTransform m_viewportTransform;

	[AutoBind("./Margin/Detail/ChatListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_scrollViewItemContent;

	[AutoBind("./Margin/Detail/ChatListScrollView/NoneTip", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_noneTip;

	[AutoBind("./Margin/Detail/InputGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_inputFieldGameObject;

	[AutoBind("./Margin/Detail/InputGroup/TalkButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_talkButton;

	[AutoBind("./Margin/Detail/InputGroup/InputField", AutoBindAttribute.InitState.NotInit, false)]
	protected InputField m_inputField;

	[AutoBind("./Margin/Detail/InputGroup/SendButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_sendButton;

	[AutoBind("./Margin/Detail/InputGroup/EmotionButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_emotionButton;

	[AutoBind("./Margin/Detail/TalkGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_talkGroupUIState;

	[AutoBind("./Margin/Detail/TalkGroup/Detail", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_talkDetailUIState;

	[AutoBind("./Margin/Detail/TalkGroup/Detail/MicGroup/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_talkTimeProgressImage;

	[AutoBind("./Margin/Detail/TalkGroup/Detail/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_talkTimeText;

	[AutoBind("./Margin/Detail/SafetyWarningTip", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_safetyWarningTip;

	[AutoBind("./Margin/Detail/SafetyWarningTip/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_safetyWarningCloseButton;

	[AutoBind("./Margin/Detail/WisperRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_wisperRoot;

	[AutoBind("./Margin/Prefabs/ChatItemManager", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_chatItemManagerPrefab;

	[AutoBind("./Margin/Prefabs/LeftChatItem", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_leftChatItemPrefab;

	[AutoBind("./Margin/Prefabs/RightChatItem", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_rightChatItemPrefab;

	[AutoBind("./Margin/Prefabs/SystemChatItem", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_systemChatItemPrefab;

	[AutoBind("./Margin/Prefabs/EmojiImageItem", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_emojiImageItem;

	[AutoBind("./Margin/Detail/ToggleGroup/SystemToggle", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_systemToggle;

	[AutoBind("./Margin/Detail/ToggleGroup/RecruitToggle", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_recruitToggle;

	[AutoBind("./Margin/Detail/ToggleGroup/WorldToggle", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_worldToggle;

	[AutoBind("./Margin/Detail/ToggleGroup/TeamToggle", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_teamToggle;

	[AutoBind("./Margin/Detail/ToggleGroup/PrivateToggle", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_wisperToggle;

	[AutoBind("./Margin/Detail/ToggleGroup/PrivateToggle", AutoBindAttribute.InitState.NotInit, false)]
	protected RedPointComponent m_wisperRedPoint;

	[AutoBind("./Margin/Detail/ToggleGroup/GuildToggle", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_guideToggle;

	[AutoBind("./Margin/Detail/NewMessageNotice", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_newMessageButton;

	[AutoBind("./Margin/Detail/NewMessageNotice/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_newMessageText;

	[AutoBind("./Margin/Detail/EmotionGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_emotionGroup;

	[AutoBind("./Margin/Detail/ChatListScrollView/CantChatTip", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_cannotChatTip;

	[AutoBind("./Margin/Detail/OfflineChatGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_offlineChatGroup;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<ChatChannelType> EventOnChatChannelChange;

	public event Action<UserSummary> EventOnChangeWisperChatPlayer;

	public event Action<UserSummary> EventOnShowPlayerDetail;

	public event Action<LinkTextType, object> EventOnLinkTextClick;

	public event Action EventOnTalkButtonClickDown;

	public event Action EventOnTalkButtonClickUp;

	public event Action EventOnExitTalkButtonClick;

	public event Action EventOnEnterTalkButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		PrefabControllerCreater.CreateAllControllers(m_chatItemManagerPrefab);
		PrefabControllerCreater.CreateAllControllers(m_leftChatItemPrefab);
		PrefabControllerCreater.CreateAllControllers(m_rightChatItemPrefab);
		PrefabControllerCreater.CreateAllControllers(m_systemChatItemPrefab);
		PrefabControllerCreater.CreateAllControllers(m_wisperRoot);
		m_emotionGroupUIController = GameObjectUtility.AddControllerToGameObject<EmotionGroupUIController>(m_emotionGroup);
		m_emotionGroupUIController.EventOnExpressionButtonClick += EventOnExpressionSelect;
		m_wisperBoxUIController = m_wisperRoot.GetComponent<WisperBoxUIController>();
		m_wisperBoxUIController.EventOnChangePrivateChatPlayer += OnChangeWisperChatPlayer;
		m_listItemPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_listItemPool.CreatePools();
		m_systemToggle.onValueChanged.AddListener((bool flag) =>
		{
			OnChatChannelToggleValueChange(ChatChannelType.System, flag);
		});
		m_recruitToggle.onValueChanged.AddListener((bool flag) =>
		{
			OnChatChannelToggleValueChange(ChatChannelType.Recruit, flag);
		});
		m_worldToggle.onValueChanged.AddListener((bool flag) =>
		{
			OnChatChannelToggleValueChange(ChatChannelType.World, flag);
		});
		m_wisperToggle.onValueChanged.AddListener((bool flag) =>
		{
			OnChatChannelToggleValueChange(ChatChannelType.Wisper, flag);
		});
		m_guideToggle.onValueChanged.AddListener((bool flag) =>
		{
			OnChatChannelToggleValueChange(ChatChannelType.Guild, flag);
		});
		m_teamToggle.onValueChanged.AddListener((bool flag) =>
		{
			OnChatChannelToggleValueChange(ChatChannelType.Team, flag);
		});
		SetButtonClickListener("m_newMessageButton", OnNewMessageButtonClick);
		SetButtonClickListener("m_emotionButton", OnEmotionButtonClick);
		SetButtonClickListener("m_safetyWarningCloseButton", OnSafetyTipCloseButtonClick);
		EventTriggerListener eventTriggerListener = m_talkButton.gameObject.AddComponent<EventTriggerListener>();
		eventTriggerListener.onExit = (EventTriggerListener.VoidDelegate)Delegate.Combine(eventTriggerListener.onExit, new EventTriggerListener.VoidDelegate(OnExitTalkButton));
		eventTriggerListener.onEnter = (EventTriggerListener.VoidDelegate)Delegate.Combine(eventTriggerListener.onEnter, new EventTriggerListener.VoidDelegate(OnEnterTalkButton));
		eventTriggerListener.onDown = (EventTriggerListener.VoidDelegate)Delegate.Combine(eventTriggerListener.onDown, new EventTriggerListener.VoidDelegate(OnTalkButtonClickDown));
		eventTriggerListener.onUp = (EventTriggerListener.VoidDelegate)Delegate.Combine(eventTriggerListener.onUp, new EventTriggerListener.VoidDelegate(OnTalkButtonClickUp));
		EventTriggerListener.Get(m_inputField.gameObject).onClick = OnInputFieldBtnClick;
		NewMessageNotice(0);
	}

	public override void Clear()
	{
		base.Clear();
		m_inputField.onEndEdit.RemoveListener(OnEditEnd);
		m_listItemPool.EventOnPoolObjectCreated -= OnPoolObjectCreated;
		if (m_wisperBoxUIController != null)
		{
			m_wisperBoxUIController.EventOnChangePrivateChatPlayer -= OnChangeWisperChatPlayer;
		}
		if (m_emotionGroupUIController != null)
		{
			m_emotionGroupUIController.EventOnExpressionButtonClick -= EventOnExpressionSelect;
		}
	}

	public void Update()
	{
		if (m_inputFieldIsFocused && m_inputFieldIsFocused != m_inputField.isFocused)
		{
			m_inputFieldIsFocused = false;
		}
	}

	public UIProcess CreateShowUIProcess(bool _1)
	{
		if (!_1)
		{
			m_wisperBoxUIController.ShowOrHideWisperBox(_1: false);
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_commonUIState, _1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateInfo(List<ChatInfo> _1, int _1, bool _1 = false)
	{
		bool num = _1 || IsScrollViewInEnd();
		m_chatItemInfos.Clear();
		m_chatItemInfos.AddRange(_1);
		m_loopScrollView.totalCount = m_chatItemInfos.Count;
		if (num)
		{
			m_loopScrollView.RefillCellsFromEnd(_1: false);
			NewMessageNotice(0);
		}
		else
		{
			NewMessageNotice(_1);
		}
		m_noneTip.SetActiveSafely(m_chatItemInfos.Count == 0);
	}

	public string GetChatMessage()
	{
		return m_inputField.text;
	}

	public void ClearAndFocusInputField()
	{
		m_inputField.text = "";
		m_emotionGroupUIController.ShowOrHideExpressionPanel(_1: false);
	}

	public void UpdateChatChannel(ChatChannelType _1, UserSummary _1 = null)
	{
		Vector2 offsetMax = new Vector2(0f, 0f);
		bool flag = false;
		ManualUpdateToggle(_1, m_channelType == _1);
		m_channelType = _1;
		UpdateSafetyWarningTip(_1);
		if (m_channelType == ChatChannelType.Wisper)
		{
			offsetMax.y = -120f;
			flag = true;
		}
		m_viewportTransform.offsetMax = offsetMax;
		ShowOrHideWisperHelpBox(flag, _1);
		m_inputFieldGameObject.SetActiveSafely(m_channelType != ChatChannelType.System && m_channelType != ChatChannelType.Recruit);
		m_cannotChatTip.SetActiveSafely(m_channelType == ChatChannelType.System || m_channelType == ChatChannelType.Recruit);
		bool flag2 = GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && _1 != null && projectUPlayerContext.GamePlayer._0024Asd(_1.UserId);
		m_offlineChatGroup.SetActiveSafely((m_channelType == ChatChannelType.Wisper && _1 != null && !_1.Online) & flag2);
	}

	public bool IsScrollViewInEnd()
	{
		if (m_loopScrollView.normalizedPosition.y < 0f)
		{
			return true;
		}
		GameObject lastGameObjectInViewRect = m_loopScrollView.GetLastGameObjectInViewRect();
		if (lastGameObjectInViewRect == null)
		{
			return true;
		}
		if (lastGameObjectInViewRect.GetComponent<ScrollItemBaseUIController>().ItemIndex >= m_chatItemInfos.Count - 1)
		{
			return true;
		}
		return false;
	}

	public void ManualUpdateToggle(ChatChannelType _1, bool _1)
	{
		m_isRaiseToggleEvent = false;
		m_worldToggle.isOn = _1 == ChatChannelType.World;
		m_systemToggle.isOn = _1 == ChatChannelType.System;
		m_teamToggle.isOn = _1 == ChatChannelType.Team;
		m_wisperToggle.isOn = _1 == ChatChannelType.Wisper;
		m_guideToggle.isOn = _1 == ChatChannelType.Guild;
		m_isRaiseToggleEvent = true;
	}

	public void SetTalkGroupVisible(bool _1)
	{
		m_talkButton.SetActiveSafely(_1);
	}

	public void SetTalkGroupState(ChatTalkGroupTipType _1)
	{
		switch (_1)
		{
		case ChatTalkGroupTipType.StartRecord:
			m_talkGroupUIState.SetToUIStateExtra("Show", false, false);
			m_talkDetailUIState.SetToUIStateExtra("Mic", true, false);
			m_talkButton.SetToUIStateExtra("On");
			break;
		case ChatTalkGroupTipType.StopRecord:
			m_talkGroupUIState.SetToUIStateExtra("Close", false, false);
			m_talkButton.SetToUIStateExtra("Off", false, false);
			break;
		case ChatTalkGroupTipType.TryCancel:
			m_talkDetailUIState.SetToUIStateExtra("Return", true, false);
			break;
		case ChatTalkGroupTipType.TryResume:
			m_talkDetailUIState.SetToUIStateExtra("Mic", true, false);
			break;
		case ChatTalkGroupTipType.Cancel:
			m_talkGroupUIState.SetToUIStateExtra("Close", false, false);
			m_talkButton.SetToUIStateExtra("Off");
			break;
		case ChatTalkGroupTipType.TimeOut:
			m_talkGroupUIState.SetToUIStateExtra("Close", false, false);
			m_talkButton.SetToUIStateExtra("Off");
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_VoiceMessageTimeOutTip));
			break;
		case ChatTalkGroupTipType.TimeShort:
			m_talkGroupUIState.SetToUIStateExtra("Close", false, false);
			m_talkButton.SetToUIStateExtra("Off");
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_VoiceMessageTimeShortTip));
			break;
		default:
			m_talkGroupUIState.SetToUIStateExtra("Close", false, false);
			m_talkButton.SetToUIStateExtra("Off");
			break;
		}
	}

	public void TickMic(float _1, float _1)
	{
		m_talkTimeProgressImage.fillAmount = (_1 - _1) / _1;
		m_talkTimeText.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_VoiceMessageTimeFormatStr), Mathf.CeilToInt(_1 - _1));
	}

	public void UpdateRedPointState(int _1)
	{
		if (m_wisperBoxUIController != null)
		{
			m_wisperBoxUIController.UpdateRedPointState(_1);
		}
	}

	private void ShowOrHideWisperHelpBox(bool _1, UserSummary _1 = null)
	{
		List<UserSummary> list = new List<UserSummary>();
		foreach (UserSummary item in m_playerContext.GamePlayer._0024dqd())
		{
			list.Add(item);
		}
		m_wisperBoxUIController.ShowOrHideWisperBox(_1 && list.Count != 0);
		m_wisperBoxUIController.UpdateCurWisperBoxInfo(_1, list);
	}

	private void OnChatItemNeedFill(UIControllerBase _1)
	{
		ScrollItemBaseUIController scrollItemBaseUIController = _1 as ScrollItemBaseUIController;
		if (scrollItemBaseUIController == null)
		{
			return;
		}
		if (scrollItemBaseUIController.ItemIndex == m_chatItemInfos.Count - 1)
		{
			NewMessageNotice(0);
		}
		if (scrollItemBaseUIController.ItemIndex >= m_chatItemInfos.Count)
		{
			return;
		}
		ChatItemManagerController component = scrollItemBaseUIController.GetComponent<ChatItemManagerController>();
		if (component == null)
		{
			return;
		}
		ChatInfo chatInfo = m_chatItemInfos.get_Item(scrollItemBaseUIController.ItemIndex);
		bool flag = false;
		if (scrollItemBaseUIController.ItemIndex > 0)
		{
			if (m_chatItemInfos.get_Item(scrollItemBaseUIController.ItemIndex - 1) is ChatContentText chatContentText)
			{
				flag = chatInfo.m_sendTime.Subtract(chatContentText.m_sendTime).TotalMinutes >= 2.0;
			}
		}
		else
		{
			flag = true;
		}
		string showChatItemPoolName4Info = GetShowChatItemPoolName4Info(chatInfo);
		if (!component.IsHasNeedChatItemPrefab(showChatItemPoolName4Info))
		{
			if (component.m_childPrefab != null)
			{
				m_listItemPool.ReturnObjectToPool(component.m_childPrefab);
			}
			GameObject objectFromPool = m_listItemPool.GetObjectFromPool(showChatItemPoolName4Info);
			if (objectFromPool != null)
			{
				objectFromPool.transform.SetParent(component.transform, worldPositionStays: false);
				component.m_childPrefabPoolName = showChatItemPoolName4Info;
				component.m_childPrefab = objectFromPool;
			}
		}
		if (!(component.m_childPrefab == null))
		{
			ChatItemUIController chatItemUIController = ((chatInfo.m_srcType != ChatSrcType.ChannelLocalSys) ? ((ChatItemUIController)component.m_childPrefab.GetComponent<PlayerChatItemUIController>()) : ((ChatItemUIController)component.m_childPrefab.GetComponent<SystemChatItemUIController>()));
			if (!chatItemUIController.IsInit)
			{
				chatItemUIController.Init(m_smallExpressionDesc, m_emojiImageItem);
			}
			chatItemUIController.EventOnShowPlayerDetailInfo = OnShowPlayerDetailInfo;
			chatItemUIController.EventOnLinkTextClick = OnLinkTextClick;
			chatItemUIController.UpdateView(chatInfo, flag, m_channelType);
			UserSummary userSummary = m_playerContext.GamePlayer._0024eqd();
			if (m_channelType == ChatChannelType.Wisper && chatInfo.m_playerInfo.UserId == userSummary.UserId && chatInfo.m_playerInfo.HeadIcon != userSummary.HeadIcon)
			{
				chatItemUIController.UpdateHeadIcon(userSummary);
			}
			component.SetActiveSafely(_1: true);
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_loopScrollView.content);
		}
	}

	private string GetShowChatItemPoolName4Info(ChatInfo _1)
	{
		switch (m_channelType)
		{
		case ChatChannelType.Wisper:
		case ChatChannelType.Team:
		case ChatChannelType.Guild:
		case ChatChannelType.World:
		case ChatChannelType.Recruit:
			if (_1.m_srcType != ChatSrcType.ChannelLocalSys)
			{
				if (!(_1.m_playerInfo.UserId == m_playerContext.GamePlayer._0024PeD()))
				{
					return "LeftChatItem";
				}
				return "RightChatItem";
			}
			return "SystemChatItem";
		case ChatChannelType.System:
			return "SystemChatItem";
		default:
			return string.Empty;
		}
	}

	private void OnShowPlayerDetailInfo(UserSummary _1)
	{
		if (EventOnShowPlayerDetail != null)
		{
			EventOnShowPlayerDetail(_1);
		}
	}

	private void OnLinkTextClick(LinkTextType _1, object _1)
	{
		if (EventOnLinkTextClick != null)
		{
			EventOnLinkTextClick(_1, _1);
		}
	}

	private void NewMessageNotice(int _1)
	{
		if (_1 == 0)
		{
			m_newMessageCount = 0;
			m_newMessageButton.SetActiveSafely(_1: false);
			return;
		}
		m_newMessageCount += _1;
		string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_UnreadXCountMsg);
		m_newMessageText.text = string.Format(format, m_newMessageCount);
		m_newMessageButton.SetActiveSafely(_1: true);
	}

	private void UpdateSafetyWarningTip(ChatChannelType _1)
	{
		DateTime chatSafetyWarningTime = LocalUserConfig.Instance.Data.ChatSafetyWarningTime;
		DateTime currServerTime = m_playerContext.GetCurrServerTime();
		if (chatSafetyWarningTime.DayOfYear != currServerTime.DayOfYear)
		{
			switch (_1)
			{
			case ChatChannelType.Guild:
				m_safetyWarningTip.SetToUIStateExtra("Normal");
				break;
			case ChatChannelType.Wisper:
			{
				IEnumerable<UserSummary> source = m_playerContext.GamePlayer._0024dqd();
				m_safetyWarningTip.SetToUIStateExtra((source.Count() != 0) ? "WisperChat" : "Normal");
				break;
			}
			default:
				m_safetyWarningTip.SetActiveSafely(_1: false);
				break;
			}
		}
		else
		{
			m_safetyWarningTip.SetActiveSafely(_1: false);
		}
	}

	private void OnTalkButtonClickDown(GameObject _1)
	{
		if (EventOnTalkButtonClickDown != null)
		{
			EventOnTalkButtonClickDown();
		}
	}

	private void OnTalkButtonClickUp(GameObject _1)
	{
		if (EventOnTalkButtonClickUp != null)
		{
			EventOnTalkButtonClickUp();
		}
	}

	private void OnExitTalkButton(GameObject _1)
	{
		if (EventOnExitTalkButtonClick != null)
		{
			EventOnExitTalkButtonClick();
		}
	}

	private void OnEnterTalkButton(GameObject _1)
	{
		if (EventOnEnterTalkButtonClick != null)
		{
			EventOnEnterTalkButtonClick();
		}
	}

	private void OnEditEnd(string _1)
	{
		m_inputField.text = CommonUtility.FilterEmoji(_1);
	}

	private void OnInputFieldBtnClick(GameObject _1)
	{
		if (!m_inputFieldIsFocused)
		{
			m_inputFieldIsFocused = true;
			m_inputField.MoveTextEnd(shift: false);
		}
	}

	private void OnNewMessageButtonClick(UIControllerBase _1)
	{
		m_loopScrollView.RefillCellsFromEnd();
		NewMessageNotice(0);
	}

	private void OnEmotionButtonClick(UIControllerBase _1)
	{
		m_emotionGroupUIController.SwitchExpressionPanel();
	}

	private void OnSafetyTipCloseButtonClick(UIControllerBase _1)
	{
		LocalUserConfig.Instance.Data.ChatSafetyWarningTime = m_playerContext.GetCurrServerTime();
		LocalUserConfig.Instance.Save();
		UpdateSafetyWarningTip(m_channelType);
	}

	private void OnChangeWisperChatPlayer(UserSummary _1)
	{
		if (EventOnChangeWisperChatPlayer != null)
		{
			EventOnChangeWisperChatPlayer(_1);
		}
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (_1 == "ChatItemManager")
		{
			ScrollItemBaseUIController component = _1.gameObject.GetComponent<ScrollItemBaseUIController>();
			component.Init(component, _1: false);
			component.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnChatItemNeedFill));
		}
	}

	private void OnChatChannelToggleValueChange(ChatChannelType _1, bool _1)
	{
		if (m_isRaiseToggleEvent && _1)
		{
			if (EventOnChatChannelChange != null)
			{
				EventOnChatChannelChange(_1);
			}
			m_emotionGroupUIController.ShowOrHideExpressionPanel(_1: false);
		}
	}

	private void EventOnExpressionSelect(int _1)
	{
		m_inputField.text += $"#{_1}";
	}
}
