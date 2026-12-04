using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIMsgDispatcher : IUIGlobalEventController, IReusableClass
{
	private readonly Dictionary<MsgEventType, Delegate> bindEvent = new Dictionary<MsgEventType, Delegate>(4);

	public uint MaxStore => 50u;

	public void OnReset()
	{
		Clear();
	}

	public void Put2Pool()
	{
		ClassPool.PutAutoType(this);
	}

	public static IUIGlobalEventController NewFromPool()
	{
		return ClassPool.Get<UIMsgDispatcher>();
	}

	public void AddListener(MsgEventType eventType, MsgDispatcher.Callback callback)
	{
		MsgDispatcher.AddListener(eventType, callback);
		bindEvent.TryAdd(eventType, null);
		bindEvent.set_Item(eventType, Delegate.Combine(bindEvent.get_Item(eventType), callback));
	}

	public void AddListener<T>(MsgEventType eventType, MsgDispatcher.Callback<T> callback)
	{
		MsgDispatcher.AddListener(eventType, callback);
		bindEvent.TryAdd(eventType, null);
		bindEvent.set_Item(eventType, Delegate.Combine(bindEvent.get_Item(eventType), callback));
	}

	public void AddListener<T1, T2>(MsgEventType eventType, MsgDispatcher.Callback<T1, T2> callback)
	{
		MsgDispatcher.AddListener(eventType, callback);
		bindEvent.TryAdd(eventType, null);
		bindEvent.set_Item(eventType, Delegate.Combine(bindEvent.get_Item(eventType), callback));
	}

	public void AddListener<T1, T2, T3>(MsgEventType eventType, MsgDispatcher.Callback<T1, T2, T3> callback)
	{
		MsgDispatcher.AddListener(eventType, callback);
		bindEvent.TryAdd(eventType, null);
		bindEvent.set_Item(eventType, Delegate.Combine(bindEvent.get_Item(eventType), callback));
	}

	public void AddListener<T1, T2, T3, T4>(MsgEventType eventType, MsgDispatcher.Callback<T1, T2, T3, T4> callback)
	{
		MsgDispatcher.AddListener(eventType, callback);
		bindEvent.TryAdd(eventType, null);
		bindEvent.set_Item(eventType, Delegate.Combine(bindEvent.get_Item(eventType), callback));
	}

	private void RemoveListener()
	{
		foreach (KeyValuePair<MsgEventType, Delegate> item in bindEvent)
		{
			MsgDispatcher.RemoveDelegate((int)item.Key, item.Value);
		}
		bindEvent.Clear();
	}

	public void Clear()
	{
		RemoveListener();
	}
}
