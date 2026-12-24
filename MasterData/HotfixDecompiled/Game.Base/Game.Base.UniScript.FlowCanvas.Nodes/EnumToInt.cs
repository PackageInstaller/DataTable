namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Convert")]
	[Game.Base.UniScript.CanvasCore.Design.Description("将枚举 T 转换为 int", "")]
	[ExposeAsDefinition]
	[MemoryPackable(GenerateType.Object)]
	public class EnumToInt<T> : PureFunctionNode<int, T>, IMemoryPackable<EnumToInt<T>>, IMemoryPackFormatterRegister where T : struct, Enum
	{
		[Preserve]
		private sealed class EnumToIntFormatter : MemoryPackFormatter<EnumToInt<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref EnumToInt<T> value)
			{
				EnumToInt<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref EnumToInt<T> value)
			{
				EnumToInt<T>.Deserialize(ref reader, ref value);
			}
		}

		public override int Invoke(T value)
		{
			return EnumValueConverter<T>.ToInt32(ref value);
		}

		static EnumToInt()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<EnumToInt<T>>())
			{
				MemoryPackFormatterProvider.Register(new EnumToIntFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<EnumToInt<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<EnumToInt<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref EnumToInt<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref EnumToInt<T>? value)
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
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(EnumToInt<T>)), ((b2)), ((b)));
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
			value = new EnumToInt<T>();
			_ = MemoryPackSerializer.release;
		}
	}
}
