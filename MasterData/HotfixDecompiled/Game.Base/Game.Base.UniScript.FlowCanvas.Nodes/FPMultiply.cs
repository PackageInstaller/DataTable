namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/FPs")]
	[Name("×", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("FP Mutliply", "")]
	[MemoryPackable(GenerateType.Object)]
	public class FPMultiply : PureFunctionNode<FP, FP, FP>, IMemoryPackable<FPMultiply>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FPMultiplyFormatter : MemoryPackFormatter<FPMultiply>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPMultiply value)
			{
				FPMultiply.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FPMultiply value)
			{
				FPMultiply.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(FPMultiply?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override FP Invoke(FP a, FP b)
		{
			return (a) * (b);
		}

		static FPMultiply()
		{
			FPMultiply.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_130_default;
			__obf_state_130_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPMultiply[]>)(new ArrayFormatter<FPMultiply>()));
				return;
			__obf_state_130_default:
				if (!MemoryPackFormatterProvider.IsRegistered<FPMultiply>())
				{
					goto __obf_state_130_1;
				}
				goto IL_0064;
			__obf_state_130_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPMultiply>)(new FPMultiplyFormatter()));
				goto IL_0064;
			__obf_state_130_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<FPMultiply[]>())
					{
						goto __obf_state_130_3;
					}
					return;
				}
			IL_0064:
				goto __obf_state_130_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPMultiply? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FPMultiply? value)
		{
			int num = 7;
			byte b2 = default;
			int num3 = default;
			byte b = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 8:
					b2 = (byte)num3;
					num = ((b == b2) ? 4 : 0);
					break;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(FPMultiply)), ((b2)), ((b)));
					return;
				case 3:
					value = new FPMultiply();
					_ = MemoryPackSerializer.release;
					return;
				case 0:
					num = ((b > b2) ? 1 : 9);
					break;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 2 : 5);
					}
					else
					{
						num = 6;
					}
					break;
				case 9:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 10;
					break;
				case 10:
					if (value == null)
					{
						goto IL_00e1;
					}
					return;
				case 4:
					if (value == null)
					{
						goto IL_00e1;
					}
					return;
				case 6:
					value = null;
					return;
				case 5:
					num2 = 0;
					goto IL_0133;
				case 2:
					{
						num2 = 0;
						goto IL_0133;
					}
					IL_0133:
					num3 = num2;
					num = 8;
					break;
					IL_00e1:
					num = 3;
					break;
				}
			}
		}
	}
}
