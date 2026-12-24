namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/Integers")]
	[Name(">", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Integer Greater Than", "")]
	[MemoryPackable(GenerateType.Object)]
	public class IntegerGreaterThan : PureFunctionNode<bool, int, int>, IMemoryPackable<IntegerGreaterThan>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class IntegerGreaterThanFormatter : MemoryPackFormatter<IntegerGreaterThan>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IntegerGreaterThan value)
			{
				IntegerGreaterThan.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref IntegerGreaterThan value)
			{
				IntegerGreaterThan.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(IntegerGreaterThan?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override bool Invoke(int a, int b)
		{
			return a > b;
		}

		static IntegerGreaterThan()
		{
			IntegerGreaterThan.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_141_default;
			__obf_state_141_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IntegerGreaterThan[]>)(new ArrayFormatter<IntegerGreaterThan>()));
				return;
			__obf_state_141_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IntegerGreaterThan>)(new IntegerGreaterThanFormatter()));
				goto IL_0040;
			__obf_state_141_default:
				if (!MemoryPackFormatterProvider.IsRegistered<IntegerGreaterThan>())
				{
					goto __obf_state_141_0;
				}
				goto IL_0040;
			__obf_state_141_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<IntegerGreaterThan[]>())
					{
						goto __obf_state_141_1;
					}
					return;
				}
			IL_0040:
				goto __obf_state_141_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref IntegerGreaterThan? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref IntegerGreaterThan? value)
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
				case 0:
					if (value == null)
					{
						goto IL_00e2;
					}
					return;
				case 8:
					value = new IntegerGreaterThan();
					_ = MemoryPackSerializer.release;
					return;
				case 1:
					value = null;
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = ((!MemoryPackSerializer.release) ? 2 : 9);
					}
					else
					{
						num = 1;
					}
					break;
				case 2:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_014e;
				case 9:
					num3 = 0;
					goto IL_014e;
				case 6:
					num = ((b2 <= b) ? 7 : 10);
					break;
				case 3:
					b = (byte)num2;
					num = ((b2 == b) ? 4 : 6);
					break;
				case 4:
					if (value == null)
					{
						goto IL_00e2;
					}
					return;
				case 7:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 0;
					break;
				case 10:
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(IntegerGreaterThan)), ((b)), ((b2)));
						return;
					}
					IL_014e:
					num2 = num3;
					num = 3;
					break;
					IL_00e2:
					num = 8;
					break;
				}
			}
		}
	}
}
