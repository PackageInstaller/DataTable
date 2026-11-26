using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;

namespace Azur.Gameplay.ActWait;

public class ActWaitCacheHandle : ActWaitHandleBase
{
	private Dictionary<Type, QueueMatrix<ActWaitGroupData>> m_DataList;

	private Dictionary<Type, QueueMatrix<ActWaitQueEnd>> m_EndDataList;

	private int m_DeleteNum = 5;

	public override void OnCreate()
	{
		base.OnCreate();
		m_DataList = new Dictionary<Type, QueueMatrix<ActWaitGroupData>>();
		m_EndDataList = new Dictionary<Type, QueueMatrix<ActWaitQueEnd>>();
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		m_EndDataList.Clear();
		m_DataList.Clear();
	}

	public T Create<T>() where T : ActWaitGroupData, new()
	{
		if (m_DataList == null)
		{
			return null;
		}
		if (m_DataList.ContainsKey(typeof(T)) && m_DataList.get_Item(typeof(T)).Count > 0)
		{
			return m_DataList.get_Item(typeof(T)).Dequeue() as T;
		}
		return new T();
	}

	public void OnCacheData(ActWaitGroupData data)
	{
		if (data != null)
		{
			Type objectType = data.GetObjectType();
			if (m_DataList.ContainsKey(objectType))
			{
				m_DataList.get_Item(objectType).Enqueue(data);
				return;
			}
			m_DataList.set_Item(objectType, new QueueMatrix<ActWaitGroupData>());
			m_DataList.get_Item(objectType).Enqueue(data);
		}
	}

	public T CreateEndData<T>() where T : ActWaitQueEnd, new()
	{
		return new T();
	}
}
