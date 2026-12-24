namespace VGame.Battle.Model
{
	[Name("事件触发OnTokenModify", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Events/Graph")]
	[MemoryPackable(GenerateType.Object)]
	public class TG_OnTokenModifyEvent : EventNode, IMemoryPackable<TG_OnTokenModifyEvent>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TG_OnTokenModifyEventFormatter : MemoryPackFormatter<TG_OnTokenModifyEvent>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_OnTokenModifyEvent value)
			{
				TG_OnTokenModifyEvent.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TG_OnTokenModifyEvent value)
			{
				TG_OnTokenModifyEvent.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<Entity> target;

		public ValueInput<int> totalTimes;

		public ValueInput<FP> TriggerTimeInterval;

		public FP TriggeredTimestamp;

		public int triggeredTimes;

		[NonSerialized]
		public FlowOutput exec;

		public Evt_OnTokenModify evtObj;

		[NonSerialized]
		public int fireDepth;

		static TG_OnTokenModifyEvent()
		{
			TG_OnTokenModifyEvent.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2462_default;
			__obf_state_2462_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2462_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_OnTokenModifyEvent>)(new TG_OnTokenModifyEventFormatter()));
				goto IL_005c;
			__obf_state_2462_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_OnTokenModifyEvent[]>)(new ArrayFormatter<TG_OnTokenModifyEvent>()));
				goto IL_007a;
			__obf_state_2462_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2462_2;
				}
				return;
			__obf_state_2462_0:
				if (!MemoryPackFormatterProvider.IsRegistered<TG_OnTokenModifyEvent[]>())
				{
					goto __obf_state_2462_3;
				}
				goto IL_007a;
			__obf_state_2462_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TG_OnTokenModifyEvent>())
					{
						goto __obf_state_2462_4;
					}
					goto IL_005c;
				}
			IL_005c:
				goto __obf_state_2462_0;
			IL_007a:
				goto __obf_state_2462_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_OnTokenModifyEvent? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TG_OnTokenModifyEvent? value)
		{
			int num = 23;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			int num3 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 42:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 36;
						break;
					}
					goto IL_02af;
				case 40:
					value._name = text;
					goto IL_06ff;
				case 2:
					value.nodeIndex = num2;
					return;
				case 51:
					num = ((value == null) ? 12 : 43);
					break;
				case 45:
					if (5 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0458;
				case 34:
					value._tag = text2;
					goto IL_031a;
				case 32:
					b2 = (byte)num3;
					num = ((b != b2) ? 17 : 52);
					break;
				case 33:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 53;
						break;
					}
					goto IL_02af;
				case 26:
					value._grouptag = grouptag;
					goto IL_05a9;
				case 22:
					if (5 <= b)
					{
						num = 29;
						break;
					}
					goto IL_06e6;
				case 18:
					value = new TG_OnTokenModifyEvent();
					num = ((!MemoryPackSerializer.release) ? 13 : 21);
					break;
				case 37:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0906;
				case 21:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 5;
						break;
					}
					goto IL_091d;
				case 31:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 54;
						break;
					}
					goto IL_02af;
				case 25:
					value = null;
					return;
				case 11:
					if (6 <= b)
					{
						num = 4;
						break;
					}
					goto IL_08c9;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 47;
						break;
					}
					goto IL_02af;
				case 15:
					if (value != null)
					{
						goto IL_08fa;
					}
					goto IL_0906;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 1;
						break;
					}
					goto IL_02af;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_02af;
				case 29:
					value._ID = iD;
					goto IL_06e6;
				case 43:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0332;
				case 14:
					if (3 <= b)
					{
						num = 41;
						break;
					}
					goto IL_083a;
				case 13:
					if ((1) <= b)
					{
						num = 3;
						break;
					}
					goto IL_044c;
				case 8:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 0;
						break;
					}
					goto IL_02af;
				case 19:
					value._name = text;
					goto IL_0878;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_02af;
				case 30:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_02af;
				case 17:
					num = ((b > b2) ? 24 : 51);
					break;
				case 54:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_02af;
				case 35:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 55;
						break;
					}
					goto IL_082e;
				case 39:
					if (6 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0862;
				case 55:
					value._tag = text2;
					goto IL_082e;
				case 48:
					value._ID = iD;
					goto IL_0458;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 16;
						break;
					}
					goto IL_02af;
				case 27:
					if (3 <= b)
					{
						num = 26;
						break;
					}
					goto IL_05a9;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 25;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 32;
					break;
				case 49:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0878;
				case 9:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_08fa;
				case 41:
					value._grouptag = grouptag;
					goto IL_083a;
				case 46:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 34;
						break;
					}
					goto IL_031a;
				case 7:
					value.nodeIndex = num2;
					return;
				case 12:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0332;
				case 10:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 44;
						break;
					}
					goto IL_02af;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TG_OnTokenModifyEvent)), ((b2)), ((b)));
					return;
				case 36:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_02af;
				case 44:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 50;
						break;
					}
					goto IL_02af;
				case 5:
					value._UID = uID;
					goto IL_091d;
				case 28:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_06ff;
				case 52:
					num = ((value != null) ? 9 : 37);
					break;
				case 20:
					if (7 <= b)
					{
						num = 2;
						break;
					}
					return;
				case 38:
					value._inputPortValues = inputPortValues;
					goto IL_0862;
				case 6:
					if (7 <= b)
					{
						num = 7;
						break;
					}
					return;
				case 4:
					value._inputPortValues = inputPortValues;
					goto IL_08c9;
				case 3:
					{
						value._UID = uID;
						goto IL_044c;
					}
					IL_08fa:
					num = 33;
					break;
					IL_031a:
					num = 45;
					break;
					IL_08c9:
					num = 6;
					break;
					IL_091d:
					num = 28;
					break;
					IL_06ff:
					num = 27;
					break;
					IL_0906:
					num = 18;
					break;
					IL_0458:
					num = 39;
					break;
					IL_0862:
					num = 20;
					break;
					IL_082e:
					num = 22;
					break;
					IL_06e6:
					num = 11;
					break;
					IL_0878:
					num = 14;
					break;
					IL_05a9:
					num = 35;
					break;
					IL_044c:
					num = 49;
					break;
					IL_02af:
					num = 15;
					break;
					IL_083a:
					num = 46;
					break;
					IL_0332:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 42 : 31);
						break;
					}
					goto IL_02af;
				}
			}
		}
	}
}
