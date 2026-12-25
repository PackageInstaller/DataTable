using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Threading;

namespace TcpServer;

[Serializable]
[ComVisible(false)]
[DebuggerDisplay("Count = {Count}")]
public class ConcurrentDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IDictionary, ICollection
{
	private class Node
	{
		internal TKey m_key;

		internal TValue m_value;

		internal volatile Node m_next;

		internal int m_hashcode;

		internal Node(TKey p1, TValue p2, int p3)
			: this(p1, p2, p3, (Node)null)
		{
		}

		internal Node(TKey p1, TValue p2, int p3, Node p4)
		{
			m_key = p1;
			m_value = p2;
			m_next = p4;
			m_hashcode = p3;
		}
	}

	private class DictionaryEnumerator : IDictionaryEnumerator, IEnumerator
	{
		private IEnumerator<KeyValuePair<TKey, TValue>> m_enumerator;

		public DictionaryEntry Entry => new DictionaryEntry(m_enumerator.Current.Key, m_enumerator.Current.Value);

		public object Key => m_enumerator.Current.Key;

		public object Value => m_enumerator.Current.Value;

		public object Current => Entry;

		internal DictionaryEnumerator(ConcurrentDictionary<TKey, TValue> p1)
		{
			m_enumerator = p1.GetEnumerator();
		}

		public bool MoveNext()
		{
			return m_enumerator.MoveNext();
		}

		public void Reset()
		{
			m_enumerator.Reset();
		}
	}

	[NonSerialized]
	private volatile Node[] m_buckets;

	[NonSerialized]
	private object[] m_locks;

	[NonSerialized]
	private volatile int[] m_countPerLock;

	private IEqualityComparer<TKey> m_comparer;

	private KeyValuePair<TKey, TValue>[] m_serializationArray;

	private int m_serializationConcurrencyLevel;

	private int m_serializationCapacity;

	private const int DEFAULT_CONCURRENCY_MULTIPLIER = 4;

	private const int DEFAULT_CAPACITY = 31;

	public TValue this[TKey p1]
	{
		get
		{
			if (!TryGetValue(p1, out var p2))
			{
				throw new KeyNotFoundException();
			}
			return p2;
		}
		set
		{
			if (p1 == null)
			{
				throw new ArgumentNullException("key");
			}
			TryAddInternal(p1, value, p3: true, p4: true, out var _);
		}
	}

	public int Count
	{
		get
		{
			int num = 0;
			int p = 0;
			try
			{
				AcquireAllLocks(ref p);
				for (int i = 0; i < m_countPerLock.Length; i++)
				{
					num += m_countPerLock[i];
				}
				return num;
			}
			finally
			{
				ReleaseLocks(0, p);
			}
		}
	}

	public bool IsEmpty
	{
		get
		{
			int p = 0;
			try
			{
				AcquireAllLocks(ref p);
				for (int i = 0; i < m_countPerLock.Length; i++)
				{
					if (m_countPerLock[i] != 0)
					{
						return false;
					}
				}
			}
			finally
			{
				ReleaseLocks(0, p);
			}
			return true;
		}
	}

	public ICollection<TKey> Keys => GetKeys();

	public ICollection<TValue> Values => GetValues();

	bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly => false;

	bool IDictionary.IsFixedSize => false;

	bool IDictionary.IsReadOnly => false;

	ICollection IDictionary.Keys => GetKeys();

	ICollection IDictionary.Values => GetValues();

