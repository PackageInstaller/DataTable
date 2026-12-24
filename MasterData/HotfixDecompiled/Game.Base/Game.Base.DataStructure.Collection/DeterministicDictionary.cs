namespace Game.Base.DataStructure.Collection
{
	public sealed class DeterministicDictionary<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
	{
		public struct Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>, IEnumerator, IDisposable
		{
			private readonly DeterministicDictionary<TKey, TValue> _dict;

			private readonly int _version;

			private int _index;

			public KeyValuePair<TKey, TValue> Current
			{
				get
				{
					TKey key = _dict._orderedKeys[_index];
					return new KeyValuePair<TKey, TValue>(key, _dict._map[key]);
				}
			}

			object IEnumerator.Current => Current;

			internal Enumerator(DeterministicDictionary<TKey, TValue> dict)
			{
				_dict = dict;
				_version = dict._version;
				_index = -1;
			}

			public bool MoveNext()
			{
				if (_version != _dict._version)
				{
					throw new InvalidOperationException("Collection was modified during enumeration");
				}
				_index += ExprUtility.Xor((-2097817526), (-2097817525));
				return _index < _dict._orderedKeys.Count;
			}

			public void Reset()
			{
				throw new NotSupportedException();
			}

			public void Dispose()
			{
			}
		}

		public readonly struct ValueCollection : IEnumerable<TValue>, IEnumerable
		{
			private readonly DeterministicDictionary<TKey, TValue> _dict;

			internal ValueCollection(DeterministicDictionary<TKey, TValue> dict)
			{
				_dict = dict;
			}

			public ValueEnumerator GetEnumerator()
			{
				return new ValueEnumerator(_dict);
			}

			IEnumerator<TValue> IEnumerable<TValue>.GetEnumerator()
			{
				return GetEnumerator();
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				return GetEnumerator();
			}
		}

		public struct ValueEnumerator : IEnumerator<TValue>, IEnumerator, IDisposable
		{
			private readonly DeterministicDictionary<TKey, TValue> _dict;

			private readonly int _version;

			private int _index;

			public TValue Current => _dict._map[_dict._orderedKeys[_index]];

			object IEnumerator.Current => Current;

			internal ValueEnumerator(DeterministicDictionary<TKey, TValue> dict)
			{
				_dict = dict;
				_version = dict._version;
				_index = -1;
			}

			public bool MoveNext()
			{
				if (_version != _dict._version)
				{
					throw new InvalidOperationException("Collection was modified during enumeration");
				}
				_index += 1;
				return _index < _dict._orderedKeys.Count;
			}

			public void Reset()
			{
				throw new NotSupportedException();
			}

			public void Dispose()
			{
			}
		}

		private readonly List<TKey> _orderedKeys;

		private readonly Dictionary<TKey, TValue> _map;

		private int _version;

		public int Count => _map.Count;

		public TValue this[TKey key]
		{
			get
			{
				return _map[key];
			}
			set
			{
				if (TraceRt.On)
				{
					TraceRt.E0((431927235));
				}
				if (_map.ContainsKey(key))
				{
					Dictionary<TKey, TValue> map = _map;
					if (TraceRt.On)
					{
						TraceRt.WS((155844264));
					}
					map[key] = value;
					int num = ExprUtility.Add((_version), (1));
					if (TraceRt.On)
					{
						num = TraceRt.WI((num), (194274979));
					}
					_version = num;
				}
				else
				{
					Add(key, value);
				}
			}
		}

		public ValueCollection Values => new ValueCollection(this);

		public DeterministicDictionary(int capacity = 128)
		{
			_orderedKeys = new List<TKey>(capacity);
			_map = new Dictionary<TKey, TValue>(capacity);
		}

		public bool ContainsKey(TKey key)
		{
			return _map.ContainsKey(key);
		}

		public bool TryGetValue(TKey key, out TValue value)
		{
			return _map.TryGetValue(key, out value);
		}

		public void ReplaceKey(TKey oldKey, TKey newKey)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((187951426));
			}
			if (!EqualityComparer<TKey>.Default.Equals(oldKey, newKey))
			{
				if (!_map.TryGetValue(oldKey, out var value))
				{
					throw new KeyNotFoundException($"Key not found: {oldKey}");
				}
				if (_map.ContainsKey(newKey))
				{
					throw new ArgumentException($"Duplicate key: {newKey}");
				}
				int index = _orderedKeys.IndexOf(oldKey);
				Dictionary<TKey, TValue> map = _map;
				TValue value2 = value;
				if (TraceRt.On)
				{
					TraceRt.WS((138188415));
				}
				map.Add(newKey, value2);
				Dictionary<TKey, TValue> map2 = _map;
				if (TraceRt.On)
				{
					TraceRt.WS((142821575));
				}
				map2.Remove(oldKey);
				List<TKey> orderedKeys = _orderedKeys;
				if (TraceRt.On)
				{
					TraceRt.WS((115131185));
				}
				orderedKeys[index] = newKey;
				int num = ExprUtility.Add((_version), (ExprUtility.Xor((-2097817526), (-2097817525))));
				if (TraceRt.On)
				{
					num = TraceRt.WI((num), (93561580));
				}
				_version = num;
			}
		}

		public void Add(TKey key, TValue value)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Xor((-1877855833), (-2135549757))));
			}
			if (_map.ContainsKey(key))
			{
				throw new ArgumentException($"Duplicate key: {key}");
			}
			Dictionary<TKey, TValue> map = _map;
			if (TraceRt.On)
			{
				TraceRt.WS((143005463));
			}
			map.Add(key, value);
			List<TKey> orderedKeys = _orderedKeys;
			if (TraceRt.On)
			{
				TraceRt.WS((534903075));
			}
			orderedKeys.Add(key);
			int num = _version + (1);
			if (TraceRt.On)
			{
				num = TraceRt.WI((num), (406402379));
			}
			_version = num;
		}

		public bool Remove(TKey key)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((308004574));
			}
			Dictionary<TKey, TValue> map = _map;
			if (TraceRt.On)
			{
				TraceRt.WS((ExprUtility.Add((-58348959), (99948333))));
			}
			if (!map.Remove(key))
			{
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
			for (int i = 0; i < _orderedKeys.Count; i += 1)
			{
				if (EqualityComparer<TKey>.Default.Equals(_orderedKeys[i], key))
				{
					List<TKey> orderedKeys = _orderedKeys;
					int index = i;
					if (TraceRt.On)
					{
						TraceRt.WS((ExprUtility.Xor((1400980461), (1548475607))));
					}
					orderedKeys.RemoveAt(index);
					break;
				}
			}
			int num = _version + (1);
			if (TraceRt.On)
			{
				num = TraceRt.WI((num), (106153934));
			}
			_version = num;
			return (byte)(1) != 0;
		}

		public void Clear()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Add((-569186957), (976734909))));
			}
			Dictionary<TKey, TValue> map = _map;
			if (TraceRt.On)
			{
				TraceRt.WS((530034835));
			}
			map.Clear();
			List<TKey> orderedKeys = _orderedKeys;
			if (TraceRt.On)
			{
				TraceRt.WS((248592393));
			}
			orderedKeys.Clear();
			int num = ExprUtility.Add((_version), (1));
			if (TraceRt.On)
			{
				num = TraceRt.WI((num), (477666465));
			}
			_version = num;
		}

		public Enumerator GetEnumerator()
		{
			return new Enumerator(this);
		}

		IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
		{
			return GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}
}
