using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using NetProtocol.Enum;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class ChatModuleData
{
	public ChatRoomPOD chatRoom;

	public Dictionary<long, List<SChatPOD>> privateChatItemDict;

	public Dictionary<long, List<SChatPOD>> _privateSaveChatDict;

	public List<PrivateChatPlayerData> privatePlayerShowList = new List<PrivateChatPlayerData>(APIUIChat.MAX_PRIVATE_CHAT_COUNT);

	public List<int> unlockChatEmojiGroup = new List<int>();

	public List<int> unlockChatFrames = new List<int>();

	public List<int> usedChatEmojiList;

	public SChatPOD newestChatPOD;

	private PlayerPreferenceString playerShowListData = new PlayerPreferenceString(string.Format("{0}_{1}_{2}", "Game_PrivateChatPlayerList", GameDataCenter.PlayerData.pid, GameDataCenter.PlayerData.roleCid), string.Empty);

	private PlayerPreferenceString privateChatData = new PlayerPreferenceString(string.Format("{0}_{1}_{2}", "Game_PrivateChat", GameDataCenter.PlayerData.pid, GameDataCenter.PlayerData.roleCid), string.Empty);

	private PlayerPreferenceString chatEmojiHistoryData = new PlayerPreferenceString(string.Format("{0}_{1}_{2}", "Game_ChatEmojiHistoryV2", GameDataCenter.PlayerData.pid, GameDataCenter.PlayerData.roleCid), string.Empty);

	public void Init(PlayerPOD playerPOD)
	{
		InitChatData();
		chatRoom = playerPOD.chatRoom;
		DealBlockRoomMsg();
		UpdateUnlockChatEmojiGroup(playerPOD.unlockChatEmojiGroup);
		UpdateUnlockChatFrames(playerPOD.unlockChatFrames);
	}

	public void Clear()
	{
		SavePrivateChatData();
		newestChatPOD = null;
		UpdateChatRoom(null);
		foreach (PrivateChatPlayerData privatePlayerShow in privatePlayerShowList)
		{
			ClassPool<PrivateChatPlayerData>.Put(privatePlayerShow);
		}
		privatePlayerShowList.Clear();
		foreach (List<SChatPOD> value in privateChatItemDict.Values)
		{
			foreach (SChatPOD item in value)
			{
				PODPool<SChatPOD>.Put(item);
			}
		}
		privateChatItemDict.Clear();
		_privateSaveChatDict.Clear();
		unlockChatEmojiGroup.Clear();
		unlockChatFrames.Clear();
	}

	private void DealBlockRoomMsg()
	{
		if (chatRoom == null)
		{
			return;
		}
		for (int num = chatRoom.msg.Count - 1; num >= 0; num--)
		{
			SChatPOD sChatPOD = chatRoom.msg.get_Item(num);
			if (sChatPOD?.sender != null && Singleton<FriendModule>.Instance.IsBlocked(sChatPOD.sender.pid))
			{
				chatRoom.msg.RemoveAt(num);
				PODPool<PlayerSimplePOD>.Put(sChatPOD.sender);
				PODPool<SChatPOD>.Put(sChatPOD);
			}
		}
	}

	public void UpdateChatRoom(ChatRoomPOD room)
	{
		PODPool<ChatRoomPOD>.Put(chatRoom);
		chatRoom = room;
		DealBlockRoomMsg();
	}

	public void AddRoomChatItem(SChatPOD chatPod)
	{
		chatRoom.msg.Add(chatPod);
	}

	public void UpdateRoomOnlineCount(int count)
	{
		chatRoom.onlineCount = count;
	}

	private void UpdateUnlockChatEmojiGroup(List<int> group)
	{
		unlockChatEmojiGroup.Clear();
		unlockChatEmojiGroup.AddRange(group);
	}

	private void UpdateUnlockChatFrames(List<int> frames)
	{
		unlockChatFrames.Clear();
		unlockChatFrames.AddRange(frames);
	}

	public void AddUsedChatEmoji(int emojiId)
	{
		int num = usedChatEmojiList.IndexOf(emojiId);
		if (num >= 0)
		{
			usedChatEmojiList.set_Item(num, usedChatEmojiList.get_Item(0));
			usedChatEmojiList.set_Item(0, emojiId);
			SaveChatEmojiHistory();
			return;
		}
		if (usedChatEmojiList.Count >= APIUIChat.MAX_EMOJI_COUNT)
		{
			usedChatEmojiList.RemoveAt(usedChatEmojiList.Count - 1);
		}
		usedChatEmojiList.Insert(0, emojiId);
		SaveChatEmojiHistory();
	}

	private void InitChatData()
	{
		if (!string.IsNullOrEmpty(playerShowListData.Value))
		{
			privatePlayerShowList = JsonHelper.DeserializeJson<List<PrivateChatPlayerData>>(playerShowListData.Value);
		}
		else
		{
			privatePlayerShowList = new List<PrivateChatPlayerData>();
		}
		if (!string.IsNullOrEmpty(privateChatData.Value))
		{
			privateChatItemDict = JsonHelper.DeserializeJson<Dictionary<long, List<SChatPOD>>>(privateChatData.Value);
			_privateSaveChatDict = JsonHelper.DeserializeJson<Dictionary<long, List<SChatPOD>>>(privateChatData.Value);
		}
		else
		{
			privateChatItemDict = new Dictionary<long, List<SChatPOD>>();
			_privateSaveChatDict = new Dictionary<long, List<SChatPOD>>();
		}
		if (!string.IsNullOrEmpty(chatEmojiHistoryData.Value))
		{
			usedChatEmojiList = JsonHelper.DeserializeJson<List<int>>(chatEmojiHistoryData.Value);
		}
		else
		{
			usedChatEmojiList = new List<int>(APIUIChat.MAX_EMOJI_COUNT);
		}
	}

	public void SavePrivateChatData()
	{
		privateChatData.Value = JsonHelper.SerializeObject(_privateSaveChatDict);
		playerShowListData.Value = JsonHelper.SerializeObject(privatePlayerShowList);
	}

	public void SaveChatEmojiHistory()
	{
		chatEmojiHistoryData.Value = JsonHelper.SerializeObject(usedChatEmojiList);
	}

	private PrivateChatPlayerData GetOldestPrivateShowPlayer()
	{
		int num = int.MaxValue;
		PrivateChatPlayerData result = privatePlayerShowList.get_Item(0);
		foreach (PrivateChatPlayerData privatePlayerShow in privatePlayerShowList)
		{
			if (privateChatItemDict.TryGetValue(privatePlayerShow.player.pid, out var value) && value.Count > 0)
			{
				List<SChatPOD> list = value;
				int index = list.Count - 1;
				if (list.get_Item(index).time < num)
				{
					List<SChatPOD> list2 = value;
					index = list2.Count - 1;
					num = list2.get_Item(index).time;
					result = privatePlayerShow;
				}
			}
		}
		return result;
	}

	public void AddPrivateShowPlayer(PlayerSimplePOD player)
	{
		if (privatePlayerShowList.Count >= APIUIChat.MAX_PRIVATE_CHAT_COUNT)
		{
			PrivateChatPlayerData oldestPrivateShowPlayer = GetOldestPrivateShowPlayer();
			privatePlayerShowList.Remove(oldestPrivateShowPlayer);
			ClassPool<PrivateChatPlayerData>.Put(oldestPrivateShowPlayer);
		}
		privatePlayerShowList.Insert(0, PrivateChatPlayerData.Create(player));
	}

	public void AddPrivateChatItem(SChatPOD chatPod)
	{
		bool flag = chatPod.sender.pid == GameDataCenter.PlayerData.pid;
		long targetId = (flag ? chatPod.targetId : chatPod.sender.pid);
		if (!Singleton<FriendModule>.Instance.IsFriend(targetId))
		{
			return;
		}
		if (!privateChatItemDict.TryGetValue(targetId, out var value))
		{
			value = new List<SChatPOD>();
			privateChatItemDict.Add(targetId, value);
			_privateSaveChatDict.Add(targetId, new List<SChatPOD>());
		}
		value.Add(chatPod);
		if (privatePlayerShowList.Find((PrivateChatPlayerData x) => x.player.pid == targetId) == null)
		{
			PlayerSimplePOD player = (flag ? Singleton<FriendModule>.Instance.GetFriendSimplePOD(targetId) : chatPod.sender.Clone());
			AddPrivateShowPlayer(player);
		}
		if (!flag)
		{
			Singleton<ChatModule>.Instance.PrivateChatNewMsgState(targetId, haveNewMsg: true);
		}
		else
		{
			MsgDispatcher.Broadcast(MsgEventType.ChatPrivateListRefresh);
		}
		if (_privateSaveChatDict.TryGetValue(targetId, out var value2))
		{
			if (value2.Count >= APIUIChat.MAX_PRIVATE_CHAT_SAVE_COUNT)
			{
				value2.RemoveAt(0);
			}
			value2.Add(chatPod);
		}
	}

	public void RemovePrivateShowPlayer(long playerId)
	{
		for (int i = 0; i < privatePlayerShowList.Count; i++)
		{
			if (privatePlayerShowList.get_Item(i).player.pid == playerId)
			{
				PrivateChatPlayerData data = privatePlayerShowList.get_Item(i);
				privatePlayerShowList.RemoveAt(i);
				ClassPool<PrivateChatPlayerData>.Put(data);
				MsgDispatcher.Broadcast(MsgEventType.ChatPrivateListRefresh);
				break;
			}
		}
	}

	public void RemovePrivateChat(long playerId, bool notify = true)
	{
		if (!privateChatItemDict.TryGetValue(playerId, out var value))
		{
			return;
		}
		bool flag = false;
		foreach (SChatPOD item in value)
		{
			if (newestChatPOD == item)
			{
				newestChatPOD = null;
				flag = true;
			}
			PODPool<PlayerSimplePOD>.Put(item.sender);
			PODPool<SChatPOD>.Put(item);
		}
		privateChatItemDict.Remove(playerId);
		_privateSaveChatDict.Remove(playerId);
		for (int i = 0; i < privatePlayerShowList.Count; i++)
		{
			if (privatePlayerShowList.get_Item(i).player.pid == playerId)
			{
				ClassPool<PrivateChatPlayerData>.Put(privatePlayerShowList.get_Item(i));
				privatePlayerShowList.RemoveAt(i);
				break;
			}
		}
		if (newestChatPOD == null)
		{
			bool flag2 = privatePlayerShowList.Exists((PrivateChatPlayerData player) => player.haveNewMessage);
			Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.Chat, flag2 ? 1 : 0);
		}
		if (notify)
		{
			if (flag)
			{
				MsgDispatcher.Broadcast(MsgEventType.ChatNewestMsgRefresh);
			}
			MsgDispatcher.Broadcast(MsgEventType.ChatPrivateListRefresh);
		}
		SavePrivateChatData();
	}

	public bool UpdateNewestChatItem(SChatPOD chatPod)
	{
		if (chatPod.channel == ChatChannel.PRIVATE && chatPod.sender.pid == GameDataCenter.PlayerData.pid)
		{
			return false;
		}
		if (newestChatPOD == null || chatPod.time >= newestChatPOD.time)
		{
			newestChatPOD = chatPod;
			Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.Chat, 1);
			return true;
		}
		return false;
	}

	public void ClearAllSaveData()
	{
		PlayerPrefs.DeleteKey(privateChatData.key);
		PlayerPrefs.DeleteKey(playerShowListData.key);
		PlayerPrefs.DeleteKey(chatEmojiHistoryData.key);
	}
}
