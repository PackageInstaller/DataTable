namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Collections/Lists")]
	[ExposeAsDefinition]
	[MemoryPackable(GenerateType.Object)]
	public class GetListItemIndex<T> : PureFunctionNode<int, List<T>, T>, IMemoryPackable<GetListItemIndex<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GetListItemIndexFormatter : MemoryPackFormatter<GetListItemIndex<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetListItemIndex<T> value)
			{
				GetListItemIndex<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref GetListItemIndex<T> value)
			{
				GetListItemIndex<T>.Deserialize(ref reader, ref value);
			}
		}

		public override int Invoke(List<T> list, T item)
		{
			return list.IndexOf(item);
		}

		static GetListItemIndex()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<GetListItemIndex<T>>())
			{
				MemoryPackFormatterProvider.Register(new GetListItemIndexFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<GetListItemIndex<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<GetListItemIndex<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetListItemIndex<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GetListItemIndex<T>? value)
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
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(GetListItemIndex<T>)), ((b2)), ((b)));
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
			value = new GetListItemIndex<T>();
			_ = MemoryPackSerializer.release;
		}
	}
}
