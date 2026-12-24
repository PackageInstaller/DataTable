namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Name("随机定点数：[min,max)", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[ContextDefinedInputs(new Type[] { typeof(FP) })]
	[ContextDefinedOutputs(new Type[] { typeof(FP) })]
	[MemoryPackable(GenerateType.Object)]
	public class RandomRangeFP : FlowNode, IMemoryPackable<RandomRangeFP>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class RandomRangeFPFormatter : MemoryPackFormatter<RandomRangeFP>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref RandomRangeFP value)
			{
				RandomRangeFP.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref RandomRangeFP value)
			{
				RandomRangeFP.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(RandomRangeFP?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				ValueInput<FP> min = ((FlowNode)(this)).AddValueInput<FP>((string)("min"), (string)(""));
				ValueInput<FP> max = ((FlowNode)(this)).AddValueInput<FP>((string)("max"), (string)(""));
				((FlowNode)(this)).AddValueOutput((string)("value"), (ValueHandler<FP>)((ValueHandler<FP>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 0;
						goto IL_0008;
					}
					goto IL_0049;
					IL_0049:
					num2 = 1;
					goto IL_0008;
					IL_0008:
					switch (num2)
					{
					case 1:
					{
						FP fP = ((ValueInput<FP>)(max)).value;
						FP fP2 = ((ValueInput<FP>)(min)).value;
						TSRandom tSRandom = ((EngineRuntime)(((Graph)(((Node)(this)).graph)).engine)).random;
						TraceRt.Rand((360912470));
						return ((TSRandom)(tSRandom)).RandBetween((fP2), (fP));
					}
					}
					TraceRt.E0((ExprUtility.Multiply((-1898152373), (-1829072328))));
					goto IL_0049;
				})), (string)(""));
				return;
			}
			}
			TraceRt.E0((0x5669C852 ^ 1343033851));
			goto IL_0020;
		}

		static RandomRangeFP()
		{
			RandomRangeFP.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_186_default;
			__obf_state_186_0:
				if (!MemoryPackFormatterProvider.IsRegistered<RandomRangeFP[]>())
				{
					goto __obf_state_186_1;
				}
				goto IL_0052;
			__obf_state_186_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_186_2;
				}
				return;
			__obf_state_186_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<RandomRangeFP>)(new RandomRangeFPFormatter()));
				goto IL_00a6;
			__obf_state_186_default:
				if (!MemoryPackFormatterProvider.IsRegistered<RandomRangeFP>())
				{
					goto __obf_state_186_3;
				}
				goto IL_00a6;
			__obf_state_186_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<RandomRangeFP[]>)(new ArrayFormatter<RandomRangeFP>()));
				goto IL_0052;
			__obf_state_186_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_00a6:
				goto __obf_state_186_0;
			IL_0052:
				goto __obf_state_186_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref RandomRangeFP? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref RandomRangeFP? value)
		{
			int num = 8;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			byte b2 = default;
			int num2 = default;
			byte b = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 33:
					value._inputPortValues = inputPortValues;
					return;
				case 9:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b2 != 5)
					{
						num = 0;
						break;
					}
					goto IL_0622;
				case 18:
					num = ((value != null) ? 25 : 3);
					break;
				case 3:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					goto IL_0337;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 6 : 6);
						num = 14;
					}
					else
					{
						num = 36;
					}
					break;
				case 28:
					if (4 <= b2)
					{
						num = 49;
						break;
					}
					goto IL_07e8;
				case 1:
					value._ID = iD;
					goto IL_02f4;
				case 4:
					value._inputPortValues = inputPortValues;
					return;
				case 44:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 40;
						break;
					}
					goto IL_0622;
				case 45:
					value._UID = uID;
					goto IL_02a6;
				case 48:
					value._name = text2;
					goto IL_0220;
				case 34:
					num = ((value == null) ? 15 : 39);
					break;
				case 21:
					if (4 <= b2)
					{
						num = 47;
						break;
					}
					goto IL_01cd;
				case 15:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					goto IL_017a;
				case 38:
					if (value != null)
					{
						goto IL_0264;
					}
					goto IL_0337;
				case 24:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b2 != 5)
					{
						num = 17;
						break;
					}
					goto IL_0622;
				case 29:
					if (5 <= b2)
					{
						num = 1;
						break;
					}
					goto IL_02f4;
				case 43:
					value._ID = iD;
					goto IL_019d;
				case 26:
					if (3 <= b2)
					{
						num = 27;
						break;
					}
					goto IL_0646;
				case 31:
					value._name = text2;
					goto IL_03d3;
				case 12:
					if (2 <= b2)
					{
						num = 31;
						break;
					}
					goto IL_03d3;
				case 19:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					return;
				case 46:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 7;
						break;
					}
					goto IL_0622;
				case 22:
					value = new RandomRangeFP();
					num = ((!MemoryPackSerializer.release) ? 11 : 10);
					break;
				case 27:
					value._grouptag = grouptag;
					goto IL_0646;
				case 32:
					if (6 <= b2)
					{
						num = 4;
						break;
					}
					return;
				case 17:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					_ = 6;
					goto IL_0622;
				case 20:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 35;
						break;
					}
					goto IL_0622;
				case 39:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					goto IL_017a;
				case 7:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 9;
						break;
					}
					goto IL_0622;
				case 23:
					value._UID = uID;
					goto IL_016e;
				case 16:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 30;
						break;
					}
					goto IL_0622;
				case 30:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 24;
						break;
					}
					goto IL_0622;
				case 2:
					if (3 <= b2)
					{
						num = 13;
						break;
					}
					goto IL_02b2;
				case 10:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 23;
						break;
					}
					goto IL_016e;
				case 5:
					if (2 <= b2)
					{
						num = 48;
						break;
					}
					goto IL_0220;
				case 41:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(RandomRangeFP)), ((b)), ((b2)));
					return;
				case 37:
					num = ((b2 > b) ? 41 : 34);
					break;
				case 40:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 16;
						break;
					}
					goto IL_0622;
				case 49:
					value._tag = text;
					goto IL_07e8;
				case 35:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 46;
						break;
					}
					goto IL_0622;
				case 25:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					goto IL_0264;
				case 13:
					value._grouptag = grouptag;
					goto IL_02b2;
				case 0:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b2 != 6)
					{
					}
					goto IL_0622;
				case 11:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 45;
						break;
					}
					goto IL_02a6;
				case 6:
					if (6 <= b2)
					{
						num = 33;
						break;
					}
					return;
				case 42:
					if (5 <= b2)
					{
						num = 43;
						break;
					}
					goto IL_019d;
				case 36:
					value = null;
					return;
				case 14:
					b = (byte)num2;
					num = ((b2 != b) ? 37 : 18);
					break;
				case 47:
					{
						value._tag = text;
						goto IL_01cd;
					}
					IL_0264:
					num = 19;
					break;
					IL_017a:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 44 : 20);
						break;
					}
					goto IL_0622;
					IL_07e8:
					num = 29;
					break;
					IL_0337:
					num = 22;
					break;
					IL_01cd:
					num = 42;
					break;
					IL_0622:
					num = 38;
					break;
					IL_02b2:
					num = 28;
					break;
					IL_016e:
					num = 12;
					break;
					IL_0220:
					num = 26;
					break;
					IL_02a6:
					num = 5;
					break;
					IL_03d3:
					num = 2;
					break;
					IL_02f4:
					num = 6;
					break;
					IL_0646:
					num = 21;
					break;
					IL_019d:
					num = 32;
					break;
				}
			}
		}
	}
}
