namespace VGame.Battle.Model
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Chess/脚本")]
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	public class TS_AddPassiveSkill : ATargetScriptBase, IMemoryPackable<TS_AddPassiveSkill>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_AddPassiveSkillFormatter : MemoryPackFormatter<TS_AddPassiveSkill>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_AddPassiveSkill value)
			{
				TS_AddPassiveSkill.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_AddPassiveSkill value)
			{
				TS_AddPassiveSkill.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<int> pskillID;

		public ValueInput<int> level;

		public FlowOutput output;

		static TS_AddPassiveSkill()
		{
			TS_AddPassiveSkill.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2422_default;
			__obf_state_2422_4:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_AddPassiveSkill[]>())
				{
					goto __obf_state_2422_5;
				}
				goto IL_007b;
			__obf_state_2422_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_AddPassiveSkill>())
				{
					goto __obf_state_2422_0;
				}
				goto IL_006b;
			__obf_state_2422_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_AddPassiveSkill[]>)(new ArrayFormatter<TS_AddPassiveSkill>()));
				goto IL_007b;
			__obf_state_2422_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2422_2;
				}
				return;
			__obf_state_2422_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2422_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_AddPassiveSkill>)(new TS_AddPassiveSkillFormatter()));
					goto IL_006b;
				}
			IL_007b:
				goto __obf_state_2422_3;
			IL_006b:
				goto __obf_state_2422_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_AddPassiveSkill? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_AddPassiveSkill? value)
		{
			int num = 35;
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
				case 26:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					goto IL_0203;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 11;
						break;
					}
					goto IL_093c;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 7;
						break;
					}
					goto IL_093c;
				case 54:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 41;
						break;
					}
					goto IL_093c;
				case 38:
					value._name = text2;
					goto IL_06bb;
				case 14:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 18;
						break;
					}
					goto IL_093c;
				case 19:
					if (value != null)
					{
						goto IL_04fd;
					}
					goto IL_05fd;
				case 10:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 46;
						break;
					}
					goto IL_093c;
				case 13:
					value._name = text2;
					goto IL_05ca;
				case 48:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_093c;
				case 5:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_05fd;
				case 50:
					if (5 <= b)
					{
						num = 23;
						break;
					}
					goto IL_062b;
				case 12:
					if (2 <= b)
					{
						num = 38;
						break;
					}
					goto IL_06bb;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 47;
						break;
					}
					goto IL_093c;
				case 21:
					if (3 <= b)
					{
						num = 0;
						break;
					}
					goto IL_07f5;
				case 46:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 32;
						break;
					}
					goto IL_093c;
				case 29:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 3:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 24;
						break;
					}
					goto IL_04cf;
				case 27:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 55;
						break;
					}
					goto IL_03eb;
				case 30:
					value._inputPortValues = inputPortValues;
					goto IL_03cd;
				case 28:
					value = null;
					return;
				case 23:
					value._ID = iD;
					goto IL_062b;
				case 6:
					if (5 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0543;
				case 34:
					value.nodeIndex = num2;
					return;
				case 49:
					b2 = (byte)num3;
					num = ((b != b2) ? 45 : 42);
					break;
				case 22:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 14;
						break;
					}
					goto IL_093c;
				case 2:
					value._UID = uID;
					goto IL_0203;
				case 45:
					num = ((b <= b2) ? 37 : 25);
					break;
				case 51:
					if (7 <= b)
					{
						num = 53;
						break;
					}
					return;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 36;
						break;
					}
					goto IL_093c;
				case 37:
					num = ((value != null) ? 52 : 15);
					break;
				case 52:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_037b;
				case 8:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 48;
						break;
					}
					goto IL_093c;
				case 24:
					value._tag = text;
					goto IL_04cf;
				case 20:
					value._ID = iD;
					goto IL_0543;
				case 1:
					value._grouptag = grouptag;
					goto IL_04c3;
				case 55:
					value._tag = text;
					goto IL_03eb;
				case 17:
					value = new TS_AddPassiveSkill();
					num = ((!MemoryPackSerializer.release) ? 26 : 31);
					break;
				case 31:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 4;
						break;
					}
					goto IL_0845;
				case 0:
					value._grouptag = grouptag;
					goto IL_07f5;
				case 44:
					if (7 <= b)
					{
						num = 34;
						break;
					}
					return;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_093c;
				case 16:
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
					goto IL_04fd;
				case 42:
					num = ((value != null) ? 16 : 5);
					break;
				case 9:
					value._inputPortValues = inputPortValues;
					goto IL_0775;
				case 53:
					value.nodeIndex = num2;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 7 : 7);
						num = 49;
					}
					else
					{
						num = 28;
					}
					break;
				case 40:
					if (3 <= b)
					{
						num = 1;
						break;
					}
					goto IL_04c3;
				case 41:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 22;
						break;
					}
					goto IL_093c;
				case 15:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_037b;
				case 39:
					if (6 <= b)
					{
						num = 30;
						break;
					}
					goto IL_03cd;
				case 43:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_05ca;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_093c;
				case 4:
					value._UID = uID;
					goto IL_0845;
				case 25:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_AddPassiveSkill)), ((b2)), ((b)));
					return;
				case 33:
					{
						if (6 <= b)
						{
							num = 9;
							break;
						}
						goto IL_0775;
					}
					IL_03cd:
					num = 51;
					break;
					IL_03eb:
					num = 6;
					break;
					IL_0203:
					num = 12;
					break;
					IL_04cf:
					num = 50;
					break;
					IL_0775:
					num = 44;
					break;
					IL_06bb:
					num = 40;
					break;
					IL_07f5:
					num = 27;
					break;
					IL_0845:
					num = 43;
					break;
					IL_04c3:
					num = 3;
					break;
					IL_093c:
					num = 19;
					break;
					IL_037b:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 8 : 54);
						break;
					}
					goto IL_093c;
					IL_062b:
					num = 39;
					break;
					IL_05ca:
					num = 21;
					break;
					IL_04fd:
					num = 29;
					break;
					IL_05fd:
					num = 17;
					break;
					IL_0543:
					num = 33;
					break;
				}
			}
		}
	}
}
