#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Threading;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Cysharp.Threading.Tasks;
using Model;
using ProtoObject;
using TMPro;
using UnityEngine;
using cfg.client;
using cfg.common;

namespace CSnap.Client;

public class ChatPanelController : APanelController
{
	private const int CharacterLimit = 40;

	private const int FriendMsgWidth = 816;

	private const int FriendMsgTxtWidth = 466;

	private const int RoomMsgWidth = 1236;

	private const int RoomMsgTxtWidth = 886;

	private const int BroadcastMsgWidth = 940;

	private const int TimeTxtHeight = 40;

	private const int UserDataHeight = 42;

	private const int MsgPaddingHeight = 66;

	private const int MinChatMsgHeight = 145;

	private const int EmojiSize = 128;

	private long MaxMsgTimeInterval = 60000L;

	private int MsgCommitInterval = 3;

	private int TopBroadcastShowTime = 60000;

	private const string ComTopTabBtnGroupItemPath = "ComTopTabBtnGroupItem";

	private MonoChatPanelController monoData;

	private Dictionary<int, CommonTabData> m_topTabMap = new Dictionary<int, CommonTabData>();

	private List<CommonTabData> m_topTabList = new List<CommonTabData>();

	private UISelectScrollView scrollTopTab;

	private ComDropdownItem dropdown_channel;

	private ComUserNameItem userNameItem;

	private ModelChat _modelChat;

	private ModelFriend _modelFriend;

	private float MaxTxtWidth;

	private CHAT_CHANNEL_TYPE m_curType;

	private uint m_curFriendId;

	private int m_curWorldRoomId;

	private int m_curTeamRoomId;

	private List<uint> m_friendList;

	private List<int> m_quickMsgList;

	private List<ChatEmojiCfg> m_emojiList;

	private List<SimpleChatMsg> m_privateChatMsgList;

	private List<UserChatMsg> m_roomChatMsgList;

	private RecruitTeamRecommendPanelItem _recommendPanelItem;

	private uint m_commitTimer;

	private int m_showCD;

	private ChatBroadcastItem _broadcastTop;

	private CancellationTokenSource _cancellationTokenSource;

	private uint _broadcastTaskId;

	private string virtualParentUI = string.Empty;

	private bool tryShow;

	private RectTransform rect_previewParent;

	private RectTransform rect_previewContent;

	private bool isEmojiPreActive;

	protected override void OnInit()
	{
		base.OnInit();
		InitTopTab();
		dropdown_channel.InitItem();
		UIUtils.SetActive(monoData.btnScrollToEnd.gameObject, flag: false);
	}

	protected override void OnOpen()
	{
		_modelChat = ModelFacade4All.GetModel<ModelChat>();
		_modelFriend = ModelFacade4All.GetModel<ModelFriend>();
		Signals.Get<ChatSelectFriendSignal>().AddListener(OnSelectFriend);
		Signals.Get<ChatSelectQuickSignal>().AddListener(OnSelectQuick);
		Signals.Get<ChatSelectEmojiSignal>().AddListener(OnSelectEmoji);
		Signals.Get<ChatLongPressEmojiSignal>().AddListener(ShowEmojiPreview);
		Signals.Get<RefreshChatRoomData>().AddListener(OnRefreshChatRoomData);
		Signals.Get<RefreshChatData>().AddListener(OnRefreshChatData);
		Signals.Get<FriendListChange>().AddListener(OnFriendListChange);
		Signals.Get<ScreenBeginOpenSignal>().AddListener(OnScreenBeginOpen);
		Signals.Get<OpenWindowOrPanelSignal>().AddListener(OnScreenOpen);
		Signals.Get<CloseWindowOrPanelSignal>().AddListener(OnScreenClose);
		Signals.Get<NotifyBroadcastChatMsg>().AddListener(OnNotifyBroadcastChatMsg);
		Signals.Get<UI_TMPLink_Clicked>().AddListener(OnClickLinkInChat);
		m_curTeamRoomId = _modelChat.GetTeamChatData()?.chatRoomId ?? 0;
		_modelChat.ReqRoomInfo(CHAT_CHANNEL_TYPE.Null);
		ModelBanPick model = ModelFacade4Lobby.GetModel<ModelBanPick>();
		if (model.IsInBattleBanPick)
		{
			m_curType = CHAT_CHANNEL_TYPE.Team;
		}
		else
		{
			m_curType = CHAT_CHANNEL_TYPE.World;
			if (Data != null)
			{
				ChatPanelParam chatPanelParam = Data as ChatPanelParam;
				if (chatPanelParam.ChatType != CHAT_CHANNEL_TYPE.Null)
				{
					m_curType = chatPanelParam.ChatType;
					if (chatPanelParam.ChatType == CHAT_CHANNEL_TYPE.Friend)
					{
						m_curFriendId = chatPanelParam.iParam;
					}
				}
				GenericPool<ChatPanelParam>.Release(chatPanelParam);
			}
		}
		RefreshTopTab(CHAT_CHANNEL_TYPE.Null, model.IsInBattleBanPick);
		OnChangeTab(isInit: true);
		OnSelectTab(isInit: true);
		EventDoClose += HideRight;
		UIUtils.SetActive(monoData.grpRight.gameObject, flag: true);
		CreateRecommendPanel();
		virtualParentUI = MonoSingleton<UIViewManager>.Instance.GetCurrentWindowScreenId();
	}

