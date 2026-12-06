using System;
using System.Collections.Generic;
using System.Text;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.GameModules.PlayerModule;

public class ChatManager : IDisposable
{
	public static readonly int Max_World_Chat_Count = 200;

	public static readonly int Max_Friend_Chat_Count = 50;

	private int _worldChannelNum;

	public ProtoData_Friend__brief LastChatPlayer;

	private Queue<ChatData> _worldChatHistoryList = new Queue<ChatData>(Max_World_Chat_Count);

	private Dictionary<string, List<ChatData>> _friendChatHistoryList = new Dictionary<string, List<ChatData>>();

	private bool isInitFriendHistory;

	public int WorldChannelNum => _worldChannelNum;

	public Queue<ChatData> WorldChatHistoryList => _worldChatHistoryList;

	public List<ProtoData_Friend__brief> ListRecentFriend { get; private set; } = new List<ProtoData_Friend__brief>();

	private ChatManager()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Chat__TimFromPublic>(callBakc_ActionEvent_TimFromPublic);
		Singleton<SignalManager>.Get().Subscribe<Signal_Chat__TimFromPrivate>(callBakc_ActionEvent_TimFromPrivate);
	}

	public void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Chat__TimFromPublic>(callBakc_ActionEvent_TimFromPublic);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Chat__TimFromPrivate>(callBakc_ActionEvent_TimFromPrivate);
	}

	public Dictionary<string, List<ChatData>> GetAllFriendChatHistoryList()
	{
		return _friendChatHistoryList;
	}

	public List<ChatData> GetFriendChatHistoryList(string _userCode)
	{
		if (_friendChatHistoryList.ContainsKey(_userCode))
		{
			return _friendChatHistoryList.get_Item(_userCode);
		}
		return null;
	}

	public void SendFriendChatMsg(string userCode, string msg)
	{
	}

	public void callBakc_ActionEvent_TimFromPrivate(string _userCode, string _msg, ulong _sendTime)
	{
		CheckFriendHistoryListLoad();
		ChatData chatData = ParseMsgStrToChatData(_msg, _userCode, _sendTime);
		AddFriendChatHistory(_userCode, chatData);
		SaveFriendChatDataList(_userCode, _msg, _sendTime.ToString(), _userCode);
		Singleton<SignalManager>.Get().Find<Signal_Flush_Chat_GetNewFriendChat>()?.Invoke(_userCode, chatData);
	}

	public void SendWorldChatMsg(string msg)
	{
	}

	public void callBakc_ActionEvent_TimFromPublic(string _userCode, string _msgContent, ulong _sendTime)
	{
		ChatData newChatData = ParseMsgStrToChatData(_msgContent, _userCode, _sendTime);
		AddWorldChatHistory(newChatData);
		Singleton<SignalManager>.Get().Find<Signal_Flush_Chat_GetNewWorldChat>()?.Invoke(newChatData);
	}

	public void AddWorldChatHistory(ChatData newChatData)
	{
		if (_worldChatHistoryList.Count >= Max_World_Chat_Count)
		{
			_worldChatHistoryList.Dequeue();
			_worldChatHistoryList.Enqueue(newChatData);
		}
		else
		{
			_worldChatHistoryList.Enqueue(newChatData);
		}
	}

	public void AddFriendChatHistory(string _userCode, ChatData chatData)
	{
		if (chatData != null)
		{
			if (!_friendChatHistoryList.ContainsKey(_userCode))
			{
				_friendChatHistoryList.Add(_userCode, new List<ChatData>());
			}
			_friendChatHistoryList.get_Item(_userCode).Add(chatData);
		}
	}

	public void CheckFriendHistoryListLoad()
	{
		if (!isInitFriendHistory)
		{
			isInitFriendHistory = true;
			InitFriendChatDataList();
		}
	}

	public void InitFriendChatDataList()
	{
		string code = Singleton<PlayerManager>.Get().Master.Code;
		_friendChatHistoryList.Clear();
		List<FriendChatHistory> list = Singleton<PlayerDataCacheManager>.Get().Load<FriendChatHistory>();
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			FriendChatHistory friendChatHistory = list.get_Item(i);
			string userCode = friendChatHistory.userCode;
			string myUserCode = friendChatHistory.myUserCode;
			ChatData chatData = ParseMsgStrToChatData(friendChatHistory.msgContent, userCode, ulong.Parse(friendChatHistory.sendTime));
			if (myUserCode == code)
			{
				chatData = ParseMsgStrToChatData(friendChatHistory.msgContent, myUserCode, ulong.Parse(friendChatHistory.sendTime));
			}
			AddFriendChatHistory(userCode, chatData);
		}
	}

	public void SaveFriendChatDataList(string _userCode, string msg, string sendTime, string myUserCode)
	{
		FriendChatHistory friendChatHistory = new FriendChatHistory();
		friendChatHistory.msgContent = msg;
		friendChatHistory.sendTime = sendTime;
		friendChatHistory.userCode = _userCode;
		friendChatHistory.myUserCode = myUserCode;
		Singleton<PlayerDataCacheManager>.Get().Append(friendChatHistory);
	}

	public ChatData GetMySendChatData(string msg)
	{
		return ParseMsgStrToChatData(msg, Singleton<PlayerManager>.Get().Master.Code, ulong.Parse(Misc.GetTimestamp().ToString()));
	}

	public void OpenChatMainPanel(ChatType type = ChatType.World, ProtoData_Friend__brief friendBrief = null)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_Chat });
		if (friendBrief != null)
		{
			LastChatPlayer = friendBrief;
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_Chat_SwitchPanel>()?.Invoke(type);
	}

	public void CloseChatMainPanel()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_ChatMainPanel });
	}

	public string UnParseMsgStrToChatData(string str)
	{
		MasterPlayer master = Singleton<PlayerManager>.Get().Master;
		return master.Portrait_headId + "|" + master.Portrait_boxId + "|" + master.Name + "|" + CutChatMsgString(str) + "|" + master.Level;
	}

	public ChatData ParseMsgStrToChatData(string str, string _userCode, ulong _sendTime)
	{
		string[] array = str.Split("|");
		ChatData chatData = new ChatData
		{
			userCode = _userCode,
			sendTime = _sendTime
		};
		if (array.Length >= 3)
		{
			chatData._headId = int.Parse(array[0]);
			chatData._boxId = int.Parse(array[1]);
			chatData.userName = array[2];
			chatData.msgContent = array[3];
			chatData.level = int.Parse(array[4]);
		}
		return chatData;
	}

	public string CutChatMsgString(string str)
	{
		if (Encoding.UTF8.GetByteCount(str) > 100)
		{
			string text = "";
			int num = 0;
			for (int i = 0; i < str.Length; i++)
			{
				char c = str.get_Chars(i);
				int byteCount = Encoding.Default.GetByteCount(c.ToString());
				num += ((byteCount != 3) ? 1 : 2);
				if (num > 100)
				{
					break;
				}
				text += c;
			}
			return text;
		}
		return str;
	}
}
