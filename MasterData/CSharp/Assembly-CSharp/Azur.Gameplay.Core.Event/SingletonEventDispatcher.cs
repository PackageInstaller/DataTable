using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;

namespace Azur.Gameplay.Core.Event;

public class SingletonEventDispatcher<T> : IEventDispatcher<T> where T : Enum
{
	private class CallBack : ICacheAble
	{
		public int pri;

		public IEventDispatcher<T>.Listener cb;

		public bool cacheFlag { get; set; }

		public CallBack Init(int p, IEventDispatcher<T>.Listener c)
		{
			pri = p;
			cb = c;
			return this;
		}

		public void Reset2Cache()
		{
			pri = 0;
			cb = null;
		}
	}

	private Dictionary<T, List<CallBack>> m_EventDict;

	private Dictionary<T, List<IEventDispatcher<T>.Listener>> m_WaitRemoveEventDict;

	private HashSet<T> m_DispatchingEventIDSet;

	private CommonPool<CallBack> m_CallBackPool;

	public int rid;

	public SingletonEventDispatcher()
	{
		OnCreate();
	}

	private void OnCreate()
	{
		m_EventDict = new Dictionary<T, List<CallBack>>();
		m_WaitRemoveEventDict = new Dictionary<T, List<IEventDispatcher<T>.Listener>>();
		m_DispatchingEventIDSet = new HashSet<T>();
		m_CallBackPool = CommonPool<CallBack>.CreateInstance();
	}

	public void RegisterEvent(T eventEnum, IEventDispatcher<T>.Listener listener)
	{
		Listen(eventEnum, listener);
	}

	private void Listen(T eventEnum, IEventDispatcher<T>.Listener listener, int pri = 0)
	{
		if (!m_EventDict.TryGetValue(eventEnum, out var value))
		{
			value = new List<CallBack>();
			m_EventDict.Add(eventEnum, value);
		}
		for (int num = value.Count - 1; num >= 0; num--)
		{
			if (value.get_Item(num).cb == listener)
			{
				return;
			}
		}
		CallBack item = m_CallBackPool.Get().Init(pri, listener);
		for (int i = 0; i < value.Count; i++)
		{
			if (pri < value.get_Item(i).pri)
			{
				value.Insert(i, item);
				return;
			}
		}
		value.Add(item);
	}

	public void UnregisterEvent(T eventEnum, IEventDispatcher<T>.Listener listener)
	{
		Cancel(eventEnum, listener);
	}

	private void Cancel(T eventEnum, IEventDispatcher<T>.Listener listener)
	{
		if (!m_EventDict.TryGetValue(eventEnum, out var value))
		{
			return;
		}
		if (m_DispatchingEventIDSet.Contains(eventEnum))
		{
			if (!m_WaitRemoveEventDict.TryGetValue(eventEnum, out var value2))
			{
				value2 = new List<IEventDispatcher<T>.Listener>();
				m_WaitRemoveEventDict.Add(eventEnum, value2);
			}
			value2.Add(listener);
			return;
		}
		for (int num = value.Count - 1; num >= 0; num--)
		{
			if (value.get_Item(num).cb == listener)
			{
				value.get_Item(num).Reset2Cache();
				m_CallBackPool.Recycle(value.get_Item(num));
				value.RemoveAt(num);
				break;
			}
		}
	}

	public void ClearEvents()
	{
		Dispose();
	}

	public void DispatchEvent(T eventEnum, VarList varList = null)
	{
		Dispatch(eventEnum, varList);
	}

	private void Dispatch(T eventEnum, VarList varList = null)
	{
		if (!m_EventDict.TryGetValue(eventEnum, out var value))
		{
			return;
		}
		m_DispatchingEventIDSet.Add(eventEnum);
		for (int i = 0; i < value.Count; i++)
		{
			value.get_Item(i).cb?.Invoke(eventEnum, varList);
		}
		m_DispatchingEventIDSet.Remove(eventEnum);
		if (m_WaitRemoveEventDict.TryGetValue(eventEnum, out var value2))
		{
			for (int j = 0; j < value2.Count; j++)
			{
				Cancel(eventEnum, value2.get_Item(j));
			}
			value2.Clear();
		}
	}

	public void Dispose()
	{
		rid = 0;
		m_EventDict?.Clear();
		m_WaitRemoveEventDict?.Clear();
		m_DispatchingEventIDSet?.Clear();
		m_EventDict = null;
		m_WaitRemoveEventDict = null;
		m_DispatchingEventIDSet = null;
		m_CallBackPool = null;
	}
}
