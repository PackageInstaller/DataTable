namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("手机/表情包信息", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[StoryType(1)]
	[Color("E79038", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class SendEmojiNode : SendPhoneMsgNode, IMemoryPackable<SendEmojiNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class SendEmojiNodeFormatter : MemoryPackFormatter<SendEmojiNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SendEmojiNode value)
			{
				SendEmojiNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SendEmojiNode value)
			{
				SendEmojiNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("emojiID")]
		[HideInInspector]
		[MemoryPackOrder(3)]
		public int emojiID;

		[fsSerializeAs("useMessageGroup")]
		[Game.Base.UniScript.CanvasCore.Design.Name("读取信息组", 0)]
		[Tooltip("勾选后，文字消息ID为信息组ID")]
		[MemoryPackOrder(4)]
		public bool useMessageGroup;

		[fsSerializeAs("messageGroupID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("信息组ID", 0)]
		[MemoryPackOrder(5)]
		public int messageGroupID;

		static SendEmojiNode()
		{
			SendEmojiNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_976_default;
			__obf_state_976_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				goto IL_009a;
			__obf_state_976_4:
				if (!MemoryPackFormatterProvider.IsRegistered<SendEmojiNode[]>())
				{
					goto __obf_state_976_3;
				}
				goto IL_0150;
			__obf_state_976_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SendEmojiNode>())
				{
					goto __obf_state_976_6;
				}
				goto IL_0145;
			__obf_state_976_11:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00e3;
			__obf_state_976_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SendEmojiNode>)(new SendEmojiNodeFormatter()));
				goto IL_0145;
			__obf_state_976_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<bool>>)(new ListFormatter<bool>()));
				return;
			__obf_state_976_5:
				if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
				{
					goto __obf_state_976_9;
				}
				goto IL_00b9;
			__obf_state_976_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SendEmojiNode[]>)(new ArrayFormatter<SendEmojiNode>()));
				goto IL_0150;
			__obf_state_976_0:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_976_2;
				}
				goto IL_009a;
			__obf_state_976_8:
				if (!MemoryPackFormatterProvider.IsRegistered<List<bool>>())
				{
					goto __obf_state_976_1;
				}
				return;
			__obf_state_976_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
				goto IL_00b9;
			__obf_state_976_7:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_976_11;
					}
					goto IL_00e3;
				}
			IL_0145:
				goto __obf_state_976_4;
			IL_009a:
				goto __obf_state_976_5;
			IL_0150:
				goto __obf_state_976_7;
			IL_00b9:
				goto __obf_state_976_8;
			IL_00e3:
				goto __obf_state_976_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SendEmojiNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.senderID, in value.reject, in value.emojiID, in value.useMessageGroup, in value.messageGroupID, in value.nodeIndex, in value.noticeRejectDelay, in value.msgRead, in value.msgDelayMS, in value.friendID, in value.toID, in value.skipAsDefault, in value.msgOptionsDelayMS);
			writer.WriteValue(in value.sendChoices);
			writer.WriteUnmanaged(in value.isDynamicFriend, in value.msgInputDelayMS);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SendEmojiNode? value)
		{
			int num = 102;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			List<int> list = default;
			List<string> list2 = default;
			int num2 = default;
			bool flag2 = default;
			int num3 = default;
			bool flag = default;
			int num4 = default;
			int num5 = default;
			int num6 = default;
			bool flag3 = default;
			long num7 = default;
			int num8 = default;
			int num9 = default;
			bool flag4 = default;
			long num10 = default;
			List<bool> list3 = default;
			bool flag5 = default;
			long num11 = default;
			byte b = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b2 = default;
			int num13 = default;
			while (true)
			{
				int num12;
				switch (num)
				{
				case 84:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.choiceIds = list;
					value.choiceNames = list2;
					value.senderID = num2;
					value.reject = flag2;
					value.emojiID = num3;
					value.useMessageGroup = flag;
					value.messageGroupID = num4;
					value.nodeIndex = num5;
					value.noticeRejectDelay = num6;
					value.msgRead = flag3;
					value.msgDelayMS = num7;
					value.friendID = num8;
					value.toID = num9;
					value.skipAsDefault = flag4;
					value.msgOptionsDelayMS = num10;
					value.sendChoices = list3;
					value.isDynamicFriend = flag5;
					value.msgInputDelayMS = num11;
					return;
				case 14:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 50;
						break;
					}
					goto IL_0656;
				case 51:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 59;
						break;
					}
					goto IL_0b13;
				case 77:
					if (16 <= b)
					{
						num = 68;
						break;
					}
					goto IL_0d05;
				case 117:
					value.senderID = num2;
					goto IL_193c;
				case 99:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 109;
						break;
					}
					goto IL_1777;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num9)));
					if (b != ExprUtility.Add((-603827156), (603827175)))
					{
						num = 148;
						break;
					}
					goto IL_1777;
				case 41:
					if (11 <= b)
					{
						num = 128;
						break;
					}
					goto IL_03ff;
				case 136:
					if (9 <= b)
					{
						num = 117;
						break;
					}
					goto IL_193c;
				case 76:
					value._UID = uID;
					goto IL_0369;
				case 155:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list)));
					if (b != 7)
					{
						num = 52;
						break;
					}
					goto IL_1777;
				case 116:
					value = null;
					return;
				case 74:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<bool>?*)((UIntPtr)(&list3)));
					if (b != ExprUtility.Multiply((-1705688535), (-2088206810)))
					{
						num = 7;
						break;
					}
					goto IL_1777;
				case 78:
					value._grouptag = grouptag;
					goto IL_1144;
				case 63:
					value.msgDelayMS = num7;
					goto IL_12ce;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 9)
					{
						num = 18;
						break;
					}
					goto IL_1777;
				case 104:
					value.messageGroupID = num4;
					goto IL_1415;
				case 114:
					value.sendChoices = list3;
					goto IL_16eb;
				case 119:
					value._grouptag = grouptag;
					goto IL_176b;
				case 36:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 99;
						break;
					}
					goto IL_1777;
				case 1:
					if (20 <= b)
					{
						num = 137;
						break;
					}
					goto IL_1703;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != 23)
					{
						num = 39;
						break;
					}
					goto IL_1777;
				case 81:
					value.msgOptionsDelayMS = num10;
					goto IL_1029;
				case 9:
					value._ID = iD;
					goto IL_1315;
				case 123:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num7)));
					if (b != 17)
					{
						num = 20;
						break;
					}
					goto IL_1777;
				case 3:
					if (14 <= b)
					{
						num = 140;
						break;
					}
					goto IL_0b1f;
				case 157:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 127;
						break;
					}
					goto IL_1777;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 159 : 45);
					}
					else
					{
						num = 116;
					}
					break;
				case 132:
					value.noticeRejectDelay = num6;
					goto IL_0589;
				case 158:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != (12))
					{
						num = 28;
						break;
					}
					goto IL_1777;
				case 128:
					value.emojiID = num3;
					goto IL_03ff;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num10)));
					if (b != 21)
					{
						num = 11;
						break;
					}
					goto IL_1777;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					if (b != 14)
					{
						num = 43;
						break;
					}
					goto IL_1777;
				case 48:
					value.toID = num9;
					goto IL_0847;
				case 135:
					value.reject = flag2;
					goto IL_1166;
				case 156:
					value._UID = uID;
					goto IL_0521;
				case 137:
					value.skipAsDefault = flag4;
					goto IL_1703;
				case 23:
					value.skipAsDefault = flag4;
					goto IL_1a4e;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 144;
						break;
					}
					goto IL_1777;
				case 108:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num7)));
					if (b != 17)
					{
						num = 21;
						break;
					}
					goto IL_1777;
				case 153:
					if (3 <= b)
					{
						num = 78;
						break;
					}
					goto IL_1144;
				case 62:
					if (10 <= b)
					{
						num = 105;
						break;
					}
					goto IL_172a;
				case 143:
					if (22 <= b)
					{
						num = 131;
						break;
					}
					goto IL_16ab;
				case 151:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 16)
					{
						num = 108;
						break;
					}
					goto IL_1777;
				case 33:
					if ((12) <= b)
					{
						num = 101;
						break;
					}
					goto IL_0795;
				case 80:
					value.choiceNames = list2;
					goto IL_1c65;
				case 106:
					if (16 <= b)
					{
						num = 115;
						break;
					}
					goto IL_0726;
				case 103:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					list = null;
					list2 = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					flag = (byte)(0) != 0;
					num4 = 0;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					num6 = 0;
					flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num7 = ExprUtility.Multiply((-1691519837), (0));
					num8 = ExprUtility.Multiply((-1691519837), (0));
					num9 = 0;
					flag4 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num10 = ExprUtility.Multiply((-1691519837), (0));
					list3 = null;
					flag5 = (byte)(0) != 0;
					num11 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_12f3;
				case 93:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 157;
						break;
					}
					goto IL_1777;
				case 26:
					num = ((value == null) ? 103 : 15);
					break;
				case 144:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 82;
						break;
					}
					goto IL_1777;
				case 141:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 44;
						break;
					}
					goto IL_1777;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<bool>?*)((UIntPtr)(&list3)));
					if (b != 22)
					{
						num = 38;
						break;
					}
					goto IL_1777;
				case 73:
					value.senderID = num2;
					goto IL_04f9;
				case 35:
					value.msgInputDelayMS = num11;
					return;
				case 133:
					value.choiceIds = list;
					goto IL_1138;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 89;
						break;
					}
					goto IL_1777;
				case 31:
					if (20 <= b)
					{
						num = 23;
						break;
					}
					goto IL_1a4e;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 49;
						break;
					}
					goto IL_1777;
				case 79:
					value.msgInputDelayMS = num11;
					return;
				case 87:
					if (value != null)
					{
						goto IL_03e7;
					}
					goto IL_068a;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num8)));
					if (b != 18)
					{
						num = 60;
						break;
					}
					goto IL_1777;
				case 113:
					value.friendID = num8;
					goto IL_0c1b;
				case 145:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_1cc6;
				case 98:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.choiceIds;
					list2 = value.choiceNames;
					num2 = value.senderID;
					flag2 = value.reject;
					num3 = value.emojiID;
					flag = value.useMessageGroup;
					num4 = value.messageGroupID;
					num5 = value.nodeIndex;
					num6 = value.noticeRejectDelay;
					flag3 = value.msgRead;
					num7 = value.msgDelayMS;
					num8 = value.friendID;
					num9 = value.toID;
					flag4 = value.skipAsDefault;
					num10 = value.msgOptionsDelayMS;
					list3 = value.sendChoices;
					flag5 = value.isDynamicFriend;
					num11 = value.msgInputDelayMS;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num7)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num8)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num9)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num10)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<bool>?*)((UIntPtr)(&list3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num11)));
					goto IL_03e7;
				case 85:
					if (10 <= b)
					{
						num = 135;
						break;
					}
					goto IL_1166;
				case 16:
					if ((1) <= b)
					{
						num = 156;
						break;
					}
					goto IL_0521;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num9)));
					if (b != ExprUtility.Add((-603827156), (603827175)))
					{
						num = 17;
						break;
					}
					goto IL_1777;
				case 29:
					if (22 <= b)
					{
						num = 114;
						break;
					}
					goto IL_16eb;
				case 138:
					if (23 <= b)
					{
						num = 65;
						break;
					}
					goto IL_043d;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num10)));
					if (b != 21)
					{
						num = 74;
						break;
					}
					goto IL_1777;
				case 69:
					if (3 <= b)
					{
						num = 119;
						break;
					}
					goto IL_176b;
				case 100:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 120;
						break;
					}
					goto IL_086d;
				case 54:
					value.choiceNames = list2;
					goto IL_1a36;
				case 159:
					num12 = ExprUtility.Xor((-1461353317), (-1461353341));
					goto IL_1d06;
				case 130:
					if (6 <= b)
					{
						num = 88;
						break;
					}
					goto IL_155d;
				case 92:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 76;
						break;
					}
					goto IL_0369;
				case 58:
					if (19 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0847;
				case 118:
					value.toID = num9;
					goto IL_1392;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 10)
					{
						num = 75;
						break;
					}
					goto IL_1777;
				case 127:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 141;
						break;
					}
					goto IL_1777;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					if (b != ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 151;
						break;
					}
					goto IL_1777;
				case 95:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					list2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool, int, bool, int, int, int, bool, long, int, int, bool, long>(out *(int*)((UIntPtr)(&num2)), out *(bool*)((UIntPtr)(&flag2)), out *(int*)((UIntPtr)(&num3)), out *(bool*)((UIntPtr)(&flag)), out *(int*)((UIntPtr)(&num4)), out *(int*)((UIntPtr)(&num5)), out *(int*)((UIntPtr)(&num6)), out *(bool*)((UIntPtr)(&flag3)), out *(long*)((UIntPtr)(&num7)), out *(int*)((UIntPtr)(&num8)), out *(int*)((UIntPtr)(&num9)), out *(bool*)((UIntPtr)(&flag4)), out *(long*)((UIntPtr)(&num10)));
					list3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<bool>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, long>(out *(bool*)((UIntPtr)(&flag5)), out *(long*)((UIntPtr)(&num11)));
					goto IL_068a;
				case 50:
					value._tag = text2;
					goto IL_0656;
				case 131:
					value.sendChoices = list3;
					goto IL_16ab;
				case 90:
					if (17 <= b)
					{
						num = 2;
						break;
					}
					goto IL_1948;
				case 32:
					if (9 <= b)
					{
						num = 73;
						break;
					}
					goto IL_04f9;
				case 71:
					value.messageGroupID = num4;
					goto IL_136e;
				case 68:
					value.msgRead = flag3;
					goto IL_0d05;
				case 86:
					if (23 <= b)
					{
						num = 46;
						break;
					}
					goto IL_1035;
				case 88:
					value._inputPortValues = inputPortValues;
					goto IL_155d;
				case 64:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 154;
						break;
					}
					goto IL_137a;
				case 154:
					value.useMessageGroup = flag;
					goto IL_137a;
				case 142:
					if (5 <= b)
					{
						num = 9;
						break;
					}
					goto IL_1315;
				case 124:
					value.nodeIndex = num5;
					goto IL_0425;
				case 10:
					value.friendID = num8;
					goto IL_0623;
				case 134:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 13)
					{
						num = 30;
						break;
					}
					goto IL_1777;
				case 22:
					num = ((value != null) ? 98 : 95);
					break;
				case 13:
					value.emojiID = num3;
					goto IL_0511;
				case 121:
					value._ID = iD;
					goto IL_13c6;
				case 42:
					if (14 <= b)
					{
						num = 124;
						break;
					}
					goto IL_0425;
				case 109:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 5;
						break;
					}
					goto IL_1777;
				case 12:
					b2 = (byte)num13;
					num = ((b != b2) ? 107 : 22);
					break;
				case 150:
					value.choiceIds = list;
					goto IL_0823;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num8)));
					if (b != 18)
					{
						num = 6;
						break;
					}
					goto IL_1777;
				case 56:
					value.msgOptionsDelayMS = num10;
					goto IL_1569;
				case 96:
					if (17 <= b)
					{
						num = 63;
						break;
					}
					goto IL_12ce;
				case 47:
					value._inputPortValues = inputPortValues;
					goto IL_0861;
				case 53:
					if (2 <= b)
					{
						num = 97;
						break;
					}
					goto IL_1386;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != 23)
					{
						num = 61;
						break;
					}
					goto IL_1777;
				case 147:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 16)
					{
						num = 123;
						break;
					}
					goto IL_1777;
				case 139:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 36;
						break;
					}
					goto IL_1777;
				case 8:
					value._name = text;
					goto IL_1cc6;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != (12))
					{
						num = 134;
						break;
					}
					goto IL_1777;
				case 146:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 147;
						break;
					}
					goto IL_1777;
				case 66:
					if (5 <= b)
					{
						num = 121;
						break;
					}
					goto IL_13c6;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 13)
					{
						num = 25;
						break;
					}
					goto IL_1777;
				case 4:
					if (18 <= b)
					{
						num = 113;
						break;
					}
					goto IL_0c1b;
				case 115:
					value.msgRead = flag3;
					goto IL_0726;
				case 37:
					if (8 <= b)
					{
						num = 54;
						break;
					}
					goto IL_1a36;
				case 70:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SendEmojiNode)), ((b2)), ((b)));
					return;
				case 110:
					if (13 <= b)
					{
						num = 71;
						break;
					}
					goto IL_136e;
				case 34:
					if (7 <= b)
					{
						num = 133;
						break;
					}
					goto IL_1138;
				case 82:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list)));
					if (b != 7)
					{
						num = 129;
						break;
					}
					goto IL_1777;
				case 97:
					value._name = text;
					goto IL_1386;
				case 105:
					value.reject = flag2;
					goto IL_172a;
				case 125:
					if (6 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0861;
				case 107:
					num = ((b > b2) ? 70 : 26);
					break;
				case 55:
					if (19 <= b)
					{
						num = 118;
						break;
					}
					goto IL_1392;
				case 45:
					num12 = 24;
					goto IL_1d06;
				case 120:
					value.noticeRejectDelay = num6;
					goto IL_086d;
				case 112:
					if ((24) <= b)
					{
						num = 79;
						break;
					}
					return;
				case 89:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 11)
					{
						num = 19;
						break;
					}
					goto IL_1777;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list2)));
					if (b != 8)
					{
						num = 91;
						break;
					}
					goto IL_1777;
				case 65:
					value.isDynamicFriend = flag5;
					goto IL_043d;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num11)));
					ExprUtility.Xor((-1461353317), (-1461353341));
					goto IL_1777;
				case 46:
					value.isDynamicFriend = flag5;
					goto IL_1035;
				case 75:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 11)
					{
						num = 158;
						break;
					}
					goto IL_1777;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 20)
					{
						num = 40;
						break;
					}
					goto IL_1777;
				case 111:
					if (8 <= b)
					{
						num = 80;
						break;
					}
					goto IL_1c65;
				case 129:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list2)));
					if (b != 8)
					{
						num = 57;
						break;
					}
					goto IL_1777;
				case 94:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 132;
						break;
					}
					goto IL_0589;
				case 148:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != ExprUtility.Multiply((-875938825), (1760768908)))
					{
						num = 0;
						break;
					}
					goto IL_1777;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num11)));
					if (b != (24))
					{
					}
					goto IL_1777;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 155;
						break;
					}
					goto IL_1777;
				case 140:
					value.nodeIndex = num5;
					goto IL_0b1f;
				case 15:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.choiceIds;
					list2 = value.choiceNames;
					num2 = value.senderID;
					flag2 = value.reject;
					num3 = value.emojiID;
					flag = value.useMessageGroup;
					num4 = value.messageGroupID;
					num5 = value.nodeIndex;
					num6 = value.noticeRejectDelay;
					flag3 = value.msgRead;
					num7 = value.msgDelayMS;
					num8 = value.friendID;
					num9 = value.toID;
					flag4 = value.skipAsDefault;
					num10 = value.msgOptionsDelayMS;
					list3 = value.sendChoices;
					flag5 = value.isDynamicFriend;
					num11 = value.msgInputDelayMS;
					goto IL_12f3;
				case 149:
					if (11 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0511;
				case 24:
					if (21 <= b)
					{
						num = 81;
						break;
					}
					goto IL_1029;
				case 126:
					if (ExprUtility.Add((-225272162), (225272183)) <= b)
					{
						num = 56;
						break;
					}
					goto IL_1569;
				case 59:
					value._tag = text2;
					goto IL_0b13;
				case 27:
					if ((24) <= b)
					{
						num = 35;
						break;
					}
					return;
				case 152:
					if (7 <= b)
					{
						num = 150;
						break;
					}
					goto IL_0823;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					if (b != 14)
					{
						num = 146;
						break;
					}
					goto IL_1777;
				case 91:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 9)
					{
						num = 72;
						break;
					}
					goto IL_1777;
				case 2:
					value.msgDelayMS = num7;
					goto IL_1948;
				case 67:
					if (18 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0623;
				case 122:
					value = new SendEmojiNode();
					num = ((!MemoryPackSerializer.release) ? 16 : 92);
					break;
				case 101:
					value.useMessageGroup = flag;
					goto IL_0795;
				case 83:
					{
						if (13 <= b)
						{
							num = 104;
							break;
						}
						goto IL_1415;
					}
					IL_12f3:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 93 : 139);
						break;
					}
					goto IL_1777;
					IL_12ce:
					num = 67;
					break;
					IL_0726:
					num = 96;
					break;
					IL_1c65:
					num = 136;
					break;
					IL_1144:
					num = 14;
					break;
					IL_0795:
					num = 110;
					break;
					IL_16ab:
					num = 138;
					break;
					IL_172a:
					num = 41;
					break;
					IL_0d05:
					num = 90;
					break;
					IL_1a4e:
					num = 24;
					break;
					IL_0521:
					num = 145;
					break;
					IL_1166:
					num = 149;
					break;
					IL_0847:
					num = 31;
					break;
					IL_1386:
					num = 153;
					break;
					IL_0861:
					num = 152;
					break;
					IL_1569:
					num = 29;
					break;
					IL_0369:
					num = 53;
					break;
					IL_0823:
					num = 37;
					break;
					IL_13c6:
					num = 130;
					break;
					IL_0511:
					num = 33;
					break;
					IL_0589:
					num = 77;
					break;
					IL_0623:
					num = 58;
					break;
					IL_0425:
					num = 94;
					break;
					IL_137a:
					num = 83;
					break;
					IL_0656:
					num = 142;
					break;
					IL_1035:
					num = 112;
					break;
					IL_136e:
					num = 3;
					break;
					IL_03ff:
					num = 64;
					break;
					IL_1948:
					num = 4;
					break;
					IL_0b13:
					num = 66;
					break;
					IL_1392:
					num = 1;
					break;
					IL_0b1f:
					num = 100;
					break;
					IL_155d:
					num = 34;
					break;
					IL_1d06:
					num13 = num12;
					num = 12;
					break;
					IL_1a36:
					num = 32;
					break;
					IL_086d:
					num = 106;
					break;
					IL_1315:
					num = 125;
					break;
					IL_043d:
					num = 27;
					break;
					IL_1029:
					num = 143;
					break;
					IL_1777:
					num = 87;
					break;
					IL_1cc6:
					num = 69;
					break;
					IL_0c1b:
					num = 55;
					break;
					IL_1703:
					num = 126;
					break;
					IL_03e7:
					num = 84;
					break;
					IL_068a:
					num = 122;
					break;
					IL_193c:
					num = 62;
					break;
					IL_1138:
					num = 111;
					break;
					IL_04f9:
					num = 85;
					break;
					IL_176b:
					num = 51;
					break;
					IL_16eb:
					num = 86;
					break;
					IL_1415:
					num = 42;
					break;
				}
			}
		}
	}
}
