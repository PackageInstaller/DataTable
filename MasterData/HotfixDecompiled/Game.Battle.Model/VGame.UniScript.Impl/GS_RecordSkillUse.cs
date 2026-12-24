namespace VGame.UniScript.Impl
{
	[Name("技能计数", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("仅在角色主动技能的主Buff图中使用，自动为该技能记录一次使用。不扣充能、不触发表演。请接在每次技能生效只执行一次的分支，不要与表演自动统计重复使用。", "")]
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	public class GS_RecordSkillUse : AGlobalScriptBase, IMemoryPackable<GS_RecordSkillUse>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_RecordSkillUseFormatter : MemoryPackFormatter<GS_RecordSkillUse>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_RecordSkillUse value)
			{
				GS_RecordSkillUse.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_RecordSkillUse value)
			{
				GS_RecordSkillUse.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput output;

		static GS_RecordSkillUse()
		{
			GS_RecordSkillUse.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2138_default;
			__obf_state_2138_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_RecordSkillUse>)(new GS_RecordSkillUseFormatter()));
				goto IL_00b1;
			__obf_state_2138_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2138_4;
				}
				return;
			__obf_state_2138_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_RecordSkillUse[]>)(new ArrayFormatter<GS_RecordSkillUse>()));
				goto IL_0095;
			__obf_state_2138_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_RecordSkillUse>())
				{
					goto __obf_state_2138_2;
				}
				goto IL_00b1;
			__obf_state_2138_1:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_RecordSkillUse[]>())
				{
					goto __obf_state_2138_3;
				}
				goto IL_0095;
			__obf_state_2138_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_00b1:
				goto __obf_state_2138_1;
			IL_0095:
				goto __obf_state_2138_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_RecordSkillUse? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_RecordSkillUse? value)
		{
			int num = 28;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 38:
					if (7 <= b)
					{
						num = 26;
						break;
					}
					return;
				case 4:
					b2 = (byte)num3;
					num = ((b != b2) ? 15 : 2);
					break;
				case 31:
					value._inputPortValues = inputPortValues;
					goto IL_01bc;
				case 55:
					if (6 <= b)
					{
						num = 45;
						break;
					}
					goto IL_01d4;
				case 14:
					value._grouptag = grouptag;
					goto IL_087f;
				case 18:
					if (3 <= b)
					{
						num = 14;
						break;
					}
					goto IL_087f;
				case 24:
					value._UID = uID;
					goto IL_0411;
				case 12:
					if (5 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0651;
				case 41:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 23;
						break;
					}
					goto IL_02cc;
				case 53:
					if ((1) <= b)
					{
						num = 24;
						break;
					}
					goto IL_0411;
				case 46:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 41;
						break;
					}
					goto IL_02cc;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 39;
						break;
					}
					goto IL_02cc;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 27;
						break;
					}
					goto IL_02cc;
				case 50:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 9;
						break;
					}
					goto IL_02cc;
				case 34:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 46;
						break;
					}
					goto IL_02cc;
				case 6:
					value = new GS_RecordSkillUse();
					num = (MemoryPackSerializer.release ? 54 : 53);
					break;
				case 45:
					value._inputPortValues = inputPortValues;
					goto IL_01d4;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0564;
				case 32:
					value._tag = text2;
					goto IL_0172;
				case 48:
					value._name = text;
					goto IL_0611;
				case 21:
					value = null;
					return;
				case 36:
					num = ((value == null) ? 33 : 16);
					break;
				case 2:
					num = ((value != null) ? 17 : 11);
					break;
				case 35:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 34;
						break;
					}
					goto IL_02cc;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_02cc;
				case 8:
					value._tag = text2;
					goto IL_07da;
				case 30:
					if (4 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0172;
				case 5:
					if (6 <= b)
					{
						num = 31;
						break;
					}
					goto IL_01bc;
				case 16:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_083c;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 4;
					}
					else
					{
						num = 21;
					}
					break;
				case 47:
					value._name = text;
					goto IL_00f3;
				case 15:
					num = ((b > b2) ? 49 : 36);
					break;
				case 13:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 33:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_083c;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 25;
						break;
					}
					goto IL_02cc;
				case 37:
					if (7 <= b)
					{
						num = 29;
						break;
					}
					return;
				case 20:
					value._ID = iD;
					goto IL_0651;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 3;
						break;
					}
					goto IL_02cc;
				case 19:
					value._UID = uID;
					goto IL_015a;
				case 42:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0490;
				case 7:
					if (4 <= b)
					{
						num = 8;
						break;
					}
					goto IL_07da;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_02cc;
				case 52:
					if (5 <= b)
					{
						num = 10;
						break;
					}
					goto IL_014e;
				case 29:
					value.nodeIndex = num2;
					return;
				case 10:
					value._ID = iD;
					goto IL_014e;
				case 22:
					value._grouptag = grouptag;
					goto IL_0490;
				case 43:
					if (value != null)
					{
						goto IL_0435;
					}
					goto IL_0564;
				case 49:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_RecordSkillUse)), ((b2)), ((b)));
					return;
				case 26:
					value.nodeIndex = num2;
					return;
				case 51:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_02cc;
				case 40:
					if (2 <= b)
					{
						num = 47;
						break;
					}
					goto IL_00f3;
				case 44:
					if (2 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0611;
				case 54:
					if ((1) <= b)
					{
						num = 19;
						break;
					}
					goto IL_015a;
				case 0:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 50;
						break;
					}
					goto IL_02cc;
				case 1:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 51;
						break;
					}
					goto IL_02cc;
				case 17:
					{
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
						goto IL_0435;
					}
					IL_0611:
					num = 42;
					break;
					IL_0172:
					num = 52;
					break;
					IL_0564:
					num = 6;
					break;
					IL_0435:
					num = 13;
					break;
					IL_014e:
					num = 5;
					break;
					IL_0411:
					num = 40;
					break;
					IL_0490:
					num = 30;
					break;
					IL_015a:
					num = 44;
					break;
					IL_00f3:
					num = 18;
					break;
					IL_087f:
					num = 7;
					break;
					IL_083c:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 35 : 1);
						break;
					}
					goto IL_02cc;
					IL_01d4:
					num = 38;
					break;
					IL_07da:
					num = 12;
					break;
					IL_02cc:
					num = 43;
					break;
					IL_01bc:
					num = 37;
					break;
					IL_0651:
					num = 55;
					break;
				}
			}
		}
	}
}
