namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Convert")]
	[Game.Base.UniScript.CanvasCore.Design.Description("将 int 转换为 FP(定点数)", "")]
	[MemoryPackable(GenerateType.Object)]
	public class IntToFP : PureFunctionNode<FP, int>, IMemoryPackable<IntToFP>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class IntToFPFormatter : MemoryPackFormatter<IntToFP>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IntToFP value)
			{
				IntToFP.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref IntToFP value)
			{
				IntToFP.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(IntToFP?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override FP Invoke(int value)
		{
			return (FP)(value);
		}

		static IntToFP()
		{
			IntToFP.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_117_default;
			__obf_state_117_2:
				if (!MemoryPackFormatterProvider.IsRegistered<IntToFP[]>())
				{
					goto __obf_state_117_3;
				}
				return;
			__obf_state_117_default:
				if (!MemoryPackFormatterProvider.IsRegistered<IntToFP>())
				{
					goto __obf_state_117_1;
				}
				goto IL_0053;
			__obf_state_117_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IntToFP>)(new IntToFPFormatter()));
				goto IL_0053;
			__obf_state_117_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<IntToFP[]>)(new ArrayFormatter<IntToFP>()));
					return;
				}
			IL_0053:
				goto __obf_state_117_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IntToFP? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref IntToFP? value)
		{
			int num = 2;
			byte b2 = default;
			int num2 = default;
			byte b = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 5:
					value = new IntToFP();
					_ = MemoryPackSerializer.release;
					return;
				case 4:
					num3 = 0;
					goto IL_013f;
				case 1:
					b2 = (byte)num2;
					num = ((b == b2) ? 0 : 7);
					break;
				case 10:
					num3 = 0;
					goto IL_013f;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 10 : 4);
					}
					else
					{
						num = 6;
					}
					break;
				case 3:
					if (value == null)
					{
						goto IL_010b;
					}
					return;
				case 8:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(IntToFP)), ((b2)), ((b)));
					return;
				case 7:
					num = ((b <= b2) ? 9 : 8);
					break;
				case 6:
					value = null;
					return;
				case 9:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 3;
					break;
				case 0:
					{
						if (value == null)
						{
							goto IL_010b;
						}
						return;
					}
					IL_013f:
					num2 = num3;
					num = 1;
					break;
					IL_010b:
					num = 5;
					break;
				}
			}
		}
	}
}
