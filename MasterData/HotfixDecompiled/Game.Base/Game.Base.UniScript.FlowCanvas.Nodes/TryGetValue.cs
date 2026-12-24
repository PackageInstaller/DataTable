namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Collections/Dictionaries")]
	[ExposeAsDefinition]
	[MemoryPackable(GenerateType.Object)]
	public class TryGetValue<T> : CallableFunctionNode<T, IDictionary<string, T>, string>, IMemoryPackable<TryGetValue<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TryGetValueFormatter : MemoryPackFormatter<TryGetValue<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TryGetValue<T> value)
			{
				TryGetValue<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref TryGetValue<T> value)
			{
				TryGetValue<T>.Deserialize(ref reader, ref value);
			}
		}

		public bool exists
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = (value ? 1 : 0);
				if (TraceRt.On)
				{
					num = TraceRt.WI((num), (324459405));
				}
				field = (byte)num != 0;
			}
		}

		public override T Invoke(IDictionary<string, T> dict, string key)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((112682686));
			}
			T value = default;
			exists = dict.TryGetValue(key, out value);
			return value;
		}

		static TryGetValue()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<TryGetValue<T>>())
			{
				MemoryPackFormatterProvider.Register(new TryGetValueFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<TryGetValue<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<TryGetValue<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TryGetValue<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TryGetValue<T>? value)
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
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(TryGetValue<T>)), ((b2)), ((b)));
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
			value = new TryGetValue<T>();
			_ = MemoryPackSerializer.release;
		}
	}
}
