using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using UnityEngine;

namespace UniRx;

[Serializable]
public class ReactiveDictionary<TKey, TValue> : IReactiveDictionary<TKey, TValue>, IReadOnlyReactiveDictionary<TKey, TValue>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IDictionary, ICollection, IDisposable, ISerializable, IDeserializationCallback
{
	[NonSerialized]
	private bool isDisposed;

	[SerializeField]
	private readonly Dictionary<TKey, TValue> inner;

	private bool disposedValue;

	[NonSerialized]
	private Subject<int> countChanged;

	[NonSerialized]
	private Subject<Unit> collectionReset;

	[NonSerialized]
	private Subject<DictionaryAddEvent<TKey, TValue>> dictionaryAdd;

	[NonSerialized]
	private Subject<DictionaryRemoveEvent<TKey, TValue>> dictionaryRemove;

	[NonSerialized]
	private Subject<DictionaryReplaceEvent<TKey, TValue>> dictionaryReplace;

	public TValue this[TKey key]
	{
		get
		{
			return inner.get_Item(key);
		}
		set
		{
			if (TryGetValue(key, out var value2))
			{
				inner.set_Item(key, value);
				if (dictionaryReplace != null)
				{
					dictionaryReplace.OnNext(new DictionaryReplaceEvent<TKey, TValue>(key, value2, value));
				}
				return;
			}
			inner.set_Item(key, value);
			if (dictionaryAdd != null)
			{
				dictionaryAdd.OnNext(new DictionaryAddEvent<TKey, TValue>(key, value));
			}
			if (countChanged != null)
			{
				countChanged.OnNext(Count);
			}
		}
	}

	public int Count => inner.Count;

