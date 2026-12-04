using System;
using System.Collections.Concurrent;
using System.Threading;
using CSnap.Core;

namespace CSnap.Client;

public class UnityThread : XSingleton<UnityThread>
{
	private ConcurrentQueue<Action> _actionQueue = new ConcurrentQueue<Action>();

	private int _mainThreadId;

	public bool isMainThread => Thread.CurrentThread.ManagedThreadId == _mainThreadId;

	public new void Startup()
	{
		_mainThreadId = Thread.CurrentThread.ManagedThreadId;
	}

	public void Call(Action action)
	{
		if (action != null)
		{
			if (_mainThreadId == Thread.CurrentThread.ManagedThreadId)
			{
				action?.Invoke();
			}
			else
			{
				_actionQueue.Enqueue(action);
			}
		}
	}

	public void Update()
	{
		Action result;
		while (_actionQueue.TryDequeue(out result))
		{
			result();
		}
	}

	protected override void OnDispose()
	{
		_actionQueue.Clear();
	}
}
