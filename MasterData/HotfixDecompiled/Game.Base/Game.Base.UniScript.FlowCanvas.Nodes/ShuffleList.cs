namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Collections/Lists")]
	[ExposeAsDefinition]
	[MemoryPackable(GenerateType.Object)]
	public class ShuffleList<T> : CallableFunctionNode<List<T>, List<T>>, IMemoryPackable<ShuffleList<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ShuffleListFormatter : MemoryPackFormatter<ShuffleList<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ShuffleList<T> value)
			{
				ShuffleList<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref ShuffleList<T> value)
			{
				ShuffleList<T>.Deserialize(ref reader, ref value);
			}
		}

		public override List<T> Invoke(List<T> list)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((486790203));
			}
			for (int num = list.Count - (1); num > 0; num -= ExprUtility.Xor((-2097817526), (-2097817525)))
			{
				TSRandom tSRandom = ((EngineRuntime)(((Graph)(((Node)(((SimplexNode)(this)).parentNode)).graph)).engine)).random;
				TraceRt.Rand((9770610));
				int index = (int)(long)(TSMath.Floor(((((TSRandom)(tSRandom)).NextFP()) * ((FP)(num + ExprUtility.Xor((-2097817526), (-2097817525)))))));
				T value = list[num];
				int index2 = num;
				T value2 = list[index];
				if (TraceRt.On)
				{
					TraceRt.WS((241127899));
				}
				list[index2] = value2;
				if (TraceRt.On)
				{
					TraceRt.WS((0x6D0B9C55 ^ 1875292439));
				}
				list[index] = value;
			}
			return list;
		}

		static ShuffleList()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<ShuffleList<T>>())
			{
				MemoryPackFormatterProvider.Register(new ShuffleListFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<ShuffleList<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<ShuffleList<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ShuffleList<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ShuffleList<T>? value)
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
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ShuffleList<T>)), ((b2)), ((b)));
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
			value = new ShuffleList<T>();
			_ = MemoryPackSerializer.release;
		}
	}
}
