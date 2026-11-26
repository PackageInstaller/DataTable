using Cysharp.Threading.Tasks;
using Lens.Framework;

namespace Azur.Gameplay.UI;

public class AsyncEventArgs : IClass
{
	protected AutoResetUniTaskCompletionSource m_source;

	public EAsyncStaus status { get; protected set; }

	public UniTask Task
	{
		get
		{
			if (isDone)
			{
				return UniTask.CompletedTask;
			}
			if (m_source == null)
			{
				m_source = AutoResetUniTaskCompletionSource.Create();
			}
			return m_source.Task;
		}
	}

	public bool isDone
	{
		get
		{
			if (status != EAsyncStaus.Failure)
			{
				return status == EAsyncStaus.Success;
			}
			return true;
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	public event AsyncEventHandle completed;

	public void Complete()
	{
		Complete(EAsyncStaus.Success);
	}

	public void Complete(EAsyncStaus status)
	{
		if (!isDone)
		{
			this.status = status;
			completed?.Invoke(this);
			if (m_source != null)
			{
				m_source.TrySetResult();
				m_source = null;
			}
		}
	}

	public virtual void OnReset()
	{
		completed = null;
		status = EAsyncStaus.Default;
		m_source = null;
	}
}
public class AsyncEventArgs<T> : IClass
{
	protected AutoResetUniTaskCompletionSource<T> m_source;

	public EAsyncStaus status { get; protected set; }

	public UniTask<T> Task
	{
		get
		{
			if (isDone)
			{
				return default;
			}
			if (m_source == null)
			{
				m_source = AutoResetUniTaskCompletionSource<T>.Create();
			}
			return m_source.Task;
		}
	}

	public bool isDone
	{
		get
		{
			if (status != EAsyncStaus.Failure)
			{
				return status == EAsyncStaus.Success;
			}
			return true;
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	public event AsyncEventHandle<T> completed;

	public void Complete(T result)
	{
		Complete(result, EAsyncStaus.Success);
	}

	public void Complete(T result, EAsyncStaus status)
	{
		if (!isDone)
		{
			this.status = status;
			completed?.Invoke(this);
			if (m_source != null)
			{
				m_source.TrySetResult(result);
				m_source = null;
			}
		}
	}

	public virtual void OnReset()
	{
		completed = null;
		status = EAsyncStaus.Default;
		m_source = null;
	}
}
