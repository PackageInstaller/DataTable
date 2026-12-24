namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Collections/Lists")]
	[ExposeAsDefinition]
	[MemoryPackable(GenerateType.Object)]
	public class RemoveListItemAt<T> : CallableFunctionNode<List<T>, List<T>, int>, IMemoryPackable<RemoveListItemAt<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class RemoveListItemAtFormatter : MemoryPackFormatter<RemoveListItemAt<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref RemoveListItemAt<T> value)
			{
				RemoveListItemAt<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref RemoveListItemAt<T> value)
			{
				RemoveListItemAt<T>.Deserialize(ref reader, ref value);
			}
		}

		public override List<T> Invoke(List<T> list, int index)
		{
			if (TraceRt.On)
			{
				TraceRt.E1((444133815), (index));
			}
			if (TraceRt.On)
			{
				TraceRt.WS((ExprUtility.Multiply((956169285), (1608879530))));
			}
			list.RemoveAt(index);
			return list;
		}

		static RemoveListItemAt()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<RemoveListItemAt<T>>())
			{
				MemoryPackFormatterProvider.Register(new RemoveListItemAtFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<RemoveListItemAt<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<RemoveListItemAt<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref RemoveListItemAt<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref RemoveListItemAt<T>? value)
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
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(RemoveListItemAt<T>)), ((b2)), ((b)));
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
			value = new RemoveListItemAt<T>();
			_ = MemoryPackSerializer.release;
		}
	}
}
