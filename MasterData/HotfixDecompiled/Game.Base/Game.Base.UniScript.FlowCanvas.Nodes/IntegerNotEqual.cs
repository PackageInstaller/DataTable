namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/Integers")]
	[Name("≠", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Integer Not Equal To", "")]
	[MemoryPackable(GenerateType.Object)]
	public class IntegerNotEqual : PureFunctionNode<bool, int, int>, IMemoryPackable<IntegerNotEqual>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class IntegerNotEqualFormatter : MemoryPackFormatter<IntegerNotEqual>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IntegerNotEqual value)
			{
				IntegerNotEqual.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref IntegerNotEqual value)
			{
				IntegerNotEqual.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(IntegerNotEqual?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override bool Invoke(int a, int b)
		{
			return ((a == b) ? 1 : 0) == 0;
		}

		static IntegerNotEqual()
		{
			IntegerNotEqual.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_146_default;
			__obf_state_146_default:
				if (!MemoryPackFormatterProvider.IsRegistered<IntegerNotEqual>())
				{
					goto __obf_state_146_0;
				}
				goto IL_0026;
			__obf_state_146_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IntegerNotEqual>)(new IntegerNotEqualFormatter()));
				goto IL_0026;
			__obf_state_146_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IntegerNotEqual[]>)(new ArrayFormatter<IntegerNotEqual>()));
				return;
			__obf_state_146_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<IntegerNotEqual[]>())
					{
						goto __obf_state_146_2;
					}
					return;
				}
			IL_0026:
				goto __obf_state_146_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IntegerNotEqual? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref IntegerNotEqual? value)
		{
			int num = 5;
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
						num = (MemoryPackSerializer.release ? 6 : 4);
					}
					else
					{
						num = 2;
					}
					break;
				case 8:
					if (value == null)
					{
						goto IL_0056;
					}
					return;
				case 2:
					value = null;
					return;
				case 4:
					num3 = 0;
					goto IL_0139;
				case 9:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(IntegerNotEqual)), ((b)), ((b2)));
					return;
				case 7:
					if (value == null)
					{
						goto IL_0056;
					}
					return;
				case 6:
					num3 = 0;
					goto IL_0139;
				case 1:
					num = ((b2 > b) ? 9 : 0);
					break;
				case 0:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 8;
					break;
				case 3:
					b = (byte)num2;
					num = ((b2 != b) ? 1 : 7);
					break;
				case 10:
					{
						value = new IntegerNotEqual();
						_ = MemoryPackSerializer.release;
						return;
					}
					IL_0139:
					num2 = num3;
					num = 3;
					break;
					IL_0056:
					num = 10;
					break;
				}
			}
		}
	}
}
