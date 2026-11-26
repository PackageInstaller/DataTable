using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Azur.Gameplay.Core.Misc;

[Serializable]
[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(DictionaryDebugView<, >))]
public class BiDictionary<TFirst, TSecond> : IDictionary<TFirst, TSecond>, ICollection<KeyValuePair<TFirst, TSecond>>, IEnumerable<KeyValuePair<TFirst, TSecond>>, IEnumerable, IReadOnlyDictionary<TFirst, TSecond>, IReadOnlyCollection<KeyValuePair<TFirst, TSecond>>, IDictionary, ICollection
{
	private class ReverseDictionary : IDictionary<TSecond, TFirst>, ICollection<KeyValuePair<TSecond, TFirst>>, IEnumerable<KeyValuePair<TSecond, TFirst>>, IEnumerable, IReadOnlyDictionary<TSecond, TFirst>, IReadOnlyCollection<KeyValuePair<TSecond, TFirst>>, IDictionary, ICollection
	{
		private readonly BiDictionary<TFirst, TSecond> _owner;

		public int Count => _owner._secondToFirst.Count;

		object ICollection.SyncRoot => ((ICollection)_owner._secondToFirst).SyncRoot;

		bool ICollection.IsSynchronized => ((ICollection)_owner._secondToFirst).IsSynchronized;

		bool IDictionary.IsFixedSize => ((IDictionary)_owner._secondToFirst).IsFixedSize;

		public bool IsReadOnly
		{
			get
			{
				if (!_owner._secondToFirst.IsReadOnly)
				{
					return _owner._firstToSecond.IsReadOnly;
				}
				return true;
			}
		}

		public TFirst this[TSecond key]
		{
			get
			{
				return _owner._secondToFirst.get_Item(key);
			}
			set
			{
				_owner._secondToFirst.set_Item(key, value);
				_owner._firstToSecond.set_Item(value, key);
			}
		}

		// C# has no syntax for parameterized property 'System.Collections.IDictionary.Item'.
		object IDictionary.get_Item(object key)
		{
			return ((IDictionary)_owner._secondToFirst).get_Item(key);
		}

		void IDictionary.set_Item(object key, object value)
		{
			((IDictionary)_owner._secondToFirst).set_Item(key, value);
			((IDictionary)_owner._firstToSecond).set_Item(value, key);
		}

		public ICollection<TSecond> Keys => _owner._secondToFirst.Keys;

		ICollection IDictionary.Keys => ((IDictionary)_owner._secondToFirst).Keys;

		IEnumerable<TSecond> IReadOnlyDictionary<TSecond, TFirst>.Keys => ((IReadOnlyDictionary<TSecond, TFirst>)_owner._secondToFirst).Keys;

		public ICollection<TFirst> Values => _owner._secondToFirst.Values;

		ICollection IDictionary.Values => ((IDictionary)_owner._secondToFirst).Values;

		IEnumerable<TFirst> IReadOnlyDictionary<TSecond, TFirst>.Values => ((IReadOnlyDictionary<TSecond, TFirst>)_owner._secondToFirst).Values;

		public ReverseDictionary(BiDictionary<TFirst, TSecond> owner)
		{
			_owner = owner;
		}

		public IEnumerator<KeyValuePair<TSecond, TFirst>> GetEnumerator()
		{
			return _owner._secondToFirst.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return ((IDictionary)_owner._secondToFirst).GetEnumerator();
		}

		public void Add(TSecond key, TFirst value)
		{
			_owner._secondToFirst.Add(key, value);
			_owner._firstToSecond.Add(value, key);
		}

		void IDictionary.Add(object key, object value)
		{
			((IDictionary)_owner._secondToFirst).Add(key, value);
			((IDictionary)_owner._firstToSecond).Add(value, key);
		}

		public void Add(KeyValuePair<TSecond, TFirst> item)
		{
			_owner._secondToFirst.Add(item);
			_owner._firstToSecond.Add(item.Reverse());
		}

		public bool ContainsKey(TSecond key)
		{
			return _owner._secondToFirst.ContainsKey(key);
		}

		public bool Contains(KeyValuePair<TSecond, TFirst> item)
		{
			return _owner._secondToFirst.Contains(item);
		}

		public bool TryGetValue(TSecond key, out TFirst value)
		{
			return _owner._secondToFirst.TryGetValue(key, out value);
		}

		public bool Remove(TSecond key)
		{
			if (_owner._secondToFirst.TryGetValue(key, out var value))
			{
				_owner._secondToFirst.Remove(key);
				_owner._firstToSecond.Remove(value);
				return true;
			}
			return false;
		}

		void IDictionary.Remove(object key)
		{
			IDictionary dictionary = (IDictionary)_owner._secondToFirst;
			if (dictionary.Contains(key))
			{
				object key2 = dictionary.get_Item(key);
				dictionary.Remove(key);
				((IDictionary)_owner._firstToSecond).Remove(key2);
			}
		}

		public bool Remove(KeyValuePair<TSecond, TFirst> item)
		{
			return _owner._secondToFirst.Remove(item);
		}

		public bool Contains(object key)
		{
			return ((IDictionary)_owner._secondToFirst).Contains(key);
		}

		public void Clear()
		{
			_owner._secondToFirst.Clear();
			_owner._firstToSecond.Clear();
		}

		public void CopyTo(KeyValuePair<TSecond, TFirst>[] array, int arrayIndex)
		{
			_owner._secondToFirst.CopyTo(array, arrayIndex);
		}

