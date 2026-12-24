namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Description("Enumerate a value (usualy a list or array) for each of it's elements. Remember that you can also enumerate a Transform for it's children.", "")]
	[Game.Base.UniScript.CanvasCore.Design.Category("Flow Controllers/Iterators")]
	[ContextDefinedInputs(new Type[] { typeof(IEnumerable) })]
	[ContextDefinedOutputs(new Type[] { typeof(object) })]
	[MemoryPackable(GenerateType.Object)]
	public class ForEach : FlowControlNode, IMemoryPackable<ForEach>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ForEachFormatter : MemoryPackFormatter<ForEach>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ForEach value)
			{
				ForEach.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ForEach value)
			{
				ForEach.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(ForEach?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public ForEach <>4__this;

			public FlowOutput fFinish;

			public FlowOutput fCurrent;

			public FlowBreak <>9__4;

			internal object <RegisterPorts>b__0()
			{
				return <>4__this.currentObject;
			}

			internal int <RegisterPorts>b__1()
			{
				return <>4__this.currentIndex;
			}

			internal unsafe void <RegisterPorts>b__2(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0009;
				}
				goto IL_0061;
				IL_0061:
				num = 2;
				goto IL_0009;
				IL_0009:
				ForEach forEach6 = default;
				int num5 = default;
				ref Flow reference = default;
				ForEach forEach5 = default;
				int num4 = default;
				FlowBreak flowBreak = default;
				IEnumerable enumerable = default;
				ForEach forEach3 = default;
				object obj = default;
				int num3 = default;
				ForEach forEach2 = default;
				object current = default;
				while (true)
				{
					ForEach forEach7;
					int num6;
					ref Flow reference2;
					FlowBreak flowBreak2;
					ForEach forEach8;
					int num7;
					switch (num)
					{
					case 6:
						forEach7 = forEach6;
						num6 = TraceRt.WI((num5), (427379414));
						goto IL_017f;
					case 1:
						reference2 = ref reference;
						flowBreak2 = (<>9__4 = () =>
						{
							int num8;
							if (TraceRt.On)
							{
								num8 = 3;
								goto IL_0008;
							}
							goto IL_0059;
							IL_0059:
							num8 = 0;
							goto IL_0008;
							IL_0008:
							ForEach forEach9 = default;
							int num9 = default;
							while (true)
							{
								ForEach forEach10;
								int num10;
								switch (num8)
								{
								case 1:
									forEach10 = forEach9;
									num10 = TraceRt.WI((num9), (118093561));
									goto IL_0091;
								case 0:
									forEach10 = <>4__this;
									num10 = 1;
									if (TraceRt.On)
									{
										num9 = num10;
										forEach9 = forEach10;
										num8 = 1;
										continue;
									}
									goto IL_0091;
								case 2:
									{
										forEach9.broken = (byte)num9 != 0;
										return;
									}
									IL_0091:
									num9 = num10;
									forEach9 = forEach10;
									num8 = 2;
									continue;
								}
								break;
							}
							TraceRt.E0((0x6BE923D8 ^ 2072729703));
							goto IL_0059;
						});
						goto IL_01bf;
					case 9:
						forEach5.broken = (byte)num4 != 0;
						reference2 = ref f;
						flowBreak2 = <>9__4;
						if (flowBreak2 == null)
						{
							flowBreak = flowBreak2;
							reference = ref reference2;
							num = 1;
							continue;
						}
						goto IL_01bf;
					case 4:
						forEach8 = forEach5;
						num7 = TraceRt.WI((num4), (405741264));
						goto IL_019f;
					case 8:
						forEach8 = <>4__this;
						num7 = ExprUtility.Multiply((-1691519837), (0));
						if (TraceRt.On)
						{
							num4 = num7;
							forEach5 = forEach8;
							num = 4;
							continue;
						}
						goto IL_019f;
					case 5:
						((FlowOutput)(fFinish)).Call((f));
						return;
					case 2:
						forEach7 = <>4__this;
						num6 = -1;
						if (TraceRt.On)
						{
							num5 = num6;
							forEach6 = forEach7;
							num = 6;
							continue;
						}
						goto IL_017f;
					case 3:
						forEach6.currentIndex = num5;
						enumerable = ((ValueInput<IEnumerable>)(<>4__this.enumerableInput)).value;
						num = ((enumerable != null) ? 8 : 5);
						continue;
					case 7:
						{
							((Flow*)((nint)Unsafe.AsPointer(ref reference)))->BeginBreakBlock((FlowBreak)(flowBreak));
							IEnumerator enumerator = enumerable.GetEnumerator();
							try
							{
								while (true)
								{
									IL_02cd:
									num = 4;
									while (true)
									{
										ForEach forEach;
										int num2;
										ForEach forEach4;
										object obj2;
										switch (num)
										{
										case 6:
											goto IL_0215;
										case 4:
											if (!enumerator.MoveNext())
											{
												goto end_IL_01ed;
											}
											num = 1;
											continue;
										case 0:
											forEach3.currentObject = obj;
											forEach = <>4__this;
											num2 = ExprUtility.Add((<>4__this.currentIndex), (1));
											if (TraceRt.On)
											{
												num3 = num2;
												forEach2 = forEach;
												num = 3;
												continue;
											}
											break;
										case 5:
											forEach4 = forEach3;
											obj2 = obj;
											TraceRt.WO((obj2), (196021669));
											goto IL_0314;
										case 2:
											forEach4 = <>4__this;
											obj2 = current;
											if (TraceRt.On)
											{
												obj = obj2;
												forEach3 = forEach4;
												num = 5;
												continue;
											}
											goto IL_0314;
										default:
											current = enumerator.Current;
											if (<>4__this.broken)
											{
												goto end_IL_01ed;
											}
											num = 2;
											continue;
										case 3:
											{
												forEach = forEach2;
												num2 = TraceRt.WI((num3), (116389558));
												break;
											}
											IL_0314:
											obj = obj2;
											forEach3 = forEach4;
											num = 0;
											continue;
										}
										num3 = num2;
										forEach2 = forEach;
										num = 6;
										continue;
										IL_0215:
										forEach2.currentIndex = num3;
										((FlowOutput)(fCurrent)).Call((f));
										goto IL_02cd;
										continue;
										end_IL_01ed:
										break;
									}
									break;
								}
							}
							finally
							{
								switch (0)
								{
								default:
									if (enumerator is IDisposable disposable)
									{
										disposable.Dispose();
									}
									break;
								}
							}
							switch (0)
							{
							}
							((Flow*)((nint)(&f)))->EndBreakBlock();
							((FlowOutput)(fFinish)).Call((f));
							return;
						}
						IL_017f:
						num5 = num6;
						forEach6 = forEach7;
						num = 3;
						continue;
						IL_01bf:
						flowBreak = flowBreak2;
						reference = ref reference2;
						num = 7;
						continue;
						IL_019f:
						num4 = num7;
						forEach5 = forEach8;
						num = 9;
						continue;
					}
					break;
				}
				TraceRt.E0((529287841));
				goto IL_0061;
			}

			internal void <RegisterPorts>b__4()
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0059;
				IL_0059:
				num = 0;
				goto IL_0008;
				IL_0008:
				ForEach forEach = default;
				int num2 = default;
				while (true)
				{
					ForEach forEach2;
					int num3;
					switch (num)
					{
					case 1:
						forEach2 = forEach;
						num3 = TraceRt.WI((num2), (118093561));
						goto IL_0091;
					case 0:
						forEach2 = <>4__this;
						num3 = 1;
						if (TraceRt.On)
						{
							num2 = num3;
							forEach = forEach2;
							num = 1;
							continue;
						}
						goto IL_0091;
					case 2:
						{
							forEach.broken = (byte)num2 != 0;
							return;
						}
						IL_0091:
						num2 = num3;
						forEach = forEach2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((0x6BE923D8 ^ 2072729703));
				goto IL_0059;
			}

			internal void <RegisterPorts>b__3(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0079;
				IL_0079:
				num = 0;
				goto IL_0008;
				IL_0008:
				ForEach forEach = default;
				int num2 = default;
				while (true)
				{
					ForEach forEach2;
					int num3;
					switch (num)
					{
					case 2:
						forEach2 = forEach;
						num3 = TraceRt.WI((num2), (35126500));
						goto IL_008e;
					case 0:
						forEach2 = <>4__this;
						num3 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (TraceRt.On)
						{
							num2 = num3;
							forEach = forEach2;
							num = 2;
							continue;
						}
						goto IL_008e;
					case 1:
						{
							forEach.broken = (byte)num2 != 0;
							return;
						}
						IL_008e:
						num2 = num3;
						forEach = forEach2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((338746390));
				goto IL_0079;
			}
		}

		private object currentObject;

		private int currentIndex;

		private bool broken;

		private ValueInput<IEnumerable> enumerableInput;

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 3;
			goto IL_0008;
			IL_0008:
			<>c__DisplayClass4_0 obj = default;
			ValueInput<IEnumerable> valueInput = default;
			ForEach forEach = default;
			while (true)
			{
				ForEach forEach2;
				ValueInput<IEnumerable> valueInput2;
				switch (num)
				{
				case 3:
					obj = new <>c__DisplayClass4_0();
					obj.<>4__this = this;
					forEach2 = this;
					valueInput2 = ((FlowNode)(this)).AddValueInput<IEnumerable>((string)("Value"), (string)(""));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						forEach = forEach2;
						num = 1;
						continue;
					}
					goto IL_009e;
				case 1:
					forEach2 = forEach;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (298654647));
					goto IL_009e;
				case 2:
					{
						forEach.enumerableInput = valueInput;
						((FlowNode)(this)).AddValueOutput((string)("Current"), (ValueHandler<object>)(new ValueHandler<object>(obj.<RegisterPorts>b__0)), (string)(""));
						((FlowNode)(this)).AddValueOutput((string)("Index"), (ValueHandler<int>)(new ValueHandler<int>(obj.<RegisterPorts>b__1)), (string)(""));
						obj.fCurrent = ((FlowNode)(this)).AddFlowOutput((string)("Do"), (string)(""));
						obj.fFinish = ((FlowNode)(this)).AddFlowOutput((string)("Done"), (string)(""));
						((FlowNode)(this)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__2)), (string)(""));
						((FlowNode)(this)).AddFlowInput((string)("Break"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__3)), (string)(""));
						return;
					}
					IL_009e:
					valueInput = valueInput2;
					forEach = forEach2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((199150285));
			goto IL_0020;
		}

		public override Type GetNodeWildDefinitionType()
		{
			return typeof(IEnumerable);
		}

		static ForEach()
		{
			ForEach.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_89_default;
			__obf_state_89_default:
				if (!MemoryPackFormatterProvider.IsRegistered<ForEach>())
				{
					goto __obf_state_89_3;
				}
				goto IL_0026;
			__obf_state_89_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_89_2;
				}
				return;
			__obf_state_89_5:
				if (!MemoryPackFormatterProvider.IsRegistered<ForEach[]>())
				{
					goto __obf_state_89_1;
				}
				goto IL_00a6;
			__obf_state_89_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_89_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ForEach>)(new ForEachFormatter()));
				goto IL_0026;
			__obf_state_89_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ForEach[]>)(new ArrayFormatter<ForEach>()));
					goto IL_00a6;
				}
			IL_00a6:
				goto __obf_state_89_4;
			IL_0026:
				goto __obf_state_89_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ForEach? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ForEach? value)
		{
			int num = 49;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 47:
					num = ((value == null) ? 25 : 5);
					break;
				case 31:
					value = new ForEach();
					num = (MemoryPackSerializer.release ? 10 : 17);
					break;
				case 55:
					value._tag = text;
					goto IL_0538;
				case 37:
					value._UID = uID;
					goto IL_03ab;
				case 1:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0186;
				case 16:
					if (value == null)
					{
						goto IL_032c;
					}
					goto IL_075e;
				case 6:
					value._ID = iD;
					goto IL_0186;
				case 17:
					if ((1) <= b)
					{
						num = 36;
						break;
					}
					goto IL_019e;
				case 30:
					if (7 <= b)
					{
						num = 29;
						break;
					}
					return;
				case 18:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 51;
						break;
					}
					goto IL_0154;
				case 2:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0192;
				case 26:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 39;
						break;
					}
					goto IL_0154;
				case 25:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_090b;
				case 0:
					num = ((b <= b2) ? 47 : 19);
					break;
				case 42:
					value._inputPortValues = inputPortValues;
					goto IL_046a;
				case 22:
					if (4 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0538;
				case 46:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 38;
						break;
					}
					goto IL_0154;
				case 35:
					value._grouptag = grouptag;
					goto IL_0192;
				case 28:
					b2 = (byte)num3;
					num = ((b != b2) ? 0 : 20);
					break;
				case 36:
					value._UID = uID;
					goto IL_019e;
				case 19:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ForEach)), ((b2)), ((b)));
					return;
				case 9:
					value._name = text2;
					goto IL_01bd;
				case 43:
					if (6 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0302;
				case 27:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_0154;
				case 34:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 39:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 8;
						break;
					}
					goto IL_0154;
				case 12:
					value._ID = iD;
					goto IL_080f;
				case 40:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_032c;
				case 14:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_0154;
				case 4:
					if (2 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0707;
				case 32:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_01bd;
				case 24:
					value._tag = text;
					goto IL_0833;
				case 15:
					value = null;
					return;
				case 13:
					value._grouptag = grouptag;
					goto IL_0544;
				case 33:
					value._inputPortValues = inputPortValues;
					goto IL_0302;
				case 51:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 44;
						break;
					}
					goto IL_0154;
				case 48:
					if (3 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0544;
				case 53:
					value._name = text2;
					goto IL_0707;
				case 50:
					if (5 <= b)
					{
						num = 12;
						break;
					}
					goto IL_080f;
				case 20:
					num = ((value != null) ? 3 : 40);
					break;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 28;
					}
					else
					{
						num = 15;
					}
					break;
				case 10:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 37;
						break;
					}
					goto IL_03ab;
				case 7:
					if (6 <= b)
					{
						num = 42;
						break;
					}
					goto IL_046a;
				case 54:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 18;
						break;
					}
					goto IL_0154;
				case 23:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 14;
						break;
					}
					goto IL_0154;
				case 21:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_0154;
				case 5:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_090b;
				case 29:
					value.nodeIndex = num2;
					return;
				case 38:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 21;
						break;
					}
					goto IL_0154;
				case 3:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_075e;
				case 44:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 46;
						break;
					}
					goto IL_0154;
				case 52:
					if (4 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0833;
				case 8:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 23;
						break;
					}
					goto IL_0154;
				case 11:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 27;
						break;
					}
					goto IL_0154;
				case 45:
					if (7 <= b)
					{
						num = 41;
						break;
					}
					return;
				case 41:
					{
						value.nodeIndex = num2;
						return;
					}
					IL_046a:
					num = 45;
					break;
					IL_075e:
					num = 34;
					break;
					IL_032c:
					num = 31;
					break;
					IL_090b:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 54 : 11);
						break;
					}
					goto IL_0154;
					IL_0186:
					num = 7;
					break;
					IL_03ab:
					num = 4;
					break;
					IL_0192:
					num = 22;
					break;
					IL_0544:
					num = 52;
					break;
					IL_0833:
					num = 1;
					break;
					IL_0154:
					num = 16;
					break;
					IL_0707:
					num = 2;
					break;
					IL_080f:
					num = 43;
					break;
					IL_0538:
					num = 50;
					break;
					IL_0302:
					num = 30;
					break;
					IL_01bd:
					num = 48;
					break;
					IL_019e:
					num = 32;
					break;
				}
			}
		}
	}
}
