using System.Collections.Generic;

namespace IQIGame.Onigao.Game;

public static class MsgAsyncAwaiterAll
{
	private static readonly List<IMsgAsyncAwaiter> msgAsyncAwaiters = new List<IMsgAsyncAwaiter>();

	public static void AddMsgAsyncAwaiter(IMsgAsyncAwaiter msgAsyncAwaiter)
	{
		msgAsyncAwaiters.Add(msgAsyncAwaiter);
	}

	public static void ClearMsgAwait(int startId, int endId)
	{
		foreach (IMsgAsyncAwaiter msgAsyncAwaiter in msgAsyncAwaiters)
		{
			int messageId = msgAsyncAwaiter.GetMessageId();
			if (messageId >= startId && messageId <= endId)
			{
				msgAsyncAwaiter.CancelMsgAwait();
			}
		}
	}

	public static void ClearAllMsgAwait()
	{
		foreach (IMsgAsyncAwaiter msgAsyncAwaiter in msgAsyncAwaiters)
		{
			msgAsyncAwaiter.CancelMsgAwait();
		}
	}
}
