using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Task;

public class TaskObjControlBox
{
	private const int DELETE_DELAY_COUNT = 5;

	private TaskObjControlDictionary<TaskBaseObject> m_allNpcDataBaseDic = new TaskObjControlDictionary<TaskBaseObject>();

	private List<KeyBox> m_allKeyList = new List<KeyBox>(1024);

	private List<TaskBaseObject> m_taskObjects = new List<TaskBaseObject>(1024);

	private List<TaskBaseObject> m_taskDeleteNpc = new List<TaskBaseObject>(128);

	private int m_deleteIndex;

	private int m_delayTime = 5;

	public TaskBaseObject this[int taskId, int sceneId, int resId, long npcId]
	{
		get
		{
			KeyBox key = new KeyBox(taskId, sceneId, resId, npcId);
			if (m_allNpcDataBaseDic.TryGetValue(key, out var value))
			{
				return value;
			}
			return null;
		}
		set
		{
			if (value == null)
			{
				return;
			}
			KeyBox keyBox = new KeyBox(taskId, sceneId, resId, npcId);
			if (!m_allNpcDataBaseDic.ContainsKey(keyBox))
			{
				if (value == null)
				{
					return;
				}
				m_allNpcDataBaseDic[keyBox] = value;
			}
			if (value == null)
			{
				m_allKeyList.Remove(keyBox);
				if (m_allNpcDataBaseDic.TryGetValue(keyBox, out var value2))
				{
					if (value2.TryDeleteEntity())
					{
						m_taskDeleteNpc.Add(value2);
					}
					else
					{
						ClassManager.Free(value2);
					}
				}
				m_allNpcDataBaseDic.Remove(keyBox);
			}
			else
			{
				m_allKeyList.Add(keyBox);
				m_allNpcDataBaseDic[keyBox] = value;
			}
		}
	}

	public bool TryDeleteTaskNPC(TaskBaseObject data)
	{
		if (data == null)
		{
			return true;
		}
		return TryDeleteTaskNPC(data.taskId, data.sceneId, data.spawnerId, data.createNpcId);
	}

	public bool TryDeleteTaskNPC(int taskId, int sceneId, int resId, long npcId)
	{
		KeyBox keyBox = new KeyBox(taskId, sceneId, resId, npcId);
		if (m_allNpcDataBaseDic.TryGetValue(keyBox, out var value))
		{
			m_allKeyList.Remove(keyBox);
			if (value.TryDeleteEntity())
			{
				m_taskDeleteNpc.Add(value);
			}
			else
			{
				ClassManager.Free(value);
			}
			m_allNpcDataBaseDic.Remove(keyBox);
			return true;
		}
		return false;
	}

	public bool ContainsKeyValue(int taskId, int sceneId, int resId, long npcId)
	{
		KeyBox key = new KeyBox(taskId, sceneId, resId, npcId);
		if (m_allNpcDataBaseDic.ContainsKey(key))
		{
			return true;
		}
		return false;
	}

	public List<TaskBaseObject> GetTaskObjects(int taskId = 0, int sceneId = 0, int resId = 0, bool exactMath = true, bool checkZero = true)
	{
		m_taskObjects.Clear();
		for (int i = 0; i < m_allKeyList.Count; i++)
		{
			KeyBox key = m_allKeyList.get_Item(i);
			if (exactMath)
			{
				if (checkZero)
				{
					if ((taskId == 0 || taskId == key.taskId) && (sceneId == 0 || sceneId == key.sceneId) && (resId == 0 || resId == key.resId))
					{
						m_taskObjects.Add(m_allNpcDataBaseDic[key]);
					}
				}
				else if (taskId == key.taskId && sceneId == key.sceneId && resId == key.resId)
				{
					m_taskObjects.Add(m_allNpcDataBaseDic[key]);
				}
			}
			else if (checkZero)
			{
				if (taskId == 0 || taskId == key.taskId || sceneId == 0 || sceneId == key.sceneId || resId == 0 || resId == key.resId)
				{
					m_taskObjects.Add(m_allNpcDataBaseDic[key]);
				}
			}
			else if (taskId == key.taskId || sceneId == key.sceneId || resId == key.resId)
			{
				m_taskObjects.Add(m_allNpcDataBaseDic[key]);
			}
		}
		return m_taskObjects;
	}

