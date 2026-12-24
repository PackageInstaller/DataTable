namespace VGame.Battle.Model
{
	[Name("事件触发TokenActive", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Events/Graph")]
	[MemoryPackable(GenerateType.Object)]
	public class TG_TokenActiveEvent : EventNode, IMemoryPackable<TG_TokenActiveEvent>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TG_TokenActiveEventFormatter : MemoryPackFormatter<TG_TokenActiveEvent>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_TokenActiveEvent value)
			{
				TG_TokenActiveEvent.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TG_TokenActiveEvent value)
			{
				TG_TokenActiveEvent.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<Entity> target;

		public ValueInput<int> totalTimes;

		public ValueInput<FP> TriggerTimeInterval;

		public FP TriggeredTimestamp;

		public int triggeredTimes;

		[NonSerialized]
		public FlowOutput exec;

		public Evt_TokenActive evtObj;

		[NonSerialized]
		public int fireDepth;

		static TG_TokenActiveEvent()
		{
			TG_TokenActiveEvent.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2463_default;
			__obf_state_2463_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2463_4;
				}
				return;
			__obf_state_2463_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TG_TokenActiveEvent>())
				{
					goto __obf_state_2463_0;
				}
				goto IL_0063;
			__obf_state_2463_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2463_3:
				if (!MemoryPackFormatterProvider.IsRegistered<TG_TokenActiveEvent[]>())
				{
					goto __obf_state_2463_5;
				}
				goto IL_0026;
			__obf_state_2463_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_TokenActiveEvent[]>)(new ArrayFormatter<TG_TokenActiveEvent>()));
				goto IL_0026;
			__obf_state_2463_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_TokenActiveEvent>)(new TG_TokenActiveEventFormatter()));
					goto IL_0063;
				}
			IL_0063:
				goto __obf_state_2463_3;
			IL_0026:
				goto __obf_state_2463_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_TokenActiveEvent? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TG_TokenActiveEvent? value)
		{
			int num = 32;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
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
				case 30:
					if (3 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0142;
				case 38:
					if ((1) <= b)
					{
						num = 29;
						break;
					}
					goto IL_05ee;
				case 1:
					value._inputPortValues = inputPortValues;
					goto IL_0303;
				case 46:
					if (4 <= b)
					{
						num = 6;
						break;
					}
					goto IL_04ec;
				case 17:
					if (7 <= b)
					{
						num = 18;
						break;
					}
					return;
				case 36:
					if (6 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0892;
				case 25:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0637;
				case 0:
					value._name = text2;
					goto IL_052d;
				case 12:
					num = ((b > b2) ? 21 : 53);
					break;
				case 39:
					value._name = text2;
					goto IL_0166;
				case 33:
					if (3 <= b)
					{
						num = 50;
						break;
					}
					goto IL_04bd;
				case 41:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 43;
						break;
					}
					goto IL_0942;
				case 35:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 4;
						break;
					}
					goto IL_0942;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0942;
				case 24:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0118;
				case 6:
					value._tag = text;
					goto IL_04ec;
				case 51:
					value._ID = iD;
					goto IL_04b1;
				case 5:
					value._tag = text;
					goto IL_02f7;
				case 10:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 35;
						break;
					}
					goto IL_0942;
				case 22:
					if (5 <= b)
					{
						num = 48;
						break;
					}
					goto IL_015a;
				case 9:
					if (7 <= b)
					{
						num = 7;
						break;
					}
					return;
				case 31:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 29:
					value._UID = uID;
					goto IL_05ee;
				case 34:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 14;
						break;
					}
					goto IL_0942;
				case 28:
					value._UID = uID;
					goto IL_014e;
				case 53:
					num = ((value == null) ? 37 : 24);
					break;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 27;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 19;
					break;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 11;
						break;
					}
					goto IL_0942;
				case 48:
					value._ID = iD;
					goto IL_015a;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 3;
						break;
					}
					goto IL_0942;
				case 4:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 45;
						break;
					}
					goto IL_0942;
				case 13:
					num = ((value == null) ? 25 : 49);
					break;
				case 42:
					if (2 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0166;
				case 50:
					value._grouptag = grouptag;
					goto IL_04bd;
				case 43:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 52;
						break;
					}
					goto IL_0942;
				case 47:
					if (value == null)
					{
						goto IL_0637;
					}
					goto IL_074b;
				case 2:
					value._inputPortValues = inputPortValues;
					goto IL_0892;
				case 26:
					if (6 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0303;
				case 16:
					if ((1) <= b)
					{
						num = 28;
						break;
					}
					goto IL_014e;
				case 7:
					value.nodeIndex = num2;
					return;
				case 54:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 5;
						break;
					}
					goto IL_02f7;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 23;
						break;
					}
					goto IL_0942;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 55;
						break;
					}
					goto IL_0942;
				case 15:
					if (5 <= b)
					{
						num = 51;
						break;
					}
					goto IL_04b1;
				case 19:
					b2 = (byte)num3;
					num = ((b != b2) ? 12 : 13);
					break;
				case 20:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_052d;
				case 37:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_0118;
				case 49:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_074b;
				case 8:
					value = new TG_TokenActiveEvent();
					num = ((!MemoryPackSerializer.release) ? 16 : 38);
					break;
				case 27:
					value = null;
					return;
				case 18:
					value.nodeIndex = num2;
					return;
				case 44:
					value._grouptag = grouptag;
					goto IL_0142;
				case 52:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 34;
						break;
					}
					goto IL_0942;
				case 21:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TG_TokenActiveEvent)), ((b2)), ((b)));
					return;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0942;
				case 40:
					{
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != (1))
						{
							num = 10;
							break;
						}
						goto IL_0942;
					}
					IL_02f7:
					num = 22;
					break;
					IL_04b1:
					num = 36;
					break;
					IL_0118:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 40 : 41);
						break;
					}
					goto IL_0942;
					IL_05ee:
					num = 20;
					break;
					IL_074b:
					num = 31;
					break;
					IL_04ec:
					num = 15;
					break;
					IL_0942:
					num = 47;
					break;
					IL_04bd:
					num = 54;
					break;
					IL_0166:
					num = 30;
					break;
					IL_0303:
					num = 17;
					break;
					IL_052d:
					num = 33;
					break;
					IL_014e:
					num = 42;
					break;
					IL_0637:
					num = 8;
					break;
					IL_0142:
					num = 46;
					break;
					IL_015a:
					num = 26;
					break;
					IL_0892:
					num = 9;
					break;
				}
			}
		}
	}
}
