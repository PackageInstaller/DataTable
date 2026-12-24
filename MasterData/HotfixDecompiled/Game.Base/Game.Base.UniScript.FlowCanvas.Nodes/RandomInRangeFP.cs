namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Name("随机概率", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[ContextDefinedInputs(new Type[] { typeof(FP) })]
	[MemoryPackable(GenerateType.Object)]
	public class RandomInRangeFP : FlowNode, IMemoryPackable<RandomInRangeFP>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class RandomInRangeFPFormatter : MemoryPackFormatter<RandomInRangeFP>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref RandomInRangeFP value)
			{
				RandomInRangeFP.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref RandomInRangeFP value)
			{
				RandomInRangeFP.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(RandomInRangeFP?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		private ValueInput<FP> rate;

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
			ValueInput<FP> valueInput = default;
			RandomInRangeFP randomInRangeFP = default;
			while (true)
			{
				RandomInRangeFP randomInRangeFP2;
				ValueInput<FP> valueInput2;
				switch (num)
				{
				case 0:
					randomInRangeFP2 = this;
					valueInput2 = ((ValueInput<FP>)(((FlowNode)(this)).AddValueInput<FP>((string)("value"), (string)("")))).SetDefaultAndSerializedValue(((FP)(1671585825)));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						randomInRangeFP = randomInRangeFP2;
						num = 3;
						continue;
					}
					goto IL_00ad;
				case 3:
					randomInRangeFP2 = randomInRangeFP;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (473554740));
					goto IL_00ad;
				case 2:
					{
						randomInRangeFP.rate = valueInput;
						((FlowNode)(this)).AddValueOutput((string)("Result"), (ValueHandler<bool>)((ValueHandler<bool>)(() =>
						{
							int num2;
							if (TraceRt.On)
							{
								num2 = 9;
								goto IL_0009;
							}
							goto IL_0083;
							IL_0083:
							num2 = 3;
							goto IL_0009;
							IL_0009:
							FP fP2 = default;
							FP? fP3 = default;
							FP fP = default;
							Func<object, FP, FP?> func = default;
							FP? fP4 = default;
							while (true)
							{
								FP? fP5;
								switch (num2)
								{
								case 1:
									if ((fP2) >= (FP.One))
									{
										num2 = 7;
										continue;
									}
									goto IL_003d;
								case 5:
									fP5 = null;
									goto IL_01fa;
								case 0:
									fP2 = fP3.Value;
									num2 = ((fP2) <= (FP.Zero) ? 4 : 1);
									continue;
								case 3:
								{
									TSRandom tSRandom = ((EngineRuntime)(((Graph)(((Node)(this)).graph)).engine)).random;
									FP fP6 = (FP)(ExprUtility.Multiply((-1691519837), (0)));
									FP fP7 = (FP)(1);
									TraceRt.Rand((333112777));
									fP = ((TSRandom)(tSRandom)).RandBetween((fP6), (fP7));
									fP2 = ((ValueInput<FP>)(rate)).value;
									Func<object, FP, FP?> testProbabilityOverride = ((Graph)(((Node)(this)).graph)).engine.TestProbabilityOverride;
									if (testProbabilityOverride == null)
									{
										func = testProbabilityOverride;
										num2 = 5;
									}
									else
									{
										func = testProbabilityOverride;
										num2 = 8;
									}
									continue;
								}
								case 8:
									fP5 = func(this, fP2);
									goto IL_01fa;
								case 6:
									fP3 = fP4;
									if (fP3.HasValue)
									{
										num2 = 0;
										continue;
									}
									goto IL_003d;
								case 4:
									return (byte)(0) != 0;
								case 7:
									return (byte)(1) != 0;
								case 2:
									{
										return (fP) < (fP2);
									}
									IL_003d:
									num2 = 2;
									continue;
									IL_01fa:
									fP4 = fP5;
									num2 = 6;
									continue;
								}
								break;
							}
							TraceRt.E0((ExprUtility.Add((-1721699543), (1984594925))));
							goto IL_0083;
						})), (string)(""));
						return;
					}
					IL_00ad:
					valueInput = valueInput2;
					randomInRangeFP = randomInRangeFP2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((95964958));
			goto IL_0020;
		}

		static RandomInRangeFP()
		{
			RandomInRangeFP.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_187_default;
			__obf_state_187_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<RandomInRangeFP>)(new RandomInRangeFPFormatter()));
				goto IL_003f;
			__obf_state_187_default:
				if (!MemoryPackFormatterProvider.IsRegistered<RandomInRangeFP>())
				{
					goto __obf_state_187_0;
				}
				goto IL_003f;
			__obf_state_187_3:
				if (!MemoryPackFormatterProvider.IsRegistered<RandomInRangeFP[]>())
				{
					goto __obf_state_187_4;
				}
				goto IL_0037;
			__obf_state_187_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_187_5;
				}
				return;
			__obf_state_187_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<RandomInRangeFP[]>)(new ArrayFormatter<RandomInRangeFP>()));
				goto IL_0037;
			__obf_state_187_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_003f:
				goto __obf_state_187_3;
			IL_0037:
				goto __obf_state_187_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref RandomInRangeFP? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref RandomInRangeFP? value)
		{
			int num = 27;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			int iD = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 36:
					value._inputPortValues = inputPortValues;
					return;
				case 46:
					if (4 <= b)
					{
						num = 22;
						break;
					}
					goto IL_032e;
				case 8:
					if (value != null)
					{
						goto IL_0157;
					}
					goto IL_018a;
				case 30:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 26;
						break;
					}
					goto IL_05ba;
				case 49:
					if (6 <= b)
					{
						num = 5;
						break;
					}
					return;
				case 32:
					value._grouptag = grouptag;
					goto IL_02d1;
				case 5:
					value._inputPortValues = inputPortValues;
					return;
				case 40:
					value._UID = uID;
					goto IL_0615;
				case 17:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					goto IL_018a;
				case 31:
					value._tag = text2;
					goto IL_04f9;
				case 44:
					num = ((value == null) ? 17 : 20);
					break;
				case 12:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					goto IL_02ad;
				case 19:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					_ = 6;
					goto IL_05ba;
				case 10:
					value._ID = iD;
					goto IL_03cb;
				case 7:
					value._UID = uID;
					goto IL_0495;
				case 33:
					if ((1) <= b)
					{
						num = 7;
						break;
					}
					goto IL_0495;
				case 21:
					value = new RandomInRangeFP();
					num = (MemoryPackSerializer.release ? 33 : 41);
					break;
				case 9:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 13;
						break;
					}
					goto IL_05ba;
				case 16:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 9;
						break;
					}
					goto IL_05ba;
				case 6:
					num = ((b <= b2) ? 25 : 2);
					break;
				case 42:
					value._grouptag = grouptag;
					goto IL_062d;
				case 14:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					return;
				case 38:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 30;
						break;
					}
					goto IL_05ba;
				case 20:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					goto IL_0157;
				case 39:
					value = null;
					return;
				case 43:
					if (2 <= b)
					{
						num = 15;
						break;
					}
					goto IL_04ed;
				case 15:
					value._name = text;
					goto IL_04ed;
				case 11:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 16;
						break;
					}
					goto IL_05ba;
				case 47:
					if (3 <= b)
					{
						num = 32;
						break;
					}
					goto IL_02d1;
				case 1:
					value._name = text;
					goto IL_0172;
				case 35:
					value._ID = iD;
					goto IL_0621;
				case 45:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 28;
						break;
					}
					goto IL_05ba;
				case 24:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 45;
						break;
					}
					goto IL_05ba;
				case 13:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 37;
						break;
					}
					goto IL_05ba;
				case 41:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 40;
						break;
					}
					goto IL_0615;
				case 2:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(RandomInRangeFP)), ((b2)), ((b)));
					return;
				case 25:
					num = ((value != null) ? 12 : 23);
					break;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 6 : 6);
						num = 29;
					}
					else
					{
						num = 39;
					}
					break;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
					}
					goto IL_05ba;
				case 18:
					if (3 <= b)
					{
						num = 42;
						break;
					}
					goto IL_062d;
				case 22:
					value._tag = text2;
					goto IL_032e;
				case 0:
					if (6 <= b)
					{
						num = 36;
						break;
					}
					return;
				case 29:
					b2 = (byte)num2;
					num = ((b != b2) ? 6 : 44);
					break;
				case 23:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					goto IL_02ad;
				case 48:
					if (4 <= b)
					{
						num = 31;
						break;
					}
					goto IL_04f9;
				case 28:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 38;
						break;
					}
					goto IL_05ba;
				case 4:
					if (5 <= b)
					{
						num = 10;
						break;
					}
					goto IL_03cb;
				case 3:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0172;
				case 34:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0621;
				case 37:
					{
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
						if (b != 5)
						{
							num = 19;
							break;
						}
						goto IL_05ba;
					}
					IL_032e:
					num = 34;
					break;
					IL_0495:
					num = 3;
					break;
					IL_03cb:
					num = 0;
					break;
					IL_02ad:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 24 : 11);
						break;
					}
					goto IL_05ba;
					IL_05ba:
					num = 8;
					break;
					IL_0157:
					num = 14;
					break;
					IL_018a:
					num = 21;
					break;
					IL_0621:
					num = 49;
					break;
					IL_0172:
					num = 47;
					break;
					IL_04f9:
					num = 4;
					break;
					IL_04ed:
					num = 18;
					break;
					IL_0615:
					num = 43;
					break;
					IL_062d:
					num = 46;
					break;
					IL_02d1:
					num = 48;
					break;
				}
			}
		}
	}
}
