namespace VGame.ModelView.Phone
{
	[Game.Base.UniScript.CanvasCore.Design.Name("手机/检查动态群组成员", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[StoryType(1)]
	[MemoryPackable(GenerateType.Object)]
	public class CheckDynamicGroupMemberNode : CheckNode, IMemoryPackable<CheckDynamicGroupMemberNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CheckDynamicGroupMemberNodeFormatter : MemoryPackFormatter<CheckDynamicGroupMemberNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckDynamicGroupMemberNode value)
			{
				CheckDynamicGroupMemberNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CheckDynamicGroupMemberNode value)
			{
				CheckDynamicGroupMemberNode.Deserialize(ref reader, ref value);
			}
		}

		[HideInInspector]
		[BlackboardOnly]
		[fsSerializeAs("GroupId")]
		[MemoryPackOrder(0)]
		public int GroupId;

		[HideInInspector]
		[BlackboardOnly]
		[fsSerializeAs("CharacterIP")]
		[MemoryPackOrder(1)]
		public IPCharacterEnum CharacterIP;

		[HideInInspector]
		[BlackboardOnly]
		[fsSerializeAs("Position")]
		[MemoryPackOrder(2)]
		public int Position;

		[fsSerializeAs("IsInGroup")]
		[Game.Base.UniScript.CanvasCore.Design.Name("是否需要在群聊中", 0)]
		[MemoryPackOrder(3)]
		public bool IsInGroup = (byte)(1) != 0;

