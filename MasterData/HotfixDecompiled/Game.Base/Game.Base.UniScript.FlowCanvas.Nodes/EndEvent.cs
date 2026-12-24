namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Name("On End", 8)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Events/Graph")]
	[Game.Base.UniScript.CanvasCore.Design.Description("停止前调用", "")]
	[ExecutionPriority(8)]
	[MemoryPackable(GenerateType.Object)]
	public class EndEvent : EventNode, IMemoryPackable<EndEvent>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class EndEventFormatter : MemoryPackFormatter<EndEvent>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref EndEvent value)
			{
				EndEvent.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref EndEvent value)
			{
				EndEvent.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(EndEvent?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		private FlowOutput end;

		private bool called;

		public override void OnPreGraphStoped()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_00aa;
			IL_00aa:
			num = 2;
			goto IL_0008;
			IL_0008:
			EndEvent endEvent = default;
			int num2 = default;
			while (true)
			{
				EndEvent endEvent2;
				int num3;
				switch (num)
				{
				case 0:
					if (((Graph)(((FlowNode)(this)).flowGraph)).isRunning)
					{
						num = 1;
						continue;
					}
					return;
				case 5:
					endEvent2 = endEvent;
					num3 = TraceRt.WI((num2), (1306836));
					goto IL_010d;
				case 2:
					if (!called)
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					endEvent2 = this;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num2 = num3;
						endEvent = endEvent2;
						num = 5;
						continue;
					}
					goto IL_010d;
				case 4:
					{
						endEvent.called = (byte)num2 != 0;
						((FlowOutput)(end)).Call((default));
						return;
					}
					IL_010d:
					num2 = num3;
					endEvent = endEvent2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-1540448021), (-1602652189))));
			goto IL_00aa;
		}

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0094;
			IL_0094:
			num = 0;
			goto IL_0008;
			IL_0008:
			EndEvent endEvent = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				EndEvent endEvent2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 2:
					endEvent2 = endEvent;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (ExprUtility.Multiply((1947356809), (177341254))));
					goto IL_00ac;
				case 0:
					endEvent2 = this;
					flowOutput2 = ((FlowNode)(this)).AddFlowOutput((string)("Once"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						endEvent = endEvent2;
						num = 2;
						continue;
					}
					goto IL_00ac;
				case 1:
					{
						endEvent.end = flowOutput;
						return;
					}
					IL_00ac:
					flowOutput = flowOutput2;
					endEvent = endEvent2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-52218981), (-2126777144))));
			goto IL_0094;
		}

		public override void OnGraphStoped()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 3;
			goto IL_0008;
			IL_0008:
			EndEvent endEvent = default;
			int num2 = default;
			while (true)
			{
				EndEvent endEvent2;
				int num3;
				switch (num)
				{
				case 0:
					endEvent2 = endEvent;
					num3 = TraceRt.WI((num2), (493184623));
					goto IL_0095;
				case 3:
					endEvent2 = this;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						endEvent = endEvent2;
						num = 0;
						continue;
					}
					goto IL_0095;
				case 1:
					{
						endEvent.called = (byte)num2 != 0;
						((FlowNode)(this)).OnGraphStoped();
						return;
					}
					IL_0095:
					num2 = num3;
					endEvent = endEvent2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((975845766), (750537819))));
			goto IL_0020;
		}

		static EndEvent()
		{
			EndEvent.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_84_default;
			__obf_state_84_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_84_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EndEvent>)(new EndEventFormatter()));
				goto IL_0079;
			__obf_state_84_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_84_4;
				}
				return;
			__obf_state_84_2:
				if (!MemoryPackFormatterProvider.IsRegistered<EndEvent[]>())
				{
					goto __obf_state_84_5;
				}
				goto IL_003a;
			__obf_state_84_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EndEvent[]>)(new ArrayFormatter<EndEvent>()));
				goto IL_003a;
			__obf_state_84_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<EndEvent>())
					{
						goto __obf_state_84_0;
					}
					goto IL_0079;
				}
			IL_0079:
				goto __obf_state_84_2;
			IL_003a:
				goto __obf_state_84_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref EndEvent? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref EndEvent? value)
		{
			int num = 46;
			int num3 = default;
			byte b = default;
			int iD = default;
			byte b2 = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 32:
					if (value == null)
					{
						goto IL_07d1;
					}
					goto IL_0907;
				case 41:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 7;
					goto IL_08e5;
				case 4:
					if (2 <= b)
					{
						num = 26;
						break;
					}
					goto IL_06ff;
				case 5:
					value._UID = uID;
					goto IL_00ff;
				case 9:
					if (7 <= b)
					{
						num = 19;
						break;
					}
					return;
				case 51:
					value._grouptag = grouptag;
					goto IL_0662;
				case 49:
					value = new EndEvent();
					num = (MemoryPackSerializer.release ? 28 : 0);
					break;
				case 2:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 27;
						break;
					}
					goto IL_08e5;
				case 3:
					num = ((b <= b2) ? 52 : 36);
					break;
				case 44:
					value._inputPortValues = inputPortValues;
					goto IL_07dd;
				case 36:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(EndEvent)), ((b2)), ((b)));
					return;
				case 50:
					value = null;
					return;
				case 24:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_07d1;
				case 6:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_0907;
				case 35:
					value._ID = iD;
					goto IL_0619;
				case 23:
					value._name = text;
					goto IL_07f5;
				case 16:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 0:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_00ff;
				case 33:
					value.nodeIndex = num3;
					return;
				case 17:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 34;
						break;
					}
					goto IL_08e5;
				case 55:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 30;
						break;
					}
					goto IL_05bb;
				case 22:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 11;
						break;
					}
					goto IL_08e5;
				case 43:
					value._grouptag = grouptag;
					goto IL_0484;
				case 28:
					if ((1) <= b)
					{
						num = 45;
						break;
					}
					goto IL_04ad;
				case 14:
					value._ID = iD;
					goto IL_01ca;
				case 19:
					value.nodeIndex = num3;
					return;
				case 34:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 38;
						break;
					}
					goto IL_08e5;
				case 37:
					num = ((value != null) ? 6 : 24);
					break;
				case 20:
					b2 = (byte)num2;
					num = ((b == b2) ? 37 : 3);
					break;
				case 7:
					if (3 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0662;
				case 13:
					if (7 <= b)
					{
						num = 33;
						break;
					}
					return;
				case 45:
					value._UID = uID;
					goto IL_04ad;
				case 48:
					if (6 <= b)
					{
						num = 54;
						break;
					}
					goto IL_025a;
				case 40:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 22;
						break;
					}
					goto IL_08e5;
				case 1:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 7)
					{
					}
					goto IL_08e5;
				case 38:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 29;
						break;
					}
					goto IL_08e5;
				case 54:
					value._inputPortValues = inputPortValues;
					goto IL_025a;
				case 42:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_08e5;
				case 21:
					if (2 <= b)
					{
						num = 23;
						break;
					}
					goto IL_07f5;
				case 30:
					value._tag = text2;
					goto IL_05bb;
				case 10:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0619;
				case 8:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num3 = 0;
					goto IL_03b9;
				case 39:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 40;
						break;
					}
					goto IL_08e5;
				case 47:
					value._tag = text2;
					goto IL_071b;
				case 26:
					value._name = text;
					goto IL_06ff;
				case 11:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 1;
						break;
					}
					goto IL_08e5;
				case 53:
					if (5 <= b)
					{
						num = 14;
						break;
					}
					goto IL_01ca;
				case 12:
					if (3 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0484;
				case 18:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 42;
						break;
					}
					goto IL_08e5;
				case 15:
					if (6 <= b)
					{
						num = 44;
						break;
					}
					goto IL_07dd;
				case 29:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 2;
						break;
					}
					goto IL_08e5;
				case 25:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_03b9;
				case 27:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 41;
						break;
					}
					goto IL_08e5;
				case 52:
					num = ((value == null) ? 8 : 25);
					break;
				case 31:
					if (4 <= b)
					{
						num = 47;
						break;
					}
					goto IL_071b;
				default:
					{
						if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
						{
							num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
							num = 20;
						}
						else
						{
							num = 50;
						}
						break;
					}
					IL_0484:
					num = 55;
					break;
					IL_0907:
					num = 16;
					break;
					IL_05bb:
					num = 10;
					break;
					IL_00ff:
					num = 4;
					break;
					IL_07f5:
					num = 7;
					break;
					IL_071b:
					num = 53;
					break;
					IL_0619:
					num = 15;
					break;
					IL_03b9:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 17 : 18);
						break;
					}
					goto IL_08e5;
					IL_07dd:
					num = 9;
					break;
					IL_07d1:
					num = 49;
					break;
					IL_06ff:
					num = 12;
					break;
					IL_025a:
					num = 13;
					break;
					IL_08e5:
					num = 32;
					break;
					IL_0662:
					num = 31;
					break;
					IL_01ca:
					num = 48;
					break;
					IL_04ad:
					num = 21;
					break;
				}
			}
		}
	}
}
