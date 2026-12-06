using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Security;

namespace Google.Protobuf.Collections;

public sealed class RepeatedField<T> : Object, IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IList, ICollection, IDeepCloneable<RepeatedField<T>>, IEquatable<RepeatedField<T>>, IReadOnlyList<T>, IReadOnlyCollection<T>
{
	[CompilerGenerated]
	private sealed class _003CGetEnumerator_003Ed__30 : Object, IEnumerator<T>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private T _003C_003E2__current;

		public RepeatedField<T> _003C_003E4__this;

		private int _003Ci_003E5__2;

		T IEnumerator<T>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CGetEnumerator_003Ed__30(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			RepeatedField<T> repeatedField = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Ci_003E5__2 = 0;
				break;
			case 1:
				_003C_003E1__state = -1;
				_003Ci_003E5__2++;
				break;
			}
			if (_003Ci_003E5__2 < repeatedField.count)
			{
				_003C_003E2__current = repeatedField.array[_003Ci_003E5__2];
				_003C_003E1__state = 1;
				return true;
			}
			return false;
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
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

	private static readonly EqualityComparer<T> EqualityComparer = ProtobufEqualityComparers.GetEqualityComparer<T>();

	private static readonly T[] EmptyArray = new T[0];

	private const int MinArraySize = 8;

	private T[] array = EmptyArray;

	private int count;

