using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class UpdateCacheList<T> where T : class
{
	private LinkedList<int> _0024MwA;

	[CompilerGenerated]
	private List<UpdateCache<T>> _0024nwA;

	public int Count => Caches.Count;

	public int ValidCount => Caches.Count - _0024MwA.Count;

	public List<UpdateCache<T>> Caches
	{
		[CompilerGenerated]
		get
		{
			return _0024nwA;
		}
		[CompilerGenerated]
		set
		{
			_0024nwA = value;
		}
	}

	public UpdateCacheList()
	{
		Caches = new List<UpdateCache<T>>();
		_0024MwA = new LinkedList<int>();
	}

	public int _0024GNb(T p1)
	{
		_ = ValidCount;
		UpdateCache<T> p2 = new UpdateCache<T>(p1);
		return _0024iNb(p2, p2: false);
	}

	public void _0024hNb(List<T> p1, out List<KeyValuePair<int, T>> p2)
	{
		p2 = new List<KeyValuePair<int, T>>();
		for (int i = 0; i < p1.Count; i++)
		{
			T val = p1.get_Item(i);
			UpdateCache<T> item = new UpdateCache<T>(val);
			Caches.Add(item);
			if (val == null)
			{
				_0024MwA.AddFirst(i);
			}
			else
			{
				p2.Add(new KeyValuePair<int, T>(i, val));
			}
		}
	}

	public int _0024HNb(T p1)
	{
		UpdateCache<T> p2 = new UpdateCache<T>(p1);
		return _0024iNb(p2);
	}

	public int _0024iNb(UpdateCache<T> p1, bool p2 = true)
	{
		int num;
		if (_0024MwA.Count == 0)
		{
			num = ValidCount;
			Caches.Add(p1);
		}
		else
		{
			num = Enumerable.First(_0024MwA);
			_0024MwA.RemoveFirst();
			Caches.set_Item(num, p1);
		}
		p1.Dirty = p2;
		return num;
	}

	public bool _0024INb(int p1)
	{
		if (!_0024nNb(p1))
		{
			return false;
		}
		UpdateCache<T> updateCache = Caches.get_Item(p1);
		if (!updateCache._0024FNb())
		{
			return false;
		}
		_0024JNb(updateCache, p1);
		return true;
	}

	public bool _0024jNb(int p1, T p2)
	{
		if (!_0024nNb(p1))
		{
			return false;
		}
		UpdateCache<T> updateCache = _0024kNb(p1);
		updateCache.Data = p2;
		updateCache.Dirty = true;
		return true;
	}

	private void _0024JNb(UpdateCache<T> p1, int p2)
	{
		p1._0024gNb();
		_0024MwA.AddFirst(p2);
	}

	public UpdateCache<T> _0024kNb(int p1)
	{
		if (!_0024nNb(p1))
		{
			return null;
		}
		return Caches.get_Item(p1);
	}

	public void _0024KNb()
	{
		for (int i = 0; i < Caches.Count; i++)
		{
			UpdateCache<T> updateCache = Caches.get_Item(i);
			if (updateCache._0024FNb())
			{
				_0024JNb(updateCache, i);
			}
		}
	}

	public List<T> _0024lNb()
	{
		List<T> list = new List<T>();
		foreach (UpdateCache<T> cache in Caches)
		{
			if (cache._0024FNb())
			{
				list.Add(cache.Data);
			}
		}
		return list;
	}

	public IEnumerable<T> _0024LNb()
	{
		foreach (UpdateCache<T> cache in Caches)
		{
			if (cache._0024FNb())
			{
				yield return cache.Data;
			}
		}
	}

	public List<UpdateCache<T>> _0024mNb()
	{
		List<UpdateCache<T>> list = new List<UpdateCache<T>>();
		foreach (UpdateCache<T> cache in Caches)
		{
			if (cache._0024FNb())
			{
				list.Add(cache);
			}
		}
		return list;
	}

	public List<UpdateCache<T>> _0024MNb()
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

	private bool _0024nNb(int p1)
	{
		if (p1 >= 0)
		{
			return p1 < Caches.Count;
		}
		return false;
	}
}
