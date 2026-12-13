using System;
using System.Collections.Generic;

namespace BlackJack.BJFramework.Runtime.TaskNs;

public class Task : ITickable
{
	public enum TaskState
	{
		Init,
		Running,
		Paused,
		Stopped
	}

	public class DelayExecItem
	{
		public ulong m_execTargetTick;

		public Action m_action;
	}

	private TaskManager m_taskManager;

	private ulong m_currTickCount;

	private LinkedList<DelayExecItem> m_delayExecList;

	public string Name { get; set; }

	public TaskState State { get; private set; }

	public DateTime PauseStartTime { get; private set; }

	public event Action<Task> EventOnStart;

	public event Action<Task> EventOnStop;

	public event Action<Task> EventOnPause;

	public event Action<Task> EventOnResume;

	public Task()
	{
		Name = "";
		State = TaskState.Init;
		m_taskManager = TaskManager.Instance;
	}

	public Task(string _1)
	{
		Name = _1;
		State = TaskState.Init;
		m_taskManager = TaskManager.Instance;
	}

	public bool Start(object _1 = null, Action<bool> _1 = null)
	{
		if (State != TaskState.Init)
		{
			return false;
		}
		if (!m_taskManager.RegisterTask(this))
		{
			Debug.LogError("Can't regsiter Task: " + Name);
			return false;
		}
		State = TaskState.Running;
		if (!OnStart(_1, _1))
		{
			Stop();
			return false;
		}
		if (EventOnStart != null)
		{
			EventOnStart(this);
		}
		return true;
	}

	public void Stop()
	{
		if (State != TaskState.Stopped)
		{
			State = TaskState.Stopped;
			OnStop();
			if (EventOnStop != null)
			{
				EventOnStop(this);
				EventOnStop = null;
			}
			m_taskManager.UnregisterTask(this);
		}
	}

	public void Pause()
	{
		if (State == TaskState.Running)
		{
			PauseStartTime = Timer.m_currTime;
			OnPause();
			if (EventOnPause != null)
			{
				EventOnPause(this);
			}
			State = TaskState.Paused;
		}
	}

	public bool Resume(object _1 = null, Action<bool> _1 = null)
	{
		if (State != TaskState.Paused)
		{
			return false;
		}
		State = TaskState.Running;
		if (!OnResume(_1, _1))
		{
			State = TaskState.Paused;
			return false;
		}
		if (EventOnResume != null)
		{
			EventOnResume(this);
		}
		return true;
	}

	protected void ClearOnStopEvent()
	{
		EventOnStop = null;
	}

	void ITickable.Tick()
	{
		m_currTickCount++;
		if (State == TaskState.Stopped)
		{
			if (m_currTickCount % 200 == 0L)
			{
				Debug.Log("Still ticking an stopped task: " + this);
			}
		}
		else
		{
			if (State != TaskState.Running)
			{
				return;
			}
			if (m_delayExecList != null)
			{
				while (m_delayExecList.First != null)
				{
					DelayExecItem value = m_delayExecList.First.Value;
					if (value.m_execTargetTick > m_currTickCount)
					{
						break;
					}
					value.m_action();
					m_delayExecList.RemoveFirst();
				}
			}
			OnTick();
		}
	}

	protected void ExecAfterTicks(Action _1, ulong _1 = 1uL)
	{
		if (m_delayExecList == null)
		{
			m_delayExecList = new LinkedList<DelayExecItem>();
		}
		DelayExecItem delayExecItem = new DelayExecItem
		{
			m_execTargetTick = m_currTickCount + _1,
			m_action = _1
		};
		if (m_delayExecList.Count == 0 || m_delayExecList.Last.Value.m_execTargetTick <= delayExecItem.m_execTargetTick)
		{
			m_delayExecList.AddLast(delayExecItem);
			return;
		}
		LinkedListNode<DelayExecItem> linkedListNode = m_delayExecList.First;
		while (linkedListNode != null && linkedListNode.Value.m_execTargetTick <= delayExecItem.m_execTargetTick)
		{
			linkedListNode = linkedListNode.Next;
		}
		if (linkedListNode != null)
		{
			m_delayExecList.AddBefore(linkedListNode, delayExecItem);
		}
	}

	protected virtual bool OnStart(object _1, Action<bool> _1)
	{
		return true;
	}

	protected virtual void OnPause()
	{
	}

	protected virtual bool OnResume(object _1 = null, Action<bool> _1 = null)
	{
		return true;
	}

	protected virtual void OnStop()
	{
	}

	protected virtual void OnTick()
	{
	}

	public override string ToString()
	{
		return $"[Task: name={Name}, state={State}]";
	}
}
