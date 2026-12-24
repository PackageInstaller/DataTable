namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Collections/Lists")]
	[ExposeAsDefinition]
	[MemoryPackable(GenerateType.Object)]
	public class ConvertToList<T> : PureFunctionNode<List<T>, T>, IMemoryPackable<ConvertToList<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ConvertToListFormatter : MemoryPackFormatter<ConvertToList<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ConvertToList<T> value)
			{
				ConvertToList<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref ConvertToList<T> value)
			{
				ConvertToList<T>.Deserialize(ref reader, ref value);
			}
		}

		public override List<T> Invoke(T item)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Add((1842275669), (-1674647827))));
			}
			List<T> list = new List<T>();
			if (TraceRt.On)
			{
				TraceRt.WS((450920062));
			}
			list.Add(item);
			return list;
		}

		static ConvertToList()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<ConvertToList<T>>())
			{
				MemoryPackFormatterProvider.Register(new ConvertToListFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<ConvertToList<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<ConvertToList<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ConvertToList<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ConvertToList<T>? value)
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
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ConvertToList<T>)), ((b2)), ((b)));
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
			value = new ConvertToList<T>();
			_ = MemoryPackSerializer.release;
		}
	}
}
