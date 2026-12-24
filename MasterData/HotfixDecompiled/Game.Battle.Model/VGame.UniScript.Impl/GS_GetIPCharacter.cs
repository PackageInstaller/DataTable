namespace VGame.UniScript.Impl
{
	[Name("获取指定IP角色", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("在Owner队伍中查找IP身份等于ipCharacterEnumInput的角色，输出该角色Unit以及所在位置(0=不存在、1=前台、2=后台)。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_GetIPCharacter : AGlobalScriptBase, IMemoryPackable<GS_GetIPCharacter>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_GetIPCharacterFormatter : MemoryPackFormatter<GS_GetIPCharacter>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_GetIPCharacter value)
			{
				GS_GetIPCharacter.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_GetIPCharacter value)
			{
				GS_GetIPCharacter.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<cfg.ip_character.IPCharacterEnum> ipCharacterEnumInput;

		static GS_GetIPCharacter()
		{
			GS_GetIPCharacter.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2105_default;
			__obf_state_2105_0:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_GetIPCharacter[]>())
				{
					goto __obf_state_2105_1;
				}
				goto IL_0026;
			__obf_state_2105_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2105_2;
				}
				return;
			__obf_state_2105_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2105_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_GetIPCharacter>)(new GS_GetIPCharacterFormatter()));
				goto IL_006a;
			__obf_state_2105_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_GetIPCharacter[]>)(new ArrayFormatter<GS_GetIPCharacter>()));
				goto IL_0026;
			__obf_state_2105_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_GetIPCharacter>())
					{
						goto __obf_state_2105_5;
					}
					goto IL_006a;
				}
			IL_006a:
				goto __obf_state_2105_0;
			IL_0026:
				goto __obf_state_2105_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_GetIPCharacter? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_GetIPCharacter? value)
		{
			int num = 13;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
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
				case 19:
					value = null;
					return;
				case 7:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0175;
				case 51:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0394;
				case 36:
					if (value == null)
					{
						goto IL_020d;
					}
					goto IL_0876;
				case 25:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_GetIPCharacter)), ((b2)), ((b)));
					return;
				case 2:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 0;
						break;
					}
					goto IL_0344;
				case 23:
					num = ((b <= b2) ? 39 : 25);
					break;
				case 26:
					if (4 <= b)
					{
						num = 33;
						break;
					}
					goto IL_054c;
				case 8:
					if (7 <= b)
					{
						num = 55;
						break;
					}
					return;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 24;
						break;
					}
					goto IL_0344;
				case 21:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 5;
						break;
					}
					goto IL_0344;
				case 20:
					if ((1) <= b)
					{
						num = 29;
						break;
					}
					goto IL_07b0;
				case 9:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 29:
					value._UID = uID;
					goto IL_07b0;
				case 31:
					value._UID = uID;
					goto IL_0558;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 43;
						break;
					}
					goto IL_0344;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_0344;
				case 18:
					value._tag = text2;
					goto IL_00ff;
				case 44:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 21;
						break;
					}
					goto IL_0344;
				case 16:
					value._grouptag = grouptag;
					goto IL_047a;
				case 38:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 2;
						break;
					}
					goto IL_0344;
				case 12:
					num = ((value == null) ? 28 : 46);
					break;
				case 17:
					if ((1) <= b)
					{
						num = 31;
						break;
					}
					goto IL_0558;
				case 52:
					if (3 <= b)
					{
						num = 16;
						break;
					}
					goto IL_047a;
				case 5:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 35;
						break;
					}
					goto IL_0344;
				case 54:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0394;
				case 22:
					value = new GS_GetIPCharacter();
					num = (MemoryPackSerializer.release ? 20 : 17);
					break;
				case 40:
					if (5 <= b)
					{
						num = 15;
						break;
					}
					goto IL_01b9;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 19;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 45;
					break;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_0344;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 42;
						break;
					}
					goto IL_0344;
				case 33:
					value._tag = text2;
					goto IL_054c;
				case 45:
					b2 = (byte)num3;
					num = ((b == b2) ? 12 : 23);
					break;
				case 11:
					value.nodeIndex = num2;
					return;
				case 55:
					value.nodeIndex = num2;
					return;
				case 47:
					if (2 <= b)
					{
						num = 50;
						break;
					}
					goto IL_06f4;
				case 46:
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
					goto IL_0876;
				case 27:
					value._grouptag = grouptag;
					goto IL_086a;
				case 10:
					if (6 <= b)
					{
						num = 6;
						break;
					}
					goto IL_060c;
				case 3:
					value._inputPortValues = inputPortValues;
					goto IL_08f7;
				case 39:
					num = ((value == null) ? 54 : 51);
					break;
				case 37:
					if (7 <= b)
					{
						num = 11;
						break;
					}
					return;
				case 14:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 48;
						break;
					}
					goto IL_0344;
				case 15:
					value._ID = iD;
					goto IL_01b9;
				case 30:
					if (5 <= b)
					{
						num = 49;
						break;
					}
					goto IL_06ce;
				case 6:
					value._inputPortValues = inputPortValues;
					goto IL_060c;
				case 49:
					value._ID = iD;
					goto IL_06ce;
				case 32:
					value._name = text;
					goto IL_0175;
				case 4:
					if (3 <= b)
					{
						num = 27;
						break;
					}
					goto IL_086a;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 34;
						break;
					}
					goto IL_0344;
				case 35:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 53;
						break;
					}
					goto IL_0344;
				case 48:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 38;
						break;
					}
					goto IL_0344;
				case 28:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_020d;
				case 1:
					if (4 <= b)
					{
						num = 18;
						break;
					}
					goto IL_00ff;
				case 41:
					if (6 <= b)
					{
						num = 3;
						break;
					}
					goto IL_08f7;
				case 50:
					{
						value._name = text;
						goto IL_06f4;
					}
					IL_047a:
					num = 26;
					break;
					IL_00ff:
					num = 40;
					break;
					IL_06ce:
					num = 41;
					break;
					IL_0558:
					num = 47;
					break;
					IL_08f7:
					num = 8;
					break;
					IL_060c:
					num = 37;
					break;
					IL_086a:
					num = 1;
					break;
					IL_06f4:
					num = 4;
					break;
					IL_0876:
					num = 9;
					break;
					IL_07b0:
					num = 7;
					break;
					IL_020d:
					num = 22;
					break;
					IL_0394:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 14 : 44);
						break;
					}
					goto IL_0344;
					IL_01b9:
					num = 10;
					break;
					IL_054c:
					num = 30;
					break;
					IL_0175:
					num = 52;
					break;
					IL_0344:
					num = 36;
					break;
				}
			}
		}
	}
}