		void ICollection.CopyTo(Array array, int index)
		{
			((IDictionary)_owner._secondToFirst).CopyTo(array, index);
		}
	}

	private readonly IDictionary<TFirst, TSecond> _firstToSecond = new Dictionary<TFirst, TSecond>();

	[NonSerialized]
	private readonly IDictionary<TSecond, TFirst> _secondToFirst = new Dictionary<TSecond, TFirst>();

	[NonSerialized]
	private readonly ReverseDictionary _reverseDictionary;

	public IDictionary<TSecond, TFirst> Reverse => _reverseDictionary;

	public int Count => _firstToSecond.Count;

	object ICollection.SyncRoot => ((ICollection)_firstToSecond).SyncRoot;

	bool ICollection.IsSynchronized => ((ICollection)_firstToSecond).IsSynchronized;

	bool IDictionary.IsFixedSize => ((IDictionary)_firstToSecond).IsFixedSize;

	public bool IsReadOnly
	{
		get
		{
			if (!_firstToSecond.IsReadOnly)
			{
				return _secondToFirst.IsReadOnly;
			}
			return true;
		}
	}

	public TSecond this[TFirst key]
	{
		get
		{
			return _firstToSecond.get_Item(key);
		}
		set
		{
			_firstToSecond.set_Item(key, value);
			_secondToFirst.set_Item(value, key);
		}
	}

	// C# has no syntax for parameterized property 'System.Collections.IDictionary.Item'.
	object IDictionary.get_Item(object key)
	{
		return ((IDictionary)_firstToSecond).get_Item(key);
	}

	void IDictionary.set_Item(object key, object value)
	{
		((IDictionary)_firstToSecond).set_Item(key, value);
		((IDictionary)_secondToFirst).set_Item(value, key);
	}

	public ICollection<TFirst> Keys => _firstToSecond.Keys;

	ICollection IDictionary.Keys => ((IDictionary)_firstToSecond).Keys;

	IEnumerable<TFirst> IReadOnlyDictionary<TFirst, TSecond>.Keys => ((IReadOnlyDictionary<TFirst, TSecond>)_firstToSecond).Keys;

	public ICollection<TSecond> Values => _firstToSecond.Values;

	ICollection IDictionary.Values => ((IDictionary)_firstToSecond).Values;

	IEnumerable<TSecond> IReadOnlyDictionary<TFirst, TSecond>.Values => ((IReadOnlyDictionary<TFirst, TSecond>)_firstToSecond).Values;

	public BiDictionary()
	{
		_reverseDictionary = new ReverseDictionary(this);
	}

	public BiDictionary(int count)
	{
		_reverseDictionary = new ReverseDictionary(this);
		_firstToSecond = new Dictionary<TFirst, TSecond>(count);
		_secondToFirst = new Dictionary<TSecond, TFirst>(count);
	}

	public IEnumerator<KeyValuePair<TFirst, TSecond>> GetEnumerator()
	{
		return _firstToSecond.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	IDictionaryEnumerator IDictionary.GetEnumerator()
	{
		return ((IDictionary)_firstToSecond).GetEnumerator();
	}

	public void Add(TFirst key, TSecond value)
	{
		_firstToSecond.Add(key, value);
		_secondToFirst.Add(value, key);
	}

	void IDictionary.Add(object key, object value)
	{
		((IDictionary)_firstToSecond).Add(key, value);
		((IDictionary)_secondToFirst).Add(value, key);
	}

	public void Add(KeyValuePair<TFirst, TSecond> item)
	{
		_firstToSecond.Add(item);
		_secondToFirst.Add(item.Reverse());
	}

	public bool ContainsKey(TFirst key)
	{
		return _firstToSecond.ContainsKey(key);
	}

	public bool Contains(KeyValuePair<TFirst, TSecond> item)
	{
		return _firstToSecond.Contains(item);
	}

	public bool TryGetValue(TFirst key, out TSecond value)
	{
		return _firstToSecond.TryGetValue(key, out value);
	}

	public bool Remove(TFirst key)
	{
		if (_firstToSecond.TryGetValue(key, out var value))
		{
			_firstToSecond.Remove(key);
			_secondToFirst.Remove(value);
			return true;
		}
		return false;
	}

	void IDictionary.Remove(object key)
	{
		IDictionary dictionary = (IDictionary)_firstToSecond;
		if (dictionary.Contains(key))
		{
			object key2 = dictionary.get_Item(key);
			dictionary.Remove(key);
			((IDictionary)_secondToFirst).Remove(key2);
		}
	}

	public bool Remove(KeyValuePair<TFirst, TSecond> item)
	{
		return _firstToSecond.Remove(item);
	}

	public bool Contains(object key)
	{
		return ((IDictionary)_firstToSecond).Contains(key);
	}

	public void Clear()
	{
		_firstToSecond.Clear();
		_secondToFirst.Clear();
	}

	public void CopyTo(KeyValuePair<TFirst, TSecond>[] array, int arrayIndex)
	{
		_firstToSecond.CopyTo(array, arrayIndex);
	}

	void ICollection.CopyTo(Array array, int index)
	{
		((IDictionary)_firstToSecond).CopyTo(array, index);
	}

	[OnDeserialized]
	internal void OnDeserialized(StreamingContext context)
	{
		_secondToFirst.Clear();
		foreach (KeyValuePair<TFirst, TSecond> item in _firstToSecond)
		{
			_secondToFirst.Add(item.Value, item.Key);
		}
	}
}
