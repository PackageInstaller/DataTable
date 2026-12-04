using System;
using System.Collections;
using System.Collections.Generic;
using CSnap.Execution.Util;
using UnityEngine;

namespace CSnap.Execution;

internal class MainThreadExecutor : ComponentSingleton<MainThreadExecutor>
{
	public bool useFixedUpdate;

	private List<object> pendingQueue = new List<object>();

	private List<object> stopingQueue = new List<object>();

	private List<object> runningQueue = new List<object>();

	private List<object> stopingTempQueue = new List<object>();

	internal Action<float> m_OnUpdateDelegate;

	public event Action<float> OnUpdateDelegate
	{
		add
		{
			m_OnUpdateDelegate = (Action<float>)Delegate.Combine(m_OnUpdateDelegate, value);
		}
		remove
		{
			m_OnUpdateDelegate = (Action<float>)Delegate.Remove(m_OnUpdateDelegate, value);
		}
	}

	private void OnApplicationQuit()
	{
		StopAllCoroutines();
		Executors.Destroy();
		if (gameObject != null)
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	private void Update()
	{
		m_OnUpdateDelegate?.Invoke(Time.unscaledDeltaTime);
		if (!useFixedUpdate && (pendingQueue.Count > 0 || stopingQueue.Count > 0))
		{
			DoStopingQueue();
			DoPendingQueue();
		}
	}

	private void FixedUpdate()
	{
		if (useFixedUpdate && (pendingQueue.Count > 0 || stopingQueue.Count > 0))
		{
			DoStopingQueue();
			DoPendingQueue();
		}
	}

	protected void DoStopingQueue()
	{
		lock (stopingQueue)
		{
			if (stopingQueue.Count <= 0)
			{
				return;
			}
			stopingTempQueue.Clear();
			stopingTempQueue.AddRange(stopingQueue);
			stopingQueue.Clear();
		}
		for (int i = 0; i < stopingTempQueue.Count; i++)
		{
			try
			{
				object obj = stopingTempQueue.get_Item(i);
				if (obj is IEnumerator)
				{
					StopCoroutine((IEnumerator)obj);
				}
				else if (obj is Coroutine)
				{
					StopCoroutine((Coroutine)obj);
				}
			}
			catch (Exception)
			{
			}
		}
		stopingTempQueue.Clear();
	}

	protected void DoPendingQueue()
	{
		lock (pendingQueue)
		{
			if (pendingQueue.Count <= 0)
			{
				return;
			}
			runningQueue.Clear();
			runningQueue.AddRange(pendingQueue);
			pendingQueue.Clear();
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		for (int i = 0; i < runningQueue.Count; i++)
		{
			try
			{
				object obj = runningQueue.get_Item(i);
				if (obj is Action)
				{
					((Action)obj)();
				}
				else if (obj is IEnumerator)
				{
					StartCoroutine((IEnumerator)obj);
				}
			}
			catch (Exception)
			{
			}
		}
		runningQueue.Clear();
		_ = Time.realtimeSinceStartup;
	}

	public void Execute(Action action)
	{
		if (action == null)
		{
			return;
		}
		lock (pendingQueue)
		{
			pendingQueue.Add(action);
		}
	}

	public void Execute(IEnumerator routine)
	{
		if (routine == null)
		{
			return;
		}
		lock (pendingQueue)
		{
			pendingQueue.Add(routine);
		}
	}

	public void Stop(IEnumerator routine)
	{
		if (routine == null)
		{
			return;
		}
		lock (pendingQueue)
		{
			if (pendingQueue.Contains(routine))
			{
				pendingQueue.Remove(routine);
				return;
			}
		}
		lock (stopingQueue)
		{
			stopingQueue.Add(routine);
		}
	}

	public void Stop(Coroutine routine)
	{
		if (routine == null)
		{
			return;
		}
		lock (stopingQueue)
		{
			stopingQueue.Add(routine);
		}
	}
}
