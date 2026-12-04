using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Game;

public class MsgAsyncAwaiter<T> : Singleton<MsgAsyncAwaiter<T>>, IMsgAsyncAwaiter where T : struct, IMessage
{
	private AutoResetUniTaskCompletionSource<T> taskCompletionSource;

	private int _cache_messageId;

	private MsgAsyncAwaiter()
	{
		MsgAsyncAwaiterAll.AddMsgAsyncAwaiter(this);
	}

	public UniTask<T> AddMsgAwait()
	{
		if (taskCompletionSource != null)
		{
			LogGame.LogError($"Call AddMsgAwait already exist, type = {GetType()}");
			return UniTask.FromResult<T>(default);
		}
		taskCompletionSource = AutoResetUniTaskCompletionSource<T>.Create();
		return taskCompletionSource.Task;
	}

	public void CompleteMsgAwait(ref T data)
	{
		if (taskCompletionSource == null)
		{
			LogGame.LogError($"Call CompleteMsgAwait no exist, type = {GetType()}");
			return;
		}
		AutoResetUniTaskCompletionSource<T> autoResetUniTaskCompletionSource = taskCompletionSource;
		taskCompletionSource = null;
		autoResetUniTaskCompletionSource.TrySetResult(data);
	}

	public bool CancelMsgAwait()
	{
		if (taskCompletionSource == null)
		{
			return false;
		}
		AutoResetUniTaskCompletionSource<T> autoResetUniTaskCompletionSource = taskCompletionSource;
		taskCompletionSource = null;
		autoResetUniTaskCompletionSource.TrySetResult(default);
		return true;
	}

	public int GetMessageId()
	{
		if (_cache_messageId == 0)
		{
			_cache_messageId = default(T).GetMessageId();
		}
		return _cache_messageId;
	}
}
