namespace VGame.Battle.Model
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Board/脚本")]
	[GraphType(EGraphType.Board)]
	[MemoryPackable(GenerateType.Object)]
	public class GS_BoardAddCharacterSkill : AGlobalScriptBase, IMemoryPackable<GS_BoardAddCharacterSkill>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_BoardAddCharacterSkillFormatter : MemoryPackFormatter<GS_BoardAddCharacterSkill>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_BoardAddCharacterSkill value)
			{
				GS_BoardAddCharacterSkill.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_BoardAddCharacterSkill value)
			{
				GS_BoardAddCharacterSkill.Deserialize(ref reader, ref value);
			}
		}

		public ValueInput<DetailChess> characterChess;

		public ValueInput<int> pskillID;

		public ValueInput<int> level;

		public FlowOutput output;

		static GS_BoardAddCharacterSkill()
		{
			GS_BoardAddCharacterSkill.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2377_default;
			__obf_state_2377_0:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_BoardAddCharacterSkill[]>())
				{
					goto __obf_state_2377_1;
				}
				goto IL_00a6;
			__obf_state_2377_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_BoardAddCharacterSkill>())
				{
					goto __obf_state_2377_4;
				}
				goto IL_0071;
			__obf_state_2377_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2377_3;
				}
				return;
			__obf_state_2377_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_BoardAddCharacterSkill[]>)(new ArrayFormatter<GS_BoardAddCharacterSkill>()));
				goto IL_00a6;
			__obf_state_2377_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_BoardAddCharacterSkill>)(new GS_BoardAddCharacterSkillFormatter()));
				goto IL_0071;
			__obf_state_2377_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_00a6:
				goto __obf_state_2377_5;
			IL_0071:
				goto __obf_state_2377_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_BoardAddCharacterSkill? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_BoardAddCharacterSkill? value)
		{
			int num = 26;
			int num2 = default;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num3 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					value.nodeIndex = num2;
					return;
				case 44:
					if (7 <= b)
					{
						num = 32;
						break;
					}
					return;
				case 6:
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
					goto IL_082d;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_08e5;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 36;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 28;
					break;
				case 18:
					if (4 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0589;
				case 24:
					value._grouptag = grouptag;
					goto IL_03c5;
				case 47:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 27:
					value._grouptag = grouptag;
					goto IL_0516;
				case 17:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 20;
						break;
					}
					goto IL_08e5;
				case 10:
					if (6 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0647;
				case 55:
					value._tag = text2;
					goto IL_0128;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 19;
						break;
					}
					goto IL_08e5;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 49;
						break;
					}
					goto IL_08e5;
				case 5:
					if (5 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0239;
				case 46:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_08b2;
				case 21:
					if (6 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0797;
				case 9:
					if (7 <= b)
					{
						num = 13;
						break;
					}
					return;
				case 22:
					if (value == null)
					{
						goto IL_0436;
					}
					goto IL_082d;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 53;
						break;
					}
					goto IL_08e5;
				case 50:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0436;
				case 38:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_08e5;
				case 37:
					if (2 <= b)
					{
						num = 14;
						break;
					}
					goto IL_029b;
				case 11:
					value._ID = iD;
					goto IL_0239;
				case 1:
					value._inputPortValues = inputPortValues;
					goto IL_0647;
				case 51:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 25;
						break;
					}
					goto IL_08e5;
				case 8:
					value._inputPortValues = inputPortValues;
					goto IL_0797;
				case 2:
					value._UID = uID;
					goto IL_041e;
				case 15:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0843;
				case 36:
					value = null;
					return;
				case 23:
					if ((1) <= b)
					{
						num = 16;
						break;
					}
					goto IL_08a6;
				case 31:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0516;
				case 52:
					value._ID = iD;
					goto IL_033a;
				case 3:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 51;
						break;
					}
					goto IL_08e5;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 54;
						break;
					}
					goto IL_08e5;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_08e5;
				case 33:
					value._tag = text2;
					goto IL_0589;
				case 0:
					value._name = text;
					goto IL_0843;
				case 34:
					value = new GS_BoardAddCharacterSkill();
					num = (MemoryPackSerializer.release ? 48 : 23);
					break;
				case 45:
					if (5 <= b)
					{
						num = 52;
						break;
					}
					goto IL_033a;
				case 29:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 38;
						break;
					}
					goto IL_08e5;
				case 28:
					b2 = (byte)num3;
					num = ((b != b2) ? 40 : 30);
					break;
				case 40:
					num = ((b > b2) ? 42 : 43);
					break;
				case 42:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_BoardAddCharacterSkill)), ((b2)), ((b)));
					return;
				case 43:
					num = ((value == null) ? 46 : 35);
					break;
				case 35:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_08b2;
				case 14:
					value._name = text;
					goto IL_029b;
				case 30:
					num = ((value == null) ? 50 : 6);
					break;
				case 16:
					value._UID = uID;
					goto IL_08a6;
				case 41:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 4;
						break;
					}
					goto IL_08e5;
				case 48:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 2;
						break;
					}
					goto IL_041e;
				case 4:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 3;
						break;
					}
					goto IL_08e5;
				case 12:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 55;
						break;
					}
					goto IL_0128;
				case 32:
					value.nodeIndex = num2;
					return;
				case 39:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 17;
						break;
					}
					goto IL_08e5;
				case 7:
					{
						if (3 <= b)
						{
							num = 24;
							break;
						}
						goto IL_03c5;
					}
					IL_03c5:
					num = 12;
					break;
					IL_0797:
					num = 9;
					break;
					IL_08b2:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 29 : 41);
						break;
					}
					goto IL_08e5;
					IL_0589:
					num = 5;
					break;
					IL_08e5:
					num = 22;
					break;
					IL_0239:
					num = 21;
					break;
					IL_0128:
					num = 45;
					break;
					IL_033a:
					num = 10;
					break;
					IL_0647:
					num = 44;
					break;
					IL_08a6:
					num = 15;
					break;
					IL_082d:
					num = 47;
					break;
					IL_0843:
					num = 7;
					break;
					IL_041e:
					num = 37;
					break;
					IL_0516:
					num = 18;
					break;
					IL_029b:
					num = 31;
					break;
					IL_0436:
					num = 34;
					break;
				}
			}
		}
	}
}