	public int Capacity
	{
		get
		{
			return array.Length;
		}
		set
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			if (value < count)
			{
				throw new ArgumentOutOfRangeException("Capacity", (object)value, String.Format("Cannot set Capacity to a value smaller than the current item count, {0}", (object)count));
			}
			if (value >= 0 && value != array.Length)
			{
				SetSize(value);
			}
		}
	}

	public int Count
	{
		get
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ < 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public int Length
	{
		get
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ < 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public bool IsReadOnly
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public T this[int index]
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			if (index < 0 || index >= count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return array[index];
		}
		set
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			if (index < 0 || index >= count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			ProtoPreconditions.CheckNotNullUnconstrained(value, "value");
			array[index] = value;
		}
	}

	bool IList.IsFixedSize
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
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

	object IList.this[int index]
	{
		get
		{
			return this[index];
		}
		set
		{
			this[index] = (T)value;
		}
	}

	public RepeatedField<T> Clone()
	{
		RepeatedField<T> repeatedField = new RepeatedField<T>();
		if (this.array != EmptyArray)
		{
			repeatedField.array = (T[])((Array)this.array).Clone();
			if (repeatedField.array is IDeepCloneable<T>[] array)
			{
				for (int i = 0; i < count; i++)
				{
					repeatedField.array[i] = array[i].Clone();
				}
			}
		}
		repeatedField.count = count;
		return repeatedField;
	}

	public void AddEntriesFrom(CodedInputStream input, FieldCodec<T> codec)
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
	public void AddEntriesFrom(ref ParseContext ctx, FieldCodec<T> codec)
	{
		uint lastTag = ctx.state.lastTag;
		ValueReader<T> valueReader = codec.ValueReader;
		if (FieldCodec<T>.IsPackedRepeatedField(lastTag))
		{
			int num = ctx.ReadLength();
			if (num <= 0)
			{
				return;
			}
			int oldLimit = SegmentedBufferHelper.PushLimit(ref ctx.state, num);
			if (codec.FixedSize > 0 && num % codec.FixedSize == 0 && ParsingPrimitives.IsDataAvailable(ref ctx.state, num))
			{
				EnsureSize(count + num / codec.FixedSize);
				while (!SegmentedBufferHelper.IsReachedLimit(ref ctx.state))
				{
					array[count++] = valueReader(ref ctx);
				}
			}
			else
			{
				while (!SegmentedBufferHelper.IsReachedLimit(ref ctx.state))
				{
					Add(valueReader(ref ctx));
				}
			}
			SegmentedBufferHelper.PopLimit(ref ctx.state, oldLimit);
		}
		else
		{
			do
			{
				Add(valueReader(ref ctx));
			}
			while (ParsingPrimitives.MaybeConsumeTag(ref ctx.buffer, ref ctx.state, lastTag));
		}
	}

	public int CalculateSize(FieldCodec<T> codec)
	{
		if (count == 0)
		{
			return 0;
		}
		uint tag = codec.Tag;
		if (codec.PackedRepeatedField)
		{
			int num = CalculatePackedDataSize(codec);
			return CodedOutputStream.ComputeRawVarint32Size(tag) + CodedOutputStream.ComputeLengthSize(num) + num;
		}
		Func<T, int> valueSizeCalculator = codec.ValueSizeCalculator;
		int num2 = count * CodedOutputStream.ComputeRawVarint32Size(tag);
		if (codec.EndTag != 0)
		{
			num2 += count * CodedOutputStream.ComputeRawVarint32Size(codec.EndTag);
		}
		for (int i = 0; i < count; i++)
		{
			num2 += valueSizeCalculator.Invoke(array[i]);
		}
		return num2;
	}

	private int CalculatePackedDataSize(FieldCodec<T> codec)
	{
		int fixedSize = codec.FixedSize;
		if (fixedSize == 0)
		{
			Func<T, int> valueSizeCalculator = codec.ValueSizeCalculator;
			int num = 0;
			for (int i = 0; i < count; i++)
			{
				num += valueSizeCalculator.Invoke(array[i]);
			}
			return num;
		}
		return fixedSize * Count;
	}

	public void WriteTo(CodedOutputStream output, FieldCodec<T> codec)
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
	public void WriteTo(ref WriteContext ctx, FieldCodec<T> codec)
	{
		if (count == 0)
		{
			return;
		}
		ValueWriter<T> valueWriter = codec.ValueWriter;
		uint tag = codec.Tag;
		if (codec.PackedRepeatedField)
		{
			int length = CalculatePackedDataSize(codec);
			ctx.WriteTag(tag);
			ctx.WriteLength(length);
			for (int i = 0; i < count; i++)
			{
				valueWriter(ref ctx, array[i]);
			}
			return;
		}
		for (int j = 0; j < count; j++)
		{
			ctx.WriteTag(tag);
			valueWriter(ref ctx, array[j]);
			if (codec.EndTag != 0)
			{
				ctx.WriteTag(codec.EndTag);
			}
		}
	}

	private void EnsureSize(int size)
	{
		if (array.Length < size)
		{
			size = Math.Max(size, 8);
			int size2 = Math.Max(array.Length * 2, size);
			SetSize(size2);
		}
	}

	private void SetSize(int size)
	{
		if (size != this.array.Length)
		{
			T[] array = new T[size];
			Array.Copy((Array)(object)this.array, 0, (Array)(object)array, 0, count);
			this.array = array;
		}
	}

	public void Add(T item)
	{
		ProtoPreconditions.CheckNotNullUnconstrained(item, "item");
		EnsureSize(count + 1);
		array[count++] = item;
	}

	public void Clear()
	{
		array = EmptyArray;
		count = 0;
	}

	public bool Contains(T item)
	{
		return IndexOf(item) != -1;
	}

	public unsafe void CopyTo(T[] array, int arrayIndex)
	{
		//IL_0003: Invalid comparison between Unknown and Obj
		//IL_000c: Invalid comparison between F8 and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0005: Stack underflow*/) < Unsafe.As<@null, UIntPtr>(ref null))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (*(double*)(nint)/*Error near IL_000b: Stack underflow*/ <= 8.0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0013: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ < /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	public bool Remove(T item)
	{
		int num = IndexOf(item);
		if (num == -1)
		{
			return false;
		}
		Array.Copy((Array)(object)array, num + 1, (Array)(object)array, num, count - num - 1);
		count--;
		array[count] = default;
		return true;
	}

	public void AddRange(IEnumerable<T> values)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		ProtoPreconditions.CheckNotNull<IEnumerable<T>>(values, "values");
		if (values is RepeatedField<T> repeatedField)
		{
			EnsureSize(count + repeatedField.count);
			Array.Copy((Array)(object)repeatedField.array, 0, (Array)(object)array, count, repeatedField.count);
			count += repeatedField.count;
			return;
		}
		ICollection val = (ICollection)(object)((values is ICollection) ? values : null);
		if (val != null)
		{
			int num = val.Count;
			if (default(T) == null)
			{
				IEnumerator enumerator = ((IEnumerable)val).GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current == null)
						{
							throw new ArgumentException("Sequence contained null element", "values");
						}
					}
				}
				finally
				{
					IDisposable val2 = (IDisposable)(object)((enumerator is IDisposable) ? enumerator : null);
					if (val2 != null)
					{
						val2.Dispose();
					}
				}
			}
			EnsureSize(count + num);
			val.CopyTo((Array)(object)array, count);
			count += num;
			return;
		}
		IEnumerator<T> enumerator2 = values.GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator2).MoveNext())
			{
				T current = enumerator2.Current;
				Add(current);
			}
		}
		finally
		{
			if (enumerator2 != null)
			{
				((IDisposable)enumerator2).Dispose();
			}
		}
	}

	public void Add(IEnumerable<T> values)
	{
		AddRange(values);
	}

	[IteratorStateMachine(/*Could not decode attribute arguments.*/)]
	public IEnumerator<T> GetEnumerator()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CGetEnumerator_003Ed__30(0)
		{
			_003C_003E4__this = this
		};
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as RepeatedField<T>);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return (IEnumerator)(object)GetEnumerator();
	}

	public override int GetHashCode()
	{
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			num = num * 31 + ((Object)array[i]/*cast due to constrained. prefix*/).GetHashCode();
		}
		return num;
	}

	public bool Equals(RepeatedField<T> other)
	{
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
		EqualityComparer<T> equalityComparer = EqualityComparer;
		for (int i = 0; i < count; i++)
		{
			if (!equalityComparer.Equals(array[i], other.array[i]))
			{
				return false;
			}
		}
		return true;
	}

	public int IndexOf(T item)
	{
		ProtoPreconditions.CheckNotNullUnconstrained(item, "item");
		EqualityComparer<T> equalityComparer = EqualityComparer;
		for (int i = 0; i < count; i++)
		{
			if (equalityComparer.Equals(array[i], item))
			{
				return i;
			}
		}
		return -1;
	}

	public void Insert(int index, T item)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		ProtoPreconditions.CheckNotNullUnconstrained(item, "item");
		if (index < 0 || index > count)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		EnsureSize(count + 1);
		Array.Copy((Array)(object)array, index, (Array)(object)array, index + 1, count - index);
		array[index] = item;
		count++;
	}

	public void RemoveAt(int index)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (index < 0 || index >= count)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		Array.Copy((Array)(object)array, index + 1, (Array)(object)array, index, count - index - 1);
		count--;
		array[count] = default;
	}

	public override string ToString()
	{
		return String.Empty;
	}

	unsafe void ICollection.CopyTo(Array array, int index)
	{
		//IL_0003: Invalid comparison between Unknown and Obj
		//IL_000c: Invalid comparison between F8 and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0005: Stack underflow*/) < Unsafe.As<@null, UIntPtr>(ref null))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (*(double*)(nint)/*Error near IL_000b: Stack underflow*/ <= 8.0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0013: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ < /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	int IList.Add(object value)
	{
		Add((T)value);
		return count - 1;
	}

	bool IList.Contains(object value)
	{
		if (value is T)
		{
			return Contains((T)value);
		}
		return false;
	}

	int IList.IndexOf(object value)
	{
		if (!(value is T))
		{
			return -1;
		}
		return IndexOf((T)value);
	}

	void IList.Insert(int index, object value)
	{
		Insert(index, (T)value);
	}

	void IList.Remove(object value)
	{
		if (value is T)
		{
			Remove((T)value);
		}
	}
}
