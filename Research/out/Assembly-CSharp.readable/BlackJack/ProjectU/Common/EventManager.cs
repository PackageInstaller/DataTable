using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class EventManager : Singleton<EventManager>
{
	private Dictionary<int, Delegate> _0024AyA = new Dictionary<int, Delegate>();

	protected override void UnInit()
	{
		_0024AyA.Clear();
	}

	public void _0024wob(EventID p1, Action p2)
	{
		if (_0024DOb(p1, p2))
		{
			_0024AyA.set_Item((int)p1, (Delegate)(Action)Delegate.Combine((Action)_0024AyA.get_Item((int)p1), p2));
		}
	}

	public void _0024Wob<T1>(EventID p1, Action<T1> p2)
	{
		if (_0024DOb(p1, p2))
		{
			_0024AyA.set_Item((int)p1, (Delegate)(Action<T1>)Delegate.Combine((Action<T1>)_0024AyA.get_Item((int)p1), p2));
		}
	}

	public void _0024xob<T1, T2>(EventID p1, Action<T1, T2> p2)
	{
		if (_0024DOb(p1, p2))
		{
			_0024AyA.set_Item((int)p1, (Delegate)(Action<T1, T2>)Delegate.Combine((Action<T1, T2>)_0024AyA.get_Item((int)p1), p2));
		}
	}

	public void _0024Xob<T1, T2, T3>(EventID p1, Action<T1, T2, T3> p2)
	{
		if (_0024DOb(p1, p2))
		{
			_0024AyA.set_Item((int)p1, (Delegate)(Action<T1, T2, T3>)Delegate.Combine((Action<T1, T2, T3>)_0024AyA.get_Item((int)p1), p2));
		}
	}

	public void _0024yob<T1, T2, T3, T4>(EventID p1, Action<T1, T2, T3, T4> p2)
	{
		if (_0024DOb(p1, p2))
		{
			_0024AyA.set_Item((int)p1, (Delegate)(Action<T1, T2, T3, T4>)Delegate.Combine((Action<T1, T2, T3, T4>)_0024AyA.get_Item((int)p1), p2));
		}
	}

	public void _0024Yob(EventID p1, Action p2)
	{
		if (_0024EOb(p1, p2))
		{
			_0024AyA.set_Item((int)p1, (Delegate)(Action)Delegate.Remove((Action)_0024AyA.get_Item((int)p1), p2));
		}
	}

	public void _0024zob<T1>(EventID p1, Action<T1> p2)
	{
		if (_0024EOb(p1, p2))
		{
			_0024AyA.set_Item((int)p1, (Delegate)(Action<T1>)Delegate.Remove((Action<T1>)_0024AyA.get_Item((int)p1), p2));
		}
	}

	public void _0024Zob<T1, T2>(EventID p1, Action<T1, T2> p2)
	{
		if (_0024EOb(p1, p2))
		{
			_0024AyA.set_Item((int)p1, (Delegate)(Action<T1, T2>)Delegate.Remove((Action<T1, T2>)_0024AyA.get_Item((int)p1), p2));
		}
	}

	public void _0024aOb<T1, T2, T3>(EventID p1, Action<T1, T2, T3> p2)
	{
		if (_0024EOb(p1, p2))
		{
			_0024AyA.set_Item((int)p1, (Delegate)(Action<T1, T2, T3>)Delegate.Remove((Action<T1, T2, T3>)_0024AyA.get_Item((int)p1), p2));
		}
	}

	public void _0024AOb<T1, T2, T3, T4>(EventID p1, Action<T1, T2, T3, T4> p2)
	{
		if (_0024EOb(p1, p2))
		{
			_0024AyA.set_Item((int)p1, (Delegate)(Action<T1, T2, T3, T4>)Delegate.Remove((Action<T1, T2, T3, T4>)_0024AyA.get_Item((int)p1), p2));
		}
	}

	public void _0024bOb(EventID p1)
	{
		if (p1 == EventID.None || !_0024AyA.TryGetValue((int)p1, out var value))
		{
			return;
		}
		if (value is Action action)
		{
			if (value.Target == null)
			{
				Delegate[] invocationList = value.GetInvocationList();
				if (invocationList.GetLength(0) > 1)
				{
					Type declaringType = value.Method.DeclaringType;
					Delegate[] array = invocationList;
					foreach (Delegate obj in array)
					{
						if (obj.Method.DeclaringType == declaringType && obj.Target == null)
						{
							UnityEngine.Debug.LogWarning("[EventManager] Target is null ! " + value.ToString());
							return;
						}
					}
				}
			}
			action();
		}
		else if ((object)value != null)
		{
			UnityEngine.Debug.LogWarning("EventId: " + p1.ToString() + ", " + value.GetType()?.ToString() + " void");
		}
	}

	public void _0024BOb<T1>(EventID p1, T1 p2)
	{
		if (p1 == EventID.None || !_0024AyA.TryGetValue((int)p1, out var value))
		{
			return;
		}
		if (value is Action<T1> action)
		{
			if (value.Target == null)
			{
				Delegate[] invocationList = value.GetInvocationList();
				if (invocationList.GetLength(0) > 1)
				{
					Type declaringType = value.Method.DeclaringType;
					Delegate[] array = invocationList;
					foreach (Delegate obj in array)
					{
						if (obj.Method.DeclaringType == declaringType && obj.Target == null)
						{
							UnityEngine.Debug.LogWarning("[EventManager] Target is null ! " + value.ToString());
						}
					}
				}
			}
			action(p2);
		}
		else if ((object)value != null)
		{
			UnityEngine.Debug.LogWarning("EventId: " + p1.ToString() + ", " + value.GetType()?.ToString() + " " + typeof(T1));
		}
	}

	public void _0024cOb<T1, T2>(EventID p1, T1 p2, T2 p3)
	{
		if (p1 == EventID.None || !_0024AyA.TryGetValue((int)p1, out var value))
		{
			return;
		}
		if (value is Action<T1, T2> action)
		{
			if (value.Target == null)
			{
				Delegate[] invocationList = value.GetInvocationList();
				if (invocationList.GetLength(0) > 1)
				{
					Type declaringType = value.Method.DeclaringType;
					Delegate[] array = invocationList;
					foreach (Delegate obj in array)
					{
						if (obj.Method.DeclaringType == declaringType && obj.Target == null)
						{
							UnityEngine.Debug.LogWarning("[EventManager] Target is null ! " + value.ToString());
							return;
						}
					}
				}
			}
			action(p2, p3);
		}
		else if ((object)value != null)
		{
			UnityEngine.Debug.LogWarning("EventId: " + p1.ToString() + ", " + value.GetType()?.ToString() + " " + typeof(T1)?.ToString() + " " + typeof(T2));
		}
	}

	public void _0024COb<T1, T2, T3>(EventID p1, T1 p2, T2 p3, T3 p4)
	{
		if (p1 == EventID.None || !_0024AyA.TryGetValue((int)p1, out var value))
		{
			return;
		}
		if (value is Action<T1, T2, T3> action)
		{
			if (value.Target == null)
			{
				Delegate[] invocationList = value.GetInvocationList();
				if (invocationList.GetLength(0) > 1)
				{
					Type declaringType = value.Method.DeclaringType;
					Delegate[] array = invocationList;
					foreach (Delegate obj in array)
					{
						if (obj.Method.DeclaringType == declaringType && obj.Target == null)
						{
							UnityEngine.Debug.LogWarning("[EventManager] Target is null ! " + value.ToString());
							return;
						}
					}
				}
			}
			action(p2, p3, p4);
		}
		else if ((object)value != null)
		{
			UnityEngine.Debug.LogWarning("EventId: " + p1.ToString() + ", " + value.GetType()?.ToString() + " " + typeof(T1)?.ToString() + " " + typeof(T2)?.ToString() + " " + typeof(T3));
		}
	}

	public void _0024dOb<T1, T2, T3, T4>(EventID p1, T1 p2, T2 p3, T3 p4, T4 p5)
	{
		if (p1 == EventID.None || !_0024AyA.TryGetValue((int)p1, out var value))
		{
			return;
		}
		if (value is Action<T1, T2, T3, T4> action)
		{
			if (value.Target == null)
			{
				Delegate[] invocationList = value.GetInvocationList();
				if (invocationList.GetLength(0) > 1)
				{
					Type declaringType = value.Method.DeclaringType;
					Delegate[] array = invocationList;
					foreach (Delegate obj in array)
					{
						if (obj.Method.DeclaringType == declaringType && obj.Target == null)
						{
							UnityEngine.Debug.LogWarning("[EventManager] Target is null ! " + value.ToString());
							return;
						}
					}
				}
			}
			action(p2, p3, p4, p5);
		}
		else if ((object)value != null)
		{
			UnityEngine.Debug.LogWarning("EventId: " + p1.ToString() + ", " + value.GetType()?.ToString() + " " + typeof(T1)?.ToString() + " " + typeof(T2)?.ToString() + " " + typeof(T3)?.ToString() + " " + typeof(T4));
		}
	}

	private bool _0024DOb(EventID p1, Delegate p2)
	{
		if (p1 == EventID.None)
		{
			return false;
		}
		Delegate value = null;
		if (!_0024AyA.TryGetValue((int)p1, out value))
		{
			_0024AyA.Add((int)p1, null);
		}
		if ((object)value != null && p2.GetType() != value.GetType())
		{
			Debug.LogErrorFormat("[EventManager] Different Delegate in one eventId: {0} {1} {2}", p1, value.GetType(), p2.GetType());
			return false;
		}
		return true;
	}

	private bool _0024eOb(EventID p1, Delegate p2)
	{
		if (_0024AyA.ContainsKey((int)p1))
		{
			Delegate obj = _0024AyA.get_Item((int)p1);
			if ((object)obj != null)
			{
				bool result = true;
				Delegate[] invocationList = obj.GetInvocationList();
				foreach (Delegate obj2 in invocationList)
				{
					if (obj2 == p2 && obj2.Target == p2.Target)
					{
						result = false;
						break;
					}
				}
				return result;
			}
			return true;
		}
		return true;
	}

	private bool _0024EOb(EventID p1, Delegate p2)
	{
		if (p1 == EventID.None)
		{
			return false;
		}
		if (_0024AyA.TryGetValue((int)p1, out var value) && (object)value != null && value.GetType() == p2.GetType())
		{
			return true;
		}
		return false;
	}

	public void _0024fOb()
	{
		Dictionary<int, Delegate>.Enumerator enumerator = _0024AyA.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if ((object)enumerator.Current.Value != null && enumerator.Current.Value.GetInvocationList().Length != 0)
			{
				UnityEngine.Debug.LogError(enumerator.Current.Key + ", " + enumerator.Current.Value.GetInvocationList().Length);
			}
		}
	}
}
