namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("手机/系统信息", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[StoryType(1)]
	[Color("E79038", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class SendSystemNode : SendPhoneMsgNode, IMemoryPackable<SendSystemNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class SendSystemNodeFormatter : MemoryPackFormatter<SendSystemNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SendSystemNode value)
			{
				SendSystemNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SendSystemNode value)
			{
				SendSystemNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("systemPhoneTextID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("系统消息ID", 0)]
		[MemoryPackOrder(3)]
		public int systemPhoneTextID;

		[fsSerializeAs("useMessageGroup")]
		[Game.Base.UniScript.CanvasCore.Design.Name("读取信息组", 0)]
		[Tooltip("勾选后，将使用信息组填充系统消息ID")]
		[MemoryPackOrder(4)]
		public bool useMessageGroup;

		[fsSerializeAs("messageGroupID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("信息组ID", 0)]
		[MemoryPackOrder(5)]
		public int messageGroupID;

		static SendSystemNode()
		{
			SendSystemNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_984_default;
			__obf_state_984_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_984_0;
				}
				goto IL_0180;
			__obf_state_984_2:
				if (!MemoryPackFormatterProvider.IsRegistered<SendSystemNode[]>())
				{
					goto __obf_state_984_7;
				}
				goto IL_0105;
			__obf_state_984_11:
				if (!MemoryPackFormatterProvider.IsRegistered<List<bool>>())
				{
					goto __obf_state_984_6;
				}
				return;
			__obf_state_984_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0180;
			__obf_state_984_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SendSystemNode[]>)(new ArrayFormatter<SendSystemNode>()));
				goto IL_0105;
			__obf_state_984_3:
				if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
				{
					goto __obf_state_984_8;
				}
				goto IL_00fa;
			__obf_state_984_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<bool>>)(new ListFormatter<bool>()));
				return;
			__obf_state_984_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
				goto IL_00fa;
			__obf_state_984_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				goto IL_011b;
			__obf_state_984_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SendSystemNode>())
				{
					goto __obf_state_984_1;
				}
				goto IL_0041;
			__obf_state_984_9:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_984_5;
				}
				goto IL_011b;
			__obf_state_984_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SendSystemNode>)(new SendSystemNodeFormatter()));
					goto IL_0041;
				}
			IL_0180:
				goto __obf_state_984_9;
			IL_0041:
				goto __obf_state_984_2;
			IL_011b:
				goto __obf_state_984_3;
			IL_0105:
				goto __obf_state_984_4;
			IL_00fa:
				goto __obf_state_984_11;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SendSystemNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (24) : ExprUtility.Xor((-1461353317), (-1461353341)));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteValue(in value.choiceIds);
			writer.WriteValue(in value.choiceNames);
			writer.WriteUnmanaged(in value.senderID, in value.reject, in value.systemPhoneTextID, in value.useMessageGroup, in value.messageGroupID, in value.nodeIndex, in value.noticeRejectDelay, in value.msgRead, in value.msgDelayMS, in value.friendID, in value.toID, in value.skipAsDefault, in value.msgOptionsDelayMS);
			writer.WriteValue(in value.sendChoices);
			writer.WriteUnmanaged(in value.isDynamicFriend, in value.msgInputDelayMS);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SendSystemNode? value)
		{
			int num = 46;
			byte b = default;
			int num7 = default;
			List<string> list = default;
			bool flag5 = default;
			int num8 = default;
			bool flag4 = default;
			int iD = default;
			List<int> list2 = default;
			int num3 = default;
			bool flag3 = default;
			long num2 = default;
			int num4 = default;
			bool flag = default;
			List<bool> list3 = default;
			long num10 = default;
			int num5 = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			int num9 = default;
			int num13 = default;
			bool flag2 = default;
			int num6 = default;
			long num11 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				int num12;
				switch (num)
				{
				case 122:
					if (ExprUtility.Xor((-1461353317), (-1461353341)) <= b)
					{
						num = 12;
						break;
					}
					return;
				case 44:
					if (17 <= b)
					{
						num = 5;
						break;
					}
					goto IL_07d4;
				case 79:
					num = ((value == null) ? 68 : 39);
					break;
				case 123:
					num12 = ExprUtility.Xor((-1461353317), (-1461353341));
					goto IL_1cd0;
				case 116:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num7)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 101;
						break;
					}
					goto IL_1b10;
				case 60:
					value = null;
					return;
				case 103:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 138;
						break;
					}
					goto IL_1b10;
				case 87:
					if (9 <= b)
					{
						num = 94;
						break;
					}
					goto IL_029f;
				case 24:
					if (18 <= b)
					{
						num = 2;
						break;
					}
					goto IL_1c3f;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != 8)
					{
						num = 130;
						break;
					}
					goto IL_1b10;
				case 133:
					if (13 <= b)
					{
						num = 83;
						break;
					}
					goto IL_153f;
				case 75:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 45;
						break;
					}
					goto IL_04e3;
				case 139:
					if (22 <= b)
					{
						num = 124;
						break;
					}
					goto IL_0b78;
				case 6:
					if (19 <= b)
					{
						num = 132;
						break;
					}
					goto IL_0ac1;
				case 1:
					if (2 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0cea;
				case 129:
					value._UID = uID;
					goto IL_0491;
				case 107:
					value.skipAsDefault = flag5;
					goto IL_0f1a;
				case 33:
					if (ExprUtility.Multiply((-1705688535), (-2088206810)) <= b)
					{
						num = 76;
						break;
					}
					goto IL_03de;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num8)));
					if (b != 11)
					{
						num = 120;
						break;
					}
					goto IL_1b10;
				case 63:
					if (5 <= b)
					{
						num = 152;
						break;
					}
					goto IL_16eb;
				case 101:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 16)
					{
						num = 157;
						break;
					}
					goto IL_1b10;
				case 147:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 146;
						break;
					}
					goto IL_1b10;
				case 73:
					if ((1) <= b)
					{
						num = 99;
						break;
					}
					goto IL_116d;
				case 138:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 37;
						break;
					}
					goto IL_1b10;
				case 43:
					value.choiceIds = list2;
					goto IL_13b9;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != ExprUtility.Multiply((-875938825), (1760768908)))
					{
						num = 108;
						break;
					}
					goto IL_1b10;
				case 82:
					if (11 <= b)
					{
						num = 90;
						break;
					}
					goto IL_0515;
				case 141:
					value.nodeIndex = num3;
					goto IL_0842;
				case 104:
					if ((12) <= b)
					{
						num = 3;
						break;
					}
					goto IL_1b65;
				case 45:
					value.reject = flag3;
					goto IL_04e3;
				case 112:
					if (23 <= b)
					{
						num = 72;
						break;
					}
					goto IL_074a;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != 8)
					{
						num = 65;
						break;
					}
					goto IL_1b10;
				case 40:
					value = new SendSystemNode();
					num = (MemoryPackSerializer.release ? 73 : 14);
					break;
				case 91:
					if ((12) <= b)
					{
						num = 8;
						break;
					}
					goto IL_1433;
				case 17:
					if (9 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0a8b;
				case 0:
					if (4 <= b)
					{
						num = 106;
						break;
					}
					goto IL_0f31;
				case 102:
					value.msgDelayMS = num2;
					goto IL_0756;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 13)
					{
						num = 70;
						break;
					}
					goto IL_1b10;
				case 3:
					value.useMessageGroup = flag;
					goto IL_1b65;
				case 146:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 145;
						break;
					}
					goto IL_1b10;
				case 97:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 158;
						break;
					}
					goto IL_1b10;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num7)));
					if (b != ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 142;
						break;
					}
					goto IL_1b10;
				case 124:
					value.sendChoices = list3;
					goto IL_0b78;
				case 100:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num10)));
					if (b != 21)
					{
						num = 121;
						break;
					}
					goto IL_1b10;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					if (b != 18)
					{
						num = 18;
						break;
					}
					goto IL_1b10;
				case 29:
					value._name = text2;
					goto IL_0cea;
				case 135:
					if (18 <= b)
					{
						num = 80;
						break;
					}
					goto IL_02fe;
				case 49:
					if (10 <= b)
					{
						num = 71;
						break;
					}
					goto IL_0f82;
				case 58:
					if (13 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0fb3;
				case 93:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 23;
						break;
					}
					goto IL_1b10;
				case 15:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 96;
						break;
					}
					goto IL_0fcb;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list2)));
					if (b != 7)
					{
						num = 31;
						break;
					}
					goto IL_1b10;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != 20)
					{
						num = 100;
						break;
					}
					goto IL_1b10;
				case 62:
					if (21 <= b)
					{
						num = 159;
						break;
					}
					goto IL_076e;
				case 137:
					num = ((b <= b2) ? 30 : 19);
					break;
				case 76:
					value.sendChoices = list3;
					goto IL_03de;
				case 81:
					value._grouptag = grouptag;
					goto IL_0b54;
				case 84:
					if (16 <= b)
					{
						num = 57;
						break;
					}
					goto IL_0d25;
				case 96:
					value.nodeIndex = num3;
					goto IL_0fcb;
				case 159:
					value.msgOptionsDelayMS = num10;
					goto IL_076e;
				case 151:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num9)));
					if (b != ExprUtility.Add((-603827156), (603827175)))
					{
						num = 67;
						break;
					}
					goto IL_1b10;
				case 105:
					b2 = (byte)num13;
					num = ((b == b2) ? 79 : 137);
					break;
				case 72:
					value.isDynamicFriend = flag2;
					goto IL_074a;
				case 57:
					value.msgRead = flag4;
					goto IL_0d25;
				case 118:
					if (3 <= b)
					{
						num = 111;
						break;
					}
					goto IL_0a0f;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num8)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 131;
						break;
					}
					goto IL_1b10;
				case 95:
					value.toID = num9;
					goto IL_0b9e;
				case 154:
					if (value == null)
					{
						goto IL_0407;
					}
					goto IL_09ac;
				case 92:
					value.msgOptionsDelayMS = num10;
					goto IL_0293;
				case 98:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 117;
						break;
					}
					goto IL_1b10;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					if (b != 18)
					{
						num = 151;
						break;
					}
					goto IL_1b10;
				case 22:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 97;
						break;
					}
					goto IL_1b10;
				case 5:
					value.msgDelayMS = num2;
					goto IL_07d4;
				case 80:
					value.friendID = num5;
					goto IL_02fe;
				case 156:
					if (6 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0b60;
				case 113:
					if (11 <= b)
					{
						num = 21;
						break;
					}
					goto IL_041f;
				case 111:
					value._grouptag = grouptag;
					goto IL_0a0f;
				case 52:
					if (14 <= b)
					{
						num = 141;
						break;
					}
					goto IL_0842;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					if (b != 9)
					{
						num = 134;
						break;
					}
					goto IL_1b10;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num11)));
					if (b != (24))
					{
					}
					goto IL_1b10;
				case 55:
					if (2 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0af3;
				case 142:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 16)
					{
						num = 153;
						break;
					}
					goto IL_1b10;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 23)
					{
						num = 127;
						break;
					}
					goto IL_1b10;
				case 125:
					value.isDynamicFriend = flag2;
					goto IL_1af7;
				case 143:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 109;
						break;
					}
					goto IL_16aa;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<bool>?*)((UIntPtr)(&list3)));
					if (b != 22)
					{
						num = 32;
						break;
					}
					goto IL_1b10;
				case 19:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SendSystemNode)), ((b2)), ((b)));
					return;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num9)));
					if (b != 19)
					{
						num = 34;
						break;
					}
					goto IL_1b10;
				case 86:
					value.msgInputDelayMS = num11;
					return;
				case 25:
					if ((24) <= b)
					{
						num = 86;
						break;
					}
					return;
				case 10:
					if (20 <= b)
					{
						num = 107;
						break;
					}
					goto IL_0f1a;
				case 114:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 10)
					{
						num = 66;
						break;
					}
					goto IL_1b10;
				case 89:
					value.msgRead = flag4;
					goto IL_0eea;
				case 152:
					value._ID = iD;
					goto IL_16eb;
				case 106:
					value._tag = text;
					goto IL_0f31;
				case 70:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 14)
					{
						num = 116;
						break;
					}
					goto IL_1b10;
				case 136:
					value.skipAsDefault = flag5;
					goto IL_0db9;
				case 28:
					if (16 <= b)
					{
						num = 89;
						break;
					}
					goto IL_0eea;
				case 109:
					value.noticeRejectDelay = num7;
					goto IL_16aa;
				case 155:
					if (23 <= b)
					{
						num = 125;
						break;
					}
					goto IL_1af7;
				case 149:
					value.choiceIds = list2;
					goto IL_13e1;
				case 21:
					value.systemPhoneTextID = num8;
					goto IL_041f;
				case 48:
					value.senderID = num6;
					goto IL_0a8b;
				case 38:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					list2 = null;
					list = null;
					num6 = 0;
					flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num8 = 0;
					flag = (byte)(0) != 0;
					num4 = 0;
					num3 = 0;
					num7 = 0;
					flag4 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = 0;
					num5 = 0;
					num9 = 0;
					flag5 = (byte)(0) != 0;
					num10 = ExprUtility.Multiply((-1691519837), (0));
					list3 = null;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num11 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0fa8;
				case 153:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num2)));
					if (b != 17)
					{
						num = 9;
						break;
					}
					goto IL_1b10;
				case 2:
					value.friendID = num5;
					goto IL_1c3f;
				case 78:
					if (4 <= b)
					{
						num = 47;
						break;
					}
					goto IL_11f8;
				case 127:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num11)));
					_ = 24;
					goto IL_1b10;
				case 12:
					value.msgInputDelayMS = num11;
					return;
				case 120:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 85;
						break;
					}
					goto IL_1b10;
				case 145:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 93;
						break;
					}
					goto IL_1b10;
				case 90:
					value.systemPhoneTextID = num8;
					goto IL_0515;
				case 131:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != (12))
					{
						num = 35;
						break;
					}
					goto IL_1b10;
				case 119:
					if (8 <= b)
					{
						num = 140;
						break;
					}
					goto IL_049d;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 74 : 123);
					}
					else
					{
						num = 60;
					}
					break;
				case 130:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					if (b != 9)
					{
						num = 114;
						break;
					}
					goto IL_1b10;
				case 88:
					if (5 <= b)
					{
						num = 126;
						break;
					}
					goto IL_09f7;
				case 148:
					if (21 <= b)
					{
						num = 92;
						break;
					}
					goto IL_0293;
				case 14:
					if ((1) <= b)
					{
						num = 129;
						break;
					}
					goto IL_0491;
				case 108:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num10)));
					if (b != 21)
					{
						num = 27;
						break;
					}
					goto IL_1b10;
				case 51:
					if (8 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0f9c;
				case 117:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 147;
						break;
					}
					goto IL_1b10;
				case 61:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 150;
						break;
					}
					goto IL_0906;
				case 16:
					if (17 <= b)
					{
						num = 102;
						break;
					}
					goto IL_0756;
				case 26:
					value.messageGroupID = num4;
					goto IL_0fb3;
				case 53:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.choiceIds = list2;
					value.choiceNames = list;
					value.senderID = num6;
					value.reject = flag3;
					value.systemPhoneTextID = num8;
					value.useMessageGroup = flag;
					value.messageGroupID = num4;
					value.nodeIndex = num3;
					value.noticeRejectDelay = num7;
					value.msgRead = flag4;
					value.msgDelayMS = num2;
					value.friendID = num5;
					value.toID = num9;
					value.skipAsDefault = flag5;
					value.msgOptionsDelayMS = num10;
					value.sendChoices = list3;
					value.isDynamicFriend = flag2;
					value.msgInputDelayMS = num11;
					return;
				case 74:
					num12 = 24;
					goto IL_1cd0;
				case 71:
					value.reject = flag3;
					goto IL_0f82;
				case 134:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 10)
					{
						num = 20;
						break;
					}
					goto IL_1b10;
				case 41:
					if (7 <= b)
					{
						num = 149;
						break;
					}
					goto IL_13e1;
				case 110:
					if (3 <= b)
					{
						num = 81;
						break;
					}
					goto IL_0b54;
				case 115:
					if (7 <= b)
					{
						num = 43;
						break;
					}
					goto IL_13b9;
				case 68:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					list2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool, int, bool, int, int, int, bool, long, int, int, bool, long>(out *(int*)((UIntPtr)(&num6)), out *(bool*)((UIntPtr)(&flag3)), out *(int*)((UIntPtr)(&num8)), out *(bool*)((UIntPtr)(&flag)), out *(int*)((UIntPtr)(&num4)), out *(int*)((UIntPtr)(&num3)), out *(int*)((UIntPtr)(&num7)), out *(bool*)((UIntPtr)(&flag4)), out *(long*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&num5)), out *(int*)((UIntPtr)(&num9)), out *(bool*)((UIntPtr)(&flag5)), out *(long*)((UIntPtr)(&num10)));
					list3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<bool>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, long>(out *(bool*)((UIntPtr)(&flag2)), out *(long*)((UIntPtr)(&num11)));
					goto IL_0407;
				case 128:
					if (19 <= b)
					{
						num = 95;
						break;
					}
					goto IL_0b9e;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 69;
						break;
					}
					goto IL_1b10;
				case 50:
					value._inputPortValues = inputPortValues;
					goto IL_0b60;
				case 30:
					num = ((value != null) ? 59 : 38);
					break;
				case 85:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 13)
					{
						num = 77;
						break;
					}
					goto IL_1b10;
				case 59:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list2 = value.choiceIds;
					list = value.choiceNames;
					num6 = value.senderID;
					flag3 = value.reject;
					num8 = value.systemPhoneTextID;
					flag = value.useMessageGroup;
					num4 = value.messageGroupID;
					num3 = value.nodeIndex;
					num7 = value.noticeRejectDelay;
					flag4 = value.msgRead;
					num2 = value.msgDelayMS;
					num5 = value.friendID;
					num9 = value.toID;
					flag5 = value.skipAsDefault;
					num10 = value.msgOptionsDelayMS;
					list3 = value.sendChoices;
					flag2 = value.isDynamicFriend;
					num11 = value.msgInputDelayMS;
					goto IL_0fa8;
				case 56:
					value._inputPortValues = inputPortValues;
					goto IL_0a03;
				case 126:
					value._ID = iD;
					goto IL_09f7;
				case 132:
					value.toID = num9;
					goto IL_0ac1;
				case 121:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<bool>?*)((UIntPtr)(&list3)));
					if (b != ExprUtility.Multiply((-1705688535), (-2088206810)))
					{
						num = 144;
						break;
					}
					goto IL_1b10;
				case 39:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list2 = value.choiceIds;
					list = value.choiceNames;
					num6 = value.senderID;
					flag3 = value.reject;
					num8 = value.systemPhoneTextID;
					flag = value.useMessageGroup;
					num4 = value.messageGroupID;
					num3 = value.nodeIndex;
					num7 = value.noticeRejectDelay;
					flag4 = value.msgRead;
					num2 = value.msgDelayMS;
					num5 = value.friendID;
					num9 = value.toID;
					flag5 = value.skipAsDefault;
					num10 = value.msgOptionsDelayMS;
					list3 = value.sendChoices;
					flag2 = value.isDynamicFriend;
					num11 = value.msgInputDelayMS;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num8)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num7)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num9)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num10)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<bool>?*)((UIntPtr)(&list3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num11)));
					goto IL_09ac;
				case 150:
					value.noticeRejectDelay = num7;
					goto IL_0906;
				case 7:
					value.choiceNames = list;
					goto IL_0f9c;
				case 94:
					value.senderID = num6;
					goto IL_029f;
				case 54:
					value._name = text2;
					goto IL_0af3;
				case 158:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 103;
						break;
					}
					goto IL_1b10;
				case 13:
					if (6 <= b)
					{
						num = 56;
						break;
					}
					goto IL_0a03;
				case 144:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 23)
					{
						num = 11;
						break;
					}
					goto IL_1b10;
				case 8:
					value.useMessageGroup = flag;
					goto IL_1433;
				case 83:
					value.messageGroupID = num4;
					goto IL_153f;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list2)));
					if (b != 7)
					{
						num = 42;
						break;
					}
					goto IL_1b10;
				case 99:
					value._UID = uID;
					goto IL_116d;
				case 47:
					value._tag = text;
					goto IL_11f8;
				case 140:
					value.choiceNames = list;
					goto IL_049d;
				case 77:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != ExprUtility.Add((1343776737), (-1343776723)))
					{
						num = 36;
						break;
					}
					goto IL_1b10;
				case 157:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num2)));
					if (b != 17)
					{
						num = 4;
						break;
					}
					goto IL_1b10;
				case 64:
					{
						if (20 <= b)
						{
							num = 136;
							break;
						}
						goto IL_0db9;
					}
					IL_0f82:
					num = 82;
					break;
					IL_02fe:
					num = 128;
					break;
					IL_0cea:
					num = 118;
					break;
					IL_0a03:
					num = 41;
					break;
					IL_0ac1:
					num = 10;
					break;
					IL_0906:
					num = 28;
					break;
					IL_0756:
					num = 135;
					break;
					IL_0f9c:
					num = 87;
					break;
					IL_0b78:
					num = 155;
					break;
					IL_0f31:
					num = 63;
					break;
					IL_09f7:
					num = 13;
					break;
					IL_0a8b:
					num = 75;
					break;
					IL_1b10:
					num = 154;
					break;
					IL_1433:
					num = 58;
					break;
					IL_049d:
					num = 17;
					break;
					IL_04e3:
					num = 113;
					break;
					IL_11f8:
					num = 88;
					break;
					IL_0fa8:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 98 : 22);
						break;
					}
					goto IL_1b10;
					IL_153f:
					num = 52;
					break;
					IL_074a:
					num = 25;
					break;
					IL_13e1:
					num = 51;
					break;
					IL_0db9:
					num = 62;
					break;
					IL_1b65:
					num = 133;
					break;
					IL_0eea:
					num = 16;
					break;
					IL_0842:
					num = 143;
					break;
					IL_1cd0:
					num13 = num12;
					num = 105;
					break;
					IL_0515:
					num = 91;
					break;
					IL_16aa:
					num = 84;
					break;
					IL_1af7:
					num = 122;
					break;
					IL_13b9:
					num = 119;
					break;
					IL_0af3:
					num = 110;
					break;
					IL_041f:
					num = 104;
					break;
					IL_1c3f:
					num = 6;
					break;
					IL_0b60:
					num = 115;
					break;
					IL_116d:
					num = 55;
					break;
					IL_0293:
					num = 139;
					break;
					IL_09ac:
					num = 53;
					break;
					IL_0407:
					num = 40;
					break;
					IL_0b9e:
					num = 64;
					break;
					IL_0a0f:
					num = 0;
					break;
					IL_029f:
					num = 49;
					break;
					IL_16eb:
					num = 156;
					break;
					IL_0d25:
					num = 44;
					break;
					IL_0b54:
					num = 78;
					break;
					IL_07d4:
					num = 24;
					break;
					IL_076e:
					num = 33;
					break;
					IL_03de:
					num = 112;
					break;
					IL_0f1a:
					num = 148;
					break;
					IL_0fcb:
					num = 61;
					break;
					IL_0491:
					num = 1;
					break;
					IL_0fb3:
					num = 15;
					break;
				}
			}
		}
	}
}
