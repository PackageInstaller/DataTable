namespace VGame.Battle.Model
{
	[Name("被动技初始化", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Events/Graph")]
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	public class TG_PSkillInitEvt : EventNode, IMemoryPackable<TG_PSkillInitEvt>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TG_PSkillInitEvtFormatter : MemoryPackFormatter<TG_PSkillInitEvt>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_PSkillInitEvt value)
			{
				TG_PSkillInitEvt.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TG_PSkillInitEvt value)
			{
				TG_PSkillInitEvt.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput exec;

		static TG_PSkillInitEvt()
		{
			TG_PSkillInitEvt.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2457_default;
			__obf_state_2457_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_PSkillInitEvt[]>)(new ArrayFormatter<TG_PSkillInitEvt>()));
				goto IL_008a;
			__obf_state_2457_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2457_0;
				}
				return;
			__obf_state_2457_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TG_PSkillInitEvt>)(new TG_PSkillInitEvtFormatter()));
				goto IL_00b1;
			__obf_state_2457_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TG_PSkillInitEvt>())
				{
					goto __obf_state_2457_2;
				}
				goto IL_00b1;
			__obf_state_2457_1:
				if (!MemoryPackFormatterProvider.IsRegistered<TG_PSkillInitEvt[]>())
				{
					goto __obf_state_2457_4;
				}
				goto IL_008a;
			__obf_state_2457_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_008a:
				goto __obf_state_2457_3;
			IL_00b1:
				goto __obf_state_2457_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TG_PSkillInitEvt? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TG_PSkillInitEvt? value)
		{
			int num = 37;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					value._UID = uID;
					goto IL_058e;
				case 48:
					value = new TG_PSkillInitEvt();
					num = ((!MemoryPackSerializer.release) ? 25 : 39);
					break;
				case 27:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 21:
					value._UID = uID;
					goto IL_05dd;
				case 18:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_08b8;
				case 31:
					value.nodeIndex = num2;
					return;
				case 34:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_04f9;
				case 43:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 36;
						break;
					}
					goto IL_06e8;
				case 14:
					value._inputPortValues = inputPortValues;
					goto IL_0278;
				case 10:
					if (5 <= b)
					{
						num = 5;
						break;
					}
					goto IL_08f1;
				case 5:
					value._ID = iD;
					goto IL_08f1;
				case 20:
					if (2 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0540;
				case 22:
					value.nodeIndex = num2;
					return;
				case 32:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 43;
						break;
					}
					goto IL_06e8;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 49;
						break;
					}
					goto IL_06e8;
				case 36:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 38;
						break;
					}
					goto IL_06e8;
				case 0:
					if (4 <= b)
					{
						num = 52;
						break;
					}
					goto IL_07fd;
				case 17:
					value._inputPortValues = inputPortValues;
					goto IL_02e4;
				case 52:
					value._tag = text2;
					goto IL_07fd;
				case 50:
					b2 = (byte)num3;
					num = ((b != b2) ? 47 : 1);
					break;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 3;
						break;
					}
					goto IL_06e8;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 11;
						break;
					}
					goto IL_06e8;
				case 45:
					if (5 <= b)
					{
						num = 53;
						break;
					}
					goto IL_08c3;
				case 44:
					value._tag = text2;
					goto IL_0815;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 2;
						break;
					}
					goto IL_06e8;
				case 33:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					goto IL_02e4;
				case 41:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 12;
						break;
					}
					goto IL_06e8;
				case 4:
					if (7 <= b)
					{
						num = 31;
						break;
					}
					return;
				case 39:
					if ((1) <= b)
					{
						num = 8;
						break;
					}
					goto IL_058e;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 50;
					}
					else
					{
						num = 26;
					}
					break;
				case 47:
					num = ((b > b2) ? 54 : 42);
					break;
				case 40:
					value._grouptag = grouptag;
					goto IL_043b;
				case 29:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 41;
						break;
					}
					goto IL_06e8;
				case 55:
					value._name = text;
					goto IL_0540;
				case 28:
					if (7 <= b)
					{
						num = 22;
						break;
					}
					return;
				case 9:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_08b8;
				case 54:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TG_PSkillInitEvt)), ((b2)), ((b)));
					return;
				case 24:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 29;
						break;
					}
					goto IL_06e8;
				case 19:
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
					goto IL_08ac;
				case 1:
					num = ((value == null) ? 34 : 19);
					break;
				case 42:
					num = ((value == null) ? 9 : 18);
					break;
				case 46:
					if (3 <= b)
					{
						num = 23;
						break;
					}
					goto IL_078d;
				case 35:
					value._name = text;
					goto IL_02fc;
				case 30:
					if (value == null)
					{
						goto IL_04f9;
					}
					goto IL_08ac;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_06e8;
				case 7:
					if (3 <= b)
					{
						num = 40;
						break;
					}
					goto IL_043b;
				case 23:
					value._grouptag = grouptag;
					goto IL_078d;
				case 53:
					value._ID = iD;
					goto IL_08c3;
				case 25:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 21;
						break;
					}
					goto IL_05dd;
				case 13:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 24;
						break;
					}
					goto IL_06e8;
				case 51:
					if (6 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0278;
				case 26:
					value = null;
					return;
				case 38:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 16;
						break;
					}
					goto IL_06e8;
				case 6:
					if (4 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0815;
				case 15:
					if (2 <= b)
					{
						num = 35;
						break;
					}
					goto IL_02fc;
				case 11:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
						_ = 7;
						goto IL_06e8;
					}
					IL_08b8:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 32 : 13);
						break;
					}
					goto IL_06e8;
					IL_02e4:
					num = 28;
					break;
					IL_02fc:
					num = 46;
					break;
					IL_078d:
					num = 6;
					break;
					IL_07fd:
					num = 10;
					break;
					IL_08ac:
					num = 27;
					break;
					IL_058e:
					num = 15;
					break;
					IL_06e8:
					num = 30;
					break;
					IL_043b:
					num = 0;
					break;
					IL_0540:
					num = 7;
					break;
					IL_05dd:
					num = 20;
					break;
					IL_08f1:
					num = 51;
					break;
					IL_0278:
					num = 4;
					break;
					IL_0815:
					num = 45;
					break;
					IL_08c3:
					num = 33;
					break;
					IL_04f9:
					num = 48;
					break;
				}
			}
		}
	}
}
