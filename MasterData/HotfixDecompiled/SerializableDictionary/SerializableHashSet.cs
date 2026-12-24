[Serializable]
public abstract class SerializableHashSet<T> : SerializableHashSetBase, ISet<T>, ICollection<T>, IEnumerable<T>, IEnumerable, ISerializationCallbackReceiver, IDeserializationCallback, ISerializable
{
	private HashSet<T> m_hashSet;

	[SerializeField]
	private T[] m_keys;

	public int Count => ((ICollection<T>)m_hashSet).Count;

	public bool IsReadOnly => ((ICollection<T>)m_hashSet).IsReadOnly;

	public SerializableHashSet()
	{
		m_hashSet = new HashSet<T>();
	}

	public SerializableHashSet(ISet<T> set)
	{
		m_hashSet = new HashSet<T>(set);
	}

	public void CopyFrom(ISet<T> set)
	{
		m_hashSet.Clear();
		foreach (T item in set)
		{
			m_hashSet.Add(item);
		}
	}

	public void OnAfterDeserialize()
	{
		if (m_keys != null)
		{
			m_hashSet.Clear();
			int num = m_keys.Length;
			for (int i = 0; i < num; i++)
			{
				m_hashSet.Add(m_keys[i]);
			}
			m_keys = null;
		}
	}

	public void OnBeforeSerialize()
	{
		int count = m_hashSet.Count;
		m_keys = new T[count];
		int num = 0;
		foreach (T item in m_hashSet)
		{
			m_keys[num] = item;
			num++;
		}
	}

	public bool Add(T item)
	{
		return ((ISet<T>)m_hashSet).Add(item);
	}

	public void ExceptWith(IEnumerable<T> other)
	{
		((ISet<T>)m_hashSet).ExceptWith(other);
	}

	public void IntersectWith(IEnumerable<T> other)
	{
		((ISet<T>)m_hashSet).IntersectWith(other);
	}

	public bool IsProperSubsetOf(IEnumerable<T> other)
	{
		return ((ISet<T>)m_hashSet).IsProperSubsetOf(other);
	}

	public bool IsProperSupersetOf(IEnumerable<T> other)
	{
		return ((ISet<T>)m_hashSet).IsProperSupersetOf(other);
	}

	public bool IsSubsetOf(IEnumerable<T> other)
	{
		return ((ISet<T>)m_hashSet).IsSubsetOf(other);
	}

	public bool IsSupersetOf(IEnumerable<T> other)
	{
		return ((ISet<T>)m_hashSet).IsSupersetOf(other);
	}

	public bool Overlaps(IEnumerable<T> other)
	{
		return ((ISet<T>)m_hashSet).Overlaps(other);
	}

	public bool SetEquals(IEnumerable<T> other)
	{
		return ((ISet<T>)m_hashSet).SetEquals(other);
	}

	public void SymmetricExceptWith(IEnumerable<T> other)
	{
		((ISet<T>)m_hashSet).SymmetricExceptWith(other);
	}

	public void UnionWith(IEnumerable<T> other)
	{
		((ISet<T>)m_hashSet).UnionWith(other);
	}

	void ICollection<T>.Add(T item)
	{
		((ISet<T>)m_hashSet).Add(item);
	}

	public void Clear()
	{
		((ICollection<T>)m_hashSet).Clear();
	}

	public bool Contains(T item)
	{
		return ((ICollection<T>)m_hashSet).Contains(item);
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
		((ICollection<T>)m_hashSet).CopyTo(array, arrayIndex);
	}

	public bool Remove(T item)
	{
		return ((ICollection<T>)m_hashSet).Remove(item);
	}

	public IEnumerator<T> GetEnumerator()
	{
		return ((IEnumerable<T>)m_hashSet).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<T>)m_hashSet).GetEnumerator();
	}

	public void OnDeserialization(object sender)
	{
		((IDeserializationCallback)m_hashSet).OnDeserialization(sender);
	}

	protected SerializableHashSet(SerializationInfo info, StreamingContext context)
	{
		m_hashSet = new HashSet<T>(info, context);
	}

	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		((ISerializable)m_hashSet).GetObjectData(info, context);
	}
}
