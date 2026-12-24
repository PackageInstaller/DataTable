namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/FPs")]
	[Name("≥", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("FP Greater Or Equal Than", "")]
	[MemoryPackable(GenerateType.Object)]
	public class FPGreaterEqualThan : PureFunctionNode<bool, FP, FP>, IMemoryPackable<FPGreaterEqualThan>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FPGreaterEqualThanFormatter : MemoryPackFormatter<FPGreaterEqualThan>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPGreaterEqualThan value)
			{
				FPGreaterEqualThan.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FPGreaterEqualThan value)
			{
				FPGreaterEqualThan.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(FPGreaterEqualThan?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override bool Invoke(FP a, FP b)
		{
			return (a) >= (b);
		}

		static FPGreaterEqualThan()
		{
			FPGreaterEqualThan.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_133_default;
			__obf_state_133_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPGreaterEqualThan[]>)(new ArrayFormatter<FPGreaterEqualThan>()));
				return;
			__obf_state_133_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPGreaterEqualThan>)(new FPGreaterEqualThanFormatter()));
				goto IL_0040;
			__obf_state_133_3:
				if (!MemoryPackFormatterProvider.IsRegistered<FPGreaterEqualThan[]>())
				{
					goto __obf_state_133_0;
				}
				return;
			__obf_state_133_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<FPGreaterEqualThan>())
					{
						goto __obf_state_133_2;
					}
					goto IL_0040;
				}
			IL_0040:
				goto __obf_state_133_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPGreaterEqualThan? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FPGreaterEqualThan? value)
		{
			int num = 2;
			byte b2 = default;
			byte b = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 8:
					value = null;
					return;
				case 4:
					num = ((b2 > b) ? 1 : 7);
					break;
				case 6:
					value = new FPGreaterEqualThan();
					_ = MemoryPackSerializer.release;
					return;
				case 5:
					b = (byte)num3;
					num = ((b2 != b) ? 4 : 0);
					break;
				case 0:
					if (value == null)
					{
						goto IL_00fc;
					}
					return;
				case 9:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_014e;
				case 7:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 10;
					break;
				case 10:
					if (value == null)
					{
						goto IL_00fc;
					}
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = (MemoryPackSerializer.release ? 9 : 3);
					}
					else
					{
						num = 8;
					}
					break;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(FPGreaterEqualThan)), ((b)), ((b2)));
					return;
				case 3:
					{
						num2 = 0;
						goto IL_014e;
					}
					IL_00fc:
					num = 6;
					break;
					IL_014e:
					num3 = num2;
					num = 5;
					break;
				}
			}
		}
	}
}
