using System;
using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskMsgServiceHandler : TaskBaseHandle
{
	private int sentAndWaitForTaskReqCount;

	private List<Tuple<int, int>> tempBeforeSave = new List<Tuple<int, int>>();

	private List<Tuple<int, int>> tempAfterSave = new List<Tuple<int, int>>();

	private List<Tuple<int, int, List<int>>> tempCondAfter = new List<Tuple<int, int, List<int>>>();

	private float frequency = 1f;

	private float timeCount;

	internal void ClearRuntimeForFullReconnect()
	{
		tempBeforeSave.Clear();
		tempAfterSave.Clear();
		tempCondAfter.Clear();
		sentAndWaitForTaskReqCount = 0;
		timeCount = 0f;
	}

	public override void OnCreate()
	{
		m_taskStore.RegisterTaskClientReportRetryEvents();
	}

	public override void OnDispose()
	{
		m_taskStore?.ClearTaskClientReportRetries();
		tempBeforeSave.Clear();
		tempAfterSave.Clear();
		tempCondAfter.Clear();
		sentAndWaitForTaskReqCount = 0;
	}

	public override void OnUpdate(float deltaTime)
	{
		if (timeCount > frequency)
		{
			UpdateTaskReq();
			timeCount = 0f;
		}
		timeCount += Time.deltaTime;
	}

	public void ReqTaskClientBeforeSave(int taskId, int nodeId)
	{
		if (!m_taskStore.GetTaskNodeBeforIsFinish(taskId, nodeId))
		{
			tempBeforeSave.Add(new Tuple<int, int>(taskId, nodeId));
		}
	}

	public void ReqTaskClientAfterSave(int taskId, int nodeId)
	{
		tempAfterSave.Add(new Tuple<int, int>(taskId, nodeId));
	}

	public void ReqTaskClientCondAfterSave(int taskId, int nodeId, List<int> indexs)
	{
		tempCondAfter.Add(new Tuple<int, int, List<int>>(taskId, nodeId, indexs));
	}

	public void UpdateTaskReq()
	{
		if (tempBeforeSave.Count > 0)
		{
			List<Tuple<int, int>> list = new List<Tuple<int, int>>();
			for (int i = 0; i < tempBeforeSave.Count; i++)
			{
				list.Add(tempBeforeSave.get_Item(i));
			}
			tempBeforeSave.Clear();
			m_taskStore.ReqTaskClientBeforeSave(list);
		}
		if (tempAfterSave.Count > 0)
		{
			List<Tuple<int, int>> list2 = new List<Tuple<int, int>>();
			for (int j = 0; j < tempAfterSave.Count; j++)
			{
				list2.Add(tempAfterSave.get_Item(j));
			}
			tempAfterSave.Clear();
			m_taskStore.ReqTaskClientAfterSave(list2);
		}
		if (tempCondAfter.Count <= 0)
		{
			return;
		}
		List<Tuple<int, int, List<int>>> list3 = new List<Tuple<int, int, List<int>>>();
		for (int k = 0; k < tempCondAfter.Count; k++)
		{
			List<int> list4 = new List<int>();
			for (int l = 0; l < tempCondAfter.get_Item(k).Item3.Count; l++)
			{
				list4.Add(tempCondAfter.get_Item(k).Item3.get_Item(l));
			}
			list3.Add(new Tuple<int, int, List<int>>(tempCondAfter.get_Item(k).Item1, tempCondAfter.get_Item(k).Item2, list4));
		}
		tempCondAfter.Clear();
		m_taskStore.ReqTaskClientCondAfterSave(list3);
	}
}