	private bool CreateRecommendPanel()
	{
		if (_recommendPanelItem != null || m_curType != CHAT_CHANNEL_TYPE.World)
		{
			return false;
		}
		GameObject gameObject = AssetFacade4Lobby.InstantiateGameObject("RecruitTeamRecommendPanelItem", monoData.grpRight);
		_recommendPanelItem = gameObject.GetComponent<RecruitTeamRecommendPanelItem>();
		_recommendPanelItem.PlayShowAni();
		return true;
	}

	public void RecommendPanelPlayAni(bool show)
	{
		bool flag = CreateRecommendPanel();
		if (show)
		{
			if (!flag)
			{
				_recommendPanelItem?.PlayShowAni();
			}
		}
		else if (!show)
		{
			_recommendPanelItem?.PlayHideAni();
		}
	}

	protected override void OnClose()
	{
		RemoveCommitTimer();
		CancelTopBroadcastTask();
		Signals.Get<ChatSelectFriendSignal>().RemoveListener(OnSelectFriend);
		Signals.Get<ChatSelectQuickSignal>().RemoveListener(OnSelectQuick);
		Signals.Get<ChatSelectEmojiSignal>().RemoveListener(OnSelectEmoji);
		Signals.Get<ChatLongPressEmojiSignal>().RemoveListener(ShowEmojiPreview);
		Signals.Get<RefreshChatRoomData>().RemoveListener(OnRefreshChatRoomData);
		Signals.Get<RefreshChatData>().RemoveListener(OnRefreshChatData);
		Signals.Get<FriendListChange>().RemoveListener(OnFriendListChange);
		Signals.Get<ScreenBeginOpenSignal>().RemoveListener(OnScreenBeginOpen);
		Signals.Get<OpenWindowOrPanelSignal>().RemoveListener(OnScreenOpen);
		Signals.Get<CloseWindowOrPanelSignal>().RemoveListener(OnScreenClose);
		Signals.Get<NotifyBroadcastChatMsg>().RemoveListener(OnNotifyBroadcastChatMsg);
		Signals.Get<UI_TMPLink_Clicked>().RemoveListener(OnClickLinkInChat);
		m_curFriendId = 0u;
		_modelChat.CurChatUid = 0u;
		_recommendPanelItem?.Close();
		if (_recommendPanelItem != null)
		{
			UnityEngine.Object.Destroy(_recommendPanelItem.gameObject);
		}
		_recommendPanelItem = null;
		EventDoClose -= HideRight;
		if (m_quickMsgList != null)
		{
			m_quickMsgList.Clear();
			CollectionPool<List<int>, int>.Release(m_quickMsgList);
			m_quickMsgList = null;
		}
	}

	private void InitTopTab()
	{
		if (scrollTopTab == null)
		{
			GameObject gameObject = AssetFacade4Lobby.InstantiateGameObject("ComTopTabBtnGroupItem", monoData.transTopTab);
			scrollTopTab = gameObject.GetComponent<UISelectScrollView>();
			UIUtils.SetActive(scrollTopTab.gameObject, flag: true);
		}
	}

	private void RefreshTopTab(CHAT_CHANNEL_TYPE type = CHAT_CHANNEL_TYPE.Null, bool inBP = false)
	{
		m_topTabList.Clear();
		int defIndex = 0;
		bool flag = m_curTeamRoomId > 0;
		if (!inBP)
		{
			m_topTabList.Add(GenTopTabData(CHAT_CHANNEL_TYPE.World));
			m_topTabList.Add(GenTopTabData(CHAT_CHANNEL_TYPE.Friend));
		}
		if (flag)
		{
			int roomType = _modelChat.GetRoomType(m_curTeamRoomId);
			m_topTabList.Add(GenTopTabData((CHAT_CHANNEL_TYPE)roomType));
		}
		if (type == CHAT_CHANNEL_TYPE.Null)
		{
			type = m_curType;
		}
		if (inBP)
		{
			defIndex = 0;
		}
		else
		{
			switch (type)
			{
			case CHAT_CHANNEL_TYPE.World:
				defIndex = 0;
				break;
			case CHAT_CHANNEL_TYPE.Friend:
				defIndex = 1;
				break;
			case CHAT_CHANNEL_TYPE.Team:
			case CHAT_CHANNEL_TYPE.Room:
				if (flag)
				{
					defIndex = 2;
				}
				break;
			}
		}
		Log.Error($"[Chat] m_topTabList : {m_topTabList.Count}");
		scrollTopTab.UpdateScrollView(m_topTabList, defIndex);
	}

	private CommonTabData GenTopTabData(CHAT_CHANNEL_TYPE type)
	{
		if (m_topTabMap.ContainsKey((int)type))
		{
			return m_topTabMap.get_Item((int)type);
		}
		CommonTabData commonTabData = null;
		switch (type)
		{
		case CHAT_CHANNEL_TYPE.World:
			commonTabData = new CommonTabData((int)type, 12140uL);
			break;
		case CHAT_CHANNEL_TYPE.Friend:
			commonTabData = new CommonTabData((int)type, 12141uL);
			commonTabData.SetTabRedDot("MAIN_CHAT");
			break;
		case CHAT_CHANNEL_TYPE.Team:
		case CHAT_CHANNEL_TYPE.Room:
			commonTabData = new CommonTabData((int)type, 12142uL);
			break;
		}
		commonTabData.SetClickFunc(OnSelectTab);
		m_topTabMap.Add((int)type, commonTabData);
		return commonTabData;
	}

