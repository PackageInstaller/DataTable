using System;
using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Execution.Util;
using UnityEngine;

namespace CSnap.Execution;

public class PriorityTaskExecutor : ITaskExecutor, IDisposable
{
	private struct DeferredCallbackRegisterRequest
	{
		internal ITaskOperation operation;

		internal bool incrementRefCount;
	}

	private class ComparerImpl<T> : IComparer<T> where T : ITaskOperation
	{
		public int Compare(T x, T y)
		{
			if (y.Priority == x.Priority)
			{
				return x.StartTime.CompareTo(y.StartTime);
			}
			return y.Priority.CompareTo(x.Priority);
		}
	}

	private const int DEFAULT_MAX_TASK_COUNT = 6;

	private static readonly ComparerImpl<ITaskOperation> comparer = new ComparerImpl<ITaskOperation>();

	private bool running;

	private int maxTaskCount;

	private bool m_InsideUpdateMethod;

	private bool isDisposed;

	private List<ITaskOperation> pendingQueue;

	private List<ITaskOperation> runningQueue;

	private Action<TaskOperationHandle> m_OnHandleCompleteAction;

	private Action<TaskOperationHandle> m_OnHandleDestroyedAction;

	private bool m_InsideExecuteDeferredCallbacksMethod;

	private List<ITaskOperation> m_DeferredCompleteCallbacks = new List<ITaskOperation>();

	private List<DeferredCallbackRegisterRequest> m_DeferredCallbacksToRegister;

	private WaitForSecondsRealtime waitForSeconds;

	private bool m_RegisteredForCallbacks;

	public PriorityTaskExecutor()
		: this(SystemInfo.processorCount * 2)
	{
	}

	public PriorityTaskExecutor(int maxTaskCount)
	{
		this.maxTaskCount = Mathf.Max((maxTaskCount > 0) ? maxTaskCount : (SystemInfo.processorCount * 2), 6);
		pendingQueue = new List<ITaskOperation>();
		runningQueue = new List<ITaskOperation>();
		RegisterForCallbacks();
	}

	protected virtual void Execute(ITaskOperation task)
	{
		pendingQueue.Add(task);
		if (!running)
		{
			Executors.RunOnCoroutineNoReturn(DoTask());
		}
	}

	protected virtual void NextFrameExecute(ITaskOperation task)
	{
		Executors.RunOnCoroutineNoReturn(StartNextFrameExecute(task));
	}

	protected IEnumerator StartNextFrameExecute(ITaskOperation task)
	{
		yield return null;
		pendingQueue.Add(task);
		if (!running)
		{
			Executors.RunOnCoroutineNoReturn(DoTask());
		}
	}

	public void Release(TaskOperationHandle handle)
	{
		handle.Release();
	}

	public void ReleaseSpawnTaskOperation(TaskOperationHandle handle)
	{
		if (handle.m_InternalOp != null)
		{
			SpawnTaskOperation obj = handle.m_InternalOp as SpawnTaskOperation;
			handle.Release();
			if (obj != null)
			{
				CommonObjectPool.Instance().RecycleToPool(ref obj);
			}
		}
	}

	public TaskOperationHandle<TObject> StartOperation<TObject>(TaskOperationBase<TObject> operation)
	{
		operation.Start(this);
		Execute(operation);
		return operation.Handle;
	}

	public TaskOperationHandle<uint> StartSpawnTaskOperation(int Priority)
	{
		SpawnTaskOperation oneObject = CommonObjectPool.Instance().GetOneObject<SpawnTaskOperation>();
		oneObject.Priority = Priority;
		oneObject.Start(this);
		Execute(oneObject);
		return oneObject.Handle;
	}

	public TaskOperationHandle StartOperation(ITaskOperation operation)
	{
		operation.Start(this);
		return operation.Handle;
	}

	public TaskOperationHandle<uint> StartNextFrameSpawnTaskOperation(int Priority)
	{
		SpawnTaskOperation oneObject = CommonObjectPool.Instance().GetOneObject<SpawnTaskOperation>();
		oneObject.Priority = Priority;
		oneObject.Start(this);
		NextFrameExecute(oneObject);
		return oneObject.Handle;
	}

	private void OnHandleCompleted(TaskOperationHandle handle)
	{
		if (handle.Status == TaskOperationStatus.Succeeded)
		{
			handle.Destroyed += m_OnHandleDestroyedAction;
		}
	}

	private TaskOperationHandle<TObject> TrackHandle<TObject>(TaskOperationHandle<TObject> handle)
	{
		handle.CompletedTypeless += m_OnHandleCompleteAction;
		return handle;
	}

