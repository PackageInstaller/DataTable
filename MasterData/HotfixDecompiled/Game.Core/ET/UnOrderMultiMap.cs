namespace ET
{
	public class UnOrderMultiMap<T, K> : Dictionary<T, List<K>>
	{
		public new List<K> this[T t]
		{
			get
			{
				TryGetValue(t, out var value);
				return value;
			}
		}

		public void Add(T t, K k)
		{
			TryGetValue(t, out var value);
			if (value == null)
			{
				value = (base[t] = new List<K>());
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
