namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Convert")]
	[Game.Base.UniScript.CanvasCore.Design.Description("将 int 转换为枚举 T", "")]
	[ExposeAsDefinition]
	[MemoryPackable(GenerateType.Object)]
	public class IntToEnum<T> : PureFunctionNode<T, int>, IMemoryPackable<IntToEnum<T>>, IMemoryPackFormatterRegister where T : struct, Enum
	{
		[Preserve]
		private sealed class IntToEnumFormatter : MemoryPackFormatter<IntToEnum<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IntToEnum<T> value)
			{
				IntToEnum<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref IntToEnum<T> value)
			{
				IntToEnum<T>.Deserialize(ref reader, ref value);
			}
		}

		public override T Invoke(int value)
		{
			return EnumValueConverter<T>.FromInt32(value);
		}

		static IntToEnum()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<IntToEnum<T>>())
			{
				MemoryPackFormatterProvider.Register(new IntToEnumFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<IntToEnum<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<IntToEnum<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IntToEnum<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref IntToEnum<T>? value)
		{
			byte b = default;
			if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
			{
				value = null;
				return;
			}
			byte b2 = (byte)(MemoryPackSerializer.release ? ExprUtility.Multiply((-1691519837), (0)) : ExprUtility.Multiply((-1691519837), (0)));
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
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(IntToEnum<T>)), ((b2)), ((b)));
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
			value = new IntToEnum<T>();
			_ = MemoryPackSerializer.release;
		}
	}
}
