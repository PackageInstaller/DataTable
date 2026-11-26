using System;
using System.Collections.Generic;

namespace Azur.Gameplay.Task;

public class TaskWaitPageRecoveryHandler : TaskBaseHandle
{
	private struct RecoverySessionKey(int taskId, int nodeId, int index) : IEquatable<RecoverySessionKey>
	{
		private readonly int m_taskId = taskId;

		private readonly int m_nodeId = nodeId;

		private readonly int m_index = index;

		public bool Equals(RecoverySessionKey other)
		{
			if (m_taskId == other.m_taskId && m_nodeId == other.m_nodeId)
			{
				return m_index == other.m_index;
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (obj is RecoverySessionKey other)
			{
				return Equals(other);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (((m_taskId * 397) ^ m_nodeId) * 397) ^ m_index;
		}
	}

	private readonly List<ITaskWaitPageRecoveryStrategy> m_strategies = new List<ITaskWaitPageRecoveryStrategy>();

	private readonly Dictionary<RecoverySessionKey, IDisposable> m_sessions = new Dictionary<RecoverySessionKey, IDisposable>();

	public override void OnCreate()
	{
		m_strategies.Add(new TaskPetWaitPageRecoveryStrategy());
	}

	public override void OnDispose()
	{
		foreach (IDisposable value in m_sessions.Values)
		{
			value.Dispose();
		}
		m_sessions.Clear();
		m_strategies.Clear();
	}

	public override void OnUpdate(float deltaTime)
	{
	}

	public bool Start(TaskCondOpenPageData data, int taskId, int nodeId, int index)
	{
		RecoverySessionKey key = new RecoverySessionKey(taskId, nodeId, index);
		Cancel(key);
		TaskWaitPageRecoveryContext context = new TaskWaitPageRecoveryContext(data, taskId, nodeId, index, m_taskCore.GetBaseHandle<TaskDataHandler>());
		for (int i = 0; i < m_strategies.Count; i++)
		{
			if (m_strategies.get_Item(i).TryStart(context, out var session))
			{
				if (session != null)
				{
					m_sessions.Add(key, session);
				}
				return true;
			}
		}
		return false;
	}

	public void Cancel(int taskId, int nodeId, int index)
	{
		Cancel(new RecoverySessionKey(taskId, nodeId, index));
	}

	private void Cancel(RecoverySessionKey key)
	{
		if (m_sessions.TryGetValue(key, out var value))
		{
			m_sessions.Remove(key);
			value.Dispose();
		}
	}
}
