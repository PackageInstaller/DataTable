namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("修改联系人名称", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[StoryType(1)]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class SendPhoneRenameNode : TriggerNode, IMemoryPackable<SendPhoneRenameNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class SendPhoneRenameNodeFormatter : MemoryPackFormatter<SendPhoneRenameNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SendPhoneRenameNode value)
			{
				SendPhoneRenameNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SendPhoneRenameNode value)
			{
				SendPhoneRenameNode.Deserialize(ref reader, ref value);
			}
		}

		[HideInInspector]
		[BlackboardOnly]
		[fsSerializeAs("GroupId")]
		[MemoryPackOrder(0)]
		public int GroupId;

		[BlackboardOnly]
		[fsSerializeAs("RenameId")]
		[MemoryPackOrder(1)]
		[HideInInspector]
		public int RenameId;

		[fsSerializeAs("msgDelayMS")]
		[Game.Base.UniScript.CanvasCore.Design.Name("延迟发送（毫秒）", 0)]
		[MemoryPackOrder(2)]
		public long msgDelayMS;

		[fsSerializeAs("showUITip")]
		[Game.Base.UniScript.CanvasCore.Design.Name("系统消息提示", 0)]
		[MemoryPackOrder(3)]
		public bool showUITip;

		[fsSerializeAs("tipTextId")]
		[Game.Base.UniScript.CanvasCore.Design.Name("系统消息ID", 0)]
		[MemoryPackOrder(4)]
		public int tipTextId;

		[fsSerializeAs("skipAsDefault")]
		[Game.Base.UniScript.CanvasCore.Design.Name("跳过时作为默认选项", 0)]
		[MemoryPackOrder(5)]
		public bool skipAsDefault;

		[fsSerializeAs("useMessageGroup")]
		[Game.Base.UniScript.CanvasCore.Design.Name("读取信息组", 0)]
		[Tooltip("勾选后，将使用信息组填充配置信息")]
		[MemoryPackOrder(6)]
		public bool useMessageGroup;

		[fsSerializeAs("messageGroupID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("信息组ID", 0)]
		[MemoryPackOrder(7)]
		public int messageGroupID;

		public override bool blockOnPrepare => (byte)(1) != 0;

		static SendPhoneRenameNode()
		{
			SendPhoneRenameNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_983_default;
			__obf_state_983_4:
				if (!MemoryPackFormatterProvider.IsRegistered<SendPhoneRenameNode[]>())
				{
					goto __obf_state_983_5;
				}
				goto IL_004d;
			__obf_state_983_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_983_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SendPhoneRenameNode>())
				{
					goto __obf_state_983_2;
				}
				goto IL_0073;
			__obf_state_983_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SendPhoneRenameNode[]>)(new ArrayFormatter<SendPhoneRenameNode>()));
				goto IL_004d;
			__obf_state_983_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SendPhoneRenameNode>)(new SendPhoneRenameNodeFormatter()));
				goto IL_0073;
			__obf_state_983_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_983_1;
					}
					return;
				}
			IL_004d:
				goto __obf_state_983_0;
			IL_0073:
				goto __obf_state_983_4;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SendPhoneRenameNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (0x7FE0CA88 ^ 2145438343) : ExprUtility.Xor((2145438344), (2145438343)));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.GroupId, in value.RenameId, in value.msgDelayMS, in value.showUITip, in value.tipTextId, in value.skipAsDefault, in value.useMessageGroup, in value.messageGroupID, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SendPhoneRenameNode? value)
		{
			int num = 105;
			bool flag2 = default;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int iD = default;
			int num5 = default;
			long num3 = default;
			int num4 = default;
			int groupId = default;
			int renameId = default;
			int num2 = default;
			bool flag3 = default;
			bool flag = default;
			byte b2 = default;
			int num6 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				int num7;
				switch (num)
				{
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 10)
					{
						num = 95;
						break;
					}
					goto IL_073f;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 35;
						break;
					}
					goto IL_073f;
				case 91:
					value.showUITip = flag2;
					goto IL_0fba;
				case 93:
					if (10 <= b)
					{
						num = 91;
						break;
					}
					goto IL_0fba;
				case 47:
					if (4 <= b)
					{
						num = 56;
						break;
					}
					goto IL_0c9a;
				case 100:
					if (9 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0243;
				case 65:
					if ((12) <= b)
					{
						num = 69;
						break;
					}
					goto IL_0853;
				case 59:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0bc5;
				case 96:
					value._tag = text2;
					goto IL_0ef4;
				case 102:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 37;
						break;
					}
					goto IL_0414;
				case 10:
					value._UID = uID;
					goto IL_0e5c;
				case 84:
					value._grouptag = grouptag;
					goto IL_0f24;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 15 : 89);
					}
					else
					{
						num = 3;
					}
					break;
				case 61:
					value._ID = iD;
					goto IL_0847;
				case 66:
					if (7 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0e50;
				case 12:
					if ((1) <= b)
					{
						num = 0;
						break;
					}
					goto IL_0328;
				case 99:
					value.nodeIndex = num5;
					return;
				case 31:
					value.msgDelayMS = num3;
					goto IL_0bf9;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 10)
					{
						num = 21;
						break;
					}
					goto IL_073f;
				case 53:
					value.messageGroupID = num4;
					goto IL_02c5;
				case 9:
					value._name = text;
					goto IL_0bd1;
				case 52:
					if (11 <= b)
					{
						num = 77;
						break;
					}
					goto IL_05b5;
				case 19:
					value.messageGroupID = num4;
					goto IL_0961;
				case 40:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 43;
						break;
					}
					goto IL_073f;
				case 2:
					value._name = text;
					goto IL_1239;
				case 34:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					groupId = value.GroupId;
					renameId = value.RenameId;
					num3 = value.msgDelayMS;
					flag2 = value.showUITip;
					num2 = value.tipTextId;
					flag3 = value.skipAsDefault;
					flag = value.useMessageGroup;
					num4 = value.messageGroupID;
					num5 = value.nodeIndex;
					goto IL_0a31;
				case 104:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, long, bool, int, bool, bool, int, int>(out *(int*)((UIntPtr)(&groupId)), out *(int*)((UIntPtr)(&renameId)), out *(long*)((UIntPtr)(&num3)), out *(bool*)((UIntPtr)(&flag2)), out *(int*)((UIntPtr)(&num2)), out *(bool*)((UIntPtr)(&flag3)), out *(bool*)((UIntPtr)(&flag)), out *(int*)((UIntPtr)(&num4)), out *(int*)((UIntPtr)(&num5)));
					goto IL_0d42;
				case 20:
					value._grouptag = grouptag;
					goto IL_0bc5;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 11)
					{
						num = 87;
						break;
					}
					goto IL_073f;
				case 70:
					value.useMessageGroup = flag;
					goto IL_07cf;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 13)
					{
						num = 79;
						break;
					}
					goto IL_073f;
				case 80:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 103;
						break;
					}
					goto IL_073f;
				case 7:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 80;
						break;
					}
					goto IL_073f;
				case 101:
					if (2 <= b)
					{
						num = 2;
						break;
					}
					goto IL_1239;
				case 11:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0bd1;
				case 97:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 60;
						break;
					}
					return;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num3)));
					if (b != 9)
					{
						num = 57;
						break;
					}
					goto IL_073f;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 14)
					{
						num = 49;
						break;
					}
					goto IL_073f;
				case 5:
					value.skipAsDefault = flag3;
					goto IL_0b39;
				case 94:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num3)));
					if (b != 9)
					{
						num = 64;
						break;
					}
					goto IL_073f;
				case 33:
					value.GroupId = groupId;
					goto IL_0e50;
				case 30:
					if (8 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0b96;
				case 87:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != (12))
					{
						num = 62;
						break;
					}
					goto IL_073f;
				case 78:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 55;
						break;
					}
					goto IL_073f;
				case 67:
					value.GroupId = groupId;
					goto IL_11e0;
				case 79:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != ExprUtility.Add((1343776737), (-1343776723)))
					{
						num = 73;
						break;
					}
					goto IL_073f;
				case 89:
					num7 = 0x7FE0CA88 ^ 2145438343;
					goto IL_1273;
				case 51:
					if (4 <= b)
					{
						num = 96;
						break;
					}
					goto IL_0ef4;
				case 32:
					value.tipTextId = num2;
					goto IL_06df;
				case 74:
					if (5 <= b)
					{
						num = 63;
						break;
					}
					goto IL_01ea;
				case 98:
					if (6 <= b)
					{
						num = 6;
						break;
					}
					goto IL_06d3;
				case 60:
					value.nodeIndex = num5;
					return;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 38;
						break;
					}
					goto IL_073f;
				case 27:
					value.RenameId = renameId;
					goto IL_0e03;
				case 72:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					groupId = 0;
					renameId = 0;
					num3 = 0;
					flag2 = (byte)(0) != 0;
					num2 = 0;
					flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag = (byte)(0) != 0;
					num4 = 0;
					num5 = 0;
					goto IL_0a31;
				case 86:
					if (3 <= b)
					{
						num = 84;
						break;
					}
					goto IL_0f24;
				case 77:
					value.tipTextId = num2;
					goto IL_05b5;
				case 58:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 7;
						break;
					}
					goto IL_073f;
				case 103:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 50;
						break;
					}
					goto IL_073f;
				case 92:
					if (8 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0e03;
				case 45:
					if ((1) <= b)
					{
						num = 10;
						break;
					}
					goto IL_0e5c;
				case 14:
					value.msgDelayMS = num3;
					goto IL_0243;
				case 41:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.GroupId = groupId;
					value.RenameId = renameId;
					value.msgDelayMS = num3;
					value.showUITip = flag2;
					value.tipTextId = num2;
					value.skipAsDefault = flag3;
					value.useMessageGroup = flag;
					value.messageGroupID = num4;
					value.nodeIndex = num5;
					return;
				case 85:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0b39;
				case 83:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(SendPhoneRenameNode)), ((b2)), ((b)));
					return;
				case 17:
					if (13 <= b)
					{
						num = 70;
						break;
					}
					goto IL_07cf;
				case 3:
					value = null;
					return;
				case 69:
					value.skipAsDefault = flag3;
					goto IL_0853;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&groupId)));
					if (b != 7)
					{
						num = 88;
						break;
					}
					goto IL_073f;
				case 37:
					value.showUITip = flag2;
					goto IL_0414;
				case 48:
					value._inputPortValues = inputPortValues;
					goto IL_0bdd;
				case 26:
					if (7 <= b)
					{
						num = 67;
						break;
					}
					goto IL_11e0;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 24;
						break;
					}
					goto IL_073f;
				case 16:
					num = ((b <= b2) ? 23 : 83);
					break;
				case 95:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 11)
					{
						num = 76;
						break;
					}
					goto IL_073f;
				case 63:
					value._ID = iD;
					goto IL_01ea;
				case 15:
					num7 = 0x7FE0CA88 ^ 2145438343;
					goto IL_1273;
				case 88:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&renameId)));
					if (b != 8)
					{
						num = 39;
						break;
					}
					goto IL_073f;
				case 0:
					value._UID = uID;
					goto IL_0328;
				case 71:
					if (5 <= b)
					{
						num = 61;
						break;
					}
					goto IL_0847;
				case 90:
					if (6 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0bdd;
				case 43:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 29;
						break;
					}
					goto IL_073f;
				case 73:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
					}
					goto IL_073f;
				case 44:
					if (14 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0961;
				case 28:
					value.useMessageGroup = flag;
					goto IL_0f0c;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					ExprUtility.Xor((2145438344), (2145438343));
					goto IL_073f;
				case 56:
					value._tag = text2;
					goto IL_0c9a;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&renameId)));
					if (b != 8)
					{
						num = 94;
						break;
					}
					goto IL_073f;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&groupId)));
					if (b != 7)
					{
						num = 18;
						break;
					}
					goto IL_073f;
				case 46:
					if (9 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0bf9;
				case 29:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 78;
						break;
					}
					goto IL_073f;
				case 22:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 99;
						break;
					}
					return;
				case 13:
					value = new SendPhoneRenameNode();
					num = ((!MemoryPackSerializer.release) ? 12 : 45);
					break;
				case 42:
					if (11 <= b)
					{
						num = 32;
						break;
					}
					goto IL_06df;
				case 25:
					value.RenameId = renameId;
					goto IL_0b96;
				case 81:
					b2 = (byte)num6;
					num = ((b != b2) ? 16 : 68);
					break;
				case 82:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 53;
						break;
					}
					goto IL_02c5;
				case 76:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 54;
						break;
					}
					goto IL_073f;
				case 6:
					value._inputPortValues = inputPortValues;
					goto IL_06d3;
				case 1:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					groupId = value.GroupId;
					renameId = value.RenameId;
					num3 = value.msgDelayMS;
					flag2 = value.showUITip;
					num2 = value.tipTextId;
					flag3 = value.skipAsDefault;
					flag = value.useMessageGroup;
					num4 = value.messageGroupID;
					num5 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&groupId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&renameId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<long>(out *(long*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					goto IL_01bb;
				case 4:
					if (13 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0f0c;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 13)
					{
						num = 8;
						break;
					}
					goto IL_073f;
				case 23:
					num = ((value == null) ? 72 : 34);
					break;
				case 36:
					if (value != null)
					{
						goto IL_01bb;
					}
					goto IL_0d42;
				case 68:
					num = ((value == null) ? 104 : 1);
					break;
				case 75:
					{
						uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != (1))
						{
							num = 58;
							break;
						}
						goto IL_073f;
					}
					IL_0ef4:
					num = 74;
					break;
					IL_07cf:
					num = 44;
					break;
					IL_01bb:
					num = 41;
					break;
					IL_0d42:
					num = 13;
					break;
					IL_0a31:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 40 : 75);
						break;
					}
					goto IL_073f;
					IL_0bc5:
					num = 51;
					break;
					IL_1239:
					num = 86;
					break;
					IL_0fba:
					num = 42;
					break;
					IL_0f0c:
					num = 82;
					break;
					IL_0961:
					num = 22;
					break;
					IL_0853:
					num = 17;
					break;
					IL_05b5:
					num = 85;
					break;
					IL_0bd1:
					num = 59;
					break;
					IL_02c5:
					num = 97;
					break;
					IL_0bdd:
					num = 26;
					break;
					IL_0bf9:
					num = 93;
					break;
					IL_0328:
					num = 11;
					break;
					IL_0243:
					num = 102;
					break;
					IL_0e03:
					num = 46;
					break;
					IL_0e50:
					num = 30;
					break;
					IL_06d3:
					num = 66;
					break;
					IL_0847:
					num = 98;
					break;
					IL_01ea:
					num = 90;
					break;
					IL_06df:
					num = 65;
					break;
					IL_1273:
					num6 = num7;
					num = 81;
					break;
					IL_11e0:
					num = 92;
					break;
					IL_073f:
					num = 36;
					break;
					IL_0c9a:
					num = 71;
					break;
					IL_0b96:
					num = 100;
					break;
					IL_0b39:
					num = 4;
					break;
					IL_0f24:
					num = 47;
					break;
					IL_0e5c:
					num = 101;
					break;
					IL_0414:
					num = 52;
					break;
				}
			}
		}
	}
}
