namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/FPs")]
	[Name("-", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("FP Subtract", "")]
	[MemoryPackable(GenerateType.Object)]
	public class FPSubtract : PureFunctionNode<FP, FP, FP>, IMemoryPackable<FPSubtract>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FPSubtractFormatter : MemoryPackFormatter<FPSubtract>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPSubtract value)
			{
				FPSubtract.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FPSubtract value)
			{
				FPSubtract.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(FPSubtract?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override FP Invoke(FP a, FP b)
		{
			return (a) - (b);
		}

		static FPSubtract()
		{
			FPSubtract.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_129_default;
			__obf_state_129_2:
				if (!MemoryPackFormatterProvider.IsRegistered<FPSubtract[]>())
				{
					goto __obf_state_129_3;
				}
				return;
			__obf_state_129_default:
				if (!MemoryPackFormatterProvider.IsRegistered<FPSubtract>())
				{
					goto __obf_state_129_1;
				}
				goto IL_0042;
			__obf_state_129_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPSubtract>)(new FPSubtractFormatter()));
				goto IL_0042;
			__obf_state_129_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPSubtract[]>)(new ArrayFormatter<FPSubtract>()));
					return;
				}
			IL_0042:
				goto __obf_state_129_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPSubtract? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FPSubtract? value)
		{
			int num = 2;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 3:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 7;
					break;
				case 9:
					value = new FPSubtract();
					_ = MemoryPackSerializer.release;
					return;
				case 6:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_015d;
				case 10:
					value = null;
					return;
				case 7:
					if (value == null)
					{
						goto IL_0127;
					}
					return;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(FPSubtract)), ((b2)), ((b)));
					return;
				case 0:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_015d;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 0 : 6);
					}
					else
					{
						num = 10;
					}
					break;
				case 5:
					b2 = (byte)num2;
					num = ((b == b2) ? 4 : 8);
					break;
				case 4:
					if (value == null)
					{
						goto IL_0127;
					}
					return;
				case 8:
					{
						num = ((b > b2) ? 1 : 3);
						break;
					}
					IL_0127:
					num = 9;
					break;
					IL_015d:
					num2 = num3;
					num = 5;
					break;
				}
			}
		}
	}
}