	private void OnSelectTab(int chatType, bool isSelect)
	{
		if (isSelect)
		{
			if (chatType != (int)m_curType)
			{
				_ = m_curType;
				m_curType = (CHAT_CHANNEL_TYPE)chatType;
				OnChangeTab();
				OnSelectTab();
			}
		}
	}

	private void SetDefTab()
	{
		m_curType = CHAT_CHANNEL_TYPE.World;
		OnSelectTab();
	}

	private void OnSelectTab(bool isInit = false)
	{
		switch (m_curType)
		{
		case CHAT_CHANNEL_TYPE.World:
		{
			UIUtils.SetActive(monoData.grpLeft.gameObject, flag: false);
			UIUtils.SetActive(monoData.grpContent.gameObject, flag: true);
			UIUtils.SetActive(monoData.grpNone.gameObject, flag: false);
			UIUtils.SetActive(monoData.goChannelSwitch, flag: true);
			UIUtils.SetActive(monoData.goFriendTitle, flag: false);
			if (!isInit)
			{
				RecommendPanelPlayAni(show: true);
			}
			RefreshChannelDropdown();
			PublicChatBox wordChatData = _modelChat.GetWordChatData();
			if (wordChatData != null)
			{
				m_roomChatMsgList = wordChatData.chatLog;
			}
			else
			{
				m_roomChatMsgList = null;
			}
			UpdateChatMsg(isPrivate: false);
			break;
		}
		case CHAT_CHANNEL_TYPE.Friend:
			m_curType = CHAT_CHANNEL_TYPE.Friend;
			userNameItem.Clear();
			m_friendList = _modelFriend.GetViewTypeList(FRIEND_VIEW_TYPE.ViewFriend);
			m_friendList.Sort(_modelChat.FriendListSort);
			if (m_friendList.Count == 0)
			{
				UIUtils.SetActive(monoData.grpLeft.gameObject, flag: false);
				UIUtils.SetActive(monoData.grpContent.gameObject, flag: false);
				UIUtils.SetActive(monoData.grpNone.gameObject, flag: true);
				monoData.scrollPlayer.UpdateScrollView(m_friendList);
				RefreshTopBroadcast();
			}
			else
			{
				UIUtils.SetActive(monoData.grpLeft.gameObject, flag: true);
				UIUtils.SetActive(monoData.grpContent.gameObject, flag: true);
				UIUtils.SetActive(monoData.grpNone.gameObject, flag: false);
				UIUtils.SetActive(monoData.goChannelSwitch, flag: false);
				UIUtils.SetActive(monoData.goFriendTitle, flag: true);
				monoData.txtOnlineNum.SetText(12146uL, m_friendList.Count, _modelFriend.GetMaxFriendSlot());
				int num = 0;
				if (m_curFriendId != 0)
				{
					num = m_friendList.IndexOf(m_curFriendId);
				}
				else
				{
					m_curFriendId = m_friendList.get_Item(0);
				}
				monoData.scrollPlayer.SetUpdateFunc(OnFriendUpdate);
				monoData.scrollPlayer.UpdateScrollView(m_friendList, num);
				monoData.scrollPlayer.ScrollTo(num);
				OnSelectFriend(m_curFriendId, force: true);
			}
			if (!isInit)
			{
				RecommendPanelPlayAni(show: false);
			}
			break;
		case CHAT_CHANNEL_TYPE.Team:
		case CHAT_CHANNEL_TYPE.Room:
		{
			UIUtils.SetActive(monoData.grpLeft.gameObject, flag: false);
			UIUtils.SetActive(monoData.grpContent.gameObject, flag: true);
			UIUtils.SetActive(monoData.grpNone.gameObject, flag: false);
			UIUtils.SetActive(monoData.goChannelSwitch, flag: false);
			UIUtils.SetActive(monoData.goFriendTitle, flag: false);
			PublicChatBox teamChatData = _modelChat.GetTeamChatData();
			if (teamChatData == null)
			{
				SetDefTab();
				break;
			}
			m_roomChatMsgList = teamChatData.chatLog;
			UpdateChatMsg(isPrivate: false);
			if (!isInit)
			{
				RecommendPanelPlayAni(show: false);
			}
			break;
		}
		case (CHAT_CHANNEL_TYPE)3:
			break;
		}
	}

	private void HideRight()
	{
		UIUtils.SetActive(monoData.grpRight.gameObject, flag: false);
	}

	private void OnChangeTab(bool isInit = false)
	{
		monoData.inputTxt.text = string.Empty;
		SwitchBottomScrollMask(isOn: false, isInit);
		RemoveCommitTimer();
		_modelChat.CurChatUid = 0u;
	}

	private void RefreshChannelDropdown()
	{
		dropdown_channel.Clear();
		int defIdx = 0;
		List<RoomInfo> worldRoomInfo = _modelChat.GetWorldRoomInfo();
		if (worldRoomInfo != null)
		{
			for (int i = 0; i < worldRoomInfo.Count; i++)
			{
				if (_modelChat.GetWordChatData().chatRoomId == worldRoomInfo.get_Item(i).roomId)
				{
					defIdx = i;
				}
				dropdown_channel.AddOptions(i, worldRoomInfo.get_Item(i).roomName);
			}
			dropdown_channel.Apply(defIdx);
		}
		dropdown_channel.checkValueChangeValid = OnSwitchChannel;
	}

