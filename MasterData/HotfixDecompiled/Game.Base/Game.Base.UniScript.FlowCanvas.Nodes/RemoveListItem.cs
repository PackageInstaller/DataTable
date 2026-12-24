namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Collections/Lists")]
	[ExposeAsDefinition]
	[MemoryPackable(GenerateType.Object)]
	public class RemoveListItem<T> : CallableFunctionNode<List<T>, List<T>, T>, IMemoryPackable<RemoveListItem<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class RemoveListItemFormatter : MemoryPackFormatter<RemoveListItem<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref RemoveListItem<T> value)
			{
				RemoveListItem<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref RemoveListItem<T> value)
			{
				RemoveListItem<T>.Deserialize(ref reader, ref value);
			}
		}

		public override List<T> Invoke(List<T> list, T item)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((47939837));
			}
			if (TraceRt.On)
			{
				TraceRt.WS((ExprUtility.Xor((-1246794922), (-1309779365))));
			}
			list.Remove(item);
			return list;
		}

		static RemoveListItem()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<RemoveListItem<T>>())
			{
				MemoryPackFormatterProvider.Register(new RemoveListItemFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<RemoveListItem<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<RemoveListItem<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref RemoveListItem<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref RemoveListItem<T>? value)
		{
			byte b = default;
			if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
			{
				value = null;
				return;
			}
			byte b2 = (byte)(MemoryPackSerializer.release ? (0) : (0));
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
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(RemoveListItem<T>)), ((b2)), ((b)));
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
			value = new RemoveListItem<T>();
			_ = MemoryPackSerializer.release;
		}
	}
}
