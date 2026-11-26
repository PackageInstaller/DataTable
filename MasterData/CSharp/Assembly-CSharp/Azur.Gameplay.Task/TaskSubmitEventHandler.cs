using System.Collections.Generic;

namespace Azur.Gameplay.Task;

public class TaskSubmitEventHandler : TaskBaseHandle
{
	private Dictionary<int, Dictionary<(int nodeId, long entityId), TaskSubmitEventData>> m_TaskSubmitEventDatas = new Dictionary<int, Dictionary<(int, long), TaskSubmitEventData>>();

	public void AddTaskSubmitEventData(int taskId, int nodeId, long entityId, TaskSubmitEventData data)
	{
		if (!m_TaskSubmitEventDatas.TryGetValue(taskId, out Dictionary<(int, long), TaskSubmitEventData> value))
		{
			value = new Dictionary<(int, long), TaskSubmitEventData>();
			m_TaskSubmitEventDatas.Add(taskId, value);
		}
		(int, long) key = ToKey(nodeId, entityId);
		value.set_Item(key, data);
	}

	public TaskSubmitEventData GetTaskSubmitEventData(int taskId, int nodeId, long entityId)
	{
		if (m_TaskSubmitEventDatas.TryGetValue(taskId, out Dictionary<(int, long), TaskSubmitEventData> value))
		{
			(int, long) key = ToKey(nodeId, entityId);
			if (value.TryGetValue(key, out var value2))
			{
				return value2;
			}
		}
		return null;
	}

	private static (int nodeId, long entityId) ToKey(int nodeId, long entityId)
	{
		return (nodeId: nodeId, entityId: entityId);
	}

	public override void OnCreate()
	{
	}

	public override void OnDispose()
	{
	}

	public override void OnUpdate(float deltaTime)
	{
	}
}
