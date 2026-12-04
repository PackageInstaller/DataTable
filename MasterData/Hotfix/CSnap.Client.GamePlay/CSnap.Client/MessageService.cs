#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.MessageService;

namespace CSnap.Client;

public class MessageService : IMessageSystem, IService
{
	private World mWorld;

	private Dictionary<uint, List<Delegate>> m_eventCBDic = new Dictionary<uint, List<Delegate>>();

	private Dictionary<uint, Dictionary<uint, List<Delegate>>> m_entityEventCBDic = new Dictionary<uint, Dictionary<uint, List<Delegate>>>();

	public EServiceType ServiceType => World.GetServiceType("MessageService");

	public void SetWorld(World world)
	{
		mWorld = world;
	}

	public bool CheckWorldValid()
	{
		if (!LevelUtils.ChecKWorldValid(mWorld))
		{
			return false;
		}
		return true;
	}

	public void Initialize()
	{
		Clear();
	}

	public void PostInitialize()
	{
	}

	public void PreShutdown()
	{
	}

	public void Shutdown()
	{
		Clear();
		mWorld = null;
	}

	public void Reset()
	{
		Clear();
		mWorld = null;
	}

	private void AddListerCallBack(uint eventID, Delegate handler, uint paramsCount = 0u)
	{
		if ((object)handler != null)
		{
			List<Delegate> value = null;
			if (!m_eventCBDic.TryGetValue(eventID, out value))
			{
				value = CollectionPool<List<Delegate>, Delegate>.Get();
				m_eventCBDic.Add(eventID, value);
			}
			if (!value.Contains(handler))
			{
				value.Add(handler);
			}
		}
	}

	private void RemoveListerCallBack(uint eventID, Delegate handler, uint paramsCount = 0u)
	{
		List<Delegate> value = null;
		if (m_eventCBDic.TryGetValue(eventID, out value))
		{
			value.Remove(handler);
			if (value.Count == 0)
			{
				m_eventCBDic.Remove(eventID);
				CollectionPool<List<Delegate>, Delegate>.Release(value);
			}
		}
	}

	private void ExecuteListerCB(uint eventID, List<Delegate> value)
	{
		if (!CheckWorldValid())
		{
			return;
		}
		List<Delegate> list = CollectionPool<List<Delegate>, Delegate>.Get();
		list.AddRange(value);
		for (int i = 0; i < list.Count; i++)
		{
			Delegate obj = list.get_Item(i);
			if ((object)obj != null && obj is Callback callback)
			{
				callback();
			}
		}
		CollectionPool<List<Delegate>, Delegate>.Release(list);
	}

	private void ExecuteListerCB<T>(uint eventID, List<Delegate> value, T arg1)
	{
		if (!CheckWorldValid())
		{
			return;
		}
		List<Delegate> list = CollectionPool<List<Delegate>, Delegate>.Get();
		list.AddRange(value);
		for (int i = 0; i < list.Count; i++)
		{
			Delegate obj = list.get_Item(i);
			if ((object)obj != null && obj is Callback<T> callback)
			{
				callback(arg1);
			}
		}
		CollectionPool<List<Delegate>, Delegate>.Release(list);
	}

	private void ExecuteListerCB<T, U>(uint eventID, List<Delegate> value, T arg1, U arg2)
	{
		if (!CheckWorldValid())
		{
			return;
		}
		List<Delegate> list = CollectionPool<List<Delegate>, Delegate>.Get();
		list.AddRange(value);
		for (int i = 0; i < list.Count; i++)
		{
			Delegate obj = list.get_Item(i);
			if ((object)obj != null && obj is Callback<T, U> callback)
			{
				callback(arg1, arg2);
			}
		}
		CollectionPool<List<Delegate>, Delegate>.Release(list);
	}

	private void ExecuteListerCB<T, U, V>(uint eventID, List<Delegate> value, T arg1, U arg2, V arg3)
	{
		if (!CheckWorldValid())
		{
			return;
		}
		List<Delegate> list = CollectionPool<List<Delegate>, Delegate>.Get();
		list.AddRange(value);
		for (int i = 0; i < list.Count; i++)
		{
			Delegate obj = list.get_Item(i);
			if ((object)obj != null && obj is Callback<T, U, V> callback)
			{
				callback(arg1, arg2, arg3);
			}
		}
		CollectionPool<List<Delegate>, Delegate>.Release(list);
	}

	private void ExecuteListerCB<T, U, V, W>(uint eventID, List<Delegate> value, T arg1, U arg2, V arg3, W arg4)
	{
		if (!CheckWorldValid())
		{
			return;
		}
		List<Delegate> list = CollectionPool<List<Delegate>, Delegate>.Get();
		list.AddRange(value);
		for (int i = 0; i < list.Count; i++)
		{
			Delegate obj = list.get_Item(i);
			if ((object)obj == null)
			{
				continue;
			}
			try
			{
				if (obj is Callback<T, U, V, W> callback)
				{
					callback(arg1, arg2, arg3, arg4);
				}
			}
			catch (Exception)
			{
			}
		}
		CollectionPool<List<Delegate>, Delegate>.Release(list);
	}

	public void AddListenerCB(uint eventID, Callback handler)
	{
		AddListerCallBack(eventID, (Delegate)(object)handler);
	}

	public void AddListenerCB<T>(uint eventID, Callback<T> handler)
	{
		AddListerCallBack(eventID, (Delegate)(object)handler, 1u);
	}

	public void AddListenerCB<T, U>(uint eventID, Callback<T, U> handler)
	{
		AddListerCallBack(eventID, (Delegate)(object)handler, 2u);
	}

