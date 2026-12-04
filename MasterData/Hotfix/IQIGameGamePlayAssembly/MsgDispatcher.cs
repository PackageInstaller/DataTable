using System;
using System.Collections.Generic;

public static class MsgDispatcher
{
	public delegate void Callback();

	public delegate void Callback<T>(T arg1);

	public delegate void Callback<T, U>(T arg1, U arg2);

	public delegate void Callback<T, U, V>(T arg1, U arg2, V arg3);

	public delegate void Callback<T, U, V, W>(T arg1, U arg2, V arg3, W arg4);

	public delegate void Callback<T, U, V, W, X>(T arg1, U arg2, V arg3, W arg4, X arg5);

	public delegate void Callback<T, U, V, W, X, Y>(T arg1, U arg2, V arg3, W arg4, X arg5, Y arg6);

	public delegate void Callback<T, U, V, W, X, Y, Z>(T arg1, U arg2, V arg3, W arg4, X arg5, Y arg6, Z arg7);

	public delegate void Callback<T, U, V, W, X, Y, Z, FINAL>(T arg1, U arg2, V arg3, W arg4, X arg5, Y arg6, Z arg7, FINAL arg8);

	public class BroadcastException : Exception
	{
		public BroadcastException(string msg)
			: base(msg)
		{
		}
	}

	public class ListenerException : Exception
	{
		public ListenerException(string msg)
			: base(msg)
		{
		}
	}

	public static Dictionary<int, Delegate> eventTable = new Dictionary<int, Delegate>();

	public static List<int> permanentMessages = new List<int>();

	private static void MarkAsPermanent(int eventType)
	{
		if (!permanentMessages.Contains(eventType))
		{
			permanentMessages.Add(eventType);
		}
	}

	public static void MarkAsPermanent(MsgEventType eventType)
	{
		MarkAsPermanent((int)eventType);
	}