	private void UpdateChatMsg(bool isPrivate, bool isIncre = false)
	{
		monoData.scrollMsg.SetItemSizeFunc(CalcuTxtRect);
		if (isPrivate)
		{
			if (isIncre)
			{
				if (monoData.scrollMsg.CanItemSeen(monoData.scrollMsg.DataCount - 1))
				{
					monoData.scrollMsg.UpdateDataIncrementally();
					monoData.scrollMsg.ScrollToEnd();
				}
				else
				{
					monoData.scrollMsg.UpdateDataIncrementally();
				}
			}
			else
			{
				monoData.scrollMsg.UpdateScrollView(m_privateChatMsgList);
				monoData.scrollMsg.ScrollToEnd();
			}
		}
		else if (isIncre)
		{
			if (monoData.scrollMsg.CanItemSeen(monoData.scrollMsg.DataCount - 1))
			{
				monoData.scrollMsg.UpdateDataIncrementally();
				monoData.scrollMsg.ScrollToEnd();
			}
			else
			{
				monoData.scrollMsg.UpdateDataIncrementally();
			}
		}
		else
		{
			monoData.scrollMsg.UpdateScrollView(m_roomChatMsgList);
			monoData.scrollMsg.ScrollToEnd();
		}
		long num = 0L;
		switch (m_curType)
		{
		case CHAT_CHANNEL_TYPE.World:
		{
			PublicChatBox wordChatData = _modelChat.GetWordChatData();
			if (wordChatData != null && wordChatData.chatRoomId > 0)
			{
				num = wordChatData.RemainCommitCD(_modelChat.WorldChatInterval);
			}
			break;
		}
		case CHAT_CHANNEL_TYPE.Team:
		case CHAT_CHANNEL_TYPE.Room:
		{
			PublicChatBox teamChatData = _modelChat.GetTeamChatData();
			if (teamChatData != null && teamChatData.chatRoomId > 0)
			{
				num = teamChatData.RemainCommitCD(_modelChat.OtherChatInterval);
			}
			break;
		}
		case CHAT_CHANNEL_TYPE.Friend:
		{
			PrivateChatBox privateChatData = _modelChat.GetPrivateChatData(m_curFriendId);
			if (privateChatData != null)
			{
				num = privateChatData.RemainCommitCD(_modelChat.OtherChatInterval);
			}
			break;
		}
		}
		if (num > 0)
		{
			AddCommitTimer();
		}
		else
		{
			RemoveCommitTimer();
		}
		if (!isIncre)
		{
			RefreshTopBroadcast();
		}
	}

	private Vector2 CalcuTxtRect(int index)
	{
		MaxTxtWidth = ((m_curType == CHAT_CHANNEL_TYPE.Friend) ? 466 : 886);
		Vector2 result = new Vector2((m_curType == CHAT_CHANNEL_TYPE.Friend) ? 816 : 1236, 66f);
		if (m_curType == CHAT_CHANNEL_TYPE.Friend)
		{
			SimpleChatMsg simpleChatMsg = m_privateChatMsgList.get_Item(index);
			result.y += GetChatMsgHeight(simpleChatMsg.msgType, simpleChatMsg.cfgId, simpleChatMsg.content);
			if (result.y < 145f)
			{
				result.y = 145f;
			}
			bool flag = false;
			if (index == 0)
			{
				flag = true;
			}
			else
			{
				int index2 = index - 1;
				if (m_privateChatMsgList.get_Item(index).timeStamp - m_privateChatMsgList.get_Item(index2).timeStamp > MaxMsgTimeInterval)
				{
					flag = true;
				}
			}
			if (flag)
			{
				result.y += 40f;
			}
		}
		else
		{
			UserChatMsg userChatMsg = m_roomChatMsgList.get_Item(index);
			if (userChatMsg.msgType == 5)
			{
				result.y += GetBroadcastMsgHeight(userChatMsg.itemId, UIUtils.ClientDisplayUserName(userChatMsg.userData.UserName), userChatMsg.navigateId);
			}
			else
			{
				result.y += 42f;
				result.y += GetChatMsgHeight(userChatMsg.msgType, userChatMsg.cfgId, userChatMsg.content);
				if (result.y < 145f)
				{
					result.y = 145f;
				}
			}
			bool flag2 = false;
			if (index == 0)
			{
				flag2 = true;
			}
			else
			{
				int index3 = index - 1;
				if (m_roomChatMsgList.get_Item(index).timeStamp - m_roomChatMsgList.get_Item(index3).timeStamp > MaxMsgTimeInterval)
				{
					flag2 = true;
				}
			}
			if (flag2)
			{
				result.y += 40f;
			}
		}
		return result;
	}

	private float GetChatMsgHeight(int msgType, int cfgId, string content)
	{
		float result = 0f;
		switch (msgType)
		{
		case 1:
		{
			Vector2 vector2 = new Vector2(MaxTxtWidth, float.PositiveInfinity);
			Vector2 preferredValues = monoData.txtCalcu.GetPreferredValues(content, vector2.x, vector2.y);
			Debug.LogFormat($"[Chat] {MaxTxtWidth}--{content}   {preferredValues}");
			result = preferredValues.y;
			break;
		}
		case 2:
			result = 128f;
			break;
		case 4:
		{
			ChatQuickMsgConfig chatQuickMsgConfig = PbConfigManager.GetTables().TbChatQuickMsgConfig.Get(cfgId);
			if (chatQuickMsgConfig.Content.HasValue)
			{
				LocalizationManager.Instance.TryGetLanguage((ulong)chatQuickMsgConfig.Content.Value, out var value);
				Vector2 vector = new Vector2(MaxTxtWidth, float.PositiveInfinity);
				result = monoData.txtCalcu.GetPreferredValues(value, vector.x, vector.y).y;
			}
			break;
		}
		}
		return result;
	}