	public void AddListenerCB<T, U, V>(uint eventID, Callback<T, U, V> handler)
	{
		AddListerCallBack(eventID, (Delegate)(object)handler, 3u);
	}

	public void AddListenerCB<T, U, V, W>(uint eventID, Callback<T, U, V, W> handler)
	{
		AddListerCallBack(eventID, (Delegate)(object)handler, 4u);
	}

	public void RemoveListenerCB(uint eventID, Callback handler)
	{
		RemoveListerCallBack(eventID, (Delegate)(object)handler);
	}

	public void RemoveListenerCB<T>(uint eventID, Callback<T> handler)
	{
		RemoveListerCallBack(eventID, (Delegate)(object)handler, 1u);
	}

	public void RemoveListenerCB<T, U>(uint eventID, Callback<T, U> handler)
	{
		RemoveListerCallBack(eventID, (Delegate)(object)handler, 2u);
	}

	public void RemoveListenerCB<T, U, V>(uint eventID, Callback<T, U, V> handler)
	{
		RemoveListerCallBack(eventID, (Delegate)(object)handler, 3u);
	}

	public void RemoveListenerCB<T, U, V, W>(uint eventID, Callback<T, U, V, W> handler)
	{
		RemoveListerCallBack(eventID, (Delegate)(object)handler, 4u);
	}

	public void DoBroadCast(uint eventID)
	{
		if (m_eventCBDic.TryGetValue(eventID, out var value) && value.Count > 0)
		{
			ExecuteListerCB(eventID, value);
		}
	}

	public static bool IsValidEnumValue<T>(T value) where T : Enum
	{
		return Enum.IsDefined(typeof(T), value);
	}

	public void DoBroadCast<T>(uint eventID, T arg1, bool async = false)
	{
		if (m_eventCBDic.TryGetValue(eventID, out var value) && value.Count > 0)
		{
			ExecuteListerCB(eventID, value, arg1);
		}
	}

	public void DoBroadCast<T, U>(uint eventID, T arg1, U arg2, bool async = false)
	{
		if (m_eventCBDic.TryGetValue(eventID, out var value) && value.Count > 0)
		{
			ExecuteListerCB(eventID, value, arg1, arg2);
		}
	}

	public void DoBroadCast<T, U, V>(uint eventID, T arg1, U arg2, V arg3, bool async = false)
	{
		if (m_eventCBDic.TryGetValue(eventID, out var value) && value.Count > 0)
		{
			ExecuteListerCB(eventID, value, arg1, arg2, arg3);
		}
	}

	public void DoBroadCast<T, U, V, W>(uint eventID, T arg1, U arg2, V arg3, W arg4, bool async = false)
	{
		if (m_eventCBDic.TryGetValue(eventID, out var value) && value.Count > 0)
		{
			ExecuteListerCB(eventID, value, arg1, arg2, arg3, arg4);
		}
	}

	public void DoBroadCast<T>(uint eventID, uint sourceEntityID, T args1)
	{
		DoBroadCast(eventID, args1);
		if (m_entityEventCBDic.ContainsKey(eventID) && m_entityEventCBDic.get_Item(eventID).ContainsKey(sourceEntityID) && m_entityEventCBDic.get_Item(eventID).get_Item(sourceEntityID).Count > 0)
		{
			List<Delegate> value = m_entityEventCBDic.get_Item(eventID).get_Item(sourceEntityID);
			ExecuteListerCB(eventID, value, args1);
		}
	}

	public void AddListenerCB<T>(uint eventID, uint targetEntityID, Callback<T> handler)
	{
		if (!m_entityEventCBDic.ContainsKey(eventID))
		{
			m_entityEventCBDic.Add(eventID, new Dictionary<uint, List<Delegate>>());
		}
		if (!m_entityEventCBDic.get_Item(eventID).ContainsKey(targetEntityID))
		{
			List<Delegate> value = CollectionPool<List<Delegate>, Delegate>.Get();
			m_entityEventCBDic.get_Item(eventID).Add(targetEntityID, value);
		}
		m_entityEventCBDic.get_Item(eventID).get_Item(targetEntityID).Add((Delegate)(object)handler);
	}

	public void RemoveListenerCB<T>(uint eventID, uint targetEntityID, Callback<T> handler)
	{
		if (m_entityEventCBDic.ContainsKey(eventID) && m_entityEventCBDic.get_Item(eventID).ContainsKey(targetEntityID))
		{
			List<Delegate> list = m_entityEventCBDic.get_Item(eventID).get_Item(targetEntityID);
			list.Remove((Delegate)(object)handler);
			if (list.Count == 0)
			{
				m_entityEventCBDic.get_Item(eventID).Remove(targetEntityID);
				CollectionPool<List<Delegate>, Delegate>.Release(list);
			}
		}
	}

	private void Clear()
	{
		if (m_eventCBDic != null)
		{
			foreach (KeyValuePair<uint, List<Delegate>> item in m_eventCBDic)
			{
				CollectionPool<List<Delegate>, Delegate>.Release(item.Value);
			}
			m_eventCBDic.Clear();
		}
		if (m_entityEventCBDic != null)
		{
			foreach (KeyValuePair<uint, Dictionary<uint, List<Delegate>>> item2 in m_entityEventCBDic)
			{
				foreach (KeyValuePair<uint, List<Delegate>> item3 in item2.Value)
				{
					CollectionPool<List<Delegate>, Delegate>.Release(item3.Value);
				}
			}
			m_entityEventCBDic.Clear();
		}
		Log.Publish("[MessageService]:Clear All");
	}
}
