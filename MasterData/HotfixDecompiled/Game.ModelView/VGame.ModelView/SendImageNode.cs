namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("手机/图片信息", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[StoryType(1)]
	[Color("E79038", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class SendImageNode : SendPhoneMsgNode, IMemoryPackable<SendImageNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class SendImageNodeFormatter : MemoryPackFormatter<SendImageNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SendImageNode value)
			{
				SendImageNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SendImageNode value)
			{
				SendImageNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("imageSource")]
		[Game.Base.UniScript.CanvasCore.Design.Name("图片来源", 0)]
		[Tooltip("图片路径=按资源路径加载；拍照缓存=把上面当作拍照tag，运行时自动按 local: 读识物拍照本地缓存")]
		[MemoryPackOrder(7)]
		public EImageSource imageSource;

		[fsSerializeAs("imagePath")]
		[Game.Base.UniScript.CanvasCore.Design.Name("图片路径/拍照tag", 0)]
		[MemoryPackOrder(4)]
		public string imagePath;

		[fsSerializeAs("canPreviewImg")]
		[Game.Base.UniScript.CanvasCore.Design.Name("是否可以查看大图", 0)]
		[MemoryPackOrder(5)]
		public bool canPreviewImg = (byte)(1) != 0;

		[fsSerializeAs("useMessageGroup")]
		[Game.Base.UniScript.CanvasCore.Design.Name("读取信息组", 0)]
		[Tooltip("勾选后，图片路径为信息组ID，解析后得到图片路径")]
		[MemoryPackOrder(6)]
		public bool useMessageGroup;

		public string ResolveRuntimeImagePath()
		{
			return SendImageNode.ResolveRuntimeImagePath((EImageSource)((int)imageSource), (string)(imagePath));
		}

		public static string ResolveRuntimeImagePath(EImageSource source, string rawPath)
		{
			int num = 4;
			string text = default;
			object obj = default;
			int num3 = default;
			while (true)
			{
				int num2;
				string text2;
				switch (num)
				{
				case 2:
					if (!text.StartsWith("local:", (StringComparison)ExprUtility.Add((2018297415), (-2018297411))))
					{
						num = 1;
						continue;
					}
					return text;
				case 3:
					num2 = (text.StartsWith("local:", (StringComparison)(4)) ? 1 : 0);
					break;
				case 7:
					text = (string)obj;
					num = ((source != (EImageSource)(1)) ? 3 : 5);
					continue;
				default:
					text2 = rawPath;
					if (text2 == null)
					{
						obj = text2;
						num = 0;
						continue;
					}
					goto IL_00f2;
				case 6:
					if (num3 == 0)
					{
						return text;
					}
					num = 2;
					continue;
				case 5:
					num2 = 1;
					break;
				case 0:
					text2 = string.Empty;
					goto IL_00f2;
				case 1:
					{
						return ZString.Concat((string)("local:"), (string)(text));
					}
					IL_00f2:
					obj = text2;
					num = 7;
					continue;
				}
				num3 = num2;
				num = 6;
			}
		}

		static SendImageNode()
		{
			SendImageNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_977_default;
			__obf_state_977_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<int>>)(new ListFormatter<int>()));
				goto IL_012c;
			__obf_state_977_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<bool>>)(new ListFormatter<bool>()));
				return;
			__obf_state_977_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0081;
			__obf_state_977_10:
				if (!MemoryPackFormatterProvider.IsRegistered<EImageSource>())
				{
					goto __obf_state_977_11;
				}
				goto IL_00a2;
			__obf_state_977_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SendImageNode>())
				{
					goto __obf_state_977_5;
				}
				goto IL_01b3;
			__obf_state_977_6:
				if (!MemoryPackFormatterProvider.IsRegistered<List<int>>())
				{
					goto __obf_state_977_1;
				}
				goto IL_012c;
			__obf_state_977_12:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_977_8;
				}
				goto IL_0081;
			__obf_state_977_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SendImageNode>)(new SendImageNodeFormatter()));
				goto IL_01b3;
			__obf_state_977_0:
				if (!MemoryPackFormatterProvider.IsRegistered<SendImageNode[]>())
				{
					goto __obf_state_977_7;
				}
				goto IL_00be;
			__obf_state_977_3:
				if (!MemoryPackFormatterProvider.IsRegistered<List<bool>>())
				{
					goto __obf_state_977_4;
				}
				return;
			__obf_state_977_2:
				if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
				{
					goto __obf_state_977_13;
				}
				goto IL_0121;
			__obf_state_977_11:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EImageSource>)(new UnmanagedFormatter<EImageSource>()));
				goto IL_00a2;
			__obf_state_977_13:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
				goto IL_0121;
			__obf_state_977_7:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SendImageNode[]>)(new ArrayFormatter<SendImageNode>()));
					goto IL_00be;
				}
			IL_012c:
				goto __obf_state_977_2;
			IL_0121:
				goto __obf_state_977_10;
			IL_00a2:
				goto __obf_state_977_3;
			IL_00be:
				goto __obf_state_977_12;
			IL_0081:
				goto __obf_state_977_6;
			IL_01b3:
				goto __obf_state_977_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SendImageNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (25) : ExprUtility.Xor((1470916642), (1470916667)));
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
			writer.WriteString(value.imagePath);
			writer.WriteUnmanaged(in value.canPreviewImg, in value.useMessageGroup, in value.imageSource, in value.nodeIndex, in value.noticeRejectDelay, in value.msgRead, in value.msgDelayMS, in value.friendID, in value.toID, in value.skipAsDefault, in value.msgOptionsDelayMS);
			writer.WriteValue(in value.sendChoices);
			writer.WriteUnmanaged(in value.isDynamicFriend, in value.msgInputDelayMS);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SendImageNode? value)
		{
			int num = 136;
			byte b = default;
			long num2 = default;
			int num8 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			List<int> list3 = default;
			List<string> list = default;
			int num4 = default;
			bool flag5 = default;
			bool flag6 = default;
			bool flag4 = default;
			EImageSource eImageSource = default;
			int num3 = default;
			int num6 = default;
			bool flag3 = default;
			long num7 = default;
			int num5 = default;
			bool flag = default;
			long num9 = default;
			List<bool> list2 = default;
			bool flag2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text3 = default;
			string text = default;
			byte b2 = default;
			int num11 = default;
			while (true)
			{
				int num10;
				switch (num)
				{
				case 159:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 40;
						break;
					}
					goto IL_035c;
				case 108:
					if ((12) <= b)
					{
						num = 3;
						break;
					}
					goto IL_1781;
				case 93:
					value._UID = uID;
					goto IL_17cb;
				case 158:
					value.msgInputDelayMS = num2;
					return;
				case 39:
					value._grouptag = grouptag;
					goto IL_0976;
				case 131:
					value.friendID = num8;
					goto IL_0a80;
				case 165:
					if (19 <= b)
					{
						num = 111;
						break;
					}
					goto IL_114a;
				case 33:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					list3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<int>>();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool>(out *(int*)((UIntPtr)(&num4)), out *(bool*)((UIntPtr)(&flag5)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, EImageSource, int, int, bool, long, int, int, bool, long>(out *(bool*)((UIntPtr)(&flag6)), out *(bool*)((UIntPtr)(&flag4)), out *(EImageSource*)((UIntPtr)(&eImageSource)), out *(int*)((UIntPtr)(&num3)), out *(int*)((UIntPtr)(&num6)), out *(bool*)((UIntPtr)(&flag3)), out *(long*)((UIntPtr)(&num7)), out *(int*)((UIntPtr)(&num8)), out *(int*)((UIntPtr)(&num5)), out *(bool*)((UIntPtr)(&flag)), out *(long*)((UIntPtr)(&num9)));
					list2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<bool>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, long>(out *(bool*)((UIntPtr)(&flag2)), out *(long*)((UIntPtr)(&num2)));
					goto IL_085d;
				case 28:
					if (18 <= b)
					{
						num = 4;
						break;
					}
					goto IL_14fc;
				case 160:
					if (9 <= b)
					{
						num = 10;
						break;
					}
					goto IL_1cea;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EImageSource>(out *(EImageSource*)((UIntPtr)(&eImageSource)));
					if (b != 14)
					{
						num = 80;
						break;
					}
					goto IL_035c;
				case 85:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 106;
						break;
					}
					goto IL_035c;
				case 161:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text3 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list3 = value.choiceIds;
					list = value.choiceNames;
					num4 = value.senderID;
					flag5 = value.reject;
					text = value.imagePath;
					flag6 = value.canPreviewImg;
					flag4 = value.useMessageGroup;
					eImageSource = value.imageSource;
					num3 = value.nodeIndex;
					num6 = value.noticeRejectDelay;
					flag3 = value.msgRead;
					num7 = value.msgDelayMS;
					num8 = value.friendID;
					num5 = value.toID;
					flag = value.skipAsDefault;
					num9 = value.msgOptionsDelayMS;
					list2 = value.sendChoices;
					flag2 = value.isDynamicFriend;
					num2 = value.msgInputDelayMS;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EImageSource>(out *(EImageSource*)((UIntPtr)(&eImageSource)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num7)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num8)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num9)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<bool>?*)((UIntPtr)(&list2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num2)));
					goto IL_12cf;
				case 75:
					value._ID = iD;
					goto IL_12b3;
				case 42:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 37;
						break;
					}
					goto IL_02b7;
				case 125:
					if (9 <= b)
					{
						num = 99;
						break;
					}
					goto IL_0845;
				case 57:
					value.reject = flag5;
					goto IL_1734;
				case 151:
					uID = null;
					text2 = null;
					grouptag = null;
					text3 = null;
					iD = 0;
					inputPortValues = null;
					list3 = null;
					list = null;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					flag5 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					text = null;
					flag6 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag4 = (byte)(0) != 0;
					eImageSource = (EImageSource)(0);
					num3 = 0;
					num6 = ExprUtility.Multiply((-1691519837), (0));
					flag3 = (byte)(0) != 0;
					num7 = 0;
					num8 = 0;
					num5 = 0;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num9 = 0;
					list2 = null;
					flag2 = (byte)(0) != 0;
					num2 = 0;
					goto IL_1da6;
				case 135:
					value._tag = text3;
					goto IL_031b;
				case 141:
					if ((25) <= b)
					{
						num = 158;
						break;
					}
					return;
				case 22:
					if (7 <= b)
					{
						num = 144;
						break;
					}
					goto IL_179b;
				case 13:
					if (20 <= b)
					{
						num = 82;
						break;
					}
					goto IL_17e5;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 9)
					{
						num = 120;
						break;
					}
					goto IL_035c;
				case 34:
					if (13 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0fdd;
				case 58:
					num = ((value != null) ? 72 : 151);
					break;
				case 106:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 139;
						break;
					}
					goto IL_035c;
				case 87:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num7)));
					if (b != 18)
					{
						num = 126;
						break;
					}
					goto IL_035c;
				case 126:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num8)));
					if (b != 19)
					{
						num = 110;
						break;
					}
					goto IL_035c;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num9)));
					if (b != 22)
					{
						num = 56;
						break;
					}
					goto IL_035c;
				case 74:
					value.choiceNames = list;
					goto IL_1af8;
				case 2:
					value.isDynamicFriend = flag2;
					goto IL_138a;
				case 112:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 89;
						break;
					}
					goto IL_035c;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list3)));
					if (b != 7)
					{
						num = 115;
						break;
					}
					goto IL_035c;
				case 124:
					value.sendChoices = list2;
					goto IL_1db1;
				case 55:
					value.msgOptionsDelayMS = num9;
					goto IL_0daa;
				case 109:
					value.imagePath = text;
					goto IL_1d58;
				case 0:
					if ((25) <= b)
					{
						num = 38;
						break;
					}
					return;
				case 50:
					if (19 <= b)
					{
						num = 131;
						break;
					}
					goto IL_0a80;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<int>?*)((UIntPtr)(&list3)));
					if (b != 7)
					{
						num = 54;
						break;
					}
					goto IL_035c;
				case 68:
					if (4 <= b)
					{
						num = 73;
						break;
					}
					goto IL_0e71;
				case 114:
					if (23 <= b)
					{
						num = 124;
						break;
					}
					goto IL_1db1;
				case 142:
					value.nodeIndex = num3;
					goto IL_0e0d;
				case 91:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text3;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.choiceIds = list3;
					value.choiceNames = list;
					value.senderID = num4;
					value.reject = flag5;
					value.imagePath = text;
					value.canPreviewImg = flag6;
					value.useMessageGroup = flag4;
					value.imageSource = eImageSource;
					value.nodeIndex = num3;
					value.noticeRejectDelay = num6;
					value.msgRead = flag3;
					value.msgDelayMS = num7;
					value.friendID = num8;
					value.toID = num5;
					value.skipAsDefault = flag;
					value.msgOptionsDelayMS = num9;
					value.sendChoices = list2;
					value.isDynamicFriend = flag2;
					value.msgInputDelayMS = num2;
					return;
				case 145:
					value.reject = flag5;
					goto IL_14e4;
				case 24:
					if (8 <= b)
					{
						num = 128;
						break;
					}
					goto IL_0cac;
				case 84:
					value.imageSource = eImageSource;
					goto IL_0a8c;
				case 73:
					value._tag = text3;
					goto IL_0e71;
				case 89:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 13)
					{
						num = 44;
						break;
					}
					goto IL_035c;
				case 117:
					if (7 <= b)
					{
						num = 51;
						break;
					}
					goto IL_18d7;
				case 105:
					value.skipAsDefault = flag;
					goto IL_1aec;
				case 127:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num2)));
					_ = 25;
					goto IL_035c;
				case 95:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num7)));
					if (b != 18)
					{
						num = 30;
						break;
					}
					goto IL_035c;
				case 102:
					value._name = text2;
					goto IL_199a;
				case 146:
					if ((1) <= b)
					{
						num = 123;
						break;
					}
					goto IL_0dc2;
				case 52:
					value.msgOptionsDelayMS = num9;
					goto IL_1bf2;
				case 49:
					value.msgRead = flag3;
					goto IL_12f3;
				case 121:
					value.sendChoices = list2;
					goto IL_0e65;
				case 10:
					value.senderID = num4;
					goto IL_1cea;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num2)));
					if (b != (25))
					{
					}
					goto IL_035c;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					if (b != 16)
					{
						num = 129;
						break;
					}
					goto IL_035c;
				case 78:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 93;
						break;
					}
					goto IL_17cb;
				case 104:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 69;
						break;
					}
					goto IL_035c;
				case 29:
					num10 = 25;
					goto IL_1df2;
				case 17:
					value.toID = num5;
					goto IL_1740;
				case 137:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EImageSource>(out *(EImageSource*)((UIntPtr)(&eImageSource)));
					if (b != ExprUtility.Add((1343776737), (-1343776723)))
					{
						num = 81;
						break;
					}
					goto IL_035c;
				case 153:
					value.skipAsDefault = flag;
					goto IL_17a7;
				case 60:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 67;
						break;
					}
					goto IL_035c;
				case 96:
					num = ((b <= b2) ? 58 : 59);
					break;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 60;
						break;
					}
					goto IL_035c;
				case 154:
					if (22 <= b)
					{
						num = 52;
						break;
					}
					goto IL_1bf2;
				case 65:
					if (21 <= b)
					{
						num = 153;
						break;
					}
					goto IL_17a7;
				case 81:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 66;
						break;
					}
					goto IL_035c;
				case 90:
					if (3 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0976;
				case 98:
					value.imageSource = eImageSource;
					goto IL_1728;
				case 3:
					value.canPreviewImg = flag6;
					goto IL_1781;
				case 111:
					value.friendID = num8;
					goto IL_114a;
				case 97:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					if (b != 16)
					{
						num = 164;
						break;
					}
					goto IL_035c;
				case 149:
					value.noticeRejectDelay = num6;
					goto IL_0f0d;
				case 86:
					if (13 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0982;
				case 8:
					if (22 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0daa;
				case 118:
					if (ExprUtility.Xor((2145438344), (2145438343)) <= b)
					{
						num = 142;
						break;
					}
					goto IL_0e0d;
				case 32:
					if (2 <= b)
					{
						num = 102;
						break;
					}
					goto IL_199a;
				case 152:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != 10)
					{
						num = 159;
						break;
					}
					goto IL_035c;
				case 59:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SendImageNode)), ((b2)), ((b)));
					return;
				case 67:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 94;
						break;
					}
					goto IL_035c;
				case 134:
					if (3 <= b)
					{
						num = 119;
						break;
					}
					goto IL_08b0;
				case 4:
					value.msgDelayMS = num7;
					goto IL_14fc;
				case 143:
					if (ExprUtility.Multiply((-875938825), (1760768908)) <= b)
					{
						num = 17;
						break;
					}
					goto IL_1740;
				case 45:
					if (16 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0cd4;
				case 26:
					if ((24) <= b)
					{
						num = 113;
						break;
					}
					goto IL_1c8c;
				case 163:
					if (10 <= b)
					{
						num = 145;
						break;
					}
					goto IL_14e4;
				case 156:
					if (14 <= b)
					{
						num = 98;
						break;
					}
					goto IL_1728;
				case 6:
					if (17 <= b)
					{
						num = 107;
						break;
					}
					goto IL_1638;
				case 144:
					value.choiceIds = list3;
					goto IL_179b;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 21)
					{
						num = 18;
						break;
					}
					goto IL_035c;
				case 64:
					if (14 <= b)
					{
						num = 84;
						break;
					}
					goto IL_0a8c;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					if (b != (12))
					{
						num = 76;
						break;
					}
					goto IL_035c;
				case 164:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 17)
					{
						num = 87;
						break;
					}
					goto IL_035c;
				case 79:
					if (6 <= b)
					{
						num = 21;
						break;
					}
					goto IL_162c;
				case 155:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 21)
					{
						num = 62;
						break;
					}
					goto IL_035c;
				case 25:
					b2 = (byte)num11;
					num = ((b == b2) ? 88 : 96);
					break;
				case 21:
					value._inputPortValues = inputPortValues;
					goto IL_162c;
				case 133:
					value.msgDelayMS = num7;
					goto IL_0851;
				case 46:
					if (4 <= b)
					{
						num = 135;
						break;
					}
					goto IL_031b;
				case 51:
					value.choiceIds = list3;
					goto IL_18d7;
				case 100:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 112;
						break;
					}
					goto IL_035c;
				case 122:
					if (value == null)
					{
						goto IL_085d;
					}
					goto IL_12cf;
				case 120:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 100;
						break;
					}
					goto IL_035c;
				case 83:
					if (11 <= b)
					{
						num = 109;
						break;
					}
					goto IL_1d58;
				case 37:
					value.nodeIndex = num3;
					goto IL_02b7;
				case 72:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text3 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					list3 = value.choiceIds;
					list = value.choiceNames;
					num4 = value.senderID;
					flag5 = value.reject;
					text = value.imagePath;
					flag6 = value.canPreviewImg;
					flag4 = value.useMessageGroup;
					eImageSource = value.imageSource;
					num3 = value.nodeIndex;
					num6 = value.noticeRejectDelay;
					flag3 = value.msgRead;
					num7 = value.msgDelayMS;
					num8 = value.friendID;
					num5 = value.toID;
					flag = value.skipAsDefault;
					num9 = value.msgOptionsDelayMS;
					list2 = value.sendChoices;
					flag2 = value.isDynamicFriend;
					num2 = value.msgInputDelayMS;
					goto IL_1da6;
				case 76:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 13)
					{
						num = 137;
						break;
					}
					goto IL_035c;
				case 7:
					if (16 <= b)
					{
						num = 149;
						break;
					}
					goto IL_0f0d;
				case 43:
					if (17 <= b)
					{
						num = 49;
						break;
					}
					goto IL_12f3;
				case 140:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 9)
					{
						num = 152;
						break;
					}
					goto IL_035c;
				case 101:
					value = new SendImageNode();
					num = (MemoryPackSerializer.release ? 78 : 146);
					break;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != (24))
					{
						num = 127;
						break;
					}
					goto IL_035c;
				case 14:
					value.useMessageGroup = flag4;
					goto IL_0fdd;
				case 20:
					value = null;
					return;
				case 150:
					if (10 <= b)
					{
						num = 57;
						break;
					}
					goto IL_1734;
				case 36:
					if (2 <= b)
					{
						num = 77;
						break;
					}
					goto IL_1b9e;
				case 157:
					value.canPreviewImg = flag6;
					goto IL_1c80;
				case 31:
					value.useMessageGroup = flag4;
					goto IL_0982;
				case 5:
					value.noticeRejectDelay = num6;
					goto IL_0cd4;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num9)));
					if (b != ExprUtility.Multiply((-1705688535), (-2088206810)))
					{
						num = 92;
						break;
					}
					goto IL_035c;
				case 139:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 104;
						break;
					}
					goto IL_035c;
				case 162:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 11;
						break;
					}
					goto IL_035c;
				case 148:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != ExprUtility.Xor((-1461353317), (-1461353341)))
					{
						num = 27;
						break;
					}
					goto IL_035c;
				case 70:
					num10 = 25;
					goto IL_1df2;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 53;
						break;
					}
					goto IL_035c;
				case 110:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					if (b != ExprUtility.Multiply((-875938825), (1760768908)))
					{
						num = 155;
						break;
					}
					goto IL_035c;
				case 88:
					num = ((value != null) ? 161 : 33);
					break;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					if (b != 20)
					{
						num = 1;
						break;
					}
					goto IL_035c;
				case 35:
					value._inputPortValues = inputPortValues;
					goto IL_1b15;
				case 123:
					value._UID = uID;
					goto IL_0dc2;
				case 116:
					if (23 <= b)
					{
						num = 121;
						break;
					}
					goto IL_0e65;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != 8)
					{
						num = 48;
						break;
					}
					goto IL_035c;
				case 92:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<bool>?*)((UIntPtr)(&list2)));
					if (b != 23)
					{
						num = 148;
						break;
					}
					goto IL_035c;
				case 19:
					if (6 <= b)
					{
						num = 35;
						break;
					}
					goto IL_1b15;
				case 16:
					if (21 <= b)
					{
						num = 105;
						break;
					}
					goto IL_1aec;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num8)));
					if (b != 19)
					{
						num = 61;
						break;
					}
					goto IL_035c;
				case 107:
					value.msgRead = flag3;
					goto IL_1638;
				case 138:
					if (8 <= b)
					{
						num = 74;
						break;
					}
					goto IL_1af8;
				case 130:
					if (11 <= b)
					{
						num = 71;
						break;
					}
					goto IL_170e;
				case 147:
					if ((24) <= b)
					{
						num = 2;
						break;
					}
					goto IL_138a;
				case 115:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != 8)
					{
						num = 140;
						break;
					}
					goto IL_035c;
				case 132:
					value._ID = iD;
					goto IL_0d7d;
				case 82:
					value.toID = num5;
					goto IL_17e5;
				case 94:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 41;
						break;
					}
					goto IL_035c;
				case 38:
					value.msgInputDelayMS = num2;
					return;
				case 103:
					if (18 <= b)
					{
						num = 133;
						break;
					}
					goto IL_0851;
				case 63:
					if ((12) <= b)
					{
						num = 157;
						break;
					}
					goto IL_1c80;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 70 : 29);
					}
					else
					{
						num = 20;
					}
					break;
				case 23:
					if (5 <= b)
					{
						num = 75;
						break;
					}
					goto IL_12b3;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 162;
						break;
					}
					goto IL_035c;
				case 119:
					value._grouptag = grouptag;
					goto IL_08b0;
				case 77:
					value._name = text2;
					goto IL_1b9e;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<bool>?*)((UIntPtr)(&list2)));
					if (b != 23)
					{
						num = 15;
						break;
					}
					goto IL_035c;
				case 129:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 17)
					{
						num = 95;
						break;
					}
					goto IL_035c;
				case 113:
					value.isDynamicFriend = flag2;
					goto IL_1c8c;
				case 99:
					value.senderID = num4;
					goto IL_0845;
				case 71:
					value.imagePath = text;
					goto IL_170e;
				case 80:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 97;
						break;
					}
					goto IL_035c;
				case 128:
					value.choiceNames = list;
					goto IL_0cac;
				case 47:
					if (5 <= b)
					{
						num = 132;
						break;
					}
					goto IL_0d7d;
				case 53:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
						if (b != 6)
						{
							num = 12;
							break;
						}
						goto IL_035c;
					}
					IL_1aec:
					num = 8;
					break;
					IL_02b7:
					num = 45;
					break;
					IL_18d7:
					num = 24;
					break;
					IL_0a8c:
					num = 118;
					break;
					IL_12b3:
					num = 19;
					break;
					IL_0cac:
					num = 160;
					break;
					IL_0d7d:
					num = 79;
					break;
					IL_14e4:
					num = 130;
					break;
					IL_170e:
					num = 63;
					break;
					IL_0e0d:
					num = 7;
					break;
					IL_12cf:
					num = 91;
					break;
					IL_0e71:
					num = 47;
					break;
					IL_1b15:
					num = 117;
					break;
					IL_17cb:
					num = 36;
					break;
					IL_1d58:
					num = 108;
					break;
					IL_1c80:
					num = 34;
					break;
					IL_0daa:
					num = 116;
					break;
					IL_1b9e:
					num = 134;
					break;
					IL_1db1:
					num = 26;
					break;
					IL_138a:
					num = 0;
					break;
					IL_1af8:
					num = 125;
					break;
					IL_035c:
					num = 122;
					break;
					IL_0851:
					num = 50;
					break;
					IL_1cea:
					num = 150;
					break;
					IL_162c:
					num = 22;
					break;
					IL_1781:
					num = 86;
					break;
					IL_14fc:
					num = 165;
					break;
					IL_1638:
					num = 103;
					break;
					IL_085d:
					num = 101;
					break;
					IL_0fdd:
					num = 156;
					break;
					IL_1c8c:
					num = 141;
					break;
					IL_0cd4:
					num = 6;
					break;
					IL_08b0:
					num = 46;
					break;
					IL_17e5:
					num = 65;
					break;
					IL_114a:
					num = 13;
					break;
					IL_179b:
					num = 138;
					break;
					IL_0982:
					num = 64;
					break;
					IL_0f0d:
					num = 43;
					break;
					IL_1728:
					num = 42;
					break;
					IL_031b:
					num = 23;
					break;
					IL_1da6:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 9 : 85);
						break;
					}
					goto IL_035c;
					IL_0a80:
					num = 143;
					break;
					IL_0976:
					num = 68;
					break;
					IL_17a7:
					num = 154;
					break;
					IL_1734:
					num = 83;
					break;
					IL_1740:
					num = 16;
					break;
					IL_1df2:
					num11 = num10;
					num = 25;
					break;
					IL_0845:
					num = 163;
					break;
					IL_0e65:
					num = 147;
					break;
					IL_12f3:
					num = 28;
					break;
					IL_1bf2:
					num = 114;
					break;
					IL_0dc2:
					num = 32;
					break;
					IL_199a:
					num = 90;
					break;
				}
			}
		}
	}
}
