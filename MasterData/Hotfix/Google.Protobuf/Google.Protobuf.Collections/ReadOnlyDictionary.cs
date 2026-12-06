using System;
using System.Collections;
using System.Collections.Generic;

namespace Google.Protobuf.Collections;

internal sealed class ReadOnlyDictionary<TKey, TValue> : Object, IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
{
	private readonly IDictionary<TKey, TValue> wrapped;

	public ICollection<TKey> Keys => wrapped.Keys;

	public ICollection<TValue> Values => wrapped.Values;

	public TValue this[TKey key]
	{
		get
		{
			return wrapped[key];
		}
		set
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
	}

	public int Count => ((ICollection<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>)(object)wrapped).Count;

	public bool IsReadOnly => true;

	public ReadOnlyDictionary(IDictionary<TKey, TValue> wrapped)
	{
		this.wrapped = wrapped;
	}

	public void Add(TKey key, TValue value)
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

	public bool ContainsKey(TKey key)
	{
		return wrapped.ContainsKey(key);
	}

	public bool Remove(TKey key)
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

	public bool TryGetValue(TKey key, out TValue value)
	{
		return wrapped.TryGetValue(key, ref value);
	}

	public void Add(KeyValuePair<TKey, TValue> item)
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

	public bool Contains(KeyValuePair<TKey, TValue> item)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((ICollection<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>)(object)wrapped).Contains((KeyValuePair<KeyValuePair<TKey, TValue>, _003F>)item);
	}

	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		((ICollection<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>)(object)wrapped).CopyTo((KeyValuePair<KeyValuePair<TKey, TValue>, _003F>[])(object)array, arrayIndex);
	}

	public bool Remove(KeyValuePair<TKey, TValue> item)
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

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return (IEnumerator<KeyValuePair<TKey, TValue>>)(object)((IEnumerable<KeyValuePair<KeyValuePair<TKey, TValue>, _003F>>)(object)wrapped).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable)wrapped).GetEnumerator();
	}

	public override bool Equals(object obj)
	{
		return ((Object)wrapped).Equals(obj);
	}

	public override int GetHashCode()
	{
		return ((Object)wrapped).GetHashCode();
	}

	public override string ToString()
	{
		return ((Object)wrapped).ToString();
	}
}
