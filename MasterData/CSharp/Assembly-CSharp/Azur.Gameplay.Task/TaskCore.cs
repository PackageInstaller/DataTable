using System;
using System.Collections.Generic;

namespace Azur.Gameplay.Task;

public class TaskCore
{
	private List<TaskBaseHandle> m_baseHandleList = new List<TaskBaseHandle>();

	private Dictionary<Type, TaskBaseHandle> m_baseHandleDic = new Dictionary<Type, TaskBaseHandle>();

	public bool IsDisposed { get; private set; }

	public void OnCreate()
	{
		AddBaseHandle(new TaskRecoveryHandler());
		AddBaseHandle(new TaskDataHandler());
		AddBaseHandle(new TaskServerEventHandler());
		AddBaseHandle(new TaskExecuteContentHandler());
		AddBaseHandle(new TaskNodeParamHandler());
		AddBaseHandle(new TaskNPCEventHandler());
		AddBaseHandle(new TaskObjectControlHandler());
		AddBaseHandle(new TaskCommonControlHandler());
		AddBaseHandle(new TaskRegisterEventHandler());
		AddBaseHandle(new TaskGetStaticDataHandler());
		AddBaseHandle(new TaskSpecialNPCEventHandler());
		AddBaseHandle(new TaskSubmitEventHandler());
		AddBaseHandle(new TaskClearWorldNpcHandler());
		AddBaseHandle(new TaskObjectMutexHandler());
		AddBaseHandle(new TaskMsgServiceHandler());
		AddBaseHandle(new TaskWaitPageRecoveryHandler());
	}

	public void OnDispose()
	{
		IsDisposed = true;
		for (int i = 0; i < m_baseHandleList.Count; i++)
		{
			m_baseHandleList.get_Item(i).OnDispose();
		}
		m_baseHandleList.Clear();
		m_baseHandleDic.Clear();
	}

	public void OnUpdate(float deltaTime)
	{
		for (int i = 0; i < m_baseHandleList.Count; i++)
		{
			m_baseHandleList.get_Item(i).OnUpdate(deltaTime);
		}
	}

	public T GetBaseHandle<T>() where T : TaskBaseHandle, new()
	{
		if (m_baseHandleDic.TryGetValue(typeof(T), out var value))
		{
			return value as T;
		}
		if (IsDisposed)
		{
			return null;
		}
		AddBaseHandle(new T());
		if (!m_baseHandleDic.TryGetValue(typeof(T), out value))
		{
			return null;
		}
		return value as T;
	}

	public T TryGetBaseHandle<T>() where T : TaskBaseHandle
	{
		if (m_baseHandleDic.TryGetValue(typeof(T), out var value))
		{
			return value as T;
		}
		return null;
	}

	private void AddBaseHandle<T>(T data) where T : TaskBaseHandle
	{
		if (data != null && !IsDisposed && !m_baseHandleDic.ContainsKey(typeof(T)))
		{
			if (!data.isInitOver)
			{
				data.TryToCreate(this);
			}
			m_baseHandleList.Add(data);
			m_baseHandleDic.set_Item(typeof(T), (TaskBaseHandle)data);
		}
	}
}
