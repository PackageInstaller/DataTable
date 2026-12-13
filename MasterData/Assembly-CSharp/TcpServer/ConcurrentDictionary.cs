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

		internal Node(TKey _1, TValue _1, int _1)
			: this(_1, _1, _1, (Node)null)
		{
		}

		internal Node(TKey _1, TValue _1, int _1, Node _1)
		{
			m_key = _1;
			m_value = _1;
			m_next = _1;
			m_hashcode = _1;
		}
	}

	private class DictionaryEnumerator : IDictionaryEnumerator, IEnumerator
	{
		private IEnumerator<KeyValuePair<TKey, TValue>> m_enumerator;

		public DictionaryEntry Entry => new DictionaryEntry(m_enumerator.Current.Key, m_enumerator.Current.Value);

		public object Key => m_enumerator.Current.Key;

		public object Value => m_enumerator.Current.Value;

		public object Current => Entry;

		internal DictionaryEnumerator(ConcurrentDictionary<TKey, TValue> _1)
		{
			m_enumerator = _1.GetEnumerator();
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

	public TValue this[TKey _1]
	{
		get
		{
			if (!TryGetValue(_1, out var _2))
			{
				throw new KeyNotFoundException();
			}
			return _2;
		}
		set
		{
			if (_1 == null)
			{
				throw new ArgumentNullException("key");
			}
			TryAddInternal(_1, value, _1: true, _1: true, out var _);
		}
	}

	public int Count
	{
		get
		{
			int num = 0;
			int  = 0;
			try
			{
				AcquireAllLocks(ref );
				for (int i = 0; i < m_countPerLock.Length; i++)
				{
					num += m_countPerLock[i];
				}
				return num;
			}
			finally
			{
				ReleaseLocks(0, );
			}
		}
	}

	public bool IsEmpty
	{
		get
		{
			int  = 0;
			try
			{
				AcquireAllLocks(ref );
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
				ReleaseLocks(0, );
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
	object IDictionary.get_Item(object _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("key");
		}
		if (_1 is TKey && TryGetValue((TKey)_1, out var _2))
		{
			return _2;
		}
		return null;
	}

	void IDictionary.set_Item(object _1, object _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("key");
		}
		if (!(_1 is TKey))
		{
			throw new ArgumentException(GetResource("ConcurrentDictionary_TypeOfKeyIncorrect"));
		}
		if (!(value is TValue))
		{
			throw new ArgumentException(GetResource("ConcurrentDictionary_TypeOfValueIncorrect"));
		}
		this[(TKey)_1] = (TValue)value;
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

	public ConcurrentDictionary(int _1, int _1)
		: this(_1, _1, (IEqualityComparer<TKey>)EqualityComparer<TKey>.Default)
	{
	}

	public ConcurrentDictionary(IEnumerable<KeyValuePair<TKey, TValue>> _1)
		: this(_1, (IEqualityComparer<TKey>)EqualityComparer<TKey>.Default)
	{
	}

	public ConcurrentDictionary(IEqualityComparer<TKey> _1)
		: this(DefaultConcurrencyLevel, 31, _1)
	{
	}

	public ConcurrentDictionary(IEnumerable<KeyValuePair<TKey, TValue>> _1, IEqualityComparer<TKey> _1)
		: this(DefaultConcurrencyLevel, _1, _1)
	{
	}

	public ConcurrentDictionary(int _1, IEnumerable<KeyValuePair<TKey, TValue>> _1, IEqualityComparer<TKey> _1)
		: this(_1, 31, _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("collection");
		}
		if (_1 == null)
		{
			throw new ArgumentNullException("comparer");
		}
		InitializeFromCollection(_1);
	}

	private void InitializeFromCollection(IEnumerable<KeyValuePair<TKey, TValue>> _1)
	{
		foreach (KeyValuePair<TKey, TValue> item in _1)
		{
			if (item.Key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (!TryAddInternal(item.Key, item.Value, _1: false, _1: false, out var _))
			{
				throw new ArgumentException(GetResource("ConcurrentDictionary_SourceContainsDuplicateKeys"));
			}
		}
	}

	public ConcurrentDictionary(int _1, int _1, IEqualityComparer<TKey> _1)
	{
		if (_1 < 1)
		{
			throw new ArgumentOutOfRangeException("concurrencyLevel", GetResource("ConcurrentDictionary_ConcurrencyLevelMustBePositive"));
		}
		if (_1 < 0)
		{
			throw new ArgumentOutOfRangeException("capacity", GetResource("ConcurrentDictionary_CapacityMustNotBeNegative"));
		}
		if (_1 == null)
		{
			throw new ArgumentNullException("comparer");
		}
		if (_1 < _1)
		{
			_1 = _1;
		}
		m_locks = new object[_1];
		for (int i = 0; i < m_locks.Length; i++)
		{
			m_locks[i] = new object();
		}
		m_countPerLock = new int[m_locks.Length];
		m_buckets = new Node[_1];
		m_comparer = _1;
	}

	public bool TryAdd(TKey _1, TValue _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("key");
		}
		TValue _2;
		return TryAddInternal(_1, _1, _1: false, _1: true, out _2);
	}

	public bool ContainsKey(TKey _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("key");
		}
		TValue _2;
		return TryGetValue(_1, out _2);
	}

	public bool TryRemove(TKey _1, out TValue _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("key");
		}
		return TryRemoveInternal(_1, out _1, _1: false, default);
	}

	private bool TryRemoveInternal(TKey _1, out TValue _1, bool _1, TValue _1)
	{
		while (true)
		{
			Node[] buckets = m_buckets;
			GetBucketAndLockNo(m_comparer.GetHashCode(_1), out var _2, out var _3, buckets.Length);
			lock (m_locks[_3])
			{
				if (buckets != m_buckets)
				{
					continue;
				}
				Node node = null;
				for (Node node2 = m_buckets[_2]; node2 != null; node2 = node2.m_next)
				{
					if (m_comparer.Equals(node2.m_key, _1))
					{
						if (_1 && !EqualityComparer<TValue>.Default.Equals(_1, node2.m_value))
						{
							_1 = default;
							return false;
						}
						if (node == null)
						{
							m_buckets[_2] = node2.m_next;
						}
						else
						{
							node.m_next = node2.m_next;
						}
						_1 = node2.m_value;
						m_countPerLock[_3]--;
						return true;
					}
					node = node2;
				}
				break;
			}
		}
		_1 = default;
		return false;
	}

	public bool TryGetValue(TKey _1, out TValue _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("key");
		}
		Node[] buckets = m_buckets;
		GetBucketAndLockNo(m_comparer.GetHashCode(_1), out var _2, out var _, buckets.Length);
		Node node = buckets[_2];
		Thread.MemoryBarrier();
		while (node != null)
		{
			if (m_comparer.Equals(node.m_key, _1))
			{
				_1 = node.m_value;
				return true;
			}
			node = node.m_next;
		}
		_1 = default;
		return false;
	}

	public bool TryUpdate(TKey _1, TValue _1, TValue _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("key");
		}
		int hashCode = m_comparer.GetHashCode(_1);
		IEqualityComparer<TValue> equalityComparer = EqualityComparer<TValue>.Default;
		while (true)
		{
			Node[] buckets = m_buckets;
			GetBucketAndLockNo(hashCode, out var _2, out var _3, buckets.Length);
			lock (m_locks[_3])
			{
				if (buckets != m_buckets)
				{
					continue;
				}
				Node node = null;
				for (Node node2 = buckets[_2]; node2 != null; node2 = node2.m_next)
				{
					if (m_comparer.Equals(node2.m_key, _1))
					{
						if (equalityComparer.Equals(node2.m_value, _1))
						{
							Node node3 = new Node(node2.m_key, _1, hashCode, node2.m_next);
							if (node == null)
							{
								buckets[_2] = node3;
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
		int  = 0;
		try
		{
			AcquireAllLocks(ref );
			m_buckets = new Node[31];
			Array.Clear(m_countPerLock, 0, m_countPerLock.Length);
		}
		finally
		{
			ReleaseLocks(0, );
		}
	}

	void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] _1, int _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("array");
		}
		if (_1 < 0)
		{
			throw new ArgumentOutOfRangeException("index", GetResource("ConcurrentDictionary_IndexIsNegative"));
		}
		int _2 = 0;
		try
		{
			AcquireAllLocks(ref _2);
			int num = 0;
			for (int i = 0; i < m_locks.Length; i++)
			{
				num += m_countPerLock[i];
			}
			if (_1.Length - num < _1 || num < 0)
			{
				throw new ArgumentException(GetResource("ConcurrentDictionary_ArrayNotLargeEnough"));
			}
			CopyToPairs(_1, _1);
		}
		finally
		{
			ReleaseLocks(0, _2);
		}
	}

	public KeyValuePair<TKey, TValue>[] ToArray()
	{
		int  = 0;
		checked
		{
			try
			{
				AcquireAllLocks(ref );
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
				ReleaseLocks(0, );
			}
		}
	}

	private void CopyToPairs(KeyValuePair<TKey, TValue>[] _1, int _1)
	{
		Node[] buckets = m_buckets;
		for (int i = 0; i < buckets.Length; i++)
		{
			for (Node node = buckets[i]; node != null; node = node.m_next)
			{
				_1[_1] = new KeyValuePair<TKey, TValue>(node.m_key, node.m_value);
				_1++;
			}
		}
	}

	private void CopyToEntries(DictionaryEntry[] _1, int _1)
	{
		Node[] buckets = m_buckets;
		for (int i = 0; i < buckets.Length; i++)
		{
			for (Node node = buckets[i]; node != null; node = node.m_next)
			{
				_1[_1] = new DictionaryEntry(node.m_key, node.m_value);
				_1++;
			}
		}
	}

	private void CopyToObjects(object[] _1, int _1)
	{
		Node[] buckets = m_buckets;
		for (int i = 0; i < buckets.Length; i++)
		{
			for (Node node = buckets[i]; node != null; node = node.m_next)
			{
				_1[_1] = new KeyValuePair<TKey, TValue>(node.m_key, node.m_value);
				_1++;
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

	private bool TryAddInternal(TKey _1, TValue _1, bool _1, bool _1, out TValue _1)
	{
		int hashCode = m_comparer.GetHashCode(_1);
		Node[] buckets;
		bool flag;
		while (true)
		{
			buckets = m_buckets;
			GetBucketAndLockNo(hashCode, out var _2, out var _3, buckets.Length);
			flag = false;
			bool flag2 = false;
			try
			{
				if (_1)
				{
					Monitor.Enter(m_locks[_3]);
					flag2 = true;
				}
				if (buckets != m_buckets)
				{
					continue;
				}
				Node node = null;
				for (Node node2 = buckets[_2]; node2 != null; node2 = node2.m_next)
				{
					if (m_comparer.Equals(node2.m_key, _1))
					{
						if (_1)
						{
							Node node3 = new Node(node2.m_key, _1, hashCode, node2.m_next);
							if (node == null)
							{
								buckets[_2] = node3;
							}
							else
							{
								node.m_next = node3;
							}
							_1 = _1;
						}
						else
						{
							_1 = node2.m_value;
						}
						return false;
					}
					node = node2;
				}
				buckets[_2] = new Node(_1, _1, hashCode, buckets[_2]);
				checked
				{
					m_countPerLock[_3]++;
				}
				if (m_countPerLock[_3] > buckets.Length / m_locks.Length)
				{
					flag = true;
				}
				break;
			}
			finally
			{
				if (flag2)
				{
					Monitor.Exit(m_locks[_3]);
				}
			}
		}
		if (flag)
		{
			GrowTable(buckets);
		}
		_1 = _1;
		return true;
	}

	public TValue GetOrAdd(TKey _1, Func<TKey, TValue> _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("key");
		}
		if (_1 == null)
		{
			throw new ArgumentNullException("valueFactory");
		}
		if (TryGetValue(_1, out var _2))
		{
			return _2;
		}
		TryAddInternal(_1, _1(_1), _1: false, _1: true, out _2);
		return _2;
	}

	public TValue GetOrAdd(TKey _1, TValue _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("key");
		}
		TryAddInternal(_1, _1, _1: false, _1: true, out var _2);
		return _2;
	}

	public TValue AddOrUpdate(TKey _1, Func<TKey, TValue> _1, Func<TKey, TValue, TValue> _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("key");
		}
		if (_1 == null)
		{
			throw new ArgumentNullException("addValueFactory");
		}
		if (_1 == null)
		{
			throw new ArgumentNullException("updateValueFactory");
		}
		TValue _3;
		while (true)
		{
			if (TryGetValue(_1, out var _2))
			{
				TValue val = _1(_1, _2);
				if (TryUpdate(_1, val, _2))
				{
					return val;
				}
			}
			else
			{
				TValue val = _1(_1);
				if (TryAddInternal(_1, val, _1: false, _1: true, out _3))
				{
					break;
				}
			}
		}
		return _3;
	}

	public TValue AddOrUpdate(TKey _1, TValue _1, Func<TKey, TValue, TValue> _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("key");
		}
		if (_1 == null)
		{
			throw new ArgumentNullException("updateValueFactory");
		}
		TValue _3;
		while (true)
		{
			if (TryGetValue(_1, out var _2))
			{
				TValue val = _1(_1, _2);
				if (TryUpdate(_1, val, _2))
				{
					return val;
				}
			}
			else if (TryAddInternal(_1, _1, _1: false, _1: true, out _3))
			{
				break;
			}
		}
		return _3;
	}

	void IDictionary<TKey, TValue>.Add(TKey _1, TValue _1)
	{
		if (!TryAdd(_1, _1))
		{
			throw new ArgumentException(GetResource("ConcurrentDictionary_KeyAlreadyExisted"));
		}
	}

	bool IDictionary<TKey, TValue>.Remove(TKey _1)
	{
		TValue _2;
		return TryRemove(_1, out _2);
	}

	void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> _1)
	{
		((IDictionary<TKey, TValue>)this).Add(_1.Key, _1.Value);
	}

	bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> _1)
	{
		if (!TryGetValue(_1.Key, out var _2))
		{
			return false;
		}
		return EqualityComparer<TValue>.Default.Equals(_2, _1.Value);
	}

	bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> _1)
	{
		if (_1.Key == null)
		{
			throw new ArgumentNullException(GetResource("ConcurrentDictionary_ItemKeyIsNull"));
		}
		TValue _2;
		return TryRemoveInternal(_1.Key, out _2, _1: true, _1.Value);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	void IDictionary.Add(object _1, object _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("key");
		}
		if (!(_1 is TKey))
		{
			throw new ArgumentException(GetResource("ConcurrentDictionary_TypeOfKeyIncorrect"));
		}
		TValue value;
		try
		{
			value = (TValue)_1;
		}
		catch (InvalidCastException)
		{
			throw new ArgumentException(GetResource("ConcurrentDictionary_TypeOfValueIncorrect"));
		}
		((IDictionary<TKey, TValue>)this).Add((TKey)_1, value);
	}

	bool IDictionary.Contains(object _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("key");
		}
		if (_1 is TKey)
		{
			return ContainsKey((TKey)_1);
		}
		return false;
	}

	IDictionaryEnumerator IDictionary.GetEnumerator()
	{
		return new DictionaryEnumerator(this);
	}

	void IDictionary.Remove(object _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("key");
		}
		if (_1 is TKey)
		{
			TryRemove((TKey)_1, out var _);
		}
	}

	void ICollection.CopyTo(Array _1, int _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("array");
		}
		if (_1 < 0)
		{
			throw new ArgumentOutOfRangeException("index", GetResource("ConcurrentDictionary_IndexIsNegative"));
		}
		int _2 = 0;
		try
		{
			AcquireAllLocks(ref _2);
			int num = 0;
			for (int i = 0; i < m_locks.Length; i++)
			{
				num += m_countPerLock[i];
			}
			if (_1.Length - num < _1 || num < 0)
			{
				throw new ArgumentException(GetResource("ConcurrentDictionary_ArrayNotLargeEnough"));
			}
			if (_1 is KeyValuePair<TKey, TValue>[] array)
			{
				CopyToPairs(array, _1);
				return;
			}
			if (_1 is DictionaryEntry[] array2)
			{
				CopyToEntries(array2, _1);
				return;
			}
			if (_1 is object[] array3)
			{
				CopyToObjects(array3, _1);
				return;
			}
			throw new ArgumentException(GetResource("ConcurrentDictionary_ArrayIncorrectType"), "array");
		}
		finally
		{
			ReleaseLocks(0, _2);
		}
	}

	private void GrowTable(Node[] _1)
	{
		int _2 = 0;
		checked
		{
			try
			{
				AcquireLocks(0, 1, ref _2);
				if (_1 != m_buckets)
				{
					return;
				}
				int i;
				try
				{
					for (i = _1.Length * 2 + 1; unchecked(i % 3 == 0 || i % 5 == 0 || i % 7 == 0); i += 2)
					{
					}
				}
				catch (OverflowException)
				{
					return;
				}
				Node[] array = new Node[i];
				int[] array2 = new int[m_locks.Length];
				AcquireLocks(1, m_locks.Length, ref _2);
				for (int j = 0; j < _1.Length; j = unchecked(j + 1))
				{
					Node node = _1[j];
					while (node != null)
					{
						Node next = node.m_next;
						GetBucketAndLockNo(node.m_hashcode, out var _3, out var _4, array.Length);
						array[_3] = new Node(node.m_key, node.m_value, node.m_hashcode, array[_3]);
						array2[_4]++;
						node = next;
					}
				}
				m_buckets = array;
				m_countPerLock = array2;
			}
			finally
			{
				ReleaseLocks(0, _2);
			}
		}
	}

	private void GetBucketAndLockNo(int _1, out int _1, out int _1, int _1)
	{
		_1 = (_1 & 0x7FFFFFFF) % _1;
		_1 %= m_locks.Length;
	}

	private void AcquireAllLocks(ref int _1)
	{
		AcquireLocks(0, m_locks.Length, ref _1);
	}

	private void AcquireLocks(int _1, int _1, ref int _1)
	{
		for (int i = _1; i < _1; i++)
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
					_1++;
				}
			}
		}
	}

	private void ReleaseLocks(int _1, int _1)
	{
		for (int i = _1; i < _1; i++)
		{
			Monitor.Exit(m_locks[i]);
		}
	}

	private ReadOnlyCollection<TKey> GetKeys()
	{
		int  = 0;
		try
		{
			AcquireAllLocks(ref );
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
			ReleaseLocks(0, );
		}
	}

	private ReadOnlyCollection<TValue> GetValues()
	{
		int  = 0;
		try
		{
			AcquireAllLocks(ref );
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
			ReleaseLocks(0, );
		}
	}

	[Conditional("DEBUG")]
	private void Assert(bool _1)
	{
		if (!_1)
		{
			throw new Exception("Assertion failed.");
		}
	}

	private string GetResource(string _1)
	{
		return _1;
	}

	[OnSerializing]
	private void OnSerializing(StreamingContext _1)
	{
		m_serializationArray = ToArray();
		m_serializationConcurrencyLevel = m_locks.Length;
		m_serializationCapacity = m_buckets.Length;
	}

	[OnDeserialized]
	private void OnDeserialized(StreamingContext _1)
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
