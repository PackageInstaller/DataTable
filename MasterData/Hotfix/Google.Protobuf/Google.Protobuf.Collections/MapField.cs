using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security;

namespace Google.Protobuf.Collections;

public sealed class MapField<TKey, TValue> : Object, IDeepCloneable<MapField<TKey, TValue>>, IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IEquatable<MapField<TKey, TValue>>, IDictionary, ICollection, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair<TKey, TValue>>
{
	private class DictionaryEnumerator : Object, IDictionaryEnumerator, IEnumerator
	{
		private readonly IEnumerator<KeyValuePair<TKey, TValue>> enumerator;

		public object Current
		{
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return Entry;
			}
		}

		public DictionaryEntry Entry
		{
			get
			{
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				return new DictionaryEntry(Key, Value);
			}
		}

		public object Key
		{
			get
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				return ((KeyValuePair<TKey, TValue>)((IEnumerator<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>)(object)enumerator).Current).Key;
			}
		}

		public object Value
		{
			get
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				return ((KeyValuePair<TKey, TValue>)((IEnumerator<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>)(object)enumerator).Current).Value;
			}
		}

		internal DictionaryEnumerator(IEnumerator<KeyValuePair<TKey, TValue>> enumerator)
		{
			this.enumerator = enumerator;
		}

		public bool MoveNext()
		{
			return ((IEnumerator)enumerator).MoveNext();
		}

		public void Reset()
		{
			((IEnumerator)enumerator).Reset();
		}
	}

	public sealed class Codec : Object
	{
		private readonly FieldCodec<TKey> keyCodec;

		private readonly FieldCodec<TValue> valueCodec;

		private readonly uint mapTag;

		internal FieldCodec<TKey> KeyCodec => keyCodec;

		internal FieldCodec<TValue> ValueCodec => valueCodec;

		internal uint MapTag => mapTag;

		public Codec(FieldCodec<TKey> keyCodec, FieldCodec<TValue> valueCodec, uint mapTag)
		{
			this.keyCodec = keyCodec;
			this.valueCodec = valueCodec;
			this.mapTag = mapTag;
		}
	}

	private class MapView<T> : Object, ICollection<T>, IEnumerable<T>, IEnumerable, ICollection
	{
		private readonly MapField<TKey, TValue> parent;

		private readonly Func<KeyValuePair<TKey, TValue>, T> projection;

		private readonly Func<T, bool> containsCheck;

		public int Count => parent.Count;

		public bool IsReadOnly => true;

		public bool IsSynchronized
		{
			get
			{
				/*Error: Stack underflow*/;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			}
		}

		public object SyncRoot => parent;

		internal MapView(MapField<TKey, TValue> parent, Func<KeyValuePair<TKey, TValue>, T> projection, Func<T, bool> containsCheck)
		{
			this.parent = parent;
			this.projection = projection;
			this.containsCheck = containsCheck;
		}

		public void Add(T item)
		{
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		public void Clear()
		{
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		public bool Contains(T item)
		{
			return ((Func<_003F, bool>)(object)containsCheck).Invoke(item);
		}

		public void CopyTo(T[] array, int arrayIndex)
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Expected VT, but got Unknown
			if (arrayIndex < 0)
			{
				throw new ArgumentOutOfRangeException("arrayIndex");
			}
			if (arrayIndex + Count > array.Length)
			{
				throw new ArgumentException("Not enough space in the array", "array");
			}
			IEnumerator<T> enumerator = GetEnumerator();
			try
			{
				while (((IEnumerator)enumerator).MoveNext())
				{
					T val = (T)((IEnumerator<_003F>)(object)enumerator).Current;
					array[arrayIndex++] = val;
				}
			}
			finally
			{
				if (enumerator != null)
				{
					((IDisposable)enumerator).Dispose();
				}
			}
		}

		public IEnumerator<T> GetEnumerator()
		{
			return (IEnumerator<T>)(object)((IEnumerable<_003F>)(object)Enumerable.Select<KeyValuePair<TKey, TValue>, T>((IEnumerable<KeyValuePair<TKey, TValue>>)(object)parent.list, projection)).GetEnumerator();
		}

		public bool Remove(T item)
		{
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return (IEnumerator)(object)GetEnumerator();
		}

		public void CopyTo(Array array, int index)
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected VT, but got Unknown
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (index + Count > array.Length)
			{
				throw new ArgumentException("Not enough space in the array", "array");
			}
			IEnumerator<T> enumerator = GetEnumerator();
			try
			{
				while (((IEnumerator)enumerator).MoveNext())
				{
					T val = (T)((IEnumerator<_003F>)(object)enumerator).Current;
					array.SetValue((object)val, index++);
				}
			}
			finally
			{
				if (enumerator != null)
				{
					((IDisposable)enumerator).Dispose();
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_0 : Object
	{
		public TValue value;

		public _003C_003Ec__DisplayClass7_0()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}

		internal bool _003CContainsValue_003Eb__0(KeyValuePair<TKey, TValue> pair)
		{
			return ((EqualityComparer<_003F>)(object)MapField<TKey, TValue>.ValueEqualityComparer).Equals(pair.Value, value);
		}
	}

	private static readonly EqualityComparer<TValue> ValueEqualityComparer = ProtobufEqualityComparers.GetEqualityComparer<TValue>();

	private static readonly EqualityComparer<TKey> KeyEqualityComparer = ProtobufEqualityComparers.GetEqualityComparer<TKey>();

	private readonly Dictionary<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>> map = (Dictionary<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>>)(object)new Dictionary<TKey, LinkedListNode<KeyValuePair<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>>>>((IEqualityComparer<TKey>)(object)KeyEqualityComparer);

	private readonly LinkedList<KeyValuePair<TKey, TValue>> list = (LinkedList<KeyValuePair<TKey, TValue>>)(object)new LinkedList<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>();

	public unsafe TValue this[TKey key]
	{
		get
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			ProtoPreconditions.CheckNotNullUnconstrained(key, "key");
			if (TryGetValue(key, out var value))
			{
				return value;
			}
			throw new KeyNotFoundException();
		}
		set
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			ProtoPreconditions.CheckNotNullUnconstrained(key, "key");
			if (value == null)
			{
				ProtoPreconditions.CheckNotNullUnconstrained(value, "value");
			}
			KeyValuePair<TKey, TValue> val = new KeyValuePair<TKey, TValue>(key, value);
			LinkedListNode<KeyValuePair<TKey, TValue>> val2 = default;
			if (((Dictionary<TKey, LinkedListNode<KeyValuePair<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>>>>)(object)map).TryGetValue(key, ref *(LinkedListNode<KeyValuePair<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>>>*)(&val2)))
			{
				((LinkedListNode<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>)(object)val2).Value = (KeyValuePair<KeyValuePair<TKey, TValue>, _003F>)val;
				return;
			}
			val2 = (LinkedListNode<KeyValuePair<TKey, TValue>>)(object)((LinkedList<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>)(object)list).AddLast((KeyValuePair<KeyValuePair<TKey, TValue>, _003F>)val);
			((Dictionary<TKey, LinkedListNode<KeyValuePair<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>>>>)(object)map)[key] = (LinkedListNode<KeyValuePair<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>>>)(object)val2;
		}
	}

	public ICollection<TKey> Keys => new MapView<TKey>(this, (Func<KeyValuePair<TKey, TValue>, TKey>)(object)(Func<KeyValuePair<KeyValuePair<TKey, TValue>, TKey>, KeyValuePair<TKey, TValue>>)((KeyValuePair<TKey, TValue> pair) => pair.Key), ContainsKey);

	public ICollection<TValue> Values => new MapView<TValue>(this, (Func<KeyValuePair<TKey, TValue>, TValue>)(object)(Func<KeyValuePair<KeyValuePair<TKey, TValue>, TValue>, TValue>)((KeyValuePair<TKey, TValue> pair) => pair.Value), (Func<TValue, bool>)(object)new Func<bool, bool>(ContainsValue));

	public int Count => ((LinkedList<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>)(object)list).Count;

	public bool IsReadOnly
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	bool IDictionary.IsFixedSize
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	ICollection IDictionary.Keys
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected Obj, but got Unknown
			return (ICollection)Keys;
		}
	}

	ICollection IDictionary.Values
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected Obj, but got Unknown
			return (ICollection)Values;
		}
	}

	bool ICollection.IsSynchronized
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	object ICollection.SyncRoot => this;

	object IDictionary.this[object key]
	{
		get
		{
			ProtoPreconditions.CheckNotNull(key, "key");
			if (!(key is TKey))
			{
				return null;
			}
			TryGetValue((TKey)key, out var value);
			return value;
		}
		set
		{
			this[(TKey)key] = (TValue)value;
		}
	}

	IEnumerable<TKey> IReadOnlyDictionary<TKey, TValue>.Keys => (IEnumerable<TKey>)(object)Keys;

	IEnumerable<TValue> IReadOnlyDictionary<TKey, TValue>.Values => (IEnumerable<TValue>)(object)Values;

	public unsafe MapField<TKey, TValue> Clone()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		MapField<TKey, TValue> mapField = new MapField<TKey, TValue>();
		if (typeof(IDeepCloneable<TValue>).IsAssignableFrom(typeof(TValue)))
		{
			Enumerator<KeyValuePair<TKey, TValue>> enumerator = (Enumerator<KeyValuePair<TKey, TValue>>)((LinkedList<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>)(object)list).GetEnumerator();
			try
			{
				while (((Enumerator<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>*)(&enumerator))->MoveNext())
				{
					KeyValuePair<TKey, TValue> current = (KeyValuePair<TKey, TValue>)((Enumerator<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>*)(&enumerator))->Current;
					mapField.Add(current.Key, ((IDeepCloneable<TValue>)(object)current.Value).Clone());
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		else
		{
			mapField.Add(this);
		}
		return mapField;
	}

	public void Add(TKey key, TValue value)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (ContainsKey(key))
		{
			throw new ArgumentException("Key already exists in map", "key");
		}
		this[key] = value;
	}

	public bool ContainsKey(TKey key)
	{
		ProtoPreconditions.CheckNotNullUnconstrained(key, "key");
		return ((Dictionary<TKey, LinkedListNode<KeyValuePair<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>>>>)(object)map).ContainsKey(key);
	}

	private bool ContainsValue(TValue value)
	{
		_003C_003Ec__DisplayClass7_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass7_0();
		CS_0024_003C_003E8__locals2.value = value;
		return Enumerable.Any<KeyValuePair<TKey, TValue>>((IEnumerable<KeyValuePair<TKey, TValue>>)(object)list, (Func<KeyValuePair<TKey, TValue>, bool>)(object)(Func<KeyValuePair<KeyValuePair<TKey, TValue>, bool>, bool>)((KeyValuePair<TKey, TValue> pair) => ((EqualityComparer<_003F>)(object)ValueEqualityComparer).Equals(pair.Value, CS_0024_003C_003E8__locals2.value)));
	}

	public unsafe bool Remove(TKey key)
	{
		ProtoPreconditions.CheckNotNullUnconstrained(key, "key");
		LinkedListNode<KeyValuePair<TKey, TValue>> val = default;
		if (((Dictionary<TKey, LinkedListNode<KeyValuePair<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>>>>)(object)map).TryGetValue(key, ref *(LinkedListNode<KeyValuePair<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>>>*)(&val)))
		{
			((Dictionary<TKey, LinkedListNode<KeyValuePair<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>>>>)(object)map).Remove(key);
			((LinkedListNode<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>)(object)val).List.Remove((LinkedListNode<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>)(object)val);
			return true;
		}
		return false;
	}

	public unsafe bool TryGetValue(TKey key, out TValue value)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		LinkedListNode<KeyValuePair<TKey, TValue>> val = default;
		if (((Dictionary<TKey, LinkedListNode<KeyValuePair<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>>>>)(object)map).TryGetValue(key, ref *(LinkedListNode<KeyValuePair<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>>>*)(&val)))
		{
			value = ((KeyValuePair<TKey, TValue>)((LinkedListNode<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>)(object)val).Value).Value;
			return true;
		}
		value = default;
		return false;
	}

	public void Add(IDictionary<TKey, TValue> entries)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ProtoPreconditions.CheckNotNull<IDictionary<TKey, TValue>>(entries, "entries");
		IEnumerator<KeyValuePair<TKey, TValue>> enumerator = (IEnumerator<KeyValuePair<TKey, TValue>>)(object)((IEnumerable<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>)(object)entries).GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				KeyValuePair<TKey, TValue> current = (KeyValuePair<TKey, TValue>)((IEnumerator<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>)(object)enumerator).Current;
				Add(current.Key, current.Value);
			}
		}
		finally
		{
			if (enumerator != null)
			{
				((IDisposable)enumerator).Dispose();
			}
		}
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return (IEnumerator<KeyValuePair<TKey, TValue>>)(object)(Enumerator<KeyValuePair<TKey, TValue>>)((LinkedList<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>)(object)list).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return (IEnumerator)(object)GetEnumerator();
	}

	void ICollection<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>.Add(KeyValuePair<TKey, TValue> item)
	{
		Add(item.Key, item.Value);
	}

	public void Clear()
	{
		((LinkedList<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>)(object)list).Clear();
		((Dictionary<TKey, LinkedListNode<KeyValuePair<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>>>>)(object)map).Clear();
	}

	bool ICollection<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>.Contains(KeyValuePair<TKey, TValue> item)
	{
		if (TryGetValue(item.Key, out var value))
		{
			return ((EqualityComparer<_003F>)(object)ValueEqualityComparer).Equals(item.Value, value);
		}
		return false;
	}

	void ICollection<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		((LinkedList<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>)(object)list).CopyTo((KeyValuePair<KeyValuePair<TKey, TValue>, _003F>[])(object)array, arrayIndex);
	}

	unsafe bool ICollection<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>.Remove(KeyValuePair<TKey, TValue> item)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (item.Key == null)
		{
			throw new ArgumentException("Key is null", "item");
		}
		LinkedListNode<KeyValuePair<TKey, TValue>> val = default;
		if (((Dictionary<TKey, LinkedListNode<KeyValuePair<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>>>>)(object)map).TryGetValue(item.Key, ref *(LinkedListNode<KeyValuePair<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>>>*)(&val)) && EqualityComparer<_003F>.Default.Equals(item.Value, ((KeyValuePair<TKey, TValue>)((LinkedListNode<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>)(object)val).Value).Value))
		{
			((Dictionary<TKey, LinkedListNode<KeyValuePair<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>>>>)(object)map).Remove(item.Key);
			((LinkedListNode<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>)(object)val).List.Remove((LinkedListNode<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>)(object)val);
			return true;
		}
		return false;
	}

	public override bool Equals(object other)
	{
		return Equals(other as MapField<TKey, TValue>);
	}

	public unsafe override int GetHashCode()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		EqualityComparer<TKey> keyEqualityComparer = KeyEqualityComparer;
		EqualityComparer<TValue> valueEqualityComparer = ValueEqualityComparer;
		int num = 0;
		Enumerator<KeyValuePair<TKey, TValue>> enumerator = (Enumerator<KeyValuePair<TKey, TValue>>)((LinkedList<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>)(object)list).GetEnumerator();
		try
		{
			while (((Enumerator<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>*)(&enumerator))->MoveNext())
			{
				KeyValuePair<TKey, TValue> current = (KeyValuePair<TKey, TValue>)((Enumerator<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>*)(&enumerator))->Current;
				num ^= keyEqualityComparer.GetHashCode(current.Key) * 31 + ((EqualityComparer<_003F>)(object)valueEqualityComparer).GetHashCode(current.Value);
			}
			return num;
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	public bool Equals(MapField<TKey, TValue> other)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (other.Count != Count)
		{
			return false;
		}
		EqualityComparer<TValue> valueEqualityComparer = ValueEqualityComparer;
		IEnumerator<KeyValuePair<TKey, TValue>> enumerator = GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				KeyValuePair<TKey, TValue> current = (KeyValuePair<TKey, TValue>)((IEnumerator<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>)(object)enumerator).Current;
				if (!other.TryGetValue(current.Key, out var value))
				{
					return false;
				}
				if (!((EqualityComparer<_003F>)(object)valueEqualityComparer).Equals(value, current.Value))
				{
					return false;
				}
			}
		}
		finally
		{
			if (enumerator != null)
			{
				((IDisposable)enumerator).Dispose();
			}
		}
		return true;
	}

	public void AddEntriesFrom(CodedInputStream input, Codec codec)
	{
		ParseContext.Initialize(input, out var ctx);
		try
		{
			AddEntriesFrom(ref ctx, codec);
		}
		finally
		{
			ctx.CopyStateTo(input);
		}
	}

	[SecuritySafeCritical]
	public void AddEntriesFrom(ref ParseContext ctx, Codec codec)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		do
		{
			KeyValuePair<TKey, TValue> val = ParsingPrimitivesMessages.ReadMapEntry(ref ctx, codec);
			this[val.Key] = val.Value;
		}
		while (ParsingPrimitives.MaybeConsumeTag(ref ctx.buffer, ref ctx.state, codec.MapTag));
	}

	public void WriteTo(CodedOutputStream output, Codec codec)
	{
		WriteContext.Initialize(output, out var ctx);
		try
		{
			WriteTo(ref ctx, codec);
		}
		finally
		{
			ctx.CopyStateTo(output);
		}
	}

	[SecuritySafeCritical]
	public unsafe void WriteTo(ref WriteContext ctx, Codec codec)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Enumerator<KeyValuePair<TKey, TValue>> enumerator = (Enumerator<KeyValuePair<TKey, TValue>>)((LinkedList<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>)(object)list).GetEnumerator();
		try
		{
			while (((Enumerator<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>*)(&enumerator))->MoveNext())
			{
				KeyValuePair<TKey, TValue> current = (KeyValuePair<TKey, TValue>)((Enumerator<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>*)(&enumerator))->Current;
				ctx.WriteTag(codec.MapTag);
				WritingPrimitives.WriteLength(ref ctx.buffer, ref ctx.state, CalculateEntrySize(codec, current));
				codec.KeyCodec.WriteTagAndValue(ref ctx, current.Key);
				codec.ValueCodec.WriteTagAndValue(ref ctx, current.Value);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	public unsafe int CalculateSize(Codec codec)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (Count == 0)
		{
			return 0;
		}
		int num = 0;
		Enumerator<KeyValuePair<TKey, TValue>> enumerator = (Enumerator<KeyValuePair<TKey, TValue>>)((LinkedList<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>)(object)list).GetEnumerator();
		try
		{
			while (((Enumerator<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>*)(&enumerator))->MoveNext())
			{
				KeyValuePair<TKey, TValue> current = (KeyValuePair<TKey, TValue>)((Enumerator<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>*)(&enumerator))->Current;
				int num2 = CalculateEntrySize(codec, current);
				num += CodedOutputStream.ComputeRawVarint32Size(codec.MapTag);
				num += CodedOutputStream.ComputeLengthSize(num2) + num2;
			}
			return num;
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	private static int CalculateEntrySize(Codec codec, KeyValuePair<TKey, TValue> entry)
	{
		return codec.KeyCodec.CalculateSizeWithTag(entry.Key) + codec.ValueCodec.CalculateSizeWithTag(entry.Value);
	}

	public override string ToString()
	{
		return String.Empty;
	}

	void IDictionary.Add(object key, object value)
	{
		Add((TKey)key, (TValue)value);
	}

	bool IDictionary.Contains(object key)
	{
		if (!(key is TKey))
		{
			return false;
		}
		return ContainsKey((TKey)key);
	}

	IDictionaryEnumerator IDictionary.GetEnumerator()
	{
		return (IDictionaryEnumerator)(object)new DictionaryEnumerator(GetEnumerator());
	}

	void IDictionary.Remove(object key)
	{
		ProtoPreconditions.CheckNotNull(key, "key");
		if (key is TKey)
		{
			Remove((TKey)key);
		}
	}

	void ICollection.CopyTo(Array array, int index)
	{
		((ICollection)Enumerable.ToList<DictionaryEntry>(Enumerable.Select<KeyValuePair<TKey, TValue>, DictionaryEntry>((IEnumerable<KeyValuePair<TKey, TValue>>)this, (Func<KeyValuePair<TKey, TValue>, DictionaryEntry>)(object)(Func<KeyValuePair<KeyValuePair<TKey, TValue>, DictionaryEntry>, DictionaryEntry>)((KeyValuePair<TKey, TValue> pair) =>
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			return new DictionaryEntry((object)pair.Key, (object)pair.Value);
		})))).CopyTo(array, index);
	}
}
