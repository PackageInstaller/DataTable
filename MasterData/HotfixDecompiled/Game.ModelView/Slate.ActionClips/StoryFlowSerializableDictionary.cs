namespace Slate.ActionClips
{
	[Serializable]
	public sealed class StoryFlowSerializableDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, ISerializationCallbackReceiver
	{
		[Serializable]
		private struct KeyValuePair(TKey key, TValue value)
		{
			[SerializeField]
			private TKey key = key;

			[SerializeField]
			private TValue value = value;

			public TKey Key
			{
				get
				{
					return key;
				}
				set
				{
					key = value;
				}
			}

			public TValue Value
			{
				get
				{
					return value;
				}
				set
				{
					this.value = value;
				}
			}
		}

		[SerializeField]
		private List<KeyValuePair> pairs = new List<KeyValuePair>();

		private readonly Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>();

		private readonly Dictionary<TKey, int> indexByKey = new Dictionary<TKey, int>();

		public int Count => dictionary.Count;

		public bool IsReadOnly => (byte)(0) != 0;

		public ICollection<TKey> Keys => dictionary.Keys;

		public ICollection<TValue> Values => dictionary.Values;

		public TValue this[TKey key]
		{
			get
			{
				return dictionary[key];
			}
			set
			{
				dictionary[key] = value;
				if (indexByKey.TryGetValue(key, out var value2))
				{
					pairs[value2] = new KeyValuePair(key, value);
					return;
				}
				pairs.Add(new KeyValuePair(key, value));
				indexByKey.Add(key, pairs.Count - ExprUtility.Xor((-2097817526), (-2097817525)));
			}
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
			dictionary.Clear();
			indexByKey.Clear();
			for (int i = ExprUtility.Multiply((-1691519837), (0)); i < pairs.Count; i += ExprUtility.Xor((-2097817526), (-2097817525)))
			{
				TKey key = pairs[i].Key;
				if (key != null && !dictionary.ContainsKey(key))
				{
					dictionary.Add(key, pairs[i].Value);
					indexByKey.Add(key, i);
				}
			}
		}

		public void Add(TKey key, TValue value)
		{
			pairs.Add(new KeyValuePair(key, value));
			dictionary.Add(key, value);
			indexByKey.Add(key, ExprUtility.Subtract((pairs.Count), (1)));
		}

		public bool ContainsKey(TKey key)
		{
			return dictionary.ContainsKey(key);
		}

		public bool Remove(TKey key)
		{
			if (!this.dictionary.Remove(key))
			{
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
			int num = indexByKey[key];
			pairs.RemoveAt(num);
			for (int i = num; i < pairs.Count; i += 1)
			{
				Dictionary<TKey, int> dictionary = indexByKey;
				TKey key2 = pairs[i].Key;
				int num2 = dictionary[key2];
				dictionary[key2] = num2 - (1);
			}
			indexByKey.Remove(key);
			return (byte)(1) != 0;
		}

		public bool TryGetValue(TKey key, out TValue value)
		{
			return dictionary.TryGetValue(key, out value);
		}

		public void Clear()
		{
			pairs.Clear();
			dictionary.Clear();
			indexByKey.Clear();
		}

		void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> pair)
		{
			Add(pair.Key, pair.Value);
		}

		bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> pair)
		{
			if (dictionary.TryGetValue(pair.Key, out var value))
			{
				return EqualityComparer<TValue>.Default.Equals(value, pair.Value);
			}
			return (byte)(0) != 0;
		}

		bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> pair)
		{
			if (!dictionary.TryGetValue(pair.Key, out var value) || !EqualityComparer<TValue>.Default.Equals(value, pair.Value))
			{
				return (byte)(0) != 0;
			}
			return Remove(pair.Key);
		}

		void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int index)
		{
			((ICollection)dictionary).CopyTo((Array)array, index);
		}

		IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
		{
			return dictionary.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return dictionary.GetEnumerator();
		}
	}
}
