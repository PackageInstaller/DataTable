using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class EventManager : Singleton<EventManager>
{
	private Dictionary<int, Delegate> _0024fXA = new Dictionary<int, Delegate>();

	protected override void UnInit()
	{
		_0024fXA.Clear();
	}

	public void _0024qNb(EventID _1, Action _1)
	{
		if (_0024XNb(_1, _1))
		{
			_0024fXA.set_Item((int)_1, (Delegate)(Action)Delegate.Combine((Action)_0024fXA.get_Item((int)_1), _1));
		}
	}

	public void _0024QNb<T1>(EventID _1, Action<T1> _1)
	{
		if (_0024XNb(_1, _1))
		{
			_0024fXA.set_Item((int)_1, (Delegate)(Action<T1>)Delegate.Combine((Action<T1>)_0024fXA.get_Item((int)_1), _1));
		}
	}

	public void _0024rNb<T1, T2>(EventID _1, Action<T1, T2> _1)
	{
		if (_0024XNb(_1, _1))
		{
			_0024fXA.set_Item((int)_1, (Delegate)(Action<T1, T2>)Delegate.Combine((Action<T1, T2>)_0024fXA.get_Item((int)_1), _1));
		}
	}

	public void _0024RNb<T1, T2, T3>(EventID _1, Action<T1, T2, T3> _1)
	{
		if (_0024XNb(_1, _1))
		{
			_0024fXA.set_Item((int)_1, (Delegate)(Action<T1, T2, T3>)Delegate.Combine((Action<T1, T2, T3>)_0024fXA.get_Item((int)_1), _1));
		}
	}

	public void _0024sNb<T1, T2, T3, T4>(EventID _1, Action<T1, T2, T3, T4> _1)
	{
		if (_0024XNb(_1, _1))
		{
			_0024fXA.set_Item((int)_1, (Delegate)(Action<T1, T2, T3, T4>)Delegate.Combine((Action<T1, T2, T3, T4>)_0024fXA.get_Item((int)_1), _1));
		}
	}

	public void _0024SNb(EventID _1, Action _1)
	{
		if (_0024YNb(_1, _1))
		{
			_0024fXA.set_Item((int)_1, (Delegate)(Action)Delegate.Remove((Action)_0024fXA.get_Item((int)_1), _1));
		}
	}

	public void _0024tNb<T1>(EventID _1, Action<T1> _1)
	{
		if (_0024YNb(_1, _1))
		{
			_0024fXA.set_Item((int)_1, (Delegate)(Action<T1>)Delegate.Remove((Action<T1>)_0024fXA.get_Item((int)_1), _1));
		}
	}

	public void _0024TNb<T1, T2>(EventID _1, Action<T1, T2> _1)
	{
		if (_0024YNb(_1, _1))
		{
			_0024fXA.set_Item((int)_1, (Delegate)(Action<T1, T2>)Delegate.Remove((Action<T1, T2>)_0024fXA.get_Item((int)_1), _1));
		}
	}

	public void _0024uNb<T1, T2, T3>(EventID _1, Action<T1, T2, T3> _1)
	{
		if (_0024YNb(_1, _1))
		{
			_0024fXA.set_Item((int)_1, (Delegate)(Action<T1, T2, T3>)Delegate.Remove((Action<T1, T2, T3>)_0024fXA.get_Item((int)_1), _1));
		}
	}

	public void _0024UNb<T1, T2, T3, T4>(EventID _1, Action<T1, T2, T3, T4> _1)
	{
		if (_0024YNb(_1, _1))
		{
			_0024fXA.set_Item((int)_1, (Delegate)(Action<T1, T2, T3, T4>)Delegate.Remove((Action<T1, T2, T3, T4>)_0024fXA.get_Item((int)_1), _1));
		}
	}

	public void _0024vNb(EventID _1)
	{
		if (_1 == EventID.None || !_0024fXA.TryGetValue((int)_1, out var value))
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
			UnityEngine.Debug.LogWarning("EventId: " + _1.ToString() + ", " + value.GetType()?.ToString() + " void");
		}
	}

	public void _0024VNb<T1>(EventID _1, T1 _1)
	{
		if (_1 == EventID.None || !_0024fXA.TryGetValue((int)_1, out var value))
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
			action(_1);
		}
		else if ((object)value != null)
		{
			UnityEngine.Debug.LogWarning("EventId: " + _1.ToString() + ", " + value.GetType()?.ToString() + " " + typeof(T1));
		}
	}

	public void _0024wNb<T1, T2>(EventID _1, T1 _1, T2 _1)
	{
		if (_1 == EventID.None || !_0024fXA.TryGetValue((int)_1, out var value))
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
			action(_1, _1);
		}
		else if ((object)value != null)
		{
			UnityEngine.Debug.LogWarning("EventId: " + _1.ToString() + ", " + value.GetType()?.ToString() + " " + typeof(T1)?.ToString() + " " + typeof(T2));
		}
	}

	public void _0024WNb<T1, T2, T3>(EventID _1, T1 _1, T2 _1, T3 _1)
	{
		if (_1 == EventID.None || !_0024fXA.TryGetValue((int)_1, out var value))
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
			action(_1, _1, _1);
		}
		else if ((object)value != null)
		{
			UnityEngine.Debug.LogWarning("EventId: " + _1.ToString() + ", " + value.GetType()?.ToString() + " " + typeof(T1)?.ToString() + " " + typeof(T2)?.ToString() + " " + typeof(T3));
		}
	}

	public void _0024xNb<T1, T2, T3, T4>(EventID _1, T1 _1, T2 _1, T3 _1, T4 _1)
	{
		if (_1 == EventID.None || !_0024fXA.TryGetValue((int)_1, out var value))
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
			action(_1, _1, _1, _1);
		}
		else if ((object)value != null)
		{
			UnityEngine.Debug.LogWarning("EventId: " + _1.ToString() + ", " + value.GetType()?.ToString() + " " + typeof(T1)?.ToString() + " " + typeof(T2)?.ToString() + " " + typeof(T3)?.ToString() + " " + typeof(T4));
		}
	}

	private bool _0024XNb(EventID _1, Delegate _1)
	{
		if (_1 == EventID.None)
		{
			return false;
		}
		Delegate value = null;
		if (!_0024fXA.TryGetValue((int)_1, out value))
		{
			_0024fXA.Add((int)_1, null);
		}
		if ((object)value != null && _1.GetType() != value.GetType())
		{
			Debug.LogErrorFormat("[EventManager] Different Delegate in one eventId: {0} {1} {2}", _1, value.GetType(), _1.GetType());
			return false;
		}
		return true;
	}

	private bool _0024yNb(EventID _1, Delegate _1)
	{
		if (_0024fXA.ContainsKey((int)_1))
		{
			Delegate obj = _0024fXA.get_Item((int)_1);
			if ((object)obj != null)
			{
				bool result = true;
				Delegate[] invocationList = obj.GetInvocationList();
				foreach (Delegate obj2 in invocationList)
				{
					if (obj2 == _1 && obj2.Target == _1.Target)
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

	private bool _0024YNb(EventID _1, Delegate _1)
	{
		if (_1 == EventID.None)
		{
			return false;
		}
		if (_0024fXA.TryGetValue((int)_1, out var value) && (object)value != null && value.GetType() == _1.GetType())
		{
			return true;
		}
		return false;
	}

	public void _0024zNb()
	{
		Dictionary<int, Delegate>.Enumerator enumerator = _0024fXA.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if ((object)enumerator.Current.Value != null && enumerator.Current.Value.GetInvocationList().Length != 0)
			{
				UnityEngine.Debug.LogError(enumerator.Current.Key + ", " + enumerator.Current.Value.GetInvocationList().Length);
			}
		}
	}
}
