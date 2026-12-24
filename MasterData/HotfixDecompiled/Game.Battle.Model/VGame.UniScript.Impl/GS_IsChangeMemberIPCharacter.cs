namespace VGame.UniScript.Impl
{
	[Name("换人角色是否为特定IP角色", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("判断本次换人的下场角色和上场角色的IP身份，是否分别匹配ipEnum1和ipEnum2（不区分先后顺序）。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_IsChangeMemberIPCharacter : AGlobalScriptBase, IMemoryPackable<GS_IsChangeMemberIPCharacter>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_IsChangeMemberIPCharacterFormatter : MemoryPackFormatter<GS_IsChangeMemberIPCharacter>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_IsChangeMemberIPCharacter value)
			{
				GS_IsChangeMemberIPCharacter.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_IsChangeMemberIPCharacter value)
			{
				GS_IsChangeMemberIPCharacter.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<cfg.ip_character.IPCharacterEnum> ipEnum1;

		[NonSerialized]
		public ValueInput<cfg.ip_character.IPCharacterEnum> ipEnum2;

		static GS_IsChangeMemberIPCharacter()
		{
			GS_IsChangeMemberIPCharacter.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2109_default;
			__obf_state_2109_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2109_0;
				}
				return;
			__obf_state_2109_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_IsChangeMemberIPCharacter>)(new GS_IsChangeMemberIPCharacterFormatter()));
				goto IL_005d;
			__obf_state_2109_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_IsChangeMemberIPCharacter[]>)(new ArrayFormatter<GS_IsChangeMemberIPCharacter>()));
				goto IL_009a;
			__obf_state_2109_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_IsChangeMemberIPCharacter>())
				{
					goto __obf_state_2109_2;
				}
				goto IL_005d;
			__obf_state_2109_3:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_IsChangeMemberIPCharacter[]>())
				{
					goto __obf_state_2109_5;
				}
				goto IL_009a;
			__obf_state_2109_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_005d:
				goto __obf_state_2109_3;
			IL_009a:
				goto __obf_state_2109_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_IsChangeMemberIPCharacter? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_IsChangeMemberIPCharacter? value)
		{
			int num = 38;
			byte b = default;
			int num3 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			int num2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 29:
					value._tag = text;
					goto IL_08f9;
				case 12:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 33;
						break;
					}
					goto IL_0933;
				case 43:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 12;
						break;
					}
					goto IL_0933;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_0933;
				case 36:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					num3 = 0;
					goto IL_01dd;
				case 49:
					if (7 <= b)
					{
						num = 2;
						break;
					}
					return;
				case 22:
					if (2 <= b)
					{
						num = 44;
						break;
					}
					goto IL_03b5;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 34;
						break;
					}
					goto IL_0933;
				case 2:
					value.nodeIndex = num3;
					return;
				case 15:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 5;
						break;
					}
					goto IL_0933;
				case 11:
					if (7 <= b)
					{
						num = 23;
						break;
					}
					return;
				case 9:
					if ((1) <= b)
					{
						num = 39;
						break;
					}
					goto IL_07c2;
				case 19:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_041c;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 31;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 7 : 7);
					num = 18;
					break;
				case 55:
					num = ((value == null) ? 4 : 19);
					break;
				case 27:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_058a;
				case 7:
					value._tag = text;
					goto IL_019d;
				case 13:
					if (6 <= b)
					{
						num = 26;
						break;
					}
					goto IL_04cc;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 25;
						break;
					}
					goto IL_0933;
				case 14:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 6;
						break;
					}
					goto IL_0933;
				case 53:
					value = new GS_IsChangeMemberIPCharacter();
					num = (MemoryPackSerializer.release ? 9 : 21);
					break;
				case 31:
					value = null;
					return;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_0933;
				case 4:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0721;
				case 3:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 42:
					if (2 <= b)
					{
						num = 28;
						break;
					}
					goto IL_022f;
				case 44:
					value._name = text2;
					goto IL_03b5;
				case 24:
					if (3 <= b)
					{
						num = 46;
						break;
					}
					goto IL_038b;
				case 23:
					value.nodeIndex = num3;
					return;
				case 35:
					value._grouptag = grouptag;
					goto IL_058a;
				case 54:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_01dd;
				case 8:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_IsChangeMemberIPCharacter)), ((b2)), ((b)));
					return;
				case 52:
					num = ((value == null) ? 36 : 54);
					break;
				case 37:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 20;
						break;
					}
					goto IL_0933;
				case 0:
					if (value != null)
					{
						goto IL_041c;
					}
					goto IL_0721;
				case 21:
					if ((1) <= b)
					{
						num = 41;
						break;
					}
					goto IL_0627;
				case 5:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 14;
						break;
					}
					goto IL_0933;
				case 51:
					if (6 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0781;
				case 41:
					value._UID = uID;
					goto IL_0627;
				case 20:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 43;
						break;
					}
					goto IL_0933;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 16;
						break;
					}
					goto IL_0933;
				case 10:
					if (5 <= b)
					{
						num = 45;
						break;
					}
					goto IL_067d;
				case 30:
					value._inputPortValues = inputPortValues;
					goto IL_0781;
				case 40:
					if (5 <= b)
					{
						num = 1;
						break;
					}
					goto IL_08d3;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 17;
						break;
					}
					goto IL_0933;
				case 1:
					value._ID = iD;
					goto IL_08d3;
				case 46:
					value._grouptag = grouptag;
					goto IL_038b;
				case 26:
					value._inputPortValues = inputPortValues;
					goto IL_04cc;
				case 50:
					num = ((b > b2) ? 8 : 52);
					break;
				case 39:
					value._UID = uID;
					goto IL_07c2;
				case 48:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 29;
						break;
					}
					goto IL_08f9;
				case 28:
					value._name = text2;
					goto IL_022f;
				case 6:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 32;
						break;
					}
					goto IL_0933;
				case 18:
					b2 = (byte)num2;
					num = ((b == b2) ? 55 : 50);
					break;
				case 45:
					value._ID = iD;
					goto IL_067d;
				case 47:
					{
						if (4 <= b)
						{
							num = 7;
							break;
						}
						goto IL_019d;
					}
					IL_019d:
					num = 40;
					break;
					IL_058a:
					num = 48;
					break;
					IL_08d3:
					num = 51;
					break;
					IL_03b5:
					num = 24;
					break;
					IL_067d:
					num = 13;
					break;
					IL_01dd:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 37 : 15);
						break;
					}
					goto IL_0933;
					IL_0781:
					num = 11;
					break;
					IL_0627:
					num = 22;
					break;
					IL_041c:
					num = 3;
					break;
					IL_07c2:
					num = 42;
					break;
					IL_038b:
					num = 47;
					break;
					IL_022f:
					num = 27;
					break;
					IL_0721:
					num = 53;
					break;
					IL_08f9:
					num = 10;
					break;
					IL_0933:
					num = 0;
					break;
					IL_04cc:
					num = 49;
					break;
				}
			}
		}
	}
}
