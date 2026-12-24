namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Collections/Lists")]
	[ExposeAsDefinition]
	[MemoryPackable(GenerateType.Object)]
	public class GetFirstListItem<T> : PureFunctionNode<T, List<T>>, IGenericScript, IMemoryPackable<GetFirstListItem<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GetFirstListItemFormatter : MemoryPackFormatter<GetFirstListItem<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetFirstListItem<T> value)
			{
				GetFirstListItem<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref GetFirstListItem<T> value)
			{
				GetFirstListItem<T>.Deserialize(ref reader, ref value);
			}
		}

		public override T Invoke(List<T> list)
		{
			return list.FirstOrDefault();
		}

		static GetFirstListItem()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<GetFirstListItem<T>>())
			{
				MemoryPackFormatterProvider.Register(new GetFirstListItemFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<GetFirstListItem<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<GetFirstListItem<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetFirstListItem<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GetFirstListItem<T>? value)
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
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(GetFirstListItem<T>)), ((b2)), ((b)));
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
			value = new GetFirstListItem<T>();
			_ = MemoryPackSerializer.release;
		}
	}
}
