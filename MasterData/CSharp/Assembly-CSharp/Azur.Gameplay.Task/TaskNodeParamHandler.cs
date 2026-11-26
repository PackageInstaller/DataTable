using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskNodeParamHandler : TaskBaseHandle
{
	public Dictionary<long, List<KeyValuePair<int, int>>> tagList = new Dictionary<long, List<KeyValuePair<int, int>>>();

	public Queue<List<KeyValuePair<int, int>>> poolList = new Queue<List<KeyValuePair<int, int>>>();

	private float m_gameSetTime;

	private float m_gamePassTime;

	private int m_taskPassDay;

	private List<KeyValuePair<long, Func<int, bool>>> m_timeTrigger = new List<KeyValuePair<long, Func<int, bool>>>();

	private List<int> m_NeedTickTaskIdList = new List<int>();

	public override void OnCreate()
	{
	}

	public override void OnUpdate(float deltaTime)
	{
	}

	public override void OnDispose()
	{
		m_timeTrigger.Clear();
		m_NeedTickTaskIdList.Clear();
	}

	public void SetTaskNodeParamTagCallBack(int taskId, int nodeId, int tag, int index)
	{
		long key = ((long)taskId << 32) | nodeId;
		if (!tagList.ContainsKey(key))
		{
			if (poolList.Count > 0)
			{
				tagList.set_Item(key, poolList.Dequeue());
				tagList.get_Item(key).Clear();
			}
			else
			{
				tagList.set_Item(key, new List<KeyValuePair<int, int>>());
			}
		}
		tagList.get_Item(key).Add(new KeyValuePair<int, int>(tag, index));
	}

	public int CheckTaskNodeParamTag(int taskId, int nodeId, int tag)
	{
		long key = ((long)taskId << 32) | nodeId;
		if (!tagList.ContainsKey(key))
		{
			return -1;
		}
		List<KeyValuePair<int, int>> list = tagList.get_Item(key);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).Key == tag)
			{
				return list.get_Item(i).Value;
			}
		}
		return -1;
	}

	public void RemoveTaskNodeParamTag(int taskId, int nodeId)
	{
		long key = ((long)taskId << 32) | nodeId;
		if (tagList.ContainsKey(key))
		{
			List<KeyValuePair<int, int>> list = tagList.get_Item(key);
			list.Clear();
			poolList.Enqueue(list);
			tagList.Remove(key);
		}
	}

	public int GetNowTaskTimeDay()
	{
		return GameTime.GetWorldDay();
	}

	public float GetNowTaskPassTime()
	{
		return GameTime.GetWorldHour();
	}

	public float GetNowGameTime()
	{
		return Mathf.FloorToInt((GameTime.GetSceneTimeOfDay() + 0.5f) / 100f);
	}

	public void SetNeedTickOverTask(int taskId)
	{
		if (!m_NeedTickTaskIdList.Contains(taskId))
		{
			m_NeedTickTaskIdList.Add(taskId);
		}
	}

	public void GetNeedTickOverTask(List<int> result)
	{
		result.AddRange(m_NeedTickTaskIdList);
	}
}
