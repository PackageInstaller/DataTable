namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Convert")]
	[Game.Base.UniScript.CanvasCore.Design.Description("将 FP(定点数) 转换为 float", "")]
	[MemoryPackable(GenerateType.Object)]
	public class FPToFloat : PureFunctionNode<float, FP>, IMemoryPackable<FPToFloat>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FPToFloatFormatter : MemoryPackFormatter<FPToFloat>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPToFloat value)
			{
				FPToFloat.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FPToFloat value)
			{
				FPToFloat.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(FPToFloat?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override float Invoke(FP value)
		{
			return (float)(value);
		}

		static FPToFloat()
		{
			FPToFloat.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_118_default;
			__obf_state_118_0:
				if (!MemoryPackFormatterProvider.IsRegistered<FPToFloat[]>())
				{
					goto __obf_state_118_1;
				}
				return;
			__obf_state_118_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPToFloat[]>)(new ArrayFormatter<FPToFloat>()));
				return;
			__obf_state_118_default:
				if (!MemoryPackFormatterProvider.IsRegistered<FPToFloat>())
				{
					goto __obf_state_118_2;
				}
				goto IL_002c;
			__obf_state_118_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPToFloat>)(new FPToFloatFormatter()));
					goto IL_002c;
				}
			IL_002c:
				goto __obf_state_118_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPToFloat? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FPToFloat? value)
		{
			int num = 2;
			byte b2 = default;
			byte b = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 7:
					value = null;
					return;
				case 0:
					num3 = 0;
					goto IL_0136;
				case 6:
					if (value == null)
					{
						goto IL_00af;
					}
					return;
				case 5:
					num3 = 0;
					goto IL_0136;
				case 8:
					if (value == null)
					{
						goto IL_00af;
					}
					return;
				case 9:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(FPToFloat)), ((b2)), ((b)));
					return;
				case 4:
					b2 = (byte)num2;
					num = ((b == b2) ? 6 : 3);
					break;
				case 1:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 8;
					break;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 0 : 5);
					}
					else
					{
						num = 7;
					}
					break;
				case 3:
					num = ((b <= b2) ? 1 : 9);
					break;
				case 10:
					{
						value = new FPToFloat();
						_ = MemoryPackSerializer.release;
						return;
					}
					IL_0136:
					num2 = num3;
					num = 4;
					break;
					IL_00af:
					num = 10;
					break;
				}
			}
		}
	}
}
