namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Collections/Lists")]
	[MemoryPackable(GenerateType.Object)]
	public class ClearList<T> : CallableFunctionNode<List<T>, List<T>>, IMemoryPackable<ClearList<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ClearListFormatter : MemoryPackFormatter<ClearList<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ClearList<T> value)
			{
				ClearList<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref ClearList<T> value)
			{
				ClearList<T>.Deserialize(ref reader, ref value);
			}
		}

		public override List<T> Invoke(List<T> list)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((459669643));
			}
			if (TraceRt.On)
			{
				TraceRt.WS((145092342));
			}
			list.Clear();
			return list;
		}

		static ClearList()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<ClearList<T>>())
			{
				MemoryPackFormatterProvider.Register(new ClearListFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<ClearList<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<ClearList<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ClearList<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ClearList<T>? value)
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
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ClearList<T>)), ((b2)), ((b)));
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
			value = new ClearList<T>();
			_ = MemoryPackSerializer.release;
		}
	}
}
