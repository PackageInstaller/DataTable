namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("更换队员", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/ServersCmd")]
	[Color("3a8c21", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class TeammateChangeNode : StoryCmdNodeBase, IStoryServersCmdNode, IStoryWithTipsNode, IMemoryPackable<TeammateChangeNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class TeammateChangeNodeFormatter : MemoryPackFormatter<TeammateChangeNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TeammateChangeNode value)
			{
				TeammateChangeNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TeammateChangeNode value)
			{
				TeammateChangeNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("Mate0")]
		[Game.Base.UniScript.CanvasCore.Design.Name("队员1(pos)", 0)]
		[MemoryPackOrder(1)]
		public ETeamMate Mate0;

		[fsSerializeAs("Mate0IP")]
		[Game.Base.UniScript.CanvasCore.Design.Name("队员1(IP)", 0)]
		[MemoryPackOrder(2)]
		public IPCharacterEnum Mate0IP;

		[fsSerializeAs("Mate1")]
		[Game.Base.UniScript.CanvasCore.Design.Name("队员2(pos)", 0)]
		[MemoryPackOrder(3)]
		public ETeamMate Mate1;

		[fsSerializeAs("Mate1IP")]
		[Game.Base.UniScript.CanvasCore.Design.Name("队员2(IP)", 0)]
		[MemoryPackOrder(4)]
		public IPCharacterEnum Mate1IP;

		[fsSerializeAs("TipsOn")]
		[Game.Base.UniScript.CanvasCore.Design.Name("UI提示", 0)]
		[MemoryPackOrder(5)]
		public bool TipsOn;

		[fsSerializeAs("TextID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("提示文本", 0)]
		[MemoryPackOrder(6)]
		[PreViewTextIDField]
		public int TextID;

		private const int CmdID = 1;

		public override StoryServersCmdData GetCmdData()
		{
			return new StoryServersCmdData(CmdNodeID, ExclusionGroup, ExprUtility.Xor((-2097817526), (-2097817525)))
			{
				args = 
				{
					(object)Mate0,
					(object)Mate0IP,
					(object)Mate1,
					(object)Mate1IP
				}
			};
		}

		public void CollectTipsData(List<IStoryTipsData> tipsDatas)
		{
			tipsDatas.Add(new TeammateChangeTips
			{
				CharacterIP1 = NodeUtils.GetActuallyIP((ETeamMate)((int)Mate0), (IPCharacterEnum)((int)Mate0IP)),
				CharacterIP2 = NodeUtils.GetActuallyIP((ETeamMate)((int)Mate1), (IPCharacterEnum)((int)Mate1IP))
			});
		}

		static TeammateChangeNode()
		{
			TeammateChangeNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1026_default;
			__obf_state_1026_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TeammateChangeNode[]>)(new ArrayFormatter<TeammateChangeNode>()));
				goto IL_00a5;
			__obf_state_1026_1:
				if (!MemoryPackFormatterProvider.IsRegistered<TeammateChangeNode[]>())
				{
					goto __obf_state_1026_6;
				}
				goto IL_00a5;
			__obf_state_1026_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IPCharacterEnum>)(new UnmanagedFormatter<IPCharacterEnum>()));
				return;
			__obf_state_1026_7:
				if (!MemoryPackFormatterProvider.IsRegistered<ETeamMate>())
				{
					goto __obf_state_1026_5;
				}
				goto IL_00d2;
			__obf_state_1026_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00dd;
			__obf_state_1026_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TeammateChangeNode>)(new TeammateChangeNodeFormatter()));
				goto IL_00f6;
			__obf_state_1026_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TeammateChangeNode>())
				{
					goto __obf_state_1026_0;
				}
				goto IL_00f6;
			__obf_state_1026_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1026_3;
				}
				goto IL_00dd;
			__obf_state_1026_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ETeamMate>)(new UnmanagedFormatter<ETeamMate>()));
				goto IL_00d2;
			__obf_state_1026_8:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<IPCharacterEnum>())
					{
						goto __obf_state_1026_2;
					}
					return;
				}
			IL_00a5:
				goto __obf_state_1026_4;
			IL_00f6:
				goto __obf_state_1026_1;
			IL_00dd:
				goto __obf_state_1026_7;
			IL_00d2:
				goto __obf_state_1026_8;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TeammateChangeNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (0x7FE0CA88 ^ 2145438343) : (0x7FE0CA88 ^ 2145438343));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.CmdNodeID, in value.ExclusionGroup, in value.Mate0, in value.Mate0IP, in value.Mate1, in value.Mate1IP, in value.TipsOn, in value.TextID, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TeammateChangeNode? value)
		{
			int num = 23;
			byte b = default;
			IPCharacterEnum mate1IP = default;
			byte b2 = default;
			int num4 = default;
			int num2 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int cmdNodeID = default;
			int exclusionGroup = default;
			ETeamMate mate = default;
			IPCharacterEnum mate0IP = default;
			ETeamMate mate2 = default;
			bool tipsOn = default;
			int textID = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 7:
					if (10 <= b)
					{
						num = 41;
						break;
					}
					goto IL_09c8;
				case 13:
					value._tag = text2;
					goto IL_0e8f;
				case 27:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 12;
						break;
					}
					goto IL_094e;
				case 49:
					value.Mate1IP = mate1IP;
					goto IL_0b49;
				case 87:
					if (ExprUtility.Xor((2145438344), (2145438343)) <= b)
					{
						num = 60;
						break;
					}
					return;
				case 12:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 24;
						break;
					}
					goto IL_094e;
				case 50:
					b2 = (byte)num4;
					num = ((b == b2) ? 99 : 79);
					break;
				case 38:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 98;
						break;
					}
					goto IL_0a73;
				case 60:
					value.nodeIndex = num2;
					return;
				case 54:
					if (6 <= b)
					{
						num = 69;
						break;
					}
					goto IL_12b7;
				case 103:
					num = ((value == null) ? 25 : 34);
					break;
				case 4:
					value._grouptag = grouptag;
					goto IL_0273;
				case 25:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					cmdNodeID = ExprUtility.Multiply((-1691519837), (0));
					exclusionGroup = ExprUtility.Multiply((-1691519837), (0));
					mate = (ETeamMate)ExprUtility.Multiply((-1691519837), (0));
					mate0IP = (IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0));
					mate2 = (ETeamMate)(0);
					mate1IP = (IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0));
					tipsOn = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					textID = 0;
					num2 = 0;
					goto IL_1095;
				case 33:
					num3 = 0x7FE0CA88 ^ 2145438343;
					goto IL_12c3;
				case 28:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 84;
						break;
					}
					goto IL_094e;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&textID)));
					if (b != ExprUtility.Add((1343776737), (-1343776723)))
					{
						num = 78;
						break;
					}
					goto IL_094e;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 33 : 80);
					}
					else
					{
						num = 67;
					}
					break;
				case 2:
					value.ExclusionGroup = exclusionGroup;
					goto IL_021f;
				case 100:
					value.TextID = textID;
					goto IL_1002;
				case 84:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 29;
						break;
					}
					goto IL_094e;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&cmdNodeID)));
					if (b != 7)
					{
						num = 93;
						break;
					}
					goto IL_094e;
				case 91:
					value._tag = text2;
					goto IL_02f4;
				case 76:
					if (10 <= b)
					{
						num = 85;
						break;
					}
					goto IL_033e;
				case 96:
					value.CmdNodeID = cmdNodeID;
					goto IL_1058;
				case 102:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ETeamMate>(out *(ETeamMate*)((UIntPtr)(&mate2)));
					if (b != 11)
					{
						num = 88;
						break;
					}
					goto IL_094e;
				case 31:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_0273;
				case 71:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, ETeamMate, IPCharacterEnum, ETeamMate, IPCharacterEnum, bool, int, int>(out *(int*)((UIntPtr)(&cmdNodeID)), out *(int*)((UIntPtr)(&exclusionGroup)), out *(ETeamMate*)((UIntPtr)(&mate)), out *(IPCharacterEnum*)((UIntPtr)(&mate0IP)), out *(ETeamMate*)((UIntPtr)(&mate2)), out *(IPCharacterEnum*)((UIntPtr)(&mate1IP)), out *(bool*)((UIntPtr)(&tipsOn)), out *(int*)((UIntPtr)(&textID)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0c25;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ETeamMate>(out *(ETeamMate*)((UIntPtr)(&mate2)));
					if (b != 11)
					{
						num = 64;
						break;
					}
					goto IL_094e;
				case 41:
					value.Mate0IP = mate0IP;
					goto IL_09c8;
				case 30:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					cmdNodeID = value.CmdNodeID;
					exclusionGroup = value.ExclusionGroup;
					mate = value.Mate0;
					mate0IP = value.Mate0IP;
					mate2 = value.Mate1;
					mate1IP = value.Mate1IP;
					tipsOn = value.TipsOn;
					textID = value.TextID;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&cmdNodeID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&exclusionGroup)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ETeamMate>(out *(ETeamMate*)((UIntPtr)(&mate)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&mate0IP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ETeamMate>(out *(ETeamMate*)((UIntPtr)(&mate2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&mate1IP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&tipsOn)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&textID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_04dc;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&exclusionGroup)));
					if (b != 8)
					{
						num = 66;
						break;
					}
					goto IL_094e;
				case 34:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					cmdNodeID = value.CmdNodeID;
					exclusionGroup = value.ExclusionGroup;
					mate = value.Mate0;
					mate0IP = value.Mate0IP;
					mate2 = value.Mate1;
					mate1IP = value.Mate1IP;
					tipsOn = value.TipsOn;
					textID = value.TextID;
					num2 = value.nodeIndex;
					goto IL_1095;
				case 65:
					if (14 <= b)
					{
						num = 26;
						break;
					}
					goto IL_1040;
				case 37:
					value.TipsOn = tipsOn;
					goto IL_0c8c;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 42;
						break;
					}
					goto IL_094e;
				case 62:
					if (4 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0e8f;
				case 53:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 91;
						break;
					}
					goto IL_02f4;
				case 57:
					if (11 <= b)
					{
						num = 48;
						break;
					}
					goto IL_1121;
				case 82:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 44;
						break;
					}
					goto IL_094e;
				case 48:
					value.Mate1 = mate2;
					goto IL_1121;
				case 90:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&mate0IP)));
					if (b != 10)
					{
						num = 32;
						break;
					}
					goto IL_094e;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 82;
						break;
					}
					goto IL_094e;
				case 21:
					if (9 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0a2c;
				case 20:
					if (11 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0f05;
				case 68:
					value.CmdNodeID = cmdNodeID;
					goto IL_0f66;
				case 18:
					value.nodeIndex = num2;
					return;
				case 98:
					value._UID = uID;
					goto IL_0a73;
				case 104:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 28;
						break;
					}
					goto IL_094e;
				case 69:
					value._inputPortValues = inputPortValues;
					goto IL_12b7;
				case 72:
					value.TipsOn = tipsOn;
					goto IL_0d7e;
				case 6:
					if (6 <= b)
					{
						num = 75;
						break;
					}
					goto IL_125c;
				case 73:
					value._ID = iD;
					goto IL_0500;
				case 19:
					if (13 <= b)
					{
						num = 72;
						break;
					}
					goto IL_0d7e;
				case 51:
					if (3 <= b)
					{
						num = 83;
						break;
					}
					goto IL_0ae1;
				case 56:
					if (13 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0c8c;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&textID)));
					if (b != 14)
					{
						num = 92;
						break;
					}
					goto IL_094e;
				case 88:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&mate1IP)));
					if (b != (12))
					{
						num = 70;
						break;
					}
					goto IL_094e;
				case 86:
					value.Mate0 = mate;
					goto IL_09f7;
				case 55:
					value.ExclusionGroup = exclusionGroup;
					goto IL_1209;
				case 89:
					if (7 <= b)
					{
						num = 96;
						break;
					}
					goto IL_1058;
				case 80:
					num3 = 0x7FE0CA88 ^ 2145438343;
					goto IL_12c3;
				case 105:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 5;
						break;
					}
					goto IL_068d;
				case 83:
					value._grouptag = grouptag;
					goto IL_0ae1;
				case 79:
					num = ((b > b2) ? 10 : 103);
					break;
				case 63:
					if (8 <= b)
					{
						num = 55;
						break;
					}
					goto IL_1209;
				case 52:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 18;
						break;
					}
					return;
				case 14:
					if ((12) <= b)
					{
						num = 49;
						break;
					}
					goto IL_0b49;
				case 26:
					value.TextID = textID;
					goto IL_1040;
				case 47:
					if (14 <= b)
					{
						num = 100;
						break;
					}
					goto IL_1002;
				case 10:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TeammateChangeNode)), ((b2)), ((b)));
					return;
				case 85:
					value.Mate0IP = mate0IP;
					goto IL_033e;
				case 17:
					value._UID = uID;
					goto IL_0bc3;
				case 59:
					if (7 <= b)
					{
						num = 68;
						break;
					}
					goto IL_0f66;
				case 46:
					value._name = text;
					goto IL_05e5;
				case 5:
					value.Mate1IP = mate1IP;
					goto IL_068d;
				case 1:
					value = new TeammateChangeNode();
					num = (MemoryPackSerializer.release ? 101 : 38);
					break;
				case 94:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.CmdNodeID = cmdNodeID;
					value.ExclusionGroup = exclusionGroup;
					value.Mate0 = mate;
					value.Mate0IP = mate0IP;
					value.Mate1 = mate2;
					value.Mate1IP = mate1IP;
					value.TipsOn = tipsOn;
					value.TextID = textID;
					value.nodeIndex = num2;
					return;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ETeamMate>(out *(ETeamMate*)((UIntPtr)(&mate)));
					if (b != 9)
					{
						num = 81;
						break;
					}
					goto IL_094e;
				case 43:
					value._name = text;
					goto IL_0a51;
				case 77:
					if (2 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0a51;
				case 58:
					if (value != null)
					{
						goto IL_04dc;
					}
					goto IL_0c25;
				case 93:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&exclusionGroup)));
					if (b != 8)
					{
						num = 9;
						break;
					}
					goto IL_094e;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ETeamMate>(out *(ETeamMate*)((UIntPtr)(&mate)));
					if (b != 9)
					{
						num = 90;
						break;
					}
					goto IL_094e;
				case 45:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 104;
						break;
					}
					goto IL_094e;
				case 11:
					if (5 <= b)
					{
						num = 73;
						break;
					}
					goto IL_0500;
				case 78:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 0x7FE0CA88 ^ 2145438343;
					goto IL_094e;
				case 70:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&tipsOn)));
					if (b != 13)
					{
						num = 8;
						break;
					}
					goto IL_094e;
				case 101:
					if ((1) <= b)
					{
						num = 17;
						break;
					}
					goto IL_0bc3;
				case 16:
					if (2 <= b)
					{
						num = 46;
						break;
					}
					goto IL_05e5;
				case 99:
					num = ((value == null) ? 71 : 30);
					break;
				case 74:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 27;
						break;
					}
					goto IL_094e;
				case 3:
					if (8 <= b)
					{
						num = 2;
						break;
					}
					goto IL_021f;
				case 15:
					value.Mate1 = mate2;
					goto IL_0f05;
				case 0:
					if (9 <= b)
					{
						num = 86;
						break;
					}
					goto IL_09f7;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&cmdNodeID)));
					if (b != 7)
					{
						num = 61;
						break;
					}
					goto IL_094e;
				case 67:
					value = null;
					return;
				case 75:
					value._inputPortValues = inputPortValues;
					goto IL_125c;
				case 40:
					value.Mate0 = mate;
					goto IL_0a2c;
				case 95:
					if (5 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0aed;
				case 92:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
					}
					goto IL_094e;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 36;
						break;
					}
					goto IL_094e;
				case 35:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 74;
						break;
					}
					goto IL_094e;
				case 81:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&mate0IP)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 102;
						break;
					}
					goto IL_094e;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&mate1IP)));
					if (b != (12))
					{
						num = 97;
						break;
					}
					goto IL_094e;
				case 22:
					value._ID = iD;
					goto IL_0aed;
				case 97:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&tipsOn)));
						if (b != 13)
						{
							num = 39;
							break;
						}
						goto IL_094e;
					}
					IL_1040:
					num = 52;
					break;
					IL_04dc:
					num = 94;
					break;
					IL_0aed:
					num = 6;
					break;
					IL_0b49:
					num = 19;
					break;
					IL_0c25:
					num = 1;
					break;
					IL_1058:
					num = 3;
					break;
					IL_12b7:
					num = 89;
					break;
					IL_033e:
					num = 57;
					break;
					IL_0a51:
					num = 31;
					break;
					IL_02f4:
					num = 95;
					break;
					IL_05e5:
					num = 51;
					break;
					IL_0bc3:
					num = 77;
					break;
					IL_1002:
					num = 87;
					break;
					IL_021f:
					num = 21;
					break;
					IL_068d:
					num = 56;
					break;
					IL_09c8:
					num = 20;
					break;
					IL_1209:
					num = 0;
					break;
					IL_09f7:
					num = 76;
					break;
					IL_0a73:
					num = 16;
					break;
					IL_094e:
					num = 58;
					break;
					IL_0ae1:
					num = 62;
					break;
					IL_0500:
					num = 54;
					break;
					IL_125c:
					num = 59;
					break;
					IL_0d7e:
					num = 47;
					break;
					IL_0f66:
					num = 63;
					break;
					IL_0f05:
					num = 14;
					break;
					IL_12c3:
					num4 = num3;
					num = 50;
					break;
					IL_0a2c:
					num = 7;
					break;
					IL_1095:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 35 : 45);
						break;
					}
					goto IL_094e;
					IL_0e8f:
					num = 11;
					break;
					IL_1121:
					num = 105;
					break;
					IL_0273:
					num = 53;
					break;
					IL_0c8c:
					num = 65;
					break;
				}
			}
		}
	}
}
