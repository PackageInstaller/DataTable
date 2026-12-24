namespace VGame.UniScript.Impl
{
	[Name("角色旋转", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("让Unit朝向Forward方向：Instant开启为瞬时旋转到位；关闭时按AngleSpeed平滑旋转（当前平滑旋转逻辑未启用）。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_RotateCharacter : AGlobalScriptBase, IMemoryPackable<GS_RotateCharacter>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_RotateCharacterFormatter : MemoryPackFormatter<GS_RotateCharacter>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_RotateCharacter value)
			{
				GS_RotateCharacter.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_RotateCharacter value)
			{
				GS_RotateCharacter.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("Instant")]
		[MemoryPackOrder(0)]
		public bool Instant;

		static GS_RotateCharacter()
		{
			GS_RotateCharacter.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2143_default;
			__obf_state_2143_3:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_RotateCharacter[]>())
				{
					goto __obf_state_2143_4;
				}
				goto IL_007b;
			__obf_state_2143_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2143_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2143_0;
				}
				return;
			__obf_state_2143_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_RotateCharacter>())
				{
					goto __obf_state_2143_5;
				}
				goto IL_006b;
			__obf_state_2143_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_RotateCharacter>)(new GS_RotateCharacterFormatter()));
				goto IL_006b;
			__obf_state_2143_4:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_RotateCharacter[]>)(new ArrayFormatter<GS_RotateCharacter>()));
					goto IL_007b;
				}
			IL_006b:
				goto __obf_state_2143_3;
			IL_007b:
				goto __obf_state_2143_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_RotateCharacter? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.Instant, in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_RotateCharacter? value)
		{
			int num = 48;
			bool instant = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			int iD = default;
			int num3 = default;
			byte b2 = default;
			string text = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			while (true)
			{
				switch (num)
				{
				case 40:
					if (value == null)
					{
						goto IL_03ec;
					}
					goto IL_0443;
				case 59:
					value.Instant = instant;
					goto IL_0217;
				case 12:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_04cf;
				case 9:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_010b;
				case 60:
					value._inputPortValues = inputPortValues;
					goto IL_082b;
				case 42:
					value._tag = text;
					goto IL_0898;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out instant);
					if (b != 7)
					{
						num = 26;
						break;
					}
					goto IL_03e0;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_03e0;
				case 41:
					value._ID = iD;
					goto IL_06af;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 36;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 8 : 8);
					num = 1;
					break;
				case 6:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_05c2;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out instant);
					if (b != 7)
					{
						num = 45;
						break;
					}
					goto IL_03e0;
				case 30:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_RotateCharacter)), ((b2)), ((b)));
					return;
				case 54:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 22;
						break;
					}
					goto IL_03e0;
				case 53:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_081f;
				case 10:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					instant = value.Instant;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out instant);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0443;
				case 49:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 54;
						break;
					}
					goto IL_03e0;
				case 17:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_03e0;
				case 39:
					value.nodeIndex = num2;
					return;
				case 24:
					if (8 <= b)
					{
						num = 39;
						break;
					}
					return;
				case 21:
					if (6 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0131;
				case 2:
					value._grouptag = grouptag;
					goto IL_05aa;
				case 31:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0a3c;
				case 0:
					num = ((value != null) ? 10 : 32);
					break;
				case 47:
					if (3 <= b)
					{
						num = 2;
						break;
					}
					goto IL_05aa;
				case 44:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 27;
						break;
					}
					goto IL_03e0;
				case 18:
					if (7 <= b)
					{
						num = 59;
						break;
					}
					goto IL_0217;
				case 20:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 56;
						break;
					}
					goto IL_0a06;
				case 46:
					value.Instant = instant;
					goto IL_0880;
				case 3:
					value = new GS_RotateCharacter();
					num = ((!MemoryPackSerializer.release) ? 31 : 20);
					break;
				case 56:
					value._UID = uID;
					goto IL_0a06;
				case 50:
					if (5 <= b)
					{
						num = 41;
						break;
					}
					goto IL_06af;
				case 14:
					value._inputPortValues = inputPortValues;
					goto IL_0131;
				case 36:
					value = null;
					return;
				case 37:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 44;
						break;
					}
					goto IL_03e0;
				case 15:
					num = ((value == null) ? 38 : 52);
					break;
				case 16:
					value._name = text2;
					goto IL_010b;
				case 35:
					value._ID = iD;
					goto IL_081f;
				case 13:
					if (7 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0880;
				case 33:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 17;
						break;
					}
					goto IL_03e0;
				case 1:
					b2 = (byte)num3;
					num = ((b == b2) ? 0 : 61);
					break;
				case 57:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.Instant = instant;
					value.nodeIndex = num2;
					return;
				case 29:
					value._tag = text;
					goto IL_09a1;
				case 25:
					value._name = text2;
					goto IL_04cf;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
					}
					goto IL_03e0;
				case 51:
					if (4 <= b)
					{
						num = 29;
						break;
					}
					goto IL_09a1;
				case 8:
					if (6 <= b)
					{
						num = 60;
						break;
					}
					goto IL_082b;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 11;
						break;
					}
					goto IL_03e0;
				case 23:
					if (4 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0898;
				case 52:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					instant = value.Instant;
					num2 = value.nodeIndex;
					goto IL_0843;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 34;
						break;
					}
					goto IL_03e0;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 28;
						break;
					}
					goto IL_03e0;
				case 7:
					value.nodeIndex = num2;
					return;
				case 43:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 19;
						break;
					}
					goto IL_03e0;
				case 32:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out instant, out num2);
					goto IL_03ec;
				case 19:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 49;
						break;
					}
					goto IL_03e0;
				case 4:
					value._grouptag = grouptag;
					goto IL_05c2;
				case 5:
					value._UID = uID;
					goto IL_0a3c;
				case 38:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					instant = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0843;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 58;
						break;
					}
					goto IL_03e0;
				case 55:
					if (8 <= b)
					{
						num = 7;
						break;
					}
					return;
				case 61:
					{
						num = ((b > b2) ? 30 : 15);
						break;
					}
					IL_03e0:
					num = 40;
					break;
					IL_0131:
					num = 13;
					break;
					IL_0898:
					num = 50;
					break;
					IL_0843:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 43 : 33);
						break;
					}
					goto IL_03e0;
					IL_082b:
					num = 18;
					break;
					IL_081f:
					num = 21;
					break;
					IL_09a1:
					num = 53;
					break;
					IL_0443:
					num = 57;
					break;
					IL_010b:
					num = 6;
					break;
					IL_05c2:
					num = 23;
					break;
					IL_03ec:
					num = 3;
					break;
					IL_0880:
					num = 55;
					break;
					IL_0217:
					num = 24;
					break;
					IL_0a06:
					num = 9;
					break;
					IL_04cf:
					num = 47;
					break;
					IL_06af:
					num = 8;
					break;
					IL_0a3c:
					num = 12;
					break;
					IL_05aa:
					num = 51;
					break;
				}
			}
		}
	}
}
