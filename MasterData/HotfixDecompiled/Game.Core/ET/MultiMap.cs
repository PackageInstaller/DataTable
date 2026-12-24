namespace ET
{
	public class MultiMap<T, K> : SortedDictionary<T, List<K>>
	{
		private readonly List<K> Empty = new List<K>();

		private readonly int maxPoolCount;

		private readonly Queue<List<K>> pool;

		public new List<K> this[T t]
		{
			get
			{
				TryGetValue(t, out var value);
				return value ?? Empty;
			}
		}

		public MultiMap(int maxPoolCount = 0)
		{
			this.maxPoolCount = maxPoolCount;
			pool = new Queue<List<K>>(maxPoolCount);
		}

		private List<K> FetchList()
		{
			if (pool.Count > 0)
			{
				return pool.Dequeue();
			}
			return new List<K>(10);
		}

		private void Recycle(List<K> list)
		{
			if (list != null && pool.Count != maxPoolCount)
			{
				list.Clear();
				pool.Enqueue(list);
			}
		}

		public void Add(T t, K k)
		{
			TryGetValue(t, out var value);
			if (value == null)
			{
				value = FetchList();
				Add(t, value);
			}
			value.Add(k);
		}

		public bool Remove(T t, K k)
		{
			TryGetValue(t, out var value);
			if (value == null)
			{
				return false;
			}
			if (!value.Remove(k))
			{
				return false;
			}
			if (value.Count == 0)
			{
				Remove(t);
			}
			return true;
		}

		public new bool Remove(T t)
		{
			TryGetValue(t, out var value);
			if (value == null)
			{
				return false;
			}
			Recycle(value);
			return base.Remove(t);
		}

		public K[] GetAll(T t)
		{
			TryGetValue(t, out var value);
			if (value == null)
			{
				return Array.Empty<K>();
			}
			return value.ToArray();
		}

		public K GetOne(T t)
		{
			TryGetValue(t, out var value);
			if (value != null && value.Count > 0)
			{
				return value[0];
			}
			return default;
		}

		public bool Contains(T t, K k)
		{
			TryGetValue(t, out var value);
			return value?.Contains(k) ?? false;
		}
	}
}
