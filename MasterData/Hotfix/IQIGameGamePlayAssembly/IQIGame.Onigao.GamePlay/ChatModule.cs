using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.Enum;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class ChatModule : Singleton<ChatModule>, CNetCentralChat, INetClientModule
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetChatFrame_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GameObject> _003C_003Et__builder;

		public ChatModule _003C_003E4__this;

		public string path;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ChatModule chatModule = _003C_003E4__this;
			GameObject result;
			try
			{
				UniTask<GameObject>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0090;
				}
				if (!chatModule._chatFrameCache.TryGetValue(path, out var value))
				{
					awaiter = chatModule._frameLoader.LoadABAssetAwait<GameObject>(path).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0090;
				}
				result = value;
				goto end_IL_000e;
				IL_0090:
				value = awaiter.GetResult();
				if (value != null)
				{
					chatModule._chatFrameCache.TryAdd(path, value);
				}
				result = value;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendWorldChatMessage_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ChatModule _003C_003E4__this;

		public string content;

		public ChatType chatType;

		private UniTask<CNetCentralChat.SendChatResultData>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ChatModule chatModule = _003C_003E4__this;
			bool result;
			try
			{
				UniTask<CNetCentralChat.SendChatResultData>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c4;
				}
				if (Singleton<GameServerModule>.Instance.ServerTimestampSec - chatModule._lastSendChatTime > APIUIChat.WORLD_CHAT_CD)
				{
					CChatPOD cChatPOD = PODPool<CChatPOD>.Get();
					cChatPOD.channel = ChatChannel.WORLD;
					cChatPOD.content = content;
					cChatPOD.type = chatType;
					awaiter = NetCore.CS_sendChat(cChatPOD).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_00c4;
				}
				NoticeModule.ShowNotice(APIUIChat.Notice_Chat_CD).Forget();
				result = false;
				goto end_IL_000e;
				IL_00c4:
				if (awaiter.GetResult().IsSuccess)
				{
					chatModule._lastSendChatTime = Singleton<GameServerModule>.Instance.ServerTimestampSec;
					result = true;
				}
				else
				{
					result = false;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private int _lastSendChatTime = -1;

	private Dictionary<string, GameObject> _chatFrameCache = new Dictionary<string, GameObject>();

	private ResLoader _frameLoader;

	private ChatModuleData _chatModuleData => GameDataCenter.PlayerData?.chat;

	public static CNetCentralChat NetCore => Singleton<ChatModule>.Instance;

	private ChatModule()
	{
	}

	public async UniTaskVoid InitModule(PlayerPOD playerPOD)
	{
		GameDataCenter.PlayerData.chat = new ChatModuleData();
		_chatModuleData.Init(playerPOD);
		if (playerPOD.messagesCount > 0)
		{
			CNetCentralChat.GetMessagesResultData getMessagesResultData = await NetCore.CS_getMessages();
			if (getMessagesResultData.IsSuccess)
			{
				foreach (SChatPOD message in getMessagesResultData.messages)
				{
					_chatModuleData.AddPrivateChatItem(message);
					_chatModuleData.UpdateNewestChatItem(message);
				}
			}
		}
		_frameLoader = ResLoader.Create();
	}

	public void ClearModule()
	{
		_chatModuleData.Clear();
		_frameLoader?.Put2Pool();
		_frameLoader = null;
		_chatFrameCache.Clear();
		_lastSendChatTime = 0;
	}

	public SChatPOD GetNewestChat()
	{
		return _chatModuleData.newestChatPOD;
	}

	public void ResetNewestChat()
	{
		Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.Chat, 0);
	}

	public bool IsUnlockChatEmojiGroup(int group)
	{
		return _chatModuleData.unlockChatEmojiGroup.Contains(group);
	}

	public void AddChatEmojiGroup(int group)
	{
		_chatModuleData.unlockChatEmojiGroup.Add(group);
	}

	public bool IsUnlockChatFrame(int frame)
	{
		if (TableCenter.chatFrame.Get(frame).IsLock)
		{
			return _chatModuleData.unlockChatFrames.Contains(frame);
		}
		return true;
	}

	public void AddChatFrame(int frame)
	{
		_chatModuleData.unlockChatFrames.Add(frame);
	}

	public IReadOnlyList<SChatPOD> GetChatDataList(long pid)
	{
		if (pid > 0)
		{
			if (_chatModuleData.privateChatItemDict.TryGetValue(pid, out var value))
			{
				return value;
			}
			return null;
		}
		return _chatModuleData.chatRoom.msg;
	}

	public IReadOnlyList<SChatPOD> GetPrivateChatItem(long targetId)
	{
		if (_chatModuleData.privateChatItemDict.TryGetValue(targetId, out var value))
		{
			return value;
		}
		return null;
	}

	public long GetHaveNewMessagePlayer()
	{
		foreach (PrivateChatPlayerData privatePlayerShow in _chatModuleData.privatePlayerShowList)
		{
			if (privatePlayerShow.haveNewMessage)
			{
				return privatePlayerShow.player.pid;
			}
		}
		return 0L;
	}

	public IReadOnlyList<PrivateChatPlayerData> GetPrivatePlayerList()
	{
		return _chatModuleData.privatePlayerShowList;
	}

	public PlayerSimplePOD GetPrivatePlayerInfo(long targetId)
	{
		foreach (PrivateChatPlayerData privatePlayerShow in _chatModuleData.privatePlayerShowList)
		{
			if (privatePlayerShow.player.pid == targetId)
			{
				return privatePlayerShow.player;
			}
		}
		return null;
	}

	public ChatRoomPOD GetChatRoom()
	{
		return _chatModuleData.chatRoom;
	}

	public void UpdateChatRoomInfo(ChatRoomPOD chatRoom)
	{
		_chatModuleData.UpdateChatRoom(chatRoom);
	}

	public void NewPrivateChat(PlayerSimplePOD targetPlayer)
	{
		if (!_chatModuleData.privateChatItemDict.ContainsKey(targetPlayer.pid))
		{
			_chatModuleData.privateChatItemDict.Add(targetPlayer.pid, new List<SChatPOD>());
			_chatModuleData._privateSaveChatDict.Add(targetPlayer.pid, new List<SChatPOD>());
		}
		if (_chatModuleData.privatePlayerShowList.Find((PrivateChatPlayerData x) => x.player.pid == targetPlayer.pid) == null)
		{
			_chatModuleData.AddPrivateShowPlayer(targetPlayer);
			MsgDispatcher.Broadcast(MsgEventType.ChatPrivateListRefresh);
		}
	}

	public void RemovePlayerPrivateChat(long pid)
	{
		_chatModuleData.RemovePrivateChat(pid);
	}

	public void RemovePrivateShowPlayer(long playerId)
	{
		_chatModuleData.RemovePrivateShowPlayer(playerId);
	}

	public void Save()
	{
		_chatModuleData.SavePrivateChatData();
	}

	public void ClearLocalChatHistory()
	{
		if (GameDataCenter.PlayerData != null)
		{
			_chatModuleData?.ClearAllSaveData();
		}
	}

	public IReadOnlyList<int> GetRecentEmojiList()
	{
		return _chatModuleData.usedChatEmojiList;
	}

	public void AddUsedChatEmoji(int emojiId)
	{
		_chatModuleData.AddUsedChatEmoji(emojiId);
	}

	[AsyncStateMachine(typeof(_003CGetChatFrame_003Ed__28))]
	public UniTask<GameObject> GetChatFrame(string path)
	{
		_003CGetChatFrame_003Ed__28 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<GameObject>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.path = path;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public bool CheckEmojiUnlock(int emojiId)
	{
		CfgChatEmoji cfgChatEmoji = TableCenter.chatEmoji.Get(emojiId);
		if (cfgChatEmoji != null && (!cfgChatEmoji.IsLock || IsUnlockChatEmojiGroup(cfgChatEmoji.Group)))
		{
			return true;
		}
		return false;
	}

	public List<CfgChatEmojiLabel> GetUnlockChatEmojiLabelList()
	{
		List<CfgChatEmojiLabel> list = new List<CfgChatEmojiLabel>();
		foreach (CfgChatEmojiLabel data in TableCenter.chatEmojiLabel.DataList)
		{
			if (!TableCenter.chatEmoji.emojiGroupMap.TryGetValue(data.Id, out var value))
			{
				continue;
			}
			foreach (int item in value)
			{
				if (CheckEmojiUnlock(item))
				{
					list.Add(data);
					break;
				}
			}
		}
		return list;
	}

	public void PrivateChatNewMsgState(long targetId, bool haveNewMsg, bool notify = true)
	{
		PrivateChatPlayerData privateChatPlayerData = _chatModuleData.privatePlayerShowList.Find((PrivateChatPlayerData x) => x.player.pid == targetId);
		if (privateChatPlayerData != null)
		{
			privateChatPlayerData.haveNewMessage = haveNewMsg;
		}
		if (notify)
		{
			MsgDispatcher.Broadcast(MsgEventType.ChatPrivateListRefresh);
		}
	}

	[AsyncStateMachine(typeof(_003CSendWorldChatMessage_003Ed__32))]
	public UniTask<bool> SendWorldChatMessage(ChatType chatType, string content)
	{
		_003CSendWorldChatMessage_003Ed__32 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.chatType = chatType;
		stateMachine.content = content;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	ISession CNetCentralChat.GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}

	private void ProcessPersonChat(SChatPOD chat)
	{
		if (!Singleton<FriendModule>.Instance.IsBlocked(chat.sender.pid))
		{
			if (chat.targetId > 0)
			{
				_chatModuleData.AddPrivateChatItem(chat);
				long arg = ((chat.sender.pid == GameDataCenter.PlayerData.pid) ? chat.targetId : chat.sender.pid);
				MsgDispatcher.Broadcast(MsgEventType.ChatPrivateMsgRefresh, arg);
			}
			else
			{
				_chatModuleData.AddRoomChatItem(chat);
				MsgDispatcher.Broadcast(MsgEventType.ChatRoomMsgRefresh);
			}
			if (_chatModuleData.UpdateNewestChatItem(chat))
			{
				MsgDispatcher.Broadcast(MsgEventType.ChatNewestMsgRefresh);
			}
		}
	}

	private void ProcessSystemChat(SChatPOD chat)
	{
		_chatModuleData.AddRoomChatItem(chat);
		MsgDispatcher.Broadcast(MsgEventType.ChatRoomMsgRefresh);
		if (_chatModuleData.UpdateNewestChatItem(chat))
		{
			MsgDispatcher.Broadcast(MsgEventType.ChatNewestMsgRefresh);
		}
	}

	void CNetCentralChat.SC_notifyChat(ISession session, SChatPOD chat)
	{
		if (GameDataCenter.PlayerData != null)
		{
			switch (chat.channel)
			{
			case ChatChannel.WORLD:
			case ChatChannel.PRIVATE:
			case ChatChannel.GUILD:
				ProcessPersonChat(chat);
				break;
			case ChatChannel.SYSTEM:
				ProcessSystemChat(chat);
				break;
			case ChatChannel.SYSTEM_LOOP:
				NoticeModule.ShowNoticeNoCall(2, chat.content);
				break;
			default:
				LogGame.LogWarning($"not support chat channel {chat.channel}");
				break;
			}
		}
	}

	void CNetCentralChat.SC_notifyChatRoom(ISession session, int roomNumber, int onlineCount)
	{
		if (GameDataCenter.PlayerData != null)
		{
			_chatModuleData?.UpdateRoomOnlineCount(onlineCount);
			MsgDispatcher.Broadcast(MsgEventType.ChatRoomCountRefresh);
		}
	}
}
