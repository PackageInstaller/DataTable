namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("手机/加入群聊", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[StoryType(1)]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class SendPhoneJoinGroupNode : TriggerNode, IMemoryPackable<SendPhoneJoinGroupNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class SendPhoneJoinGroupNodeFormatter : MemoryPackFormatter<SendPhoneJoinGroupNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SendPhoneJoinGroupNode value)
			{
				SendPhoneJoinGroupNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SendPhoneJoinGroupNode value)
			{
				SendPhoneJoinGroupNode.Deserialize(ref reader, ref value);
			}
		}

		[HideInInspector]
		[BlackboardOnly]
		[fsSerializeAs("GroupMemberId")]
		[MemoryPackOrder(0)]
		public int GroupMemberId;

		[HideInInspector]
		[BlackboardOnly]
		[fsSerializeAs("JoinMemberId")]
		[MemoryPackOrder(1)]
		public int JoinMemberId;

		[HideInInspector]
		[BlackboardOnly]
		[fsSerializeAs("GroupId")]
		[MemoryPackOrder(2)]
		public int GroupId;

		[fsSerializeAs("delaySeconds")]
		[Game.Base.UniScript.CanvasCore.Design.Name("时间（秒）", 0)]
		[MemoryPackOrder(3)]
		public float delaySeconds;

		[fsSerializeAs("showUITip")]
		[Game.Base.UniScript.CanvasCore.Design.Name("系统消息提示", 0)]
		[MemoryPackOrder(4)]
		public bool showUITip = (byte)(1) != 0;

		[fsSerializeAs("tipTextId")]
		[Game.Base.UniScript.CanvasCore.Design.Name("系统消息ID", 0)]
		[MemoryPackOrder(5)]
		public int tipTextId = ExprUtility.Multiply((-1269738757), (781856867));

		[fsSerializeAs("joinMemberMsgId")]
		[Game.Base.UniScript.CanvasCore.Design.Name("加入消息ID", 0)]
		[MemoryPackOrder(6)]
		public int joinMemberMsgId;

		[HideInInspector]
		[BlackboardOnly]
		[fsSerializeAs("IsDynamicGroupMember")]
		[MemoryPackOrder(7)]
		public bool IsDynamicGroupMember;

		[HideInInspector]
		[BlackboardOnly]
		[fsSerializeAs("IsDynamicJoinMember")]
		[MemoryPackOrder(8)]
		public bool IsDynamicJoinMember;

		[fsSerializeAs("useMessageGroup")]
		[Game.Base.UniScript.CanvasCore.Design.Name("读取信息组", 0)]
		[Tooltip("勾选后，将使用信息组填充配置信息")]
		[MemoryPackOrder(9)]
		public bool useMessageGroup;

		[fsSerializeAs("messageGroupID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("信息组ID", 0)]
		[MemoryPackOrder(10)]
		public int messageGroupID;

		static SendPhoneJoinGroupNode()
		{
			SendPhoneJoinGroupNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_980_default;
			__obf_state_980_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SendPhoneJoinGroupNode[]>)(new ArrayFormatter<SendPhoneJoinGroupNode>()));
				goto IL_0095;
			__obf_state_980_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_980_1;
				}
				return;
			__obf_state_980_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SendPhoneJoinGroupNode>)(new SendPhoneJoinGroupNodeFormatter()));
				goto IL_008a;
			__obf_state_980_0:
				if (!MemoryPackFormatterProvider.IsRegistered<SendPhoneJoinGroupNode[]>())
				{
					goto __obf_state_980_3;
				}
				goto IL_0095;
			__obf_state_980_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SendPhoneJoinGroupNode>())
				{
					goto __obf_state_980_4;
				}
				goto IL_008a;
			__obf_state_980_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_0095:
				goto __obf_state_980_5;
			IL_008a:
				goto __obf_state_980_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SendPhoneJoinGroupNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 18 : 18);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.GroupMemberId, in value.JoinMemberId, in value.GroupId, in value.delaySeconds, in value.showUITip, in value.tipTextId, in value.joinMemberMsgId, in value.IsDynamicGroupMember, in value.IsDynamicJoinMember, in value.useMessageGroup, in value.messageGroupID, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SendPhoneJoinGroupNode? value)
		{
			int num = 16;
			int iD = default;
			byte b = default;
			bool flag2 = default;
			int num2 = default;
			int num3 = default;
			int num6 = default;
			Dictionary<string, object> inputPortValues = default;
			bool isDynamicJoinMember = default;
			int num4 = default;
			bool flag = default;
			string uID = default;
			string text2 = default;
			int groupMemberId = default;
			int joinMemberId = default;
			int groupId = default;
			float num5 = default;
			bool isDynamicGroupMember = default;
			string text = default;
			string grouptag = default;
			int num7 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 98;
						break;
					}
					goto IL_1094;
				case 102:
					value = new SendPhoneJoinGroupNode();
					num = (MemoryPackSerializer.release ? 26 : 61);
					break;
				case 28:
					value._tag = text2;
					goto IL_11b5;
				case 101:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 16)
					{
						num = 72;
						break;
					}
					goto IL_1094;
				case 62:
					if (5 <= b)
					{
						num = 64;
						break;
					}
					goto IL_103c;
				case 106:
					value.nodeIndex = num2;
					return;
				case 100:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 35;
						break;
					}
					goto IL_03d7;
				case 88:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 114;
						break;
					}
					goto IL_070a;
				case 26:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 31;
						break;
					}
					goto IL_156b;
				case 87:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 41;
						break;
					}
					goto IL_1094;
				case 76:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 17)
					{
						num = 107;
						break;
					}
					goto IL_1094;
				case 55:
					value.joinMemberMsgId = num6;
					goto IL_08d4;
				case 1:
					value._inputPortValues = inputPortValues;
					goto IL_0b49;
				case 21:
					value.IsDynamicJoinMember = isDynamicJoinMember;
					goto IL_093b;
				case 114:
					value.tipTextId = num4;
					goto IL_070a;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 11)
					{
						num = 110;
						break;
					}
					goto IL_1094;
				case 5:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					groupMemberId = value.GroupMemberId;
					joinMemberId = value.JoinMemberId;
					groupId = value.GroupId;
					num5 = value.delaySeconds;
					flag = value.showUITip;
					num4 = value.tipTextId;
					num6 = value.joinMemberMsgId;
					isDynamicGroupMember = value.IsDynamicGroupMember;
					isDynamicJoinMember = value.IsDynamicJoinMember;
					flag2 = value.useMessageGroup;
					num3 = value.messageGroupID;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&groupMemberId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&joinMemberId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&groupId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isDynamicGroupMember)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isDynamicJoinMember)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_1018;
				case 92:
					num = ((value != null) ? 12 : 4);
					break;
				case 89:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					if (b != 13)
					{
						num = 39;
						break;
					}
					goto IL_1094;
				case 110:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 52;
						break;
					}
					goto IL_1094;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 89;
						break;
					}
					goto IL_1094;
				case 7:
					if (2 <= b)
					{
						num = 119;
						break;
					}
					goto IL_0da0;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&joinMemberId)));
					if (b != 8)
					{
						num = 117;
						break;
					}
					goto IL_1094;
				case 64:
					value._ID = iD;
					goto IL_103c;
				case 84:
					value.joinMemberMsgId = num6;
					goto IL_1360;
				case 54:
					num = ((value == null) ? 73 : 5);
					break;
				case 9:
					if (4 <= b)
					{
						num = 6;
						break;
					}
					goto IL_1354;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&joinMemberId)));
					if (b != 8)
					{
						num = 66;
						break;
					}
					goto IL_1094;
				case 57:
					value._inputPortValues = inputPortValues;
					goto IL_088a;
				case 90:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 60;
						break;
					}
					goto IL_1094;
				case 37:
					if (10 <= b)
					{
						num = 115;
						break;
					}
					goto IL_0a4d;
				case 61:
					if ((1) <= b)
					{
						num = 38;
						break;
					}
					goto IL_1054;
				case 71:
					if (13 <= b)
					{
						num = 55;
						break;
					}
					goto IL_08d4;
				case 3:
					value.GroupId = groupId;
					goto IL_1583;
				case 121:
					if (6 <= b)
					{
						num = 57;
						break;
					}
					goto IL_088a;
				case 56:
					value._name = text;
					goto IL_0d7b;
				case 10:
					value.IsDynamicJoinMember = isDynamicJoinMember;
					goto IL_0a01;
				case 2:
					value.nodeIndex = num2;
					return;
				case 74:
					if (7 <= b)
					{
						num = 24;
						break;
					}
					goto IL_02a3;
				case 23:
					value = null;
					return;
				case 119:
					value._name = text;
					goto IL_0da0;
				case 11:
					value._grouptag = grouptag;
					goto IL_086e;
				case 22:
					value.messageGroupID = num3;
					goto IL_119e;
				case 29:
					if (4 <= b)
					{
						num = 28;
						break;
					}
					goto IL_11b5;
				case 25:
					if (7 <= b)
					{
						num = 75;
						break;
					}
					goto IL_0781;
				case 115:
					value.delaySeconds = num5;
					goto IL_0a4d;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 78;
						break;
					}
					goto IL_1094;
				case 19:
					value._ID = iD;
					goto IL_0b6f;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num6)));
					if (b != 13)
					{
						num = 47;
						break;
					}
					goto IL_1094;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isDynamicJoinMember)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 67;
						break;
					}
					goto IL_1094;
				case 97:
					if (16 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0e53;
				case 31:
					value._UID = uID;
					goto IL_156b;
				case 95:
					if (9 <= b)
					{
						num = 3;
						break;
					}
					goto IL_1583;
				case 69:
					if ((12) <= b)
					{
						num = 70;
						break;
					}
					goto IL_07cb;
				case 51:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 44;
						break;
					}
					goto IL_1094;
				case 78:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&groupMemberId)));
					if (b != 7)
					{
						num = 46;
						break;
					}
					goto IL_1094;
				case 33:
					if (14 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0f7f;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 23;
						break;
					}
					num7 = (MemoryPackSerializer.release ? 18 : 18);
					num = 34;
					break;
				case 108:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 51;
						break;
					}
					goto IL_1094;
				case 112:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&groupMemberId)));
					if (b != 7)
					{
						num = 59;
						break;
					}
					goto IL_1094;
				case 60:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 43;
						break;
					}
					goto IL_1094;
				case 79:
					value.JoinMemberId = joinMemberId;
					goto IL_0d63;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 18)
					{
					}
					goto IL_1094;
				case 63:
					value.delaySeconds = num5;
					goto IL_10c9;
				case 58:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SendPhoneJoinGroupNode)), ((b2)), ((b)));
					return;
				case 4:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					groupMemberId = 0;
					joinMemberId = 0;
					groupId = 0;
					num5 = 1913848805;
					flag = (byte)(0) != 0;
					num4 = 0;
					num6 = 0;
					isDynamicGroupMember = (byte)(0) != 0;
					isDynamicJoinMember = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_11aa;
				case 73:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int, float, bool, int, int, bool, bool, bool, int, int>(out *(int*)((UIntPtr)(&groupMemberId)), out *(int*)((UIntPtr)(&joinMemberId)), out *(int*)((UIntPtr)(&groupId)), out *(float*)((UIntPtr)(&num5)), out *(bool*)((UIntPtr)(&flag)), out *(int*)((UIntPtr)(&num4)), out *(int*)((UIntPtr)(&num6)), out *(bool*)((UIntPtr)(&isDynamicGroupMember)), out *(bool*)((UIntPtr)(&isDynamicJoinMember)), out *(bool*)((UIntPtr)(&flag2)), out *(int*)((UIntPtr)(&num3)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0218;
				case 24:
					value.GroupMemberId = groupMemberId;
					goto IL_02a3;
				case 6:
					value._tag = text2;
					goto IL_1354;
				case 107:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 18;
					goto IL_1094;
				case 80:
					num = ((b > b2) ? 58 : 92);
					break;
				case 17:
					if (5 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0b6f;
				case 120:
					value.useMessageGroup = flag2;
					goto IL_1500;
				case 91:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 108;
						break;
					}
					goto IL_1094;
				case 103:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 10;
						break;
					}
					goto IL_0a01;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 17)
					{
						num = 45;
						break;
					}
					goto IL_1094;
				case 41:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 90;
						break;
					}
					goto IL_1094;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isDynamicGroupMember)));
					if (b != 14)
					{
						num = 81;
						break;
					}
					goto IL_1094;
				case 12:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					groupMemberId = value.GroupMemberId;
					joinMemberId = value.JoinMemberId;
					groupId = value.GroupId;
					num5 = value.delaySeconds;
					flag = value.showUITip;
					num4 = value.tipTextId;
					num6 = value.joinMemberMsgId;
					isDynamicGroupMember = value.IsDynamicGroupMember;
					isDynamicJoinMember = value.IsDynamicJoinMember;
					flag2 = value.useMessageGroup;
					num3 = value.messageGroupID;
					num2 = value.nodeIndex;
					goto IL_11aa;
				case 81:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isDynamicJoinMember)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 101;
						break;
					}
					goto IL_1094;
				case 34:
					b2 = (byte)num7;
					num = ((b != b2) ? 80 : 54);
					break;
				case 8:
					if (value == null)
					{
						goto IL_0218;
					}
					goto IL_1018;
				case 18:
					value.useMessageGroup = flag2;
					goto IL_0e53;
				case 116:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num5)));
					if (b != 10)
					{
						num = 36;
						break;
					}
					goto IL_1094;
				case 15:
					if (18 <= b)
					{
						num = 106;
						break;
					}
					return;
				case 50:
					if (8 <= b)
					{
						num = 105;
						break;
					}
					goto IL_0348;
				case 117:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&groupId)));
					if (b != 9)
					{
						num = 116;
						break;
					}
					goto IL_1094;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 16)
					{
						num = 76;
						break;
					}
					goto IL_1094;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isDynamicGroupMember)));
					if (b != ExprUtility.Add((1343776737), (-1343776723)))
					{
						num = 20;
						break;
					}
					goto IL_1094;
				case 53:
					if (10 <= b)
					{
						num = 63;
						break;
					}
					goto IL_10c9;
				case 42:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.GroupMemberId = groupMemberId;
					value.JoinMemberId = joinMemberId;
					value.GroupId = groupId;
					value.delaySeconds = num5;
					value.showUITip = flag;
					value.tipTextId = num4;
					value.joinMemberMsgId = num6;
					value.IsDynamicGroupMember = isDynamicGroupMember;
					value.IsDynamicJoinMember = isDynamicJoinMember;
					value.useMessageGroup = flag2;
					value.messageGroupID = num3;
					value.nodeIndex = num2;
					return;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&groupId)));
					if (b != 9)
					{
						num = 86;
						break;
					}
					goto IL_1094;
				case 32:
					value.IsDynamicGroupMember = isDynamicGroupMember;
					goto IL_0f7f;
				case 0:
					if (14 <= b)
					{
						num = 94;
						break;
					}
					goto IL_097a;
				case 86:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&num5)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 111;
						break;
					}
					goto IL_1094;
				case 35:
					value.showUITip = flag;
					goto IL_03d7;
				case 82:
					if (3 <= b)
					{
						num = 11;
						break;
					}
					goto IL_086e;
				case 70:
					value.tipTextId = num4;
					goto IL_07cb;
				case 93:
					if (ExprUtility.Xor((2145438344), (2145438343)) <= b)
					{
						num = 21;
						break;
					}
					goto IL_093b;
				case 104:
					if (3 <= b)
					{
						num = 113;
						break;
					}
					goto IL_12c1;
				case 27:
					if (6 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0b49;
				case 44:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 77;
						break;
					}
					goto IL_1094;
				case 65:
					if (18 <= b)
					{
						num = 2;
						break;
					}
					return;
				case 96:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 40;
						break;
					}
					goto IL_0947;
				case 77:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 13;
						break;
					}
					goto IL_1094;
				case 98:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 112;
						break;
					}
					goto IL_1094;
				case 118:
					if (17 <= b)
					{
						num = 22;
						break;
					}
					goto IL_119e;
				case 38:
					value._UID = uID;
					goto IL_1054;
				case 68:
					value.messageGroupID = num3;
					goto IL_08c8;
				case 48:
					value.GroupId = groupId;
					goto IL_05f2;
				case 75:
					value.GroupMemberId = groupMemberId;
					goto IL_0781;
				case 94:
					value.IsDynamicGroupMember = isDynamicGroupMember;
					goto IL_097a;
				case 113:
					value._grouptag = grouptag;
					goto IL_12c1;
				case 111:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 11)
					{
						num = 14;
						break;
					}
					goto IL_1094;
				case 30:
					if (13 <= b)
					{
						num = 84;
						break;
					}
					goto IL_1360;
				case 85:
					if (8 <= b)
					{
						num = 79;
						break;
					}
					goto IL_0d63;
				case 109:
					if (17 <= b)
					{
						num = 68;
						break;
					}
					goto IL_08c8;
				case 49:
					if (2 <= b)
					{
						num = 56;
						break;
					}
					goto IL_0d7b;
				case 83:
					if (9 <= b)
					{
						num = 48;
						break;
					}
					goto IL_05f2;
				case 99:
					if (16 <= b)
					{
						num = 120;
						break;
					}
					goto IL_1500;
				case 105:
					value.JoinMemberId = joinMemberId;
					goto IL_0348;
				case 40:
					{
						value.showUITip = flag;
						goto IL_0947;
					}
					IL_08d4:
					num = 0;
					break;
					IL_02a3:
					num = 50;
					break;
					IL_0a01:
					num = 99;
					break;
					IL_05f2:
					num = 37;
					break;
					IL_08c8:
					num = 65;
					break;
					IL_0d7b:
					num = 104;
					break;
					IL_0947:
					num = 88;
					break;
					IL_1583:
					num = 53;
					break;
					IL_12c1:
					num = 9;
					break;
					IL_1054:
					num = 49;
					break;
					IL_097a:
					num = 93;
					break;
					IL_1094:
					num = 8;
					break;
					IL_0a4d:
					num = 100;
					break;
					IL_088a:
					num = 74;
					break;
					IL_0348:
					num = 95;
					break;
					IL_156b:
					num = 7;
					break;
					IL_1354:
					num = 62;
					break;
					IL_11b5:
					num = 17;
					break;
					IL_1360:
					num = 33;
					break;
					IL_1500:
					num = 118;
					break;
					IL_070a:
					num = 71;
					break;
					IL_0218:
					num = 102;
					break;
					IL_11aa:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 87 : 91);
						break;
					}
					goto IL_1094;
					IL_0da0:
					num = 82;
					break;
					IL_10c9:
					num = 96;
					break;
					IL_0d63:
					num = 83;
					break;
					IL_03d7:
					num = 69;
					break;
					IL_0f7f:
					num = 103;
					break;
					IL_1018:
					num = 42;
					break;
					IL_07cb:
					num = 30;
					break;
					IL_103c:
					num = 27;
					break;
					IL_0e53:
					num = 109;
					break;
					IL_093b:
					num = 97;
					break;
					IL_0b6f:
					num = 121;
					break;
					IL_0b49:
					num = 25;
					break;
					IL_0781:
					num = 85;
					break;
					IL_119e:
					num = 15;
					break;
					IL_086e:
					num = 29;
					break;
				}
			}
		}
	}
}
