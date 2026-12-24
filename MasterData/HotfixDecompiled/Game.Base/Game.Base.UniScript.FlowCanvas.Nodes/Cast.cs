namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Utility")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Custom cast input object to type T. Note that casts are already automatic at a connection-level. Use this only if necessary in your setup.", "")]
	[ExposeAsDefinition]
	[MemoryPackable(GenerateType.Object)]
	public class Cast<T> : PureFunctionNode<T, object>, IMemoryPackable<Cast<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CastFormatter : MemoryPackFormatter<Cast<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Cast<T> value)
			{
				Cast<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref Cast<T> value)
			{
				Cast<T>.Deserialize(ref reader, ref value);
			}
		}

		public override T Invoke(object obj)
		{
			return (T)obj;
		}

		static Cast()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<Cast<T>>())
			{
				MemoryPackFormatterProvider.Register(new CastFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<Cast<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<Cast<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Cast<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Cast<T>? value)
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
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Cast<T>)), ((b2)), ((b)));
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
			value = new Cast<T>();
			_ = MemoryPackSerializer.release;
		}
	}
}
