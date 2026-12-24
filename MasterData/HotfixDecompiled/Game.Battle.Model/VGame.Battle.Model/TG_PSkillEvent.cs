namespace VGame.Battle.Model
{
	[Name("被动技事件触发", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Events/Graph")]
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	public class TG_PSkillEvent : EventNode, IMemoryPackable<TG_PSkillEvent>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TG_PSkillEventFormatter : MemoryPackFormatter<TG_PSkillEvent>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_PSkillEvent value)
			{
				TG_PSkillEvent.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TG_PSkillEvent value)
			{
				TG_PSkillEvent.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<List<cfg.passive.EPSkillEventTag>> tags;

		public ValueInput<bool> bTriggerInBackUp;

		[NonSerialized]
		public FlowOutput exec;

		[NonSerialized]
		public EPSkillSlotType SlotType;

		[NonSerialized]
		public IUniAgent EventOwner;

		[NonSerialized]
		public int SkillId;

		[NonSerialized]
		public int SkillLevel;

		static TG_PSkillEvent()
		{
			TG_PSkillEvent.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2420_default;
			__obf_state_2420_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2420_1;
				}
				return;
			__obf_state_2420_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_PSkillEvent>)(new TG_PSkillEventFormatter()));
				goto IL_0073;
			__obf_state_2420_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TG_PSkillEvent>())
				{
					goto __obf_state_2420_0;
				}
				goto IL_0073;
			__obf_state_2420_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2420_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_PSkillEvent[]>)(new ArrayFormatter<TG_PSkillEvent>()));
				goto IL_006b;
			__obf_state_2420_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TG_PSkillEvent[]>())
					{
						goto __obf_state_2420_5;
					}
					goto IL_006b;
				}
			IL_0073:
				goto __obf_state_2420_4;
			IL_006b:
				goto __obf_state_2420_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_PSkillEvent? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TG_PSkillEvent? value)
		{
			int num = 33;
			int iD = default;
			byte b = default;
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
				case 10:
					value._ID = iD;
					goto IL_020d;
				case 41:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 37;
						break;
					}
					goto IL_062d;
				case 51:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0529;
				case 44:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 31;
						break;
					}
					goto IL_062d;
				case 40:
					if (4 <= b)
					{
						num = 15;
						break;
					}
					goto IL_087a;
				case 25:
					num = ((value == null) ? 51 : 4);
					break;
				case 30:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TG_PSkillEvent)), ((b2)), ((b)));
					return;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_062d;
				case 42:
					if (7 <= b)
					{
						num = 54;
						break;
					}
					return;
				case 9:
					value._name = text2;
					goto IL_0494;
				case 55:
					value = null;
					return;
				case 34:
					if (5 <= b)
					{
						num = 10;
						break;
					}
					goto IL_020d;
				case 17:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 6;
						break;
					}
					goto IL_062d;
				case 20:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 7;
						break;
					}
					goto IL_062d;
				case 32:
					value = new TG_PSkillEvent();
					num = (MemoryPackSerializer.release ? 43 : 11);
					break;
				case 14:
					value._name = text2;
					goto IL_06d4;
				case 22:
					num = ((b <= b2) ? 49 : 30);
					break;
				case 2:
					if (4 <= b)
					{
						num = 18;
						break;
					}
					goto IL_055b;
				case 21:
					value._UID = uID;
					goto IL_059c;
				case 26:
					value.nodeIndex = num2;
					return;
				case 18:
					value._tag = text;
					goto IL_055b;
				case 43:
					if ((1) <= b)
					{
						num = 19;
						break;
					}
					goto IL_093f;
				case 31:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_062d;
				case 15:
					value._tag = text;
					goto IL_087a;
				case 11:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 21;
						break;
					}
					goto IL_059c;
				case 13:
					b2 = (byte)num3;
					num = ((b == b2) ? 25 : 22);
					break;
				case 24:
					if (6 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0766;
				case 5:
					if (5 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0772;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 13;
					}
					else
					{
						num = 55;
					}
					break;
				case 19:
					value._UID = uID;
					goto IL_093f;
				case 53:
					if (value == null)
					{
						goto IL_0529;
					}
					goto IL_06e0;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_062d;
				case 46:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_03af;
				case 16:
					if (3 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0412;
				case 36:
					if (7 <= b)
					{
						num = 26;
						break;
					}
					return;
				case 12:
					value._grouptag = grouptag;
					goto IL_0706;
				case 52:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_03af;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 35;
						break;
					}
					goto IL_062d;
				case 23:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0706;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 3;
						break;
					}
					goto IL_062d;
				case 6:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 20;
						break;
					}
					goto IL_062d;
				case 27:
					if (6 <= b)
					{
						num = 1;
						break;
					}
					goto IL_02dd;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 48;
						break;
					}
					goto IL_062d;
				case 28:
					value._inputPortValues = inputPortValues;
					goto IL_0766;
				case 1:
					value._inputPortValues = inputPortValues;
					goto IL_02dd;
				case 29:
					value._ID = iD;
					goto IL_0772;
				case 45:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 8:
					if (2 <= b)
					{
						num = 14;
						break;
					}
					goto IL_06d4;
				case 49:
					num = ((value == null) ? 52 : 46);
					break;
				case 39:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0494;
				case 4:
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
					goto IL_06e0;
				case 50:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 17;
						break;
					}
					goto IL_062d;
				case 54:
					value.nodeIndex = num2;
					return;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 47;
						break;
					}
					goto IL_062d;
				case 0:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 41;
						break;
					}
					goto IL_062d;
				case 38:
					{
						value._grouptag = grouptag;
						goto IL_0412;
					}
					IL_093f:
					num = 8;
					break;
					IL_059c:
					num = 39;
					break;
					IL_055b:
					num = 34;
					break;
					IL_02dd:
					num = 42;
					break;
					IL_020d:
					num = 24;
					break;
					IL_06d4:
					num = 16;
					break;
					IL_0706:
					num = 40;
					break;
					IL_062d:
					num = 53;
					break;
					IL_0412:
					num = 2;
					break;
					IL_03af:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 50 : 44);
						break;
					}
					goto IL_062d;
					IL_087a:
					num = 5;
					break;
					IL_06e0:
					num = 45;
					break;
					IL_0772:
					num = 27;
					break;
					IL_0494:
					num = 23;
					break;
					IL_0766:
					num = 36;
					break;
					IL_0529:
					num = 32;
					break;
				}
			}
		}
	}
}
