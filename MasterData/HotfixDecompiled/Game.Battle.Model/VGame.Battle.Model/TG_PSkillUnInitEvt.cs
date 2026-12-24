namespace VGame.Battle.Model
{
	[Name("被动技反初始化", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Events/Graph")]
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	public class TG_PSkillUnInitEvt : EventNode, IMemoryPackable<TG_PSkillUnInitEvt>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TG_PSkillUnInitEvtFormatter : MemoryPackFormatter<TG_PSkillUnInitEvt>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_PSkillUnInitEvt value)
			{
				TG_PSkillUnInitEvt.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TG_PSkillUnInitEvt value)
			{
				TG_PSkillUnInitEvt.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput exec;

		static TG_PSkillUnInitEvt()
		{
			TG_PSkillUnInitEvt.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2458_default;
			__obf_state_2458_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TG_PSkillUnInitEvt>())
				{
					goto __obf_state_2458_5;
				}
				goto IL_004c;
			__obf_state_2458_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_PSkillUnInitEvt>)(new TG_PSkillUnInitEvtFormatter()));
				goto IL_004c;
			__obf_state_2458_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_PSkillUnInitEvt[]>)(new ArrayFormatter<TG_PSkillUnInitEvt>()));
				goto IL_0054;
			__obf_state_2458_4:
				if (!MemoryPackFormatterProvider.IsRegistered<TG_PSkillUnInitEvt[]>())
				{
					goto __obf_state_2458_2;
				}
				goto IL_0054;
			__obf_state_2458_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2458_0;
				}
				return;
			__obf_state_2458_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_004c:
				goto __obf_state_2458_4;
			IL_0054:
				goto __obf_state_2458_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_PSkillUnInitEvt? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TG_PSkillUnInitEvt? value)
		{
			int num = 42;
			int iD = default;
			byte b = default;
			int num2 = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 11;
						break;
					}
					goto IL_05a1;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_05a1;
				case 40:
					value._name = text2;
					goto IL_0505;
				case 34:
					value._name = text2;
					goto IL_0348;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 25;
						break;
					}
					goto IL_05a1;
				case 23:
					value._grouptag = grouptag;
					goto IL_0918;
				case 4:
					num = ((value == null) ? 27 : 20);
					break;
				case 51:
					value._UID = uID;
					goto IL_067a;
				case 38:
					value = null;
					return;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 5;
						break;
					}
					goto IL_05a1;
				case 48:
					if (5 <= b)
					{
						num = 45;
						break;
					}
					goto IL_08a6;
				case 26:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 51;
						break;
					}
					goto IL_067a;
				case 16:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 47;
						break;
					}
					goto IL_05a1;
				case 35:
					value._ID = iD;
					goto IL_02cf;
				case 8:
					value._UID = uID;
					goto IL_064a;
				case 55:
					if (2 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0348;
				case 37:
					value._tag = text;
					goto IL_089a;
				case 22:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0918;
				case 7:
					value = new TG_PSkillUnInitEvt();
					num = (MemoryPackSerializer.release ? 0 : 26);
					break;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 29;
						break;
					}
					goto IL_05a1;
				case 2:
					value._grouptag = grouptag;
					goto IL_0139;
				case 47:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 31;
						break;
					}
					goto IL_05a1;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 38;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 54;
					break;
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
					goto IL_05d7;
				case 39:
					value.nodeIndex = num2;
					return;
				case 50:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_02cf;
				case 46:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 17;
						break;
					}
					goto IL_05a1;
				case 10:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TG_PSkillUnInitEvt)), ((b2)), ((b)));
					return;
				case 45:
					value._ID = iD;
					goto IL_08a6;
				case 15:
					if (7 <= b)
					{
						num = 13;
						break;
					}
					return;
				case 28:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 16;
						break;
					}
					goto IL_05a1;
				case 27:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_08b2;
				case 54:
					b2 = (byte)num3;
					num = ((b == b2) ? 44 : 19);
					break;
				case 14:
					if (4 <= b)
					{
						num = 37;
						break;
					}
					goto IL_089a;
				case 13:
					value.nodeIndex = num2;
					return;
				case 41:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 32;
						break;
					}
					goto IL_05a1;
				case 36:
					if (4 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0493;
				case 12:
					value._inputPortValues = inputPortValues;
					goto IL_029c;
				case 18:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 6:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0505;
				case 33:
					if (6 <= b)
					{
						num = 30;
						break;
					}
					goto IL_06d3;
				case 1:
					if (7 <= b)
					{
						num = 39;
						break;
					}
					return;
				case 43:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 46;
						break;
					}
					goto IL_05a1;
				case 30:
					value._inputPortValues = inputPortValues;
					goto IL_06d3;
				case 44:
					num = ((value == null) ? 3 : 49);
					break;
				case 0:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 8;
						break;
					}
					goto IL_064a;
				case 52:
					if (3 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0139;
				case 3:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0145;
				case 17:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 41;
						break;
					}
					goto IL_05a1;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_05a1;
				case 53:
					if (6 <= b)
					{
						num = 12;
						break;
					}
					goto IL_029c;
				case 20:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_08b2;
				case 21:
					if (value == null)
					{
						goto IL_0145;
					}
					goto IL_05d7;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 28;
						break;
					}
					goto IL_05a1;
				case 24:
					value._tag = text;
					goto IL_0493;
				case 19:
					{
						num = ((b > b2) ? 10 : 4);
						break;
					}
					IL_0139:
					num = 36;
					break;
					IL_0145:
					num = 7;
					break;
					IL_0918:
					num = 14;
					break;
					IL_089a:
					num = 48;
					break;
					IL_06d3:
					num = 15;
					break;
					IL_05a1:
					num = 21;
					break;
					IL_029c:
					num = 1;
					break;
					IL_0493:
					num = 50;
					break;
					IL_064a:
					num = 55;
					break;
					IL_02cf:
					num = 33;
					break;
					IL_08b2:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 43 : 9);
						break;
					}
					goto IL_05a1;
					IL_0348:
					num = 22;
					break;
					IL_08a6:
					num = 53;
					break;
					IL_05d7:
					num = 18;
					break;
					IL_0505:
					num = 52;
					break;
					IL_067a:
					num = 6;
					break;
				}
			}
		}
	}
}
