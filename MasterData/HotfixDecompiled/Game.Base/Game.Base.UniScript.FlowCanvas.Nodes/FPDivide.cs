namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/FPs")]
	[Name("÷", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("FP Divide", "")]
	[MemoryPackable(GenerateType.Object)]
	public class FPDivide : PureFunctionNode<FP, FP, FP>, IMemoryPackable<FPDivide>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FPDivideFormatter : MemoryPackFormatter<FPDivide>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPDivide value)
			{
				FPDivide.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FPDivide value)
			{
				FPDivide.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(FPDivide?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override FP Invoke(FP a, FP b)
		{
			return (a) / (b);
		}

		static FPDivide()
		{
			FPDivide.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_131_default;
			__obf_state_131_default:
				if (!MemoryPackFormatterProvider.IsRegistered<FPDivide>())
				{
					goto __obf_state_131_2;
				}
				goto IL_0034;
			__obf_state_131_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPDivide[]>)(new ArrayFormatter<FPDivide>()));
				return;
			__obf_state_131_0:
				if (!MemoryPackFormatterProvider.IsRegistered<FPDivide[]>())
				{
					goto __obf_state_131_1;
				}
				return;
			__obf_state_131_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPDivide>)(new FPDivideFormatter()));
					goto IL_0034;
				}
			IL_0034:
				goto __obf_state_131_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPDivide? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FPDivide? value)
		{
			int num = 7;
			byte b2 = default;
			byte b = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					num2 = 0;
					goto IL_013f;
				case 2:
					value = new FPDivide();
					_ = MemoryPackSerializer.release;
					return;
				case 5:
					if (value == null)
					{
						goto IL_0134;
					}
					return;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(FPDivide)), ((b2)), ((b)));
					return;
				case 4:
					num2 = 0;
					goto IL_013f;
				case 9:
					num = ((b <= b2) ? 0 : 6);
					break;
				case 3:
					b2 = (byte)num3;
					num = ((b == b2) ? 5 : 9);
					break;
				case 8:
					value = null;
					return;
				case 0:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 10;
					break;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 4 : 1);
					}
					else
					{
						num = 8;
					}
					break;
				case 10:
					{
						if (value == null)
						{
							goto IL_0134;
						}
						return;
					}
					IL_013f:
					num3 = num2;
					num = 3;
					break;
					IL_0134:
					num = 2;
					break;
				}
			}
		}
	}
}
