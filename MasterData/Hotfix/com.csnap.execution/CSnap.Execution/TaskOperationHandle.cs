using System;
using System.Collections;

namespace CSnap.Execution;

public struct TaskOperationHandle<TObject> : IEnumerator, IEquatable<TaskOperationHandle<TObject>>
{
	public int m_Version;

	internal TaskOperationBase<TObject> m_InternalOp;

	public TObject Result => default;

	public bool IsDone
	{
		get
		{
			if (IsValid())
			{
				return InternalOp.IsDone;
			}
			return true;
		}
	}

	object IEnumerator.Current => Result;

	public TaskOperationStatus Status => m_InternalOp.Status;

	private TaskOperationBase<TObject> InternalOp
	{
		get
		{
			if (m_InternalOp == null || m_InternalOp.Version != m_Version)
			{
				throw new Exception("Attempting to use an invalid operation handle");
			}
			return m_InternalOp;
		}
	}

	public event Action<TaskOperationHandle<TObject>> Completed
	{
		add
		{
			InternalOp.Completed += value;
		}
		remove
		{
			InternalOp.Completed -= value;
		}
	}

	public event Action<TaskOperationHandle> CompletedTypeless
	{
		add
		{
			InternalOp.CompletedTypeless += value;
		}
		remove
		{
			InternalOp.CompletedTypeless -= value;
		}
	}

	public event Action<TaskOperationHandle> Destroyed
	{
		add
		{
			m_InternalOp.Destroyed += value;
		}
		remove
		{
			m_InternalOp.Destroyed -= value;
		}
	}

	public bool IsValid()
	{
		if (m_InternalOp != null)
		{
			return m_InternalOp.Version == m_Version;
		}
		return false;
	}

	public bool MoveNext()
	{
		return !IsDone;
	}

	public void Reset()
	{
	}

	public bool Equals(TaskOperationHandle<TObject> other)
	{
		return m_Version == other.m_Version;
	}

	internal TaskOperationHandle(TaskOperationBase<TObject> op)
	{
		m_InternalOp = op;
		m_Version = op?.Version ?? 0;
	}

	public static implicit operator TaskOperationHandle(TaskOperationHandle<TObject> obj)
	{
		return new TaskOperationHandle(obj.m_InternalOp, obj.m_Version);
	}
}
public struct TaskOperationHandle : IEnumerator
{
	public int m_Version;

	internal ITaskOperation m_InternalOp;

	private ITaskOperation InternalOp
	{
		get
		{
			if (m_InternalOp == null || m_InternalOp.Version != m_Version)
			{
				throw new Exception("Attempting to use an invalid operation handle");
			}
			return m_InternalOp;
		}
	}

	public bool IsDone
	{
		get
		{
			if (IsValid())
			{
				return InternalOp.IsDone;
			}
			return true;
		}
	}

	object IEnumerator.Current => null;

	public TaskOperationStatus Status => m_InternalOp.Status;

	public event Action<TaskOperationHandle> Completed
	{
		add
		{
			m_InternalOp.CompletedTypeless += value;
		}
		remove
		{
			m_InternalOp.CompletedTypeless -= value;
		}
	}

	public event Action<TaskOperationHandle> Destroyed
	{
		add
		{
			m_InternalOp.Destroyed += value;
		}
		remove
		{
			m_InternalOp.Destroyed -= value;
		}
	}

	public bool IsValid()
	{
		if (m_InternalOp != null)
		{
			return m_InternalOp.Version == m_Version;
		}
		return false;
	}

	public bool MoveNext()
	{
		return !IsDone;
	}

	public void Reset()
	{
	}

	public bool Equals(TaskOperationHandle other)
	{
		return m_Version == other.m_Version;
	}

	internal TaskOperationHandle(ITaskOperation op)
	{
		m_InternalOp = op;
		m_Version = op?.Version ?? 0;
	}

	internal TaskOperationHandle(ITaskOperation op, int version)
	{
		m_InternalOp = op;
		m_Version = version;
	}

	internal void Release()
	{
		m_InternalOp.DecrementReferenceCount();
		m_InternalOp = null;
	}
}