	private float GetBroadcastMsgHeight(int itemId, string userName, int navId)
	{
		string broadcastMsgSimpleText = _modelChat.GetBroadcastMsgSimpleText(itemId, userName, navId);
		return monoData.txtBroadcastCalcu.GetPreferredValues(broadcastMsgSimpleText, 940f, float.PositiveInfinity).y;
	}

	private void SwitchBottomScrollMask(bool isOn, bool isInit = false)
	{
		UIUtils.SetActive(monoData.btnBottomMask.gameObject, isOn);
		if (!isOn)
		{
			if (!isInit)
			{
				AudioManager.Instance.PostVFXEvent("play_ui_dropupaudiotype_normal");
			}
			UIUtils.SetActive(monoData.scrollQuick.gameObject, flag: false);
			HideEmojiScroll();
			if (m_quickMsgList != null)
			{
				m_quickMsgList.Clear();
				CollectionPool<List<int>, int>.Release(m_quickMsgList);
				m_quickMsgList = null;
			}
		}
	}

	private void RefreshBtnCommit()
	{
		long num = 0L;
		switch (m_curType)
		{
		case CHAT_CHANNEL_TYPE.World:
			num = _modelChat.GetWordChatData().RemainCommitCD(_modelChat.WorldChatInterval);
			break;
		case CHAT_CHANNEL_TYPE.Team:
		case CHAT_CHANNEL_TYPE.Room:
			num = _modelChat.GetTeamChatData().RemainCommitCD(_modelChat.OtherChatInterval);
			break;
		case CHAT_CHANNEL_TYPE.Friend:
			num = _modelChat.GetPrivateChatData(m_curFriendId).RemainCommitCD(_modelChat.OtherChatInterval);
			break;
		}
		if (num > 0)
		{
			int num2 = Mathf.CeilToInt((float)num / 1000f);
			if (num2 != m_showCD)
			{
				m_showCD = num2;
				monoData.txtEnter.SetText(12152uL, IntToStringCache.ToStringCached(m_showCD));
			}
		}
		else
		{
			RemoveCommitTimer();
		}
	}

	private void AddCommitTimer()
	{
		if (m_commitTimer == 0)
		{
			monoData.btnSubmit.isGrey = true;
			monoData.btnSubmit.interactable = false;
			m_commitTimer = MonoSingleton<TimerManager>.Instance.AddTimer(RefreshBtnCommit, 0f, -1, 0.2f);
		}
	}

	private void RemoveCommitTimer()
	{
		monoData.btnSubmit.isGrey = false;
		monoData.btnSubmit.interactable = true;
		monoData.txtEnter.SetText(12147uL);
		if (m_commitTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(m_commitTimer);
			m_commitTimer = 0u;
		}
	}

	private void OnBtnBgClick()
	{
		CloseRequest(this);
	}

	private bool OnSwitchChannel(int newId)
	{
		if (_modelChat.GetWorldRoomInfo().Count > newId)
		{
			int roomId = _modelChat.GetWorldRoomInfo().get_Item(newId).roomId;
			if (_modelChat.GetWordChatData().chatRoomId != roomId)
			{
				_modelChat.ReqSwitchRoom(CHAT_CHANNEL_TYPE.World, roomId);
			}
		}
		return false;
	}

	private void OnBtnMicphoneClick()
	{
	}

	private void OnBtnQuickClick()
	{
		AudioManager.Instance.PostVFXEvent("play_ui_dropdownaudiotype_normal");
		UIUtils.SetActive(monoData.scrollQuick.gameObject, flag: true);
		SwitchBottomScrollMask(isOn: true);
		if (m_quickMsgList != null)
		{
			CollectionPool<List<int>, int>.Release(m_quickMsgList);
			m_quickMsgList = null;
		}
		if (ModelFacade4Lobby.GetModel<ModelBanPick>().IsInBattleBanPick)
		{
			int modeId = ModelFacade4Lobby.GetModel<ModelRoom>().GetCurRoomData().modeId;
			m_quickMsgList = _modelChat.GetQuickMsgList(m_curType, eChatGameStage.InTeam, modeId);
		}
		else
		{
			m_quickMsgList = _modelChat.GetQuickMsgList(m_curType, eChatGameStage.InLobby);
		}
		monoData.scrollQuick.InitScrollView();
		monoData.scrollQuick.UpdateScrollView(m_quickMsgList);
	}

	private void OnBtnEmojiClick()
	{
		AudioManager.Instance.PostVFXEvent("play_ui_dropdownaudiotype_normal");
		UIUtils.SetActive(monoData.scrollEmoji.gameObject, flag: true);
		SwitchBottomScrollMask(isOn: true);
		if (m_emojiList == null)
		{
			m_emojiList = CollectionPool<List<ChatEmojiCfg>, ChatEmojiCfg>.Get();
		}
		m_emojiList.Clear();
		List<int> ownedDecorationByType = ModelFacade4All.GetModel<ModelDecoration>().GetOwnedDecorationByType(9);
		if (ownedDecorationByType != null)
		{
			for (int i = 0; i < ownedDecorationByType.Count; i++)
			{
				int num = ownedDecorationByType.get_Item(i);
				DecorationConfig decorationConfig = PbConfigManager.GetTables().TbDecoration.Get(num);
				if (decorationConfig != null)
				{
					ChatEmojiCfg item = new ChatEmojiCfg
					{
						decorationId = num,
						displayIcon = decorationConfig.Icon,
						order = decorationConfig.Order,
						type = decorationConfig.Type,
						key = decorationConfig.RelevanceId
					};
					m_emojiList.Add(item);
				}
			}
			m_emojiList.Sort(EmojiSort);
		}
		monoData.scrollEmoji.InitScrollView();
		monoData.scrollEmoji.UpdateScrollView(m_emojiList);
		UIUtils.SetActive(monoData.goEmojiEmpty, m_emojiList.Count == 0);
	}

