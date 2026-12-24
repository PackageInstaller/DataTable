namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/FPs")]
	[Name("Invert", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("FP Invert the input ( value = value * -1 )", "")]
	[MemoryPackable(GenerateType.Object)]
	public class FPInvert : PureFunctionNode<FP, FP>, IMemoryPackable<FPInvert>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FPInvertFormatter : MemoryPackFormatter<FPInvert>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPInvert value)
			{
				FPInvert.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FPInvert value)
			{
				FPInvert.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(FPInvert?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override FP Invoke(FP value)
		{
			return (value) * ((FP)(-1));
		}

		static FPInvert()
		{
			FPInvert.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_135_default;
			__obf_state_135_default:
				if (!MemoryPackFormatterProvider.IsRegistered<FPInvert>())
				{
					goto __obf_state_135_1;
				}
				goto IL_0053;
			__obf_state_135_2:
				if (!MemoryPackFormatterProvider.IsRegistered<FPInvert[]>())
				{
					goto __obf_state_135_3;
				}
				return;
			__obf_state_135_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPInvert>)(new FPInvertFormatter()));
				goto IL_0053;
			__obf_state_135_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPInvert[]>)(new ArrayFormatter<FPInvert>()));
					return;
				}
			IL_0053:
				goto __obf_state_135_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPInvert? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FPInvert? value)
		{
			int num = 10;
			byte b2 = default;
			byte b = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 8:
					num3 = 0;
					goto IL_0148;
				case 5:
					if (value == null)
					{
						goto IL_0124;
					}
					return;
				case 2:
					value = new FPInvert();
					_ = MemoryPackSerializer.release;
					return;
				case 6:
					value = null;
					return;
				case 3:
					num3 = 0;
					goto IL_0148;
				case 9:
					num = ((b2 > b) ? 0 : 1);
					break;
				case 4:
					if (value == null)
					{
						goto IL_0124;
					}
					return;
				case 1:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 5;
					break;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = (MemoryPackSerializer.release ? 3 : 8);
					}
					else
					{
						num = 6;
					}
					break;
				case 0:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(FPInvert)), ((b)), ((b2)));
					return;
				case 7:
					{
						b = (byte)num2;
						num = ((b2 != b) ? 9 : 4);
						break;
					}
					IL_0148:
					num2 = num3;
					num = 7;
					break;
					IL_0124:
					num = 2;
					break;
				}
			}
		}
	}
}
