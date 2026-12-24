namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("手机/撤回信息", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[StoryType(1)]
	[Color("E79038", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class SendWithdrawNode : SendPhoneMsgNode, IMemoryPackable<SendWithdrawNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class SendWithdrawNodeFormatter : MemoryPackFormatter<SendWithdrawNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SendWithdrawNode value)
			{
				SendWithdrawNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SendWithdrawNode value)
			{
				SendWithdrawNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("withdrawIDs")]
		[MemoryPackOrder(3)]
		[Game.Base.UniScript.CanvasCore.Design.Name("撤回ID列表", 0)]
		public List<string> withdrawIDstrs = new List<string>();

		static SendWithdrawNode()
		{
			SendWithdrawNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
			int num = 10;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (!MemoryPackFormatterProvider.IsRegistered<List<bool>>())
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SendWithdrawNode[]>)(new ArrayFormatter<SendWithdrawNode>()));
					goto IL_0082;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					break;
				case 11:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SendWithdrawNode>)(new SendWithdrawNodeFormatter()));
					goto IL_00fd;
				case 4:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
					goto IL_0055;
				case 5:
					if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
					{
						num = 9;
						continue;
					}
					goto IL_0145;
				case 8:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					if (!MemoryPackFormatterProvider.IsRegistered<SendWithdrawNode[]>())
					{
						num = 3;
						continue;
					}
					goto IL_0082;
				case 9:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
					goto IL_0145;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<bool>>)(new ListFormatter<bool>()));
					return;
				case 7:
					if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
					{
						num = 4;
						continue;
					}
					goto IL_0055;
				default:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<SendWithdrawNode>())
						{
							num = 11;
							continue;
						}
						goto IL_00fd;
					}
					IL_00fd:
					num = 0;
					continue;
					IL_0082:
					num = 8;
					continue;
					IL_0145:
					num = 7;
					continue;
					IL_0055:
					num = 6;
					continue;
				}
				num = 5;
			}
		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SendWithdrawNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (22) : (22));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteValue(in value.choiceIds);
			writer.WriteValue(in value.choiceNames);
			writer.WriteUnmanaged(in value.senderID, in value.reject);
			writer.WriteValue(in value.withdrawIDstrs);
			writer.WriteUnmanaged(in value.nodeIndex, in value.noticeRejectDelay, in value.msgRead, in value.msgDelayMS, in value.friendID, in value.toID, in value.skipAsDefault, in value.msgOptionsDelayMS);
			writer.WriteValue(in value.sendChoices);
			writer.WriteUnmanaged(in value.isDynamicFriend, in value.msgInputDelayMS);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SendWithdrawNode? value)
		{
			int num = 130;
			byte b = default;
			int iD = default;
			List<bool> list4 = default;
			long num6 = default;
			int num3 = default;
			byte b2 = default;
			int num8 = default;
			bool flag3 = default;
			int num2 = default;
			bool flag2 = default;
			List<string> list3 = default;
			long num9 = default;
			Dictionary<string, object> inputPortValues = default;
			List<int> list2 = default;
			List<string> list = default;
			int num4 = default;
			bool flag = default;
			int num7 = default;
			bool flag4 = default;
			long num5 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num10 = default;
			while (true)
			{
				int num11;
				switch (num)
				{
				case 139:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 32;
						break;
					}
					goto IL_107d;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 102;
						break;
					}
					goto IL_08c1;
				case 27:
					value.sendChoices = list4;
					goto IL_150e;
				case 125:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num6)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 137;
						break;
					}
					goto IL_08c1;
				case 89:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 52;
						break;
					}
					goto IL_08c1;
				case 116:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != (12))
					{
						num = 136;
						break;
					}
					goto IL_08c1;
				case 94:
					if (ExprUtility.Multiply((-1705688535), (-2088206810)) <= b)
					{
						num = 20;
						break;
					}
					return;
				case 50:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SendWithdrawNode)), ((b2)), ((b)));
					return;
				case 128:
					value.toID = num8;
					goto IL_02dc;
				case 36:
					value.msgRead = flag3;
					goto IL_0ef4;
				case 129:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num8)));
					if (b != 17)
					{
						num = 28;
						break;
					}
					goto IL_08c1;
				case 38:
					if (14 <= b)
					{
						num = 3;
						break;
					}
					goto IL_1582;
				case 71:
					if (2 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0e7c;
				case 136:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 13)
					{
						num = 98;
						break;
					}
					goto IL_08c1;
				case 91:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 21)
					{
						num = 37;
						break;
					}
					goto IL_08c1;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list3)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 116;
						break;
					}
					goto IL_08c1;
				case 26:
					value.msgOptionsDelayMS = num9;
					goto IL_146a;
				case 47:
					if (8 <= b)
					{
						num = 120;
						break;
					}
					goto IL_0686;
				case 140:
					value._ID = iD;
					goto IL_110b;
				case 70:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list2 = value.choiceIds;
					list = value.choiceNames;
					num4 = value.senderID;
					flag = value.reject;
					list3 = value.withdrawIDstrs;
					num3 = value.nodeIndex;
					num2 = value.noticeRejectDelay;
					flag3 = value.msgRead;
					num6 = value.msgDelayMS;
					num7 = value.friendID;
					num8 = value.toID;
					flag4 = value.skipAsDefault;
					num9 = value.msgOptionsDelayMS;
					list4 = value.sendChoices;
					flag2 = value.isDynamicFriend;
					num5 = value.msgInputDelayMS;
					goto IL_0bc4;
				case 147:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 10)
					{
						num = 44;
						break;
					}
					goto IL_08c1;
				case 131:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 13)
					{
						num = 143;
						break;
					}
					goto IL_08c1;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 9)
					{
						num = 147;
						break;
					}
					goto IL_08c1;
				case 65:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					list2 = null;
					list = null;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					flag = (byte)(0) != 0;
					list3 = null;
					num3 = 0;
					num2 = 0;
					flag3 = (byte)(0) != 0;
					num6 = 0;
					num7 = ExprUtility.Multiply((-1691519837), (0));
					num8 = 0;
					flag4 = (byte)(0) != 0;
					num9 = 0;
					list4 = null;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num5 = 0;
					goto IL_0bc4;
				case 97:
					num = ((value != null) ? 21 : 22);
					break;
				case 95:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num9)));
					if (b != 19)
					{
						num = 111;
						break;
					}
					goto IL_08c1;
				case 57:
					if (20 <= b)
					{
						num = 27;
						break;
					}
					goto IL_150e;
				case 76:
					value._name = text;
					goto IL_16af;
				case 35:
					if (3 <= b)
					{
						num = 122;
						break;
					}
					goto IL_126f;
				case 98:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 14)
					{
						num = 101;
						break;
					}
					goto IL_08c1;
				case 135:
					if (6 <= b)
					{
						num = 145;
						break;
					}
					goto IL_1263;
				case 8:
					num = ((b <= b2) ? 6 : 50);
					break;
				case 133:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 18)
					{
						num = 95;
						break;
					}
					goto IL_08c1;
				case 64:
					value.friendID = num7;
					goto IL_0bdc;
				case 9:
					value.skipAsDefault = flag4;
					goto IL_102a;
				case 114:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 107;
						break;
					}
					goto IL_1257;
				case 42:
					value._inputPortValues = inputPortValues;
					goto IL_19e4;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num7)));
					if (b != 16)
					{
						num = 129;
						break;
					}
					goto IL_08c1;
				case 61:
					value.isDynamicFriend = flag2;
					goto IL_15e1;
				case 17:
					if (6 <= b)
					{
						num = 42;
						break;
					}
					goto IL_19e4;
				case 21:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list2 = value.choiceIds;
					list = value.choiceNames;
					num4 = value.senderID;
					flag = value.reject;
					list3 = value.withdrawIDstrs;
					num3 = value.nodeIndex;
					num2 = value.noticeRejectDelay;
					flag3 = value.msgRead;
					num6 = value.msgDelayMS;
					num7 = value.friendID;
					num8 = value.toID;
					flag4 = value.skipAsDefault;
					num9 = value.msgOptionsDelayMS;
					list4 = value.sendChoices;
					flag2 = value.isDynamicFriend;
					num5 = value.msgInputDelayMS;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num6)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num7)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num8)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num9)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<bool>?*)((UIntPtr)(&list4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num5)));
					goto IL_10bd;
				case 142:
					value.msgInputDelayMS = num5;
					return;
				case 117:
					if (17 <= b)
					{
						num = 74;
						break;
					}
					goto IL_0e88;
				case 80:
					value.choiceIds = list2;
					goto IL_16f6;
				case 4:
					value.nodeIndex = num3;
					goto IL_042c;
				case 11:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 51;
						break;
					}
					goto IL_08c1;
				case 3:
					value.msgRead = flag3;
					goto IL_1582;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<bool>?*)((UIntPtr)(&list4)));
					if (b != 20)
					{
						num = 91;
						break;
					}
					goto IL_08c1;
				case 46:
					value._name = text;
					goto IL_0e7c;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 75 : 66);
					}
					else
					{
						num = 88;
					}
					break;
				case 84:
					value._UID = uID;
					goto IL_0b7b;
				case 6:
					num = ((value != null) ? 70 : 65);
					break;
				case 41:
					if (7 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0eda;
				case 24:
					if (19 <= b)
					{
						num = 86;
						break;
					}
					goto IL_151a;
				case 110:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list3)));
					if (b != 11)
					{
						num = 25;
						break;
					}
					goto IL_08c1;
				case 145:
					value._inputPortValues = inputPortValues;
					goto IL_1263;
				case 0:
					value.isDynamicFriend = flag2;
					goto IL_035e;
				case 119:
					value.nodeIndex = num3;
					goto IL_0692;
				case 120:
					value.choiceNames = list;
					goto IL_0686;
				case 45:
					if (ExprUtility.Xor((2145438344), (2145438343)) <= b)
					{
						num = 48;
						break;
					}
					goto IL_0d8f;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 9)
					{
						num = 59;
						break;
					}
					goto IL_08c1;
				case 121:
					if (ExprUtility.Xor((2145438344), (2145438343)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_1934;
				case 54:
					if (8 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0b95;
				case 60:
					if (value != null)
					{
						goto IL_10bd;
					}
					goto IL_1452;
				case 118:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list2)));
					if (b != 7)
					{
						num = 73;
						break;
					}
					goto IL_08c1;
				case 77:
					if (21 <= b)
					{
						num = 0;
						break;
					}
					goto IL_035e;
				case 72:
					value.reject = flag;
					goto IL_02ad;
				case 90:
					if (10 <= b)
					{
						num = 72;
						break;
					}
					goto IL_02ad;
				case 137:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num7)));
					if (b != 16)
					{
						num = 83;
						break;
					}
					goto IL_08c1;
				case 39:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 62;
						break;
					}
					goto IL_15b1;
				case 16:
					value._tag = text2;
					goto IL_082f;
				case 81:
					value._tag = text2;
					goto IL_0f0c;
				case 101:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num6)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 34;
						break;
					}
					goto IL_08c1;
				case 1:
					value._ID = iD;
					goto IL_0c35;
				case 82:
					value.friendID = num7;
					goto IL_1294;
				case 93:
					if (16 <= b)
					{
						num = 64;
						break;
					}
					goto IL_0bdc;
				case 132:
					if (18 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0444;
				case 112:
					if (22 <= b)
					{
						num = 142;
						break;
					}
					return;
				case 12:
					value.choiceIds = list2;
					goto IL_0eda;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num5)));
					ExprUtility.Multiply((-1705688535), (-2088206810));
					goto IL_08c1;
				case 108:
					if (9 <= b)
					{
						num = 79;
						break;
					}
					goto IL_030c;
				case 74:
					value.toID = num8;
					goto IL_0e88;
				case 58:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 100;
						break;
					}
					goto IL_08c1;
				case 138:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 40;
						break;
					}
					goto IL_08c1;
				case 126:
					if (5 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0c35;
				case 143:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 14)
					{
						num = 125;
						break;
					}
					goto IL_08c1;
				case 14:
					value.msgDelayMS = num6;
					goto IL_1934;
				case 107:
					value.reject = flag;
					goto IL_1257;
				case 88:
					value = null;
					return;
				case 2:
					if (21 <= b)
					{
						num = 61;
						break;
					}
					goto IL_15e1;
				case 134:
					if (13 <= b)
					{
						num = 67;
						break;
					}
					goto IL_02f4;
				case 144:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num9)));
					if (b != 19)
					{
						num = 53;
						break;
					}
					goto IL_08c1;
				case 15:
					if (5 <= b)
					{
						num = 140;
						break;
					}
					goto IL_110b;
				case 29:
					value.sendChoices = list4;
					goto IL_1089;
				case 124:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.choiceIds = list2;
					value.choiceNames = list;
					value.senderID = num4;
					value.reject = flag;
					value.withdrawIDstrs = list3;
					value.nodeIndex = num3;
					value.noticeRejectDelay = num2;
					value.msgRead = flag3;
					value.msgDelayMS = num6;
					value.friendID = num7;
					value.toID = num8;
					value.skipAsDefault = flag4;
					value.msgOptionsDelayMS = num9;
					value.sendChoices = list4;
					value.isDynamicFriend = flag2;
					value.msgInputDelayMS = num5;
					return;
				case 55:
					value.senderID = num4;
					goto IL_196d;
				case 33:
					value._grouptag = grouptag;
					goto IL_0cd5;
				case 100:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 13;
						break;
					}
					goto IL_08c1;
				case 66:
					num11 = ExprUtility.Multiply((-1705688535), (-2088206810));
					goto IL_1aa1;
				case 102:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 87;
						break;
					}
					goto IL_08c1;
				case 20:
					value.msgInputDelayMS = num5;
					return;
				case 87:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list2)));
					if (b != 7)
					{
						num = 19;
						break;
					}
					goto IL_08c1;
				case 83:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num8)));
					if (b != 17)
					{
						num = 133;
						break;
					}
					goto IL_08c1;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num5)));
					if (b != 22)
					{
					}
					goto IL_08c1;
				case 109:
					if (20 <= b)
					{
						num = 29;
						break;
					}
					goto IL_1089;
				case 62:
					value._UID = uID;
					goto IL_15b1;
				case 5:
					if (ExprUtility.Add((-603827156), (603827175)) <= b)
					{
						num = 26;
						break;
					}
					goto IL_146a;
				case 13:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 138;
						break;
					}
					goto IL_08c1;
				case 96:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 21)
					{
						num = 49;
						break;
					}
					goto IL_08c1;
				case 18:
					if (2 <= b)
					{
						num = 76;
						break;
					}
					goto IL_16af;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 131;
						break;
					}
					goto IL_08c1;
				case 7:
					if (14 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0ef4;
				case 75:
					num11 = ExprUtility.Multiply((-1705688535), (-2088206810));
					goto IL_1aa1;
				case 86:
					value.msgOptionsDelayMS = num9;
					goto IL_151a;
				case 146:
					if (3 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0cd5;
				case 48:
					value.msgDelayMS = num6;
					goto IL_0d8f;
				case 123:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 16;
						break;
					}
					goto IL_082f;
				case 78:
					value.withdrawIDstrs = list3;
					goto IL_091e;
				case 85:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_08c1;
				case 31:
					value.skipAsDefault = flag4;
					goto IL_0444;
				case 111:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<bool>?*)((UIntPtr)(&list4)));
					if (b != 20)
					{
						num = 96;
						break;
					}
					goto IL_08c1;
				case 32:
					value.withdrawIDstrs = list3;
					goto IL_107d;
				case 115:
					b2 = (byte)num10;
					num = ((b == b2) ? 97 : 8);
					break;
				case 23:
					if (16 <= b)
					{
						num = 82;
						break;
					}
					goto IL_1294;
				case 22:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					list2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool>(out *(int*)((UIntPtr)(&num4)), out *(bool*)((UIntPtr)(&flag)));
					list3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, bool, long, int, int, bool, long>(out *(int*)((UIntPtr)(&num3)), out *(int*)((UIntPtr)(&num2)), out *(bool*)((UIntPtr)(&flag3)), out *(long*)((UIntPtr)(&num6)), out *(int*)((UIntPtr)(&num7)), out *(int*)((UIntPtr)(&num8)), out *(bool*)((UIntPtr)(&flag4)), out *(long*)((UIntPtr)(&num9)));
					list4 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<bool>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, long>(out *(bool*)((UIntPtr)(&flag2)), out *(long*)((UIntPtr)(&num5)));
					goto IL_1452;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 18)
					{
						num = 144;
						break;
					}
					goto IL_08c1;
				case 106:
					if (11 <= b)
					{
						num = 78;
						break;
					}
					goto IL_091e;
				case 127:
					if (17 <= b)
					{
						num = 128;
						break;
					}
					goto IL_02dc;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 118;
						break;
					}
					goto IL_08c1;
				case 73:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != 8)
					{
						num = 10;
						break;
					}
					goto IL_08c1;
				case 104:
					if (7 <= b)
					{
						num = 80;
						break;
					}
					goto IL_16f6;
				case 51:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 89;
						break;
					}
					goto IL_08c1;
				case 43:
					value.choiceNames = list;
					goto IL_0b95;
				case 30:
					if (9 <= b)
					{
						num = 55;
						break;
					}
					goto IL_196d;
				case 141:
					value = new SendWithdrawNode();
					num = (MemoryPackSerializer.release ? 39 : 105);
					break;
				case 68:
					if ((12) <= b)
					{
						num = 4;
						break;
					}
					goto IL_042c;
				case 63:
					if (4 <= b)
					{
						num = 81;
						break;
					}
					goto IL_0f0c;
				case 67:
					value.noticeRejectDelay = num2;
					goto IL_02f4;
				case 113:
					if ((12) <= b)
					{
						num = 119;
						break;
					}
					goto IL_0692;
				case 122:
					value._grouptag = grouptag;
					goto IL_126f;
				case 69:
					if (18 <= b)
					{
						num = 9;
						break;
					}
					goto IL_102a;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 110;
						break;
					}
					goto IL_08c1;
				case 105:
					if ((1) <= b)
					{
						num = 84;
						break;
					}
					goto IL_0b7b;
				case 79:
					value.senderID = num4;
					goto IL_030c;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != 8)
					{
						num = 56;
						break;
					}
					goto IL_08c1;
				case 92:
					if (13 <= b)
					{
						num = 99;
						break;
					}
					goto IL_1850;
				case 99:
					value.noticeRejectDelay = num2;
					goto IL_1850;
				case 103:
					{
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != (1))
						{
							num = 58;
							break;
						}
						goto IL_08c1;
					}
					IL_1850:
					num = 38;
					break;
					IL_042c:
					num = 134;
					break;
					IL_16f6:
					num = 54;
					break;
					IL_0e88:
					num = 132;
					break;
					IL_10bd:
					num = 124;
					break;
					IL_08c1:
					num = 60;
					break;
					IL_15e1:
					num = 112;
					break;
					IL_19e4:
					num = 104;
					break;
					IL_1257:
					num = 106;
					break;
					IL_091e:
					num = 68;
					break;
					IL_102a:
					num = 5;
					break;
					IL_0bdc:
					num = 127;
					break;
					IL_0e7c:
					num = 146;
					break;
					IL_1263:
					num = 41;
					break;
					IL_1aa1:
					num10 = num11;
					num = 115;
					break;
					IL_0cd5:
					num = 123;
					break;
					IL_196d:
					num = 114;
					break;
					IL_1089:
					num = 2;
					break;
					IL_1582:
					num = 121;
					break;
					IL_126f:
					num = 63;
					break;
					IL_02f4:
					num = 7;
					break;
					IL_16af:
					num = 35;
					break;
					IL_150e:
					num = 77;
					break;
					IL_030c:
					num = 90;
					break;
					IL_0444:
					num = 24;
					break;
					IL_0ef4:
					num = 45;
					break;
					IL_1294:
					num = 117;
					break;
					IL_0c35:
					num = 135;
					break;
					IL_0f0c:
					num = 15;
					break;
					IL_082f:
					num = 126;
					break;
					IL_15b1:
					num = 71;
					break;
					IL_02ad:
					num = 139;
					break;
					IL_02dc:
					num = 69;
					break;
					IL_1452:
					num = 141;
					break;
					IL_0b95:
					num = 30;
					break;
					IL_1934:
					num = 93;
					break;
					IL_0bc4:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 85 : 103);
						break;
					}
					goto IL_08c1;
					IL_0d8f:
					num = 23;
					break;
					IL_0692:
					num = 92;
					break;
					IL_035e:
					num = 94;
					break;
					IL_151a:
					num = 109;
					break;
					IL_0eda:
					num = 47;
					break;
					IL_110b:
					num = 17;
					break;
					IL_0b7b:
					num = 18;
					break;
					IL_107d:
					num = 113;
					break;
					IL_0686:
					num = 108;
					break;
					IL_146a:
					num = 57;
					break;
				}
			}
		}
	}
}
