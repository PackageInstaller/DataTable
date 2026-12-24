namespace Game.Base.UniScript
{
	public class BiDirectionalDictionary<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
	{
		private readonly Dictionary<TKey, TValue> _forward = new Dictionary<TKey, TValue>();

		private readonly Dictionary<TValue, TKey> _reverse = new Dictionary<TValue, TKey>();

		public TValue this[TKey key]
		{
			get
			{
				return _forward[key];
			}
			set
			{
				if (TraceRt.On)
				{
					TraceRt.E0((208401602));
				}
				if (_forward.TryGetValue(key, out var value2))
				{
					Dictionary<TValue, TKey> reverse = _reverse;
					TValue key2 = value2;
					if (TraceRt.On)
					{
						TraceRt.WS((532694455));
					}
					reverse.Remove(key2);
				}
				Dictionary<TKey, TValue> forward = _forward;
				if (TraceRt.On)
				{
					TraceRt.WS((507350736));
				}
				forward[key] = value;
				Dictionary<TValue, TKey> reverse2 = _reverse;
				if (TraceRt.On)
				{
					TraceRt.WS((297055945));
				}
				reverse2[value] = key;
			}
		}

		public int Count => _forward.Count;

		public void Add(TKey key, TValue value)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((502152791));
			}
			Dictionary<TKey, TValue> forward = _forward;
			if (TraceRt.On)
			{
				TraceRt.WS((ExprUtility.Xor((257047198), (148323979))));
			}
			forward[key] = value;
			Dictionary<TValue, TKey> reverse = _reverse;
			if (TraceRt.On)
			{
				TraceRt.WS((346471452));
			}
			reverse[value] = key;
		}

		public bool TryGetByKey(TKey key, out TValue value)
		{
			return _forward.TryGetValue(key, out value);
		}

		public bool TryGetByValue(TValue value, out TKey key)
		{
			return _reverse.TryGetValue(value, out key);
		}

		public void Add(KeyValuePair<TKey, TValue> kvp)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((294877322));
			}
			Add(kvp.Key, kvp.Value);
		}

		public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
		{
			return _forward.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}
}
