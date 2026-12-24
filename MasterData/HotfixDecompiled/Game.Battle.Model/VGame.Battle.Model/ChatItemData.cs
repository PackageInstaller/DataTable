namespace VGame.Battle.Model
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class ChatItemData : IMemoryPackable<ChatItemData>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ChatItemDataFormatter : MemoryPackFormatter<ChatItemData>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ChatItemData value)
			{
				ChatItemData.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ChatItemData value)
			{
				ChatItemData.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("IsRead")]
		[MemoryPackOrder(0)]
		public bool IsRead;

		[fsSerializeAs("directory")]
		[MemoryPackOrder(1)]
		public DirectoryFriend directory;

		[fsSerializeAs("ItemType")]
		[MemoryPackOrder(2)]
		public ChatItemType ItemType;

		[fsSerializeAs("PhoneMsg")]
		[MemoryPackOrder(3)]
		public PhoneTxt PhoneMsg;

		[fsSerializeAs("EmojiId")]
		[MemoryPackOrder(4)]
		public int EmojiId;

		[fsSerializeAs("Img")]
		[MemoryPackOrder(5)]
		public string Img;

		[fsSerializeAs("titleTxt")]
		[MemoryPackOrder(6)]
		public PhoneTxt titleTxt;

		[fsSerializeAs("ShareTxt")]
		[MemoryPackOrder(7)]
		public PhoneTxt ShareTxt;

		[fsSerializeAs("ShareSourceTxt")]
		[MemoryPackOrder(8)]
		public PhoneTxt ShareSourceTxt;

		[fsSerializeAs("ShareSourceImg")]
		[MemoryPackOrder(9)]
		public string ShareSourceImg;

		[fsSerializeAs("WithdrawMsgIds")]
		[MemoryPackOrder(10)]
		public ulong[] WithdrawMsgIds;

		[fsSerializeAs("ID")]
		[MemoryPackOrder(11)]
		public ulong ID;

		[fsSerializeAs("Reject")]
		[MemoryPackOrder(12)]
		public bool Reject;

		[NonSerialized]
		public int NoticeRejectDelay;

		[fsSerializeAs("EndItem")]
		[MemoryPackOrder(13)]
		public bool EndItem;

		[fsSerializeAs("linkPreviewImg")]
		[MemoryPackOrder(14)]
		public string linkPreviewImg;

		[fsSerializeAs("canPreviewImg")]
		[MemoryPackOrder(15)]
		public bool canPreviewImg;

		[fsSerializeAs("linkLoadTime")]
		[MemoryPackOrder(16)]
		public int linkLoadTime;

		[fsSerializeAs("isSendOver")]
		[MemoryPackOrder(17)]
		public bool isSendOver = (byte)(1) != 0;

		[fsSerializeAs("hasShow")]
		[MemoryPackOrder(18)]
		public bool hasShow;

		[fsSerializeAs("stamp")]
		[MemoryPackOrder(19)]
		public int stamp;

		[fsSerializeAs("immortal")]
		[MemoryPackOrder(20)]
		public bool immortal;

		[fsSerializeAs("linkType")]
		[MemoryPackOrder(21)]
		public int linkType;

		static ChatItemData()
		{
			ChatItemData.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2508_default;
			__obf_state_2508_4:
				if (!MemoryPackFormatterProvider.IsRegistered<ChatItemType>())
				{
					goto __obf_state_2508_6;
				}
				goto IL_0036;
			__obf_state_2508_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ChatItemData[]>)(new ArrayFormatter<ChatItemData>()));
				goto IL_002e;
			__obf_state_2508_7:
				if (!MemoryPackFormatterProvider.IsRegistered<ulong[]>())
				{
					goto __obf_state_2508_1;
				}
				return;
			__obf_state_2508_default:
				if (!MemoryPackFormatterProvider.IsRegistered<ChatItemData>())
				{
					goto __obf_state_2508_0;
				}
				goto IL_00d7;
			__obf_state_2508_3:
				if (!MemoryPackFormatterProvider.IsRegistered<ChatItemData[]>())
				{
					goto __obf_state_2508_5;
				}
				goto IL_002e;
			__obf_state_2508_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ChatItemData>)(new ChatItemDataFormatter()));
				goto IL_00d7;
			__obf_state_2508_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ulong[]>)(new ArrayFormatter<ulong>()));
				return;
			__obf_state_2508_6:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ChatItemType>)(new UnmanagedFormatter<ChatItemType>()));
					goto IL_0036;
				}
			IL_002e:
				goto __obf_state_2508_4;
			IL_00d7:
				goto __obf_state_2508_3;
			IL_0036:
				goto __obf_state_2508_7;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ChatItemData? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (22) : (22));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.IsRead);
			writer.WritePackable(in value.directory);
			writer.WriteUnmanaged(in value.ItemType);
			writer.WritePackable(in value.PhoneMsg);
			writer.WriteUnmanaged(in value.EmojiId);
			writer.WriteString(value.Img);
			writer.WritePackable(in value.titleTxt);
			writer.WritePackable(in value.ShareTxt);
			writer.WritePackable(in value.ShareSourceTxt);
			writer.WriteString(value.ShareSourceImg);
			writer.WriteUnmanagedArray(value.WithdrawMsgIds);
			writer.WriteUnmanaged(in value.ID, in value.Reject, in value.EndItem);
			writer.WriteString(value.linkPreviewImg);
			writer.WriteUnmanaged(in value.canPreviewImg, in value.linkLoadTime, in value.isSendOver, in value.hasShow, in value.stamp, in value.immortal, in value.linkType);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ChatItemData? value)
		{
			int num = 113;
			byte b2 = default;
			int num5 = default;
			byte b = default;
			bool endItem = default;
			int num3 = default;
			PhoneTxt shareTxt = default;
			PhoneTxt phoneTxt = default;
			bool isRead = default;
			bool flag2 = default;
			DirectoryFriend directoryFriend = default;
			bool flag3 = default;
			int num4 = default;
			ChatItemType itemType = default;
			PhoneTxt phoneMsg = default;
			int emojiId = default;
			PhoneTxt shareSourceTxt = default;
			ulong[] withdrawMsgIds = default;
			ulong iD = default;
			bool reject = default;
			int num2 = default;
			bool flag = default;
			bool flag4 = default;
			string img = default;
			string shareSourceImg = default;
			string text = default;
			while (true)
			{
				int num6;
				switch (num)
				{
				case 90:
					b2 = (byte)num5;
					num = ((b != b2) ? 29 : 83);
					break;
				case 86:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out endItem);
					if (b != 14)
					{
						num = 125;
						break;
					}
					goto IL_1a8d;
				case 123:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 20)
					{
						num = 19;
						break;
					}
					goto IL_1a8d;
				case 79:
					value.ShareTxt = shareTxt;
					goto IL_1571;
				case 36:
					if (16 <= b)
					{
						num = 56;
						break;
					}
					goto IL_1511;
				case 143:
					if (16 <= b)
					{
						num = 66;
						break;
					}
					goto IL_03b3;
				case 38:
					value.titleTxt = phoneTxt;
					goto IL_07f8;
				case 83:
					num = ((value == null) ? 117 : 39);
					break;
				case 115:
					if (3 <= b)
					{
						num = 131;
						break;
					}
					goto IL_0b00;
				case 11:
					value.IsRead = isRead;
					goto IL_191c;
				case 72:
					if (22 <= b)
					{
						num = 58;
						break;
					}
					return;
				case 121:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 16)
					{
						num = 101;
						break;
					}
					goto IL_1a8d;
				case 112:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref directoryFriend);
					if (b != 2)
					{
						num = 127;
						break;
					}
					goto IL_1a8d;
				case 78:
					value.hasShow = flag3;
					goto IL_0d62;
				case 82:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					if (b != 22)
					{
					}
					goto IL_1a8d;
				case 70:
					if (20 <= b)
					{
						num = 85;
						break;
					}
					goto IL_0a2e;
				case 91:
					isRead = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					directoryFriend = null;
					itemType = (ChatItemType)(0);
					phoneMsg = null;
					emojiId = 0;
					img = null;
					phoneTxt = null;
					shareTxt = null;
					shareSourceTxt = null;
					shareSourceImg = null;
					withdrawMsgIds = null;
					iD = (ulong)ExprUtility.Multiply((-1691519837), (0));
					reject = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					endItem = (byte)(0) != 0;
					text = null;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = 0;
					flag = (byte)(0) != 0;
					flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num3 = 0;
					flag4 = (byte)(0) != 0;
					num4 = 0;
					goto IL_0e29;
				case 15:
					value.WithdrawMsgIds = withdrawMsgIds;
					goto IL_1102;
				case 96:
					if (18 <= b)
					{
						num = 2;
						break;
					}
					goto IL_103c;
				case 88:
					value.linkType = num4;
					return;
				case 101:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 17)
					{
						num = 102;
						break;
					}
					goto IL_1a8d;
				case 134:
					num = ((value == null) ? 91 : 139);
					break;
				case 42:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_191c;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 98 : 8);
					}
					else
					{
						num = 51;
					}
					break;
				case 20:
					value.ID = iD;
					goto IL_0f79;
				case 48:
					if (17 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0716;
				case 114:
					img = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 145;
						break;
					}
					goto IL_1a8d;
				case 87:
					if (value != null)
					{
						goto IL_0d6e;
					}
					goto IL_1a1e;
				case 61:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(ChatItemData)), ((b2)), ((b)));
					return;
				case 16:
					value.ShareSourceImg = shareSourceImg;
					goto IL_1428;
				case 65:
					value.ShareSourceImg = shareSourceImg;
					goto IL_123f;
				case 136:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					if (b != 16)
					{
						num = 1;
						break;
					}
					goto IL_1a8d;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out endItem);
					if (b != 14)
					{
						num = 57;
						break;
					}
					goto IL_1a8d;
				case 106:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isRead);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 37;
						break;
					}
					goto IL_1a8d;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanagedArray(ref withdrawMsgIds);
					if (b != 11)
					{
						num = 132;
						break;
					}
					goto IL_1a8d;
				case 85:
					value.stamp = num3;
					goto IL_0a2e;
				case 32:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 65;
						break;
					}
					goto IL_123f;
				case 137:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref shareTxt);
					if (b != 8)
					{
						num = 76;
						break;
					}
					goto IL_1a8d;
				case 51:
					value = null;
					return;
				case 47:
					value.EndItem = endItem;
					goto IL_0a06;
				case 100:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 47;
						break;
					}
					goto IL_0a06;
				case 68:
					value.WithdrawMsgIds = withdrawMsgIds;
					goto IL_1aa5;
				case 21:
					if (4 <= b)
					{
						num = 97;
						break;
					}
					goto IL_0af4;
				case 99:
					if (9 <= b)
					{
						num = 126;
						break;
					}
					goto IL_084c;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					if (b != 21)
					{
						num = 13;
						break;
					}
					goto IL_1a8d;
				case 44:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 34;
						break;
					}
					goto IL_1148;
				case 129:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 19)
					{
						num = 7;
						break;
					}
					goto IL_1a8d;
				case 4:
					if (20 <= b)
					{
						num = 73;
						break;
					}
					goto IL_0301;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out reject);
					if (b != 13)
					{
						num = 86;
						break;
					}
					goto IL_1a8d;
				case 10:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					goto IL_15c0;
				case 108:
					value.EndItem = endItem;
					goto IL_1002;
				case 94:
					value.IsRead = isRead;
					value.directory = directoryFriend;
					value.ItemType = itemType;
					value.PhoneMsg = phoneMsg;
					value.EmojiId = emojiId;
					value.Img = img;
					value.titleTxt = phoneTxt;
					value.ShareTxt = shareTxt;
					value.ShareSourceTxt = shareSourceTxt;
					value.ShareSourceImg = shareSourceImg;
					value.WithdrawMsgIds = withdrawMsgIds;
					value.ID = iD;
					value.Reject = reject;
					value.EndItem = endItem;
					value.linkPreviewImg = text;
					value.canPreviewImg = flag2;
					value.linkLoadTime = num2;
					value.isSendOver = flag;
					value.hasShow = flag3;
					value.stamp = num3;
					value.immortal = flag4;
					value.linkType = num4;
					return;
				case 97:
					value.PhoneMsg = phoneMsg;
					goto IL_0af4;
				case 60:
					value.EmojiId = emojiId;
					goto IL_0e44;
				case 95:
					value.directory = directoryFriend;
					goto IL_16af;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out reject);
					if (b != 13)
					{
						num = 23;
						break;
					}
					goto IL_1a8d;
				case 27:
					value.ShareTxt = shareTxt;
					goto IL_16e1;
				case 142:
					value.Reject = reject;
					goto IL_124b;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 17)
					{
						num = 110;
						break;
					}
					goto IL_1a8d;
				case 132:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ulong>(out iD);
					if (b != (12))
					{
						num = 62;
						break;
					}
					goto IL_1a8d;
				case 98:
					num6 = 22;
					goto IL_1abe;
				case 35:
					if (6 <= b)
					{
						num = 22;
						break;
					}
					goto IL_113c;
				case 125:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 136;
						break;
					}
					goto IL_1a8d;
				case 50:
					value.linkLoadTime = num2;
					goto IL_0716;
				case 2:
					value.isSendOver = flag;
					goto IL_103c;
				case 58:
					value.linkType = num4;
					return;
				case 3:
					value.PhoneMsg = phoneMsg;
					goto IL_1a99;
				case 75:
					img = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 41;
						break;
					}
					goto IL_1a8d;
				case 102:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 18)
					{
						num = 129;
						break;
					}
					goto IL_1a8d;
				case 64:
					if (11 <= b)
					{
						num = 15;
						break;
					}
					goto IL_1102;
				case 81:
					value.IsRead = isRead;
					goto IL_0c8a;
				case 17:
					if (5 <= b)
					{
						num = 74;
						break;
					}
					goto IL_039b;
				case 54:
					if (22 <= b)
					{
						num = 88;
						break;
					}
					return;
				case 127:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ChatItemType>(out itemType);
					if (b != 3)
					{
						num = 105;
						break;
					}
					goto IL_1a8d;
				case 104:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 68;
						break;
					}
					goto IL_1aa5;
				case 6:
					if (5 <= b)
					{
						num = 60;
						break;
					}
					goto IL_0e44;
				case 93:
					if (14 <= b)
					{
						num = 108;
						break;
					}
					goto IL_1002;
				case 45:
					value.immortal = flag4;
					goto IL_065a;
				case 57:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 121;
						break;
					}
					goto IL_1a8d;
				case 140:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isRead);
					if (b != (1))
					{
						num = 112;
						break;
					}
					goto IL_1a8d;
				case 133:
					if (17 <= b)
					{
						num = 124;
						break;
					}
					goto IL_0f21;
				case 89:
					if (13 <= b)
					{
						num = 142;
						break;
					}
					goto IL_124b;
				case 22:
					value.Img = img;
					goto IL_113c;
				case 8:
					num6 = 22;
					goto IL_1abe;
				case 31:
					value.Reject = reject;
					goto IL_0a3a;
				case 126:
					value.ShareSourceTxt = shareSourceTxt;
					goto IL_084c;
				case 92:
					if (13 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0a3a;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ulong>(out iD);
					if (b != (12))
					{
						num = 9;
						break;
					}
					goto IL_1a8d;
				case 55:
					value.ShareSourceTxt = shareSourceTxt;
					goto IL_0590;
				case 147:
					if (21 <= b)
					{
						num = 45;
						break;
					}
					goto IL_065a;
				case 29:
					num = ((b <= b2) ? 134 : 61);
					break;
				case 0:
					value.linkPreviewImg = text;
					goto IL_06a4;
				case 56:
					value.canPreviewImg = flag2;
					goto IL_1511;
				case 12:
					value.hasShow = flag3;
					goto IL_1337;
				case 26:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 81;
						break;
					}
					goto IL_0c8a;
				case 80:
					if (2 <= b)
					{
						num = 95;
						break;
					}
					goto IL_16af;
				case 118:
					if (19 <= b)
					{
						num = 12;
						break;
					}
					goto IL_1337;
				case 69:
					value.immortal = flag4;
					goto IL_11da;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref phoneMsg);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 120;
						break;
					}
					goto IL_1a8d;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref shareTxt);
					if (b != 8)
					{
						num = 67;
						break;
					}
					goto IL_1a8d;
				case 103:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ChatItemType>(out itemType);
					if (b != 3)
					{
						num = 46;
						break;
					}
					goto IL_1a8d;
				case 116:
					value = new ChatItemData();
					num = (MemoryPackSerializer.release ? 42 : 26);
					break;
				case 135:
					if (10 <= b)
					{
						num = 16;
						break;
					}
					goto IL_1428;
				case 130:
					if ((12) <= b)
					{
						num = 141;
						break;
					}
					goto IL_0c0a;
				case 111:
					if (8 <= b)
					{
						num = 79;
						break;
					}
					goto IL_1571;
				case 76:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref shareSourceTxt);
					if (b != 9)
					{
						num = 84;
						break;
					}
					goto IL_1a8d;
				case 53:
					if (9 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0590;
				case 128:
					if (4 <= b)
					{
						num = 3;
						break;
					}
					goto IL_1a99;
				case 144:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out emojiId);
					if (b != 5)
					{
						num = 75;
						break;
					}
					goto IL_1a8d;
				case 34:
					value.linkPreviewImg = text;
					goto IL_1148;
				case 107:
					if (7 <= b)
					{
						num = 38;
						break;
					}
					goto IL_07f8;
				case 84:
					shareSourceImg = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 10)
					{
						num = 14;
						break;
					}
					goto IL_1a8d;
				case 74:
					value.EmojiId = emojiId;
					goto IL_039b;
				case 124:
					value.linkLoadTime = num2;
					goto IL_0f21;
				case 77:
					if (19 <= b)
					{
						num = 78;
						break;
					}
					goto IL_0d62;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					if (b != 20)
					{
						num = 146;
						break;
					}
					goto IL_1a8d;
				case 25:
					if (18 <= b)
					{
						num = 119;
						break;
					}
					goto IL_11fc;
				case 139:
					isRead = value.IsRead;
					directoryFriend = value.directory;
					itemType = value.ItemType;
					phoneMsg = value.PhoneMsg;
					emojiId = value.EmojiId;
					img = value.Img;
					phoneTxt = value.titleTxt;
					shareTxt = value.ShareTxt;
					shareSourceTxt = value.ShareSourceTxt;
					shareSourceImg = value.ShareSourceImg;
					withdrawMsgIds = value.WithdrawMsgIds;
					iD = value.ID;
					reject = value.Reject;
					endItem = value.EndItem;
					text = value.linkPreviewImg;
					flag2 = value.canPreviewImg;
					num2 = value.linkLoadTime;
					flag = value.isSendOver;
					flag3 = value.hasShow;
					num3 = value.stamp;
					flag4 = value.immortal;
					num4 = value.linkType;
					goto IL_0e29;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref phoneTxt);
					if (b != 7)
					{
						num = 137;
						break;
					}
					goto IL_1a8d;
				case 40:
					value.titleTxt = phoneTxt;
					goto IL_0d9e;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					if (b != 19)
					{
						num = 123;
						break;
					}
					goto IL_1a8d;
				case 146:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					if (b != 21)
					{
						num = 82;
						break;
					}
					goto IL_1a8d;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref directoryFriend);
					if (b != 2)
					{
						num = 103;
						break;
					}
					goto IL_1a8d;
				case 122:
					if (ExprUtility.Xor((2145438344), (2145438343)) <= b)
					{
						num = 0;
						break;
					}
					goto IL_06a4;
				case 63:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0a83;
				case 33:
					value.directory = directoryFriend;
					goto IL_0a83;
				case 141:
					value.ID = iD;
					goto IL_0c0a;
				case 145:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref phoneTxt);
					if (b != 7)
					{
						num = 59;
						break;
					}
					goto IL_1a8d;
				case 24:
					if (21 <= b)
					{
						num = 69;
						break;
					}
					goto IL_11da;
				case 138:
					if (8 <= b)
					{
						num = 27;
						break;
					}
					goto IL_16e1;
				case 105:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref phoneMsg);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 144;
						break;
					}
					goto IL_1a8d;
				case 110:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 18)
					{
						num = 18;
						break;
					}
					goto IL_1a8d;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					_ = 22;
					goto IL_1a8d;
				case 73:
					value.stamp = num3;
					goto IL_0301;
				case 66:
					value.canPreviewImg = flag2;
					goto IL_03b3;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanagedArray(ref withdrawMsgIds);
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 52;
						break;
					}
					goto IL_1a8d;
				case 109:
					value.Img = img;
					goto IL_1565;
				case 30:
					if (6 <= b)
					{
						num = 109;
						break;
					}
					goto IL_1565;
				case 43:
					if (7 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0d9e;
				case 39:
					isRead = value.IsRead;
					directoryFriend = value.directory;
					itemType = value.ItemType;
					phoneMsg = value.PhoneMsg;
					emojiId = value.EmojiId;
					img = value.Img;
					phoneTxt = value.titleTxt;
					shareTxt = value.ShareTxt;
					shareSourceTxt = value.ShareSourceTxt;
					shareSourceImg = value.ShareSourceImg;
					withdrawMsgIds = value.WithdrawMsgIds;
					iD = value.ID;
					reject = value.Reject;
					endItem = value.EndItem;
					text = value.linkPreviewImg;
					flag2 = value.canPreviewImg;
					num2 = value.linkLoadTime;
					flag = value.isSendOver;
					flag3 = value.hasShow;
					num3 = value.stamp;
					flag4 = value.immortal;
					num4 = value.linkType;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isRead);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref directoryFriend);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ChatItemType>(out itemType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref phoneMsg);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out emojiId);
					img = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref phoneTxt);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref shareTxt);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref shareSourceTxt);
					shareSourceImg = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanagedArray(ref withdrawMsgIds);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ulong>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out reject);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out endItem);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num3);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag4);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					goto IL_0d6e;
				case 120:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out emojiId);
					if (b != 5)
					{
						num = 114;
						break;
					}
					goto IL_1a8d;
				case 49:
					shareSourceImg = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 10)
					{
						num = 28;
						break;
					}
					goto IL_1a8d;
				case 117:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isRead);
					directoryFriend = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<DirectoryFriend>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ChatItemType>(out itemType);
					phoneMsg = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<PhoneTxt>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out emojiId);
					img = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					phoneTxt = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<PhoneTxt>();
					shareTxt = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<PhoneTxt>();
					shareSourceTxt = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<PhoneTxt>();
					shareSourceImg = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					withdrawMsgIds = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanagedArray<ulong>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ulong, bool, bool>(out iD, out reject, out endItem);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int, bool, bool, int, bool, int>(out flag2, out num2, out flag, out flag3, out num3, out flag4, out num4);
					goto IL_1a1e;
				case 131:
					value.ItemType = itemType;
					goto IL_0b00;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref shareSourceTxt);
					if (b != 9)
					{
						num = 49;
						break;
					}
					goto IL_1a8d;
				case 71:
					if ((12) <= b)
					{
						num = 20;
						break;
					}
					goto IL_0f79;
				case 119:
					value.isSendOver = flag;
					goto IL_11fc;
				case 5:
					{
						value.ItemType = itemType;
						goto IL_15c0;
					}
					IL_0a2e:
					num = 147;
					break;
					IL_084c:
					num = 135;
					break;
					IL_1565:
					num = 107;
					break;
					IL_0af4:
					num = 6;
					break;
					IL_1aa5:
					num = 71;
					break;
					IL_0a06:
					num = 122;
					break;
					IL_0a83:
					num = 10;
					break;
					IL_0d62:
					num = 4;
					break;
					IL_0d9e:
					num = 138;
					break;
					IL_11fc:
					num = 118;
					break;
					IL_1511:
					num = 48;
					break;
					IL_123f:
					num = 64;
					break;
					IL_0c0a:
					num = 89;
					break;
					IL_1428:
					num = 104;
					break;
					IL_0d6e:
					num = 94;
					break;
					IL_1a1e:
					num = 116;
					break;
					IL_11da:
					num = 54;
					break;
					IL_1337:
					num = 70;
					break;
					IL_06a4:
					num = 36;
					break;
					IL_0716:
					num = 96;
					break;
					IL_0590:
					num = 32;
					break;
					IL_0f79:
					num = 92;
					break;
					IL_0a3a:
					num = 100;
					break;
					IL_191c:
					num = 63;
					break;
					IL_0f21:
					num = 25;
					break;
					IL_1571:
					num = 99;
					break;
					IL_0b00:
					num = 21;
					break;
					IL_065a:
					num = 72;
					break;
					IL_1a8d:
					num = 87;
					break;
					IL_039b:
					num = 30;
					break;
					IL_0c8a:
					num = 80;
					break;
					IL_1a99:
					num = 17;
					break;
					IL_07f8:
					num = 111;
					break;
					IL_103c:
					num = 77;
					break;
					IL_113c:
					num = 43;
					break;
					IL_1abe:
					num5 = num6;
					num = 90;
					break;
					IL_1102:
					num = 130;
					break;
					IL_124b:
					num = 93;
					break;
					IL_16e1:
					num = 53;
					break;
					IL_16af:
					num = 115;
					break;
					IL_0e44:
					num = 35;
					break;
					IL_1002:
					num = 44;
					break;
					IL_0e29:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 106 : 140);
						break;
					}
					goto IL_1a8d;
					IL_15c0:
					num = 128;
					break;
					IL_0301:
					num = 24;
					break;
					IL_03b3:
					num = 133;
					break;
					IL_1148:
					num = 143;
					break;
				}
			}
		}
	}
}
