namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Name("随机整数：[min,max)", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[ContextDefinedInputs(new Type[] { typeof(int) })]
	[ContextDefinedOutputs(new Type[] { typeof(int) })]
	[MemoryPackable(GenerateType.Object)]
	public class RandomRangeInt : FlowNode, IMemoryPackable<RandomRangeInt>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class RandomRangeIntFormatter : MemoryPackFormatter<RandomRangeInt>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref RandomRangeInt value)
			{
				RandomRangeInt.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref RandomRangeInt value)
			{
				RandomRangeInt.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(RandomRangeInt?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0049;
			IL_0049:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				ValueInput<int> min = ((FlowNode)(this)).AddValueInput<int>((string)("min"), (string)(""));
				ValueInput<int> max = ((FlowNode)(this)).AddValueInput<int>((string)("max"), (string)(""));
				((FlowNode)(this)).AddValueOutput((string)("value"), (ValueHandler<int>)((ValueHandler<int>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 1;
						goto IL_000b;
					}
					goto IL_00fc;
					IL_00fc:
					num2 = 0;
					goto IL_000b;
					IL_000b:
					int num4 = default;
					int num3 = default;
					int num5 = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
						{
							num4 = ((ValueInput<int>)(max)).value;
							num3 = ((ValueInput<int>)(min)).value;
							TSRandom tSRandom = ((EngineRuntime)(((Graph)(((Node)(this)).graph)).engine)).random;
							int num6 = num4 - num3;
							TraceRt.Rand((58575373));
							num5 = ExprUtility.Add((((TSRandom)(tSRandom)).Choose((num6))), (num3));
							if (((Graph)(((Node)(this)).graph)).engine.TestInteger != null)
							{
								goto IL_0112;
							}
							return num5;
						}
						case 2:
							return ((Graph)(((Node)(this)).graph)).engine.TestInteger(this, num3, num4, num5);
						}
						break;
						IL_0112:
						num2 = 2;
					}
					TraceRt.E0((373267702));
					goto IL_00fc;
				})), (string)(""));
				return;
			}
			}
			TraceRt.E0((ExprUtility.Multiply((991468389), (2080350474))));
			goto IL_0049;
		}

		static RandomRangeInt()
		{
			RandomRangeInt.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_185_default;
			__obf_state_185_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<RandomRangeInt>)(new RandomRangeIntFormatter()));
				goto IL_0076;
			__obf_state_185_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_185_2:
				if (!MemoryPackFormatterProvider.IsRegistered<RandomRangeInt[]>())
				{
					goto __obf_state_185_5;
				}
				goto IL_0026;
			__obf_state_185_default:
				if (!MemoryPackFormatterProvider.IsRegistered<RandomRangeInt>())
				{
					goto __obf_state_185_4;
				}
				goto IL_0076;
			__obf_state_185_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<RandomRangeInt[]>)(new ArrayFormatter<RandomRangeInt>()));
				goto IL_0026;
			__obf_state_185_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_185_1;
					}
					return;
				}
			IL_0076:
				goto __obf_state_185_2;
			IL_0026:
				goto __obf_state_185_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref RandomRangeInt? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref RandomRangeInt? value)
		{
			int num = 48;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			string text2 = default;
			int iD = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 49:
					value._inputPortValues = inputPortValues;
					return;
				case 34:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 20;
						break;
					}
					goto IL_06b3;
				case 0:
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
					goto IL_0805;
				case 33:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 44;
						break;
					}
					goto IL_06b3;
				case 14:
					if (6 <= b)
					{
						num = 49;
						break;
					}
					return;
				case 37:
					if (5 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0203;
				case 16:
					value._ID = iD;
					goto IL_0203;
				case 18:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
					}
					goto IL_06b3;
				case 45:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 3;
						break;
					}
					goto IL_06b3;
				case 40:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 24;
						break;
					}
					goto IL_06b3;
				case 46:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 19;
						break;
					}
					goto IL_06b3;
				case 38:
					value._name = text;
					goto IL_0240;
				case 12:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					goto IL_06ab;
				case 11:
					value._tag = text2;
					goto IL_07a9;
				case 8:
					b2 = (byte)num2;
					num = ((b == b2) ? 10 : 35);
					break;
				case 36:
					value._ID = iD;
					goto IL_05fc;
				case 25:
					if (5 <= b)
					{
						num = 36;
						break;
					}
					goto IL_05fc;
				case 43:
					value = new RandomRangeInt();
					num = (MemoryPackSerializer.release ? 21 : 42);
					break;
				case 19:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 33;
						break;
					}
					goto IL_06b3;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 6 : 6);
						num = 8;
					}
					else
					{
						num = 27;
					}
					break;
				case 41:
					value._name = text;
					goto IL_02fc;
				case 29:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					goto IL_06ab;
				case 6:
					if (2 <= b)
					{
						num = 41;
						break;
					}
					goto IL_02fc;
				case 9:
					if (2 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0240;
				case 5:
					if (4 <= b)
					{
						num = 11;
						break;
					}
					goto IL_07a9;
				case 10:
					num = ((value != null) ? 0 : 39);
					break;
				case 32:
					if (3 <= b)
					{
						num = 31;
						break;
					}
					goto IL_03d2;
				case 47:
					value._grouptag = grouptag;
					goto IL_0488;
				case 4:
					if (3 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0488;
				case 1:
					num = ((value == null) ? 29 : 12);
					break;
				case 27:
					value = null;
					return;
				case 23:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					return;
				case 26:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 34;
						break;
					}
					goto IL_06b3;
				case 7:
					value._UID = uID;
					goto IL_0615;
				case 17:
					value._UID = uID;
					goto IL_037d;
				case 22:
					value._inputPortValues = inputPortValues;
					return;
				case 31:
					value._grouptag = grouptag;
					goto IL_03d2;
				case 15:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(RandomRangeInt)), ((b2)), ((b)));
					return;
				case 42:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 17;
						break;
					}
					goto IL_037d;
				case 21:
					if ((1) <= b)
					{
						num = 7;
						break;
					}
					goto IL_0615;
				case 13:
					if (value == null)
					{
						goto IL_0228;
					}
					goto IL_0805;
				case 3:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 46;
						break;
					}
					goto IL_06b3;
				case 2:
					if (6 <= b)
					{
						num = 22;
						break;
					}
					return;
				case 24:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_06b3;
				case 20:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 18;
						break;
					}
					goto IL_06b3;
				case 44:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					_ = 6;
					goto IL_06b3;
				case 35:
					num = ((b <= b2) ? 1 : 15);
					break;
				case 28:
					value._tag = text2;
					goto IL_056e;
				case 39:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					goto IL_0228;
				case 30:
					{
						if (4 <= b)
						{
							num = 28;
							break;
						}
						goto IL_056e;
					}
					IL_056e:
					num = 25;
					break;
					IL_05fc:
					num = 14;
					break;
					IL_0228:
					num = 43;
					break;
					IL_037d:
					num = 6;
					break;
					IL_0615:
					num = 9;
					break;
					IL_0203:
					num = 2;
					break;
					IL_07a9:
					num = 37;
					break;
					IL_0488:
					num = 5;
					break;
					IL_06ab:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 45 : 40);
						break;
					}
					goto IL_06b3;
					IL_03d2:
					num = 30;
					break;
					IL_0240:
					num = 32;
					break;
					IL_02fc:
					num = 4;
					break;
					IL_06b3:
					num = 13;
					break;
					IL_0805:
					num = 23;
					break;
				}
			}
		}
	}
}
