using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class UpdateCacheList<T> where T : class
{
	private LinkedList<int> _0024auA;

	[CompilerGenerated]
	private List<UpdateCache<T>> _0024AuA;

	public int Count => Caches.Count;

	public int ValidCount => Caches.Count - _0024auA.Count;

	public List<UpdateCache<T>> Caches
	{
		[CompilerGenerated]
		get
		{
			return _0024AuA;
		}
		[CompilerGenerated]
		set
		{
			_0024AuA = value;
		}
	}

	public UpdateCacheList()
	{
		Caches = new List<UpdateCache<T>>();
		_0024auA = new LinkedList<int>();
	}

	public int _0024xMb(T _1)
	{
		_ = ValidCount;
		UpdateCache<T> updateCache = new UpdateCache<T>(_1);
		return _0024YMb(updateCache, _1: false);
	}

	public void _0024XMb(List<T> _1, out List<KeyValuePair<int, T>> _1)
	{
		_1 = new List<KeyValuePair<int, T>>();
		for (int i = 0; i < _1.Count; i++)
		{
			T val = _1.get_Item(i);
			UpdateCache<T> item = new UpdateCache<T>(val);
			Caches.Add(item);
			if (val == null)
			{
				_0024auA.AddFirst(i);
			}
			else
			{
				_1.Add(new KeyValuePair<int, T>(i, val));
			}
		}
	}

	public int _0024yMb(T _1)
	{
		UpdateCache<T> updateCache = new UpdateCache<T>(_1);
		return _0024YMb(updateCache);
	}

	public int _0024YMb(UpdateCache<T> _1, bool _1 = true)
	{
		int num;
		if (_0024auA.Count == 0)
		{
			num = ValidCount;
			Caches.Add(_1);
		}
		else
		{
			num = Enumerable.First(_0024auA);
			_0024auA.RemoveFirst();
			Caches.set_Item(num, _1);
		}
		_1.Dirty = _1;
		return num;
	}

	public bool _0024zMb(int _1)
	{
		if (!_0024Dnb(_1))
		{
			return false;
		}
		UpdateCache<T> updateCache = Caches.get_Item(_1);
		if (!updateCache._0024wMb())
		{
			return false;
		}
		_0024anb(updateCache, _1);
		return true;
	}

	public bool _0024ZMb(int _1, T _1)
	{
		if (!_0024Dnb(_1))
		{
			return false;
		}
		UpdateCache<T> updateCache = _0024Anb(_1);
		updateCache.Data = _1;
		updateCache.Dirty = true;
		return true;
	}

	private void _0024anb(UpdateCache<T> _1, int _1)
	{
		_1._0024WMb();
		_0024auA.AddFirst(_1);
	}

	public UpdateCache<T> _0024Anb(int _1)
	{
		if (!_0024Dnb(_1))
		{
			return null;
		}
		return Caches.get_Item(_1);
	}

	public void _0024bnb()
	{
		for (int i = 0; i < Caches.Count; i++)
		{
			UpdateCache<T> updateCache = Caches.get_Item(i);
			if (updateCache._0024wMb())
			{
				_0024anb(updateCache, i);
			}
		}
	}

	public List<T> _0024Bnb()
	{
		List<T> list = new List<T>();
		foreach (UpdateCache<T> cache in Caches)
		{
			if (cache._0024wMb())
			{
				list.Add(cache.Data);
			}
		}
		return list;
	}

	public IEnumerable<T> _0024cnb()
	{
		foreach (UpdateCache<T> cache in Caches)
		{
			if (cache._0024wMb())
			{
				yield return cache.Data;
			}
		}
	}

	public List<UpdateCache<T>> _0024Cnb()
	{
		List<UpdateCache<T>> list = new List<UpdateCache<T>>();
		foreach (UpdateCache<T> cache in Caches)
		{
			if (cache._0024wMb())
			{
				list.Add(cache);
			}
		}
		return list;
	}

	public List<UpdateCache<T>> _0024dnb()
	{
		List<UpdateCache<T>> list = new List<UpdateCache<T>>();
		foreach (UpdateCache<T> cache in Caches)
		{
			if (cache.Dirty)
			{
				list.Add(cache);
			}
		}
		return list;
	}

	private bool _0024Dnb(int _1)
	{
		if (_1 >= 0)
		{
			return _1 < Caches.Count;
		}
		return false;
	}
}
