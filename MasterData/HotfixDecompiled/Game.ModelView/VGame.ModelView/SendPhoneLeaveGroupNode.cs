namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("手机/退出群聊", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[StoryType(1)]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class SendPhoneLeaveGroupNode : TriggerNode, IMemoryPackable<SendPhoneLeaveGroupNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class SendPhoneLeaveGroupNodeFormatter : MemoryPackFormatter<SendPhoneLeaveGroupNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SendPhoneLeaveGroupNode value)
			{
				SendPhoneLeaveGroupNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SendPhoneLeaveGroupNode value)
			{
				SendPhoneLeaveGroupNode.Deserialize(ref reader, ref value);
			}
		}

		[HideInInspector]
		[BlackboardOnly]
		[fsSerializeAs("MemberId")]
		[MemoryPackOrder(0)]
		public int MemberId;

		[HideInInspector]
		[BlackboardOnly]
		[fsSerializeAs("GroupId")]
		[MemoryPackOrder(1)]
		public int GroupId;

		[fsSerializeAs("delaySeconds")]
		[Game.Base.UniScript.CanvasCore.Design.Name("时间（秒）", 0)]
		[MemoryPackOrder(2)]
		public float delaySeconds;

		[fsSerializeAs("showUITip")]
		[Game.Base.UniScript.CanvasCore.Design.Name("系统消息提示", 0)]
		[MemoryPackOrder(3)]
		public bool showUITip = (byte)(1) != 0;

		[fsSerializeAs("tipTextId")]
		[Game.Base.UniScript.CanvasCore.Design.Name("系统消息ID", 0)]
		[MemoryPackOrder(4)]
		public int tipTextId = 10003;

		[HideInInspector]
		[BlackboardOnly]
		[fsSerializeAs("IsDynamicMember")]
		[MemoryPackOrder(5)]
		public bool IsDynamicMember;

		[fsSerializeAs("useMessageGroup")]
		[Game.Base.UniScript.CanvasCore.Design.Name("读取信息组", 0)]
		[Tooltip("勾选后，将使用信息组填充配置信息")]
		[MemoryPackOrder(6)]
		public bool useMessageGroup;

		[fsSerializeAs("messageGroupID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("信息组ID", 0)]
		[MemoryPackOrder(7)]
		public int messageGroupID;

		static SendPhoneLeaveGroupNode()
		{
			SendPhoneLeaveGroupNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_981_default;
			__obf_state_981_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SendPhoneLeaveGroupNode>)(new SendPhoneLeaveGroupNodeFormatter()));
				goto IL_0079;
			__obf_state_981_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SendPhoneLeaveGroupNode[]>)(new ArrayFormatter<SendPhoneLeaveGroupNode>()));
				goto IL_004f;
			__obf_state_981_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_981_2:
				if (!MemoryPackFormatterProvider.IsRegistered<SendPhoneLeaveGroupNode[]>())
				{
					goto __obf_state_981_5;
				}
				goto IL_004f;
			__obf_state_981_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SendPhoneLeaveGroupNode>())
				{
					goto __obf_state_981_0;
				}
				goto IL_0079;
			__obf_state_981_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_981_1;
					}
					return;
				}
			IL_004f:
				goto __obf_state_981_4;
			IL_0079:
				goto __obf_state_981_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SendPhoneLeaveGroupNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Xor((2145438344), (2145438343)) : (0x7FE0CA88 ^ 2145438343));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.MemberId, in value.GroupId, in value.delaySeconds, in value.showUITip, in value.tipTextId, in value.IsDynamicMember, in value.useMessageGroup, in value.messageGroupID, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SendPhoneLeaveGroupNode? value)
		{
			int num = 28;
			byte b = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int memberId = default;
			int groupId = default;
			float num2 = default;
			bool flag = default;
			int num4 = default;
			bool isDynamicMember = default;
			bool flag2 = default;
			int num3 = default;
			int num5 = default;
			byte b2 = default;
			int num7 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				int num6;
				switch (num)
				{
				case 81:
					if (2 <= b)
					{
						num = 67;
						break;
					}
					goto IL_06ac;
				case 105:
					if (3 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0688;
				case 85:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 4;
						break;
					}
					goto IL_06e0;
				case 49:
					if (8 <= b)
					{
						num = 100;
						break;
					}
					goto IL_0993;
				case 55:
					value._grouptag = grouptag;
					goto IL_0688;
				case 45:
					if (4 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0628;
				case 7:
					if (10 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0278;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 103 : 66);
					}
					else
					{
						num = 18;
					}
					break;
				case 10:
					if ((1) <= b)
					{
						num = 8;
						break;
					}
					goto IL_089d;
				case 11:
					if (7 <= b)
					{
						num = 90;
						break;
					}
					goto IL_1278;
				case 9:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					memberId = value.MemberId;
					groupId = value.GroupId;
					num2 = value.delaySeconds;
					flag = value.showUITip;
					num4 = value.tipTextId;
					isDynamicMember = value.IsDynamicMember;
					flag2 = value.useMessageGroup;
					num3 = value.messageGroupID;
					num5 = value.nodeIndex;
					goto IL_08b5;
				case 22:
					if (2 <= b)
					{
						num = 102;
						break;
					}
					goto IL_0560;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&groupId)));
					if (b != 8)
					{
						num = 63;
						break;
					}
					goto IL_06e0;
				case 72:
					if (9 <= b)
					{
						num = 30;
						break;
					}
					goto IL_1237;
				case 13:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 41;
						break;
					}
					return;
				case 69:
					if (value != null)
					{
						goto IL_0eab;
					}
					goto IL_11a6;
				case 59:
					b2 = (byte)num7;
					num = ((b == b2) ? 52 : 89);
					break;
				case 94:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 13)
					{
						num = 40;
						break;
					}
					goto IL_06e0;
				case 104:
					value.IsDynamicMember = isDynamicMember;
					goto IL_0548;
				case 25:
					value.nodeIndex = num5;
					return;
				case 91:
					value.useMessageGroup = flag2;
					goto IL_0b70;
				case 100:
					value.GroupId = groupId;
					goto IL_0993;
				case 52:
					num = ((value != null) ? 61 : 86);
					break;
				case 66:
					num6 = 0x7FE0CA88 ^ 2145438343;
					goto IL_1284;
				case 67:
					value._name = text2;
					goto IL_06ac;
				case 54:
					if (5 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0979;
				case 80:
					value.MemberId = memberId;
					goto IL_08df;
				case 19:
					value._tag = text;
					goto IL_0628;
				case 97:
					value.messageGroupID = num3;
					goto IL_045f;
				case 1:
					value._ID = iD;
					goto IL_0b28;
				case 71:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_06e0;
				case 95:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					if (b != 9)
					{
						num = 46;
						break;
					}
					goto IL_06e0;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&memberId)));
					if (b != 7)
					{
						num = 60;
						break;
					}
					goto IL_06e0;
				case 56:
					if (13 <= b)
					{
						num = 84;
						break;
					}
					goto IL_108d;
				case 4:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 58;
						break;
					}
					goto IL_06e0;
				case 57:
					if (7 <= b)
					{
						num = 80;
						break;
					}
					goto IL_08df;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 14)
					{
						num = 34;
						break;
					}
					goto IL_06e0;
				case 41:
					value.nodeIndex = num5;
					return;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 10)
					{
						num = 83;
						break;
					}
					goto IL_06e0;
				case 38:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SendPhoneLeaveGroupNode)), ((b2)), ((b)));
					return;
				case 44:
					value._grouptag = grouptag;
					goto IL_0802;
				case 39:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 32;
						break;
					}
					goto IL_06e0;
				case 84:
					value.useMessageGroup = flag2;
					goto IL_108d;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
					}
					goto IL_06e0;
				case 75:
					if (11 <= b)
					{
						num = 43;
						break;
					}
					goto IL_07ad;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 47;
						break;
					}
					goto IL_06e0;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&groupId)));
					if (b != 8)
					{
						num = 95;
						break;
					}
					goto IL_06e0;
				case 23:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 64;
						break;
					}
					goto IL_06e0;
				case 65:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 25;
						break;
					}
					return;
				case 14:
					value._inputPortValues = inputPortValues;
					goto IL_0c56;
				case 30:
					value.delaySeconds = num2;
					goto IL_1237;
				case 18:
					value = null;
					return;
				case 103:
					num6 = 0x7FE0CA88 ^ 2145438343;
					goto IL_1284;
				case 21:
					if (13 <= b)
					{
						num = 91;
						break;
					}
					goto IL_0b70;
				case 48:
					value._tag = text;
					goto IL_03d4;
				case 17:
					if (9 <= b)
					{
						num = 62;
						break;
					}
					goto IL_094d;
				case 0:
					value.GroupId = groupId;
					goto IL_06a0;
				case 35:
					if (3 <= b)
					{
						num = 44;
						break;
					}
					goto IL_0802;
				case 86:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, float, bool, int, bool, bool, int, int>(out *(int*)((UIntPtr)(&memberId)), out *(int*)((UIntPtr)(&groupId)), out *(float*)((UIntPtr)(&num2)), out *(bool*)((UIntPtr)(&flag)), out *(int*)((UIntPtr)(&num4)), out *(bool*)((UIntPtr)(&isDynamicMember)), out *(bool*)((UIntPtr)(&flag2)), out *(int*)((UIntPtr)(&num3)), out *(int*)((UIntPtr)(&num5)));
					goto IL_11a6;
				case 62:
					value.delaySeconds = num2;
					goto IL_094d;
				case 90:
					value.MemberId = memberId;
					goto IL_1278;
				case 51:
					num = ((value != null) ? 9 : 50);
					break;
				case 36:
					value._UID = uID;
					goto IL_1168;
				case 102:
					value._name = text2;
					goto IL_0560;
				case 32:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 73;
						break;
					}
					goto IL_06e0;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isDynamicMember)));
					if (b != (12))
					{
						num = 26;
						break;
					}
					goto IL_06e0;
				case 3:
					value.showUITip = flag;
					goto IL_0278;
				case 77:
					if (14 <= b)
					{
						num = 97;
						break;
					}
					goto IL_045f;
				case 76:
					if ((1) <= b)
					{
						num = 36;
						break;
					}
					goto IL_1168;
				case 33:
					value.showUITip = flag;
					goto IL_126c;
				case 50:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					memberId = ExprUtility.Multiply((-1691519837), (0));
					groupId = ExprUtility.Multiply((-1691519837), (0));
					num2 = 1913848805;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num4 = 0;
					isDynamicMember = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag2 = (byte)(0) != 0;
					num3 = 0;
					num5 = 0;
					goto IL_08b5;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 98;
						break;
					}
					goto IL_06e0;
				case 53:
					if (14 <= b)
					{
						num = 74;
						break;
					}
					goto IL_080e;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 13)
					{
						num = 27;
						break;
					}
					goto IL_06e0;
				case 2:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 48;
						break;
					}
					goto IL_03d4;
				case 98:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 96;
						break;
					}
					goto IL_06e0;
				case 43:
					value.tipTextId = num4;
					goto IL_07ad;
				case 64:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 85;
						break;
					}
					goto IL_06e0;
				case 93:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isDynamicMember)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 94;
						break;
					}
					goto IL_06e0;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					ExprUtility.Xor((2145438344), (2145438343));
					goto IL_06e0;
				case 87:
					value.IsDynamicMember = isDynamicMember;
					goto IL_111e;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 31;
						break;
					}
					goto IL_06e0;
				case 24:
					if (6 <= b)
					{
						num = 70;
						break;
					}
					goto IL_07b9;
				case 89:
					num = ((b <= b2) ? 51 : 38);
					break;
				case 88:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.MemberId = memberId;
					value.GroupId = groupId;
					value.delaySeconds = num2;
					value.showUITip = flag;
					value.tipTextId = num4;
					value.IsDynamicMember = isDynamicMember;
					value.useMessageGroup = flag2;
					value.messageGroupID = num3;
					value.nodeIndex = num5;
					return;
				case 68:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 71;
						break;
					}
					goto IL_06e0;
				case 101:
					if ((12) <= b)
					{
						num = 87;
						break;
					}
					goto IL_111e;
				case 74:
					value.messageGroupID = num3;
					goto IL_080e;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 11)
					{
						num = 20;
						break;
					}
					goto IL_06e0;
				case 8:
					value._UID = uID;
					goto IL_089d;
				case 78:
					if (5 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0b28;
				case 73:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 15;
						break;
					}
					goto IL_06e0;
				case 61:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					memberId = value.MemberId;
					groupId = value.GroupId;
					num2 = value.delaySeconds;
					flag = value.showUITip;
					num4 = value.tipTextId;
					isDynamicMember = value.IsDynamicMember;
					flag2 = value.useMessageGroup;
					num3 = value.messageGroupID;
					num5 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&memberId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&groupId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isDynamicMember)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					goto IL_0eab;
				case 96:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&memberId)));
					if (b != 7)
					{
						num = 42;
						break;
					}
					goto IL_06e0;
				case 82:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 33;
						break;
					}
					goto IL_126c;
				case 99:
					value.tipTextId = num4;
					goto IL_03e0;
				case 83:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 11)
					{
						num = 93;
						break;
					}
					goto IL_06e0;
				case 79:
					if (8 <= b)
					{
						num = 0;
						break;
					}
					goto IL_06a0;
				case 6:
					if ((12) <= b)
					{
						num = 104;
						break;
					}
					goto IL_0548;
				case 16:
					value._ID = iD;
					goto IL_0979;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 14)
					{
						num = 12;
						break;
					}
					goto IL_06e0;
				case 37:
					value = new SendPhoneLeaveGroupNode();
					num = (MemoryPackSerializer.release ? 10 : 76);
					break;
				case 70:
					value._inputPortValues = inputPortValues;
					goto IL_07b9;
				case 29:
					if (6 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0c56;
				case 92:
					if (11 <= b)
					{
						num = 99;
						break;
					}
					goto IL_03e0;
				case 63:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num2)));
						if (b != 9)
						{
							num = 5;
							break;
						}
						goto IL_06e0;
					}
					IL_0b28:
					num = 29;
					break;
					IL_045f:
					num = 65;
					break;
					IL_08df:
					num = 49;
					break;
					IL_089d:
					num = 22;
					break;
					IL_03e0:
					num = 101;
					break;
					IL_0979:
					num = 24;
					break;
					IL_1284:
					num7 = num6;
					num = 59;
					break;
					IL_0993:
					num = 17;
					break;
					IL_0b70:
					num = 53;
					break;
					IL_07b9:
					num = 11;
					break;
					IL_111e:
					num = 56;
					break;
					IL_0548:
					num = 21;
					break;
					IL_080e:
					num = 13;
					break;
					IL_06e0:
					num = 69;
					break;
					IL_126c:
					num = 75;
					break;
					IL_0eab:
					num = 88;
					break;
					IL_11a6:
					num = 37;
					break;
					IL_1168:
					num = 81;
					break;
					IL_06a0:
					num = 72;
					break;
					IL_1237:
					num = 7;
					break;
					IL_094d:
					num = 82;
					break;
					IL_03d4:
					num = 54;
					break;
					IL_0c56:
					num = 57;
					break;
					IL_0278:
					num = 92;
					break;
					IL_0560:
					num = 35;
					break;
					IL_07ad:
					num = 6;
					break;
					IL_08b5:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 23 : 68);
						break;
					}
					goto IL_06e0;
					IL_0802:
					num = 2;
					break;
					IL_06ac:
					num = 105;
					break;
					IL_0628:
					num = 78;
					break;
					IL_108d:
					num = 77;
					break;
					IL_1278:
					num = 79;
					break;
					IL_0688:
					num = 45;
					break;
				}
			}
		}
	}
}
