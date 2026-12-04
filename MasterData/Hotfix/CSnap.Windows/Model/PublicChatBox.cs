using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;

namespace Model;

public class PublicChatBox : IRecycle
{
	private const int MaxMsgLimit1 = 2000;

	private const int MaxMsgLimit2 = 2500;

	public int chatRoomId;

	public uint param;

	public List<UserChatMsg> chatLog = new List<UserChatMsg>();

	private UserChatMsg? _newestBroadcastMsg;

	public float broadcastTimeDisplayed;

	private long lastTimeStamp;

	public void OnGet()
	{
	}

	public void OnRelease()
	{
		Clear();
	}

	public void OnDestroy()
	{
		Clear();
	}

	public void Clear()
	{
		chatRoomId = 0;
		param = 0u;
		chatLog.Clear();
		_newestBroadcastMsg = null;
		broadcastTimeDisplayed = 0f;
		lastTimeStamp = 0L;
	}

	public void AddLog(UserChatMsg chatMsg)
	{
		chatLog.Add(chatMsg);
		if (chatLog.Count > 2500)
		{
			int count = chatLog.Count - 2000;
			chatLog.RemoveRange(0, count);
		}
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

	public bool TryGetFirstBroadcastMsg(out UserChatMsg msg)
	{
		if (_newestBroadcastMsg.HasValue)
		{
			msg = _newestBroadcastMsg.Value;
			return true;
		}
		msg = default;
		return false;
	}

	public void WasteFirstBroadcastMsg()
	{
		_newestBroadcastMsg = null;
		broadcastTimeDisplayed = 0f;
	}

	public void EnqueueBroadcastMsg(UserChatMsg msg)
	{
		_newestBroadcastMsg = msg;
	}

	public void ClearMsgLog()
	{
		chatLog.Clear();
		_newestBroadcastMsg = null;
		broadcastTimeDisplayed = 0f;
	}
}
