using System.Collections.Generic;
using System.Linq;
using CSnap.Client;
using CSnap.Core;
using CSnap.Math;

namespace Model;

public class PrivateChatBox : IRecycle
{
	public uint userId;

	public List<SimpleChatMsg> chatLog_history = new List<SimpleChatMsg>();

	public List<SimpleChatMsg> chatLog = new List<SimpleChatMsg>();

	public SimpleChatMsg sendChatMsg;

	private long lastTimeStamp;

	public void OnGet()
	{
	}

	public void OnRelease()
	{
		userId = 0u;
		chatLog_history.Clear();
		chatLog.Clear();
		lastTimeStamp = 0L;
	}

	public void OnDestroy()
	{
		OnRelease();
	}

	public List<SimpleChatMsg> GetTotalLog()
	{
		if (chatLog_history.Count == 0)
		{
			List<SimpleChatMsg> collection = ChatDataManager.ReadChatDataByPlayer(userId);
			chatLog_history.AddRange(collection);
			chatLog.Clear();
		}
		else
		{
			chatLog_history.AddRange(chatLog);
			chatLog.Clear();
		}
		ModelFacade4All.GetModel<ModelChat>().ClearFriendRedDot(userId);
		return chatLog_history;
	}

	public void GetLog(int num, ref List<SimpleChatMsg> result)
	{
		if (num > chatLog.Count)
		{
			if (chatLog_history.Count == 0)
			{
				List<SimpleChatMsg> collection = ChatDataManager.ReadChatDataByPlayer(userId);
				chatLog_history.AddRange(collection);
				chatLog.Clear();
			}
			else
			{
				chatLog_history.AddRange(chatLog);
				chatLog.Clear();
			}
			num = math.min(chatLog_history.Count, num);
			int index = chatLog_history.Count - num;
			result.AddRange(chatLog_history.GetRange(index, num));
		}
		else
		{
			result.AddRange(chatLog);
		}
	}

	public long GetLastLogTimeStamp()
	{
		if (chatLog.Count > 0)
		{
			return chatLog.Last().timeStamp;
		}
		GetTotalLog();
		if (chatLog_history.Count > 0)
		{
			return chatLog_history.Last().timeStamp;
		}
		return 0L;
	}

	public void RefreshLastTimeStamp()
	{
		lastTimeStamp = Util.GetLocalTimestampMs();
	}

	public long RemainCommitCD(int chatInterval)
	{
		long localTimestampMs = Util.GetLocalTimestampMs();
		return lastTimeStamp + chatInterval - localTimestampMs;
	}
}
