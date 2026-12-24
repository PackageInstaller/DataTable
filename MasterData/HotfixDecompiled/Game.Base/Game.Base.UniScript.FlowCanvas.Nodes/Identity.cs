namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Name("Identity", 10)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Utility")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Use this for organization. It returns exactly what is provided in the input.", "")]
	[ExposeAsDefinition]
	[MemoryPackable(GenerateType.Object)]
	public class Identity<T> : PureFunctionNode<T, T>, IMemoryPackable<Identity<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class IdentityFormatter : MemoryPackFormatter<Identity<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Identity<T> value)
			{
				Identity<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref Identity<T> value)
			{
				Identity<T>.Deserialize(ref reader, ref value);
			}
		}

		public override string name => null;

		public override T Invoke(T value)
		{
			return value;
		}

		static Identity()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<Identity<T>>())
			{
				MemoryPackFormatterProvider.Register(new IdentityFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<Identity<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<Identity<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Identity<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Identity<T>? value)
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
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Identity<T>)), ((b2)), ((b)));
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
			value = new Identity<T>();
			_ = MemoryPackSerializer.release;
		}
	}
}
