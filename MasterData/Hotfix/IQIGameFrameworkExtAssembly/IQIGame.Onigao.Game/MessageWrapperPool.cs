using System.Threading;

namespace IQIGame.Onigao.Game;

public static class MessageWrapperPool<T> where T : struct, IReceiveMessage
{
	private static volatile MessageWrapper<T> _messageWrapper;

	public static MessageWrapper<T> Get()
	{
		MessageWrapper<T> messageWrapper = Interlocked.Exchange(ref _messageWrapper, null);
		if (messageWrapper != null)
		{
			return messageWrapper;
		}
		return new MessageWrapper<T>();
	}

	public static void Put(MessageWrapper<T> messageWrapper)
	{
		messageWrapper.Clear();
		_messageWrapper = messageWrapper;
	}
}
