using System;
using System.Collections;
using System.Collections.Generic;

namespace Azur.Gameplay.Core.Pool;

public class WeakDictionary<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable where TValue : class
{
	private readonly Stack<WeakReference<TValue>> _nullWeakRefs = (Stack<WeakReference<TValue>>)(object)new Stack<WeakReference<_003F>>();

	private readonly List<KeyValuePair<TKey, WeakReference<TValue>>> _ls = new List<KeyValuePair<TKey, WeakReference<TValue>>>();

	private readonly Predicate<KeyValuePair<TKey, WeakReference<TValue>>> _cullFilter;

	private int _poolLimit;

	public int poolLimit
	{
		get
		{
			return _poolLimit;
		}
		set
		{
			_poolLimit = CUtil.Clamp(value, 1, 300) - 1;
		}
	}

	public int Count
	{
		get
		{
			int num = 0;
			for (int i = 0; i < _ls.Count; i++)
			{
				if (_ls.get_Item(i).Value.TryGetTarget(out var _))
				{
					num++;
				}
			}
			return num;
		}
	}

	public int fastCount => _ls.Count;

	public bool traceWeakRefForever { get; set; }

	public WeakDictionary(int maxPooled = 20)
	{
		_cullFilter = _CullFilter;
		_poolLimit = CUtil.Clamp(maxPooled, 1, 300) - 1;
	}

	public void Cull()
	{
		_ls.RemoveAll(_cullFilter);
	}

	private bool _CullFilter(KeyValuePair<TKey, WeakReference<TValue>> p)
	{
		if (p.Value.TryGetTarget(out var _))
		{
			return false;
		}
		((Stack<WeakReference<_003F>>)(object)_nullWeakRefs).Push((WeakReference<_003F>)(object)p.Value);
		return true;
	}

	public void Clear()
	{
		_ls.Clear();
		((Stack<WeakReference<_003F>>)(object)_nullWeakRefs).Clear();
	}

	public bool ContainsKey(TKey key)
	{
		TValue value;
		return TryGetValue(key, out value);
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		for (int i = 0; i < _ls.Count; i++)
		{
			KeyValuePair<TKey, WeakReference<TValue>> keyValuePair = _ls.get_Item(i);
			if (keyValuePair.Key.Equals(key))
			{
				if (keyValuePair.Value.TryGetTarget(out value))
				{
					return true;
				}
				_ls.RemoveAt(i);
				((Stack<WeakReference<_003F>>)(object)_nullWeakRefs).Push((WeakReference<_003F>)(object)keyValuePair.Value);
				return false;
			}
		}
		value = null;
		return false;
	}

	public void Add(TKey key, TValue value)
	{
		foreach (KeyValuePair<TKey, WeakReference<TValue>> l in _ls)
		{
			if (l.Key.Equals(key))
			{
				l.Value.SetTarget(value);
				return;
			}
		}
		if (_ls.Count > _poolLimit && !traceWeakRefForever)
		{
			Cull();
			if (_ls.Count > _poolLimit)
			{
				int num = _ls.Count / 3;
				for (int i = 0; i < num; i++)
				{
					WeakReference<TValue> value2 = _ls.get_Item(i).Value;
					value2.SetTarget(null);
					((Stack<WeakReference<_003F>>)(object)_nullWeakRefs).Push((WeakReference<_003F>)(object)value2);
				}
				_ls.RemoveRange(0, num);
			}
		}
		WeakReference<TValue> weakReference;
		if (((Stack<WeakReference<_003F>>)(object)_nullWeakRefs).Count > 0)
		{
			weakReference = (WeakReference<TValue>)(object)((Stack<WeakReference<_003F>>)(object)_nullWeakRefs).Pop();
			weakReference.SetTarget(value);
		}
		else
		{
			weakReference = new WeakReference<TValue>(value);
		}
		_ls.Add(new KeyValuePair<TKey, WeakReference<TValue>>(key, weakReference));
	}

	public bool Remove(TKey key)
	{
		for (int i = 0; i < _ls.Count; i++)
		{
			KeyValuePair<TKey, WeakReference<TValue>> keyValuePair = _ls.get_Item(i);
			if (keyValuePair.Key.Equals(key))
			{
				_ls.RemoveAt(i);
				bool result = keyValuePair.Value.TryGetTarget(out var _);
				keyValuePair.Value.SetTarget(null);
				((Stack<WeakReference<_003F>>)(object)_nullWeakRefs).Push((WeakReference<_003F>)(object)keyValuePair.Value);
				return result;
			}
		}
		return false;
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		foreach (KeyValuePair<TKey, WeakReference<TValue>> l in _ls)
		{
			if (l.Value.TryGetTarget(out var target))
			{
				yield return new KeyValuePair<TKey, TValue>(l.Key, target);
			}
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
