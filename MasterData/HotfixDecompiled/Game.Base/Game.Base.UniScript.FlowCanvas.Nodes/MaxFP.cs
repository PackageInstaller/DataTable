namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/FPs")]
	[Name("Max", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class MaxFP : PureFunctionNode<FP, FP, FP>, IMemoryPackable<MaxFP>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class MaxFPFormatter : MemoryPackFormatter<MaxFP>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MaxFP value)
			{
				MaxFP.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref MaxFP value)
			{
				MaxFP.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(MaxFP?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override FP Invoke(FP a, FP b)
		{
			switch (0)
			{
			default:
				if (!(a) > (b))
				{
					return b;
				}
				return a;
			}
		}

		static MaxFP()
		{
			MaxFP.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_151_default;
			__obf_state_151_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<MaxFP>)(new MaxFPFormatter()));
				goto IL_004d;
			__obf_state_151_default:
				if (!MemoryPackFormatterProvider.IsRegistered<MaxFP>())
				{
					goto __obf_state_151_3;
				}
				goto IL_004d;
			__obf_state_151_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<MaxFP[]>)(new ArrayFormatter<MaxFP>()));
				return;
			__obf_state_151_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<MaxFP[]>())
					{
						goto __obf_state_151_1;
					}
					return;
				}
			IL_004d:
				goto __obf_state_151_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MaxFP? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref MaxFP? value)
		{
			int num = 3;
			byte b2 = default;
			byte b = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = (MemoryPackSerializer.release ? 7 : 5);
					}
					else
					{
						num = 6;
					}
					break;
				case 2:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(MaxFP)), ((b)), ((b2)));
					return;
				case 0:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 9;
					break;
				case 10:
					value = new MaxFP();
					_ = MemoryPackSerializer.release;
					return;
				case 5:
					num3 = 0;
					goto IL_013c;
				case 7:
					num3 = 0;
					goto IL_013c;
				case 6:
					value = null;
					return;
				case 1:
					num = ((b2 > b) ? 2 : 0);
					break;
				case 9:
					if (value == null)
					{
						goto IL_0060;
					}
					return;
				case 4:
					if (value == null)
					{
						goto IL_0060;
					}
					return;
				case 8:
					{
						b = (byte)num2;
						num = ((b2 != b) ? 1 : 4);
						break;
					}
					IL_0060:
					num = 10;
					break;
					IL_013c:
					num2 = num3;
					num = 8;
					break;
				}
			}
		}
	}
}
