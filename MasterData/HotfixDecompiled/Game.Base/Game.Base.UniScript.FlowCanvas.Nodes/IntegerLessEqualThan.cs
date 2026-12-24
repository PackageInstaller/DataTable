namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/Integers")]
	[Name("≤", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Integer Less Or Equal Than", "")]
	[MemoryPackable(GenerateType.Object)]
	public class IntegerLessEqualThan : PureFunctionNode<bool, int, int>, IMemoryPackable<IntegerLessEqualThan>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class IntegerLessEqualThanFormatter : MemoryPackFormatter<IntegerLessEqualThan>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IntegerLessEqualThan value)
			{
				IntegerLessEqualThan.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref IntegerLessEqualThan value)
			{
				IntegerLessEqualThan.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(IntegerLessEqualThan?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override bool Invoke(int a, int b)
		{
			return ((a > b) ? 1 : 0) == 0;
		}

		static IntegerLessEqualThan()
		{
			IntegerLessEqualThan.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_144_default;
			__obf_state_144_1:
				if (!MemoryPackFormatterProvider.IsRegistered<IntegerLessEqualThan[]>())
				{
					goto __obf_state_144_3;
				}
				return;
			__obf_state_144_default:
				if (!MemoryPackFormatterProvider.IsRegistered<IntegerLessEqualThan>())
				{
					goto __obf_state_144_2;
				}
				goto IL_004b;
			__obf_state_144_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IntegerLessEqualThan[]>)(new ArrayFormatter<IntegerLessEqualThan>()));
				return;
			__obf_state_144_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<IntegerLessEqualThan>)(new IntegerLessEqualThanFormatter()));
					goto IL_004b;
				}
			IL_004b:
				goto __obf_state_144_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IntegerLessEqualThan? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref IntegerLessEqualThan? value)
		{
			int num = 0;
			byte b2 = default;
			byte b = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 2:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 7;
					break;
				case 1:
					num = ((b2 <= b) ? 2 : 4);
					break;
				case 6:
					value = new IntegerLessEqualThan();
					_ = MemoryPackSerializer.release;
					return;
				case 4:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(IntegerLessEqualThan)), ((b)), ((b2)));
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = ((!MemoryPackSerializer.release) ? 5 : 10);
					}
					else
					{
						num = 8;
					}
					break;
				case 3:
					b = (byte)num3;
					num = ((b2 == b) ? 9 : 1);
					break;
				case 9:
					if (value == null)
					{
						goto IL_0104;
					}
					return;
				case 5:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0145;
				case 10:
					num2 = 0;
					goto IL_0145;
				case 7:
					if (value == null)
					{
						goto IL_0104;
					}
					return;
				case 8:
					{
						value = null;
						return;
					}
					IL_0145:
					num3 = num2;
					num = 3;
					break;
					IL_0104:
					num = 6;
					break;
				}
			}
		}
	}
}
