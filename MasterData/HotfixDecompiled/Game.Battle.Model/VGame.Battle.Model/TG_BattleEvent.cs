namespace VGame.Battle.Model
{
	[Name("监听BattlePoint触发", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Events/Graph")]
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	[HasRefreshButton]
	public class TG_BattleEvent : EventNode, IMemoryPackable<TG_BattleEvent>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TG_BattleEventFormatter : MemoryPackFormatter<TG_BattleEvent>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_BattleEvent value)
			{
				TG_BattleEvent.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TG_BattleEvent value)
			{
				TG_BattleEvent.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("as")]
		[MemoryPackOrder(0)]
		public bool asStartNode = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public FlowInput start;

		public FlowInput stop;

		public FlowInput reset;

		public FlowInput reStart;

		public ValueInput<List<cfg.battle_point_event.EBPTag>> tags;

		public ValueInput<ETriggerTarget> target;

		public ValueInput<bool> bTriggerInBackUp;

		public ValueInput<bool> bListenOtherMember;

		public ValueInput<int> limitTime;

		[NonSerialized]
		public bool bStart = (byte)(1) != 0;

		[NonSerialized]
		public int triggerTime;

		[NonSerialized]
		public FlowOutput exec;

		[NonSerialized]
		public IUniAgent EventOwner;

		static TG_BattleEvent()
		{
			TG_BattleEvent.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2451_default;
			__obf_state_2451_5:
				if (!MemoryPackFormatterProvider.IsRegistered<TG_BattleEvent[]>())
				{
					goto __obf_state_2451_2;
				}
				goto IL_003c;
			__obf_state_2451_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2451_1;
				}
				return;
			__obf_state_2451_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2451_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_BattleEvent[]>)(new ArrayFormatter<TG_BattleEvent>()));
				goto IL_003c;
			__obf_state_2451_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_BattleEvent>)(new TG_BattleEventFormatter()));
				goto IL_0074;
			__obf_state_2451_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TG_BattleEvent>())
					{
						goto __obf_state_2451_4;
					}
					goto IL_0074;
				}
			IL_0074:
				goto __obf_state_2451_5;
			IL_003c:
				goto __obf_state_2451_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_BattleEvent? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.asStartNode, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TG_BattleEvent? value)
		{
			int num = 15;
			byte b = default;
			int num2 = default;
			bool flag = default;
			int iD = default;
			byte b2 = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 52:
					if (6 <= b)
					{
						num = 40;
						break;
					}
					goto IL_03f8;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_0881;
				case 49:
					value.asStartNode = flag;
					goto IL_093c;
				case 6:
					value._ID = iD;
					goto IL_056a;
				case 57:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_05d8;
				case 60:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 53;
						break;
					}
					goto IL_0881;
				case 50:
					num = ((b <= b2) ? 41 : 33);
					break;
				case 0:
					value._UID = uID;
					goto IL_0195;
				case 32:
					if (2 <= b)
					{
						num = 28;
						break;
					}
					goto IL_016d;
				case 3:
					value = null;
					return;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 25;
						break;
					}
					goto IL_0881;
				case 55:
					if (4 <= b)
					{
						num = 8;
						break;
					}
					goto IL_03ec;
				case 11:
					value._grouptag = grouptag;
					goto IL_067e;
				case 58:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 60;
						break;
					}
					goto IL_0881;
				case 37:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.asStartNode;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_07d2;
				case 39:
					if (5 <= b)
					{
						num = 59;
						break;
					}
					goto IL_034d;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 18;
						break;
					}
					goto IL_0881;
				case 10:
					if (value == null)
					{
						goto IL_03af;
					}
					goto IL_07d2;
				case 41:
					num = ((value != null) ? 42 : 17);
					break;
				case 28:
					value._name = text;
					goto IL_016d;
				case 30:
					if (7 <= b)
					{
						num = 49;
						break;
					}
					goto IL_093c;
				case 16:
					value.asStartNode = flag;
					goto IL_0a26;
				case 8:
					value._tag = text2;
					goto IL_03ec;
				case 24:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out flag, out num2);
					goto IL_03af;
				case 13:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 21;
						break;
					}
					goto IL_0881;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 3;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 8 : 8);
					num = 4;
					break;
				case 38:
					value = new TG_BattleEvent();
					num = (MemoryPackSerializer.release ? 2 : 45);
					break;
				case 17:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = 0;
					goto IL_0860;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 19;
						break;
					}
					goto IL_0881;
				case 59:
					value._ID = iD;
					goto IL_034d;
				case 53:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 27;
						break;
					}
					goto IL_0881;
				case 56:
					if (7 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0a26;
				case 29:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 13;
						break;
					}
					goto IL_0881;
				case 4:
					b2 = (byte)num3;
					num = ((b != b2) ? 50 : 22);
					break;
				case 14:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.asStartNode = flag;
					value.nodeIndex = num2;
					return;
				case 46:
					value.nodeIndex = num2;
					return;
				case 42:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					flag = value.asStartNode;
					num2 = value.nodeIndex;
					goto IL_0860;
				case 20:
					value._inputPortValues = inputPortValues;
					goto IL_01c5;
				case 48:
					value.nodeIndex = num2;
					return;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 61;
						break;
					}
					goto IL_0881;
				case 54:
					if (8 <= b)
					{
						num = 48;
						break;
					}
					return;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 36;
						break;
					}
					goto IL_0881;
				case 43:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 58;
						break;
					}
					goto IL_0881;
				case 7:
					if (3 <= b)
					{
						num = 11;
						break;
					}
					goto IL_067e;
				case 31:
					if (3 <= b)
					{
						num = 34;
						break;
					}
					goto IL_071e;
				case 34:
					value._grouptag = grouptag;
					goto IL_071e;
				case 5:
					value._name = text;
					goto IL_05d8;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
					}
					goto IL_0881;
				case 23:
					value._UID = uID;
					goto IL_0600;
				case 26:
					if (4 <= b)
					{
						num = 44;
						break;
					}
					goto IL_01a1;
				case 44:
					value._tag = text2;
					goto IL_01a1;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 7)
					{
						num = 35;
						break;
					}
					goto IL_0881;
				case 1:
					if (5 <= b)
					{
						num = 6;
						break;
					}
					goto IL_056a;
				case 2:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_0600;
				case 33:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TG_BattleEvent)), ((b2)), ((b)));
					return;
				case 36:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 29;
						break;
					}
					goto IL_0881;
				case 47:
					if (6 <= b)
					{
						num = 20;
						break;
					}
					goto IL_01c5;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 51;
						break;
					}
					goto IL_0881;
				case 22:
					num = ((value == null) ? 24 : 37);
					break;
				case 45:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 0;
						break;
					}
					goto IL_0195;
				case 12:
					if (8 <= b)
					{
						num = 46;
						break;
					}
					return;
				case 40:
					{
						value._inputPortValues = inputPortValues;
						goto IL_03f8;
					}
					IL_0a26:
					num = 54;
					break;
					IL_03af:
					num = 38;
					break;
					IL_03f8:
					num = 56;
					break;
					IL_01a1:
					num = 1;
					break;
					IL_0600:
					num = 57;
					break;
					IL_071e:
					num = 26;
					break;
					IL_05d8:
					num = 31;
					break;
					IL_034d:
					num = 52;
					break;
					IL_07d2:
					num = 14;
					break;
					IL_01c5:
					num = 30;
					break;
					IL_067e:
					num = 55;
					break;
					IL_056a:
					num = 47;
					break;
					IL_03ec:
					num = 39;
					break;
					IL_0860:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 9 : 43);
						break;
					}
					goto IL_0881;
					IL_093c:
					num = 12;
					break;
					IL_016d:
					num = 7;
					break;
					IL_0195:
					num = 32;
					break;
					IL_0881:
					num = 10;
					break;
				}
			}
		}
	}
}
