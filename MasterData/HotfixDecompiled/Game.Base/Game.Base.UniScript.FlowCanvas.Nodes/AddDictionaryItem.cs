namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Collections/Dictionaries")]
	[ExposeAsDefinition]
	[MemoryPackable(GenerateType.Object)]
	public class AddDictionaryItem<T> : CallableFunctionNode<IDictionary<string, T>, IDictionary<string, T>, string, T>, IMemoryPackable<AddDictionaryItem<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AddDictionaryItemFormatter : MemoryPackFormatter<AddDictionaryItem<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AddDictionaryItem<T> value)
			{
				AddDictionaryItem<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref AddDictionaryItem<T> value)
			{
				AddDictionaryItem<T>.Deserialize(ref reader, ref value);
			}
		}

		public override IDictionary<string, T> Invoke(IDictionary<string, T> dict, string key, T item)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((188921854));
			}
			if (TraceRt.On)
			{
				TraceRt.WS((359601972));
			}
			dict[key] = item;
			return dict;
		}

		static AddDictionaryItem()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<AddDictionaryItem<T>>())
			{
				MemoryPackFormatterProvider.Register(new AddDictionaryItemFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<AddDictionaryItem<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<AddDictionaryItem<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AddDictionaryItem<T>? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
			}
			else
			{
				writer.WriteObjectHeader((byte)ExprUtility.Multiply((-1691519837), (0)));
			}
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AddDictionaryItem<T>? value)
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
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(AddDictionaryItem<T>)), ((b2)), ((b)));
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
			value = new AddDictionaryItem<T>();
			_ = MemoryPackSerializer.release;
		}
	}
}
