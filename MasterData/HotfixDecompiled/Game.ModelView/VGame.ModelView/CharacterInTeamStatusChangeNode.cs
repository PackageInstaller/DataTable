namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("修改角色入队离队状态", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/ServersCmd")]
	[Color("3a8c21", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class CharacterInTeamStatusChangeNode : StoryCmdNodeBase, IStoryServersCmdNode, IStoryWithTipsNode, IMemoryPackable<CharacterInTeamStatusChangeNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class CharacterInTeamStatusChangeNodeFormatter : MemoryPackFormatter<CharacterInTeamStatusChangeNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CharacterInTeamStatusChangeNode value)
			{
				CharacterInTeamStatusChangeNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CharacterInTeamStatusChangeNode value)
			{
				CharacterInTeamStatusChangeNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("position")]
		[Game.Base.UniScript.CanvasCore.Design.Name("队伍站位", 0)]
		[MemoryPackOrder(1)]
		public ETeamMate Position;

		[fsSerializeAs("characterIP")]
		[Game.Base.UniScript.CanvasCore.Design.Name("角色名称", 0)]
		[MemoryPackOrder(2)]
		public IPCharacterEnum CharacterIP;

		[fsSerializeAs("formInTeam")]
		[Game.Base.UniScript.CanvasCore.Design.Name("角色状态", 0)]
		[MemoryPackOrder(3)]
		public EFormInTeam FormInTeam;

		[fsSerializeAs("TipsOn")]
		[Game.Base.UniScript.CanvasCore.Design.Name("UI提示", 0)]
		[MemoryPackOrder(4)]
		public bool TipsOn;

		[fsSerializeAs("TextID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("提示文本", 0)]
		[MemoryPackOrder(5)]
		[PreViewTextIDField]
		public int TextID;

		private const int CmdID = 4;

		public override StoryServersCmdData GetCmdData()
		{
			return new StoryServersCmdData(CmdNodeID, ExclusionGroup, ExprUtility.Add((2018297415), (-2018297411)))
			{
				args = 
				{
					(object)Position,
					(object)CharacterIP,
					(object)FormInTeam
				}
			};
		}

		public void CollectTipsData(List<IStoryTipsData> tipsDatas)
		{
			tipsDatas.Add(new CharacterInTeamStatusChangeTips
			{
				CharacterIP = NodeUtils.GetActuallyIP((ETeamMate)((int)Position), (IPCharacterEnum)((int)CharacterIP)),
				FormInTeam = FormInTeam
			});
		}

		static CharacterInTeamStatusChangeNode()
		{
			CharacterInTeamStatusChangeNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_895_default;
			__obf_state_895_11:
				if (!MemoryPackFormatterProvider.IsRegistered<ETeamMate>())
				{
					goto __obf_state_895_5;
				}
				goto IL_008e;
			__obf_state_895_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CharacterInTeamStatusChangeNode>())
				{
					goto __obf_state_895_6;
				}
				goto IL_0075;
			__obf_state_895_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ETeamMate>)(new UnmanagedFormatter<ETeamMate>()));
				goto IL_008e;
			__obf_state_895_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EFormInTeam>)(new UnmanagedFormatter<EFormInTeam>()));
				return;
			__obf_state_895_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CharacterInTeamStatusChangeNode>)(new CharacterInTeamStatusChangeNodeFormatter()));
				goto IL_0075;
			__obf_state_895_2:
				if (!MemoryPackFormatterProvider.IsRegistered<EFormInTeam>())
				{
					goto __obf_state_895_4;
				}
				return;
			__obf_state_895_0:
				if (!MemoryPackFormatterProvider.IsRegistered<CharacterInTeamStatusChangeNode[]>())
				{
					goto __obf_state_895_7;
				}
				goto IL_00be;
			__obf_state_895_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IPCharacterEnum>)(new UnmanagedFormatter<IPCharacterEnum>()));
				goto IL_0112;
			__obf_state_895_9:
				if (!MemoryPackFormatterProvider.IsRegistered<IPCharacterEnum>())
				{
					goto __obf_state_895_8;
				}
				goto IL_0112;
			__obf_state_895_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CharacterInTeamStatusChangeNode[]>)(new ArrayFormatter<CharacterInTeamStatusChangeNode>()));
				goto IL_00be;
			__obf_state_895_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_895_10;
				}
				goto IL_0174;
			__obf_state_895_10:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					goto IL_0174;
				}
			IL_0174:
				goto __obf_state_895_11;
			IL_008e:
				goto __obf_state_895_9;
			IL_0112:
				goto __obf_state_895_2;
			IL_0075:
				goto __obf_state_895_0;
			IL_00be:
				goto __obf_state_895_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CharacterInTeamStatusChangeNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (14) : (14));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.CmdNodeID, in value.ExclusionGroup, in value.Position, in value.CharacterIP, in value.FormInTeam, in value.TipsOn, in value.TextID, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CharacterInTeamStatusChangeNode? value)
		{
			int num = 38;
			Dictionary<string, object> inputPortValues = default;
			int textID = default;
			int iD = default;
			int num2 = default;
			byte b = default;
			ETeamMate position = default;
			int cmdNodeID = default;
			EFormInTeam formInTeam = default;
			IPCharacterEnum characterIP = default;
			int exclusionGroup = default;
			bool tipsOn = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 81:
					value._inputPortValues = inputPortValues;
					goto IL_05f0;
				case 94:
					value.TextID = textID;
					goto IL_0303;
				case 98:
					value._ID = iD;
					goto IL_0bdd;
				case 24:
					value.nodeIndex = num2;
					return;
				case 25:
					value._inputPortValues = inputPortValues;
					goto IL_1031;
				case 79:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 14)
					{
					}
					goto IL_0afa;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 96 : 69);
					}
					else
					{
						num = 7;
					}
					break;
				case 84:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 0;
						break;
					}
					goto IL_0afa;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ETeamMate>(out *(ETeamMate*)((UIntPtr)(&position)));
					if (b != 9)
					{
						num = 83;
						break;
					}
					goto IL_0afa;
				case 99:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ETeamMate>(out *(ETeamMate*)((UIntPtr)(&position)));
					if (b != 9)
					{
						num = 88;
						break;
					}
					goto IL_0afa;
				case 5:
					value._tag = text2;
					goto IL_0a9c;
				case 69:
					num4 = 14;
					goto IL_1171;
				case 17:
					if (7 <= b)
					{
						num = 43;
						break;
					}
					goto IL_109f;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 42;
						break;
					}
					goto IL_0afa;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&cmdNodeID)));
					if (b != 7)
					{
						num = 86;
						break;
					}
					goto IL_0afa;
				case 41:
					if (6 <= b)
					{
						num = 81;
						break;
					}
					goto IL_05f0;
				case 74:
					if (8 <= b)
					{
						num = 89;
						break;
					}
					goto IL_0a45;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 35;
						break;
					}
					goto IL_0afa;
				case 93:
					if ((1) <= b)
					{
						num = 21;
						break;
					}
					goto IL_07c0;
				case 97:
					if (13 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0ecb;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EFormInTeam>(out *(EFormInTeam*)((UIntPtr)(&formInTeam)));
					if (b != 11)
					{
						num = 33;
						break;
					}
					goto IL_0afa;
				case 54:
					value.CmdNodeID = cmdNodeID;
					goto IL_07f4;
				case 18:
					value.CharacterIP = characterIP;
					goto IL_093f;
				case 22:
					value.ExclusionGroup = exclusionGroup;
					goto IL_02e0;
				case 29:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 40;
						break;
					}
					goto IL_0518;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 52;
						break;
					}
					goto IL_0afa;
				case 55:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 63;
						break;
					}
					goto IL_0afa;
				case 86:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&exclusionGroup)));
					if (b != 8)
					{
						num = 1;
						break;
					}
					goto IL_0afa;
				case 64:
					if (4 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0a9c;
				case 56:
					if ((12) <= b)
					{
						num = 85;
						break;
					}
					goto IL_0725;
				case 30:
					if (10 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0225;
				case 7:
					value = null;
					return;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&tipsOn)));
					if (b != (12))
					{
						num = 4;
						break;
					}
					goto IL_0afa;
				case 45:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					cmdNodeID = 0;
					exclusionGroup = 0;
					position = (ETeamMate)ExprUtility.Multiply((-1691519837), (0));
					characterIP = (IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0));
					formInTeam = (EFormInTeam)(0);
					tipsOn = (byte)(0) != 0;
					textID = 0;
					num2 = 0;
					goto IL_02ec;
				case 32:
					value._ID = iD;
					goto IL_0e4a;
				case 13:
					if (7 <= b)
					{
						num = 54;
						break;
					}
					goto IL_07f4;
				case 28:
					value.Position = position;
					goto IL_0b44;
				case 61:
					if (11 <= b)
					{
						num = 46;
						break;
					}
					goto IL_1149;
				case 91:
					if (5 <= b)
					{
						num = 98;
						break;
					}
					goto IL_0bdd;
				case 83:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&characterIP)));
					if (b != 10)
					{
						num = 27;
						break;
					}
					goto IL_0afa;
				case 65:
					if (13 <= b)
					{
						num = 94;
						break;
					}
					goto IL_0303;
				case 57:
					if (5 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0e4a;
				case 62:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					cmdNodeID = value.CmdNodeID;
					exclusionGroup = value.ExclusionGroup;
					position = value.Position;
					characterIP = value.CharacterIP;
					formInTeam = value.FormInTeam;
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
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ETeamMate>(out *(ETeamMate*)((UIntPtr)(&position)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&characterIP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EFormInTeam>(out *(EFormInTeam*)((UIntPtr)(&formInTeam)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&tipsOn)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&textID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0e3e;
				case 9:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 55;
						break;
					}
					goto IL_0afa;
				case 36:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 34;
						break;
					}
					return;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 15;
						break;
					}
					goto IL_0afa;
				case 46:
					value.FormInTeam = formInTeam;
					goto IL_1149;
				case 95:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 51;
						break;
					}
					goto IL_0afa;
				case 89:
					value.ExclusionGroup = exclusionGroup;
					goto IL_0a45;
				case 77:
					if (6 <= b)
					{
						num = 25;
						break;
					}
					goto IL_1031;
				case 43:
					value.CmdNodeID = cmdNodeID;
					goto IL_109f;
				case 44:
					value.TipsOn = tipsOn;
					goto IL_03ee;
				case 59:
					value._tag = text2;
					goto IL_0b1c;
				case 31:
					num = ((value != null) ? 87 : 45);
					break;
				case 66:
					value.FormInTeam = formInTeam;
					goto IL_0569;
				case 50:
					value._name = text;
					goto IL_0bd1;
				case 92:
					if (2 <= b)
					{
						num = 50;
						break;
					}
					goto IL_0bd1;
				case 40:
					value._UID = uID;
					goto IL_0518;
				case 73:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 24;
						break;
					}
					return;
				case 51:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 84;
						break;
					}
					goto IL_0afa;
				case 34:
					value.nodeIndex = num2;
					return;
				case 78:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 59;
						break;
					}
					goto IL_0b1c;
				case 53:
					num = ((b <= b2) ? 31 : 58);
					break;
				case 37:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 95;
						break;
					}
					goto IL_0afa;
				case 96:
					num4 = ExprUtility.Add((1343776737), (-1343776723));
					goto IL_1171;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&exclusionGroup)));
					if (b != 8)
					{
						num = 99;
						break;
					}
					goto IL_0afa;
				case 82:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.CmdNodeID = cmdNodeID;
					value.ExclusionGroup = exclusionGroup;
					value.Position = position;
					value.CharacterIP = characterIP;
					value.FormInTeam = formInTeam;
					value.TipsOn = tipsOn;
					value.TextID = textID;
					value.nodeIndex = num2;
					return;
				case 16:
					value._grouptag = grouptag;
					goto IL_10f7;
				case 76:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 9;
						break;
					}
					goto IL_0afa;
				case 71:
					if (9 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0422;
				case 19:
					value.CharacterIP = characterIP;
					goto IL_0225;
				case 3:
					value._name = text;
					goto IL_0be9;
				case 12:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 44;
						break;
					}
					goto IL_03ee;
				case 60:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, ETeamMate, IPCharacterEnum, EFormInTeam, bool, int, int>(out *(int*)((UIntPtr)(&cmdNodeID)), out *(int*)((UIntPtr)(&exclusionGroup)), out *(ETeamMate*)((UIntPtr)(&position)), out *(IPCharacterEnum*)((UIntPtr)(&characterIP)), out *(EFormInTeam*)((UIntPtr)(&formInTeam)), out *(bool*)((UIntPtr)(&tipsOn)), out *(int*)((UIntPtr)(&textID)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0644;
				case 47:
					if (3 <= b)
					{
						num = 48;
						break;
					}
					goto IL_01cd;
				case 58:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CharacterInTeamStatusChangeNode)), ((b2)), ((b)));
					return;
				case 26:
					num = ((value == null) ? 60 : 62);
					break;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 14;
					goto IL_0afa;
				case 70:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EFormInTeam>(out *(EFormInTeam*)((UIntPtr)(&formInTeam)));
					if (b != 11)
					{
						num = 67;
						break;
					}
					goto IL_0afa;
				case 23:
					value.Position = position;
					goto IL_0422;
				case 68:
					value = new CharacterInTeamStatusChangeNode();
					num = (MemoryPackSerializer.release ? 29 : 93);
					break;
				case 85:
					value.TipsOn = tipsOn;
					goto IL_0725;
				case 2:
					value.TextID = textID;
					goto IL_0ecb;
				case 63:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 49;
						break;
					}
					goto IL_0afa;
				case 8:
					if (10 <= b)
					{
						num = 18;
						break;
					}
					goto IL_093f;
				case 87:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					cmdNodeID = value.CmdNodeID;
					exclusionGroup = value.ExclusionGroup;
					position = value.Position;
					characterIP = value.CharacterIP;
					formInTeam = value.FormInTeam;
					tipsOn = value.TipsOn;
					textID = value.TextID;
					num2 = value.nodeIndex;
					goto IL_02ec;
				case 21:
					value._UID = uID;
					goto IL_07c0;
				case 39:
					b2 = (byte)num3;
					num = ((b != b2) ? 53 : 26);
					break;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&tipsOn)));
					if (b != (12))
					{
						num = 20;
						break;
					}
					goto IL_0afa;
				case 88:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&characterIP)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 70;
						break;
					}
					goto IL_0afa;
				case 48:
					value._grouptag = grouptag;
					goto IL_01cd;
				case 75:
					if (9 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0b44;
				case 90:
					if (3 <= b)
					{
						num = 16;
						break;
					}
					goto IL_10f7;
				case 10:
					if (value == null)
					{
						goto IL_0644;
					}
					goto IL_0e3e;
				case 72:
					if (2 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0be9;
				case 14:
					if (11 <= b)
					{
						num = 66;
						break;
					}
					goto IL_0569;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&cmdNodeID)));
					if (b != 7)
					{
						num = 11;
						break;
					}
					goto IL_0afa;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&textID)));
					if (b != 13)
					{
						num = 6;
						break;
					}
					goto IL_0afa;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&textID)));
					if (b != 13)
					{
						num = 79;
						break;
					}
					goto IL_0afa;
				case 80:
					{
						if (8 <= b)
						{
							num = 22;
							break;
						}
						goto IL_02e0;
					}
					IL_0a9c:
					num = 57;
					break;
					IL_0225:
					num = 14;
					break;
					IL_0725:
					num = 65;
					break;
					IL_0bdd:
					num = 77;
					break;
					IL_0518:
					num = 92;
					break;
					IL_02e0:
					num = 71;
					break;
					IL_01cd:
					num = 64;
					break;
					IL_0644:
					num = 68;
					break;
					IL_093f:
					num = 61;
					break;
					IL_0be9:
					num = 47;
					break;
					IL_0422:
					num = 8;
					break;
					IL_07f4:
					num = 80;
					break;
					IL_10f7:
					num = 78;
					break;
					IL_0ecb:
					num = 36;
					break;
					IL_0303:
					num = 73;
					break;
					IL_07c0:
					num = 72;
					break;
					IL_0bd1:
					num = 90;
					break;
					IL_0569:
					num = 12;
					break;
					IL_0b1c:
					num = 91;
					break;
					IL_03ee:
					num = 97;
					break;
					IL_05f0:
					num = 17;
					break;
					IL_0a45:
					num = 75;
					break;
					IL_0e3e:
					num = 82;
					break;
					IL_0afa:
					num = 10;
					break;
					IL_1149:
					num = 56;
					break;
					IL_0b44:
					num = 30;
					break;
					IL_1031:
					num = 13;
					break;
					IL_0e4a:
					num = 41;
					break;
					IL_02ec:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 37 : 76);
						break;
					}
					goto IL_0afa;
					IL_109f:
					num = 74;
					break;
					IL_1171:
					num3 = num4;
					num = 39;
					break;
				}
			}
		}
	}
}