	// C# has no syntax for parameterized property 'System.Collections.IDictionary.Item'.
	object IDictionary.get_Item(object p1)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException("key");
		}
		if (p1 is TKey && TryGetValue((TKey)p1, out var p2))
		{
			return p2;
		}
		return null;
	}

	void IDictionary.set_Item(object p1, object p2)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException("key");
		}
		if (!(p1 is TKey))
		{
			throw new ArgumentException(GetResource("ConcurrentDictionary_TypeOfKeyIncorrect"));
		}
		if (!(value is TValue))
		{
			throw new ArgumentException(GetResource("ConcurrentDictionary_TypeOfValueIncorrect"));
		}
		this[(TKey)p1] = (TValue)value;
	}

	bool ICollection.IsSynchronized => false;

	object ICollection.SyncRoot
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	private static int DefaultConcurrencyLevel => 4 * Environment.ProcessorCount;

	public ConcurrentDictionary()
		: this(DefaultConcurrencyLevel, 31)
	{
	}

	public ConcurrentDictionary(int p1, int p2)
		: this(p1, p2, (IEqualityComparer<TKey>)EqualityComparer<TKey>.Default)
	{
	}

	public ConcurrentDictionary(IEnumerable<KeyValuePair<TKey, TValue>> p1)
		: this(p1, (IEqualityComparer<TKey>)EqualityComparer<TKey>.Default)
	{
	}

	public ConcurrentDictionary(IEqualityComparer<TKey> p1)
		: this(DefaultConcurrencyLevel, 31, p1)
	{
	}

	public ConcurrentDictionary(IEnumerable<KeyValuePair<TKey, TValue>> p1, IEqualityComparer<TKey> p2)
		: this(DefaultConcurrencyLevel, p1, p2)
	{
	}

	public ConcurrentDictionary(int p1, IEnumerable<KeyValuePair<TKey, TValue>> p2, IEqualityComparer<TKey> p3)
		: this(p1, 31, p3)
	{
		if (p2 == null)
		{
			throw new ArgumentNullException("collection");
		}
		if (p3 == null)
		{
			throw new ArgumentNullException("comparer");
		}
		InitializeFromCollection(p2);
	}

	private void InitializeFromCollection(IEnumerable<KeyValuePair<TKey, TValue>> p1)
	{
		foreach (KeyValuePair<TKey, TValue> item in p1)
		{
			if (item.Key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (!TryAddInternal(item.Key, item.Value, p3: false, p4: false, out var _))
			{
				throw new ArgumentException(GetResource("ConcurrentDictionary_SourceContainsDuplicateKeys"));
			}
		}
	}

	public ConcurrentDictionary(int p1, int p2, IEqualityComparer<TKey> p3)
	{
		if (p1 < 1)
		{
			throw new ArgumentOutOfRangeException("concurrencyLevel", GetResource("ConcurrentDictionary_ConcurrencyLevelMustBePositive"));
		}
		if (p2 < 0)
		{
			throw new ArgumentOutOfRangeException("capacity", GetResource("ConcurrentDictionary_CapacityMustNotBeNegative"));
		}
		if (p3 == null)
		{
			throw new ArgumentNullException("comparer");
		}
		if (p2 < p1)
		{
			p2 = p1;
		}
		m_locks = new object[p1];
		for (int i = 0; i < m_locks.Length; i++)
		{
			m_locks[i] = new object();
		}
		m_countPerLock = new int[m_locks.Length];
		m_buckets = new Node[p2];
		m_comparer = p3;
	}

	public bool TryAdd(TKey p1, TValue p2)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException("key");
		}
		TValue p3;
		return TryAddInternal(p1, p2, p3: false, p4: true, out p3);
	}

	public bool ContainsKey(TKey p1)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException("key");
		}
		TValue p2;
		return TryGetValue(p1, out p2);
	}

	public bool TryRemove(TKey p1, out TValue p2)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException("key");
		}
		return TryRemoveInternal(p1, out p2, p3: false, default);
	}

	private bool TryRemoveInternal(TKey p1, out TValue p2, bool p3, TValue p4)
	{
		while (true)
		{
			Node[] buckets = m_buckets;
			GetBucketAndLockNo(m_comparer.GetHashCode(p1), out var p5, out var p6, buckets.Length);
			lock (m_locks[p6])
			{
				if (buckets != m_buckets)
				{
					continue;
				}
				Node node = null;
				for (Node node2 = m_buckets[p5]; node2 != null; node2 = node2.m_next)
				{
					if (m_comparer.Equals(node2.m_key, p1))
					{
						if (p3 && !EqualityComparer<TValue>.Default.Equals(p4, node2.m_value))
						{
							p2 = default;
							return false;
						}
						if (node == null)
						{
							m_buckets[p5] = node2.m_next;
						}
						else
						{
							node.m_next = node2.m_next;
						}
						p2 = node2.m_value;
						m_countPerLock[p6]--;
						return true;
					}
					node = node2;
				}
				break;
			}
		}
		p2 = default;
		return false;
	}

	public bool TryGetValue(TKey p1, out TValue p2)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException("key");
		}
		Node[] buckets = m_buckets;
		GetBucketAndLockNo(m_comparer.GetHashCode(p1), out var p3, out var _, buckets.Length);
		Node node = buckets[p3];
		Thread.MemoryBarrier();
		while (node != null)
		{
			if (m_comparer.Equals(node.m_key, p1))
			{
				p2 = node.m_value;
				return true;
			}
			node = node.m_next;
		}
		p2 = default;
		return false;
	}

	public bool TryUpdate(TKey p1, TValue p2, TValue p3)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException("key");
		}
		int hashCode = m_comparer.GetHashCode(p1);
		IEqualityComparer<TValue> equalityComparer = EqualityComparer<TValue>.Default;
		while (true)
		{
			Node[] buckets = m_buckets;
			GetBucketAndLockNo(hashCode, out var p4, out var p5, buckets.Length);
			lock (m_locks[p5])
			{
				if (buckets != m_buckets)
				{
					continue;
				}
				Node node = null;
				for (Node node2 = buckets[p4]; node2 != null; node2 = node2.m_next)
				{
					if (m_comparer.Equals(node2.m_key, p1))
					{
						if (equalityComparer.Equals(node2.m_value, p3))
						{
							Node node3 = new Node(node2.m_key, p2, hashCode, node2.m_next);
							if (node == null)
							{
								buckets[p4] = node3;
							}
							else
							{
								node.m_next = node3;
							}
							return true;
						}
						return false;
					}
					node = node2;
				}
				return false;
			}
		}
	}

	public void Clear()
	{
		int p = 0;
		try
		{
			AcquireAllLocks(ref p);
			m_buckets = new Node[31];
			Array.Clear(m_countPerLock, 0, m_countPerLock.Length);
		}
		finally
		{
			ReleaseLocks(0, p);
		}
	}

	void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] p1, int p2)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException("array");
		}
		if (p2 < 0)
		{
			throw new ArgumentOutOfRangeException("index", GetResource("ConcurrentDictionary_IndexIsNegative"));
		}
		int p3 = 0;
		try
		{
			AcquireAllLocks(ref p3);
			int num = 0;
			for (int i = 0; i < m_locks.Length; i++)
			{
				num += m_countPerLock[i];
			}
			if (p1.Length - num < p2 || num < 0)
			{
				throw new ArgumentException(GetResource("ConcurrentDictionary_ArrayNotLargeEnough"));
			}
			CopyToPairs(p1, p2);
		}
		finally
		{
			ReleaseLocks(0, p3);
		}
	}

	public KeyValuePair<TKey, TValue>[] ToArray()
	{
		int p = 0;
		checked
		{
			try
			{
				AcquireAllLocks(ref p);
				int num = 0;
				for (int i = 0; i < m_locks.Length; i++)
				{
					num += m_countPerLock[i];
				}
				KeyValuePair<TKey, TValue>[] array = new KeyValuePair<TKey, TValue>[num];
				CopyToPairs(array, 0);
				return array;
			}
			finally
			{
				ReleaseLocks(0, p);
			}
		}
	}

	private void CopyToPairs(KeyValuePair<TKey, TValue>[] p1, int p2)
	{
		Node[] buckets = m_buckets;
		for (int i = 0; i < buckets.Length; i++)
		{
			for (Node node = buckets[i]; node != null; node = node.m_next)
			{
				p1[p2] = new KeyValuePair<TKey, TValue>(node.m_key, node.m_value);
				p2++;
			}
		}
	}

	private void CopyToEntries(DictionaryEntry[] p1, int p2)
	{
		Node[] buckets = m_buckets;
		for (int i = 0; i < buckets.Length; i++)
		{
			for (Node node = buckets[i]; node != null; node = node.m_next)
			{
				p1[p2] = new DictionaryEntry(node.m_key, node.m_value);
				p2++;
			}
		}
	}

	private void CopyToObjects(object[] p1, int p2)
	{
		Node[] buckets = m_buckets;
		for (int i = 0; i < buckets.Length; i++)
		{
			for (Node node = buckets[i]; node != null; node = node.m_next)
			{
				p1[p2] = new KeyValuePair<TKey, TValue>(node.m_key, node.m_value);
				p2++;
			}
		}
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		Node[] buckets = m_buckets;
		for (int i = 0; i < buckets.Length; i++)
		{
			Node current = buckets[i];
			Thread.MemoryBarrier();
			while (current != null)
			{
				yield return new KeyValuePair<TKey, TValue>(current.m_key, current.m_value);
				current = current.m_next;
			}
		}
	}

	private bool TryAddInternal(TKey p1, TValue p2, bool p3, bool p4, out TValue p5)
	{
		int hashCode = m_comparer.GetHashCode(p1);
		Node[] buckets;
		bool flag;
		while (true)
		{
			buckets = m_buckets;
			GetBucketAndLockNo(hashCode, out var p6, out var p7, buckets.Length);
			flag = false;
			bool flag2 = false;
			try
			{
				if (p4)
				{
					Monitor.Enter(m_locks[p7]);
					flag2 = true;
				}
				if (buckets != m_buckets)
				{
					continue;
				}
				Node node = null;
				for (Node node2 = buckets[p6]; node2 != null; node2 = node2.m_next)
				{
					if (m_comparer.Equals(node2.m_key, p1))
					{
						if (p3)
						{
							Node node3 = new Node(node2.m_key, p2, hashCode, node2.m_next);
							if (node == null)
							{
								buckets[p6] = node3;
							}
							else
							{
								node.m_next = node3;
							}
							p5 = p2;
						}
						else
						{
							p5 = node2.m_value;
						}
						return false;
					}
					node = node2;
				}
				buckets[p6] = new Node(p1, p2, hashCode, buckets[p6]);
				checked
				{
					m_countPerLock[p7]++;
				}
				if (m_countPerLock[p7] > buckets.Length / m_locks.Length)
				{
					flag = true;
				}
				break;
			}
			finally
			{
				if (flag2)
				{
					Monitor.Exit(m_locks[p7]);
				}
			}
		}
		if (flag)
		{
			GrowTable(buckets);
		}
		p5 = p2;
		return true;
	}

	public TValue GetOrAdd(TKey p1, Func<TKey, TValue> p2)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException("key");
		}
		if (p2 == null)
		{
			throw new ArgumentNullException("valueFactory");
		}
		if (TryGetValue(p1, out var p3))
		{
			return p3;
		}
		TryAddInternal(p1, p2(p1), p3: false, p4: true, out p3);
		return p3;
	}

	public TValue GetOrAdd(TKey p1, TValue p2)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException("key");
		}
		TryAddInternal(p1, p2, p3: false, p4: true, out var p3);
		return p3;
	}

	public TValue AddOrUpdate(TKey p1, Func<TKey, TValue> p2, Func<TKey, TValue, TValue> p3)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException("key");
		}
		if (p2 == null)
		{
			throw new ArgumentNullException("addValueFactory");
		}
		if (p3 == null)
		{
			throw new ArgumentNullException("updateValueFactory");
		}
		TValue p5;
		while (true)
		{
			if (TryGetValue(p1, out var p4))
			{
				TValue val = p3(p1, p4);
				if (TryUpdate(p1, val, p4))
				{
					return val;
				}
			}
			else
			{
				TValue val = p2(p1);
				if (TryAddInternal(p1, val, p3: false, p4: true, out p5))
				{
					break;
				}
			}
		}
		return p5;
	}

	public TValue AddOrUpdate(TKey p1, TValue p2, Func<TKey, TValue, TValue> p3)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException("key");
		}
		if (p3 == null)
		{
			throw new ArgumentNullException("updateValueFactory");
		}
		TValue p5;
		while (true)
		{
			if (TryGetValue(p1, out var p4))
			{
				TValue val = p3(p1, p4);
				if (TryUpdate(p1, val, p4))
				{
					return val;
				}
			}
			else if (TryAddInternal(p1, p2, p3: false, p4: true, out p5))
			{
				break;
			}
		}
		return p5;
	}

	void IDictionary<TKey, TValue>.Add(TKey p1, TValue p2)
	{
		if (!TryAdd(p1, p2))
		{
			throw new ArgumentException(GetResource("ConcurrentDictionary_KeyAlreadyExisted"));
		}
	}

	bool IDictionary<TKey, TValue>.Remove(TKey p1)
	{
		TValue p2;
		return TryRemove(p1, out p2);
	}

	void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> p1)
	{
		((IDictionary<TKey, TValue>)this).Add(p1.Key, p1.Value);
	}

	bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> p1)
	{
		if (!TryGetValue(p1.Key, out var p2))
		{
			return false;
		}
		return EqualityComparer<TValue>.Default.Equals(p2, p1.Value);
	}

	bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> p1)
	{
		if (p1.Key == null)
		{
			throw new ArgumentNullException(GetResource("ConcurrentDictionary_ItemKeyIsNull"));
		}
		TValue p2;
		return TryRemoveInternal(p1.Key, out p2, p3: true, p1.Value);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	void IDictionary.Add(object p1, object p2)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException("key");
		}
		if (!(p1 is TKey))
		{
			throw new ArgumentException(GetResource("ConcurrentDictionary_TypeOfKeyIncorrect"));
		}
		TValue value;
		try
		{
			value = (TValue)p2;
		}
		catch (InvalidCastException)
		{
			throw new ArgumentException(GetResource("ConcurrentDictionary_TypeOfValueIncorrect"));
		}
		((IDictionary<TKey, TValue>)this).Add((TKey)p1, value);
	}

	bool IDictionary.Contains(object p1)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException("key");
		}
		if (p1 is TKey)
		{
			return ContainsKey((TKey)p1);
		}
		return false;
	}

	IDictionaryEnumerator IDictionary.GetEnumerator()
	{
		return new DictionaryEnumerator(this);
	}

	void IDictionary.Remove(object p1)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException("key");
		}
		if (p1 is TKey)
		{
			TryRemove((TKey)p1, out var _);
		}
	}

	void ICollection.CopyTo(Array p1, int p2)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException("array");
		}
		if (p2 < 0)
		{
			throw new ArgumentOutOfRangeException("index", GetResource("ConcurrentDictionary_IndexIsNegative"));
		}
		int p3 = 0;
		try
		{
			AcquireAllLocks(ref p3);
			int num = 0;
			for (int i = 0; i < m_locks.Length; i++)
			{
				num += m_countPerLock[i];
			}
			if (p1.Length - num < p2 || num < 0)
			{
				throw new ArgumentException(GetResource("ConcurrentDictionary_ArrayNotLargeEnough"));
			}
			if (p1 is KeyValuePair<TKey, TValue>[] p4)
			{
				CopyToPairs(p4, p2);
				return;
			}
			if (p1 is DictionaryEntry[] p5)
			{
				CopyToEntries(p5, p2);
				return;
			}
			if (p1 is object[] p6)
			{
				CopyToObjects(p6, p2);
				return;
			}
			throw new ArgumentException(GetResource("ConcurrentDictionary_ArrayIncorrectType"), "array");
		}
		finally
		{
			ReleaseLocks(0, p3);
		}
	}

	private void GrowTable(Node[] p1)
	{
		int p2 = 0;
		checked
		{
			try
			{
				AcquireLocks(0, 1, ref p2);
				if (p1 != m_buckets)
				{
					return;
				}
				int i;
				try
				{
					for (i = p1.Length * 2 + 1; unchecked(i % 3 == 0 || i % 5 == 0 || i % 7 == 0); i += 2)
					{
					}
				}
				catch (OverflowException)
				{
					return;
				}
				Node[] array = new Node[i];
				int[] array2 = new int[m_locks.Length];
				AcquireLocks(1, m_locks.Length, ref p2);
				for (int j = 0; j < p1.Length; j = unchecked(j + 1))
				{
					Node node = p1[j];
					while (node != null)
					{
						Node next = node.m_next;
						GetBucketAndLockNo(node.m_hashcode, out var p3, out var p4, array.Length);
						array[p3] = new Node(node.m_key, node.m_value, node.m_hashcode, array[p3]);
						array2[p4]++;
						node = next;
					}
				}
				m_buckets = array;
				m_countPerLock = array2;
			}
			finally
			{
				ReleaseLocks(0, p2);
			}
		}
	}

	private void GetBucketAndLockNo(int p1, out int p2, out int p3, int p4)
	{
		p2 = (p1 & 0x7FFFFFFF) % p4;
		p3 = p2 % m_locks.Length;
	}

	private void AcquireAllLocks(ref int p1)
	{
		AcquireLocks(0, m_locks.Length, ref p1);
	}

	private void AcquireLocks(int p1, int p2, ref int p3)
	{
		for (int i = p1; i < p2; i++)
		{
			bool flag = false;
			try
			{
				Monitor.Enter(m_locks[i]);
				flag = true;
			}
			finally
			{
				if (flag)
				{
					p3++;
				}
			}
		}
	}

	private void ReleaseLocks(int p1, int p2)
	{
		for (int i = p1; i < p2; i++)
		{
			Monitor.Exit(m_locks[i]);
		}
	}

	private ReadOnlyCollection<TKey> GetKeys()
	{
		int p = 0;
		try
		{
			AcquireAllLocks(ref p);
			List<TKey> list = new List<TKey>();
			for (int i = 0; i < m_buckets.Length; i++)
			{
				for (Node node = m_buckets[i]; node != null; node = node.m_next)
				{
					list.Add(node.m_key);
				}
			}
			return new ReadOnlyCollection<TKey>(list);
		}
		finally
		{
			ReleaseLocks(0, p);
		}
	}

	private ReadOnlyCollection<TValue> GetValues()
	{
		int p = 0;
		try
		{
			AcquireAllLocks(ref p);
			List<TValue> list = new List<TValue>();
			for (int i = 0; i < m_buckets.Length; i++)
			{
				for (Node node = m_buckets[i]; node != null; node = node.m_next)
				{
					list.Add(node.m_value);
				}
			}
			return new ReadOnlyCollection<TValue>(list);
		}
		finally
		{
			ReleaseLocks(0, p);
		}
	}

	[Conditional("DEBUG")]
	private void Assert(bool p1)
	{
		if (!p1)
		{
			throw new Exception("Assertion failed.");
		}
	}

	private string GetResource(string p1)
	{
		return p1;
	}

	[OnSerializing]
	private void OnSerializing(StreamingContext p1)
	{
		m_serializationArray = ToArray();
		m_serializationConcurrencyLevel = m_locks.Length;
		m_serializationCapacity = m_buckets.Length;
	}

	[OnDeserialized]
	private void OnDeserialized(StreamingContext p1)
	{
		KeyValuePair<TKey, TValue>[] serializationArray = m_serializationArray;
		m_buckets = new Node[m_serializationCapacity];
		m_countPerLock = new int[m_serializationConcurrencyLevel];
		m_locks = new object[m_serializationConcurrencyLevel];
		for (int i = 0; i < m_locks.Length; i++)
		{
			m_locks[i] = new object();
		}
		InitializeFromCollection(serializationArray);
		m_serializationArray = null;
	}
}
