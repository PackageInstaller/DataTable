using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Google.Protobuf;

public sealed class ExtensionRegistry : Object, ICollection<Extension>, IEnumerable<Extension>, IEnumerable, IDeepCloneable<ExtensionRegistry>
{
	internal sealed class ExtensionComparer : Object, IEqualityComparer<Extension>
	{
		internal static ExtensionComparer Instance = new ExtensionComparer();

		public bool Equals(Extension a, Extension b)
		{
			return new ObjectIntPair<Type>(a.TargetType, a.FieldNumber).Equals(new ObjectIntPair<Type>(b.TargetType, b.FieldNumber));
		}

		public int GetHashCode(Extension a)
		{
			return ((Object)new ObjectIntPair<Type>(a.TargetType, a.FieldNumber)/*cast due to constrained. prefix*/).GetHashCode();
		}

		public ExtensionComparer()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}
	}

	private IDictionary<ObjectIntPair<Type>, Extension> extensions;

	public int Count => ((ICollection<KeyValuePair<ObjectIntPair<Type>, Extension>>)(object)extensions).Count;

	bool ICollection<Extension>.IsReadOnly
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public ExtensionRegistry()
	{
		extensions = (IDictionary<ObjectIntPair<Type>, Extension>)(object)new Dictionary<ObjectIntPair<Type>, Extension>();
	}

	private ExtensionRegistry(IDictionary<ObjectIntPair<Type>, Extension> collection)
	{
		extensions = (IDictionary<ObjectIntPair<Type>, Extension>)(object)Enumerable.ToDictionary<KeyValuePair<ObjectIntPair<Type>, Extension>, ObjectIntPair<Type>, Extension>((IEnumerable<KeyValuePair<ObjectIntPair<Type>, Extension>>)(object)collection, (Func<KeyValuePair<ObjectIntPair<Type>, Extension>, ObjectIntPair<Type>>)((KeyValuePair<ObjectIntPair<Type>, Extension> k) => k.Key), (Func<KeyValuePair<ObjectIntPair<Type>, Extension>, Extension>)((KeyValuePair<ObjectIntPair<Type>, Extension> v) => v.Value));
	}

	internal bool ContainsInputField(uint lastTag, Type target, out Extension extension)
	{
		return extensions.TryGetValue(new ObjectIntPair<Type>(target, WireFormat.GetTagFieldNumber(lastTag)), ref extension);
	}

	public void Add(Extension extension)
	{
		ProtoPreconditions.CheckNotNull(extension, "extension");
		extensions.Add(new ObjectIntPair<Type>(extension.TargetType, extension.FieldNumber), extension);
	}

	public void AddRange(IEnumerable<Extension> extensions)
	{
		ProtoPreconditions.CheckNotNull<IEnumerable<Extension>>(extensions, "extensions");
		IEnumerator<Extension> enumerator = extensions.GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				Extension current = enumerator.Current;
				Add(current);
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

	public void Clear()
	{
		((ICollection<KeyValuePair<ObjectIntPair<Type>, Extension>>)(object)extensions).Clear();
	}

	public bool Contains(Extension item)
	{
		ProtoPreconditions.CheckNotNull(item, "item");
		return extensions.ContainsKey(new ObjectIntPair<Type>(item.TargetType, item.FieldNumber));
	}

	void ICollection<Extension>.CopyTo(Extension[] array, int arrayIndex)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		ProtoPreconditions.CheckNotNull(array, "array");
		if (arrayIndex < 0 || arrayIndex >= array.Length)
		{
			throw new ArgumentOutOfRangeException("arrayIndex");
		}
		if (array.Length - arrayIndex < Count)
		{
			throw new ArgumentException("The provided array is shorter than the number of elements in the registry");
		}
		foreach (Extension extension in array)
		{
			extensions.Add(new ObjectIntPair<Type>(extension.TargetType, extension.FieldNumber), extension);
		}
	}

	public IEnumerator<Extension> GetEnumerator()
	{
		return ((IEnumerable<Extension>)(object)extensions.Values).GetEnumerator();
	}

	public bool Remove(Extension item)
	{
		ProtoPreconditions.CheckNotNull(item, "item");
		return extensions.Remove(new ObjectIntPair<Type>(item.TargetType, item.FieldNumber));
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return (IEnumerator)(object)GetEnumerator();
	}

	public ExtensionRegistry Clone()
	{
		return new ExtensionRegistry(extensions);
	}
}
