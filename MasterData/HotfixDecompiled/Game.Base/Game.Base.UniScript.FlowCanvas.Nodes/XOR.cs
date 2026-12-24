namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/Boolean")]
	[Game.Base.UniScript.CanvasCore.Design.Description("True if A or B is true, but not both", "")]
	[MemoryPackable(GenerateType.Object)]
	public class XOR : PureFunctionNode<bool>, IMemoryPackable<XOR>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class XORFormatter : MemoryPackFormatter<XOR>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref XOR value)
			{
				XOR.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref XOR value)
			{
				XOR.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(XOR?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		private ValueInput<bool> a;

		private ValueInput<bool> b;

		public override bool Invoke()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0050;
			IL_0050:
			num = 1;
			goto IL_0008;
			IL_0008:
			bool flag = default;
			bool flag2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					flag = ((ValueInput<bool>)(a)).GetValue();
					flag2 = ((ValueInput<bool>)(b)).GetValue();
					num = ((!(flag | flag2)) ? 3 : 0);
					continue;
				case 0:
					return ((flag == flag2) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 3:
					return (byte)(0) != 0;
				}
				break;
			}
			TraceRt.E0((265173638 ^ 0x1677A5B));
			goto IL_0050;
		}

		protected override void OnRegisterExtraPorts(FlowNode node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0067;
			IL_0067:
			num = 5;
			goto IL_0008;
			IL_0008:
			XOR xOR3 = default;
			ValueInput<bool> valueInput3 = default;
			ValueInput<bool> valueInput = default;
			XOR xOR = default;
			while (true)
			{
				XOR xOR2;
				ValueInput<bool> valueInput2;
				XOR xOR4;
				ValueInput<bool> valueInput4;
				switch (num)
				{
				case 1:
					xOR2 = xOR3;
					valueInput2 = valueInput3;
					TraceRt.WO((valueInput2), (267195939));
					goto IL_00e6;
				case 4:
					xOR3.a = valueInput3;
					xOR4 = this;
					valueInput4 = ((FlowNode)(node)).AddValueInput<bool>((string)("b"), (string)(""));
					if (TraceRt.On)
					{
						valueInput = valueInput4;
						xOR = xOR4;
						num = 3;
						continue;
					}
					goto IL_0101;
				case 3:
					xOR4 = xOR;
					valueInput4 = valueInput;
					TraceRt.WO((valueInput4), (ExprUtility.Xor((1566847062), (1161175131))));
					goto IL_0101;
				case 5:
					xOR2 = this;
					valueInput2 = ((FlowNode)(node)).AddValueInput<bool>((string)("a"), (string)(""));
					if (TraceRt.On)
					{
						valueInput3 = valueInput2;
						xOR3 = xOR2;
						num = 1;
						continue;
					}
					goto IL_00e6;
				case 0:
					{
						xOR.b = valueInput;
						return;
					}
					IL_00e6:
					valueInput3 = valueInput2;
					xOR3 = xOR2;
					num = 4;
					continue;
					IL_0101:
					valueInput = valueInput4;
					xOR = xOR4;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((11606471));
			goto IL_0067;
		}

		static XOR()
		{
			XOR.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_155_default;
			__obf_state_155_default:
				if (!MemoryPackFormatterProvider.IsRegistered<XOR>())
				{
					goto __obf_state_155_0;
				}
				goto IL_004a;
			__obf_state_155_1:
				if (!MemoryPackFormatterProvider.IsRegistered<XOR[]>())
				{
					goto __obf_state_155_2;
				}
				return;
			__obf_state_155_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<XOR>)(new XORFormatter()));
				goto IL_004a;
			__obf_state_155_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<XOR[]>)(new ArrayFormatter<XOR>()));
					return;
				}
			IL_004a:
				goto __obf_state_155_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref XOR? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref XOR? value)
		{
			int num = 5;
			byte b2 = default;
			byte b = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 9:
					num2 = 0;
					goto IL_012a;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = (MemoryPackSerializer.release ? 9 : 0);
					}
					else
					{
						num = 4;
					}
					break;
				case 6:
					b = (byte)num3;
					num = ((b2 == b) ? 3 : 1);
					break;
				case 7:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 2;
					break;
				case 1:
					num = ((b2 <= b) ? 7 : 10);
					break;
				case 3:
					if (value == null)
					{
						goto IL_00b3;
					}
					return;
				case 8:
					value = new XOR();
					_ = MemoryPackSerializer.release;
					return;
				case 0:
					num2 = 0;
					goto IL_012a;
				case 4:
					value = null;
					return;
				case 10:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(XOR)), ((b)), ((b2)));
					return;
				case 2:
					{
						if (value == null)
						{
							goto IL_00b3;
						}
						return;
					}
					IL_00b3:
					num = 8;
					break;
					IL_012a:
					num3 = num2;
					num = 6;
					break;
				}
			}
		}
	}
}
