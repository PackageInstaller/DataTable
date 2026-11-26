using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;

namespace Azur.Gameplay.Task;

public class TaskQueue<T>
{
	private readonly Queue<T> m_dungeonTaskQueue = new Queue<T>();

	private readonly Queue<T> m_mainTaskQueue = new Queue<T>();

	private readonly Queue<T> m_branchTaskQueue = new Queue<T>();

	private readonly Queue<T> m_otherTaskQueue = new Queue<T>();

	public bool IsEmpty
	{
		get
		{
			if (m_dungeonTaskQueue.Count <= 0 && m_mainTaskQueue.Count <= 0 && m_branchTaskQueue.Count <= 0)
			{
				return m_otherTaskQueue.Count <= 0;
			}
			return false;
		}
	}

	public int Count => GetCount();

	public void Enqueue(T task, ETaskType type)
	{
		if (task == null)
		{
			throw new ArgumentNullException("task", "任务实例不能为空");
		}
		switch (type)
		{
		case ETaskType.Dungeon:
			m_dungeonTaskQueue.Enqueue(task);
			break;
		case ETaskType.Main:
			m_mainTaskQueue.Enqueue(task);
			break;
		case ETaskType.Branch:
			m_branchTaskQueue.Enqueue(task);
			break;
		case ETaskType.Guide:
			m_branchTaskQueue.Enqueue(task);
			break;
		case ETaskType.Bond:
			m_branchTaskQueue.Enqueue(task);
			break;
		default:
			m_otherTaskQueue.Enqueue(task);
			break;
		}
	}

	public T Dequeue()
	{
		if (TryDequeue(out var task))
		{
			return task;
		}
		return default;
	}

	public T Peek()
	{
		if (TryPeek(out var task))
		{
			return task;
		}
		return default;
	}

	public bool TryPeek(out T task)
	{
		if (m_dungeonTaskQueue.Count > 0)
		{
			task = m_dungeonTaskQueue.Peek();
			return true;
		}
		if (m_mainTaskQueue.Count > 0)
		{
			task = m_mainTaskQueue.Peek();
			return true;
		}
		if (m_branchTaskQueue.Count > 0)
		{
			task = m_branchTaskQueue.Peek();
			return true;
		}
		if (m_otherTaskQueue.Count > 0)
		{
			task = m_otherTaskQueue.Peek();
			return true;
		}
		task = default;
		return false;
	}

	public bool TryDequeue(out T task)
	{
		if (m_dungeonTaskQueue.TryDequeue(ref task))
		{
			return true;
		}
		if (m_mainTaskQueue.TryDequeue(ref task))
		{
			return true;
		}
		if (m_branchTaskQueue.TryDequeue(ref task))
		{
			return true;
		}
		if (m_otherTaskQueue.TryDequeue(ref task))
		{
			return true;
		}
		task = default;
		return false;
	}

	public bool Contains(T task, ETaskType type)
	{
		if (task == null)
		{
			throw new ArgumentNullException("task", "任务实例不能为空");
		}
		return type switch
		{
			ETaskType.Dungeon => m_dungeonTaskQueue.Contains(task), 
			ETaskType.Main => m_mainTaskQueue.Contains(task), 
			ETaskType.Branch => m_branchTaskQueue.Contains(task), 
			ETaskType.Guide => m_branchTaskQueue.Contains(task), 
			ETaskType.Bond => m_branchTaskQueue.Contains(task), 
			_ => m_otherTaskQueue.Contains(task), 
		};
	}

	public bool Contains(T task)
	{
		if (!m_dungeonTaskQueue.Contains(task) && !m_mainTaskQueue.Contains(task) && !m_branchTaskQueue.Contains(task))
		{
			return m_otherTaskQueue.Contains(task);
		}
		return true;
	}

	public int GetCount(ETaskType type)
	{
		return type switch
		{
			ETaskType.Dungeon => m_dungeonTaskQueue.Count, 
			ETaskType.Main => m_mainTaskQueue.Count, 
			ETaskType.Branch => m_branchTaskQueue.Count, 
			ETaskType.Guide => m_branchTaskQueue.Count, 
			ETaskType.Bond => m_branchTaskQueue.Count, 
			_ => m_otherTaskQueue.Count, 
		};
	}

	public int GetCount()
	{
		return m_dungeonTaskQueue.Count + m_mainTaskQueue.Count + m_branchTaskQueue.Count + m_otherTaskQueue.Count;
	}

	public void Clear(ETaskType type)
	{
		switch (type)
		{
		case ETaskType.Dungeon:
			m_dungeonTaskQueue.Clear();
			break;
		case ETaskType.Main:
			m_mainTaskQueue.Clear();
			break;
		case ETaskType.Branch:
			m_branchTaskQueue.Clear();
			break;
		case ETaskType.Guide:
			m_branchTaskQueue.Clear();
			break;
		case ETaskType.Bond:
			m_branchTaskQueue.Clear();
			break;
		default:
			m_otherTaskQueue.Clear();
			break;
		}
	}

	public void Clear()
	{
		m_dungeonTaskQueue.Clear();
		m_mainTaskQueue.Clear();
		m_branchTaskQueue.Clear();
		m_otherTaskQueue.Clear();
	}

	public void ClearAll()
	{
		Clear();
	}
}
public class TaskQueue : TaskQueue<int>
{
	public void Enqueue(int taskId)
	{
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		if (data == null)
		{
			MJLog.LogError("[TaskExec][Queue] [task表缺少{0}配置]", taskId, ELogModule.Task);
		}
		else
		{
			Enqueue(taskId, (ETaskType)data.type);
		}
	}

	public bool CanNext()
	{
		return GetCount() > 0;
	}
}
