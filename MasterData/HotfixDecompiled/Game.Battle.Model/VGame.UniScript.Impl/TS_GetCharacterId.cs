namespace VGame.UniScript.Impl
{
	[Name("获取角色Id", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("获取Owner的角色信息，输出ConfigId、IpId和TeamCode。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TS_GetCharacterId : ATargetScriptBase, IMemoryPackable<TS_GetCharacterId>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_GetCharacterIdFormatter : MemoryPackFormatter<TS_GetCharacterId>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetCharacterId value)
			{
				TS_GetCharacterId.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_GetCharacterId value)
			{
				TS_GetCharacterId.Deserialize(ref reader, ref value);
			}
		}

		static TS_GetCharacterId()
		{
			TS_GetCharacterId.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2223_default;
			__obf_state_2223_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2223_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2223_2;
				}
				return;
			__obf_state_2223_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetCharacterId>)(new TS_GetCharacterIdFormatter()));
				goto IL_0098;
			__obf_state_2223_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_GetCharacterId[]>)(new ArrayFormatter<TS_GetCharacterId>()));
				goto IL_003a;
			__obf_state_2223_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_GetCharacterId>())
				{
					goto __obf_state_2223_3;
				}
				goto IL_0098;
			__obf_state_2223_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<TS_GetCharacterId[]>())
					{
						goto __obf_state_2223_4;
					}
					goto IL_003a;
				}
			IL_003a:
				goto __obf_state_2223_1;
			IL_0098:
				goto __obf_state_2223_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_GetCharacterId? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_GetCharacterId? value)
		{
			int num = 40;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 19:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 43;
						break;
					}
					goto IL_01d8;
				case 16:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 13:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 36;
						break;
					}
					goto IL_01d8;
				case 52:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 19;
						break;
					}
					goto IL_01d8;
				case 14:
					num = ((value != null) ? 35 : 4);
					break;
				case 11:
					value._name = text;
					goto IL_04e6;
				case 21:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_04e6;
				case 24:
					value.nodeIndex = num2;
					return;
				case 48:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 18;
						break;
					}
					goto IL_01e4;
				case 15:
					value._inputPortValues = inputPortValues;
					goto IL_090f;
				case 22:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 54;
						break;
					}
					goto IL_01d8;
				case 2:
					if (2 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0177;
				case 7:
					value._grouptag = grouptag;
					goto IL_0903;
				case 0:
					if (3 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0903;
				case 33:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_07db;
				case 49:
					value._name = text;
					goto IL_0177;
				case 20:
					value._inputPortValues = inputPortValues;
					goto IL_0344;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 38;
						break;
					}
					goto IL_01d8;
				case 32:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_07db;
				case 30:
					if (7 <= b)
					{
						num = 44;
						break;
					}
					return;
				case 51:
					value._grouptag = grouptag;
					goto IL_0435;
				case 36:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 52;
						break;
					}
					goto IL_01d8;
				case 34:
					if (4 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0209;
				case 26:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 39;
						break;
					}
					goto IL_0429;
				case 35:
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
					goto IL_07a0;
				case 41:
					if (5 <= b)
					{
						num = 45;
						break;
					}
					goto IL_053f;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_01d8;
				case 45:
					value._ID = iD;
					goto IL_053f;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 12;
						break;
					}
					goto IL_01d8;
				case 42:
					if (3 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0435;
				case 31:
					b2 = (byte)num3;
					num = ((b == b2) ? 14 : 6);
					break;
				case 5:
					if (5 <= b)
					{
						num = 47;
						break;
					}
					goto IL_05d1;
				case 54:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 25;
						break;
					}
					goto IL_01d8;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 50;
						break;
					}
					goto IL_01d8;
				case 29:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_GetCharacterId)), ((b2)), ((b)));
					return;
				case 44:
					value.nodeIndex = num2;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 31;
					}
					else
					{
						num = 27;
					}
					break;
				case 17:
					if (value == null)
					{
						goto IL_0788;
					}
					goto IL_07a0;
				case 8:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 22;
						break;
					}
					goto IL_01d8;
				case 39:
					value._UID = uID;
					goto IL_0429;
				case 46:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 8;
						break;
					}
					goto IL_01d8;
				case 47:
					value._ID = iD;
					goto IL_05d1;
				case 27:
					value = null;
					return;
				case 18:
					value._UID = uID;
					goto IL_01e4;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 28;
						break;
					}
					goto IL_01d8;
				case 10:
					value._tag = text2;
					goto IL_077c;
				case 55:
					if (7 <= b)
					{
						num = 24;
						break;
					}
					return;
				case 1:
					if (6 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0344;
				case 53:
					num = ((value == null) ? 33 : 32);
					break;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_01d8;
				case 9:
					if (6 <= b)
					{
						num = 15;
						break;
					}
					goto IL_090f;
				case 3:
					value._tag = text2;
					goto IL_0209;
				case 6:
					num = ((b > b2) ? 29 : 53);
					break;
				case 37:
					value = new TS_GetCharacterId();
					num = (MemoryPackSerializer.release ? 26 : 48);
					break;
				case 4:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0788;
				case 23:
					{
						if (4 <= b)
						{
							num = 10;
							break;
						}
						goto IL_077c;
					}
					IL_0435:
					num = 34;
					break;
					IL_0344:
					num = 55;
					break;
					IL_077c:
					num = 5;
					break;
					IL_07db:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 13 : 46);
						break;
					}
					goto IL_01d8;
					IL_04e6:
					num = 42;
					break;
					IL_0788:
					num = 37;
					break;
					IL_0903:
					num = 23;
					break;
					IL_01d8:
					num = 17;
					break;
					IL_0177:
					num = 0;
					break;
					IL_05d1:
					num = 9;
					break;
					IL_090f:
					num = 30;
					break;
					IL_053f:
					num = 1;
					break;
					IL_07a0:
					num = 16;
					break;
					IL_0429:
					num = 2;
					break;
					IL_01e4:
					num = 21;
					break;
					IL_0209:
					num = 41;
					break;
				}
			}
		}
	}
}
