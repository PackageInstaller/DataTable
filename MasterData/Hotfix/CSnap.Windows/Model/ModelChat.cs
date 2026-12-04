#define LOG_PUBLISH
using System.Collections.Generic;
using System.Text.RegularExpressions;
using CSnap.Client;
using CSnap.Core;
using CSnap.Gameplay;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Main.Client;
using ProtoCsmsg;
using ProtoObject;
using cfg.client;
using cfg.common;

namespace Model;

public class ModelChat : ModelBase
{
	public enum eLanguageID : ulong
	{
		WorldRoomName = 110032uL,
		TabWorld = 12140uL,
		TabFriend = 12141uL,
		TabTeam = 12142uL,
		FriendNum = 12146uL,
		Commit = 12147uL,
		Scroll2End = 12148uL,
		Emoji = 12149uL,
		Me = 12150uL,
		User = 12151uL,
		CommitWithCD = 12152uL,
		Error_Empty = 18121uL,
		BroadcastMsg = 12215uL
	}

	public int WorldChatInterval = 5000;

	public int OtherChatInterval = 3000;

	private string EmojiStr = string.Empty;

	private Dictionary<uint, int> m_friendRedDot = new Dictionary<uint, int>();

	private Dictionary<uint, PrivateChatBox> m_friendChatLog = new Dictionary<uint, PrivateChatBox>();

	private uint cur_chatUid;

	private List<RoomInfo> m_worldRoomData;

	private PublicChatBox m_worldChatLog;

	private Dictionary<int, int> m_chatRoomIdMap = new Dictionary<int, int>();

	private Dictionary<int, PublicChatBox> m_chatRoomBoxMap = new Dictionary<int, PublicChatBox>();

	private SimpleChatMsg m_lastMsg;

	private CHAT_CHANNEL_TYPE m_lastMsgType;

	private uint m_lastMsgUserId;

	private string m_lastMsgUserName;

	private uint m_lastRoomId;

	private bool m_ignorWorldMsg;

	private bool m_cacheNewMsg;

	private List<UserChatMsg> m_privateChatLog;

	private Dictionary<int, List<int>> m_quickMsgGroup = new Dictionary<int, List<int>>();

	public uint CurChatUid
	{
		get
		{
			return cur_chatUid;
		}
		set
		{
			cur_chatUid = value;
		}
	}

	public SimpleChatMsg LastMsg => m_lastMsg;

	public CHAT_CHANNEL_TYPE LastMsgType => m_lastMsgType;

	public string LastMsgUser
	{
		get
		{
			if (string.IsNullOrEmpty(m_lastMsgUserName) && m_lastMsgUserId != 0 && ModelFacade4All.GetModel<ModelFriend>().TryGetFriendInfo(m_lastMsgUserId, out var info))
			{
				m_lastMsgUserName = info.BaseSimpleShow.UserName;
			}
			return m_lastMsgUserName;
		}
	}

	public bool IgnorWorldMsg
	{
		get
		{
			return m_ignorWorldMsg;
		}
		set
		{
			m_ignorWorldMsg = value;
		}
	}

	public List<RoomInfo> GetWorldRoomInfo()
	{
		return m_worldRoomData;
	}

	public List<UserChatMsg> GetNewPrivateChatLog()
	{
		return m_privateChatLog;
	}

	protected override void Ctor()
	{
		base.Ctor();
		BindServerMessage(typeof(SC_Friend_Chat_Send_Msg), On_SC_Friend_Chat_Send_Msg);
		BindServerMessage(typeof(SC_Friend_Chat_Msg_Notify), On_SC_Friend_Chat_Msg_Notify);
		BindServerMessage(typeof(SC_RoomChatSendMsgRsp), On_SC_RoomChatSendMsgRsp);
		BindServerMessage(typeof(SC_RoomChatSendMsgNtf), On_SC_RoomChatSendMsgNtf);
		BindServerMessage(typeof(SC_GetChatRoomInfoRsp), On_SC_GetChatRoomInfoRsp);
		BindServerMessage(typeof(SC_JoinChatRoomInfoRsp), On_SC_JoinChatRoomInfoRsp);
		BindServerMessage(typeof(SC_LeaveChatRoomNtf), On_SC_DeleteChatRoomNtf);
		Signals.Get<RefreshLobbyPlayerData>().AddListener(InitHistoryChatData);
		Signals.Get<FriendListChange>().AddListener(OnFriendListChange);
		InitQuickMsgCfg();
		InitHistoryChatData();
		GameConst gameConst = PbConfigManager.GetTables().TbGameConst.Get(10101);
		if (gameConst != null)
		{
			WorldChatInterval = gameConst.IntData * 1000;
		}
		GameConst gameConst2 = PbConfigManager.GetTables().TbGameConst.Get(10104);
		if (gameConst2 != null)
		{
			OtherChatInterval = gameConst2.IntData * 1000;
		}
		LocalizationManager.Instance.TryGetLanguage(12149uL, out EmojiStr);
	}

	protected override void Dtor()
	{
		UnbindServerMessage(typeof(SC_Friend_Chat_Send_Msg), On_SC_Friend_Chat_Send_Msg);
		UnbindServerMessage(typeof(SC_Friend_Chat_Msg_Notify), On_SC_Friend_Chat_Msg_Notify);
		UnbindServerMessage(typeof(SC_RoomChatSendMsgRsp), On_SC_RoomChatSendMsgRsp);
		UnbindServerMessage(typeof(SC_RoomChatSendMsgNtf), On_SC_RoomChatSendMsgNtf);
		UnbindServerMessage(typeof(SC_GetChatRoomInfoRsp), On_SC_GetChatRoomInfoRsp);
		UnbindServerMessage(typeof(SC_JoinChatRoomInfoRsp), On_SC_JoinChatRoomInfoRsp);
		UnbindServerMessage(typeof(SC_LeaveChatRoomNtf), On_SC_DeleteChatRoomNtf);
		Signals.Get<RefreshLobbyPlayerData>().RemoveListener(InitHistoryChatData);
		Signals.Get<FriendListChange>().RemoveListener(OnFriendListChange);
		Clear();
	}

