namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/FPs")]
	[Name("Min", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class MinFP : PureFunctionNode<FP, FP, FP>, IMemoryPackable<MinFP>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class MinFPFormatter : MemoryPackFormatter<MinFP>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MinFP value)
			{
				MinFP.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref MinFP value)
			{
				MinFP.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(MinFP?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override FP Invoke(FP a, FP b)
		{
			switch (0)
			{
			default:
				if (!(a) < (b))
				{
					return b;
				}
				return a;
			}
		}

		static MinFP()
		{
			MinFP.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_152_default;
			__obf_state_152_0:
				if (!MemoryPackFormatterProvider.IsRegistered<MinFP[]>())
				{
					goto __obf_state_152_3;
				}
				return;
			__obf_state_152_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<MinFP[]>)(new ArrayFormatter<MinFP>()));
				return;
			__obf_state_152_default:
				if (!MemoryPackFormatterProvider.IsRegistered<MinFP>())
				{
					goto __obf_state_152_1;
				}
				goto IL_0053;
			__obf_state_152_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<MinFP>)(new MinFPFormatter()));
					goto IL_0053;
				}
			IL_0053:
				goto __obf_state_152_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MinFP? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref MinFP? value)
		{
			int num = 3;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 1:
					num = ((b > b2) ? 4 : 2);
					break;
				case 7:
					if (value == null)
					{
						goto IL_00f7;
					}
					return;
				case 6:
					num2 = 0;
					goto IL_0151;
				case 9:
					num2 = 0;
					goto IL_0151;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(MinFP)), ((b2)), ((b)));
					return;
				case 8:
					value = null;
					return;
				case 2:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 7;
					break;
				case 10:
					b2 = (byte)num3;
					num = ((b == b2) ? 0 : 1);
					break;
				case 0:
					if (value == null)
					{
						goto IL_00f7;
					}
					return;
				case 5:
					value = new MinFP();
					_ = MemoryPackSerializer.release;
					return;
				default:
					{
						if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
						{
							num = (MemoryPackSerializer.release ? 9 : 6);
						}
						else
						{
							num = 8;
						}
						break;
					}
					IL_0151:
					num3 = num2;
					num = 10;
					break;
					IL_00f7:
					num = 5;
					break;
				}
			}
		}
	}
}