	private TaskOperationHandle TrackHandle(TaskOperationHandle handle)
	{
		handle.Completed += m_OnHandleCompleteAction;
		return handle;
	}

	protected WaitForSecondsRealtime WaitForSeconds()
	{
		if (waitForSeconds == null)
		{
			waitForSeconds = new WaitForSecondsRealtime(0.1f);
		}
		return waitForSeconds;
	}

	protected virtual IEnumerator DoTask()
	{
		running = true;
		pendingQueue.Sort(comparer);
		while (!isDisposed && pendingQueue.Count > 0)
		{
			ITaskOperation taskOperation = pendingQueue.get_Item(0);
			pendingQueue.RemoveAt(0);
			Executors.RunOnCoroutineNoReturn(taskOperation.Start(this));
			runningQueue.Add(taskOperation);
			while (!isDisposed && (runningQueue.Count >= maxTaskCount || (pendingQueue.Count <= 0 && runningQueue.Count > 0)))
			{
				yield return WaitForSeconds();
				if (isDisposed)
				{
					break;
				}
				for (int num = runningQueue.Count - 1; num >= 0; num--)
				{
					ITaskOperation taskOperation2 = runningQueue.get_Item(num);
					if (!taskOperation2.IsRunning || taskOperation2.IsDone)
					{
						runningQueue.RemoveAt(num);
					}
				}
				if (pendingQueue.Count > 0 && runningQueue.Count < maxTaskCount)
				{
					pendingQueue.Sort(comparer);
				}
			}
			if (isDisposed)
			{
				break;
			}
		}
		running = false;
	}

	internal void Update(float unscaledDeltaTime)
	{
		if (m_InsideUpdateMethod)
		{
			throw new Exception("Reentering the Update method is not allowed.  This can happen when calling WaitForCompletion on an operation while inside of a callback.");
		}
		m_InsideUpdateMethod = true;
		if (m_DeferredCallbacksToRegister != null)
		{
			foreach (DeferredCallbackRegisterRequest item in m_DeferredCallbacksToRegister)
			{
				RegisterForDeferredCallback(item.operation, item.incrementRefCount);
			}
			m_DeferredCallbacksToRegister = null;
		}
		ExecuteDeferredCallbacks();
		m_InsideUpdateMethod = false;
	}

	private void ExecuteDeferredCallbacks()
	{
		m_InsideExecuteDeferredCallbacksMethod = true;
		for (int i = 0; i < m_DeferredCompleteCallbacks.Count; i++)
		{
			m_DeferredCompleteCallbacks.get_Item(i).InvokeCompletionEvent();
			m_DeferredCompleteCallbacks.get_Item(i).DecrementReferenceCount();
		}
		m_DeferredCompleteCallbacks.Clear();
		m_InsideExecuteDeferredCallbacksMethod = false;
	}

	public void RegisterForDeferredCallback(ITaskOperation op, bool incrementRefCount = true)
	{
		if (m_InsideExecuteDeferredCallbacksMethod)
		{
			if (m_DeferredCallbacksToRegister == null)
			{
				m_DeferredCallbacksToRegister = new List<DeferredCallbackRegisterRequest>();
			}
			m_DeferredCallbacksToRegister.Add(new DeferredCallbackRegisterRequest
			{
				operation = op,
				incrementRefCount = incrementRefCount
			});
		}
		else
		{
			if (incrementRefCount)
			{
				op.IncrementReferenceCount();
			}
			m_DeferredCompleteCallbacks.Add(op);
			RegisterForCallbacks();
		}
	}

	internal void RegisterForCallbacks()
	{
		if (!m_RegisteredForCallbacks)
		{
			m_RegisteredForCallbacks = true;
			ComponentSingleton<MainThreadExecutor>.Instance.OnUpdateDelegate += Update;
		}
	}

	public void Dispose()
	{
		isDisposed = true;
		if (ComponentSingleton<MainThreadExecutor>.Exists && m_RegisteredForCallbacks)
		{
			ComponentSingleton<MainThreadExecutor>.Instance.OnUpdateDelegate -= Update;
			m_RegisteredForCallbacks = false;
		}
		if (m_DeferredCallbacksToRegister != null)
		{
			m_DeferredCallbacksToRegister.Clear();
		}
		m_DeferredCompleteCallbacks.Clear();
		if (pendingQueue != null)
		{
			pendingQueue.Clear();
		}
		if (runningQueue != null)
		{
			runningQueue.Clear();
		}
	}
}
