namespace VGame.Battle.Model
{
	[Name("事件触发PreTokenModify", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Events/Graph")]
	[MemoryPackable(GenerateType.Object)]
	public class TG_PreTokenModifyEvent : EventNode, IMemoryPackable<TG_PreTokenModifyEvent>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TG_PreTokenModifyEventFormatter : MemoryPackFormatter<TG_PreTokenModifyEvent>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_PreTokenModifyEvent value)
			{
				TG_PreTokenModifyEvent.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TG_PreTokenModifyEvent value)
			{
				TG_PreTokenModifyEvent.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<Entity> target;

		public ValueInput<int> totalTimes;

		public ValueInput<FP> TriggerTimeInterval;

		public FP TriggeredTimestamp;

		public int triggeredTimes;

		[NonSerialized]
		public FlowOutput exec;

		public Evt_PreTokenModify evtObj;

		[NonSerialized]
		public int fireDepth;

		static TG_PreTokenModifyEvent()
		{
			TG_PreTokenModifyEvent.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2461_default;
			__obf_state_2461_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_PreTokenModifyEvent[]>)(new ArrayFormatter<TG_PreTokenModifyEvent>()));
				goto IL_007f;
			__obf_state_2461_0:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2461_2;
				}
				return;
			__obf_state_2461_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2461_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_PreTokenModifyEvent>)(new TG_PreTokenModifyEventFormatter()));
				goto IL_0077;
			__obf_state_2461_4:
				if (!MemoryPackFormatterProvider.IsRegistered<TG_PreTokenModifyEvent[]>())
				{
					goto __obf_state_2461_3;
				}
				goto IL_007f;
			__obf_state_2461_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TG_PreTokenModifyEvent>())
					{
						goto __obf_state_2461_1;
					}
					goto IL_0077;
				}
			IL_007f:
				goto __obf_state_2461_0;
			IL_0077:
				goto __obf_state_2461_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_PreTokenModifyEvent? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TG_PreTokenModifyEvent? value)
		{
			int num = 36;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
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
				case 40:
					if ((1) <= b)
					{
						num = 28;
						break;
					}
					goto IL_04ea;
				case 21:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_04ac;
				case 37:
					value.nodeIndex = num2;
					return;
				case 35:
					if (5 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0763;
				case 24:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 3;
						break;
					}
					goto IL_0867;
				case 13:
					num = ((value != null) ? 21 : 52);
					break;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0867;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 44;
					}
					else
					{
						num = 22;
					}
					break;
				case 1:
					if ((1) <= b)
					{
						num = 54;
						break;
					}
					goto IL_04c4;
				case 53:
					value._tag = text2;
					goto IL_0490;
				case 2:
					value._name = text;
					goto IL_08b0;
				case 7:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TG_PreTokenModifyEvent)), ((b2)), ((b)));
					return;
				case 19:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 53;
						break;
					}
					goto IL_0490;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 20;
						break;
					}
					goto IL_0867;
				case 51:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 26;
						break;
					}
					goto IL_0867;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0867;
				case 26:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 32;
						break;
					}
					goto IL_0867;
				case 25:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 0:
					value.nodeIndex = num2;
					return;
				case 41:
					value._inputPortValues = inputPortValues;
					goto IL_03d0;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 30;
						break;
					}
					goto IL_0867;
				case 43:
					num = ((b <= b2) ? 13 : 7);
					break;
				case 38:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0927;
				case 29:
					if (5 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0817;
				case 54:
					value._UID = uID;
					goto IL_04c4;
				case 28:
					value._UID = uID;
					goto IL_04ea;
				case 48:
					if (6 <= b)
					{
						num = 41;
						break;
					}
					goto IL_03d0;
				case 17:
					if (7 <= b)
					{
						num = 0;
						break;
					}
					return;
				case 12:
					value._grouptag = grouptag;
					goto IL_0221;
				case 16:
					value._tag = text2;
					goto IL_08a4;
				case 42:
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
					goto IL_0673;
				case 4:
					if (7 <= b)
					{
						num = 37;
						break;
					}
					return;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 45;
						break;
					}
					goto IL_0867;
				case 15:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 24;
						break;
					}
					goto IL_0867;
				case 5:
					if (2 <= b)
					{
						num = 2;
						break;
					}
					goto IL_08b0;
				case 55:
					value._name = text;
					goto IL_0279;
				case 50:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_02ce;
				case 14:
					if (6 <= b)
					{
						num = 8;
						break;
					}
					goto IL_01a6;
				case 23:
					value._grouptag = grouptag;
					goto IL_0927;
				case 34:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 27;
						break;
					}
					goto IL_0867;
				case 6:
					value = new TG_PreTokenModifyEvent();
					num = ((!MemoryPackSerializer.release) ? 40 : 1);
					break;
				case 11:
					num = ((value != null) ? 42 : 50);
					break;
				case 44:
					b2 = (byte)num3;
					num = ((b != b2) ? 43 : 11);
					break;
				case 22:
					value = null;
					return;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 31;
						break;
					}
					goto IL_0867;
				case 47:
					value._ID = iD;
					goto IL_0763;
				case 18:
					if (2 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0279;
				case 49:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 46;
						break;
					}
					goto IL_0867;
				case 46:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 51;
						break;
					}
					goto IL_0867;
				case 39:
					if (4 <= b)
					{
						num = 16;
						break;
					}
					goto IL_08a4;
				case 27:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 15;
						break;
					}
					goto IL_0867;
				case 33:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0221;
				case 8:
					value._inputPortValues = inputPortValues;
					goto IL_01a6;
				case 52:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_04ac;
				case 9:
					value._ID = iD;
					goto IL_0817;
				case 10:
					{
						if (value == null)
						{
							goto IL_02ce;
						}
						goto IL_0673;
					}
					IL_04ac:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 49 : 34);
						break;
					}
					goto IL_0867;
					IL_0867:
					num = 10;
					break;
					IL_08b0:
					num = 33;
					break;
					IL_01a6:
					num = 17;
					break;
					IL_02ce:
					num = 6;
					break;
					IL_0279:
					num = 38;
					break;
					IL_0490:
					num = 35;
					break;
					IL_04c4:
					num = 18;
					break;
					IL_0673:
					num = 25;
					break;
					IL_08a4:
					num = 29;
					break;
					IL_0221:
					num = 39;
					break;
					IL_04ea:
					num = 5;
					break;
					IL_0817:
					num = 48;
					break;
					IL_0927:
					num = 19;
					break;
					IL_0763:
					num = 14;
					break;
					IL_03d0:
					num = 4;
					break;
				}
			}
		}
	}
}
