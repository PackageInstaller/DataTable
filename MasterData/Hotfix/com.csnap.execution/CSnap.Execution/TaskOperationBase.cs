using System;
using System.Collections;
using Entitas;

namespace CSnap.Execution;

public abstract class TaskOperationBase<TObject> : ITaskOperation, IResetable
{
	private TaskOperationStatus m_Status;

	private int m_Version;

	private bool m_InDeferredCallbackQueue;

	private Action<ITaskOperation> m_OnDestroyAction;

	private DelegateList<TaskOperationHandle> m_DestroyedAction;

	private DelegateList<TaskOperationHandle<TObject>> m_CompletedActionT;

	private int m_referenceCount = 1;

	private ITaskExecutor m_taskExecutor;

	public TObject Result { get; set; }

	internal int ReferenceCount => m_referenceCount;

	public int Priority { get; set; }

	public Type ResultType => typeof(TObject);

	public bool IsRunning { get; protected set; }

	public long StartTime { get; protected set; }

	internal TaskOperationStatus Status => m_Status;

	internal int Version => m_Version;

	internal bool IsDone
	{
		get
		{
			if (Status != TaskOperationStatus.Failed)
			{
				return Status == TaskOperationStatus.Succeeded;
			}
			return true;
		}
	}

	public TaskOperationHandle<TObject> Handle => new TaskOperationHandle<TObject>(this);

	internal Action<ITaskOperation> OnDestroy
	{
		set
		{
			m_OnDestroyAction = value;
		}
	}

	int ITaskOperation.Version => Version;

	int ITaskOperation.ReferenceCount => ReferenceCount;

	TaskOperationStatus ITaskOperation.Status => Status;

	bool ITaskOperation.IsDone => IsDone;

	Action<ITaskOperation> ITaskOperation.OnDestroy
	{
		set
		{
			OnDestroy = value;
		}
	}

	TaskOperationHandle ITaskOperation.Handle => Handle;

	internal event Action<TaskOperationHandle<TObject>> Completed
	{
		add
		{
			if (m_CompletedActionT == null)
			{
				m_CompletedActionT = DelegateList<TaskOperationHandle<TObject>>.CreateWithGlobalCache();
			}
			m_CompletedActionT.Add(value);
			RegisterForDeferredCallbackEvent();
		}
		remove
		{
			m_CompletedActionT?.Remove(value);
		}
	}

	internal event Action<TaskOperationHandle> Destroyed
	{
		add
		{
			if (m_DestroyedAction == null)
			{
				m_DestroyedAction = DelegateList<TaskOperationHandle>.CreateWithGlobalCache();
			}
			m_DestroyedAction.Add(value);
		}
		remove
		{
			m_DestroyedAction?.Remove(value);
		}
	}

	internal event Action<TaskOperationHandle> CompletedTypeless
	{
		add
		{
			Completed += (TaskOperationHandle<TObject> s) =>
			{
				value(s);
			};
		}
		remove
		{
			Completed -= (TaskOperationHandle<TObject> s) =>
			{
				value(s);
			};
		}
	}

	event Action<TaskOperationHandle> ITaskOperation.CompletedTypeless
	{
		add
		{
			CompletedTypeless += value;
		}
		remove
		{
			CompletedTypeless -= value;
		}
	}

	event Action<TaskOperationHandle> ITaskOperation.Destroyed
	{
		add
		{
			Destroyed += value;
		}
		remove
		{
			Destroyed -= value;
		}
	}

	protected abstract void Execute();

	protected virtual void Destroy()
	{
	}

	public void DecrementReferenceCount()
	{
		if (m_referenceCount <= 0)
		{
			throw new Exception($"Cannot decrement reference count for operation {this} because it is already 0");
		}
		m_referenceCount--;
		if (m_referenceCount == 0)
		{
			Destroy();
			Result = default;
			m_Status = TaskOperationStatus.None;
			m_Version++;
			m_referenceCount = 1;
			m_InDeferredCallbackQueue = false;
			if (m_DestroyedAction != null)
			{
				m_DestroyedAction.Invoke(new TaskOperationHandle<TObject>(this));
				m_DestroyedAction.Clear();
			}
			if (m_OnDestroyAction != null)
			{
				m_OnDestroyAction(this);
				m_OnDestroyAction = null;
			}
			if (m_CompletedActionT != null)
			{
				m_CompletedActionT.Clear();
			}
		}
	}

	public void IncrementReferenceCount()
	{
		if (m_referenceCount == 0)
		{
			throw new Exception($"Cannot increment reference count on operation {this} because it has already been destroyed");
		}
		m_referenceCount++;
	}

	public void InvokeCompletionEvent()
	{
		if (m_CompletedActionT != null)
		{
			m_CompletedActionT.Invoke(new TaskOperationHandle<TObject>(this));
			m_CompletedActionT.Clear();
		}
		m_InDeferredCallbackQueue = false;
	}

	public void Complete(TObject result, bool success)
	{
		if (!IsDone)
		{
			Result = result;
			m_Status = (success ? TaskOperationStatus.Succeeded : TaskOperationStatus.Failed);
			if (m_Status == TaskOperationStatus.Failed)
			{
				RegisterForDeferredCallbackEvent(incrementReferenceCount: false);
			}
			else
			{
				InvokeCompletionEvent();
				DecrementReferenceCount();
			}
			IsRunning = false;
		}
	}

	internal IEnumerator Start(ITaskExecutor taskExecutor)
	{
		IsRunning = true;
		m_taskExecutor = taskExecutor;
		IncrementReferenceCount();
		InvokeExecute();
		yield break;
	}

	internal void InvokeExecute()
	{
		Execute();
	}

	private void RegisterForDeferredCallbackEvent(bool incrementReferenceCount = true)
	{
		if (IsDone && !m_InDeferredCallbackQueue)
		{
			m_InDeferredCallbackQueue = true;
			m_taskExecutor.RegisterForDeferredCallback(this, incrementReferenceCount);
		}
	}

	object ITaskOperation.GetResultAsObject()
	{
		return Result;
	}

	void ITaskOperation.DecrementReferenceCount()
	{
		DecrementReferenceCount();
	}

	void ITaskOperation.IncrementReferenceCount()
	{
		IncrementReferenceCount();
	}

	void ITaskOperation.InvokeCompletionEvent()
	{
		InvokeCompletionEvent();
	}

	IEnumerator ITaskOperation.Start(ITaskExecutor taskExecutor)
	{
		return Start(taskExecutor);
	}

	public void Reset()
	{
		m_Version = 0;
		Result = default;
		Priority = 0;
		m_referenceCount = 1;
		IsRunning = false;
		m_InDeferredCallbackQueue = false;
		m_Status = TaskOperationStatus.None;
		if (m_CompletedActionT != null)
		{
			m_CompletedActionT.Clear();
		}
		if (m_DestroyedAction != null)
		{
			m_DestroyedAction.Clear();
		}
		if (m_OnDestroyAction != null)
		{
			m_OnDestroyAction = null;
		}
	}
}
