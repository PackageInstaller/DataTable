using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.Core.Pool;

public class CacheDictionary<TKey, TValue> : ICacheDictionaryS<TKey, TValue>, ICacheDictionary<TKey, TValue>, ICacheCollection, IDisposable, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
{
	private struct DicItem
	{
		public TValue value;

		public int index;
	}

	private struct ListItem
	{
		public TKey key;

		public float time;
	}

	private struct CacheDictionaryEnumerator(CacheDictionary<TKey, TValue> parent) : IEnumerator<KeyValuePair<TKey, TValue>>, IEnumerator, IDisposable
	{
		private CacheDictionary<TKey, TValue> _cache = parent;

		private Dictionary<TKey, DicItem>.Enumerator _enumerator = parent._dic.GetEnumerator();

		private KeyValuePair<TKey, TValue> _current = default;

		public KeyValuePair<TKey, TValue> Current => _current;

		object IEnumerator.Current => _current;

		public bool MoveNext()
		{
			if (!_enumerator.MoveNext())
			{
				return false;
			}
			KeyValuePair<TKey, DicItem> current = _enumerator.Current;
			_current = new KeyValuePair<TKey, TValue>(current.Key, current.Value.value);
			return true;
		}

		public void Reset()
		{
			_enumerator.Dispose();
			_enumerator = _cache._dic.GetEnumerator();
		}

		public void Dispose()
		{
			_enumerator.Dispose();
			_cache = null;
		}
	}

	private readonly CacheCollectionMgr _mgr;

	private readonly Dictionary<TKey, DicItem> _dic;

	private readonly List<ListItem> _list;

	private int _listEnd;

	private int _gcIdx;

	private readonly int _maxCache;

	private readonly float _cacheDur;

	private float _curCacheDur;

	private Action<TKey, TValue> _onDisposeCache;

	private bool _disposed;

	public CacheGCOccludeMask cacheGCOccludeMask { get; set; }

	public string name { get; }

	public int count => Count;

	public int weakRefCount => 0;

	public CacheHealth health
	{
		get
		{
			int num = _dic.Count;
			if (num >= _maxCache / 2)
			{
				if (num >= _maxCache)
				{
					if (num <= _maxCache * 2)
					{
						return CacheHealth.Bad;
					}
					return CacheHealth.Critical;
				}
				return CacheHealth.Normal;
			}
			return CacheHealth.Good;
		}
	}

	public ICollection<TKey> Keys => _dic.Keys;

	public TValue this[TKey key]
	{
		get
		{
			return _dic.get_Item(key).value;
		}
		set
		{
			if (_dic.ContainsKey(key))
			{
				_Replace(key, value);
			}
			else
			{
				_AddNew(key, value);
			}
		}
	}

	public int Count => _dic.Count;

	public bool IsReadOnly => false;

	public CacheDictionary(string collectionName, int maxCache, float cacheDur, Action<TKey, TValue> onDisposeCache = null, bool __forbidAutoGC = false)
	{
		name = collectionName;
		_dic = new Dictionary<TKey, DicItem>();
		_list = new List<ListItem>();
		_listEnd = 0;
		_gcIdx = 0;
		_maxCache = Mathf.Max(0, maxCache);
		_cacheDur = ((cacheDur < 0f) ? 600f : Mathf.Min(1200f, cacheDur));
		_curCacheDur = _cacheDur;
		_onDisposeCache = onDisposeCache;
		_disposed = __forbidAutoGC;
		if (!__forbidAutoGC)
		{
			_mgr = CacheCollectionMgr.me;
			_mgr._AddCollection(this);
		}
	}

