namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Convert")]
	[Game.Base.UniScript.CanvasCore.Design.Description("将 float 转换为 FP(定点数)", "")]
	[MemoryPackable(GenerateType.Object)]
	public class FloatToFP : PureFunctionNode<FP, float>, IMemoryPackable<FloatToFP>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FloatToFPFormatter : MemoryPackFormatter<FloatToFP>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FloatToFP value)
			{
				FloatToFP.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FloatToFP value)
			{
				FloatToFP.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(FloatToFP?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override FP Invoke(float value)
		{
			return (FP)(value);
		}

		static FloatToFP()
		{
			FloatToFP.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_119_default;
			__obf_state_119_default:
				if (!MemoryPackFormatterProvider.IsRegistered<FloatToFP>())
				{
					goto __obf_state_119_2;
				}
				goto IL_002c;
			__obf_state_119_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FloatToFP>)(new FloatToFPFormatter()));
				goto IL_002c;
			__obf_state_119_0:
				if (!MemoryPackFormatterProvider.IsRegistered<FloatToFP[]>())
				{
					goto __obf_state_119_1;
				}
				return;
			__obf_state_119_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<FloatToFP[]>)(new ArrayFormatter<FloatToFP>()));
					return;
				}
			IL_002c:
				goto __obf_state_119_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FloatToFP? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FloatToFP? value)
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
				case 3:
					b2 = (byte)num3;
					num = ((b == b2) ? 6 : 7);
					break;
				case 9:
					value = new FloatToFP();
					_ = MemoryPackSerializer.release;
					return;
				case 1:
					if (value == null)
					{
						goto IL_00fb;
					}
					return;
				case 2:
					num2 = 0;
					goto IL_014b;
				case 0:
					num2 = 0;
					goto IL_014b;
				case 8:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 1;
					break;
				case 6:
					if (value == null)
					{
						goto IL_00fb;
					}
					return;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(FloatToFP)), ((b2)), ((b)));
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 2 : 0);
					}
					else
					{
						num = 5;
					}
					break;
				case 7:
					num = ((b <= b2) ? 8 : 4);
					break;
				case 5:
					{
						value = null;
						return;
					}
					IL_014b:
					num3 = num2;
					num = 3;
					break;
					IL_00fb:
					num = 9;
					break;
				}
			}
		}
	}
}