		static CheckDynamicGroupMemberNode()
		{
			CheckDynamicGroupMemberNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1236_default;
			__obf_state_1236_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CheckDynamicGroupMemberNode>())
				{
					goto __obf_state_1236_6;
				}
				goto IL_00b0;
			__obf_state_1236_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CheckDynamicGroupMemberNode[]>)(new ArrayFormatter<CheckDynamicGroupMemberNode>()));
				goto IL_0055;
			__obf_state_1236_7:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1236_1;
				}
				goto IL_004d;
			__obf_state_1236_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CheckDynamicGroupMemberNode>)(new CheckDynamicGroupMemberNodeFormatter()));
				goto IL_00b0;
			__obf_state_1236_2:
				if (!MemoryPackFormatterProvider.IsRegistered<IPCharacterEnum>())
				{
					goto __obf_state_1236_4;
				}
				return;
			__obf_state_1236_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IPCharacterEnum>)(new UnmanagedFormatter<IPCharacterEnum>()));
				return;
			__obf_state_1236_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_004d;
			__obf_state_1236_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CheckDynamicGroupMemberNode[]>())
					{
						goto __obf_state_1236_5;
					}
					goto IL_0055;
				}
			IL_0055:
				goto __obf_state_1236_7;
			IL_00b0:
				goto __obf_state_1236_0;
			IL_004d:
				goto __obf_state_1236_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckDynamicGroupMemberNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (11) : ExprUtility.Multiply((-1698596379), (-1555418321)));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.GroupId, in value.CharacterIP, in value.Position, in value.IsInGroup, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CheckDynamicGroupMemberNode? value)
		{
			int num = 2;
			byte b = default;
			int position = default;
			byte b2 = default;
			int iD = default;
			bool isInGroup = default;
			IPCharacterEnum characterIP = default;
			int num2 = default;
			int groupId = default;
			Dictionary<string, object> inputPortValues = default;
			int num4 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 40:
					if (10 <= b)
					{
						num = 17;
						break;
					}
					goto IL_02c3;
				case 46:
					value.Position = position;
					goto IL_07c1;
				case 62:
					if ((1) <= b)
					{
						num = 58;
						break;
					}
					goto IL_080b;
				case 8:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 78;
						break;
					}
					return;
				case 71:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 10;
						break;
					}
					goto IL_02db;
				case 21:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CheckDynamicGroupMemberNode)), ((b2)), ((b)));
					return;
				case 12:
					value._ID = iD;
					goto IL_0983;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isInGroup)));
					if (b != 10)
					{
						num = 25;
						break;
					}
					goto IL_02db;
				case 73:
					if (6 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0d3f;
				case 31:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 60;
						break;
					}
					return;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isInGroup)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 3;
						break;
					}
					goto IL_02db;
				case 13:
					if (9 <= b)
					{
						num = 46;
						break;
					}
					goto IL_07c1;
				case 9:
					value.CharacterIP = characterIP;
					goto IL_0220;
				case 34:
					if (4 <= b)
					{
						num = 14;
						break;
					}
					goto IL_055f;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&characterIP)));
					if (b != 8)
					{
						num = 53;
						break;
					}
					goto IL_02db;
				case 1:
					value._UID = uID;
					goto IL_0353;
				case 10:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 23;
						break;
					}
					goto IL_02db;
				case 6:
					if (7 <= b)
					{
						num = 68;
						break;
					}
					goto IL_0533;
				case 78:
					value.nodeIndex = num2;
					return;
				case 58:
					value._UID = uID;
					goto IL_080b;
				case 36:
					if (4 <= b)
					{
						num = 47;
						break;
					}
					goto IL_084c;
				case 56:
					value.GroupId = groupId;
					goto IL_0b47;
				case 26:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 39;
						break;
					}
					goto IL_02db;
				case 68:
					value.GroupId = groupId;
					goto IL_0533;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&groupId)));
					if (b != 7)
					{
						num = 52;
						break;
					}
					goto IL_02db;
				case 69:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_04a3;
				case 35:
					value._grouptag = grouptag;
					goto IL_04a3;
				case 18:
					value.IsInGroup = isInGroup;
					goto IL_069e;
				case 55:
					value._inputPortValues = inputPortValues;
					goto IL_0d3f;
				case 66:
					value = new CheckDynamicGroupMemberNode();
					num = ((!MemoryPackSerializer.release) ? 62 : 27);
					break;
				case 28:
					num = ((value == null) ? 43 : 38);
					break;
				case 37:
					value = null;
					return;
				case 23:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 45;
						break;
					}
					goto IL_02db;
				case 60:
					value.nodeIndex = num2;
					return;
				case 63:
					if (8 <= b)
					{
						num = 22;
						break;
					}
					goto IL_08f5;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 42;
						break;
					}
					goto IL_02db;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 7 : 81);
					}
					else
					{
						num = 37;
					}
					break;
				case 74:
					if (6 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0301;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 11;
					goto IL_02db;
				case 79:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 80;
						break;
					}
					goto IL_02db;
				case 17:
					value.IsInGroup = isInGroup;
					goto IL_02c3;
				case 19:
					if (2 <= b)
					{
						num = 44;
						break;
					}
					goto IL_035f;
				case 77:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 24;
						break;
					}
					goto IL_02db;
				case 81:
					num3 = 11;
					goto IL_0e11;
				case 75:
					if (value != null)
					{
						goto IL_04b9;
					}
					goto IL_0627;
				case 48:
					b2 = (byte)num4;
					num = ((b == b2) ? 33 : 65);
					break;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&characterIP)));
					if (b != 8)
					{
						num = 51;
						break;
					}
					goto IL_02db;
				case 70:
					if (3 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0840;
				case 33:
					num = ((value == null) ? 30 : 20);
					break;
				case 32:
					value._name = text;
					goto IL_070b;
				case 72:
					if (5 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0983;
				case 7:
					num3 = ExprUtility.Multiply((-1698596379), (-1555418321));
					goto IL_0e11;
				case 65:
					num = ((b <= b2) ? 28 : 21);
					break;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 77;
						break;
					}
					goto IL_02db;
				case 0:
					if (7 <= b)
					{
						num = 56;
						break;
					}
					goto IL_0b47;
				case 39:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 67;
						break;
					}
					goto IL_02db;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 50;
						break;
					}
					goto IL_02db;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&groupId)));
					if (b != 7)
					{
						num = 5;
						break;
					}
					goto IL_02db;
				case 16:
					if (5 <= b)
					{
						num = 15;
						break;
					}
					goto IL_04f9;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&position)));
					if (b != 9)
					{
						num = 29;
						break;
					}
					goto IL_02db;
				case 14:
					value._tag = text2;
					goto IL_055f;
				case 15:
					value._ID = iD;
					goto IL_04f9;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 11)
					{
					}
					goto IL_02db;
				case 47:
					value._tag = text2;
					goto IL_084c;
				case 41:
					value._inputPortValues = inputPortValues;
					goto IL_0301;
				case 20:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					groupId = value.GroupId;
					characterIP = value.CharacterIP;
					position = value.Position;
					isInGroup = value.IsInGroup;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&groupId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&characterIP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&position)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isInGroup)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_04b9;
				case 57:
					value.Position = position;
					goto IL_046d;
				case 44:
					value._name = text;
					goto IL_035f;
				case 59:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_070b;
				case 4:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 18;
						break;
					}
					goto IL_069e;
				case 80:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_02db;
				case 38:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					groupId = value.GroupId;
					characterIP = value.CharacterIP;
					position = value.Position;
					isInGroup = value.IsInGroup;
					num2 = value.nodeIndex;
					goto IL_0952;
				case 11:
					if (9 <= b)
					{
						num = 57;
						break;
					}
					goto IL_046d;
				case 49:
					value._grouptag = grouptag;
					goto IL_0840;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&position)));
					if (b != 9)
					{
						num = 54;
						break;
					}
					goto IL_02db;
				case 27:
					if ((1) <= b)
					{
						num = 1;
						break;
					}
					goto IL_0353;
				case 43:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					groupId = ExprUtility.Multiply((-1691519837), (0));
					characterIP = (IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0));
					position = 0;
					isInGroup = (byte)(0) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0952;
				case 30:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, IPCharacterEnum, int, bool, int>(out *(int*)((UIntPtr)(&groupId)), out *(IPCharacterEnum*)((UIntPtr)(&characterIP)), out *(int*)((UIntPtr)(&position)), out *(bool*)((UIntPtr)(&isInGroup)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0627;
				case 64:
					if (8 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0220;
				case 45:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 61;
						break;
					}
					goto IL_02db;
				case 22:
					value.CharacterIP = characterIP;
					goto IL_08f5;
				case 76:
					{
						value._UID = uID;
						value._name = text;
						value._grouptag = grouptag;
						value._tag = text2;
						value._ID = iD;
						value._inputPortValues = inputPortValues;
						value.GroupId = groupId;
						value.CharacterIP = characterIP;
						value.Position = position;
						value.IsInGroup = isInGroup;
						value.nodeIndex = num2;
						return;
					}
					IL_069e:
					num = 31;
					break;
					IL_0952:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 79 : 71);
						break;
					}
					goto IL_02db;
					IL_04a3:
					num = 34;
					break;
					IL_0983:
					num = 74;
					break;
					IL_046d:
					num = 40;
					break;
					IL_0b47:
					num = 64;
					break;
					IL_04f9:
					num = 73;
					break;
					IL_084c:
					num = 72;
					break;
					IL_0533:
					num = 63;
					break;
					IL_070b:
					num = 69;
					break;
					IL_07c1:
					num = 4;
					break;
					IL_0840:
					num = 36;
					break;
					IL_0353:
					num = 59;
					break;
					IL_02db:
					num = 75;
					break;
					IL_04b9:
					num = 76;
					break;
					IL_0627:
					num = 66;
					break;
					IL_0e11:
					num4 = num3;
					num = 48;
					break;
					IL_035f:
					num = 70;
					break;
					IL_055f:
					num = 16;
					break;
					IL_0301:
					num = 0;
					break;
					IL_0220:
					num = 11;
					break;
					IL_08f5:
					num = 13;
					break;
					IL_02c3:
					num = 8;
					break;
					IL_080b:
					num = 19;
					break;
					IL_0d3f:
					num = 6;
					break;
				}
			}
		}
	}
}
