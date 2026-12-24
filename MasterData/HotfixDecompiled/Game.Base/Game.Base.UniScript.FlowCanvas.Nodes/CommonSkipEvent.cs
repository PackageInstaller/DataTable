namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Name("Skip Out", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Events/Graph")]
	[Color("161fff", "eed9a7")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Called only once to skip all events in graph without finish.", "")]
	[MemoryPackable(GenerateType.Object)]
	public class CommonSkipEvent : FlowNode, IMemoryPackable<CommonSkipEvent>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CommonSkipEventFormatter : MemoryPackFormatter<CommonSkipEvent>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CommonSkipEvent value)
			{
				CommonSkipEvent.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CommonSkipEvent value)
			{
				CommonSkipEvent.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(CommonSkipEvent?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[NonSerialized]
		public FlowOutput skip;

		[fsSerializeAs("textID")]
		[MemoryPackOrder(0)]
		public int textID;

		protected override void RegisterPorts()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0065;
			IL_0065:
			num = 3;
			goto IL_0008;
			IL_0008:
			CommonSkipEvent commonSkipEvent = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				CommonSkipEvent commonSkipEvent2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 1:
					commonSkipEvent2 = commonSkipEvent;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (240804633));
					goto IL_0091;
				case 3:
					commonSkipEvent2 = this;
					flowOutput2 = ((FlowNode)(this)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						commonSkipEvent = commonSkipEvent2;
						num = 1;
						continue;
					}
					goto IL_0091;
				case 2:
					{
						commonSkipEvent.skip = flowOutput;
						return;
					}
					IL_0091:
					flowOutput = flowOutput2;
					commonSkipEvent = commonSkipEvent2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((161268861));
			goto IL_0065;
		}

		static CommonSkipEvent()
		{
			CommonSkipEvent.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_83_default;
			__obf_state_83_2:
				if (!MemoryPackFormatterProvider.IsRegistered<CommonSkipEvent[]>())
				{
					goto __obf_state_83_1;
				}
				goto IL_005a;
			__obf_state_83_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_83_3;
				}
				return;
			__obf_state_83_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_83_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CommonSkipEvent>)(new CommonSkipEventFormatter()));
				goto IL_0044;
			__obf_state_83_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CommonSkipEvent>())
				{
					goto __obf_state_83_4;
				}
				goto IL_0044;
			__obf_state_83_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<CommonSkipEvent[]>)(new ArrayFormatter<CommonSkipEvent>()));
					goto IL_005a;
				}
			IL_0044:
				goto __obf_state_83_2;
			IL_005a:
				goto __obf_state_83_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CommonSkipEvent? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.textID);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CommonSkipEvent? value)
		{
			int num = 8;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			byte b = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 18:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.textID = num2;
					return;
				case 17:
					b2 = (byte)num3;
					num = ((b != b2) ? 43 : 19);
					break;
				case 9:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 22;
						break;
					}
					goto IL_0306;
				case 0:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_02b6;
				case 26:
					value = null;
					return;
				case 48:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 47;
						break;
					}
					goto IL_0306;
				case 32:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 33;
						break;
					}
					goto IL_0306;
				case 16:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_07b1;
				case 46:
					value._UID = uID;
					goto IL_0672;
				case 43:
					num = ((b <= b2) ? 23 : 11);
					break;
				case 54:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 53;
						break;
					}
					goto IL_067e;
				case 7:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 45;
						break;
					}
					goto IL_0306;
				case 2:
					if (4 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0526;
				case 27:
					value.textID = num2;
					return;
				case 23:
					num = ((value == null) ? 0 : 40);
					break;
				case 15:
					if (value != null)
					{
						goto IL_0130;
					}
					goto IL_03f0;
				case 50:
					if (7 <= b)
					{
						num = 27;
						break;
					}
					return;
				case 19:
					num = ((value != null) ? 34 : 35);
					break;
				case 25:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 39;
						break;
					}
					goto IL_0306;
				case 13:
					value = new CommonSkipEvent();
					num = ((!MemoryPackSerializer.release) ? 5 : 24);
					break;
				case 30:
					value._UID = uID;
					goto IL_071e;
				case 37:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 7;
						break;
					}
					goto IL_0306;
				case 11:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(CommonSkipEvent)), ((b2)), ((b)));
					return;
				case 24:
					if ((1) <= b)
					{
						num = 46;
						break;
					}
					goto IL_0672;
				case 5:
					if ((1) <= b)
					{
						num = 30;
						break;
					}
					goto IL_071e;
				case 34:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.textID;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0130;
				case 12:
					value._tag = text2;
					goto IL_0526;
				case 41:
					value._ID = iD;
					goto IL_0746;
				case 51:
					if (3 <= b)
					{
						num = 55;
						break;
					}
					goto IL_084f;
				case 39:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 48;
						break;
					}
					goto IL_0306;
				case 29:
					value._name = text;
					goto IL_04e5;
				case 21:
					if (5 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0746;
				case 42:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
					}
					goto IL_0306;
				case 22:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 38;
						break;
					}
					goto IL_0306;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 17;
					}
					else
					{
						num = 26;
					}
					break;
				case 6:
					if (5 <= b)
					{
						num = 49;
						break;
					}
					goto IL_02ee;
				case 47:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 7;
					goto IL_0306;
				case 14:
					if (7 <= b)
					{
						num = 36;
						break;
					}
					return;
				case 52:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 9;
						break;
					}
					goto IL_0306;
				case 10:
					value._inputPortValues = inputPortValues;
					goto IL_039d;
				case 4:
					value._grouptag = grouptag;
					goto IL_07b1;
				case 55:
					value._grouptag = grouptag;
					goto IL_084f;
				case 38:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 42;
						break;
					}
					goto IL_0306;
				case 45:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_0306;
				case 3:
					if (6 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0391;
				case 53:
					value._tag = text2;
					goto IL_067e;
				case 28:
					if (6 <= b)
					{
						num = 10;
						break;
					}
					goto IL_039d;
				case 31:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_04e5;
				case 35:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_03f0;
				case 40:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.textID;
					goto IL_02b6;
				case 33:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 52;
						break;
					}
					goto IL_0306;
				case 20:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_015a;
				case 1:
					value._name = text;
					goto IL_015a;
				case 44:
					value._inputPortValues = inputPortValues;
					goto IL_0391;
				case 49:
					value._ID = iD;
					goto IL_02ee;
				case 36:
					{
						value.textID = num2;
						return;
					}
					IL_0306:
					num = 15;
					break;
					IL_015a:
					num = 51;
					break;
					IL_07b1:
					num = 54;
					break;
					IL_0391:
					num = 50;
					break;
					IL_0130:
					num = 18;
					break;
					IL_03f0:
					num = 13;
					break;
					IL_039d:
					num = 14;
					break;
					IL_02ee:
					num = 3;
					break;
					IL_0526:
					num = 21;
					break;
					IL_04e5:
					num = 16;
					break;
					IL_067e:
					num = 6;
					break;
					IL_084f:
					num = 2;
					break;
					IL_0746:
					num = 28;
					break;
					IL_02b6:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 37 : 32);
						break;
					}
					goto IL_0306;
					IL_071e:
					num = 20;
					break;
					IL_0672:
					num = 31;
					break;
				}
			}
		}
	}
}
