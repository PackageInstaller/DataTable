namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Collections/Lists")]
	[ExposeAsDefinition]
	[MemoryPackable(GenerateType.Object)]
	public class InsertListItem<T> : CallableFunctionNode<List<T>, List<T>, int, T>, IMemoryPackable<InsertListItem<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class InsertListItemFormatter : MemoryPackFormatter<InsertListItem<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref InsertListItem<T> value)
			{
				InsertListItem<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref InsertListItem<T> value)
			{
				InsertListItem<T>.Deserialize(ref reader, ref value);
			}
		}

		public override List<T> Invoke(List<T> list, int index, T item)
		{
			if (TraceRt.On)
			{
				TraceRt.E1((104888823), (index));
			}
			if (TraceRt.On)
			{
				TraceRt.WS((ExprUtility.Xor((1448193297), (1552388751))));
			}
			list.Insert(index, item);
			return list;
		}

		static InsertListItem()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<InsertListItem<T>>())
			{
				MemoryPackFormatterProvider.Register(new InsertListItemFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<InsertListItem<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<InsertListItem<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref InsertListItem<T>? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
			}
			else
			{
				writer.WriteObjectHeader((byte)(0));
			}
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref InsertListItem<T>? value)
		{
			byte b = default;
			if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
			{
				value = null;
				return;
			}
			byte b2 = (byte)(MemoryPackSerializer.release ? (0) : ExprUtility.Multiply((-1691519837), (0)));
			if (b == b2)
			{
				if (value != null)
				{
					return;
				}
			}
			else
			{
				if (b > b2)
				{
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(InsertListItem<T>)), ((b2)), ((b)));
					return;
				}
				_ = value;
				if (b != 0)
				{
					_ = MemoryPackSerializer.release;
				}
				if (value != null)
				{
					return;
				}
			}
			value = new InsertListItem<T>();
			_ = MemoryPackSerializer.release;
		}
	}
}
