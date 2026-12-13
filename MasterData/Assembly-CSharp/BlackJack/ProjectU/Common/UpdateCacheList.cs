using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class UpdateCacheList<T> where T : class
{
	private LinkedList<int> _0024rVA;

	[CompilerGenerated]
	private List<UpdateCache<T>> _0024RVA;

	public int Count => Caches.Count;

	public int ValidCount => Caches.Count - _0024rVA.Count;

	public List<UpdateCache<T>> Caches
	{
		[CompilerGenerated]
		get
		{
			return _0024RVA;
		}
		[CompilerGenerated]
		set
		{
			_0024RVA = value;
		}
	}

	public UpdateCacheList()
	{
		Caches = new List<UpdateCache<T>>();
		_0024rVA = new LinkedList<int>();
	}

	public int _0024Anb(T _1)
	{
		_ = ValidCount;
		UpdateCache<T> updateCache = new UpdateCache<T>(_1);
		return _0024cnb(updateCache, _1: false);
	}

	public void _0024bnb(List<T> _1, out List<KeyValuePair<int, T>> _1)
	{
		_1 = new List<KeyValuePair<int, T>>();
		for (int i = 0; i < _1.Count; i++)
		{
			T val = _1.get_Item(i);
			UpdateCache<T> item = new UpdateCache<T>(val);
			Caches.Add(item);
			if (val == null)
			{
				_0024rVA.AddFirst(i);
			}
			else
			{
				_1.Add(new KeyValuePair<int, T>(i, val));
			}
		}
	}

	public int _0024Bnb(T _1)
	{
		UpdateCache<T> updateCache = new UpdateCache<T>(_1);
		return _0024cnb(updateCache);
	}

	public int _0024cnb(UpdateCache<T> _1, bool _1 = true)
	{
		int num;
		if (_0024rVA.Count == 0)
		{
			num = ValidCount;
			Caches.Add(_1);
		}
		else
		{
			num = Enumerable.First(_0024rVA);
			_0024rVA.RemoveFirst();
			Caches.set_Item(num, _1);
		}
		_1.Dirty = _1;
		return num;
	}

	public bool _0024Cnb(int _1)
	{
		if (!_0024hnb(_1))
		{
			return false;
		}
		UpdateCache<T> updateCache = Caches.get_Item(_1);
		if (!updateCache._0024ZMb())
		{
			return false;
		}
		_0024Dnb(updateCache, _1);
		return true;
	}

	public bool _0024dnb(int _1, T _1)
	{
		if (!_0024hnb(_1))
		{
			return false;
		}
		UpdateCache<T> updateCache = _0024enb(_1);
		updateCache.Data = _1;
		updateCache.Dirty = true;
		return true;
	}

	private void _0024Dnb(UpdateCache<T> _1, int _1)
	{
		_1._0024anb();
		_0024rVA.AddFirst(_1);
	}

	public UpdateCache<T> _0024enb(int _1)
	{
		if (!_0024hnb(_1))
		{
			return null;
		}
		return Caches.get_Item(_1);
	}

	public void _0024Enb()
	{
		for (int i = 0; i < Caches.Count; i++)
		{
			UpdateCache<T> updateCache = Caches.get_Item(i);
			if (updateCache._0024ZMb())
			{
				_0024Dnb(updateCache, i);
			}
		}
	}

	public List<T> _0024fnb()
	{
		List<T> list = new List<T>();
		foreach (UpdateCache<T> cache in Caches)
		{
			if (cache._0024ZMb())
			{
				list.Add(cache.Data);
			}
		}
		return list;
	}

	public IEnumerable<T> _0024Fnb()
	{
		foreach (UpdateCache<T> cache in Caches)
		{
			if (cache._0024ZMb())
			{
				yield return cache.Data;
			}
		}
	}

	public List<UpdateCache<T>> _0024gnb()
	{
		List<UpdateCache<T>> list = new List<UpdateCache<T>>();
		foreach (UpdateCache<T> cache in Caches)
		{
			if (cache._0024ZMb())
			{
				list.Add(cache);
			}
		}
		return list;
	}

	public List<UpdateCache<T>> _0024Gnb()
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

	private bool _0024hnb(int _1)
	{
		if (_1 >= 0)
		{
			return _1 < Caches.Count;
		}
		return false;
	}
}
