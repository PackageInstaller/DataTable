namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/Integers")]
	[Name("×", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Integer Multiply", "")]
	[MemoryPackable(GenerateType.Object)]
	public class IntegerMultiply : PureFunctionNode<int, int, int>, IMemoryPackable<IntegerMultiply>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class IntegerMultiplyFormatter : MemoryPackFormatter<IntegerMultiply>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IntegerMultiply value)
			{
				IntegerMultiply.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref IntegerMultiply value)
			{
				IntegerMultiply.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(IntegerMultiply?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override int Invoke(int a, int b)
		{
			return ExprUtility.Multiply((a), (b));
		}

		static IntegerMultiply()
		{
			IntegerMultiply.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_139_default;
			__obf_state_139_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IntegerMultiply[]>)(new ArrayFormatter<IntegerMultiply>()));
				return;
			__obf_state_139_1:
				if (!MemoryPackFormatterProvider.IsRegistered<IntegerMultiply[]>())
				{
					goto __obf_state_139_3;
				}
				return;
			__obf_state_139_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IntegerMultiply>)(new IntegerMultiplyFormatter()));
				goto IL_0064;
			__obf_state_139_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<IntegerMultiply>())
					{
						goto __obf_state_139_2;
					}
					goto IL_0064;
				}
			IL_0064:
				goto __obf_state_139_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IntegerMultiply? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref IntegerMultiply? value)
		{
			int num = 8;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 4:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 10;
					break;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 9 : 6);
					}
					else
					{
						num = 3;
					}
					break;
				case 9:
					num2 = 0;
					goto IL_0154;
				case 6:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0154;
				case 3:
					value = null;
					return;
				case 0:
					value = new IntegerMultiply();
					_ = MemoryPackSerializer.release;
					return;
				case 2:
					if (value == null)
					{
						goto IL_007c;
					}
					return;
				case 1:
					b2 = (byte)num3;
					num = ((b == b2) ? 2 : 7);
					break;
				case 10:
					if (value == null)
					{
						goto IL_007c;
					}
					return;
				case 5:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(IntegerMultiply)), ((b2)), ((b)));
					return;
				case 7:
					{
						num = ((b > b2) ? 5 : 4);
						break;
					}
					IL_0154:
					num3 = num2;
					num = 1;
					break;
					IL_007c:
					num = 0;
					break;
				}
			}
		}
	}
}
