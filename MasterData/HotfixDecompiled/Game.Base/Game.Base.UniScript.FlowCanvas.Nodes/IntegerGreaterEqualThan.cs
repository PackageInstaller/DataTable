namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/Integers")]
	[Name("≥", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Integer Greater Or Equal Than", "")]
	[MemoryPackable(GenerateType.Object)]
	public class IntegerGreaterEqualThan : PureFunctionNode<bool, int, int>, IMemoryPackable<IntegerGreaterEqualThan>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class IntegerGreaterEqualThanFormatter : MemoryPackFormatter<IntegerGreaterEqualThan>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IntegerGreaterEqualThan value)
			{
				IntegerGreaterEqualThan.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref IntegerGreaterEqualThan value)
			{
				IntegerGreaterEqualThan.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(IntegerGreaterEqualThan?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override bool Invoke(int a, int b)
		{
			return ((a < b) ? 1 : 0) == 0;
		}

		static IntegerGreaterEqualThan()
		{
			IntegerGreaterEqualThan.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_142_default;
			__obf_state_142_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IntegerGreaterEqualThan[]>)(new ArrayFormatter<IntegerGreaterEqualThan>()));
				return;
			__obf_state_142_default:
				if (!MemoryPackFormatterProvider.IsRegistered<IntegerGreaterEqualThan>())
				{
					goto __obf_state_142_0;
				}
				goto IL_0047;
			__obf_state_142_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IntegerGreaterEqualThan>)(new IntegerGreaterEqualThanFormatter()));
				goto IL_0047;
			__obf_state_142_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<IntegerGreaterEqualThan[]>())
					{
						goto __obf_state_142_2;
					}
					return;
				}
			IL_0047:
				goto __obf_state_142_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IntegerGreaterEqualThan? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref IntegerGreaterEqualThan? value)
		{
			int num = 5;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 4:
					if (value == null)
					{
						goto IL_0064;
					}
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 0 : 8);
					}
					else
					{
						num = 9;
					}
					break;
				case 1:
					b2 = (byte)num3;
					num = ((b != b2) ? 3 : 10);
					break;
				case 7:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(IntegerGreaterEqualThan)), ((b2)), ((b)));
					return;
				case 10:
					if (value == null)
					{
						goto IL_0064;
					}
					return;
				case 3:
					num = ((b <= b2) ? 2 : 7);
					break;
				case 9:
					value = null;
					return;
				case 6:
					value = new IntegerGreaterEqualThan();
					_ = MemoryPackSerializer.release;
					return;
				case 8:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_014e;
				case 2:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 4;
					break;
				case 0:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_014e;
					}
					IL_014e:
					num3 = num2;
					num = 1;
					break;
					IL_0064:
					num = 6;
					break;
				}
			}
		}
	}
}
