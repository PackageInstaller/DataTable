namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/Integers")]
	[Name("-", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Integer Subtract", "")]
	[MemoryPackable(GenerateType.Object)]
	public class IntegerSubtract : PureFunctionNode<int, int, int>, IMemoryPackable<IntegerSubtract>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class IntegerSubtractFormatter : MemoryPackFormatter<IntegerSubtract>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IntegerSubtract value)
			{
				IntegerSubtract.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref IntegerSubtract value)
			{
				IntegerSubtract.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(IntegerSubtract?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override int Invoke(int a, int b)
		{
			return a - b;
		}

		static IntegerSubtract()
		{
			IntegerSubtract.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_138_default;
			__obf_state_138_0:
				if (!MemoryPackFormatterProvider.IsRegistered<IntegerSubtract[]>())
				{
					goto __obf_state_138_3;
				}
				return;
			__obf_state_138_default:
				if (!MemoryPackFormatterProvider.IsRegistered<IntegerSubtract>())
				{
					goto __obf_state_138_1;
				}
				goto IL_0064;
			__obf_state_138_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IntegerSubtract>)(new IntegerSubtractFormatter()));
				goto IL_0064;
			__obf_state_138_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<IntegerSubtract[]>)(new ArrayFormatter<IntegerSubtract>()));
					return;
				}
			IL_0064:
				goto __obf_state_138_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IntegerSubtract? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref IntegerSubtract? value)
		{
			int num = 6;
			byte b2 = default;
			byte b = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 7:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 9;
					break;
				case 10:
					b = (byte)num2;
					num = ((b2 != b) ? 4 : 3);
					break;
				case 4:
					num = ((b2 <= b) ? 7 : 8);
					break;
				case 0:
					num3 = 0;
					goto IL_0142;
				case 1:
					value = null;
					return;
				case 2:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0142;
				case 5:
					value = new IntegerSubtract();
					_ = MemoryPackSerializer.release;
					return;
				case 3:
					if (value == null)
					{
						goto IL_005f;
					}
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = (MemoryPackSerializer.release ? 2 : 0);
					}
					else
					{
						num = 1;
					}
					break;
				case 9:
					if (value == null)
					{
						goto IL_005f;
					}
					return;
				case 8:
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(IntegerSubtract)), ((b)), ((b2)));
						return;
					}
					IL_0142:
					num2 = num3;
					num = 10;
					break;
					IL_005f:
					num = 5;
					break;
				}
			}
		}
	}
}
