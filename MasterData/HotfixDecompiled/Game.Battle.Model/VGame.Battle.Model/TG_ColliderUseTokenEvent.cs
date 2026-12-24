namespace VGame.Battle.Model
{
	[Name("事件触发ColliderUseToken", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Events/Graph")]
	[MemoryPackable(GenerateType.Object)]
	public class TG_ColliderUseTokenEvent : EventNode, IMemoryPackable<TG_ColliderUseTokenEvent>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TG_ColliderUseTokenEventFormatter : MemoryPackFormatter<TG_ColliderUseTokenEvent>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_ColliderUseTokenEvent value)
			{
				TG_ColliderUseTokenEvent.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TG_ColliderUseTokenEvent value)
			{
				TG_ColliderUseTokenEvent.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<Entity> target;

		public ValueInput<int> totalTimes;

		public ValueInput<FP> TriggerTimeInterval;

		public FP TriggeredTimestamp;

		public int triggeredTimes;

		[NonSerialized]
		public FlowOutput exec;

		public Evt_ColliderUseToken evtObj;

		[NonSerialized]
		public int fireDepth;

		static TG_ColliderUseTokenEvent()
		{
			TG_ColliderUseTokenEvent.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 1;
						continue;
					}
					return;
				case 5:
					if (!MemoryPackFormatterProvider.IsRegistered<TG_ColliderUseTokenEvent[]>())
					{
						num = 3;
						continue;
					}
					goto IL_004c;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<TG_ColliderUseTokenEvent>())
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_ColliderUseTokenEvent[]>)(new ArrayFormatter<TG_ColliderUseTokenEvent>()));
					goto IL_004c;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				case 2:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_ColliderUseTokenEvent>)(new TG_ColliderUseTokenEventFormatter()));
						break;
					}
					IL_004c:
					num = 0;
					continue;
				}
				num = 5;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_ColliderUseTokenEvent? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TG_ColliderUseTokenEvent? value)
		{
			int num = 37;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b = default;
			int num3 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_04ee;
				case 44:
					value._grouptag = grouptag;
					goto IL_03cf;
				case 50:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 48;
						break;
					}
					goto IL_0603;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 5;
					}
					else
					{
						num = 53;
					}
					break;
				case 2:
					if (6 <= b)
					{
						num = 55;
						break;
					}
					goto IL_065c;
				case 41:
					value._name = text;
					goto IL_069e;
				case 29:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 16;
						break;
					}
					goto IL_0603;
				case 54:
					num = ((value != null) ? 39 : 7);
					break;
				case 42:
					value._grouptag = grouptag;
					goto IL_0271;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0603;
				case 32:
					value.nodeIndex = num2;
					return;
				case 30:
					if (3 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0271;
				case 25:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 15;
						break;
					}
					goto IL_0603;
				case 48:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 25;
						break;
					}
					goto IL_0603;
				case 36:
					if (4 <= b)
					{
						num = 28;
						break;
					}
					goto IL_08c9;
				case 49:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_08d5;
				case 14:
					if (3 <= b)
					{
						num = 44;
						break;
					}
					goto IL_03cf;
				case 39:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_04ee;
				case 20:
					value._name = text;
					goto IL_02dd;
				case 55:
					value._inputPortValues = inputPortValues;
					goto IL_065c;
				case 4:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 29;
						break;
					}
					goto IL_0603;
				case 47:
					if ((1) <= b)
					{
						num = 46;
						break;
					}
					goto IL_0805;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 11;
						break;
					}
					goto IL_0603;
				case 9:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TG_ColliderUseTokenEvent)), ((b2)), ((b)));
					return;
				case 18:
					value._inputPortValues = inputPortValues;
					goto IL_01ac;
				case 40:
					value._ID = iD;
					goto IL_081d;
				case 1:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_02dd;
				case 27:
					if (7 <= b)
					{
						num = 12;
						break;
					}
					return;
				case 31:
					if (6 <= b)
					{
						num = 18;
						break;
					}
					goto IL_01ac;
				case 17:
					num = ((b <= b2) ? 54 : 9);
					break;
				case 23:
					if (4 <= b)
					{
						num = 0;
						break;
					}
					goto IL_03db;
				case 16:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 52;
						break;
					}
					goto IL_0603;
				case 24:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 33;
						break;
					}
					goto IL_0603;
				case 12:
					value.nodeIndex = num2;
					return;
				case 53:
					value = null;
					return;
				case 45:
					if ((1) <= b)
					{
						num = 34;
						break;
					}
					goto IL_04d2;
				case 19:
					num = ((value == null) ? 49 : 22);
					break;
				case 21:
					if (7 <= b)
					{
						num = 32;
						break;
					}
					return;
				case 0:
					value._tag = text2;
					goto IL_03db;
				case 46:
					value._UID = uID;
					goto IL_0805;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 3;
						break;
					}
					goto IL_0603;
				case 8:
					value = new TG_ColliderUseTokenEvent();
					num = ((!MemoryPackSerializer.release) ? 47 : 45);
					break;
				case 22:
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
					goto IL_024c;
				case 13:
					if (value != null)
					{
						goto IL_024c;
					}
					goto IL_08d5;
				case 6:
					if (2 <= b)
					{
						num = 41;
						break;
					}
					goto IL_069e;
				case 26:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0789;
				case 52:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 38;
						break;
					}
					goto IL_0603;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 51;
						break;
					}
					goto IL_0603;
				case 5:
					b2 = (byte)num3;
					num = ((b == b2) ? 19 : 17);
					break;
				case 34:
					value._UID = uID;
					goto IL_04d2;
				case 28:
					value._tag = text2;
					goto IL_08c9;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0603;
				case 10:
					if (5 <= b)
					{
						num = 40;
						break;
					}
					goto IL_081d;
				case 43:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 50;
						break;
					}
					goto IL_0603;
				case 35:
					{
						value._ID = iD;
						goto IL_0789;
					}
					IL_08d5:
					num = 8;
					break;
					IL_065c:
					num = 27;
					break;
					IL_0789:
					num = 2;
					break;
					IL_08c9:
					num = 10;
					break;
					IL_024c:
					num = 24;
					break;
					IL_0603:
					num = 13;
					break;
					IL_04d2:
					num = 1;
					break;
					IL_0271:
					num = 36;
					break;
					IL_03db:
					num = 26;
					break;
					IL_04ee:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 43 : 4);
						break;
					}
					goto IL_0603;
					IL_03cf:
					num = 23;
					break;
					IL_081d:
					num = 31;
					break;
					IL_01ac:
					num = 21;
					break;
					IL_069e:
					num = 30;
					break;
					IL_0805:
					num = 6;
					break;
					IL_02dd:
					num = 14;
					break;
				}
			}
		}
	}
}
