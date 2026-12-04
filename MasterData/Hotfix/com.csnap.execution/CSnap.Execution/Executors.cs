using System;
using System.Collections;
using System.Threading;
using CSnap.Execution.Util;
using UnityEngine;

namespace CSnap.Execution;

public class Executors
{
	private static object syncLock;

	private static bool disposed;

	private static MainThreadExecutor executor;

	private static Thread mainThread;

	public static bool IsMainThread => Thread.CurrentThread == mainThread;

	public static void Destroy()
	{
		disposed = true;
	}

	static Executors()
	{
		syncLock = new object();
		disposed = false;
		Create();
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void OnRuntimeCreate()
	{
		Create();
	}

	private static void CheckDisposed()
	{
		if (disposed)
		{
			throw new ObjectDisposedException("Executors");
		}
	}

	private static MainThreadExecutor CreateMainThreadExecutor(bool dontDestroy, bool useFixedUpdate)
	{
		executor = ComponentSingleton<MainThreadExecutor>.Instance;
		executor.hideFlags = HideFlags.HideAndDontSave;
		executor.useFixedUpdate = useFixedUpdate;
		return executor;
	}

	public static void Create(bool dontDestroy = true, bool useFixedUpdate = true)
	{
		lock (syncLock)
		{
			try
			{
				if (!(executor != null))
				{
					Thread currentThread = Thread.CurrentThread;
					if (currentThread.ManagedThreadId > 1 || currentThread.IsThreadPoolThread)
					{
						throw new Exception("Initialize the class on the main thread, please!");
					}
					mainThread = currentThread;
					executor = CreateMainThreadExecutor(dontDestroy, useFixedUpdate);
				}
			}
			catch (Exception)
			{
			}
		}
	}

	public static void RunOnCoroutineNoReturn(IEnumerator routine)
	{
		if (!disposed && !(executor == null))
		{
			if (IsMainThread)
			{
				executor.StartCoroutine(routine);
			}
			else
			{
				executor.Execute(routine);
			}
		}
	}

	internal static void StopCoroutine(Coroutine routine)
	{
		if (!disposed && !(executor == null))
		{
			if (IsMainThread)
			{
				executor.StopCoroutine(routine);
			}
			else
			{
				executor.Stop(routine);
			}
		}
	}
}
