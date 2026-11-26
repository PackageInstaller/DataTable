using System;
using System.Threading;
using Azur.Gameplay.Log;

namespace Azur.Gameplay.Core.Pool;

public class SafeCacheDictionaryBase<TKey, TValue> : ICacheDictionary<TKey, TValue>, ICacheCollection, IDisposable
{
	private CacheCollectionMgr _mgr;

	private ICacheDictionary<TKey, TValue> _dic;

	private object _lock;

	private bool _disposed;

	public string name => _dic.name;

	public int count => Count;

	public CacheGCOccludeMask cacheGCOccludeMask { get; set; }

	public CacheHealth health
	{
		get
		{
			lock (_lock)
			{
				return _dic.health;
			}
		}
	}

	public TValue this[TKey key]
	{
		get
		{
			lock (_lock)
			{
				return _dic[key];
			}
		}
		set
		{
			lock (_lock)
			{
				_dic[key] = value;
			}
		}
	}

	public int Count
	{
		get
		{
			lock (_lock)
			{
				return _dic.Count;
			}
		}
	}

	public int weakRefCount
	{
		get
		{
			lock (_lock)
			{
				return _dic.weakRefCount;
			}
		}
	}

	protected void _Init(ICacheDictionary<TKey, TValue> dic)
	{
		_lock = new object();
		_dic = dic;
		_disposed = false;
		_mgr = CacheCollectionMgr.me;
		_mgr._AddCollection(this);
	}

	~SafeCacheDictionaryBase()
	{
		_Dispose(releaseManaged: false);
	}

	public void Dispose()
	{
		_Dispose(releaseManaged: true);
		GC.SuppressFinalize(this);
	}

	public void Clear()
	{
		lock (_lock)
		{
			_dic.Clear();
		}
	}

	private void _Dispose(bool releaseManaged)
	{
		if (releaseManaged)
		{
			Clear();
		}
		lock (_lock)
		{
			if (!_disposed)
			{
				_disposed = true;
			}
		}
	}

	void ICacheCollection.GC(CacheGCDeep deep)
	{
		if (!System.Threading.Monitor.TryEnter(_lock))
		{
			return;
		}
		try
		{
			_dic.GC(deep);
		}
		catch (Exception ex)
		{
			MJLog.LogException(ex);
		}
		finally
		{
			System.Threading.Monitor.Exit(_lock);
		}
	}

	void ICacheCollection.SetWeakReference(bool traceForever)
	{
		_dic.SetWeakReference(traceForever);
	}

	public bool ContainsKey(TKey key)
	{
		lock (_lock)
		{
			return _dic.ContainsKey(key);
		}
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		lock (_lock)
		{
			return _dic.TryGetValue(key, out value);
		}
	}

	public void Add(TKey key, TValue value)
	{
		lock (_lock)
		{
			_dic.Add(key, value);
		}
	}

	public bool Remove(TKey key)
	{
		lock (_lock)
		{
			return _dic.Remove(key);
		}
	}
}
