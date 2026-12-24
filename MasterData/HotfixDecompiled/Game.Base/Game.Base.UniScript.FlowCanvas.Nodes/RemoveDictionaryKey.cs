namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Collections/Dictionaries")]
	[ExposeAsDefinition]
	[MemoryPackable(GenerateType.Object)]
	public class RemoveDictionaryKey<T> : CallableFunctionNode<IDictionary<string, T>, IDictionary<string, T>, string>, IMemoryPackable<RemoveDictionaryKey<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class RemoveDictionaryKeyFormatter : MemoryPackFormatter<RemoveDictionaryKey<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref RemoveDictionaryKey<T> value)
			{
				RemoveDictionaryKey<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref RemoveDictionaryKey<T> value)
			{
				RemoveDictionaryKey<T>.Deserialize(ref reader, ref value);
			}
		}

		public override IDictionary<string, T> Invoke(IDictionary<string, T> dict, string key)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((120179711));
			}
			if (TraceRt.On)
			{
				TraceRt.WS((ExprUtility.Multiply((-930335269), (-1124232312))));
			}
			dict.Remove(key);
			return dict;
		}

		static RemoveDictionaryKey()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<RemoveDictionaryKey<T>>())
			{
				MemoryPackFormatterProvider.Register(new RemoveDictionaryKeyFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<RemoveDictionaryKey<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<RemoveDictionaryKey<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref RemoveDictionaryKey<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref RemoveDictionaryKey<T>? value)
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
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(RemoveDictionaryKey<T>)), ((b2)), ((b)));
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
			value = new RemoveDictionaryKey<T>();
			_ = MemoryPackSerializer.release;
		}
	}
}
