namespace VGame.Battle.Model
{
	[Name("事件触发TokenCommon", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Events/Graph")]
	[MemoryPackable(GenerateType.Object)]
	public class TG_TokenCommonEvent : EventNode, IMemoryPackable<TG_TokenCommonEvent>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TG_TokenCommonEventFormatter : MemoryPackFormatter<TG_TokenCommonEvent>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_TokenCommonEvent value)
			{
				TG_TokenCommonEvent.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TG_TokenCommonEvent value)
			{
				TG_TokenCommonEvent.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<Entity> target;

		public ValueInput<int> totalTimes;

		public ValueInput<FP> TriggerTimeInterval;

		public FP TriggeredTimestamp;

		public int triggeredTimes;

		[NonSerialized]
		public FlowOutput exec;

		public Evt_TokenCommon evtObj;

		[NonSerialized]
		public int fireDepth;

		static TG_TokenCommonEvent()
		{
			TG_TokenCommonEvent.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2460_default;
			__obf_state_2460_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_TokenCommonEvent>)(new TG_TokenCommonEventFormatter()));
				goto IL_00ae;
			__obf_state_2460_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2460_4;
				}
				return;
			__obf_state_2460_5:
				if (!MemoryPackFormatterProvider.IsRegistered<TG_TokenCommonEvent[]>())
				{
					goto __obf_state_2460_3;
				}
				goto IL_0045;
			__obf_state_2460_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TG_TokenCommonEvent>())
				{
					goto __obf_state_2460_1;
				}
				goto IL_00ae;
			__obf_state_2460_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2460_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_TokenCommonEvent[]>)(new ArrayFormatter<TG_TokenCommonEvent>()));
					goto IL_0045;
				}
			IL_00ae:
				goto __obf_state_2460_5;
			IL_0045:
				goto __obf_state_2460_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_TokenCommonEvent? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TG_TokenCommonEvent? value)
		{
			int num = 41;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 32:
					if (5 <= b)
					{
						num = 36;
						break;
					}
					goto IL_014d;
				case 21:
					value._tag = text;
					goto IL_04fd;
				case 42:
					value = null;
					return;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 49;
						break;
					}
					goto IL_074e;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 44;
						break;
					}
					goto IL_074e;
				case 54:
					value._name = text2;
					goto IL_071e;
				case 35:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 53;
						break;
					}
					goto IL_074e;
				case 15:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_011a;
				case 0:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 37;
						break;
					}
					goto IL_05fe;
				case 1:
					value._inputPortValues = inputPortValues;
					goto IL_053b;
				case 9:
					if (3 <= b)
					{
						num = 13;
						break;
					}
					goto IL_01a8;
				case 53:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 29;
						break;
					}
					goto IL_074e;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 19;
						break;
					}
					goto IL_074e;
				case 28:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 3;
						break;
					}
					goto IL_074e;
				case 33:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num3 = 0;
					goto IL_011a;
				case 8:
					if ((1) <= b)
					{
						num = 39;
						break;
					}
					goto IL_0933;
				case 7:
					value._name = text2;
					goto IL_03ba;
				case 16:
					if (value == null)
					{
						goto IL_052f;
					}
					goto IL_0859;
				case 50:
					if (6 <= b)
					{
						num = 1;
						break;
					}
					goto IL_053b;
				case 45:
					value._ID = iD;
					goto IL_03f8;
				case 25:
					value.nodeIndex = num3;
					return;
				case 30:
					if (4 <= b)
					{
						num = 21;
						break;
					}
					goto IL_04fd;
				case 3:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 46;
						break;
					}
					goto IL_074e;
				case 5:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0859;
				case 39:
					value._UID = uID;
					goto IL_0933;
				case 22:
					if (2 <= b)
					{
						num = 54;
						break;
					}
					goto IL_071e;
				case 46:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 52;
						break;
					}
					goto IL_074e;
				case 38:
					if (5 <= b)
					{
						num = 45;
						break;
					}
					goto IL_03f8;
				case 10:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_052f;
				case 6:
					value._grouptag = grouptag;
					goto IL_06fa;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 20;
						break;
					}
					goto IL_074e;
				case 34:
					if (6 <= b)
					{
						num = 51;
						break;
					}
					goto IL_04f1;
				case 18:
					if (4 <= b)
					{
						num = 23;
						break;
					}
					goto IL_078f;
				case 55:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 13:
					value._grouptag = grouptag;
					goto IL_01a8;
				case 40:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TG_TokenCommonEvent)), ((b2)), ((b)));
					return;
				case 47:
					num = ((value != null) ? 5 : 10);
					break;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_074e;
				case 12:
					num = ((b > b2) ? 40 : 14);
					break;
				case 51:
					value._inputPortValues = inputPortValues;
					goto IL_04f1;
				case 26:
					if (3 <= b)
					{
						num = 6;
						break;
					}
					goto IL_06fa;
				case 36:
					value._ID = iD;
					goto IL_014d;
				case 4:
					b2 = (byte)num2;
					num = ((b != b2) ? 12 : 47);
					break;
				case 48:
					value = new TG_TokenCommonEvent();
					num = (MemoryPackSerializer.release ? 8 : 0);
					break;
				case 14:
					num = ((value != null) ? 15 : 33);
					break;
				case 37:
					value._UID = uID;
					goto IL_05fe;
				case 2:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_03ba;
				case 31:
					value.nodeIndex = num3;
					return;
				case 27:
					if (7 <= b)
					{
						num = 31;
						break;
					}
					return;
				case 29:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 11;
						break;
					}
					goto IL_074e;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_074e;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 4;
					}
					else
					{
						num = 42;
					}
					break;
				case 52:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 24;
						break;
					}
					goto IL_074e;
				case 23:
					value._tag = text;
					goto IL_078f;
				case 11:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 17;
						break;
					}
					goto IL_074e;
				case 43:
					{
						if (7 <= b)
						{
							num = 25;
							break;
						}
						return;
					}
					IL_04fd:
					num = 32;
					break;
					IL_0859:
					num = 55;
					break;
					IL_052f:
					num = 48;
					break;
					IL_03ba:
					num = 9;
					break;
					IL_0933:
					num = 22;
					break;
					IL_071e:
					num = 26;
					break;
					IL_01a8:
					num = 18;
					break;
					IL_053b:
					num = 43;
					break;
					IL_014d:
					num = 50;
					break;
					IL_078f:
					num = 38;
					break;
					IL_05fe:
					num = 2;
					break;
					IL_04f1:
					num = 27;
					break;
					IL_06fa:
					num = 30;
					break;
					IL_011a:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 28 : 35);
						break;
					}
					goto IL_074e;
					IL_074e:
					num = 16;
					break;
					IL_03f8:
					num = 34;
					break;
				}
			}
		}
	}
}