	public List<TaskBaseObject> GetTaskObjectsForTaskIds(IEnumerable<int> taskIds)
	{
		m_taskObjects.Clear();
		if (taskIds == null)
		{
			return m_taskObjects;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int taskId in taskIds)
		{
			if (taskId > 0)
			{
				hashSet.Add(taskId);
			}
		}
		if (hashSet.Count == 0)
		{
			return m_taskObjects;
		}
		for (int i = 0; i < m_allKeyList.Count; i++)
		{
			KeyBox key = m_allKeyList.get_Item(i);
			if (hashSet.Contains(key.taskId))
			{
				m_taskObjects.Add(m_allNpcDataBaseDic[key]);
			}
		}
		for (int j = 0; j < m_taskDeleteNpc.Count; j++)
		{
			TaskBaseObject taskBaseObject = m_taskDeleteNpc.get_Item(j);
			if (taskBaseObject != null && hashSet.Contains(taskBaseObject.taskId))
			{
				m_taskObjects.Add(taskBaseObject);
			}
		}
		return m_taskObjects;
	}

	public TaskBaseObject GetTaskObjectForTaskNpcId<T>(int taskId = 0, long npcId = 0L) where T : TaskBaseObject
	{
		List<TaskBaseObject> taskObjects = GetTaskObjects(taskId);
		for (int i = 0; i < taskObjects.Count; i++)
		{
			if (taskObjects.get_Item(i).GetUniqueKey() == npcId)
			{
				if (!(typeof(T) != typeof(TaskBaseObject)))
				{
					return taskObjects.get_Item(i);
				}
				if (taskObjects.get_Item(i) as T != null)
				{
					return taskObjects.get_Item(i);
				}
			}
		}
		return null;
	}

	public TaskBaseObject GetTaskObjectForTaskNpcId(int taskId = 0, long npcId = 0L)
	{
		List<TaskBaseObject> taskObjects = GetTaskObjects(taskId);
		for (int i = 0; i < taskObjects.Count; i++)
		{
			if (taskObjects.get_Item(i).GetUniqueKey() == npcId)
			{
				return taskObjects.get_Item(i);
			}
		}
		return null;
	}

	public void OnDispose()
	{
		foreach (KeyValuePair<KeyBox, TaskBaseObject> item in m_allNpcDataBaseDic)
		{
			item.Value.OnReset();
			ClassManager.Free(item.Value);
		}
		foreach (TaskBaseObject item2 in m_taskDeleteNpc)
		{
			item2.OnReset();
			ClassManager.Free(item2);
		}
		m_allNpcDataBaseDic.Clear();
		m_allKeyList.Clear();
		m_taskDeleteNpc.Clear();
	}

	public void Update()
	{
		if (m_taskDeleteNpc.Count <= 0)
		{
			return;
		}
		if (m_delayTime > 0)
		{
			m_delayTime--;
			return;
		}
		m_delayTime = 5;
		if (m_deleteIndex >= m_taskDeleteNpc.Count)
		{
			m_deleteIndex = 0;
		}
		TaskBaseObject taskBaseObject = m_taskDeleteNpc.SafeGetDataSlient(m_deleteIndex);
		if (taskBaseObject == null)
		{
			m_deleteIndex++;
		}
		else if (taskBaseObject.DestroyObject())
		{
			taskBaseObject.OnReset();
			ClassManager.Free(taskBaseObject);
			m_taskDeleteNpc.RemoveAt(m_deleteIndex);
		}
		else
		{
			m_deleteIndex++;
		}
	}

	public List<TaskBaseObject> GetAllTaskObjects()
	{
		m_allNpcDataBaseDic.FillAllValues(m_taskObjects);
		m_taskObjects.AddRange(m_taskDeleteNpc);
		return m_taskObjects;
	}
}
