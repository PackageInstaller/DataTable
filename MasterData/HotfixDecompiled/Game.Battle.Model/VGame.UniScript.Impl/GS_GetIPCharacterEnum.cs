namespace VGame.UniScript.Impl
{
	[Name("获取IP角色Enum", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("把输入的IPCharacterEnum原样输出，用于在编辑器里配一个IP身份常量供后续节点连线使用。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_GetIPCharacterEnum : AGlobalScriptBase, IMemoryPackable<GS_GetIPCharacterEnum>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_GetIPCharacterEnumFormatter : MemoryPackFormatter<GS_GetIPCharacterEnum>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_GetIPCharacterEnum value)
			{
				GS_GetIPCharacterEnum.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_GetIPCharacterEnum value)
			{
				GS_GetIPCharacterEnum.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public ValueInput<cfg.ip_character.IPCharacterEnum> ipCharacterEnumInput;

		static GS_GetIPCharacterEnum()
		{
			GS_GetIPCharacterEnum.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_GetIPCharacterEnum>)(new GS_GetIPCharacterEnumFormatter()));
					break;
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<GS_GetIPCharacterEnum[]>())
					{
						num = 3;
						continue;
					}
					goto IL_004c;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<GS_GetIPCharacterEnum>())
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				case 3:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_GetIPCharacterEnum[]>)(new ArrayFormatter<GS_GetIPCharacterEnum>()));
						goto IL_004c;
					}
					IL_004c:
					num = 5;
					continue;
				}
				num = 1;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_GetIPCharacterEnum? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_GetIPCharacterEnum? value)
		{
			int num = 25;
			byte b = default;
			int num3 = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			string uID = default;
			string text = default;
			string text2 = default;
			string grouptag = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					if (value == null)
					{
						goto IL_0478;
					}
					goto IL_0942;
				case 21:
					num = ((value != null) ? 37 : 14);
					break;
				case 30:
					if (6 <= b)
					{
						num = 7;
						break;
					}
					goto IL_06d0;
				case 53:
					if (2 <= b)
					{
						num = 22;
						break;
					}
					goto IL_05e6;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 7)
					{
					}
					goto IL_0876;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 3;
						break;
					}
					goto IL_0876;
				case 51:
					value = new GS_GetIPCharacterEnum();
					num = ((!MemoryPackSerializer.release) ? 40 : 18);
					break;
				case 43:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 34;
						break;
					}
					goto IL_0876;
				case 23:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 46;
						break;
					}
					goto IL_0876;
				case 40:
					if ((1) <= b)
					{
						num = 39;
						break;
					}
					goto IL_05b6;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 4;
						break;
					}
					goto IL_0876;
				case 50:
					if (6 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0577;
				case 10:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 54;
						break;
					}
					goto IL_0876;
				case 18:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 47;
						break;
					}
					goto IL_0149;
				case 49:
					value._tag = text2;
					goto IL_081a;
				case 20:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					goto IL_08b4;
				case 26:
					if (7 <= b)
					{
						num = 9;
						break;
					}
					return;
				case 33:
					value._ID = iD;
					goto IL_0121;
				case 37:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0942;
				case 46:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 43;
						break;
					}
					goto IL_0876;
				case 29:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0856;
				case 45:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_GetIPCharacterEnum)), ((b2)), ((b)));
					return;
				case 31:
					num = ((value == null) ? 29 : 32);
					break;
				case 15:
					b2 = (byte)num2;
					num = ((b == b2) ? 21 : 44);
					break;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 16;
						break;
					}
					goto IL_0876;
				case 55:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 2;
						break;
					}
					goto IL_076c;
				case 48:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num3;
					return;
				case 27:
					value._name = text;
					goto IL_04ae;
				case 41:
					value._inputPortValues = inputPortValues;
					goto IL_0577;
				case 9:
					value.nodeIndex = num3;
					return;
				case 47:
					value._UID = uID;
					goto IL_0149;
				case 7:
					value._inputPortValues = inputPortValues;
					goto IL_06d0;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 19;
						break;
					}
					goto IL_0876;
				case 44:
					num = ((b <= b2) ? 31 : 45);
					break;
				case 11:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0121;
				case 24:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_0876;
				case 36:
					if (7 <= b)
					{
						num = 52;
						break;
					}
					return;
				case 38:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 23;
						break;
					}
					goto IL_0876;
				case 39:
					value._UID = uID;
					goto IL_05b6;
				case 17:
					value._grouptag = grouptag;
					goto IL_01cc;
				case 14:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					goto IL_0478;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					_ = 7;
					goto IL_0876;
				case 22:
					value._name = text;
					goto IL_05e6;
				case 52:
					value.nodeIndex = num3;
					return;
				case 2:
					value._tag = text2;
					goto IL_076c;
				case 42:
					if (3 <= b)
					{
						num = 17;
						break;
					}
					goto IL_01cc;
				case 32:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num3 = value.nodeIndex;
					goto IL_0856;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 13;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 7 : 7);
					num = 15;
					break;
				case 8:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 35;
						break;
					}
					goto IL_0876;
				case 13:
					value = null;
					return;
				case 28:
					value._ID = iD;
					goto IL_01c0;
				case 0:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_04ae;
				case 1:
					if (5 <= b)
					{
						num = 28;
						break;
					}
					goto IL_01c0;
				case 5:
					value._grouptag = grouptag;
					goto IL_08b4;
				case 54:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_0876;
				case 6:
					{
						if (4 <= b)
						{
							num = 49;
							break;
						}
						goto IL_081a;
					}
					IL_0121:
					num = 30;
					break;
					IL_01c0:
					num = 50;
					break;
					IL_0942:
					num = 48;
					break;
					IL_08b4:
					num = 55;
					break;
					IL_081a:
					num = 1;
					break;
					IL_0149:
					num = 0;
					break;
					IL_01cc:
					num = 6;
					break;
					IL_0876:
					num = 12;
					break;
					IL_0577:
					num = 36;
					break;
					IL_0478:
					num = 51;
					break;
					IL_04ae:
					num = 42;
					break;
					IL_076c:
					num = 11;
					break;
					IL_05e6:
					num = 20;
					break;
					IL_05b6:
					num = 53;
					break;
					IL_0856:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 38 : 10);
						break;
					}
					goto IL_0876;
					IL_06d0:
					num = 26;
					break;
				}
			}
		}
	}
}
