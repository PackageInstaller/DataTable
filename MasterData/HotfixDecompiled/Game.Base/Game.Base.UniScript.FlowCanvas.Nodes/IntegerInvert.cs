namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/Integers")]
	[Name("Invert", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Integer Invert the input ( value = value * -1 )", "")]
	[MemoryPackable(GenerateType.Object)]
	public class IntegerInvert : PureFunctionNode<int, int>, IMemoryPackable<IntegerInvert>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class IntegerInvertFormatter : MemoryPackFormatter<IntegerInvert>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IntegerInvert value)
			{
				IntegerInvert.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref IntegerInvert value)
			{
				IntegerInvert.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(IntegerInvert?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override int Invoke(int value)
		{
			return value * -1;
		}

		static IntegerInvert()
		{
			IntegerInvert.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_147_default;
			__obf_state_147_1:
				if (!MemoryPackFormatterProvider.IsRegistered<IntegerInvert[]>())
				{
					goto __obf_state_147_3;
				}
				return;
			__obf_state_147_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IntegerInvert>)(new IntegerInvertFormatter()));
				goto IL_0034;
			__obf_state_147_default:
				if (!MemoryPackFormatterProvider.IsRegistered<IntegerInvert>())
				{
					goto __obf_state_147_2;
				}
				goto IL_0034;
			__obf_state_147_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<IntegerInvert[]>)(new ArrayFormatter<IntegerInvert>()));
					return;
				}
			IL_0034:
				goto __obf_state_147_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IntegerInvert? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref IntegerInvert? value)
		{
			int num = 10;
			byte b = default;
			int num3 = default;
			byte b2 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 4:
					num2 = 0;
					goto IL_0139;
				case 6:
					b = (byte)num3;
					num = ((b2 == b) ? 7 : 5);
					break;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = ((!MemoryPackSerializer.release) ? 4 : 8);
					}
					else
					{
						num = 1;
					}
					break;
				case 7:
					if (value == null)
					{
						goto IL_0042;
					}
					return;
				case 1:
					value = null;
					return;
				case 5:
					num = ((b2 > b) ? 9 : 2);
					break;
				case 0:
					value = new IntegerInvert();
					_ = MemoryPackSerializer.release;
					return;
				case 3:
					if (value == null)
					{
						goto IL_0042;
					}
					return;
				case 2:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 3;
					break;
				case 9:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(IntegerInvert)), ((b)), ((b2)));
					return;
				case 8:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0139;
					}
					IL_0139:
					num3 = num2;
					num = 6;
					break;
					IL_0042:
					num = 0;
					break;
				}
			}
		}
	}
}
