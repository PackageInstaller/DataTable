namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/Boolean")]
	[Game.Base.UniScript.CanvasCore.Design.Description("True if A or B is true", "")]
	[MemoryPackable(GenerateType.Object)]
	public class OR : PureFunctionNode<bool>, IMemoryPackable<OR>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ORFormatter : MemoryPackFormatter<OR>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref OR value)
			{
				OR.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref OR value)
			{
				OR.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(OR?*)((UIntPtr)Unsafe.AsPointer(ref value)));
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
				goto IL_0008;
			}
			goto IL_004a;
			IL_004a:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((ValueInput<bool>)(b)).GetValue();
				case 1:
					num = (((ValueInput<bool>)(a)).GetValue() ? 3 : 2);
					continue;
				case 3:
					return (byte)(1) != 0;
				}
				break;
			}
			TraceRt.E0((398764299));
			goto IL_004a;
		}

		protected override void OnRegisterExtraPorts(FlowNode node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0048;
			IL_0048:
			num = 2;
			goto IL_000b;
			IL_000b:
			OR oR3 = default;
			ValueInput<bool> valueInput3 = default;
			OR oR = default;
			ValueInput<bool> valueInput = default;
			while (true)
			{
				OR oR2;
				ValueInput<bool> valueInput2;
				OR oR4;
				ValueInput<bool> valueInput4;
				switch (num)
				{
				case 0:
					oR2 = oR3;
					valueInput2 = valueInput3;
					TraceRt.WO((valueInput2), (0x226D8DBE ^ 695285131));
					goto IL_00ef;
				case 1:
					oR4 = oR;
					valueInput4 = valueInput;
					TraceRt.WO((valueInput4), (ExprUtility.Xor((-1436255958), (-1163695413))));
					goto IL_010a;
				case 3:
					oR3.a = valueInput3;
					oR4 = this;
					valueInput4 = ((FlowNode)(node)).AddValueInput<bool>((string)("b"), (string)(""));
					if (TraceRt.On)
					{
						valueInput = valueInput4;
						oR = oR4;
						num = 1;
						continue;
					}
					goto IL_010a;
				case 2:
					oR2 = this;
					valueInput2 = ((FlowNode)(node)).AddValueInput<bool>((string)("a"), (string)(""));
					if (TraceRt.On)
					{
						valueInput3 = valueInput2;
						oR3 = oR2;
						num = 0;
						continue;
					}
					goto IL_00ef;
				case 5:
					{
						oR.b = valueInput;
						return;
					}
					IL_00ef:
					valueInput3 = valueInput2;
					oR3 = oR2;
					num = 3;
					continue;
					IL_010a:
					valueInput = valueInput4;
					oR = oR4;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((208677241));
			goto IL_0048;
		}

		static OR()
		{
			OR.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_154_default;
			__obf_state_154_default:
				if (!MemoryPackFormatterProvider.IsRegistered<OR>())
				{
					goto __obf_state_154_2;
				}
				goto IL_002c;
			__obf_state_154_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<OR[]>)(new ArrayFormatter<OR>()));
				return;
			__obf_state_154_0:
				if (!MemoryPackFormatterProvider.IsRegistered<OR[]>())
				{
					goto __obf_state_154_1;
				}
				return;
			__obf_state_154_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<OR>)(new ORFormatter()));
					goto IL_002c;
				}
			IL_002c:
				goto __obf_state_154_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref OR? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref OR? value)
		{
			int num = 7;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 3:
					num3 = 0;
					goto IL_013f;
				case 0:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_013f;
				case 10:
					value = new OR();
					_ = MemoryPackSerializer.release;
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 0 : 3);
					}
					else
					{
						num = 8;
					}
					break;
				case 9:
					b2 = (byte)num2;
					num = ((b != b2) ? 6 : 2);
					break;
				case 5:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 4;
					break;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(OR)), ((b2)), ((b)));
					return;
				case 4:
					if (value == null)
					{
						goto IL_0073;
					}
					return;
				case 2:
					if (value == null)
					{
						goto IL_0073;
					}
					return;
				case 8:
					value = null;
					return;
				case 6:
					{
						num = ((b > b2) ? 1 : 5);
						break;
					}
					IL_013f:
					num2 = num3;
					num = 9;
					break;
					IL_0073:
					num = 10;
					break;
				}
			}
		}
	}
}
