namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/Integers")]
	[Name("÷", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Integer Divide", "")]
	[MemoryPackable(GenerateType.Object)]
	public class IntegerDivide : PureFunctionNode<int, int, int>, IMemoryPackable<IntegerDivide>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class IntegerDivideFormatter : MemoryPackFormatter<IntegerDivide>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IntegerDivide value)
			{
				IntegerDivide.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref IntegerDivide value)
			{
				IntegerDivide.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(IntegerDivide?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override int Invoke(int a, int b)
		{
			return ((b != 0) ? 1 : 0) switch
			{
				0 => ExprUtility.Multiply((-1691519837), (0)), 
				_ => a / b, 
			};
		}

		static IntegerDivide()
		{
			IntegerDivide.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_140_default;
			__obf_state_140_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IntegerDivide>)(new IntegerDivideFormatter()));
				goto IL_001e;
			__obf_state_140_default:
				if (!MemoryPackFormatterProvider.IsRegistered<IntegerDivide>())
				{
					goto __obf_state_140_2;
				}
				goto IL_001e;
			__obf_state_140_0:
				if (!MemoryPackFormatterProvider.IsRegistered<IntegerDivide[]>())
				{
					goto __obf_state_140_1;
				}
				return;
			__obf_state_140_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<IntegerDivide[]>)(new ArrayFormatter<IntegerDivide>()));
					return;
				}
			IL_001e:
				goto __obf_state_140_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IntegerDivide? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref IntegerDivide? value)
		{
			int num = 1;
			byte b2 = default;
			byte b = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 4:
					if (value == null)
					{
						goto IL_0082;
					}
					return;
				case 9:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0151;
				case 8:
					if (value == null)
					{
						goto IL_0082;
					}
					return;
				case 3:
					value = new IntegerDivide();
					_ = MemoryPackSerializer.release;
					return;
				case 10:
					value = null;
					return;
				case 2:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(IntegerDivide)), ((b2)), ((b)));
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 6 : 9);
					}
					else
					{
						num = 10;
					}
					break;
				case 5:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 4;
					break;
				case 0:
					b2 = (byte)num3;
					num = ((b != b2) ? 7 : 8);
					break;
				case 7:
					num = ((b <= b2) ? 5 : 2);
					break;
				case 6:
					{
						num2 = 0;
						goto IL_0151;
					}
					IL_0082:
					num = 3;
					break;
					IL_0151:
					num3 = num2;
					num = 0;
					break;
				}
			}
		}
	}
}
