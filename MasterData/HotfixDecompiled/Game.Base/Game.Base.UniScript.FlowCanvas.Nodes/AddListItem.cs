namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Collections/Lists")]
	[ExposeAsDefinition]
	[MemoryPackable(GenerateType.Object)]
	public class AddListItem<T> : CallableFunctionNode<List<T>, List<T>, T>, IMemoryPackable<AddListItem<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AddListItemFormatter : MemoryPackFormatter<AddListItem<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AddListItem<T> value)
			{
				AddListItem<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref AddListItem<T> value)
			{
				AddListItem<T>.Deserialize(ref reader, ref value);
			}
		}

		public override List<T> Invoke(List<T> list, T item)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((437681414));
			}
			if (TraceRt.On)
			{
				TraceRt.WS((164814917));
			}
			list.Add(item);
			return list;
		}

		static AddListItem()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<AddListItem<T>>())
			{
				MemoryPackFormatterProvider.Register(new AddListItemFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<AddListItem<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<AddListItem<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AddListItem<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AddListItem<T>? value)
		{
			byte b = default;
			if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
			{
				value = null;
				return;
			}
			byte b2 = (byte)(MemoryPackSerializer.release ? ExprUtility.Multiply((-1691519837), (0)) : ExprUtility.Multiply((-1691519837), (0)));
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
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(AddListItem<T>)), ((b2)), ((b)));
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
			value = new AddListItem<T>();
			_ = MemoryPackSerializer.release;
		}
	}
}