	protected override void OnReset()
	{
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 2)
		{
			Clear();
		}
	}

	protected void Clear()
	{
		foreach (PrivateChatBox value in m_friendChatLog.Values)
		{
			GenericPool<PrivateChatBox>.Release(value);
		}
		m_friendChatLog.Clear();
		cur_chatUid = 0u;
		if (m_worldRoomData != null)
		{
			CollectionPool<List<RoomInfo>, RoomInfo>.Release(m_worldRoomData);
			m_worldRoomData = null;
		}
		if (m_worldChatLog != null)
		{
			GenericPool<PublicChatBox>.Release(m_worldChatLog);
			m_worldChatLog = null;
		}
		foreach (PublicChatBox value2 in m_chatRoomBoxMap.Values)
		{
			GenericPool<PublicChatBox>.Release(value2);
		}
		m_chatRoomBoxMap.Clear();
		m_chatRoomIdMap.Clear();
		m_lastMsg = default;
	}

	public int GetNewFriendMsgCount()
	{
		int num = 0;
		foreach (int value in m_friendRedDot.Values)
		{
			num += value;
		}
		return num;
	}

	public int GetNewFriendMsgCount(uint uid)
	{
		if (m_friendRedDot.ContainsKey(uid))
		{
			return m_friendRedDot.get_Item(uid);
		}
		return 0;
	}

	public void ClearFriendRedDot(uint uid)
	{
		if (m_friendRedDot.ContainsKey(uid))
		{
			m_friendRedDot.Remove(uid);
		}
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.NewFriendChatMsg);
		SaveRedDotDataData();
	}

	public PrivateChatBox GetPrivateChatData(uint frienbdUid)
	{
		return GetPrivateChatBox(frienbdUid);
	}

	public PublicChatBox GetWordChatData()
	{
		if (m_worldChatLog == null)
		{
			m_worldChatLog = GenericPool<PublicChatBox>.Get();
		}
		return m_worldChatLog;
	}

	public PublicChatBox GetPublicChatBox(CHAT_CHANNEL_TYPE roomType)
	{
		return GetPublicChatBox((int)roomType);
	}

	public PublicChatBox GetPublicChatBox(int roomType, bool isCreate = false)
	{
		if (m_chatRoomBoxMap.TryGetValue(roomType, out var value))
		{
			return value;
		}
		if (isCreate)
		{
			value = GenericPool<PublicChatBox>.Get();
			m_chatRoomBoxMap.Add(roomType, value);
			return value;
		}
		return null;
	}

	public PublicChatBox GetTeamChatData()
	{
		if (m_chatRoomBoxMap.TryGetValue(2, out var value) && value.chatRoomId > 0)
		{
			return value;
		}
		if (m_chatRoomBoxMap.TryGetValue(5, out value) && value.chatRoomId > 0)
		{
			return value;
		}
		return null;
	}

	public PublicChatBox GetInGameChatData(bool isCamp = true)
	{
		if (isCamp)
		{
			return GetPublicChatBox(CHAT_CHANNEL_TYPE.Camp);
		}
		return GetPublicChatBox(CHAT_CHANNEL_TYPE.Ds);
	}

	public int GetRoomType(int roomId)
	{
		if (m_chatRoomIdMap.TryGetValue(roomId, out var value))
		{
			return value;
		}
		return 0;
	}

	public void EnterBattle()
	{
		m_cacheNewMsg = true;
		if (m_privateChatLog == null)
		{
			m_privateChatLog = CollectionPool<List<UserChatMsg>, UserChatMsg>.Get();
		}
		m_privateChatLog.Clear();
		List<SimpleChatMsg> result = CollectionPool<List<SimpleChatMsg>, SimpleChatMsg>.Get();
		foreach (KeyValuePair<uint, int> item in m_friendRedDot)
		{
			PrivateChatBox privateChatBox = GetPrivateChatBox(item.Key);
			privateChatBox.GetLog(item.Value, ref result);
			ModelFriend model = ModelFacade4All.GetModel<ModelFriend>();
			for (int i = 0; i < result.Count; i++)
			{
				m_privateChatLog.Add(GenUserChatMsg(model, privateChatBox.userId, result.get_Item(i)));
			}
			result.Clear();
		}
		m_privateChatLog.Sort(SortChatMsg);
		m_worldChatLog?.ClearMsgLog();
		ClearLastMsgCache();
		ReqRoomInfo(CHAT_CHANNEL_TYPE.Camp);
	}

	public void ExitBattle()
	{
		m_cacheNewMsg = false;
		if (m_privateChatLog != null)
		{
			CollectionPool<List<UserChatMsg>, UserChatMsg>.Release(m_privateChatLog);
			m_privateChatLog = null;
		}
		m_worldChatLog?.ClearMsgLog();
		ClearLastMsgCache();
	}

	private void ClearLastMsgCache()
	{
		m_lastMsg = default;
		m_lastMsgType = CHAT_CHANNEL_TYPE.Null;
		m_lastMsgUserId = 0u;
		m_lastMsgUserName = string.Empty;
	}

	public eChatCfgType ConvertChatType(CHAT_CHANNEL_TYPE chatType)
	{
		eChatCfgType eChatCfgType2 = eChatCfgType.All;
		return chatType switch
		{
			CHAT_CHANNEL_TYPE.World => eChatCfgType.World, 
			CHAT_CHANNEL_TYPE.Friend => eChatCfgType.Private, 
			_ => eChatCfgType.Team, 
		};
	}

	public List<int> GetQuickMsgList(CHAT_CHANNEL_TYPE chatType, eChatGameStage stage, int gameMode = 0)
	{
		eChatCfgType chatCfgType = ConvertChatType(chatType);
		return GetQuickMsgList(chatCfgType, stage, gameMode);
	}

	public List<int> GetQuickMsgList(eChatCfgType chatCfgType, eChatGameStage stage, int gameMode = 0)
	{
		List<int> list = CollectionPool<List<int>, int>.Get();
		_ = PbConfigManager.GetTables().TbChatQuickMsgConfig;
		if (m_quickMsgGroup.TryGetValue(0, out var value))
		{
			CheckQuickMsg(value, list, stage, gameMode);
		}
		if (m_quickMsgGroup.TryGetValue((int)chatCfgType, out var value2))
		{
			CheckQuickMsg(value2, list, stage, gameMode);
		}
		list.Sort(QuickMsgSort);
		return list;
	}

	private void CheckQuickMsg(List<int> idLst, List<int> target, eChatGameStage stage, int gameMode = 0)
	{
		TbChatQuickMsgConfig tbChatQuickMsgConfig = PbConfigManager.GetTables().TbChatQuickMsgConfig;
		foreach (int item in idLst)
		{
			ChatQuickMsgConfig chatQuickMsgConfig = tbChatQuickMsgConfig.Get(item);
			if (chatQuickMsgConfig.GameMode <= 0 || chatQuickMsgConfig.GameMode == gameMode)
			{
				if (chatQuickMsgConfig.GameStage == 0)
				{
					target.Add(item);
				}
				else if (((uint)chatQuickMsgConfig.GameStage & (uint)stage) != 0)
				{
					target.Add(item);
				}
			}
		}
	}

	public ChatMsgContent GenChatMsgContent(string content)
	{
		ChatMsgContent chatMsgContent = GenericPool<ChatMsgContent>.Get();
		chatMsgContent.MsgType = 1;
		chatMsgContent.EmojiId = 0;
		chatMsgContent.Content = content;
		return chatMsgContent;
	}

	public ChatMsgContent GenChatMsgContent(int msgType, int emojiId)
	{
		ChatMsgContent chatMsgContent = GenericPool<ChatMsgContent>.Get();
		chatMsgContent.MsgType = msgType;
		chatMsgContent.EmojiId = emojiId;
		return chatMsgContent;
	}

	public void SencMsg2Friend(uint uid, ChatMsgContent content)
	{
		CS_Friend_Chat_Send_Msg cS_Friend_Chat_Send_Msg = GenericPool<CS_Friend_Chat_Send_Msg>.Get();
		cS_Friend_Chat_Send_Msg.ToUid = uid;
		cS_Friend_Chat_Send_Msg.MsgDetail = content;
		NetManager.Instance.Send(cS_Friend_Chat_Send_Msg);
		GenericPool<ChatMsgContent>.Release(content, collectionCheck: false);
		GenericPool<CS_Friend_Chat_Send_Msg>.Release(cS_Friend_Chat_Send_Msg, collectionCheck: false);
		PrivateChatBox privateChatBox = GetPrivateChatBox(uid, create: true);
		SimpleChatMsg sendChatMsg = new SimpleChatMsg
		{
			msgType = (short)content.MsgType,
			timeStamp = Util.GetServerTimeStampMs(),
			isOwner = true
		};
		switch (content.MsgType)
		{
		case 1:
			sendChatMsg.content = content.Content;
			break;
		case 2:
			sendChatMsg.cfgId = content.EmojiId;
			break;
		case 4:
			sendChatMsg.cfgId = content.EmojiId;
			break;
		}
		privateChatBox.sendChatMsg = sendChatMsg;
		privateChatBox.RefreshLastTimeStamp();
	}

	public void SencMsg2Room(CHAT_CHANNEL_TYPE roomType, ChatMsgContent content)
	{
		CS_RoomChatSendMsgReq cS_RoomChatSendMsgReq = GenericPool<CS_RoomChatSendMsgReq>.Get();
		switch (roomType)
		{
		case CHAT_CHANNEL_TYPE.World:
			if (m_worldChatLog.chatRoomId == 0)
			{
				Log.Error("[Chat] SencMsg2World error, roomId is null.");
				return;
			}
			cS_RoomChatSendMsgReq.RoomId = m_worldChatLog.chatRoomId;
			cS_RoomChatSendMsgReq.RoomType = (int)roomType;
			GetWordChatData().RefreshLastTimeStamp();
			break;
		case CHAT_CHANNEL_TYPE.Team:
		case CHAT_CHANNEL_TYPE.Ds:
		{
			PublicChatBox teamChatData = GetTeamChatData();
			if (teamChatData == null || teamChatData.chatRoomId == 0)
			{
				Log.Error("[Chat] SencMsg2Team error, roomId is null.");
				return;
			}
			cS_RoomChatSendMsgReq.RoomId = teamChatData.chatRoomId;
			cS_RoomChatSendMsgReq.RoomType = (int)roomType;
			teamChatData.RefreshLastTimeStamp();
			break;
		}
		default:
		{
			PublicChatBox publicChatBox = GetPublicChatBox(roomType);
			if (publicChatBox == null || publicChatBox.chatRoomId == 0)
			{
				Log.Error("[Chat] SencMsg2Team error, roomId is null.");
				return;
			}
			cS_RoomChatSendMsgReq.RoomId = publicChatBox.chatRoomId;
			cS_RoomChatSendMsgReq.RoomType = (int)roomType;
			publicChatBox.RefreshLastTimeStamp();
			break;
		}
		}
		cS_RoomChatSendMsgReq.Msg = new RoomChatMsg();
		cS_RoomChatSendMsgReq.Msg.MsgDetail = content;
		NetManager.Instance.Send(cS_RoomChatSendMsgReq);
		GenericPool<CS_RoomChatSendMsgReq>.Release(cS_RoomChatSendMsgReq, collectionCheck: false);
	}

	public void ReqRoomInfo(CHAT_CHANNEL_TYPE roomType, bool isForce = true)
	{
		if (!isForce)
		{
			switch (roomType)
			{
			case CHAT_CHANNEL_TYPE.Null:
			{
				PublicChatBox teamChatData = GetTeamChatData();
				if (m_worldRoomData.Count > 0 && m_worldChatLog != null && m_worldChatLog.chatRoomId > 0 && teamChatData != null && teamChatData.chatRoomId > 0)
				{
					Signals.Get<RefreshChatRoomData>().Dispatch(0);
					return;
				}
				break;
			}
			case CHAT_CHANNEL_TYPE.World:
				if (m_worldRoomData.Count > 0 && m_worldChatLog != null && m_worldChatLog.chatRoomId > 0)
				{
					Signals.Get<RefreshChatRoomData>().Dispatch(1);
				}
				break;
			default:
			{
				PublicChatBox publicChatBox = GetPublicChatBox(roomType);
				if (publicChatBox != null && publicChatBox.chatRoomId > 0)
				{
					Signals.Get<RefreshChatRoomData>().Dispatch((int)roomType);
				}
				break;
			}
			}
		}
		CS_GetChatRoomInfoReq cS_GetChatRoomInfoReq = GenericPool<CS_GetChatRoomInfoReq>.Get();
		cS_GetChatRoomInfoReq.RoomType.Clear();
		if (roomType == CHAT_CHANNEL_TYPE.Null)
		{
			cS_GetChatRoomInfoReq.RoomType.Add(1);
			cS_GetChatRoomInfoReq.RoomType.Add(2);
			cS_GetChatRoomInfoReq.RoomType.Add(5);
		}
		else
		{
			cS_GetChatRoomInfoReq.RoomType.Add((int)roomType);
		}
		NetManager.Instance.Send(cS_GetChatRoomInfoReq);
		GenericPool<CS_GetChatRoomInfoReq>.Release(cS_GetChatRoomInfoReq, collectionCheck: false);
	}

	public CHAT_CHANNEL_TYPE GetCurrentBattleChannelType()
	{
		ModelBattle model = ModelFacade4All.GetModel<ModelBattle>();
		if (model.IsInBattle || model.IsInBattleSettle)
		{
			return CHAT_CHANNEL_TYPE.Camp;
		}
		ModelRoom model2 = ModelFacade4Lobby.GetModel<ModelRoom>();
		if (model2 != null && model2.IsInRoom())
		{
			return CHAT_CHANNEL_TYPE.Room;
		}
		return CHAT_CHANNEL_TYPE.Team;
	}

	public void ReqRoomInfo4GME()
	{
		CS_GetChatRoomInfoReq cS_GetChatRoomInfoReq = GenericPool<CS_GetChatRoomInfoReq>.Get();
		cS_GetChatRoomInfoReq.RoomType.Clear();
		cS_GetChatRoomInfoReq.RoomType.Add(2);
		cS_GetChatRoomInfoReq.RoomType.Add(5);
		cS_GetChatRoomInfoReq.RoomType.Add(7);
		NetManager.Instance.Send(cS_GetChatRoomInfoReq);
		GenericPool<CS_GetChatRoomInfoReq>.Release(cS_GetChatRoomInfoReq, collectionCheck: false);
	}

	public void ReqSwitchRoom(CHAT_CHANNEL_TYPE roomType, int roomId)
	{
		CS_JoinChatRoomInfoReq cS_JoinChatRoomInfoReq = GenericPool<CS_JoinChatRoomInfoReq>.Get();
		cS_JoinChatRoomInfoReq.RoomType = (int)roomType;
		cS_JoinChatRoomInfoReq.RoomId = roomId;
		NetManager.Instance.Send(cS_JoinChatRoomInfoReq);
		GenericPool<CS_JoinChatRoomInfoReq>.Release(cS_JoinChatRoomInfoReq, collectionCheck: false);
	}

	private void On_SC_Friend_Chat_Send_Msg(IMessage iMsg)
	{
		SC_Friend_Chat_Send_Msg sC_Friend_Chat_Send_Msg = (SC_Friend_Chat_Send_Msg)iMsg;
		if (sC_Friend_Chat_Send_Msg.ErrCode != 0)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_Friend_Chat_Send_Msg.ErrCode);
			return;
		}
		PrivateChatBox privateChatBox = GetPrivateChatBox(sC_Friend_Chat_Send_Msg.ToUid, create: true);
		SimpleChatMsg sendChatMsg = privateChatBox.sendChatMsg;
		if (!IsSimpleChatMsgEmpty(sendChatMsg))
		{
			privateChatBox.chatLog.Add(sendChatMsg);
			privateChatBox.sendChatMsg = default;
			ChatDataManager.AppendMessage(sC_Friend_Chat_Send_Msg.ToUid, sendChatMsg);
		}
		privateChatBox.RefreshLastTimeStamp();
		Signals.Get<RefreshChatData>().Dispatch(4, sC_Friend_Chat_Send_Msg.ToUid);
	}

	private void On_SC_Friend_Chat_Msg_Notify(IMessage iMsg)
	{
		foreach (UserChatBox chatBox in ((SC_Friend_Chat_Msg_Notify)iMsg).ChatBoxs)
		{
			PrivateChatBox privateChatBox = GetPrivateChatBox(chatBox.FromUid, create: true);
			foreach (FriendChatMsg msg in chatBox.Msgs)
			{
				SimpleChatMsg simpleChatMsg = new SimpleChatMsg
				{
					isOwner = false,
					timeStamp = msg.Time,
					msgType = (short)msg.MsgDetail.MsgType,
					cfgId = msg.MsgDetail.EmojiId,
					content = msg.MsgDetail.Content
				};
				privateChatBox.chatLog.Add(simpleChatMsg);
				RefreshLastMsg(simpleChatMsg.timeStamp, simpleChatMsg.msgType, simpleChatMsg.cfgId, privateChatBox.userId, simpleChatMsg.content, CHAT_CHANNEL_TYPE.Friend, chatBox.FromUid);
				ChatDataManager.AppendMessage(chatBox.FromUid, simpleChatMsg);
				if (m_cacheNewMsg)
				{
					ModelFriend model = ModelFacade4All.GetModel<ModelFriend>();
					m_privateChatLog.Add(GenUserChatMsg(model, chatBox.FromUid, simpleChatMsg));
				}
			}
			if (cur_chatUid != chatBox.FromUid)
			{
				AddRedDot(chatBox.FromUid, chatBox.Msgs.Count);
			}
			Signals.Get<RefreshChatData>().Dispatch(4, chatBox.FromUid);
		}
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.NewFriendChatMsg);
		SaveRedDotDataData();
	}

	private void On_SC_RoomChatSendMsgRsp(IMessage iMsg)
	{
		SC_RoomChatSendMsgRsp sC_RoomChatSendMsgRsp = (SC_RoomChatSendMsgRsp)iMsg;
		if (sC_RoomChatSendMsgRsp.ErrCode != 0)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_RoomChatSendMsgRsp.ErrCode);
		}
		else if (sC_RoomChatSendMsgRsp.RoomType == 1)
		{
			GetWordChatData().RefreshLastTimeStamp();
		}
	}

	private void On_SC_RoomChatSendMsgNtf(IMessage iMsg)
	{
		bool flag = true;
		SC_RoomChatSendMsgNtf sC_RoomChatSendMsgNtf = (SC_RoomChatSendMsgNtf)iMsg;
		CHAT_CHANNEL_TYPE cHAT_CHANNEL_TYPE = (CHAT_CHANNEL_TYPE)sC_RoomChatSendMsgNtf.RoomType;
		PublicChatBox publicChatBox = null;
		if (GetWordChatData().chatRoomId == sC_RoomChatSendMsgNtf.RoomId)
		{
			cHAT_CHANNEL_TYPE = CHAT_CHANNEL_TYPE.World;
		}
		else if (m_chatRoomIdMap.ContainsKey(sC_RoomChatSendMsgNtf.RoomId))
		{
			cHAT_CHANNEL_TYPE = (CHAT_CHANNEL_TYPE)m_chatRoomIdMap.get_Item(sC_RoomChatSendMsgNtf.RoomId);
		}
		if (cHAT_CHANNEL_TYPE == CHAT_CHANNEL_TYPE.World)
		{
			publicChatBox = GetWordChatData();
			if (IgnorWorldMsg)
			{
				flag = false;
			}
		}
		else
		{
			publicChatBox = GetPublicChatBox(cHAT_CHANNEL_TYPE);
		}
		if (publicChatBox == null)
		{
			return;
		}
		UserChatMsg userChatMsg = default;
		bool flag2 = false;
		if (sC_RoomChatSendMsgNtf.Msgs.Count == 0)
		{
			flag = false;
		}
		else
		{
			for (int i = 0; i < sC_RoomChatSendMsgNtf.Msgs.Count; i++)
			{
				userChatMsg = GenUserChatMsg(sC_RoomChatSendMsgNtf.Msgs.get_Item(i));
				if (userChatMsg.msgType != 6)
				{
					publicChatBox.chatLog.Add(userChatMsg);
					switch (cHAT_CHANNEL_TYPE)
					{
					case CHAT_CHANNEL_TYPE.Team:
						Signals.Get<NotifyTeamChatMsg>().Dispatch(userChatMsg.userData.UserId, userChatMsg.msgType, userChatMsg.cfgId, userChatMsg.content);
						break;
					case CHAT_CHANNEL_TYPE.Camp:
						Signals.Get<NotifyDSChatMsg>().Dispatch(UIUtils.ClientDisplayUserName(userChatMsg.userData.UserName), GetMsgStr(userChatMsg.msgType, userChatMsg.cfgId, userChatMsg.content));
						break;
					}
					if (userChatMsg.msgType == 5)
					{
						publicChatBox.EnqueueBroadcastMsg(userChatMsg);
						flag2 = true;
					}
				}
				else
				{
					flag = false;
					RoomChatMsg roomChatMsg = sC_RoomChatSendMsgNtf.Msgs.get_Item(i);
					Signals.Get<OnReceivedLogicChatRoomMsg>().Dispatch(roomChatMsg.UserBase.UserId, roomChatMsg.MsgDetail);
				}
			}
		}
		if (flag2)
		{
			Signals.Get<NotifyBroadcastChatMsg>().Dispatch();
		}
		if (flag)
		{
			if (userChatMsg.msgType == 5)
			{
				RefreshLastMsg(userChatMsg.timeStamp, userChatMsg.msgType, userChatMsg.itemId, string.Empty, UIUtils.ClientDisplayUserName(userChatMsg.userData.UserName), cHAT_CHANNEL_TYPE, (uint)publicChatBox.chatRoomId, userChatMsg.navigateId);
			}
			else
			{
				RefreshLastMsg(userChatMsg.timeStamp, userChatMsg.msgType, userChatMsg.cfgId, userChatMsg.userData.UserName, userChatMsg.content, cHAT_CHANNEL_TYPE, (uint)publicChatBox.chatRoomId);
			}
		}
		Signals.Get<RefreshChatData>().Dispatch((int)cHAT_CHANNEL_TYPE, (uint)publicChatBox.chatRoomId);
	}

	private string GetMsgStr(short msgType, int cfgId, string content)
	{
		switch (msgType)
		{
		case 1:
			return content;
		case 2:
			return GetEmojiStr(cfgId);
		case 4:
		{
			ChatQuickMsgConfig chatQuickMsgConfig = PbConfigManager.GetTables().TbChatQuickMsgConfig.Get(cfgId);
			if (chatQuickMsgConfig.Content.HasValue)
			{
				LocalizationManager.Instance.TryGetLanguage((ulong)chatQuickMsgConfig.Content.Value, out var value);
				return value;
			}
			break;
		}
		}
		return null;
	}

	private string GetEmojiStr(int cfgId)
	{
		DecorationConfig decorationConfig = PbConfigManager.GetTables().TbDecoration.Get(cfgId);
		if (decorationConfig != null)
		{
			ChatEmojiConfig chatEmojiConfig = PbConfigManager.GetTables().TbChatEmojiConfig.Get(decorationConfig.RelevanceId);
			if (chatEmojiConfig != null && chatEmojiConfig.IconName.HasValue && chatEmojiConfig.IconName > 0)
			{
				LocalizationManager.Instance.TryGetLanguage((ulong)chatEmojiConfig.IconName.Value, out var value);
				return value;
			}
		}
		return EmojiStr;
	}

	public ulong GetQuickMsgLan(int cfgId)
	{
		ChatQuickMsgConfig chatQuickMsgConfig = PbConfigManager.GetTables().TbChatQuickMsgConfig.Get(cfgId);
		if (chatQuickMsgConfig.Content.HasValue)
		{
			return (ulong)chatQuickMsgConfig.Content.Value;
		}
		return 0uL;
	}

	public ulong GetEmojiLan(int cfgId)
	{
		DecorationConfig decorationConfig = PbConfigManager.GetTables().TbDecoration.Get(cfgId);
		if (decorationConfig != null)
		{
			ChatEmojiConfig chatEmojiConfig = PbConfigManager.GetTables().TbChatEmojiConfig.Get(decorationConfig.RelevanceId);
			if (chatEmojiConfig != null && chatEmojiConfig.IconName.HasValue && chatEmojiConfig.IconName > 0)
			{
				return (ulong)chatEmojiConfig.IconName.Value;
			}
		}
		return 0uL;
	}

	public string GetBroadcastMsgShortText(int itemId, string userName, int navId)
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		Navigate navigate = PbConfigManager.GetTables().TbNavigate.Get(navId);
		if (itemsBase != null && navigate != null && LocalizationManager.Instance.TryGetLanguage(12215uL, out var value) && LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase.Name, out var value2) && LocalizationManager.Instance.TryGetLanguage((ulong)navigate.Name.Value, out var value3))
		{
			value = Regex.Replace(value, "</?[a-zA-Z][^<>]*?>", string.Empty);
			return string.Format(value, userName, value3, null, value2);
		}
		return string.Empty;
	}

	public string GetBroadcastMsgSimpleText(int itemId, string userName, int navId)
	{
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemId);
		Navigate navigate = PbConfigManager.GetTables().TbNavigate.Get(navId);
		if (itemsBase != null && navigate != null && LocalizationManager.Instance.TryGetLanguage(12215uL, out var value) && LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase.Name, out var value2) && LocalizationManager.Instance.TryGetLanguage((ulong)navigate.Name.Value, out var value3))
		{
			return string.Format(value, userName, value3, "FFFFFF", value2);
		}
		return string.Empty;
	}

	private void On_SC_GetChatRoomInfoRsp(IMessage iMsg)
	{
		SC_GetChatRoomInfoRsp sC_GetChatRoomInfoRsp = (SC_GetChatRoomInfoRsp)iMsg;
		if (sC_GetChatRoomInfoRsp.ErrCode != 0)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_GetChatRoomInfoRsp.ErrCode);
			return;
		}
		if (sC_GetChatRoomInfoRsp.WorldRoomInfo.Count > 0 || sC_GetChatRoomInfoRsp.CurrentWorldRoomId > 0)
		{
			if (sC_GetChatRoomInfoRsp.WorldRoomInfo.Count > 0)
			{
				InitWorldRoomInfo(sC_GetChatRoomInfoRsp.WorldRoomInfo);
			}
			if (sC_GetChatRoomInfoRsp.CurrentWorldRoomId > 0)
			{
				InitCurWorldRoom(sC_GetChatRoomInfoRsp.CurrentWorldRoomId);
			}
			Signals.Get<RefreshChatRoomData>().Dispatch(1);
		}
		HashSet<int> hashSet = CollectionPool<HashSet<int>, int>.Get();
		foreach (int item in sC_GetChatRoomInfoRsp.RoomType)
		{
			hashSet.Add(item);
		}
		bool flag = false;
		TeamRoomInfo teamRoomInfo = null;
		if (sC_GetChatRoomInfoRsp.TeamRoomInfo != null && sC_GetChatRoomInfoRsp.TeamRoomInfo.Count > 0)
		{
			int currentBattleChannelType = (int)GetCurrentBattleChannelType();
			foreach (TeamRoomInfo item2 in sC_GetChatRoomInfoRsp.TeamRoomInfo)
			{
				InitChatRoomBox(item2);
				if (hashSet.Contains(item2.RoomType))
				{
					hashSet.Remove(item2.RoomType);
				}
				if (currentBattleChannelType == item2.RoomType)
				{
					teamRoomInfo = item2;
				}
			}
			flag = true;
		}
		if (hashSet.Count > 0)
		{
			foreach (int item3 in hashSet)
			{
				ClearChatRoomBox(item3);
			}
			flag = true;
		}
		if (flag)
		{
			Signals.Get<RefreshChatRoomData>().Dispatch(2);
		}
		if (teamRoomInfo != null)
		{
			Signals.Get<OnReceivedLogicChatRoomInfo>().Dispatch(teamRoomInfo);
		}
	}

	private void On_SC_JoinChatRoomInfoRsp(IMessage iMsg)
	{
		SC_JoinChatRoomInfoRsp sC_JoinChatRoomInfoRsp = (SC_JoinChatRoomInfoRsp)iMsg;
		if (sC_JoinChatRoomInfoRsp.ErrCode != 0)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_JoinChatRoomInfoRsp.ErrCode);
			return;
		}
		CHAT_CHANNEL_TYPE roomType = (CHAT_CHANNEL_TYPE)sC_JoinChatRoomInfoRsp.RoomType;
		if (roomType == CHAT_CHANNEL_TYPE.World)
		{
			InitCurWorldRoom(sC_JoinChatRoomInfoRsp.WorldRoomInfo);
			Signals.Get<RefreshChatRoomData>().Dispatch(1);
		}
		else
		{
			if (sC_JoinChatRoomInfoRsp.TeamRoomInfo != null && sC_JoinChatRoomInfoRsp.TeamRoomInfo.RoomId > 0)
			{
				InitChatRoomBox(sC_JoinChatRoomInfoRsp.TeamRoomInfo);
			}
			else
			{
				ClearChatRoomBox(sC_JoinChatRoomInfoRsp.RoomType);
			}
			Signals.Get<RefreshChatRoomData>().Dispatch(sC_JoinChatRoomInfoRsp.RoomType);
		}
		if (GetCurrentBattleChannelType() == roomType)
		{
			Signals.Get<OnReceivedLogicChatRoomInfo>().Dispatch(sC_JoinChatRoomInfoRsp.TeamRoomInfo);
		}
	}

	private void On_SC_DeleteChatRoomNtf(IMessage iMsg)
	{
		SC_LeaveChatRoomNtf sC_LeaveChatRoomNtf = (SC_LeaveChatRoomNtf)iMsg;
		ClearChatRoomBox(sC_LeaveChatRoomNtf.RoomType);
	}

	private void OnFriendListChange(bool isAdd, uint uid)
	{
		bool flag = false;
		if (isAdd)
		{
			if (uid == 0)
			{
				HashSet<uint> hashSet = new HashSet<uint>(ModelFacade4All.GetModel<ModelFriend>().GetViewTypeList(FRIEND_VIEW_TYPE.ViewFriend));
				List<uint> list = CollectionPool<List<uint>, uint>.Get();
				list.AddRange(m_friendRedDot.Keys);
				for (int i = 0; i < list.Count; i++)
				{
					if (m_friendRedDot.get_Item(list.get_Item(i)) == 0 || !hashSet.Contains(list.get_Item(i)))
					{
						m_friendRedDot.Remove(list.get_Item(i));
						OnClearFriendData(list.get_Item(i));
					}
				}
				flag = true;
			}
			else
			{
				OnClearFriendData(uid);
			}
		}
		else
		{
			OnClearFriendData(uid);
			if (m_friendRedDot.ContainsKey(uid))
			{
				m_friendRedDot.Remove(uid);
				flag = true;
			}
		}
		if (flag)
		{
			SaveRedDotDataData();
			ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.NewFriendChatMsg);
		}
	}

	private void InitQuickMsgCfg()
	{
		m_quickMsgGroup.Clear();
		m_quickMsgGroup.Add(0, CollectionPool<List<int>, int>.Get());
		for (int i = 0; i < 3; i++)
		{
			int key = 1 << i;
			m_quickMsgGroup.Add(key, CollectionPool<List<int>, int>.Get());
		}
		List<ChatQuickMsgConfig> dataList = PbConfigManager.GetTables().TbChatQuickMsgConfig.DataList;
		for (int j = 0; j < dataList.Count; j++)
		{
			int chatType = dataList.get_Item(j).ChatType;
			if (dataList.get_Item(j).ChatType == 0)
			{
				m_quickMsgGroup.get_Item(chatType).Add(dataList.get_Item(j).Id);
				continue;
			}
			for (int k = 0; k < 3; k++)
			{
				int num = 1 << k;
				if ((dataList.get_Item(j).ChatType & num) > 0)
				{
					m_quickMsgGroup.get_Item(num).Add(dataList.get_Item(j).Id);
				}
			}
		}
	}

	private int QuickMsgSort(int a, int b)
	{
		ChatQuickMsgConfig chatQuickMsgConfig = PbConfigManager.GetTables().TbChatQuickMsgConfig.Get(a);
		ChatQuickMsgConfig chatQuickMsgConfig2 = PbConfigManager.GetTables().TbChatQuickMsgConfig.Get(b);
		if (chatQuickMsgConfig.Order == chatQuickMsgConfig2.Order)
		{
			return chatQuickMsgConfig.Id - chatQuickMsgConfig2.Id;
		}
		return chatQuickMsgConfig2.Order - chatQuickMsgConfig.Order;
	}

	private void InitHistoryChatData()
	{
		if (ChatDataManager.OwnerId != 0)
		{
			ChatDataManager.GetRedDot(ref m_friendRedDot);
		}
	}

	private void SaveRedDotDataData()
	{
		ChatDataManager.UpdateRedDot(m_friendRedDot);
	}

	private void RefreshLastMsg(long timeStamp, short msgType, int cfgId, string userName, string content, CHAT_CHANNEL_TYPE chatType, uint iParam = 0u, int navId = 0)
	{
		if (!m_cacheNewMsg && timeStamp > LastMsg.timeStamp)
		{
			m_lastMsg = new SimpleChatMsg
			{
				timeStamp = timeStamp,
				msgType = msgType,
				cfgId = cfgId,
				content = content,
				navId = navId
			};
			m_lastMsgType = chatType;
			m_lastMsgUserId = 0u;
			m_lastMsgUserName = userName;
			m_lastRoomId = iParam;
			Signals.Get<RefreshLastChatMsg>().Dispatch();
		}
	}

	private void RefreshLastMsg(long timeStamp, short msgType, int cfgId, uint userId, string content, CHAT_CHANNEL_TYPE chatType, uint iParam = 0u, int navId = 0)
	{
		if (!m_cacheNewMsg && timeStamp > LastMsg.timeStamp)
		{
			m_lastMsg = new SimpleChatMsg
			{
				timeStamp = timeStamp,
				msgType = msgType,
				cfgId = cfgId,
				content = content,
				navId = navId
			};
			m_lastMsgType = chatType;
			m_lastMsgUserId = userId;
			m_lastMsgUserName = string.Empty;
			m_lastRoomId = iParam;
			Signals.Get<RefreshLastChatMsg>().Dispatch();
		}
	}

	private void CheckLastMsg(CHAT_CHANNEL_TYPE channelType, uint iParam)
	{
		if (m_lastMsgType == channelType && m_lastRoomId == iParam)
		{
			m_lastMsg = default;
			m_lastRoomId = 0u;
			Signals.Get<RefreshLastChatMsg>().Dispatch();
		}
	}

	private PrivateChatBox GetPrivateChatBox(uint uid, bool create = false)
	{
		if (m_friendChatLog.ContainsKey(uid))
		{
			return m_friendChatLog.get_Item(uid);
		}
		_ = ModelFacade4All.GetModel<ModelPlayer>().UserData;
		if (create || ChatDataManager.IsChatDataExist(uid))
		{
			PrivateChatBox privateChatBox = GenericPool<PrivateChatBox>.Get();
			privateChatBox.userId = uid;
			m_friendChatLog.Add(uid, privateChatBox);
			return privateChatBox;
		}
		return null;
	}

	private UserChatMsg GenUserChatMsg(RoomChatMsg roomMsg)
	{
		return new UserChatMsg
		{
			userData = roomMsg.UserBase,
			timeStamp = roomMsg.Time,
			msgType = (short)roomMsg.MsgDetail.MsgType,
			cfgId = roomMsg.MsgDetail.EmojiId,
			content = roomMsg.MsgDetail.Content,
			itemId = roomMsg.MsgDetail.ItemId,
			navigateId = roomMsg.MsgDetail.NavigateId
		};
	}

	private UserChatMsg GenUserChatMsg(ModelFriend modelFriend, uint uid, SimpleChatMsg simpleChatMsg)
	{
		if (!modelFriend.TryGetFriendInfo(uid, out var info))
		{
			return default;
		}
		return new UserChatMsg
		{
			userData = info.BaseSimpleShow,
			timeStamp = simpleChatMsg.timeStamp,
			msgType = simpleChatMsg.msgType,
			cfgId = simpleChatMsg.cfgId,
			content = simpleChatMsg.content
		};
	}

	private int SortRoomInfo(RoomInfo a, RoomInfo b)
	{
		return a.roomId.CompareTo(b.roomId);
	}

	private int SortChatMsg(UserChatMsg a, UserChatMsg b)
	{
		if (a.timeStamp <= b.timeStamp)
		{
			return -1;
		}
		return 1;
	}

	private void AddRedDot(uint uid, int num = 1)
	{
		if (m_friendRedDot.ContainsKey(uid))
		{
			m_friendRedDot.get_Item(uid) += num;
		}
		else
		{
			m_friendRedDot.set_Item(uid, num);
		}
	}

	private void InitWorldRoomInfo(RepeatedField<WorldRoomInfo> worldRoomInfos)
	{
		if (m_worldRoomData == null)
		{
			m_worldRoomData = CollectionPool<List<RoomInfo>, RoomInfo>.Get();
		}
		m_worldRoomData.Clear();
		LocalizationManager.Instance.TryGetLanguage(110032uL, out var value);
		foreach (WorldRoomInfo worldRoomInfo in worldRoomInfos)
		{
			int num = worldRoomInfo.RoomId % 100;
			m_worldRoomData.Add(new RoomInfo
			{
				roomId = worldRoomInfo.RoomId,
				roomName = string.Format(value, LongToStringCache.ToStringCached(num)),
				isHot = worldRoomInfo.IsHot
			});
		}
		m_worldRoomData.Sort(SortRoomInfo);
	}

	private void InitCurWorldRoom(int roomId)
	{
		bool flag = false;
		if (m_worldChatLog == null)
		{
			flag = true;
			m_worldChatLog = GenericPool<PublicChatBox>.Get();
			m_worldChatLog.chatRoomId = roomId;
		}
		else if (m_worldChatLog.chatRoomId != roomId)
		{
			if (m_worldChatLog.chatRoomId != 0)
			{
				m_worldChatLog.Clear();
			}
			flag = true;
			m_worldChatLog.chatRoomId = roomId;
		}
		if (flag)
		{
			Signals.Get<RefreshLastChatMsg>().Dispatch();
		}
	}

	private void InitCurWorldRoom(WorldRoomInfo roomInfo)
	{
		int roomId = roomInfo.RoomId;
		if (m_worldChatLog == null)
		{
			m_worldChatLog = GenericPool<PublicChatBox>.Get();
			m_worldChatLog.chatRoomId = roomId;
			Signals.Get<RefreshLastChatMsg>().Dispatch();
		}
		else if (m_worldChatLog.chatRoomId != roomId)
		{
			if (m_worldChatLog.chatRoomId != 0)
			{
				CheckLastMsg(CHAT_CHANNEL_TYPE.World, (uint)m_worldChatLog.chatRoomId);
				m_worldChatLog.Clear();
			}
			m_worldChatLog.chatRoomId = roomId;
			Signals.Get<RefreshLastChatMsg>().Dispatch();
		}
	}

	private void InitChatRoomBox(TeamRoomInfo roomInfo)
	{
		int roomId = roomInfo.RoomId;
		PublicChatBox publicChatBox = GetPublicChatBox(roomInfo.RoomType, isCreate: true);
		if (publicChatBox.chatRoomId != roomId)
		{
			ClearChatRoomBox(publicChatBox);
			publicChatBox.chatRoomId = roomId;
			if (roomId != 0 && !m_chatRoomIdMap.TryAdd(publicChatBox.chatRoomId, roomInfo.RoomType))
			{
				CSnapLogInstance.Error($"[Chat] InitChatRoom error, chatRoomId 重复：{publicChatBox.chatRoomId}");
			}
		}
	}

	private void ClearChatRoomBox(int roomType)
	{
		PublicChatBox publicChatBox = GetPublicChatBox(roomType);
		ClearChatRoomBox(publicChatBox);
	}

	private void ClearChatRoomBox(PublicChatBox teamChatBox)
	{
		if (teamChatBox != null && teamChatBox.chatRoomId != 0)
		{
			int channelType = m_chatRoomIdMap.get_Item(teamChatBox.chatRoomId);
			CheckLastMsg((CHAT_CHANNEL_TYPE)channelType, (uint)teamChatBox.chatRoomId);
			m_chatRoomIdMap.Remove(teamChatBox.chatRoomId);
			teamChatBox.Clear();
		}
	}

	public int FriendListSort(uint a, uint b)
	{
		m_friendRedDot.TryGetValue(a, out var value);
		m_friendRedDot.TryGetValue(b, out var value2);
		if (value != value2)
		{
			return value2 - value;
		}
		long lastLogTimeStamp = GetPrivateChatBox(a, create: true).GetLastLogTimeStamp();
		long lastLogTimeStamp2 = GetPrivateChatBox(b, create: true).GetLastLogTimeStamp();
		if (lastLogTimeStamp > lastLogTimeStamp2)
		{
			return -1;
		}
		if (lastLogTimeStamp < lastLogTimeStamp2)
		{
			return 1;
		}
		if (a <= b)
		{
			return 0;
		}
		return 1;
	}

	private void OnClearFriendData(uint uid)
	{
		PrivateChatBox privateChatBox = GetPrivateChatBox(uid);
		if (privateChatBox != null)
		{
			privateChatBox.chatLog.Clear();
			privateChatBox.chatLog_history.Clear();
			m_friendChatLog.Remove(uid);
		}
		CheckLastMsg(CHAT_CHANNEL_TYPE.Friend, uid);
		ChatDataManager.TryDeleteFriendMessages(uid);
	}

	private bool IsSimpleChatMsgEmpty(SimpleChatMsg msg)
	{
		if (msg.timeStamp == 0L)
		{
			return true;
		}
		return false;
	}

	public void TestRefreshLastBroadcastMsg(UserChatMsg chatMsg)
	{
		RefreshLastMsg(chatMsg.timeStamp, chatMsg.msgType, chatMsg.itemId, chatMsg.userData.UserName, chatMsg.content, CHAT_CHANNEL_TYPE.World, (uint)GetWordChatData().chatRoomId, chatMsg.navigateId);
	}
}
