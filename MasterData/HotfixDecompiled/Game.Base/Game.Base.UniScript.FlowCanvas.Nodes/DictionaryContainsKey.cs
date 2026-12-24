namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Collections/Dictionaries")]
	[ExposeAsDefinition]
	[MemoryPackable(GenerateType.Object)]
	public class DictionaryContainsKey<T> : CallableFunctionNode<bool, IDictionary<string, T>, string>, IMemoryPackable<DictionaryContainsKey<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class DictionaryContainsKeyFormatter : MemoryPackFormatter<DictionaryContainsKey<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DictionaryContainsKey<T> value)
			{
				DictionaryContainsKey<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref DictionaryContainsKey<T> value)
			{
				DictionaryContainsKey<T>.Deserialize(ref reader, ref value);
			}
		}

		public override bool Invoke(IDictionary<string, T> dict, string key)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((249058283));
			}
			return dict.ContainsKey(key);
		}

		static DictionaryContainsKey()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<DictionaryContainsKey<T>>())
			{
				MemoryPackFormatterProvider.Register(new DictionaryContainsKeyFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<DictionaryContainsKey<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<DictionaryContainsKey<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DictionaryContainsKey<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DictionaryContainsKey<T>? value)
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
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(DictionaryContainsKey<T>)), ((b2)), ((b)));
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
			value = new DictionaryContainsKey<T>();
			_ = MemoryPackSerializer.release;
		}
	}
}