	private int EmojiSort(ChatEmojiCfg a, ChatEmojiCfg b)
	{
		if (a.order != b.order)
		{
			return a.order - b.order;
		}
		return a.decorationId - b.decorationId;
	}

	private void OnBtnSubmitClick()
	{
		if (string.IsNullOrWhiteSpace(monoData.inputTxt.text))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(18121uL);
			return;
		}
		ChatMsgContent chatMsg = _modelChat.GenChatMsgContent(monoData.inputTxt.text);
		OnBtnSubmitClick(chatMsg);
		monoData.inputTxt.text = string.Empty;
	}

	private void OnBtnSubmitClick(ChatMsgContent chatMsg)
	{
		if (m_commitTimer == 0)
		{
			switch (m_curType)
			{
			case CHAT_CHANNEL_TYPE.World:
				_modelChat.SencMsg2Room(CHAT_CHANNEL_TYPE.World, chatMsg);
				break;
			case CHAT_CHANNEL_TYPE.Friend:
				_modelChat.SencMsg2Friend(m_curFriendId, chatMsg);
				break;
			case CHAT_CHANNEL_TYPE.Team:
			case CHAT_CHANNEL_TYPE.Room:
				_modelChat.SencMsg2Room(m_curType, chatMsg);
				break;
			}
			AddCommitTimer();
		}
	}

	private void OnSelectFriend(int oldIdx, int curIdx)
	{
		if (curIdx > -1 && m_friendList.Count > curIdx)
		{
			OnSelectFriend(m_friendList.get_Item(curIdx));
		}
	}

	private void OnSelectFriend(uint uid)
	{
		if (m_curType != CHAT_CHANNEL_TYPE.Friend)
		{
			m_curFriendId = uid;
			RefreshTopTab(CHAT_CHANNEL_TYPE.Friend);
		}
		else
		{
			OnSelectFriend(uid, force: false);
		}
	}

	private void OnSelectFriend(uint uid, bool force)
	{
		if (!force && m_curFriendId == uid)
		{
			return;
		}
		m_curFriendId = uid;
		_modelChat.CurChatUid = uid;
		if (!_modelFriend.TryGetFriendInfo(uid, out var info))
		{
			userNameItem.Clear();
			return;
		}
		userNameItem.RefreshData(info.BaseSimpleShow, showRank: true, hideEmptyTitle: true);
		PrivateChatBox privateChatData = _modelChat.GetPrivateChatData(uid);
		if (privateChatData != null)
		{
			m_privateChatMsgList = privateChatData.GetTotalLog();
		}
		else
		{
			m_privateChatMsgList = null;
			ModelFacade4All.GetModel<ModelChat>().ClearFriendRedDot(uid);
		}
		UpdateChatMsg(isPrivate: true);
	}

	private void OnSelectQuick(int id)
	{
		ChatQuickMsgConfig chatQuickMsgConfig = PbConfigManager.GetTables().TbChatQuickMsgConfig.Get(id);
		if (chatQuickMsgConfig != null && chatQuickMsgConfig.Content.HasValue)
		{
			ChatMsgContent chatMsg = _modelChat.GenChatMsgContent(4, id);
			OnBtnSubmitClick(chatMsg);
		}
		SwitchBottomScrollMask(isOn: false);
	}

	private void OnSelectEmoji(int id)
	{
		if (!isEmojiPreActive)
		{
			if (id > 0)
			{
				ChatMsgContent chatMsg = _modelChat.GenChatMsgContent(2, id);
				OnBtnSubmitClick(chatMsg);
			}
			SwitchBottomScrollMask(isOn: false);
		}
	}

	private void OnClickBottomMask()
	{
		SwitchBottomScrollMask(isOn: false);
	}

	private void OnClickAddFriend()
	{
		_modelFriend.OpenFriendMainWindow(FRIEND_VIEW_TYPE.ViewRecommend);
	}

	private void OnRefreshChatRoomData(int iType)
	{
		switch (iType)
		{
		case 1:
		{
			RefreshChannelDropdown();
			int chatRoomId = _modelChat.GetWordChatData().chatRoomId;
			if (m_curWorldRoomId != chatRoomId)
			{
				m_curWorldRoomId = chatRoomId;
				if (m_curType == (CHAT_CHANNEL_TYPE)iType)
				{
					PublicChatBox wordChatData = _modelChat.GetWordChatData();
					m_roomChatMsgList = wordChatData.chatLog;
					UpdateChatMsg(isPrivate: false);
				}
			}
			break;
		}
		case 2:
		case 5:
		{
			PublicChatBox teamChatData = _modelChat.GetTeamChatData();
			int num = 0;
			if (teamChatData != null)
			{
				num = teamChatData.chatRoomId;
			}
			if (m_curTeamRoomId != num)
			{
				m_curTeamRoomId = num;
				if (m_curType == (CHAT_CHANNEL_TYPE)iType && num > 0)
				{
					PublicChatBox teamChatData2 = _modelChat.GetTeamChatData();
					m_roomChatMsgList = teamChatData2.chatLog;
					UpdateChatMsg(isPrivate: false);
				}
			}
			ModelBanPick model = ModelFacade4Lobby.GetModel<ModelBanPick>();
			RefreshTopTab(m_curType, model.IsInBattleBanPick);
			break;
		}
		default:
			OnRefreshChatRoomData(1);
			OnRefreshChatRoomData(2);
			break;
		}
	}

	private void OnRefreshChatData(int iType, uint uid)
	{
		if (iType != (int)m_curType)
		{
			return;
		}
		switch (iType)
		{
		case 1:
			UpdateChatMsg(isPrivate: false, isIncre: true);
			break;
		case 4:
		{
			if (m_curFriendId == uid)
			{
				if (m_privateChatMsgList == null || m_privateChatMsgList.Count == 0)
				{
					OnSelectFriend(m_curFriendId, force: true);
					break;
				}
				_modelChat.GetPrivateChatData(uid).GetTotalLog();
				UpdateChatMsg(isPrivate: true, isIncre: true);
				break;
			}
			m_friendList.Sort(_modelFriend.FriendListSort);
			int defIndex = 0;
			if (_modelChat.CurChatUid != 0)
			{
				defIndex = m_friendList.IndexOf(_modelChat.CurChatUid);
			}
			monoData.scrollPlayer.UpdateScrollView(m_friendList, defIndex);
			break;
		}
		case 2:
		case 5:
			UpdateChatMsg(isPrivate: false, isIncre: true);
			break;
		case 3:
			break;
		}
	}

	private void OnFriendListChange(bool arg1, uint arg2)
	{
		if (m_curType == CHAT_CHANNEL_TYPE.Friend)
		{
			OnSelectTab();
		}
	}

	private void OnFriendUpdate(int index, AUILoopCell cell)
	{
		uint uid = m_friendList.get_Item(index);
		FriendBtnItem obj = cell as FriendBtnItem;
		int newFriendMsgCount = _modelChat.GetNewFriendMsgCount(uid);
		obj.SetRedDotResult(newFriendMsgCount);
	}

	private void OnScreenBeginOpen(string screen)
	{
		if (!IsShow && screen.Equals(virtualParentUI))
		{
			tryShow = true;
			OnlyDoAnim(isFadeIn: true);
			Show();
		}
	}

	private void OnScreenOpen(string screen)
	{
		if (tryShow && screen.Equals(virtualParentUI))
		{
			tryShow = false;
		}
	}

	private void OnScreenClose(string screen)
	{
		if (tryShow)
		{
			if (screen.Equals(virtualParentUI))
			{
				tryShow = false;
				Hide();
			}
		}
		else if (IsShow && screen.EndsWith("WindowController"))
		{
			Hide();
		}
	}

	private void OnClickLinkInChat(string link)
	{
		int result3;
		if (link.StartsWith("user:"))
		{
			if (uint.TryParse(link.Substring(5), out var result))
			{
				_modelFriend = ModelFacade4All.GetModel<ModelFriend>();
				_modelFriend.OpenFriendInfoWindow(result, monoData.goBroadcast.transform);
			}
		}
		else if (link.StartsWith("roleskin:"))
		{
			if (int.TryParse(link.Substring(9), out var result2))
			{
				ModelFacade4All.GetModel<ModelSkin>().ShowSkinShowWindow(result2, 0);
			}
		}
		else if (link.StartsWith("weaponskin:") && int.TryParse(link.Substring(11), out result3))
		{
			ModelFacade4All.GetModel<ModelSkin>().ShowSkinShowWindow(result3, 1);
		}
	}

	private void OnNotifyBroadcastChatMsg()
	{
		RefreshTopBroadcast();
	}

	private void RefreshTopBroadcast()
	{
		if (CanShowTopBroadcast())
		{
			CancelTopBroadcastTask();
			_cancellationTokenSource = new CancellationTokenSource();
			ShowTopBroadcastTask(_cancellationTokenSource.Token).Forget();
		}
		else
		{
			CancelTopBroadcastTask();
			UIUtils.SetActive(monoData.goBroadcast, flag: false);
		}
	}

	private void CancelTopBroadcastTask()
	{
		if (_cancellationTokenSource != null)
		{
			_cancellationTokenSource.Cancel();
			_cancellationTokenSource.Dispose();
			_cancellationTokenSource = null;
		}
	}

	private bool CanShowTopBroadcast()
	{
		return m_curType == CHAT_CHANNEL_TYPE.World;
	}

	private async UniTask ShowTopBroadcastTask(CancellationToken ct)
	{
		PublicChatBox roomChatBox = _modelChat.GetWordChatData();
		if (roomChatBox == null)
		{
			return;
		}
		uint curId = ++_broadcastTaskId;
		if (!ct.IsCancellationRequested && roomChatBox.TryGetFirstBroadcastMsg(out var msg))
		{
			UIUtils.SetActive(monoData.goBroadcast, flag: true);
			_broadcastTop.RefreshData(msg.userData, msg.itemId, msg.navigateId);
			_ = Time.time;
			try
			{
				await UniTask.Delay(TopBroadcastShowTime, ignoreTimeScale: false, PlayerLoopTiming.Update, ct);
			}
			catch (OperationCanceledException)
			{
				if (curId == _broadcastTaskId)
				{
					UIUtils.SetActive(monoData.goBroadcast, flag: false);
				}
				return;
			}
			roomChatBox.WasteFirstBroadcastMsg();
			UIUtils.SetActive(monoData.goBroadcast, flag: false);
		}
		else
		{
			UIUtils.SetActive(monoData.goBroadcast, flag: false);
		}
	}

	private char OnValidateInput(string text, int charIndex, char addedChar)
	{
		if (UIUtils.IsEmoji(addedChar))
		{
			Debug.Log("表情符号被过滤");
			return '\0';
		}
		int num = UIUtils.CalculateMixedLength(text);
		int num2 = ((!UIUtils.IsChinese(addedChar)) ? 1 : 2);
		if (num + num2 > 40)
		{
			return '\0';
		}
		return addedChar;
	}

	private void OnKeyBoardStatusChange(TouchScreenKeyboard.Status arg0)
	{
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoChatPanelController>();
			dropdown_channel = monoData.goChannelSwitch.GetComponent<ComDropdownItem>();
			userNameItem = monoData.ComUserNameItem.GetComponent<ComUserNameItem>();
			_broadcastTop = monoData.goBroadcast.GetComponent<ChatBroadcastItem>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnBg.onClick.AddListener(OnBtnBgClick);
		monoData.btnMicphone.onClick.AddListener(OnBtnMicphoneClick);
		monoData.btnQuick.onClick.AddListener(OnBtnQuickClick);
		monoData.btnEmoji.onClick.AddListener(OnBtnEmojiClick);
		monoData.btnSubmit.onClick.AddListener(OnBtnSubmitClick);
		monoData.btnBottomMask.onClick.AddListener(OnClickBottomMask);
		monoData.btnAddFriend.onClick.AddListener(OnClickAddFriend);
		monoData.btnEmojiPreMask.onClick.AddListener(HideEmojiPreview);
		monoData.scrollPlayer.SetSelectChangeCallback(OnSelectFriend);
		monoData.inputTxt.characterValidation = TMP_InputField.CharacterValidation.CustomValidator;
		monoData.inputTxt.onValidateInput = OnValidateInput;
		monoData.inputTxt.onTouchScreenKeyboardStatusChanged.AddListener(OnKeyBoardStatusChange);
	}

	protected override void RemoveListeners()
	{
		monoData.btnBg.onClick.RemoveListener(OnBtnBgClick);
		monoData.btnMicphone.onClick.RemoveListener(OnBtnMicphoneClick);
		monoData.btnQuick.onClick.RemoveListener(OnBtnQuickClick);
		monoData.btnEmoji.onClick.RemoveListener(OnBtnEmojiClick);
		monoData.btnSubmit.onClick.RemoveListener(OnBtnSubmitClick);
		monoData.btnBottomMask.onClick.RemoveListener(OnClickBottomMask);
		monoData.btnAddFriend.onClick.RemoveListener(OnClickAddFriend);
		monoData.btnEmojiPreMask.onClick.RemoveListener(HideEmojiPreview);
		ComDropdownItem comDropdownItem = dropdown_channel;
		comDropdownItem.checkValueChangeValid = (Func<int, bool>)Delegate.Remove(comDropdownItem.checkValueChangeValid, new Func<int, bool>(OnSwitchChannel));
		monoData.scrollPlayer.Clear();
		monoData.inputTxt.onValidateInput = null;
		monoData.inputTxt.onTouchScreenKeyboardStatusChanged.RemoveListener(OnKeyBoardStatusChange);
	}

	private void ShowEmojiPreview(int emojiId, RectTransform trans)
	{
		if (trans == null)
		{
			return;
		}
		isEmojiPreActive = true;
		if (rect_previewContent == null)
		{
			rect_previewParent = monoData.scrollEmoji.GetComponent<RectTransform>();
			rect_previewContent = monoData.goEmojiPre.GetComponent<RectTransform>();
		}
		Vector2 vector = new Vector2(trans.localPosition.x + trans.rect.width / 2f, trans.localPosition.y + trans.rect.height);
		Vector2 vector2 = monoData.scrollEmoji.scrollView.content.TransformPoint(vector);
		Vector2 vector3 = rect_previewParent.InverseTransformPoint(vector2);
		UIUtils.SetActive(monoData.goEmojiPre, flag: true);
		UIUtils.SetActive(monoData.btnEmojiPreMask.gameObject, flag: true);
		rect_previewContent.localPosition = vector3;
		DecorationConfig decorationConfig = PbConfigManager.GetTables().TbDecoration.Get(emojiId);
		if (decorationConfig == null)
		{
			return;
		}
		ChatEmojiConfig chatEmojiConfig = PbConfigManager.GetTables().TbChatEmojiConfig.Get(decorationConfig.RelevanceId);
		if (UIUtils.SetImage(chatEmojiConfig.Icon, monoData.imgPreEmoji))
		{
			if (chatEmojiConfig.IsGIF)
			{
				monoData.imgPreEmoji.material = UIUtils.GifMaterial;
			}
			else
			{
				monoData.imgPreEmoji.material = null;
			}
		}
	}

	private void HideEmojiPreview()
	{
		isEmojiPreActive = false;
		UIUtils.SetActive(monoData.btnEmojiPreMask.gameObject, flag: false);
		UIUtils.SetActive(monoData.goEmojiPre, flag: false);
	}

	private void HideEmojiScroll()
	{
		UIUtils.SetActive(monoData.scrollEmoji.gameObject, flag: false);
		HideEmojiPreview();
	}
}
