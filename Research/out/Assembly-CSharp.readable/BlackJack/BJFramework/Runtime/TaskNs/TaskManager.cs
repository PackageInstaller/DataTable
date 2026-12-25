using System.Collections.Generic;

namespace BlackJack.BJFramework.Runtime.TaskNs;

public class TaskManager : ITickable
{
	private static TaskManager m_instance;

	private List<Task> m_taskList = new List<Task>();

	private List<Task> m_taskList4TickLoop = new List<Task>();

	private Dictionary<string, Task> m_taskRegDict = new Dictionary<string, Task>();

	public static TaskManager Instance => m_instance;

	private TaskManager()
	{
	}

	public static TaskManager CreateTaskManager()
	{
		if (m_instance == null)
		{
			m_instance = new TaskManager();
		}
		return m_instance;
	}

	public bool Initlize()
	{
		return true;
	}

	public void Uninitlize()
	{
		m_taskList4TickLoop.AddRange(m_taskList);
		foreach (Task item in m_taskList4TickLoop)
		{
			if (item.State != Task.TaskState.Stopped)
			{
				item.Stop();
			}
		}
		m_taskList.Clear();
		m_taskRegDict.Clear();
	}

	public bool RegisterTask(Task p1)
	{
		if (p1 == null)
		{
			Debug.LogError("Task is null!!");
			return false;
		}
		if (!string.IsNullOrEmpty(p1.Name))
		{
			if (m_taskRegDict.ContainsKey(p1.Name))
			{
				if (m_taskRegDict.get_Item(p1.Name) != p1)
				{
					Debug.LogError($"Task name collision. Name: {p1.Name}.");
				}
				else
				{
					Debug.LogError($"Readding task. Name: {p1.Name}.");
				}
				return false;
			}
			if (m_taskRegDict.ContainsValue(p1))
			{
				Debug.LogError($"Re-adding same task with different name. Task name {p1.Name}");
				return false;
			}
			m_taskRegDict.Add(p1.Name, p1);
		}
		m_taskList.Add(p1);
		return true;
	}

	public void UnregisterTask(Task p1)
	{
		if (m_taskList.Remove(p1))
		{
			if (!string.IsNullOrEmpty(p1.Name))
			{
				m_taskRegDict.Remove(p1.Name);
			}
		}
		else
		{
			Debug.LogWarning("Can't find task " + p1.Name + " in task manager.");
		}
	}

	public void StopTaskWithTaskName(string p1)
	{
		if (!string.IsNullOrEmpty(p1))
		{
			Task value = null;
			if (m_taskRegDict.TryGetValue(p1, out value))
			{
				value.Stop();
				UnregisterTask(value);
			}
		}
	}

	public void PauseTaskWithTaskName(string p1)
	{
		if (!string.IsNullOrEmpty(p1))
		{
			Task value = null;
			if (m_taskRegDict.TryGetValue(p1, out value))
			{
				value.Pause();
			}
		}
	}

	public T FindTaskByName<T>(string p1) where T : Task
	{
		if (string.IsNullOrEmpty(p1))
		{
			return null;
		}
		Task value = null;
		if (m_taskRegDict.TryGetValue(p1, out value))
		{
			return value as T;
		}
		return null;
	}

	public void Tick()
	{
		foreach (Task task in m_taskList)
		{
			m_taskList4TickLoop.Add(task);
		}
		foreach (Task item in m_taskList4TickLoop)
		{
			((ITickable)item).Tick();
		}
		m_taskList4TickLoop.Clear();
	}
}
