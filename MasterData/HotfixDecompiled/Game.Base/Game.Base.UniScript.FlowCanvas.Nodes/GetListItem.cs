namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Collections/Lists")]
	[ExposeAsDefinition]
	[MemoryPackable(GenerateType.Object)]
	public class GetListItem<T> : PureFunctionNode<T, List<T>, int>, IMemoryPackable<GetListItem<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GetListItemFormatter : MemoryPackFormatter<GetListItem<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetListItem<T> value)
			{
				GetListItem<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref GetListItem<T> value)
			{
				GetListItem<T>.Deserialize(ref reader, ref value);
			}
		}

		public override T Invoke(List<T> list, int index)
		{
			try
			{
				return list[index];
			}
			catch
			{
				return default;
			}
		}

		static GetListItem()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<GetListItem<T>>())
			{
				MemoryPackFormatterProvider.Register(new GetListItemFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<GetListItem<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<GetListItem<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetListItem<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GetListItem<T>? value)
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
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(GetListItem<T>)), ((b2)), ((b)));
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
			value = new GetListItem<T>();
			_ = MemoryPackSerializer.release;
		}
	}
}
