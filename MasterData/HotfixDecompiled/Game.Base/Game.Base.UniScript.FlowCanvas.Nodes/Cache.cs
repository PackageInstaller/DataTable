namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Name("Cache", 9)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Utility")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Caches the value only when the node is called.", "")]
	[ExposeAsDefinition]
	[MemoryPackable(GenerateType.Object)]
	public class Cache<T> : CallableFunctionNode<T, T>, IMemoryPackable<Cache<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CacheFormatter : MemoryPackFormatter<Cache<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Cache<T> value)
			{
				Cache<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref Cache<T> value)
			{
				Cache<T>.Deserialize(ref reader, ref value);
			}
		}

		public override T Invoke(T value)
		{
			return value;
		}

		static Cache()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<Cache<T>>())
			{
				MemoryPackFormatterProvider.Register(new CacheFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<Cache<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<Cache<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Cache<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Cache<T>? value)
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
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Cache<T>)), ((b2)), ((b)));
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
			value = new Cache<T>();
			_ = MemoryPackSerializer.release;
		}
	}
}
