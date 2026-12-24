namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/Boolean")]
	[Game.Base.UniScript.CanvasCore.Design.Description("True if A and B are both true", "")]
	[MemoryPackable(GenerateType.Object)]
	public class AND : PureFunctionNode<bool>, IMemoryPackable<AND>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ANDFormatter : MemoryPackFormatter<AND>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AND value)
			{
				AND.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AND value)
			{
				AND.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(AND?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		private ValueInput<bool> a;

		private ValueInput<bool> b;

		public override bool Invoke()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_002b;
			IL_002b:
			num = 3;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((ValueInput<bool>)(b)).GetValue();
				case 3:
					num = ((!((ValueInput<bool>)(a)).GetValue()) ? 1 : 2);
					continue;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-229416802), (525961591))));
			goto IL_002b;
		}

		protected override void OnRegisterExtraPorts(FlowNode node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0082;
			IL_0082:
			num = 3;
			goto IL_000b;
			IL_000b:
			AND aND = default;
			ValueInput<bool> valueInput = default;
			ValueInput<bool> valueInput2 = default;
			AND aND2 = default;
			while (true)
			{
				AND aND3;
				ValueInput<bool> valueInput3;
				AND aND4;
				ValueInput<bool> valueInput4;
				switch (num)
				{
				case 1:
					aND3 = aND;
					valueInput3 = valueInput;
					TraceRt.WO((valueInput3), (277916053));
					goto IL_00f5;
				case 3:
					aND4 = this;
					valueInput4 = ((FlowNode)(node)).AddValueInput<bool>((string)("a"), (string)(""));
					if (TraceRt.On)
					{
						valueInput2 = valueInput4;
						aND2 = aND4;
						num = 0;
						continue;
					}
					goto IL_00da;
				case 0:
					aND4 = aND2;
					valueInput4 = valueInput2;
					TraceRt.WO((valueInput4), (183567717));
					goto IL_00da;
				case 5:
					aND2.a = valueInput2;
					aND3 = this;
					valueInput3 = ((FlowNode)(node)).AddValueInput<bool>((string)("b"), (string)(""));
					if (TraceRt.On)
					{
						valueInput = valueInput3;
						aND = aND3;
						num = 1;
						continue;
					}
					goto IL_00f5;
				case 2:
					{
						aND.b = valueInput;
						return;
					}
					IL_00f5:
					valueInput = valueInput3;
					aND = aND3;
					num = 2;
					continue;
					IL_00da:
					valueInput2 = valueInput4;
					aND2 = aND4;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((149840251));
			goto IL_0082;
		}

		static AND()
		{
			AND.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_153_default;
			__obf_state_153_3:
				if (!MemoryPackFormatterProvider.IsRegistered<AND[]>())
				{
					goto __obf_state_153_2;
				}
				return;
			__obf_state_153_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AND>)(new ANDFormatter()));
				goto IL_0034;
			__obf_state_153_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AND[]>)(new ArrayFormatter<AND>()));
				return;
			__obf_state_153_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AND>())
					{
						goto __obf_state_153_0;
					}
					goto IL_0034;
				}
			IL_0034:
				goto __obf_state_153_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AND? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AND? value)
		{
			int num = 7;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 3 : 10);
					}
					else
					{
						num = 8;
					}
					break;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(AND)), ((b2)), ((b)));
					return;
				case 3:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0145;
				case 4:
					value = new AND();
					_ = MemoryPackSerializer.release;
					return;
				case 5:
					if (value == null)
					{
						goto IL_004e;
					}
					return;
				case 9:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 5;
					break;
				case 2:
					b2 = (byte)num3;
					num = ((b != b2) ? 0 : 6);
					break;
				case 10:
					num2 = 0;
					goto IL_0145;
				case 6:
					if (value == null)
					{
						goto IL_004e;
					}
					return;
				case 8:
					value = null;
					return;
				case 0:
					{
						num = ((b <= b2) ? 9 : 1);
						break;
					}
					IL_004e:
					num = 4;
					break;
					IL_0145:
					num3 = num2;
					num = 2;
					break;
				}
			}
		}
	}
}
