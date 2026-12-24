namespace YIUIFramework
{
	[Serializable]
	public class YIUISerializedDictionary<TKey, TValue> : IEnumerable<SerializedKVPair<TKey, TValue>>, IEnumerable, ISerializationCallbackReceiver
	{
		[SerializeField]
		private List<SerializedKVPair<TKey, TValue>> _storage = new List<SerializedKVPair<TKey, TValue>>();

		private Dictionary<TKey, TValue> _cache = new Dictionary<TKey, TValue>();

		public Dictionary<TKey, TValue>.KeyCollection Keys => _cache.Keys;

		public Dictionary<TKey, TValue>.ValueCollection Values => _cache.Values;

		public int Count => _cache.Count;

		public TValue this[TKey key]
		{
			get
			{
				return _cache[key];
			}
			set
			{
				_cache[key] = value;
			}
		}

		private void RebuildCache()
		{
			if (_cache == null)
			{
				_cache = new Dictionary<TKey, TValue>();
			}
			else
			{
				_cache.Clear();
			}
			if (_storage == null)
			{
				_storage = new List<SerializedKVPair<TKey, TValue>>();
				return;
			}
			for (int num = _storage.Count - 1; num >= 0; num--)
			{
				SerializedKVPair<TKey, TValue> serializedKVPair = _storage[num];
				if (IsNullKey(serializedKVPair.Key))
				{
					_storage.RemoveAt(num);
				}
				else if (_cache.ContainsKey(serializedKVPair.Key))
				{
					Log.LogError($"反序列化字典时发现重复键: {serializedKVPair.Key}，已移除后出现的重复项");
					_storage.RemoveAt(num);
				}
				else
				{
					_cache[serializedKVPair.Key] = serializedKVPair.Value;
				}
			}
		}

		private static bool IsNullKey(TKey key)
		{
			if (typeof(TKey).IsValueType)
			{
				return false;
			}
			return EqualityComparer<TKey>.Default.Equals(key, default);
		}

		private void RemoveNullKeys()
		{
			if (_storage == null)
			{
				return;
			}
			for (int num = _storage.Count - 1; num >= 0; num--)
			{
				if (IsNullKey(_storage[num].Key))
				{
					_storage.RemoveAt(num);
				}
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
			}
			else
			{
				_cache.Add(key, value);
			}
		}

		public void Remove(TKey key)
		{
			if (_cache.ContainsKey(key))
			{
				_cache.Remove(key);
			}
		}

		public void Clear()
		{
			_storage?.Clear();
			_cache?.Clear();
		}

		public List<SerializedKVPair<TKey, TValue>>.Enumerator GetEnumerator()
		{
			return _storage.GetEnumerator();
		}

		IEnumerator<SerializedKVPair<TKey, TValue>> IEnumerable<SerializedKVPair<TKey, TValue>>.GetEnumerator()
		{
			return _storage.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return _storage.GetEnumerator();
		}

		public void OnBeforeSerialize()
		{
			RemoveNullKeys();
		}

		public void OnAfterDeserialize()
		{
			RebuildCache();
		}
	}
}