	public Dictionary<TKey, TValue>.KeyCollection Keys
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAF*/;
		}
	}

	public Dictionary<TKey, TValue>.ValueCollection Values
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAF*/;
		}
	}

	// C# has no syntax for parameterized property 'System.Collections.IDictionary.Item'.
	object IDictionary.get_Item(object key)
	{
		return this[(TKey)key];
	}

	void IDictionary.set_Item(object key, object value)
	{
		this[(TKey)key] = (TValue)value;
	}

	bool IDictionary.IsFixedSize => ((IDictionary)inner).IsFixedSize;

	bool IDictionary.IsReadOnly => ((IDictionary)inner).IsReadOnly;

	bool ICollection.IsSynchronized => ((ICollection)inner).IsSynchronized;

	ICollection IDictionary.Keys => ((IDictionary)inner).Keys;

	object ICollection.SyncRoot => ((ICollection)inner).SyncRoot;

	ICollection IDictionary.Values => ((IDictionary)inner).Values;

	bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly => ((ICollection<KeyValuePair<TKey, TValue>>)inner).IsReadOnly;

	ICollection<TKey> IDictionary<TKey, TValue>.Keys
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAF*/;
		}
	}

	ICollection<TValue> IDictionary<TKey, TValue>.Values
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAF*/;
		}
	}

	public ReactiveDictionary()
	{
		inner = new Dictionary<TKey, TValue>();
	}

	public ReactiveDictionary(IEqualityComparer<TKey> comparer)
	{
		inner = new Dictionary<TKey, TValue>(comparer);
	}

	public ReactiveDictionary(Dictionary<TKey, TValue> innerDictionary)
	{
		inner = innerDictionary;
	}

	public void Add(TKey key, TValue value)
	{
		inner.Add(key, value);
		if (dictionaryAdd != null)
		{
			dictionaryAdd.OnNext(new DictionaryAddEvent<TKey, TValue>(key, value));
		}
		if (countChanged != null)
		{
			countChanged.OnNext(Count);
		}
	}

	public void Clear()
	{
		int count = Count;
		inner.Clear();
		if (collectionReset != null)
		{
			collectionReset.OnNext(Unit.Default);
		}
		if (count > 0 && countChanged != null)
		{
			countChanged.OnNext(Count);
		}
	}

	public bool Remove(TKey key)
	{
		if (inner.TryGetValue(key, out var value))
		{
			bool flag = inner.Remove(key);
			if (flag)
			{
				if (dictionaryRemove != null)
				{
					dictionaryRemove.OnNext(new DictionaryRemoveEvent<TKey, TValue>(key, value));
				}
				if (countChanged != null)
				{
					countChanged.OnNext(Count);
				}
			}
			return flag;
		}
		return false;
	}

	public bool ContainsKey(TKey key)
	{
		return inner.ContainsKey(key);
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		return inner.TryGetValue(key, out value);
	}

	public Dictionary<TKey, TValue>.Enumerator GetEnumerator()
	{
		return inner.GetEnumerator();
	}

	private void DisposeSubject<TSubject>(ref Subject<TSubject> subject)
	{
		//Discarded unreachable code: IL_0004
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (int.MinValue == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0016: Stack underflow*/ > 2)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0017: Stack underflow*/>> (int)/*Error near IL_0017: Stack underflow*/;
		/*Error near IL_0017: Unknown opcode: 0xEC*/;
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposedValue)
		{
			if (disposing)
			{
				DisposeSubject(ref countChanged);
				DisposeSubject(ref collectionReset);
				DisposeSubject(ref dictionaryAdd);
				DisposeSubject(ref dictionaryRemove);
				DisposeSubject(ref dictionaryReplace);
			}
			disposedValue = true;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	public IObservable<int> ObserveCountChanged(bool notifyCurrentCount = false)
	{
		if (isDisposed)
		{
			return Observable.Empty<int>();
		}
		Subject<int> subject = countChanged ?? (countChanged = new Subject<int>());
		if (notifyCurrentCount)
		{
			return subject.StartWith(() => Count);
		}
		return subject;
	}

	public IObservable<Unit> ObserveReset()
	{
		if (isDisposed)
		{
			return Observable.Empty<Unit>();
		}
		return collectionReset ?? (collectionReset = new Subject<Unit>());
	}

	public IObservable<DictionaryAddEvent<TKey, TValue>> ObserveAdd()
	{
		if (isDisposed)
		{
			return Observable.Empty<DictionaryAddEvent<TKey, TValue>>();
		}
		return dictionaryAdd ?? (dictionaryAdd = new Subject<DictionaryAddEvent<TKey, TValue>>());
	}

	public IObservable<DictionaryRemoveEvent<TKey, TValue>> ObserveRemove()
	{
		if (isDisposed)
		{
			return Observable.Empty<DictionaryRemoveEvent<TKey, TValue>>();
		}
		return dictionaryRemove ?? (dictionaryRemove = new Subject<DictionaryRemoveEvent<TKey, TValue>>());
	}

	public IObservable<DictionaryReplaceEvent<TKey, TValue>> ObserveReplace()
	{
		if (isDisposed)
		{
			return Observable.Empty<DictionaryReplaceEvent<TKey, TValue>>();
		}
		return dictionaryReplace ?? (dictionaryReplace = new Subject<DictionaryReplaceEvent<TKey, TValue>>());
	}

	void IDictionary.Add(object key, object value)
	{
		Add((TKey)key, (TValue)value);
	}

	bool IDictionary.Contains(object key)
	{
		return ((IDictionary)inner).Contains(key);
	}

	void ICollection.CopyTo(Array array, int index)
	{
		((ICollection)inner).CopyTo(array, index);
	}

	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		((ISerializable)inner).GetObjectData(info, context);
	}

	public void OnDeserialization(object sender)
	{
		((IDeserializationCallback)inner).OnDeserialization(sender);
	}

	void IDictionary.Remove(object key)
	{
		Remove((TKey)key);
	}

	void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> item)
	{
		Add(item.Key, item.Value);
	}

	bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> item)
	{
		return ((ICollection<KeyValuePair<TKey, TValue>>)inner).Contains(item);
	}

	void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		((ICollection<KeyValuePair<TKey, TValue>>)inner).CopyTo(array, arrayIndex);
	}

	IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
	{
		return ((IEnumerable<KeyValuePair<TKey, TValue>>)inner).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return inner.GetEnumerator();
	}

	bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> item)
	{
		if (TryGetValue(item.Key, out var value) && EqualityComparer<TValue>.Default.Equals(value, item.Value))
		{
			Remove(item.Key);
			return true;
		}
		return false;
	}

	IDictionaryEnumerator IDictionary.GetEnumerator()
	{
		return ((IDictionary)inner).GetEnumerator();
	}
}
