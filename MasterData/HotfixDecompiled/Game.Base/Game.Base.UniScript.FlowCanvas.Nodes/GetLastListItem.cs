namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Collections/Lists")]
	[ExposeAsDefinition]
	[MemoryPackable(GenerateType.Object)]
	public class GetLastListItem<T> : PureFunctionNode<T, List<T>>, IGenericScript, IMemoryPackable<GetLastListItem<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GetLastListItemFormatter : MemoryPackFormatter<GetLastListItem<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetLastListItem<T> value)
			{
				GetLastListItem<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref GetLastListItem<T> value)
			{
				GetLastListItem<T>.Deserialize(ref reader, ref value);
			}
		}

		public override T Invoke(List<T> list)
		{
			return list.LastOrDefault();
		}

		static GetLastListItem()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<GetLastListItem<T>>())
			{
				MemoryPackFormatterProvider.Register(new GetLastListItemFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<GetLastListItem<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<GetLastListItem<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetLastListItem<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GetLastListItem<T>? value)
		{
			byte b = default;
			if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
			{
				value = null;
				return;
			}
			byte b2 = (byte)(MemoryPackSerializer.release ? ExprUtility.Multiply((-1691519837), (0)) : (0));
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
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(GetLastListItem<T>)), ((b2)), ((b)));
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
			value = new GetLastListItem<T>();
			_ = MemoryPackSerializer.release;
		}
	}
}
