namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("状态改变", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/ServersCmd")]
	[Color("3a8c21", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class StateChangeNode : StoryCmdNodeBase, IStoryServersCmdNode, IStoryWithTipsNode, IMemoryPackable<StateChangeNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class StateChangeNodeFormatter : MemoryPackFormatter<StateChangeNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StateChangeNode value)
			{
				StateChangeNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref StateChangeNode value)
			{
				StateChangeNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("Mate0")]
		[Game.Base.UniScript.CanvasCore.Design.Name("队员(pos)", 0)]
		[MemoryPackOrder(1)]
		public ETeamMate Mate0;

		[fsSerializeAs("Mate0IP")]
		[Game.Base.UniScript.CanvasCore.Design.Name("队员(IP)", 0)]
		[MemoryPackOrder(2)]
		public IPCharacterEnum Mate0IP;

		[fsSerializeAs("StateID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("状态", 0)]
		[MemoryPackOrder(3)]
		public int StateID;

		[fsSerializeAs("IsAdd")]
		[Game.Base.UniScript.CanvasCore.Design.Name("增加状态", 0)]
		[MemoryPackOrder(4)]
		public bool IsAdd;

		[fsSerializeAs("TipsOn")]
		[Game.Base.UniScript.CanvasCore.Design.Name("UI提示", 0)]
		[MemoryPackOrder(5)]
		public bool TipsOn;

		[fsSerializeAs("TextID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("提示文本", 0)]
		[MemoryPackOrder(6)]
		[PreViewTextIDField]
		public int TextID = 1992277329 ^ 0x76BB288F;

		private const int CmdID = 3;

		public override StoryServersCmdData GetCmdData()
		{
			int num = 3;
			StoryServersCmdData storyServersCmdData3 = default;
			List<object> list3 = default;
			StoryServersCmdData storyServersCmdData = default;
			List<object> list = default;
			int num2 = default;
			while (true)
			{
				StoryServersCmdData storyServersCmdData2;
				List<object> list2;
				int num3;
				switch (num)
				{
				case 1:
					storyServersCmdData2 = storyServersCmdData3;
					list2 = list3;
					num3 = 1;
					goto IL_00c9;
				case 2:
					storyServersCmdData2 = storyServersCmdData3;
					list2 = list3;
					num3 = 0;
					goto IL_00c9;
				case 0:
					{
						StoryServersCmdData result = storyServersCmdData;
						list.Add(num2);
						return result;
					}
					IL_00c9:
					num2 = num3;
					list = list2;
					storyServersCmdData = storyServersCmdData2;
					num = 0;
					continue;
				}
				StoryServersCmdData storyServersCmdData4 = new StoryServersCmdData(CmdNodeID, ExclusionGroup, 3)
				{
					args = 
					{
						(object)Mate0,
						(object)Mate0IP,
						(object)StateID
					}
				};
				List<object> args = storyServersCmdData4.args;
				if (!IsAdd)
				{
					list3 = args;
					storyServersCmdData3 = storyServersCmdData4;
					num = 2;
				}
				else
				{
					list3 = args;
					storyServersCmdData3 = storyServersCmdData4;
					num = 1;
				}
			}
		}

		public void GetTipsStateID(List<int> tipsStateID)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!TipsOn)
					{
						return;
					}
					break;
				case 0:
					tipsStateID.Add(StateID);
					return;
				}
				num = 0;
			}
		}

		public void CollectTipsData(List<IStoryTipsData> tipsDatas)
		{
			tipsDatas.Add(new StateChangeTips
			{
				CharacterIP = NodeUtils.GetActuallyIP((ETeamMate)((int)Mate0), (IPCharacterEnum)((int)Mate0IP)),
				StateID = StateID,
				IsAdd = IsAdd
			});
		}

		static StateChangeNode()
		{
			StateChangeNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1011_default;
			__obf_state_1011_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IPCharacterEnum>)(new UnmanagedFormatter<IPCharacterEnum>()));
				return;
			__obf_state_1011_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ETeamMate>)(new UnmanagedFormatter<ETeamMate>()));
				goto IL_0092;
			__obf_state_1011_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<StateChangeNode>)(new StateChangeNodeFormatter()));
				goto IL_0143;
			__obf_state_1011_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<StateChangeNode[]>)(new ArrayFormatter<StateChangeNode>()));
				goto IL_0039;
			__obf_state_1011_2:
				if (!MemoryPackFormatterProvider.IsRegistered<IPCharacterEnum>())
				{
					goto __obf_state_1011_0;
				}
				return;
			__obf_state_1011_8:
				if (!MemoryPackFormatterProvider.IsRegistered<StateChangeNode[]>())
				{
					goto __obf_state_1011_9;
				}
				goto IL_0039;
			__obf_state_1011_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0076;
			__obf_state_1011_default:
				if (!MemoryPackFormatterProvider.IsRegistered<StateChangeNode>())
				{
					goto __obf_state_1011_1;
				}
				goto IL_0143;
			__obf_state_1011_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1011_7;
				}
				goto IL_0076;
			__obf_state_1011_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<ETeamMate>())
					{
						goto __obf_state_1011_6;
					}
					goto IL_0092;
				}
			IL_0143:
				goto __obf_state_1011_8;
			IL_0076:
				goto __obf_state_1011_4;
			IL_0092:
				goto __obf_state_1011_2;
			IL_0039:
				goto __obf_state_1011_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StateChangeNode? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value.CmdNodeID, in value.ExclusionGroup, in value.Mate0, in value.Mate0IP, in value.StateID, in value.IsAdd, in value.TipsOn, in value.TextID, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref StateChangeNode? value)
		{
			int num = 103;
			byte b2 = default;
			bool isAdd = default;
			IPCharacterEnum mate0IP = default;
			int exclusionGroup = default;
			bool tipsOn = default;
			int textID = default;
			ETeamMate mate = default;
			int iD = default;
			byte b = default;
			int num4 = default;
			int stateID = default;
			int cmdNodeID = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			Dictionary<string, object> inputPortValues = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 39:
					if (2 <= b2)
					{
						num = 20;
						break;
					}
					goto IL_096a;
				case 90:
					if (5 <= b2)
					{
						num = 59;
						break;
					}
					goto IL_0445;
				case 89:
					if (3 <= b2)
					{
						num = 47;
						break;
					}
					goto IL_0ae3;
				case 43:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 65;
						break;
					}
					goto IL_038a;
				case 88:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 37;
						break;
					}
					goto IL_038a;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isAdd)));
					if (b2 != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 53;
						break;
					}
					goto IL_038a;
				case 25:
					value.Mate0IP = mate0IP;
					goto IL_06c3;
				case 22:
					value = null;
					return;
				case 15:
					if (value != null)
					{
						goto IL_02b3;
					}
					goto IL_0aef;
				case 29:
					value._tag = text2;
					goto IL_01c7;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&exclusionGroup)));
					if (b2 != 8)
					{
						num = 19;
						break;
					}
					goto IL_038a;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isAdd)));
					if (b2 != (12))
					{
						num = 31;
						break;
					}
					goto IL_038a;
				case 98:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 55;
						break;
					}
					goto IL_038a;
				case 76:
					value._UID = uID;
					goto IL_0a9c;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&tipsOn)));
					if (b2 != 13)
					{
						num = 30;
						break;
					}
					goto IL_038a;
				case 56:
					if (9 <= b2)
					{
						num = 51;
						break;
					}
					goto IL_0b6c;
				case 58:
					value.ExclusionGroup = exclusionGroup;
					goto IL_0352;
				case 45:
					value.TextID = textID;
					goto IL_0d32;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = ((!MemoryPackSerializer.release) ? 26 : 24);
					}
					else
					{
						num = 22;
					}
					break;
				case 26:
					num3 = 0x7FE0CA88 ^ 2145438343;
					goto IL_12b1;
				case 27:
					if ((1) <= b2)
					{
						num = 76;
						break;
					}
					goto IL_0a9c;
				case 0:
					value.TextID = textID;
					goto IL_020f;
				case 83:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&mate0IP)));
					if (b2 != 10)
					{
						num = 92;
						break;
					}
					goto IL_038a;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ETeamMate>(out *(ETeamMate*)((UIntPtr)(&mate)));
					if (b2 != 9)
					{
						num = 83;
						break;
					}
					goto IL_038a;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&textID)));
					if (b2 != 14)
					{
						num = 61;
						break;
					}
					goto IL_038a;
				case 1:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b2)
					{
						num = 32;
						break;
					}
					goto IL_0233;
				case 49:
					value.TipsOn = tipsOn;
					goto IL_03cc;
				case 37:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 3)
					{
						num = 98;
						break;
					}
					goto IL_038a;
				case 59:
					value._ID = iD;
					goto IL_0445;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b2 != 5)
					{
						num = 54;
						break;
					}
					goto IL_038a;
				case 102:
					if (3 <= b2)
					{
						num = 17;
						break;
					}
					goto IL_0b3b;
				case 13:
					if ((12) <= b2)
					{
						num = 91;
						break;
					}
					goto IL_0ad7;
				case 6:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b2)
					{
						num = 99;
						break;
					}
					goto IL_113c;
				case 32:
					value._tag = text2;
					goto IL_0233;
				case 33:
					b = (byte)num4;
					num = ((b2 == b) ? 74 : 52);
					break;
				case 99:
					value.StateID = stateID;
					goto IL_113c;
				case 78:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&cmdNodeID)));
					if (b2 != 7)
					{
						num = 42;
						break;
					}
					goto IL_038a;
				case 82:
					value.nodeIndex = num2;
					return;
				case 48:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 88;
						break;
					}
					goto IL_038a;
				case 7:
					value.ExclusionGroup = exclusionGroup;
					goto IL_0bb7;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ETeamMate>(out *(ETeamMate*)((UIntPtr)(&mate)));
					if (b2 != 9)
					{
						num = 60;
						break;
					}
					goto IL_038a;
				case 41:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b2)
					{
						num = 104;
						break;
					}
					goto IL_060e;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 0x7FE0CA88 ^ 2145438343;
					goto IL_038a;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b2 != ExprUtility.Xor((2145438344), (2145438343)))
					{
					}
					goto IL_038a;
				case 50:
					value._ID = iD;
					goto IL_021b;
				case 10:
					if (14 <= b2)
					{
						num = 45;
						break;
					}
					goto IL_0d32;
				case 91:
					value.IsAdd = isAdd;
					goto IL_0ad7;
				case 64:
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
					stateID = value.StateID;
					isAdd = value.IsAdd;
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
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&stateID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isAdd)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&tipsOn)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&textID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_02b3;
				case 81:
					if (6 <= b2)
					{
						num = 84;
						break;
					}
					goto IL_0eb9;
				case 67:
					value._UID = uID;
					goto IL_118c;
				case 100:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 67;
						break;
					}
					goto IL_118c;
				case 70:
					value.nodeIndex = num2;
					return;
				case 40:
					if (10 <= b2)
					{
						num = 69;
						break;
					}
					goto IL_0b08;
				case 104:
					value.StateID = stateID;
					goto IL_060e;
				case 73:
					value = new StateChangeNode();
					num = (MemoryPackSerializer.release ? 27 : 100);
					break;
				case 68:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&cmdNodeID)));
					if (b2 != 7)
					{
						num = 5;
						break;
					}
					goto IL_038a;
				case 36:
					value.TipsOn = tipsOn;
					goto IL_0451;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&exclusionGroup)));
					if (b2 != 8)
					{
						num = 16;
						break;
					}
					goto IL_038a;
				case 79:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b2 != 6)
					{
						num = 78;
						break;
					}
					goto IL_038a;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&textID)));
					if (b2 != 14)
					{
						num = 66;
						break;
					}
					goto IL_038a;
				case 52:
					num = ((b2 <= b) ? 86 : 72);
					break;
				case 85:
					if (9 <= b2)
					{
						num = 63;
						break;
					}
					goto IL_10a8;
				case 57:
					if (13 <= b2)
					{
						num = 49;
						break;
					}
					goto IL_03cc;
				case 38:
					if (14 <= b2)
					{
						num = 0;
						break;
					}
					goto IL_020f;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&tipsOn)));
					if (b2 != 13)
					{
						num = 44;
						break;
					}
					goto IL_038a;
				case 62:
					if (6 <= b2)
					{
						num = 3;
						break;
					}
					goto IL_0d99;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&stateID)));
					if (b2 != 11)
					{
						num = 2;
						break;
					}
					goto IL_038a;
				case 86:
					num = ((value == null) ? 96 : 28);
					break;
				case 51:
					value.Mate0 = mate;
					goto IL_0b6c;
				case 23:
					value.CmdNodeID = cmdNodeID;
					goto IL_0c1a;
				case 35:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, ETeamMate, IPCharacterEnum, int, bool, bool, int, int>(out *(int*)((UIntPtr)(&cmdNodeID)), out *(int*)((UIntPtr)(&exclusionGroup)), out *(ETeamMate*)((UIntPtr)(&mate)), out *(IPCharacterEnum*)((UIntPtr)(&mate0IP)), out *(int*)((UIntPtr)(&stateID)), out *(bool*)((UIntPtr)(&isAdd)), out *(bool*)((UIntPtr)(&tipsOn)), out *(int*)((UIntPtr)(&textID)), out *(int*)((UIntPtr)(&num2)));
					goto IL_0aef;
				case 21:
					value.IsAdd = isAdd;
					goto IL_0d8d;
				case 71:
					if (8 <= b2)
					{
						num = 7;
						break;
					}
					goto IL_0bb7;
				case 20:
					value._name = text;
					goto IL_096a;
				case 87:
					if ((12) <= b2)
					{
						num = 21;
						break;
					}
					goto IL_0d8d;
				case 65:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 4)
					{
						num = 8;
						break;
					}
					goto IL_038a;
				case 46:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != 2)
					{
						num = 43;
						break;
					}
					goto IL_038a;
				case 24:
					num3 = 0x7FE0CA88 ^ 2145438343;
					goto IL_12b1;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b2 != 6)
					{
						num = 68;
						break;
					}
					goto IL_038a;
				case 74:
					num = ((value != null) ? 64 : 35);
					break;
				case 12:
					if (2 <= b2)
					{
						num = 80;
						break;
					}
					goto IL_037e;
				case 4:
					if ((0x7FE0CA88 ^ 2145438343) <= b2)
					{
						num = 70;
						break;
					}
					return;
				case 63:
					value.Mate0 = mate;
					goto IL_10a8;
				case 75:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b2 != (1))
					{
						num = 46;
						break;
					}
					goto IL_038a;
				case 84:
					value._inputPortValues = inputPortValues;
					goto IL_0eb9;
				case 17:
					value._grouptag = grouptag;
					goto IL_0b3b;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b2 != 5)
					{
						num = 79;
						break;
					}
					goto IL_038a;
				case 96:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					cmdNodeID = 0;
					exclusionGroup = 0;
					mate = (ETeamMate)(0);
					mate0IP = (IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0));
					stateID = ExprUtility.Multiply((-1691519837), (0));
					isAdd = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					tipsOn = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					textID = 0;
					num2 = 0;
					goto IL_0b30;
				case 69:
					value.Mate0IP = mate0IP;
					goto IL_0b08;
				case 92:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&stateID)));
					if (b2 != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 14;
						break;
					}
					goto IL_038a;
				case 28:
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
					stateID = value.StateID;
					isAdd = value.IsAdd;
					tipsOn = value.TipsOn;
					textID = value.TextID;
					num2 = value.nodeIndex;
					goto IL_0b30;
				case 105:
					if (7 <= b2)
					{
						num = 9;
						break;
					}
					goto IL_0a02;
				case 95:
					if (13 <= b2)
					{
						num = 36;
						break;
					}
					goto IL_0451;
				case 94:
					if (7 <= b2)
					{
						num = 23;
						break;
					}
					goto IL_0c1a;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&mate0IP)));
					if (b2 != 10)
					{
						num = 34;
						break;
					}
					goto IL_038a;
				case 97:
					if (5 <= b2)
					{
						num = 50;
						break;
					}
					goto IL_021b;
				case 93:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b2)
					{
						num = 29;
						break;
					}
					goto IL_01c7;
				case 9:
					value.CmdNodeID = cmdNodeID;
					goto IL_0a02;
				case 11:
					if (8 <= b2)
					{
						num = 58;
						break;
					}
					goto IL_0352;
				case 77:
					if (10 <= b2)
					{
						num = 25;
						break;
					}
					goto IL_06c3;
				case 101:
					if ((0x7FE0CA88 ^ 2145438343) <= b2)
					{
						num = 82;
						break;
					}
					return;
				case 3:
					value._inputPortValues = inputPortValues;
					goto IL_0d99;
				case 47:
					value._grouptag = grouptag;
					goto IL_0ae3;
				case 18:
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
					value.StateID = stateID;
					value.IsAdd = isAdd;
					value.TipsOn = tipsOn;
					value.TextID = textID;
					value.nodeIndex = num2;
					return;
				case 80:
					value._name = text;
					goto IL_037e;
				case 72:
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(StateChangeNode)), ((b)), ((b2)));
						return;
					}
					IL_113c:
					num = 13;
					break;
					IL_0ad7:
					num = 57;
					break;
					IL_01c7:
					num = 90;
					break;
					IL_0b3b:
					num = 93;
					break;
					IL_0a02:
					num = 11;
					break;
					IL_0b30:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 75 : 48);
						break;
					}
					goto IL_038a;
					IL_02b3:
					num = 18;
					break;
					IL_03cc:
					num = 10;
					break;
					IL_0aef:
					num = 73;
					break;
					IL_0233:
					num = 97;
					break;
					IL_037e:
					num = 102;
					break;
					IL_06c3:
					num = 41;
					break;
					IL_0d8d:
					num = 95;
					break;
					IL_0c1a:
					num = 71;
					break;
					IL_020f:
					num = 4;
					break;
					IL_0d99:
					num = 105;
					break;
					IL_12b1:
					num4 = num3;
					num = 33;
					break;
					IL_10a8:
					num = 40;
					break;
					IL_096a:
					num = 89;
					break;
					IL_0d32:
					num = 101;
					break;
					IL_0451:
					num = 38;
					break;
					IL_0352:
					num = 56;
					break;
					IL_0445:
					num = 62;
					break;
					IL_0b6c:
					num = 77;
					break;
					IL_0b08:
					num = 6;
					break;
					IL_118c:
					num = 39;
					break;
					IL_038a:
					num = 15;
					break;
					IL_0eb9:
					num = 94;
					break;
					IL_021b:
					num = 81;
					break;
					IL_0a9c:
					num = 12;
					break;
					IL_060e:
					num = 87;
					break;
					IL_0bb7:
					num = 85;
					break;
					IL_0ae3:
					num = 1;
					break;
				}
			}
		}
	}
}