	public static void Cleanup()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, Delegate> item in eventTable)
		{
			bool flag = false;
			foreach (int permanentMessage in permanentMessages)
			{
				if (item.Key == permanentMessage)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(item.Key);
			}
		}
		foreach (int item2 in list)
		{
			eventTable.Remove(item2);
		}
	}

	public static void PrintEventTable()
	{
		foreach (KeyValuePair<int, Delegate> item in eventTable)
		{
			_ = item;
		}
	}

	private static void OnListenerAdding(int eventType, Delegate listenerBeingAdded)
	{
		if (!eventTable.ContainsKey(eventType))
		{
			eventTable.Add(eventType, null);
		}
		Delegate obj = eventTable.get_Item(eventType);
		if ((object)obj != null && obj.GetType() != listenerBeingAdded.GetType())
		{
			throw new ListenerException($"注册侦听时，同一个事件【Type = {eventType}】注册了多个侦听，且Handler的类型不一致（一般是参数不一致）。");
		}
	}

	private static void OnListenerRemoved(int eventType)
	{
		if (eventTable.ContainsKey(eventType) && (object)eventTable.get_Item(eventType) == null)
		{
			eventTable.Remove(eventType);
		}
	}

	private static void OnBroadcasting(int eventType)
	{
	}

	private static BroadcastException CreateBroadcastSignatureException(int eventType)
	{
		return new BroadcastException($"派发消息 \"{eventType}\" 错误：事件处理函数参数类型和事件规定不匹配。");
	}

	private static void AddListener(int eventType, Callback handler)
	{
		OnListenerAdding(eventType, handler);
		eventTable.set_Item(eventType, (Delegate)(Callback)Delegate.Remove((Callback)eventTable.get_Item(eventType), handler));
		eventTable.set_Item(eventType, (Delegate)(Callback)Delegate.Combine((Callback)eventTable.get_Item(eventType), handler));
	}

	private static void AddListener<T>(int eventType, Callback<T> handler)
	{
		OnListenerAdding(eventType, handler);
		eventTable.set_Item(eventType, (Delegate)(Callback<T>)Delegate.Remove((Callback<T>)eventTable.get_Item(eventType), handler));
		eventTable.set_Item(eventType, (Delegate)(Callback<T>)Delegate.Combine((Callback<T>)eventTable.get_Item(eventType), handler));
	}

	private static void AddListener<T, U>(int eventType, Callback<T, U> handler)
	{
		OnListenerAdding(eventType, handler);
		eventTable.set_Item(eventType, (Delegate)(Callback<T, U>)Delegate.Remove((Callback<T, U>)eventTable.get_Item(eventType), handler));
		eventTable.set_Item(eventType, (Delegate)(Callback<T, U>)Delegate.Combine((Callback<T, U>)eventTable.get_Item(eventType), handler));
	}

	private static void AddListener<T, U, V>(int eventType, Callback<T, U, V> handler)
	{
		OnListenerAdding(eventType, handler);
		eventTable.set_Item(eventType, (Delegate)(Callback<T, U, V>)Delegate.Remove((Callback<T, U, V>)eventTable.get_Item(eventType), handler));
		eventTable.set_Item(eventType, (Delegate)(Callback<T, U, V>)Delegate.Combine((Callback<T, U, V>)eventTable.get_Item(eventType), handler));
	}

	private static void AddListener<T, U, V, W>(int eventType, Callback<T, U, V, W> handler)
	{
		OnListenerAdding(eventType, handler);
		eventTable.set_Item(eventType, (Delegate)(Callback<T, U, V, W>)Delegate.Remove((Callback<T, U, V, W>)eventTable.get_Item(eventType), handler));
		eventTable.set_Item(eventType, (Delegate)(Callback<T, U, V, W>)Delegate.Combine((Callback<T, U, V, W>)eventTable.get_Item(eventType), handler));
	}

	private static void AddListener<T, U, V, W, X>(int eventType, Callback<T, U, V, W, X> handler)
	{
		OnListenerAdding(eventType, handler);
		eventTable.set_Item(eventType, (Delegate)(Callback<T, U, V, W, X>)Delegate.Remove((Callback<T, U, V, W, X>)eventTable.get_Item(eventType), handler));
		eventTable.set_Item(eventType, (Delegate)(Callback<T, U, V, W, X>)Delegate.Combine((Callback<T, U, V, W, X>)eventTable.get_Item(eventType), handler));
	}

	private static void AddListener<T, U, V, W, X, Y>(int eventType, Callback<T, U, V, W, X, Y> handler)
	{
		OnListenerAdding(eventType, handler);
		eventTable.set_Item(eventType, (Delegate)(Callback<T, U, V, W, X, Y>)Delegate.Remove((Callback<T, U, V, W, X, Y>)eventTable.get_Item(eventType), handler));
		eventTable.set_Item(eventType, (Delegate)(Callback<T, U, V, W, X, Y>)Delegate.Combine((Callback<T, U, V, W, X, Y>)eventTable.get_Item(eventType), handler));
	}

	private static void AddListener<T, U, V, W, X, Y, Z>(int eventType, Callback<T, U, V, W, X, Y, Z> handler)
	{
		OnListenerAdding(eventType, handler);
		eventTable.set_Item(eventType, (Delegate)(Callback<T, U, V, W, X, Y, Z>)Delegate.Remove((Callback<T, U, V, W, X, Y, Z>)eventTable.get_Item(eventType), handler));
		eventTable.set_Item(eventType, (Delegate)(Callback<T, U, V, W, X, Y, Z>)Delegate.Combine((Callback<T, U, V, W, X, Y, Z>)eventTable.get_Item(eventType), handler));
	}

	private static void AddListener<T, U, V, W, X, Y, Z, FINAL>(int eventType, Callback<T, U, V, W, X, Y, Z, FINAL> handler)
	{
		OnListenerAdding(eventType, handler);
		eventTable.set_Item(eventType, (Delegate)(Callback<T, U, V, W, X, Y, Z, FINAL>)Delegate.Remove((Callback<T, U, V, W, X, Y, Z, FINAL>)eventTable.get_Item(eventType), handler));
		eventTable.set_Item(eventType, (Delegate)(Callback<T, U, V, W, X, Y, Z, FINAL>)Delegate.Combine((Callback<T, U, V, W, X, Y, Z, FINAL>)eventTable.get_Item(eventType), handler));
	}

	public static void AddListener(MsgEventType eventType, Callback handler)
	{
		AddListener((int)eventType, handler);
	}

	public static void AddListener<T>(MsgEventType eventType, Callback<T> handler)
	{
		AddListener((int)eventType, handler);
	}

	public static void AddListener<T, U>(MsgEventType eventType, Callback<T, U> handler)
	{
		AddListener((int)eventType, handler);
	}

	public static void AddListener<T, U, V>(MsgEventType eventType, Callback<T, U, V> handler)
	{
		AddListener((int)eventType, handler);
	}

	public static void AddListener<T, U, V, W>(MsgEventType eventType, Callback<T, U, V, W> handler)
	{
		AddListener((int)eventType, handler);
	}

	public static void AddListener<T, U, V, W, X>(MsgEventType eventType, Callback<T, U, V, W, X> handler)
	{
		AddListener((int)eventType, handler);
	}

	public static void AddListener<T, U, V, W, X, Y>(MsgEventType eventType, Callback<T, U, V, W, X, Y> handler)
	{
		AddListener((int)eventType, handler);
	}

	public static void AddListener<T, U, V, W, X, Y, Z>(MsgEventType eventType, Callback<T, U, V, W, X, Y, Z> handler)
	{
		AddListener((int)eventType, handler);
	}

	public static void AddListener<T, U, V, W, X, Y, Z, FINAL>(MsgEventType eventType, Callback<T, U, V, W, X, Y, Z, FINAL> handler)
	{
		AddListener((int)eventType, handler);
	}

	private static void RemoveListener(int eventType, Callback handler)
	{
		if (eventTable.ContainsKey(eventType))
		{
			eventTable.set_Item(eventType, (Delegate)(Callback)Delegate.Remove((Callback)eventTable.get_Item(eventType), handler));
		}
		OnListenerRemoved(eventType);
	}

	private static void RemoveListener<T>(int eventType, Callback<T> handler)
	{
		if (eventTable.ContainsKey(eventType))
		{
			eventTable.set_Item(eventType, (Delegate)(Callback<T>)Delegate.Remove((Callback<T>)eventTable.get_Item(eventType), handler));
		}
		OnListenerRemoved(eventType);
	}

	private static void RemoveListener<T, U>(int eventType, Callback<T, U> handler)
	{
		if (eventTable.ContainsKey(eventType))
		{
			eventTable.set_Item(eventType, (Delegate)(Callback<T, U>)Delegate.Remove((Callback<T, U>)eventTable.get_Item(eventType), handler));
		}
		OnListenerRemoved(eventType);
	}

	private static void RemoveListener<T, U, V>(int eventType, Callback<T, U, V> handler)
	{
		if (eventTable.ContainsKey(eventType))
		{
			eventTable.set_Item(eventType, (Delegate)(Callback<T, U, V>)Delegate.Remove((Callback<T, U, V>)eventTable.get_Item(eventType), handler));
		}
		OnListenerRemoved(eventType);
	}

	private static void RemoveListener<T, U, V, W>(int eventType, Callback<T, U, V, W> handler)
	{
		if (eventTable.ContainsKey(eventType))
		{
			eventTable.set_Item(eventType, (Delegate)(Callback<T, U, V, W>)Delegate.Remove((Callback<T, U, V, W>)eventTable.get_Item(eventType), handler));
		}
		OnListenerRemoved(eventType);
	}

	private static void RemoveListener<T, U, V, W, X>(int eventType, Callback<T, U, V, W, X> handler)
	{
		if (eventTable.ContainsKey(eventType))
		{
			eventTable.set_Item(eventType, (Delegate)(Callback<T, U, V, W, X>)Delegate.Remove((Callback<T, U, V, W, X>)eventTable.get_Item(eventType), handler));
		}
		OnListenerRemoved(eventType);
	}

	private static void RemoveListener<T, U, V, W, X, Y>(int eventType, Callback<T, U, V, W, X, Y> handler)
	{
		if (eventTable.ContainsKey(eventType))
		{
			eventTable.set_Item(eventType, (Delegate)(Callback<T, U, V, W, X, Y>)Delegate.Remove((Callback<T, U, V, W, X, Y>)eventTable.get_Item(eventType), handler));
		}
		OnListenerRemoved(eventType);
	}

	private static void RemoveListener<T, U, V, W, X, Y, Z>(int eventType, Callback<T, U, V, W, X, Y, Z> handler)
	{
		if (eventTable.ContainsKey(eventType))
		{
			eventTable.set_Item(eventType, (Delegate)(Callback<T, U, V, W, X, Y, Z>)Delegate.Remove((Callback<T, U, V, W, X, Y, Z>)eventTable.get_Item(eventType), handler));
		}
		OnListenerRemoved(eventType);
	}

	private static void RemoveListener<T, U, V, W, X, Y, Z, FINAL>(int eventType, Callback<T, U, V, W, X, Y, Z, FINAL> handler)
	{
		if (eventTable.ContainsKey(eventType))
		{
			eventTable.set_Item(eventType, (Delegate)(Callback<T, U, V, W, X, Y, Z, FINAL>)Delegate.Remove((Callback<T, U, V, W, X, Y, Z, FINAL>)eventTable.get_Item(eventType), handler));
		}
		OnListenerRemoved(eventType);
	}

	public static void RemoveDelegate(int eventType, Delegate handler)
	{
		if (eventTable.ContainsKey(eventType))
		{
			eventTable.set_Item(eventType, Delegate.Remove(eventTable.get_Item(eventType), handler));
		}
		OnListenerRemoved(eventType);
	}

	public static void RemoveListener(MsgEventType eventType, Callback handler)
	{
		RemoveListener((int)eventType, handler);
	}

	public static void RemoveListener<T>(MsgEventType eventType, Callback<T> handler)
	{
		RemoveListener((int)eventType, handler);
	}

	public static void RemoveListener<T, U>(MsgEventType eventType, Callback<T, U> handler)
	{
		RemoveListener((int)eventType, handler);
	}

	public static void RemoveListener<T, U, V>(MsgEventType eventType, Callback<T, U, V> handler)
	{
		RemoveListener((int)eventType, handler);
	}

	public static void RemoveListener<T, U, V, W>(MsgEventType eventType, Callback<T, U, V, W> handler)
	{
		RemoveListener((int)eventType, handler);
	}

	public static void RemoveListener<T, U, V, W, X>(MsgEventType eventType, Callback<T, U, V, W, X> handler)
	{
		RemoveListener((int)eventType, handler);
	}

	public static void RemoveListener<T, U, V, W, X, Y>(MsgEventType eventType, Callback<T, U, V, W, X, Y> handler)
	{
		RemoveListener((int)eventType, handler);
	}

	public static void RemoveListener<T, U, V, W, X, Y, Z>(MsgEventType eventType, Callback<T, U, V, W, X, Y, Z> handler)
	{
		RemoveListener((int)eventType, handler);
	}

	public static void RemoveListener<T, U, V, W, X, Y, Z, FINAL>(MsgEventType eventType, Callback<T, U, V, W, X, Y, Z, FINAL> handler)
	{
		RemoveListener((int)eventType, handler);
	}

	private static void Broadcast(int eventType)
	{
		OnBroadcasting(eventType);
		if (eventTable.TryGetValue(eventType, out var value))
		{
			if (!(value is Callback callback))
			{
				throw CreateBroadcastSignatureException(eventType);
			}
			callback();
		}
	}

	private static void Broadcast<T>(int eventType, T arg1)
	{
		OnBroadcasting(eventType);
		if (eventTable.TryGetValue(eventType, out var value))
		{
			if (!(value is Callback<T> callback))
			{
				throw CreateBroadcastSignatureException(eventType);
			}
			callback(arg1);
		}
	}

	private static void Broadcast<T, U>(int eventType, T arg1, U arg2)
	{
		OnBroadcasting(eventType);
		if (eventTable.TryGetValue(eventType, out var value))
		{
			if (!(value is Callback<T, U> callback))
			{
				throw CreateBroadcastSignatureException(eventType);
			}
			callback(arg1, arg2);
		}
	}

	private static void Broadcast<T, U, V>(int eventType, T arg1, U arg2, V arg3)
	{
		OnBroadcasting(eventType);
		if (eventTable.TryGetValue(eventType, out var value))
		{
			if (!(value is Callback<T, U, V> callback))
			{
				throw CreateBroadcastSignatureException(eventType);
			}
			callback(arg1, arg2, arg3);
		}
	}

	private static void Broadcast<T, U, V, W>(int eventType, T arg1, U arg2, V arg3, W arg4)
	{
		OnBroadcasting(eventType);
		if (eventTable.TryGetValue(eventType, out var value))
		{
			if (!(value is Callback<T, U, V, W> callback))
			{
				throw CreateBroadcastSignatureException(eventType);
			}
			callback(arg1, arg2, arg3, arg4);
		}
	}

	private static void Broadcast<T, U, V, W, X>(int eventType, T arg1, U arg2, V arg3, W arg4, X arg5)
	{
		OnBroadcasting(eventType);
		if (eventTable.TryGetValue(eventType, out var value))
		{
			if (!(value is Callback<T, U, V, W, X> callback))
			{
				throw CreateBroadcastSignatureException(eventType);
			}
			callback(arg1, arg2, arg3, arg4, arg5);
		}
	}

	private static void Broadcast<T, U, V, W, X, Y>(int eventType, T arg1, U arg2, V arg3, W arg4, X arg5, Y arg6)
	{
		OnBroadcasting(eventType);
		if (eventTable.TryGetValue(eventType, out var value))
		{
			if (!(value is Callback<T, U, V, W, X, Y> callback))
			{
				throw CreateBroadcastSignatureException(eventType);
			}
			callback(arg1, arg2, arg3, arg4, arg5, arg6);
		}
	}

	private static void Broadcast<T, U, V, W, X, Y, Z>(int eventType, T arg1, U arg2, V arg3, W arg4, X arg5, Y arg6, Z arg7)
	{
		OnBroadcasting(eventType);
		if (eventTable.TryGetValue(eventType, out var value))
		{
			if (!(value is Callback<T, U, V, W, X, Y, Z> callback))
			{
				throw CreateBroadcastSignatureException(eventType);
			}
			callback(arg1, arg2, arg3, arg4, arg5, arg6, arg7);
		}
	}

	private static void Broadcast<T, U, V, W, X, Y, Z, FINAL>(int eventType, T arg1, U arg2, V arg3, W arg4, X arg5, Y arg6, Z arg7, FINAL arg8)
	{
		OnBroadcasting(eventType);
		if (eventTable.TryGetValue(eventType, out var value))
		{
			if (!(value is Callback<T, U, V, W, X, Y, Z, FINAL> callback))
			{
				throw CreateBroadcastSignatureException(eventType);
			}
			callback(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
		}
	}

	public static void Broadcast(MsgEventType eventType)
	{
		Broadcast((int)eventType);
	}

	public static void Broadcast<T>(MsgEventType eventType, T arg1)
	{
		Broadcast((int)eventType, arg1);
	}

	public static void Broadcast<T, U>(MsgEventType eventType, T arg1, U arg2)
	{
		Broadcast((int)eventType, arg1, arg2);
	}

	public static void Broadcast<T, U, V>(MsgEventType eventType, T arg1, U arg2, V arg3)
	{
		Broadcast((int)eventType, arg1, arg2, arg3);
	}

	public static void Broadcast<T, U, V, W>(MsgEventType eventType, T arg1, U arg2, V arg3, W arg4)
	{
		Broadcast((int)eventType, arg1, arg2, arg3, arg4);
	}

	public static void Broadcast<T, U, V, W, X>(MsgEventType eventType, T arg1, U arg2, V arg3, W arg4, X arg5)
	{
		Broadcast((int)eventType, arg1, arg2, arg3, arg4, arg5);
	}

	public static void Broadcast<T, U, V, W, X, Y>(MsgEventType eventType, T arg1, U arg2, V arg3, W arg4, X arg5, Y arg6)
	{
		Broadcast((int)eventType, arg1, arg2, arg3, arg4, arg5, arg6);
	}

	public static void Broadcast<T, U, V, W, X, Y, Z>(MsgEventType eventType, T arg1, U arg2, V arg3, W arg4, X arg5, Y arg6, Z arg7)
	{
		Broadcast((int)eventType, arg1, arg2, arg3, arg4, arg5, arg6, arg7);
	}

	public static void Broadcast<T, U, V, W, X, Y, Z, FINAL>(MsgEventType eventType, T arg1, U arg2, V arg3, W arg4, X arg5, Y arg6, Z arg7, FINAL arg8)
	{
		Broadcast((int)eventType, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
	}
}
