using System;
using System.Collections;
using System.Collections.Generic;

namespace Azur.Gameplay.Core.Pool;

public class CacheDictionaryRH<TKey, TValue> : ICacheDictionaryS<TKey, TValue>, ICacheDictionary<TKey, TValue>, ICacheCollection, IDisposable, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable where TValue : class
{
	private readonly CacheCollectionMgr _mgr;

	private readonly CacheDictionary<TKey, TValue> _dic;

	private readonly WeakDictionary<TKey, TValue> _weakCache;

	private bool _disposed;

	public string name => _dic.name;

	public CacheHealth health => _dic.health;

	public CacheGCOccludeMask cacheGCOccludeMask { get; set; }

	public ICollection<TKey> Keys => _dic.Keys;

	public TValue this[TKey key]
	{
		get
		{
			if (TryGetValue(key, out var value))
			{
				return value;
			}
			throw new KeyNotFoundException();
		}
		set
		{
			_weakCache.Remove(key);
			_dic[key] = value;
		}
	}

	public int count => Count;

	public int weakRefCount => _weakCache.Count;

	public int Count => _dic.Count;

	public bool IsReadOnly => _dic.IsReadOnly;

	public CacheDictionaryRH(string collectionName, int maxCache, float cacheDur, bool __forbidAutoGC = false)
	{
		_dic = new CacheDictionary<TKey, TValue>(collectionName, maxCache, cacheDur, _OnDisposeCache, __forbidAutoGC: true);
		_weakCache = new WeakDictionary<TKey, TValue>(maxCache / 10);
		_disposed = __forbidAutoGC;
		if (!__forbidAutoGC)
		{
			_mgr = CacheCollectionMgr.me;
			_mgr._AddCollection(this);
		}
	}

	~CacheDictionaryRH()
	{
		_Dispose(releaseManaged: false);
	}

	public void Dispose()
	{
		_Dispose(releaseManaged: true);
		GC.SuppressFinalize(this);
	}

	private void _Dispose(bool releaseManaged)
	{
		if (releaseManaged)
		{
			Clear();
			_dic.Dispose();
			_weakCache.Clear();
		}
		if (!_disposed)
		{
			_disposed = true;
		}
	}

	private void _OnDisposeCache(TKey key, TValue value)
	{
		_weakCache.Add(key, value);
	}

	public bool ContainsKey(TKey key)
	{
		if (!_dic.ContainsKey(key))
		{
			return _weakCache.ContainsKey(key);
		}
		return true;
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		if (!_dic.TryGetValue(key, out value))
		{
			return _weakCache.TryGetValue(key, out value);
		}
		return true;
	}

	public void Add(TKey key, TValue value)
	{
		if (ContainsKey(key))
		{
			throw new ArgumentException("Key already exists");
		}
		_dic.Add(key, value);
	}

	public bool Remove(TKey key)
	{
		if (!_dic.Remove(key))
		{
			return _weakCache.Remove(key);
		}
		return true;
	}

	public void Clear()
	{
		_dic.Clear();
		_weakCache.Clear();
	}

	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		_dic.CopyTo(array, arrayIndex);
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		foreach (KeyValuePair<TKey, TValue> item in _dic)
		{
			yield return new KeyValuePair<TKey, TValue>(item.Key, item.Value);
		}
		foreach (KeyValuePair<TKey, TValue> item2 in _weakCache)
		{
			yield return new KeyValuePair<TKey, TValue>(item2.Key, item2.Value);
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	void ICacheCollection.GC(CacheGCDeep deep)
	{
		((ICacheCollection)_dic).GC(deep);
		switch (deep)
		{
		case CacheGCDeep.Deep:
			_weakCache.Cull();
			break;
		case CacheGCDeep.Deepest:
			_weakCache.Clear();
			break;
		}
	}

	void ICacheCollection.SetWeakReference(bool traceForever)
	{
		_weakCache.traceWeakRefForever = traceForever;
	}
}
