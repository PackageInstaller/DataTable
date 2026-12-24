namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("手机/链接信息", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[StoryType(1)]
	[Color("E79038", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class SendLinkNode : SendPhoneMsgNode, IMemoryPackable<SendLinkNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class SendLinkNodeFormatter : MemoryPackFormatter<SendLinkNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SendLinkNode value)
			{
				SendLinkNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SendLinkNode value)
			{
				SendLinkNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("linkImagePath")]
		[Game.Base.UniScript.CanvasCore.Design.Name("链接图片路径", 0)]
		[MemoryPackOrder(3)]
		public string linkImagePath;

		[fsSerializeAs("linkType")]
		[Game.Base.UniScript.CanvasCore.Design.Name("链接类型", 0)]
		[MemoryPackOrder(12)]
		public ELinkType linkType;

		[fsSerializeAs("photoOrientation")]
		[Game.Base.UniScript.CanvasCore.Design.Name("拍照方向", 0)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("IsPhotoLink", 1)]
		[MemoryPackOrder(13)]
		public EPhotoOrientation photoOrientation;

		[fsSerializeAs("playPhotoOpenAnim")]
		[Game.Base.UniScript.CanvasCore.Design.Name("是否播放拍照开屏动画", 0)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("IsPhotoLink", 1)]
		[MemoryPackOrder(14)]
		public bool playPhotoOpenAnim = (byte)(1) != 0;

		[fsSerializeAs("titleID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("标题文本ID", 0)]
		[MemoryPackOrder(4)]
		public int titleID;

		[fsSerializeAs("contentID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("内容文本ID", 0)]
		[MemoryPackOrder(5)]
		public int contentID;

		[fsSerializeAs("shareSourceID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("分享来源文本ID", 0)]
		[MemoryPackOrder(6)]
		public int shareSourceID;

		[fsSerializeAs("shareSourceImagePath")]
		[Game.Base.UniScript.CanvasCore.Design.Name("分享来源图片路径", 0)]
		[MemoryPackOrder(7)]
		public string shareSourceImagePath;

		[fsSerializeAs("linkPreviewImg")]
		[Game.Base.UniScript.CanvasCore.Design.Name("链接内容", 0)]
		[MemoryPackOrder(8)]
		public string linkPreviewImg;

		[fsSerializeAs("linkLoadTime")]
		[Game.Base.UniScript.CanvasCore.Design.Name("链接加载时间(毫秒)", 0)]
		[MemoryPackOrder(9)]
		public int linkLoadTime = 1000;

		[fsSerializeAs("useMessageGroup")]
		[Game.Base.UniScript.CanvasCore.Design.Name("读取信息组", 0)]
		[Tooltip("勾选后，文字消息ID为信息组ID")]
		[MemoryPackOrder(10)]
		public bool useMessageGroup;

		[fsSerializeAs("messageGroupID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("信息组ID", 0)]
		[MemoryPackOrder(11)]
		public int messageGroupID;

		[MemoryPackIgnore]
		public Action<Evt_PhoneLinkClickScanObject> _onLinkClickScanHandler;

		[MemoryPackIgnore]
		public bool IsPhotoLink => linkType == (ELinkType)(1);

		static SendLinkNode()
		{
			SendLinkNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_978_default;
			__obf_state_978_3:
				if (!MemoryPackFormatterProvider.IsRegistered<EPhotoOrientation>())
				{
					goto __obf_state_978_5;
				}
				goto IL_0061;
			__obf_state_978_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SendLinkNode[]>)(new ArrayFormatter<SendLinkNode>()));
				goto IL_0051;
			__obf_state_978_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				goto IL_0059;
			__obf_state_978_12:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_978_9;
				}
				goto IL_0059;
			__obf_state_978_0:
				if (!MemoryPackFormatterProvider.IsRegistered<List<bool>>())
				{
					goto __obf_state_978_10;
				}
				return;
			__obf_state_978_6:
				if (!MemoryPackFormatterProvider.IsRegistered<SendLinkNode[]>())
				{
					goto __obf_state_978_2;
				}
				goto IL_0051;
			__obf_state_978_1:
				if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
				{
					goto __obf_state_978_8;
				}
				goto IL_019d;
			__obf_state_978_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SendLinkNode>())
				{
					goto __obf_state_978_7;
				}
				goto IL_01c4;
			__obf_state_978_13:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_978_15;
				}
				goto IL_0192;
			__obf_state_978_14:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ELinkType>)(new UnmanagedFormatter<ELinkType>()));
				goto IL_013e;
			__obf_state_978_15:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0192;
			__obf_state_978_4:
				if (!MemoryPackFormatterProvider.IsRegistered<ELinkType>())
				{
					goto __obf_state_978_14;
				}
				goto IL_013e;
			__obf_state_978_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
				goto IL_019d;
			__obf_state_978_10:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<bool>>)(new ListFormatter<bool>()));
				return;
			__obf_state_978_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EPhotoOrientation>)(new UnmanagedFormatter<EPhotoOrientation>()));
				goto IL_0061;
			__obf_state_978_7:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SendLinkNode>)(new SendLinkNodeFormatter()));
					goto IL_01c4;
				}
			IL_0061:
				goto __obf_state_978_0;
			IL_013e:
				goto __obf_state_978_3;
			IL_0192:
				goto __obf_state_978_12;
			IL_0059:
				goto __obf_state_978_1;
			IL_01c4:
				goto __obf_state_978_6;
			IL_019d:
				goto __obf_state_978_4;
			IL_0051:
				goto __obf_state_978_13;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SendLinkNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (33) : (33));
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
			writer.WriteString(value.linkImagePath);
			writer.WriteUnmanaged(in value.titleID, in value.contentID, in value.shareSourceID);
			writer.WriteString(value.shareSourceImagePath);
			writer.WriteString(value.linkPreviewImg);
			writer.WriteUnmanaged(in value.linkLoadTime, in value.useMessageGroup, in value.messageGroupID, in value.linkType, in value.photoOrientation, in value.playPhotoOpenAnim, in value.nodeIndex, in value.noticeRejectDelay, in value.msgRead, in value.msgDelayMS, in value.friendID, in value.toID, in value.skipAsDefault, in value.msgOptionsDelayMS);
			writer.WriteValue(in value.sendChoices);
			writer.WriteUnmanaged(in value.isDynamicFriend, in value.msgInputDelayMS);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SendLinkNode? value)
		{
			int num = 59;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num9 = default;
			int num2 = default;
			bool flag2 = default;
			List<string> list = default;
			int num4 = default;
			int num12 = default;
			int num8 = default;
			bool flag3 = default;
			bool flag5 = default;
			EPhotoOrientation ePhotoOrientation = default;
			ELinkType eLinkType = default;
			List<int> list3 = default;
			long num11 = default;
			int num5 = default;
			bool flag6 = default;
			bool flag = default;
			bool flag4 = default;
			List<bool> list2 = default;
			int num13 = default;
			long num14 = default;
			int num10 = default;
			int num6 = default;
			int num7 = default;
			long num3 = default;
			byte b2 = default;
			string uID = default;
			string text4 = default;
			string grouptag = default;
			string text = default;
			string text3 = default;
			string text5 = default;
			string text2 = default;
			int num15 = default;
			while (true)
			{
				int num16;
				switch (num)
				{
				case 168:
					if (9 <= b)
					{
						num = 0;
						break;
					}
					goto IL_20fa;
				case 209:
					value._ID = iD;
					goto IL_0a9c;
				case 105:
					value.linkPreviewImg = text2;
					goto IL_0821;
				case 185:
					value._inputPortValues = inputPortValues;
					goto IL_192f;
				case 13:
					if (ExprUtility.Add((-225272162), (225272183)) <= b)
					{
						num = 175;
						break;
					}
					goto IL_1ff3;
				case 151:
					value.nodeIndex = num9;
					goto IL_1fdb;
				case 7:
					if ((0x663CB294 ^ 1715253903) <= b)
					{
						num = 187;
						break;
					}
					goto IL_082d;
				case 64:
					if (26 <= b)
					{
						num = 66;
						break;
					}
					goto IL_1915;
				case 63:
					if (16 <= b)
					{
						num = 105;
						break;
					}
					goto IL_0821;
				case 184:
					if (16 <= b)
					{
						num = 157;
						break;
					}
					goto IL_1123;
				case 123:
					value._grouptag = grouptag;
					goto IL_1fe7;
				case 148:
					value.shareSourceID = num2;
					goto IL_138f;
				case 135:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 87;
						break;
					}
					goto IL_24b9;
				case 28:
					if (13 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0446;
				case 56:
					if (8 <= b)
					{
						num = 5;
						break;
					}
					goto IL_2535;
				case 182:
					if (5 <= b)
					{
						num = 209;
						break;
					}
					goto IL_0a9c;
				case 87:
					value.reject = flag2;
					goto IL_24b9;
				case 115:
					if ((25) <= b)
					{
						num = 173;
						break;
					}
					goto IL_0ca0;
				case 195:
					if ((0x23965891 ^ 597055631) <= b)
					{
						num = 138;
						break;
					}
					goto IL_2116;
				case 26:
					if (7 <= b)
					{
						num = 180;
						break;
					}
					goto IL_1d21;
				case 140:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 11)
					{
						num = 2;
						break;
					}
					goto IL_0e20;
				case 176:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != 8)
					{
						num = 98;
						break;
					}
					goto IL_0e20;
				case 202:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 125;
						break;
					}
					goto IL_0e20;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 163;
						break;
					}
					goto IL_0e20;
				case 85:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != ExprUtility.Add((-603827156), (603827175)))
					{
						num = 76;
						break;
					}
					goto IL_0e20;
				case 187:
					value.friendID = num12;
					goto IL_082d;
				case 136:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num8)));
					if (b != 17)
					{
						num = 55;
						break;
					}
					goto IL_0e20;
				case 93:
					value._name = text4;
					goto IL_0a1e;
				case 190:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num12)));
					if (b != (0x663CB294 ^ 1715253903))
					{
						num = 46;
						break;
					}
					goto IL_0e20;
				case 128:
					value.playPhotoOpenAnim = flag3;
					goto IL_07af;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != (29))
					{
						num = 206;
						break;
					}
					goto IL_0e20;
				case 117:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 148;
						break;
					}
					goto IL_138f;
				case 83:
					value.photoOrientation = ePhotoOrientation;
					goto IL_1383;
				case 103:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ELinkType>(out *(ELinkType*)((UIntPtr)(&eLinkType)));
					if (b != 20)
					{
						num = 134;
						break;
					}
					goto IL_0e20;
				case 112:
					value.linkLoadTime = num8;
					goto IL_115f;
				case 134:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EPhotoOrientation>(out *(EPhotoOrientation*)((UIntPtr)(&ePhotoOrientation)));
					if (b != 21)
					{
						num = 3;
						break;
					}
					goto IL_0e20;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num9)));
					if (b != 23)
					{
						num = 141;
						break;
					}
					goto IL_0e20;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list3)));
					if (b != 7)
					{
						num = 75;
						break;
					}
					goto IL_0e20;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num11)));
					if (b != 26)
					{
						num = 190;
						break;
					}
					goto IL_0e20;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 14)
					{
						num = 150;
						break;
					}
					goto IL_0e20;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					if (b != 9)
					{
						num = 193;
						break;
					}
					goto IL_0e20;
				case 18:
					value.linkImagePath = text3;
					goto IL_233a;
				case 201:
					if (31 <= b)
					{
						num = 50;
						break;
					}
					goto IL_2206;
				case 181:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					if (b != 32)
					{
						num = 45;
						break;
					}
					goto IL_0e20;
				case 91:
					value.shareSourceImagePath = text5;
					goto IL_1c32;
				case 170:
					value.messageGroupID = num4;
					goto IL_10f1;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 18)
					{
						num = 34;
						break;
					}
					goto IL_0e20;
				case 179:
					if (18 <= b)
					{
						num = 205;
						break;
					}
					goto IL_13e5;
				case 90:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num9)));
					if (b != 23)
					{
						num = 101;
						break;
					}
					goto IL_0e20;
				case 76:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ELinkType>(out *(ELinkType*)((UIntPtr)(&eLinkType)));
					if (b != ExprUtility.Multiply((-875938825), (1760768908)))
					{
						num = 143;
						break;
					}
					goto IL_0e20;
				case 156:
					num = ((value != null) ? 203 : 188);
					break;
				case 175:
					value.photoOrientation = ePhotoOrientation;
					goto IL_1ff3;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 116 : 124);
					}
					else
					{
						num = 100;
					}
					break;
				case 35:
					if (32 <= b)
					{
						num = 58;
						break;
					}
					goto IL_0aa8;
				case 102:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != ExprUtility.Xor((1470916642), (1470916667)))
					{
						num = 33;
						break;
					}
					goto IL_0e20;
				case 145:
					if (22 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0ba2;
				case 82:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<bool>?*)((UIntPtr)(&list2)));
					if (b != ExprUtility.Add((-883016648), (883016679)))
					{
						num = 181;
						break;
					}
					goto IL_0e20;
				case 199:
					value.sendChoices = list2;
					goto IL_0ac0;
				case 32:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 129;
						break;
					}
					goto IL_0e20;
				case 80:
					if ((24) <= b)
					{
						num = 17;
						break;
					}
					goto IL_219e;
				case 41:
					if (2 <= b)
					{
						num = 130;
						break;
					}
					goto IL_0be3;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 18)
					{
						num = 85;
						break;
					}
					goto IL_0e20;
				case 5:
					value.choiceNames = list;
					goto IL_2535;
				case 132:
					value.useMessageGroup = flag;
					goto IL_1f5b;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num13)));
					if (b != 28)
					{
						num = 74;
						break;
					}
					goto IL_0e20;
				case 153:
					if (2 <= b)
					{
						num = 93;
						break;
					}
					goto IL_0a1e;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num14)));
					ExprUtility.Add((-1712765078), (1712765111));
					goto IL_0e20;
				case 10:
					value.playPhotoOpenAnim = flag3;
					goto IL_0ba2;
				case 172:
					value.messageGroupID = num4;
					goto IL_05b6;
				case 17:
					value.noticeRejectDelay = num10;
					goto IL_219e;
				case 143:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EPhotoOrientation>(out *(EPhotoOrientation*)((UIntPtr)(&ePhotoOrientation)));
					if (b != 21)
					{
						num = 191;
						break;
					}
					goto IL_0e20;
				case 118:
					value.msgInputDelayMS = num14;
					return;
				case 139:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num11)));
					if (b != 26)
					{
						num = 36;
						break;
					}
					goto IL_0e20;
				case 107:
					if (value != null)
					{
						goto IL_1287;
					}
					goto IL_1f01;
				case 97:
					if (6 <= b)
					{
						num = 72;
						break;
					}
					goto IL_202a;
				case 150:
					text5 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 67;
						break;
					}
					goto IL_0e20;
				case 200:
					value.shareSourceImagePath = text5;
					goto IL_0bfb;
				case 207:
					value.senderID = num5;
					goto IL_205a;
				case 74:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != (29))
					{
						num = 95;
						break;
					}
					goto IL_0e20;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num14)));
					if (b != 33)
					{
					}
					goto IL_0e20;
				case 137:
					uID = null;
					text4 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					list3 = null;
					list = null;
					num5 = 0;
					flag2 = (byte)(0) != 0;
					text3 = null;
					num6 = 0;
					num7 = 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					text5 = null;
					text2 = null;
					num8 = 0;
					flag = (byte)(0) != 0;
					num4 = 0;
					eLinkType = (ELinkType)(0);
					ePhotoOrientation = (EPhotoOrientation)(0);
					flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num9 = 0;
					num10 = ExprUtility.Multiply((-1691519837), (0));
					flag4 = (byte)(0) != 0;
					num11 = ExprUtility.Multiply((-1691519837), (0));
					num12 = ExprUtility.Multiply((-1691519837), (0));
					num13 = 0;
					flag5 = (byte)(0) != 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					list2 = null;
					flag6 = (byte)(0) != 0;
					num14 = 0;
					goto IL_26ec;
				case 212:
					if (ExprUtility.Xor((886044102), (886044123)) <= b)
					{
						num = 147;
						break;
					}
					goto IL_2571;
				case 48:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SendLinkNode)), ((b2)), ((b)));
					return;
				case 66:
					value.msgDelayMS = num11;
					goto IL_1915;
				case 0:
					value.senderID = num5;
					goto IL_20fa;
				case 157:
					value.linkPreviewImg = text2;
					goto IL_1123;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 15;
						break;
					}
					goto IL_0e20;
				case 158:
					value.toID = num13;
					goto IL_0db7;
				case 130:
					value._name = text4;
					goto IL_0be3;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					if (b != (12))
					{
						num = 154;
						break;
					}
					goto IL_0e20;
				case 142:
					text4 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 202;
						break;
					}
					goto IL_0e20;
				case 75:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != 8)
					{
						num = 69;
						break;
					}
					goto IL_0e20;
				case 162:
					if (6 <= b)
					{
						num = 185;
						break;
					}
					goto IL_192f;
				case 27:
					if (33 <= b)
					{
						num = 88;
						break;
					}
					return;
				case 126:
					if (28 <= b)
					{
						num = 158;
						break;
					}
					goto IL_0db7;
				case 89:
					if (ExprUtility.Add((-1712765078), (1712765111)) <= b)
					{
						num = 118;
						break;
					}
					return;
				case 211:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 61;
						break;
					}
					goto IL_047f;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 43;
						break;
					}
					goto IL_0e20;
				case 1:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 91;
						break;
					}
					goto IL_1c32;
				case 78:
					num = ((value != null) ? 177 : 137);
					break;
				case 146:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 113;
						break;
					}
					goto IL_0e20;
				case 198:
					if (26 <= b)
					{
						num = 131;
						break;
					}
					goto IL_21d8;
				case 58:
					value.isDynamicFriend = flag6;
					goto IL_0aa8;
				case 94:
					if (31 <= b)
					{
						num = 199;
						break;
					}
					goto IL_0ac0;
				case 109:
					if (ExprUtility.Xor((886044102), (886044123)) <= b)
					{
						num = 110;
						break;
					}
					goto IL_09c0;
				case 210:
					if (4 <= b)
					{
						num = 166;
						break;
					}
					goto IL_0395;
				case 52:
					value.reject = flag2;
					goto IL_037b;
				case 84:
					if (11 <= b)
					{
						num = 11;
						break;
					}
					goto IL_1bb0;
				case 205:
					value.useMessageGroup = flag;
					goto IL_13e5;
				case 100:
					value = null;
					return;
				case 37:
					if (19 <= b)
					{
						num = 170;
						break;
					}
					goto IL_10f1;
				case 159:
					value._UID = uID;
					goto IL_0c21;
				case 177:
					uID = value._UID;
					text4 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list3 = value.choiceIds;
					list = value.choiceNames;
					num5 = value.senderID;
					flag2 = value.reject;
					text3 = value.linkImagePath;
					num6 = value.titleID;
					num7 = value.contentID;
					num2 = value.shareSourceID;
					text5 = value.shareSourceImagePath;
					text2 = value.linkPreviewImg;
					num8 = value.linkLoadTime;
					flag = value.useMessageGroup;
					num4 = value.messageGroupID;
					eLinkType = value.linkType;
					ePhotoOrientation = value.photoOrientation;
					flag3 = value.playPhotoOpenAnim;
					num9 = value.nodeIndex;
					num10 = value.noticeRejectDelay;
					flag4 = value.msgRead;
					num11 = value.msgDelayMS;
					num12 = value.friendID;
					num13 = value.toID;
					flag5 = value.skipAsDefault;
					num3 = value.msgOptionsDelayMS;
					list2 = value.sendChoices;
					flag6 = value.isDynamicFriend;
					num14 = value.msgInputDelayMS;
					goto IL_26ec;
				case 16:
					if (13 <= b)
					{
						num = 149;
						break;
					}
					goto IL_22eb;
				case 124:
					num16 = 33;
					goto IL_274b;
				case 11:
					value.linkImagePath = text3;
					goto IL_1bb0;
				case 183:
					if (20 <= b)
					{
						num = 38;
						break;
					}
					goto IL_1c3e;
				case 101:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num10)));
					if (b != (24))
					{
						num = 152;
						break;
					}
					goto IL_0e20;
				case 51:
					value._grouptag = grouptag;
					goto IL_13d9;
				case 24:
					if (17 <= b)
					{
						num = 160;
						break;
					}
					goto IL_1f0d;
				case 203:
					uID = value._UID;
					text4 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list3 = value.choiceIds;
					list = value.choiceNames;
					num5 = value.senderID;
					flag2 = value.reject;
					text3 = value.linkImagePath;
					num6 = value.titleID;
					num7 = value.contentID;
					num2 = value.shareSourceID;
					text5 = value.shareSourceImagePath;
					text2 = value.linkPreviewImg;
					num8 = value.linkLoadTime;
					flag = value.useMessageGroup;
					num4 = value.messageGroupID;
					eLinkType = value.linkType;
					ePhotoOrientation = value.photoOrientation;
					flag3 = value.playPhotoOpenAnim;
					num9 = value.nodeIndex;
					num10 = value.noticeRejectDelay;
					flag4 = value.msgRead;
					num11 = value.msgDelayMS;
					num12 = value.friendID;
					num13 = value.toID;
					flag5 = value.skipAsDefault;
					num3 = value.msgOptionsDelayMS;
					list2 = value.sendChoices;
					flag6 = value.isDynamicFriend;
					num14 = value.msgInputDelayMS;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text4 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num7)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					text5 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num8)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ELinkType>(out *(ELinkType*)((UIntPtr)(&eLinkType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EPhotoOrientation>(out *(EPhotoOrientation*)((UIntPtr)(&ePhotoOrientation)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num9)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num10)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num11)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num12)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num13)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<bool>?*)((UIntPtr)(&list2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num14)));
					goto IL_1287;
				case 189:
					if (28 <= b)
					{
						num = 99;
						break;
					}
					goto IL_1e2d;
				case 88:
					value.msgInputDelayMS = num14;
					return;
				case 110:
					value.skipAsDefault = flag5;
					goto IL_09c0;
				case 119:
					if (ExprUtility.Multiply((-1705688535), (-2088206810)) <= b)
					{
						num = 128;
						break;
					}
					goto IL_07af;
				case 39:
					value.msgRead = flag4;
					goto IL_12f1;
				case 161:
					if ((12) <= b)
					{
						num = 167;
						break;
					}
					goto IL_0797;
				case 98:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					if (b != 9)
					{
						num = 29;
						break;
					}
					goto IL_0e20;
				case 116:
					num16 = 33;
					goto IL_274b;
				case 111:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 52;
						break;
					}
					goto IL_037b;
				case 14:
					value.titleID = num6;
					goto IL_059a;
				case 192:
					value.choiceNames = list;
					goto IL_26a0;
				case 61:
					value._tag = text;
					goto IL_047f;
				case 121:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 86;
						break;
					}
					goto IL_0e20;
				case 188:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text4 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					list3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool>(out *(int*)((UIntPtr)(&num5)), out *(bool*)((UIntPtr)(&flag2)));
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int>(out *(int*)((UIntPtr)(&num6)), out *(int*)((UIntPtr)(&num7)), out *(int*)((UIntPtr)(&num2)));
					text5 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool, int, ELinkType, EPhotoOrientation, bool, int, int, bool, long, int, int, bool, long>(out *(int*)((UIntPtr)(&num8)), out *(bool*)((UIntPtr)(&flag)), out *(int*)((UIntPtr)(&num4)), out *(ELinkType*)((UIntPtr)(&eLinkType)), out *(EPhotoOrientation*)((UIntPtr)(&ePhotoOrientation)), out *(bool*)((UIntPtr)(&flag3)), out *(int*)((UIntPtr)(&num9)), out *(int*)((UIntPtr)(&num10)), out *(bool*)((UIntPtr)(&flag4)), out *(long*)((UIntPtr)(&num11)), out *(int*)((UIntPtr)(&num12)), out *(int*)((UIntPtr)(&num13)), out *(bool*)((UIntPtr)(&flag5)), out *(long*)((UIntPtr)(&num3)));
					list2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<bool>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, long>(out *(bool*)((UIntPtr)(&flag6)), out *(long*)((UIntPtr)(&num14)));
					goto IL_1f01;
				case 9:
					if (3 <= b)
					{
						num = 51;
						break;
					}
					goto IL_13d9;
				case 204:
					if (23 <= b)
					{
						num = 54;
						break;
					}
					goto IL_2589;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 22)
					{
						num = 90;
						break;
					}
					goto IL_0e20;
				case 38:
					value.linkType = eLinkType;
					goto IL_1c3e;
				case 70:
					value.friendID = num12;
					goto IL_0a4e;
				case 155:
					if ((0x663CB294 ^ 1715253903) <= b)
					{
						num = 70;
						break;
					}
					goto IL_0a4e;
				case 164:
					value.linkType = eLinkType;
					goto IL_1016;
				case 193:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 10)
					{
						num = 208;
						break;
					}
					goto IL_0e20;
				case 125:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 12;
						break;
					}
					goto IL_0e20;
				case 197:
					if (19 <= b)
					{
						num = 172;
						break;
					}
					goto IL_05b6;
				case 113:
					text4 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 32;
						break;
					}
					goto IL_0e20;
				case 50:
					value.sendChoices = list2;
					goto IL_2206;
				case 149:
					value.contentID = num7;
					goto IL_22eb;
				case 152:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != (25))
					{
						num = 139;
						break;
					}
					goto IL_0e20;
				case 133:
					value.noticeRejectDelay = num10;
					goto IL_1cbd;
				case 104:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num13)));
					if (b != 28)
					{
						num = 8;
						break;
					}
					goto IL_0e20;
				case 108:
					value.choiceIds = list3;
					goto IL_13a7;
				case 167:
					value.titleID = num6;
					goto IL_0797;
				case 178:
					if (3 <= b)
					{
						num = 123;
						break;
					}
					goto IL_1fe7;
				case 95:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num3)));
					if (b != (0x23965891 ^ 597055631))
					{
						num = 22;
						break;
					}
					goto IL_0e20;
				case 160:
					value.linkLoadTime = num8;
					goto IL_1f0d;
				case 180:
					value.choiceIds = list3;
					goto IL_1d21;
				case 21:
					if (7 <= b)
					{
						num = 108;
						break;
					}
					goto IL_13a7;
				case 68:
					if (23 <= b)
					{
						num = 151;
						break;
					}
					goto IL_1fdb;
				case 106:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					if (b != 32)
					{
						num = 57;
						break;
					}
					goto IL_0e20;
				case 79:
					value._ID = iD;
					goto IL_2631;
				case 186:
					if ((12) <= b)
					{
						num = 14;
						break;
					}
					goto IL_059a;
				case 171:
					if (5 <= b)
					{
						num = 79;
						break;
					}
					goto IL_2631;
				case 42:
					if (14 <= b)
					{
						num = 60;
						break;
					}
					goto IL_1d15;
				case 154:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num7)));
					if (b != 13)
					{
						num = 20;
						break;
					}
					goto IL_0e20;
				case 73:
					if (8 <= b)
					{
						num = 192;
						break;
					}
					goto IL_26a0;
				case 62:
					text5 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 127;
						break;
					}
					goto IL_0e20;
				case 65:
					value.isDynamicFriend = flag6;
					goto IL_1e39;
				case 4:
					if (ExprUtility.Xor((-1461353317), (-1461353341)) <= b)
					{
						num = 133;
						break;
					}
					goto IL_1cbd;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num12)));
					if (b != (0x663CB294 ^ 1715253903))
					{
						num = 104;
						break;
					}
					goto IL_0e20;
				case 47:
					if (9 <= b)
					{
						num = 207;
						break;
					}
					goto IL_205a;
				case 53:
					b2 = (byte)num15;
					num = ((b != b2) ? 96 : 156);
					break;
				case 147:
					value.skipAsDefault = flag5;
					goto IL_2571;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 140;
						break;
					}
					goto IL_0e20;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 14)
					{
						num = 62;
						break;
					}
					goto IL_0e20;
				case 131:
					value.msgDelayMS = num11;
					goto IL_21d8;
				case 163:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list3)));
					if (b != 7)
					{
						num = 176;
						break;
					}
					goto IL_0e20;
				case 120:
					if (17 <= b)
					{
						num = 112;
						break;
					}
					goto IL_115f;
				case 174:
					if (32 <= b)
					{
						num = 65;
						break;
					}
					goto IL_1e39;
				case 44:
					value._UID = uID;
					goto IL_1e13;
				case 206:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num3)));
					if (b != (0x23965891 ^ 597055631))
					{
						num = 82;
						break;
					}
					goto IL_0e20;
				case 40:
					value.contentID = num7;
					goto IL_0446;
				case 169:
					if ((0x23965891 ^ 597055631) <= b)
					{
						num = 25;
						break;
					}
					goto IL_26c4;
				case 122:
					if (21 <= b)
					{
						num = 83;
						break;
					}
					goto IL_1383;
				case 31:
					if (11 <= b)
					{
						num = 18;
						break;
					}
					goto IL_233a;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<bool>?*)((UIntPtr)(&list2)));
					if (b != 31)
					{
						num = 106;
						break;
					}
					goto IL_0e20;
				case 194:
					if ((25) <= b)
					{
						num = 39;
						break;
					}
					goto IL_12f1;
				case 191:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 22)
					{
						num = 30;
						break;
					}
					goto IL_0e20;
				case 141:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num10)));
					if (b != ExprUtility.Xor((-1461353317), (-1461353341)))
					{
						num = 102;
						break;
					}
					goto IL_0e20;
				case 86:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num7)));
					if (b != 13)
					{
						num = 6;
						break;
					}
					goto IL_0e20;
				case 54:
					value.nodeIndex = num9;
					goto IL_2589;
				case 99:
					value.toID = num13;
					goto IL_1e2d;
				case 196:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num8)));
					if (b != 17)
					{
						num = 23;
						break;
					}
					goto IL_0e20;
				case 173:
					value.msgRead = flag4;
					goto IL_0ca0;
				case 165:
					value._UID = uID;
					value._name = text4;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.choiceIds = list3;
					value.choiceNames = list;
					value.senderID = num5;
					value.reject = flag2;
					value.linkImagePath = text3;
					value.titleID = num6;
					value.contentID = num7;
					value.shareSourceID = num2;
					value.shareSourceImagePath = text5;
					value.linkPreviewImg = text2;
					value.linkLoadTime = num8;
					value.useMessageGroup = flag;
					value.messageGroupID = num4;
					value.linkType = eLinkType;
					value.photoOrientation = ePhotoOrientation;
					value.playPhotoOpenAnim = flag3;
					value.nodeIndex = num9;
					value.noticeRejectDelay = num10;
					value.msgRead = flag4;
					value.msgDelayMS = num11;
					value.friendID = num12;
					value.toID = num13;
					value.skipAsDefault = flag5;
					value.msgOptionsDelayMS = num3;
					value.sendChoices = list2;
					value.isDynamicFriend = flag6;
					value.msgInputDelayMS = num14;
					return;
				case 114:
					if (18 <= b)
					{
						num = 132;
						break;
					}
					goto IL_1f5b;
				case 81:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 200;
						break;
					}
					goto IL_0bfb;
				case 138:
					value.msgOptionsDelayMS = num3;
					goto IL_2116;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 19)
					{
						num = 103;
						break;
					}
					goto IL_0e20;
				case 25:
					value.msgOptionsDelayMS = num3;
					goto IL_26c4;
				case 71:
					if ((1) <= b)
					{
						num = 159;
						break;
					}
					goto IL_0c21;
				case 67:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 16)
					{
						num = 196;
						break;
					}
					goto IL_0e20;
				case 49:
					if ((1) <= b)
					{
						num = 44;
						break;
					}
					goto IL_1e13;
				case 166:
					value._tag = text;
					goto IL_0395;
				case 208:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 11)
					{
						num = 121;
						break;
					}
					goto IL_0e20;
				case 92:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 142;
						break;
					}
					goto IL_0e20;
				case 77:
					if (20 <= b)
					{
						num = 164;
						break;
					}
					goto IL_1016;
				case 144:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 19;
						break;
					}
					goto IL_0e20;
				case 127:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 16)
					{
						num = 136;
						break;
					}
					goto IL_0e20;
				case 213:
					value = new SendLinkNode();
					num = ((!MemoryPackSerializer.release) ? 71 : 49);
					break;
				case 60:
					value.shareSourceID = num2;
					goto IL_1d15;
				case 72:
					value._inputPortValues = inputPortValues;
					goto IL_202a;
				case 129:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 144;
						break;
					}
					goto IL_0e20;
				case 96:
					{
						num = ((b > b2) ? 48 : 78);
						break;
					}
					IL_1f5b:
					num = 37;
					break;
					IL_1fdb:
					num = 4;
					break;
					IL_1d21:
					num = 73;
					break;
					IL_0be3:
					num = 9;
					break;
					IL_219e:
					num = 115;
					break;
					IL_0ac0:
					num = 174;
					break;
					IL_2116:
					num = 94;
					break;
					IL_0ba2:
					num = 204;
					break;
					IL_20fa:
					num = 135;
					break;
					IL_0ca0:
					num = 198;
					break;
					IL_26c4:
					num = 201;
					break;
					IL_0aa8:
					num = 89;
					break;
					IL_1e13:
					num = 41;
					break;
					IL_1ff3:
					num = 119;
					break;
					IL_2535:
					num = 47;
					break;
					IL_1e39:
					num = 27;
					break;
					IL_192f:
					num = 21;
					break;
					IL_1d15:
					num = 81;
					break;
					IL_0446:
					num = 42;
					break;
					IL_13e5:
					num = 197;
					break;
					IL_2631:
					num = 162;
					break;
					IL_10f1:
					num = 183;
					break;
					IL_13a7:
					num = 56;
					break;
					IL_1c32:
					num = 184;
					break;
					IL_1cbd:
					num = 194;
					break;
					IL_24b9:
					num = 31;
					break;
					IL_2206:
					num = 35;
					break;
					IL_1016:
					num = 122;
					break;
					IL_0a4e:
					num = 189;
					break;
					IL_233a:
					num = 186;
					break;
					IL_2589:
					num = 80;
					break;
					IL_26a0:
					num = 168;
					break;
					IL_059a:
					num = 16;
					break;
					IL_138f:
					num = 1;
					break;
					IL_0797:
					num = 28;
					break;
					IL_12f1:
					num = 64;
					break;
					IL_1fe7:
					num = 210;
					break;
					IL_1e2d:
					num = 109;
					break;
					IL_1f0d:
					num = 179;
					break;
					IL_13d9:
					num = 211;
					break;
					IL_1c3e:
					num = 13;
					break;
					IL_274b:
					num15 = num16;
					num = 53;
					break;
					IL_0821:
					num = 120;
					break;
					IL_22eb:
					num = 117;
					break;
					IL_0c21:
					num = 153;
					break;
					IL_115f:
					num = 114;
					break;
					IL_1bb0:
					num = 161;
					break;
					IL_037b:
					num = 84;
					break;
					IL_0395:
					num = 171;
					break;
					IL_1123:
					num = 24;
					break;
					IL_09c0:
					num = 169;
					break;
					IL_1383:
					num = 145;
					break;
					IL_21d8:
					num = 7;
					break;
					IL_07af:
					num = 68;
					break;
					IL_047f:
					num = 182;
					break;
					IL_0a1e:
					num = 178;
					break;
					IL_0a9c:
					num = 97;
					break;
					IL_0db7:
					num = 212;
					break;
					IL_1915:
					num = 155;
					break;
					IL_2571:
					num = 195;
					break;
					IL_26ec:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 92 : 146);
						break;
					}
					goto IL_0e20;
					IL_205a:
					num = 111;
					break;
					IL_0bfb:
					num = 63;
					break;
					IL_082d:
					num = 126;
					break;
					IL_202a:
					num = 26;
					break;
					IL_1287:
					num = 165;
					break;
					IL_1f01:
					num = 213;
					break;
					IL_05b6:
					num = 77;
					break;
					IL_0e20:
					num = 107;
					break;
				}
			}
		}
	}
}
