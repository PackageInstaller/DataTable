namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/TSVector")]
	[Name("÷", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Vectro3 Divide", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TSVectorDivide : PureFunctionNode<TSVector, TSVector, FP>, IMemoryPackable<TSVectorDivide>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TSVectorDivideFormatter : MemoryPackFormatter<TSVectorDivide>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TSVectorDivide value)
			{
				TSVectorDivide.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TSVectorDivide value)
			{
				TSVectorDivide.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(TSVectorDivide?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override TSVector Invoke(TSVector a, FP b)
		{
			return (a) / (b);
		}

		static TSVectorDivide()
		{
			TSVectorDivide.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_163_default;
			__obf_state_163_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TSVectorDivide>())
				{
					goto __obf_state_163_2;
				}
				goto IL_0034;
			__obf_state_163_0:
				if (!MemoryPackFormatterProvider.IsRegistered<TSVectorDivide[]>())
				{
					goto __obf_state_163_1;
				}
				return;
			__obf_state_163_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TSVectorDivide[]>)(new ArrayFormatter<TSVectorDivide>()));
				return;
			__obf_state_163_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TSVectorDivide>)(new TSVectorDivideFormatter()));
					goto IL_0034;
				}
			IL_0034:
				goto __obf_state_163_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TSVectorDivide? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TSVectorDivide? value)
		{
			int num = 10;
			byte b2 = default;
			int num3 = default;
			byte b = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 8:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_013f;
				case 4:
					b2 = (byte)num3;
					num = ((b != b2) ? 5 : 2);
					break;
				case 6:
					num2 = 0;
					goto IL_013f;
				case 2:
					if (value == null)
					{
						goto IL_0077;
					}
					return;
				case 5:
					num = ((b <= b2) ? 0 : 7);
					break;
				case 1:
					value = null;
					return;
				case 9:
					if (value == null)
					{
						goto IL_0077;
					}
					return;
				case 7:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(TSVectorDivide)), ((b2)), ((b)));
					return;
				case 0:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 9;
					break;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 6 : 8);
					}
					else
					{
						num = 1;
					}
					break;
				case 3:
					{
						value = new TSVectorDivide();
						_ = MemoryPackSerializer.release;
						return;
					}
					IL_013f:
					num3 = num2;
					num = 4;
					break;
					IL_0077:
					num = 3;
					break;
				}
			}
		}
	}
}
