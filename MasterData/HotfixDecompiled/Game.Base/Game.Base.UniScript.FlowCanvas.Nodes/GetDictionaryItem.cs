namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Collections/Dictionaries")]
	[ExposeAsDefinition]
	[MemoryPackable(GenerateType.Object)]
	public class GetDictionaryItem<T> : CallableFunctionNode<T, IDictionary<string, T>, string>, IMemoryPackable<GetDictionaryItem<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GetDictionaryItemFormatter : MemoryPackFormatter<GetDictionaryItem<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetDictionaryItem<T> value)
			{
				GetDictionaryItem<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref GetDictionaryItem<T> value)
			{
				GetDictionaryItem<T>.Deserialize(ref reader, ref value);
			}
		}

		public override T Invoke(IDictionary<string, T> dict, string key)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((359929455));
			}
			return dict[key];
		}

		static GetDictionaryItem()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<GetDictionaryItem<T>>())
			{
				MemoryPackFormatterProvider.Register(new GetDictionaryItemFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<GetDictionaryItem<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<GetDictionaryItem<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetDictionaryItem<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GetDictionaryItem<T>? value)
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
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(GetDictionaryItem<T>)), ((b2)), ((b)));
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
			value = new GetDictionaryItem<T>();
			_ = MemoryPackSerializer.release;
		}
	}
}