	~CacheDictionary()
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
			_onDisposeCache = null;
		}
		if (!_disposed)
		{
			_disposed = true;
		}
	}

	public bool ContainsKey(TKey key)
	{
		return _dic.ContainsKey(key);
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		if (!_dic.TryGetValue(key, out var value2))
		{
			value = default;
			return false;
		}
		value = value2.value;
		ListItem value3 = _list.get_Item(value2.index);
		value3.time = CacheCollectionMgr.me.runningTime;
		_list.set_Item(value2.index, value3);
		return true;
	}

	public void Add(TKey key, TValue value)
	{
		_AddNew(key, value);
	}

	public bool Remove(TKey key)
	{
		return _Remove(key);
	}

	public void Clear()
	{
		_list.Clear();
		_listEnd = 0;
		_gcIdx = 0;
		_dic.Clear();
	}

	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		foreach (KeyValuePair<TKey, DicItem> item in _dic)
		{
			array[arrayIndex++] = new KeyValuePair<TKey, TValue>(item.Key, item.Value.value);
		}
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		List<KeyValuePair<TKey, TValue>> list = new List<KeyValuePair<TKey, TValue>>(_dic.Count);
		foreach (KeyValuePair<TKey, DicItem> item in _dic)
		{
			list.Add(new KeyValuePair<TKey, TValue>(item.Key, item.Value.value));
		}
		return list.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	private void _AddNew(TKey key, TValue value)
	{
		_dic.set_Item(key, new DicItem
		{
			index = _listEnd,
			value = value
		});
		if (_listEnd == _list.Count)
		{
			_list.Add(default);
		}
		_list.set_Item(_listEnd++, new ListItem
		{
			key = key,
			time = CacheCollectionMgr.me.runningTime
		});
	}

	private void _Replace(TKey key, TValue value)
	{
		DicItem value2 = _dic.get_Item(key);
		value2.value = value;
		_dic.set_Item(key, value2);
		ListItem value3 = _list.get_Item(value2.index);
		value3.time = CacheCollectionMgr.me.runningTime;
		_list.set_Item(value2.index, value3);
	}

	private bool _Remove(TKey key)
	{
		if (!_dic.TryGetValue(key, out var value))
		{
			return false;
		}
		_dic.Remove(key);
		ListItem value2 = _list.get_Item(--_listEnd);
		_list.set_Item(value.index, value2);
		_list.set_Item(_listEnd, default(ListItem));
		if (value.index != _listEnd)
		{
			DicItem value3 = _dic.get_Item(value2.key);
			value3.index = value.index;
			_dic.set_Item(value2.key, value3);
		}
		if (_gcIdx >= _listEnd)
		{
			_gcIdx = 0;
		}
		return true;
	}

	void ICacheCollection.GC(CacheGCDeep deep)
	{
		switch (health)
		{
		case CacheHealth.Critical:
			deep = CacheGCDeep.Deepest;
			break;
		case CacheHealth.Bad:
			if (deep == CacheGCDeep.Normal)
			{
				deep = CacheGCDeep.Deep;
			}
			break;
		}
		if (deep == CacheGCDeep.Normal)
		{
			_curCacheDur = _cacheDur;
		}
		else
		{
			_curCacheDur = CUtil.Clamp(_curCacheDur * 0.5f, 1f, _cacheDur);
			if (deep == CacheGCDeep.Deepest)
			{
				_curCacheDur = Mathf.Min(_curCacheDur, 0.5f);
			}
		}
		int num = ((deep == CacheGCDeep.Deepest) ? Mathf.Max(1, _dic.Count - _maxCache) : Mathf.Clamp(_dic.Count / 300, 7, 50));
		float curCacheDur = _curCacheDur;
		float runningTime = CacheCollectionMgr.me.runningTime;
		int num2 = _gcIdx + num;
		while (_gcIdx < num2 && _gcIdx < _listEnd)
		{
			ListItem listItem = _list.get_Item(_gcIdx);
			if (listItem.time + curCacheDur > runningTime)
			{
				_gcIdx++;
				continue;
			}
			DicItem dicItem = _dic.get_Item(listItem.key);
			_dic.Remove(listItem.key);
			ListItem value = _list.get_Item(--_listEnd);
			_list.set_Item(_gcIdx, value);
			_list.set_Item(_listEnd, default(ListItem));
			if (_gcIdx != _listEnd)
			{
				DicItem value2 = _dic.get_Item(value.key);
				value2.index = _gcIdx;
				_dic.set_Item(value.key, value2);
			}
			_gcIdx++;
			_onDisposeCache?.Invoke(listItem.key, dicItem.value);
		}
		if (_gcIdx >= _listEnd)
		{
			_gcIdx = 0;
		}
	}

	void ICacheCollection.SetWeakReference(bool traceForever)
	{
	}
}
