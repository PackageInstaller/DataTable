namespace YIUIFramework
{
	[Serializable]
	public class YIUISerializedRefDictionary<TKey, TValue> : IEnumerable<SerializedRefKVPair<TKey, TValue>>, IEnumerable, ISerializationCallbackReceiver
	{
		[SerializeField]
		private List<SerializedRefKVPair<TKey, TValue>> _storage = new List<SerializedRefKVPair<TKey, TValue>>();

		private Dictionary<TKey, TValue> _cache = new Dictionary<TKey, TValue>();

		public IEnumerable<TKey> Keys => _cache.Keys;

		public IEnumerable<TValue> Values => _cache.Values;

		public int Count => _cache.Count;

		public TValue this[TKey key]
		{
			get
			{
				return _cache[key];
			}
			set
			{
				bool flag = false;
				for (int i = 0; i < _storage.Count; i++)
				{
					if (EqualityComparer<TKey>.Default.Equals(_storage[i].Key, key))
					{
						_storage[i] = new SerializedRefKVPair<TKey, TValue>(key, value);
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					_storage.Add(new SerializedRefKVPair<TKey, TValue>(key, value));
				}
				_cache[key] = value;
			}
		}

		public bool ContainsKey(TKey key)
		{
			return _cache.ContainsKey(key);
		}

		public bool ContainsValue(TValue value)
		{
			return _cache.ContainsValue(value);
		}

		public bool TryGetValue(TKey key, out TValue value)
		{
			return _cache.TryGetValue(key, out value);
		}

		public void Add(TKey key, TValue value)
		{
			if (_cache.ContainsKey(key))
			{
				UnityEngine.Debug.LogError($"键 {key} 已存在");
				return;
			}
			SerializedRefKVPair<TKey, TValue> item = new SerializedRefKVPair<TKey, TValue>(key, value);
			_storage.Add(item);
			_cache.Add(key, value);
		}

		public void Remove(TKey key)
		{
			if (!_cache.ContainsKey(key))
			{
				return;
			}
			for (int i = 0; i < _storage.Count; i++)
			{
				if (EqualityComparer<TKey>.Default.Equals(_storage[i].Key, key))
				{
					_storage.RemoveAt(i);
					break;
				}
			}
			_cache.Remove(key);
		}

		public void Clear()
		{
			_storage.Clear();
			_cache?.Clear();
		}

		public IEnumerator<SerializedRefKVPair<TKey, TValue>> GetEnumerator()
		{
			return _storage.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			if (_cache == null)
			{
				_cache = new Dictionary<TKey, TValue>();
			}
			else
			{
				_cache.Clear();
			}
			foreach (SerializedRefKVPair<TKey, TValue> item in _storage)
			{
				_cache[item.Key] = item.Value;
			}
		}
	}
}
