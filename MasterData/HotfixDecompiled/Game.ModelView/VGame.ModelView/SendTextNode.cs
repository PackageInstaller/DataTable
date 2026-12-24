namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("手机/文字信息", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[StoryType(1)]
	[Color("E79038", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class SendTextNode : SendPhoneMsgNode, IMemoryPackable<SendTextNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class SendTextNodeFormatter : MemoryPackFormatter<SendTextNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SendTextNode value)
			{
				SendTextNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SendTextNode value)
			{
				SendTextNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("phoneTextID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("文字消息ID", 0)]
		[MemoryPackOrder(3)]
		public int phoneTextID;

		[fsSerializeAs("useMessageGroup")]
		[Game.Base.UniScript.CanvasCore.Design.Name("读取信息组", 0)]
		[Tooltip("勾选后，文字消息ID为信息组ID")]
		[MemoryPackOrder(4)]
		public bool useMessageGroup;

		static SendTextNode()
		{
			SendTextNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_985_default;
			__obf_state_985_2:
				if (!MemoryPackFormatterProvider.IsRegistered<SendTextNode[]>())
				{
					goto __obf_state_985_0;
				}
				goto IL_0068;
			__obf_state_985_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SendTextNode[]>)(new ArrayFormatter<SendTextNode>()));
				goto IL_0068;
			__obf_state_985_6:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_985_4;
				}
				goto IL_00dd;
			__obf_state_985_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SendTextNode>())
				{
					goto __obf_state_985_5;
				}
				goto IL_0078;
			__obf_state_985_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00dd;
			__obf_state_985_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				goto IL_017a;
			__obf_state_985_1:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_985_7;
				}
				goto IL_017a;
			__obf_state_985_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SendTextNode>)(new SendTextNodeFormatter()));
				goto IL_0078;
			__obf_state_985_11:
				if (!MemoryPackFormatterProvider.IsRegistered<List<bool>>())
				{
					goto __obf_state_985_10;
				}
				return;
			__obf_state_985_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
				goto IL_0080;
			__obf_state_985_3:
				if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
				{
					goto __obf_state_985_8;
				}
				goto IL_0080;
			__obf_state_985_10:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<bool>>)(new ListFormatter<bool>()));
					return;
				}
			IL_0068:
				goto __obf_state_985_6;
			IL_0080:
				goto __obf_state_985_11;
			IL_00dd:
				goto __obf_state_985_1;
			IL_017a:
				goto __obf_state_985_3;
			IL_0078:
				goto __obf_state_985_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SendTextNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 23 : 23);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteValue(in value.choiceIds);
			writer.WriteValue(in value.choiceNames);
			writer.WriteUnmanaged(in value.senderID, in value.reject, in value.phoneTextID, in value.useMessageGroup, in value.nodeIndex, in value.noticeRejectDelay, in value.msgRead, in value.msgDelayMS, in value.friendID, in value.toID, in value.skipAsDefault, in value.msgOptionsDelayMS);
			writer.WriteValue(in value.sendChoices);
			writer.WriteUnmanaged(in value.isDynamicFriend, in value.msgInputDelayMS);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SendTextNode? value)
		{
			int num = 13;
			long num11 = default;
			int num4 = default;
			byte b = default;
			bool flag2 = default;
			List<string> list2 = default;
			bool flag3 = default;
			long num8 = default;
			bool flag4 = default;
			int num9 = default;
			byte b2 = default;
			long num10 = default;
			int num7 = default;
			bool flag5 = default;
			List<int> list = default;
			int num5 = default;
			List<bool> list3 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			bool flag = default;
			int num6 = default;
			int num3 = default;
			int num2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 127:
					value.msgInputDelayMS = num11;
					return;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 9)
					{
						num = 47;
						break;
					}
					goto IL_1683;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 92;
						break;
					}
					goto IL_1683;
				case 35:
					if (9 <= b)
					{
						num = 91;
						break;
					}
					goto IL_027f;
				case 109:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list2)));
					if (b != 8)
					{
						num = 85;
						break;
					}
					goto IL_1683;
				case 67:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 132;
						break;
					}
					goto IL_0972;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 100;
						break;
					}
					goto IL_1683;
				case 94:
					value.msgDelayMS = num8;
					goto IL_0519;
				case 141:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 19)
					{
						num = 22;
						break;
					}
					goto IL_1683;
				case 144:
					if (ExprUtility.Multiply((-875938825), (1760768908)) <= b)
					{
						num = 61;
						break;
					}
					goto IL_1b61;
				case 116:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num9)));
					if (b != 17)
					{
						num = 97;
						break;
					}
					goto IL_1683;
				case 17:
					num = ((b <= b2) ? 9 : 60);
					break;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num10)));
					if (b != 20)
					{
						num = 33;
						break;
					}
					goto IL_1683;
				case 80:
					if (2 <= b)
					{
						num = 142;
						break;
					}
					goto IL_128f;
				case 6:
					value.noticeRejectDelay = num7;
					goto IL_046f;
				case 20:
					value.senderID = num4;
					goto IL_1126;
				case 147:
					value.isDynamicFriend = flag5;
					goto IL_11f5;
				case 21:
					if (21 <= b)
					{
						num = 24;
						break;
					}
					goto IL_108e;
				case 40:
					if (8 <= b)
					{
						num = 11;
						break;
					}
					goto IL_1651;
				case 130:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 19)
					{
						num = 78;
						break;
					}
					goto IL_1683;
				case 63:
					if (16 <= b)
					{
						num = 94;
						break;
					}
					goto IL_0519;
				case 11:
					value.choiceNames = list2;
					goto IL_1651;
				case 133:
					value.choiceIds = list;
					goto IL_0a61;
				case 60:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SendTextNode)), ((b2)), ((b)));
					return;
				case 117:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 66;
						break;
					}
					goto IL_1683;
				case 25:
					value._grouptag = grouptag;
					goto IL_0d75;
				case 122:
					value._UID = uID;
					goto IL_0319;
				case 99:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 72;
						break;
					}
					goto IL_1683;
				case 90:
					if (4 <= b)
					{
						num = 77;
						break;
					}
					goto IL_1a8b;
				case 24:
					value.sendChoices = list3;
					goto IL_108e;
				case 107:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 117;
						break;
					}
					goto IL_1683;
				case 16:
					value.msgInputDelayMS = num11;
					return;
				case 91:
					value.senderID = num4;
					goto IL_027f;
				case 145:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 128;
						break;
					}
					goto IL_1683;
				case 95:
					value.phoneTextID = num5;
					goto IL_0f0d;
				case 66:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 145;
						break;
					}
					goto IL_1683;
				case 142:
					value._name = text2;
					goto IL_128f;
				case 10:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					list2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool, int, bool, int, int, bool, long, int, int, bool, long>(out *(int*)((UIntPtr)(&num4)), out *(bool*)((UIntPtr)(&flag)), out *(int*)((UIntPtr)(&num5)), out *(bool*)((UIntPtr)(&flag2)), out *(int*)((UIntPtr)(&num6)), out *(int*)((UIntPtr)(&num7)), out *(bool*)((UIntPtr)(&flag3)), out *(long*)((UIntPtr)(&num8)), out *(int*)((UIntPtr)(&num9)), out *(int*)((UIntPtr)(&num3)), out *(bool*)((UIntPtr)(&flag4)), out *(long*)((UIntPtr)(&num10)));
					list3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<bool>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, long>(out *(bool*)((UIntPtr)(&flag5)), out *(long*)((UIntPtr)(&num11)));
					goto IL_1416;
				case 15:
					if (14 <= b)
					{
						num = 140;
						break;
					}
					goto IL_0822;
				case 51:
					if (7 <= b)
					{
						num = 133;
						break;
					}
					goto IL_0a61;
				case 106:
					value._name = text2;
					goto IL_168f;
				case 110:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num11)));
					if (b != 23)
					{
					}
					goto IL_1683;
				case 71:
					if (23 <= b)
					{
						num = 127;
						break;
					}
					return;
				case 87:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					if (b != 11)
					{
						num = 55;
						break;
					}
					goto IL_1683;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != (12))
					{
						num = 118;
						break;
					}
					goto IL_1683;
				case 118:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					if (b != 13)
					{
						num = 115;
						break;
					}
					goto IL_1683;
				case 129:
					if ((1) <= b)
					{
						num = 101;
						break;
					}
					goto IL_101c;
				case 74:
					if (22 <= b)
					{
						num = 43;
						break;
					}
					goto IL_1b55;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 41;
						break;
					}
					goto IL_1683;
				case 136:
					value._tag = text;
					goto IL_0899;
				case 56:
					b2 = (byte)num2;
					num = ((b != b2) ? 17 : 75);
					break;
				case 151:
					if (20 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0ca3;
				case 34:
					value.choiceIds = list;
					goto IL_129b;
				case 149:
					if (23 <= b)
					{
						num = 16;
						break;
					}
					return;
				case 43:
					value.isDynamicFriend = flag5;
					goto IL_1b55;
				case 19:
					value.useMessageGroup = flag2;
					goto IL_1004;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<bool>?*)((UIntPtr)(&list3)));
					if (b != 21)
					{
						num = 5;
						break;
					}
					goto IL_1683;
				case 98:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.choiceIds;
					list2 = value.choiceNames;
					num4 = value.senderID;
					flag = value.reject;
					num5 = value.phoneTextID;
					flag2 = value.useMessageGroup;
					num6 = value.nodeIndex;
					num7 = value.noticeRejectDelay;
					flag3 = value.msgRead;
					num8 = value.msgDelayMS;
					num9 = value.friendID;
					num3 = value.toID;
					flag4 = value.skipAsDefault;
					num10 = value.msgOptionsDelayMS;
					list3 = value.sendChoices;
					flag5 = value.isDynamicFriend;
					num11 = value.msgInputDelayMS;
					goto IL_0a56;
				case 135:
					if (4 <= b)
					{
						num = 136;
						break;
					}
					goto IL_0899;
				case 76:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num9)));
					if (b != 17)
					{
						num = 124;
						break;
					}
					goto IL_1683;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num11)));
					_ = 23;
					goto IL_1683;
				case 26:
					if (11 <= b)
					{
						num = 119;
						break;
					}
					goto IL_0c61;
				case 27:
					if (18 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0c1a;
				case 105:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != 22)
					{
						num = 50;
						break;
					}
					goto IL_1683;
				case 0:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 48;
						break;
					}
					goto IL_1683;
				case 96:
					value.nodeIndex = num6;
					goto IL_121e;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num7)));
					if (b != 14)
					{
						num = 58;
						break;
					}
					goto IL_1683;
				case 82:
					value._ID = iD;
					goto IL_0d81;
				case 1:
					value.friendID = num9;
					goto IL_11a0;
				case 120:
					value.msgRead = flag3;
					goto IL_0d3f;
				case 101:
					value._UID = uID;
					goto IL_101c;
				case 97:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 18)
					{
						num = 130;
						break;
					}
					goto IL_1683;
				case 146:
					if (8 <= b)
					{
						num = 93;
						break;
					}
					goto IL_1b79;
				case 138:
					value.skipAsDefault = flag4;
					goto IL_13fe;
				case 137:
					if (18 <= b)
					{
						num = 104;
						break;
					}
					goto IL_1439;
				case 75:
					num = ((value == null) ? 10 : 113);
					break;
				case 54:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 31;
						break;
					}
					goto IL_1343;
				case 39:
					if ((1) <= b)
					{
						num = 122;
						break;
					}
					goto IL_0319;
				case 12:
					value.friendID = num9;
					goto IL_104e;
				case 31:
					value.reject = flag;
					goto IL_1343;
				case 3:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.choiceIds = list;
					value.choiceNames = list2;
					value.senderID = num4;
					value.reject = flag;
					value.phoneTextID = num5;
					value.useMessageGroup = flag2;
					value.nodeIndex = num6;
					value.noticeRejectDelay = num7;
					value.msgRead = flag3;
					value.msgDelayMS = num8;
					value.friendID = num9;
					value.toID = num3;
					value.skipAsDefault = flag4;
					value.msgOptionsDelayMS = num10;
					value.sendChoices = list3;
					value.isDynamicFriend = flag5;
					value.msgInputDelayMS = num11;
					return;
				case 93:
					value.choiceNames = list2;
					goto IL_1b79;
				case 86:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 18;
						break;
					}
					goto IL_1194;
				case 119:
					value.phoneTextID = num5;
					goto IL_0c61;
				case 148:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num8)));
					if (b != 16)
					{
						num = 116;
						break;
					}
					goto IL_1683;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 139;
						break;
					}
					goto IL_1683;
				case 84:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 6;
						break;
					}
					goto IL_046f;
				case 30:
					if (7 <= b)
					{
						num = 34;
						break;
					}
					goto IL_129b;
				case 4:
					value.sendChoices = list3;
					goto IL_04c2;
				case 104:
					value.toID = num3;
					goto IL_1439;
				case 140:
					value.noticeRejectDelay = num7;
					goto IL_0822;
				case 108:
					value = null;
					return;
				case 85:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 9)
					{
						num = 81;
						break;
					}
					goto IL_1683;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 148;
						break;
					}
					goto IL_1683;
				case 134:
					value.reject = flag;
					goto IL_105a;
				case 61:
					value.msgOptionsDelayMS = num10;
					goto IL_1b61;
				case 150:
					value._inputPortValues = inputPortValues;
					goto IL_0d99;
				case 8:
					if (ExprUtility.Xor((2145438344), (2145438343)) <= b)
					{
						num = 120;
						break;
					}
					goto IL_0d3f;
				case 83:
					value._grouptag = grouptag;
					goto IL_1236;
				case 65:
					if (16 <= b)
					{
						num = 79;
						break;
					}
					goto IL_0871;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list)));
					if (b != 7)
					{
						num = 109;
						break;
					}
					goto IL_1683;
				case 78:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num10)));
					if (b != 20)
					{
						num = 123;
						break;
					}
					goto IL_1683;
				case 92:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					if (b != 13)
					{
						num = 57;
						break;
					}
					goto IL_1683;
				case 9:
					num = ((value == null) ? 111 : 98);
					break;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list2)));
					if (b != 8)
					{
						num = 7;
						break;
					}
					goto IL_1683;
				case 102:
					if (ExprUtility.Add((-603827156), (603827175)) <= b)
					{
						num = 138;
						break;
					}
					goto IL_13fe;
				case 18:
					value.useMessageGroup = flag2;
					goto IL_1194;
				case 53:
					if (21 <= b)
					{
						num = 4;
						break;
					}
					goto IL_04c2;
				case 45:
					if (17 <= b)
					{
						num = 1;
						break;
					}
					goto IL_11a0;
				case 143:
					value._inputPortValues = inputPortValues;
					goto IL_030d;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 10)
					{
						num = 99;
						break;
					}
					goto IL_1683;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != ExprUtility.Multiply((-1705688535), (-2088206810)))
					{
						num = 110;
						break;
					}
					goto IL_1683;
				case 2:
					value.nodeIndex = num6;
					goto IL_0a16;
				case 46:
					if (6 <= b)
					{
						num = 150;
						break;
					}
					goto IL_0d99;
				case 100:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num8)));
					if (b != 16)
					{
						num = 76;
						break;
					}
					goto IL_1683;
				case 37:
					value.msgOptionsDelayMS = num10;
					goto IL_0ca3;
				case 59:
					if (value != null)
					{
						goto IL_111a;
					}
					goto IL_1416;
				case 114:
					if (10 <= b)
					{
						num = 134;
						break;
					}
					goto IL_105a;
				case 139:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list)));
					if (b != 7)
					{
						num = 44;
						break;
					}
					goto IL_1683;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 28;
						break;
					}
					goto IL_1683;
				case 70:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 19;
						break;
					}
					goto IL_1004;
				case 23:
					if (17 <= b)
					{
						num = 12;
						break;
					}
					goto IL_104e;
				case 123:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<bool>?*)((UIntPtr)(&list3)));
					if (b != ExprUtility.Add((-225272162), (225272183)))
					{
						num = 105;
						break;
					}
					goto IL_1683;
				case 111:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					list = null;
					list2 = null;
					num4 = 0;
					flag = (byte)(0) != 0;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					flag2 = (byte)(0) != 0;
					num6 = ExprUtility.Multiply((-1691519837), (0));
					num7 = 0;
					flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num8 = 0;
					num9 = 0;
					num3 = 0;
					flag4 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num10 = ExprUtility.Multiply((-1691519837), (0));
					list3 = null;
					flag5 = (byte)(0) != 0;
					num11 = 0;
					goto IL_0a56;
				case 52:
					if (11 <= b)
					{
						num = 95;
						break;
					}
					goto IL_0f0d;
				case 79:
					value.msgDelayMS = num8;
					goto IL_0871;
				case 42:
					if (13 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0a16;
				case 89:
					if (19 <= b)
					{
						num = 121;
						break;
					}
					goto IL_09a0;
				case 69:
					if (3 <= b)
					{
						num = 83;
						break;
					}
					goto IL_1236;
				case 88:
					if (ExprUtility.Multiply((-1705688535), (-2088206810)) <= b)
					{
						num = 147;
						break;
					}
					goto IL_11f5;
				case 32:
					if (5 <= b)
					{
						num = 68;
						break;
					}
					goto IL_0658;
				case 121:
					value.skipAsDefault = flag4;
					goto IL_09a0;
				case 62:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 0;
						break;
					}
					goto IL_1683;
				case 128:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 36;
						break;
					}
					goto IL_1683;
				case 112:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 38;
						break;
					}
					goto IL_1683;
				case 115:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num7)));
					if (b != ExprUtility.Add((1343776737), (-1343776723)))
					{
						num = 29;
						break;
					}
					goto IL_1683;
				case 124:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 18)
					{
						num = 141;
						break;
					}
					goto IL_1683;
				case 126:
					if (13 <= b)
					{
						num = 96;
						break;
					}
					goto IL_121e;
				case 103:
					if (9 <= b)
					{
						num = 20;
						break;
					}
					goto IL_1126;
				case 68:
					value._ID = iD;
					goto IL_0658;
				case 131:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0d75;
				case 77:
					value._tag = text;
					goto IL_1a8b;
				case 49:
					if (2 <= b)
					{
						num = 106;
						break;
					}
					goto IL_168f;
				case 132:
					value.msgRead = flag3;
					goto IL_0972;
				case 113:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list = value.choiceIds;
					list2 = value.choiceNames;
					num4 = value.senderID;
					flag = value.reject;
					num5 = value.phoneTextID;
					flag2 = value.useMessageGroup;
					num6 = value.nodeIndex;
					num7 = value.noticeRejectDelay;
					flag3 = value.msgRead;
					num8 = value.msgDelayMS;
					num9 = value.friendID;
					num3 = value.toID;
					flag4 = value.skipAsDefault;
					num10 = value.msgOptionsDelayMS;
					list3 = value.sendChoices;
					flag5 = value.isDynamicFriend;
					num11 = value.msgInputDelayMS;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num7)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num8)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num9)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num10)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<bool>?*)((UIntPtr)(&list3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num11)));
					goto IL_111a;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 23 : 23);
						num = 56;
					}
					else
					{
						num = 108;
					}
					break;
				case 64:
					value = new SendTextNode();
					num = (MemoryPackSerializer.release ? 39 : 129);
					break;
				case 14:
					value.toID = num3;
					goto IL_0c1a;
				case 48:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 112;
						break;
					}
					goto IL_1683;
				case 81:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 10)
					{
						num = 87;
						break;
					}
					goto IL_1683;
				case 125:
					if (5 <= b)
					{
						num = 82;
						break;
					}
					goto IL_0d81;
				case 73:
					{
						if (6 <= b)
						{
							num = 143;
							break;
						}
						goto IL_030d;
					}
					IL_0ca3:
					num = 53;
					break;
					IL_046f:
					num = 67;
					break;
					IL_0899:
					num = 125;
					break;
					IL_1683:
					num = 59;
					break;
					IL_128f:
					num = 69;
					break;
					IL_1b55:
					num = 149;
					break;
					IL_101c:
					num = 49;
					break;
					IL_0972:
					num = 63;
					break;
					IL_0658:
					num = 46;
					break;
					IL_09a0:
					num = 144;
					break;
					IL_168f:
					num = 131;
					break;
					IL_0822:
					num = 8;
					break;
					IL_1416:
					num = 64;
					break;
					IL_111a:
					num = 3;
					break;
					IL_0a16:
					num = 84;
					break;
					IL_030d:
					num = 30;
					break;
					IL_0f0d:
					num = 86;
					break;
					IL_1b61:
					num = 21;
					break;
					IL_0871:
					num = 45;
					break;
					IL_1236:
					num = 90;
					break;
					IL_1a8b:
					num = 32;
					break;
					IL_0d99:
					num = 51;
					break;
					IL_105a:
					num = 52;
					break;
					IL_027f:
					num = 114;
					break;
					IL_04c2:
					num = 88;
					break;
					IL_0319:
					num = 80;
					break;
					IL_0d75:
					num = 135;
					break;
					IL_1194:
					num = 42;
					break;
					IL_104e:
					num = 137;
					break;
					IL_1343:
					num = 26;
					break;
					IL_0a61:
					num = 40;
					break;
					IL_1439:
					num = 89;
					break;
					IL_13fe:
					num = 151;
					break;
					IL_1b79:
					num = 35;
					break;
					IL_0519:
					num = 23;
					break;
					IL_0d3f:
					num = 65;
					break;
					IL_11a0:
					num = 27;
					break;
					IL_0d81:
					num = 73;
					break;
					IL_121e:
					num = 15;
					break;
					IL_0c1a:
					num = 102;
					break;
					IL_1651:
					num = 103;
					break;
					IL_0c61:
					num = 70;
					break;
					IL_0a56:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 107 : 62);
						break;
					}
					goto IL_1683;
					IL_108e:
					num = 74;
					break;
					IL_11f5:
					num = 71;
					break;
					IL_1004:
					num = 126;
					break;
					IL_1126:
					num = 54;
					break;
					IL_129b:
					num = 146;
					break;
				}
			}
		}
	}
}
