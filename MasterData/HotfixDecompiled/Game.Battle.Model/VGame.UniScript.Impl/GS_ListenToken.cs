namespace VGame.UniScript.Impl
{
	[Name("监听Token", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/通用")]
	[Game.Base.UniScript.CanvasCore.Design.Description("监听Token变化事件，发生时触发Out。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_ListenToken : AGlobalScriptBase, IMemoryPackable<GS_ListenToken>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_ListenTokenFormatter : MemoryPackFormatter<GS_ListenToken>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ListenToken value)
			{
				GS_ListenToken.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_ListenToken value)
			{
				GS_ListenToken.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput output;

		static GS_ListenToken()
		{
			GS_ListenToken.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2114_default;
			__obf_state_2114_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ListenToken>())
				{
					goto __obf_state_2114_0;
				}
				goto IL_006b;
			__obf_state_2114_4:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ListenToken[]>())
				{
					goto __obf_state_2114_5;
				}
				goto IL_0044;
			__obf_state_2114_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_2114_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ListenToken>)(new GS_ListenTokenFormatter()));
				goto IL_006b;
			__obf_state_2114_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ListenToken[]>)(new ArrayFormatter<GS_ListenToken>()));
				goto IL_0044;
			__obf_state_2114_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_2114_2;
					}
					return;
				}
			IL_006b:
				goto __obf_state_2114_4;
			IL_0044:
				goto __obf_state_2114_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ListenToken? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_ListenToken? value)
		{
			int num = 28;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int num2 = default;
			int num3 = default;
			int iD = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 44:
					if ((1) <= b)
					{
						num = 21;
						break;
					}
					goto IL_0685;
				case 17:
					if (5 <= b)
					{
						num = 39;
						break;
					}
					goto IL_05d7;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 43;
						break;
					}
					goto IL_039b;
				case 45:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 14;
						break;
					}
					goto IL_039b;
				case 42:
					if (4 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0924;
				case 11:
					if (7 <= b)
					{
						num = 15;
						break;
					}
					return;
				case 21:
					value._UID = uID;
					goto IL_0685;
				case 0:
					num = ((value != null) ? 55 : 6);
					break;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_039b;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_039b;
				case 23:
					if (3 <= b)
					{
						num = 49;
						break;
					}
					goto IL_08a7;
				case 54:
					value = new GS_ListenToken();
					num = (MemoryPackSerializer.release ? 44 : 19);
					break;
				case 14:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 27;
						break;
					}
					goto IL_039b;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 3;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 7 : 7);
					num = 30;
					break;
				case 37:
					value._ID = iD;
					goto IL_07a6;
				case 2:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 29;
						break;
					}
					goto IL_039b;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 48;
						break;
					}
					goto IL_039b;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 53;
						break;
					}
					goto IL_039b;
				case 3:
					value = null;
					return;
				case 40:
					if (value == null)
					{
						goto IL_057f;
					}
					goto IL_090c;
				case 30:
					b2 = (byte)num3;
					num = ((b != b2) ? 10 : 32);
					break;
				case 51:
					value._grouptag = grouptag;
					goto IL_0176;
				case 34:
					if (2 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0203;
				case 50:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 25:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_057f;
				case 55:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_0691;
				case 26:
					value.nodeIndex = num2;
					return;
				case 38:
					if (6 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0109;
				case 24:
					if (7 <= b)
					{
						num = 26;
						break;
					}
					return;
				case 29:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 18;
						break;
					}
					goto IL_039b;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 31;
						break;
					}
					goto IL_039b;
				case 52:
					value._name = text;
					goto IL_0203;
				case 20:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_ListenToken)), ((b2)), ((b)));
					return;
				case 16:
					if (3 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0176;
				case 9:
					value._UID = uID;
					goto IL_037f;
				case 47:
					value._tag = text2;
					goto IL_0924;
				case 8:
					if (2 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0918;
				case 49:
					value._grouptag = grouptag;
					goto IL_08a7;
				case 5:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 45;
						break;
					}
					goto IL_039b;
				case 41:
					if (5 <= b)
					{
						num = 37;
						break;
					}
					goto IL_07a6;
				case 19:
					if ((1) <= b)
					{
						num = 9;
						break;
					}
					goto IL_037f;
				case 33:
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
					goto IL_090c;
				case 15:
					value.nodeIndex = num2;
					return;
				case 4:
					if (4 <= b)
					{
						num = 22;
						break;
					}
					goto IL_05bd;
				case 22:
					value._tag = text2;
					goto IL_05bd;
				case 32:
					num = ((value != null) ? 33 : 25);
					break;
				case 39:
					value._ID = iD;
					goto IL_05d7;
				case 7:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 2;
						break;
					}
					goto IL_039b;
				case 46:
					if (6 <= b)
					{
						num = 35;
						break;
					}
					goto IL_01bb;
				case 12:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 7;
						break;
					}
					goto IL_039b;
				case 10:
					num = ((b > b2) ? 20 : 0);
					break;
				case 36:
					value._inputPortValues = inputPortValues;
					goto IL_0109;
				case 35:
					value._inputPortValues = inputPortValues;
					goto IL_01bb;
				case 13:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 5;
						break;
					}
					goto IL_039b;
				case 1:
					value._name = text;
					goto IL_0918;
				case 6:
					{
						uID = null;
						text = null;
						grouptag = null;
						text2 = null;
						iD = 0;
						inputPortValues = null;
						num2 = 0;
						goto IL_0691;
					}
					IL_01bb:
					num = 11;
					break;
					IL_039b:
					num = 40;
					break;
					IL_07a6:
					num = 38;
					break;
					IL_05bd:
					num = 41;
					break;
					IL_0685:
					num = 8;
					break;
					IL_0918:
					num = 16;
					break;
					IL_037f:
					num = 34;
					break;
					IL_0924:
					num = 17;
					break;
					IL_0109:
					num = 24;
					break;
					IL_0691:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 13 : 12);
						break;
					}
					goto IL_039b;
					IL_05d7:
					num = 46;
					break;
					IL_08a7:
					num = 42;
					break;
					IL_0203:
					num = 23;
					break;
					IL_0176:
					num = 4;
					break;
					IL_090c:
					num = 50;
					break;
					IL_057f:
					num = 54;
					break;
				}
			}
		}
	}
}
