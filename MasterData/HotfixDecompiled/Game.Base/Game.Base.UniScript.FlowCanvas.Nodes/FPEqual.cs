namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/FPs")]
	[Name("=", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("FP Equal To", "")]
	[MemoryPackable(GenerateType.Object)]
	public class FPEqual : PureFunctionNode<bool, FP, FP>, IMemoryPackable<FPEqual>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class FPEqualFormatter : MemoryPackFormatter<FPEqual>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPEqual value)
			{
				FPEqual.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FPEqual value)
			{
				FPEqual.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(FPEqual?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override bool Invoke(FP a, FP b)
		{
			return (a) == (b);
		}

		static FPEqual()
		{
			FPEqual.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_134_default;
			__obf_state_134_2:
				if (!MemoryPackFormatterProvider.IsRegistered<FPEqual[]>())
				{
					goto __obf_state_134_3;
				}
				return;
			__obf_state_134_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPEqual>)(new FPEqualFormatter()));
				goto IL_0026;
			__obf_state_134_default:
				if (!MemoryPackFormatterProvider.IsRegistered<FPEqual>())
				{
					goto __obf_state_134_1;
				}
				goto IL_0026;
			__obf_state_134_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<FPEqual[]>)(new ArrayFormatter<FPEqual>()));
					return;
				}
			IL_0026:
				goto __obf_state_134_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FPEqual? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FPEqual? value)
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
				case 8:
					num3 = 0;
					goto IL_013c;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = ((!MemoryPackSerializer.release) ? 10 : 8);
					}
					else
					{
						num = 6;
					}
					break;
				case 5:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 4;
					break;
				case 4:
					if (value == null)
					{
						goto IL_0092;
					}
					return;
				case 7:
					value = new FPEqual();
					_ = MemoryPackSerializer.release;
					return;
				case 0:
					if (value == null)
					{
						goto IL_0092;
					}
					return;
				case 6:
					value = null;
					return;
				case 10:
					num3 = 0;
					goto IL_013c;
				case 9:
					b = (byte)num2;
					num = ((b2 != b) ? 3 : 0);
					break;
				case 3:
					num = ((b2 > b) ? 1 : 5);
					break;
				case 1:
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(FPEqual)), ((b)), ((b2)));
						return;
					}
					IL_013c:
					num2 = num3;
					num = 9;
					break;
					IL_0092:
					num = 7;
					break;
				}
			}
		}
	}
}
