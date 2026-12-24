namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("修改好感度", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/ServersCmd")]
	[Color("3a8c21", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class FavoChangeNode : StoryCmdNodeBase, IStoryServersCmdNode, IStoryWithTipsNode, IMemoryPackable<FavoChangeNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class FavoChangeNodeFormatter : MemoryPackFormatter<FavoChangeNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FavoChangeNode value)
			{
				FavoChangeNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref FavoChangeNode value)
			{
				FavoChangeNode.Deserialize(ref reader, ref value);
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
		public ETeamMateWithPlayer Mate1;

		[fsSerializeAs("Mate1IP")]
		[Game.Base.UniScript.CanvasCore.Design.Name("队员2(IP)", 0)]
		[MemoryPackOrder(4)]
		public IPCharacterEnum Mate1IP;

		[fsSerializeAs("Change")]
		[Game.Base.UniScript.CanvasCore.Design.Name("变化值", 0)]
		[MemoryPackOrder(5)]
		public int Change;

		[fsSerializeAs("TipsOn")]
		[Game.Base.UniScript.CanvasCore.Design.Name("UI提示", 0)]
		[MemoryPackOrder(6)]
		public bool TipsOn;

		[fsSerializeAs("TextID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("提示文本", 0)]
		[MemoryPackOrder(7)]
		[PreViewTextIDField]
		public int TextID;

		private const int CmdID = 2;

		public override StoryServersCmdData GetCmdData()
		{
			return new StoryServersCmdData(CmdNodeID, ExclusionGroup, 2)
			{
				args = 
				{
					(object)Mate0,
					(object)Mate0IP,
					(object)Mate1,
					(object)Mate1IP,
					(object)Change
				}
			};
		}

		public void CollectTipsData(List<IStoryTipsData> tipsDatas)
		{
			tipsDatas.Add(new FavoChangeTips
			{
				CharacterIP1 = NodeUtils.GetActuallyIP((ETeamMate)((int)Mate0), (IPCharacterEnum)((int)Mate0IP)),
				CharacterIP2 = NodeUtils.GetActuallyIP((ETeamMateWithPlayer)((int)Mate1), (IPCharacterEnum)((int)Mate1IP)),
				Change = Change
			});
		}

		static FavoChangeNode()
		{
			FavoChangeNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_963_default;
			__obf_state_963_default:
				if (!MemoryPackFormatterProvider.IsRegistered<FavoChangeNode>())
				{
					goto __obf_state_963_10;
				}
				goto IL_00f1;
			__obf_state_963_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IPCharacterEnum>)(new UnmanagedFormatter<IPCharacterEnum>()));
				goto IL_00d8;
			__obf_state_963_10:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FavoChangeNode>)(new FavoChangeNodeFormatter()));
				goto IL_00f1;
			__obf_state_963_9:
				if (!MemoryPackFormatterProvider.IsRegistered<ETeamMateWithPlayer>())
				{
					goto __obf_state_963_11;
				}
				return;
			__obf_state_963_11:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ETeamMateWithPlayer>)(new UnmanagedFormatter<ETeamMateWithPlayer>()));
				return;
			__obf_state_963_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ETeamMate>)(new UnmanagedFormatter<ETeamMate>()));
				goto IL_0089;
			__obf_state_963_2:
				if (!MemoryPackFormatterProvider.IsRegistered<ETeamMate>())
				{
					goto __obf_state_963_5;
				}
				goto IL_0089;
			__obf_state_963_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<FavoChangeNode[]>)(new ArrayFormatter<FavoChangeNode>()));
				goto IL_014d;
			__obf_state_963_7:
				if (!MemoryPackFormatterProvider.IsRegistered<FavoChangeNode[]>())
				{
					goto __obf_state_963_8;
				}
				goto IL_014d;
			__obf_state_963_0:
				if (!MemoryPackFormatterProvider.IsRegistered<IPCharacterEnum>())
				{
					goto __obf_state_963_4;
				}
				goto IL_00d8;
			__obf_state_963_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_963_6;
				}
				goto IL_012c;
			__obf_state_963_6:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					goto IL_012c;
				}
			IL_012c:
				goto __obf_state_963_2;
			IL_00d8:
				goto __obf_state_963_9;
			IL_014d:
				goto __obf_state_963_3;
			IL_0089:
				goto __obf_state_963_0;
			IL_00f1:
				goto __obf_state_963_7;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref FavoChangeNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 16 : 16);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.CmdNodeID, in value.ExclusionGroup, in value.Mate0, in value.Mate0IP, in value.Mate1, in value.Mate1IP, in value.Change, in value.TipsOn, in value.TextID, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref FavoChangeNode? value)
		{
			int num = 87;
			int num2 = default;
			ETeamMateWithPlayer mate2 = default;
			byte b = default;
			int change = default;
			int cmdNodeID = default;
			int num3 = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			IPCharacterEnum mate0IP = default;
			int iD = default;
			int exclusionGroup = default;
			ETeamMate mate = default;
			IPCharacterEnum mate1IP = default;
			bool tipsOn = default;
			int textID = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 86:
					value.nodeIndex = num2;
					return;
				case 6:
					value.Mate1 = mate2;
					goto IL_0a15;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 16)
					{
					}
					goto IL_07bf;
				case 81:
					num = ((value == null) ? 47 : 102);
					break;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&change)));
					if (b != 13)
					{
						num = 55;
						break;
					}
					goto IL_07bf;
				case 35:
					if (6 <= b)
					{
						num = 22;
						break;
					}
					goto IL_10b7;
				case 109:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ETeamMateWithPlayer>(out *(ETeamMateWithPlayer*)((UIntPtr)(&mate2)));
					if (b != 11)
					{
						num = 9;
						break;
					}
					goto IL_07bf;
				case 103:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&cmdNodeID)));
					if (b != 7)
					{
						num = 90;
						break;
					}
					goto IL_07bf;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 16 : 16);
						num = 54;
					}
					else
					{
						num = 107;
					}
					break;
				case 39:
					value = new FavoChangeNode();
					num = ((!MemoryPackSerializer.release) ? 44 : 5);
					break;
				case 96:
					value._inputPortValues = inputPortValues;
					goto IL_0617;
				case 92:
					num = ((b > b2) ? 93 : 81);
					break;
				case 69:
					if (7 <= b)
					{
						num = 59;
						break;
					}
					goto IL_0ace;
				case 98:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&mate0IP)));
					if (b != 10)
					{
						num = 76;
						break;
					}
					goto IL_07bf;
				case 22:
					value._inputPortValues = inputPortValues;
					goto IL_10b7;
				case 47:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					cmdNodeID = 0;
					exclusionGroup = 0;
					mate = (ETeamMate)ExprUtility.Multiply((-1691519837), (0));
					mate0IP = (IPCharacterEnum)(0);
					mate2 = (ETeamMateWithPlayer)(0);
					mate1IP = (IPCharacterEnum)(0);
					change = 0;
					tipsOn = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					textID = 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0c22;
				case 26:
					if (5 <= b)
					{
						num = 99;
						break;
					}
					goto IL_087d;
				case 4:
					value.Mate1 = mate2;
					goto IL_1341;
				case 49:
					value.Mate1IP = mate1IP;
					goto IL_0a32;
				case 5:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 91;
						break;
					}
					goto IL_0691;
				case 44:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 27;
						break;
					}
					goto IL_0723;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&exclusionGroup)));
					if (b != 8)
					{
						num = 95;
						break;
					}
					goto IL_07bf;
				case 54:
					b2 = (byte)num3;
					num = ((b == b2) ? 85 : 92);
					break;
				case 62:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 13;
						break;
					}
					goto IL_0ada;
				case 51:
					value.Mate1IP = mate1IP;
					goto IL_0b0a;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 101;
						break;
					}
					goto IL_07bf;
				case 68:
					value.TextID = textID;
					goto IL_0be4;
				case 32:
					if (11 <= b)
					{
						num = 6;
						break;
					}
					goto IL_0a15;
				case 63:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&change)));
					if (b != 13)
					{
						num = 25;
						break;
					}
					goto IL_07bf;
				case 16:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 37;
						break;
					}
					goto IL_07bf;
				case 73:
					value.Mate0 = mate;
					goto IL_0f66;
				case 45:
					if ((12) <= b)
					{
						num = 49;
						break;
					}
					goto IL_0a32;
				case 57:
					if (9 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0cac;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&mate1IP)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 0;
						break;
					}
					goto IL_07bf;
				case 65:
					value.Change = change;
					goto IL_0b7e;
				case 90:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&exclusionGroup)));
					if (b != 8)
					{
						num = 104;
						break;
					}
					goto IL_07bf;
				case 40:
					if (10 <= b)
					{
						num = 78;
						break;
					}
					goto IL_0ef5;
				case 67:
					value._name = text;
					goto IL_0f25;
				case 1:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 15;
						break;
					}
					goto IL_07bf;
				case 7:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 89;
						break;
					}
					goto IL_034c;
				case 72:
					value.TextID = textID;
					goto IL_09e1;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 30;
						break;
					}
					goto IL_07bf;
				case 48:
					if (16 <= b)
					{
						num = 31;
						break;
					}
					return;
				case 46:
					if (ExprUtility.Xor((2145438344), (2145438343)) <= b)
					{
						num = 72;
						break;
					}
					goto IL_09e1;
				case 93:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(FavoChangeNode)), ((b2)), ((b)));
					return;
				case 2:
					if ((12) <= b)
					{
						num = 51;
						break;
					}
					goto IL_0b0a;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&tipsOn)));
					if (b != 14)
					{
						num = 18;
						break;
					}
					goto IL_07bf;
				case 74:
					if (4 <= b)
					{
						num = 82;
						break;
					}
					goto IL_0f01;
				case 78:
					value.Mate0IP = mate0IP;
					goto IL_0ef5;
				case 106:
					if (5 <= b)
					{
						num = 29;
						break;
					}
					goto IL_02c4;
				case 13:
					value.TipsOn = tipsOn;
					goto IL_0ada;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&textID)));
					if (b != ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 23;
						break;
					}
					goto IL_07bf;
				case 15:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 70;
						break;
					}
					goto IL_07bf;
				case 36:
					value.CmdNodeID = cmdNodeID;
					goto IL_07cb;
				case 12:
					if (16 <= b)
					{
						num = 86;
						break;
					}
					return;
				case 56:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_07bf;
				case 3:
					if (9 <= b)
					{
						num = 73;
						break;
					}
					goto IL_0f66;
				case 20:
					value._name = text;
					goto IL_02e6;
				case 76:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ETeamMateWithPlayer>(out *(ETeamMateWithPlayer*)((UIntPtr)(&mate2)));
					if (b != 11)
					{
						num = 19;
						break;
					}
					goto IL_07bf;
				case 70:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 80;
						break;
					}
					goto IL_07bf;
				case 94:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_02e6;
				case 29:
					value._ID = iD;
					goto IL_02c4;
				case 85:
					num = ((value == null) ? 105 : 14);
					break;
				case 53:
					if (7 <= b)
					{
						num = 36;
						break;
					}
					goto IL_07cb;
				case 91:
					value._UID = uID;
					goto IL_0691;
				case 24:
					if (11 <= b)
					{
						num = 4;
						break;
					}
					goto IL_1341;
				case 107:
					value = null;
					return;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&tipsOn)));
					if (b != 14)
					{
						num = 21;
						break;
					}
					goto IL_07bf;
				case 64:
					value.ExclusionGroup = exclusionGroup;
					goto IL_063f;
				case 61:
					value.Change = change;
					goto IL_0ae6;
				case 59:
					value.CmdNodeID = cmdNodeID;
					goto IL_0ace;
				case 82:
					value._tag = text2;
					goto IL_0f01;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 16;
					goto IL_07bf;
				case 52:
					if (value == null)
					{
						goto IL_05e9;
					}
					goto IL_1335;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&textID)));
					if (b != ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 43;
						break;
					}
					goto IL_07bf;
				case 100:
					value.TipsOn = tipsOn;
					goto IL_08ef;
				case 77:
					if (2 <= b)
					{
						num = 67;
						break;
					}
					goto IL_0f25;
				case 104:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ETeamMate>(out *(ETeamMate*)((UIntPtr)(&mate)));
					if (b != 9)
					{
						num = 98;
						break;
					}
					goto IL_07bf;
				case 27:
					value._UID = uID;
					goto IL_0723;
				case 101:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&cmdNodeID)));
					if (b != 7)
					{
						num = 33;
						break;
					}
					goto IL_07bf;
				case 84:
					if (14 <= b)
					{
						num = 100;
						break;
					}
					goto IL_08ef;
				case 108:
					if (6 <= b)
					{
						num = 96;
						break;
					}
					goto IL_0617;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&mate0IP)));
					if (b != 10)
					{
						num = 109;
						break;
					}
					goto IL_07bf;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&mate1IP)));
					if (b != (12))
					{
						num = 63;
						break;
					}
					goto IL_07bf;
				case 79:
					if (3 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0c73;
				case 102:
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
					change = value.Change;
					tipsOn = value.TipsOn;
					textID = value.TextID;
					num2 = value.nodeIndex;
					goto IL_0c22;
				case 11:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 56;
						break;
					}
					goto IL_07bf;
				case 80:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 42;
						break;
					}
					goto IL_07bf;
				case 71:
					value.Mate0IP = mate0IP;
					goto IL_0a21;
				case 88:
					if (13 <= b)
					{
						num = 61;
						break;
					}
					goto IL_0ae6;
				case 41:
					if (ExprUtility.Xor((2145438344), (2145438343)) <= b)
					{
						num = 68;
						break;
					}
					goto IL_0be4;
				case 97:
					if (10 <= b)
					{
						num = 71;
						break;
					}
					goto IL_0a21;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 66;
						break;
					}
					goto IL_07bf;
				case 17:
					value._grouptag = grouptag;
					goto IL_0c73;
				case 34:
					if (8 <= b)
					{
						num = 60;
						break;
					}
					goto IL_0685;
				case 28:
					if (13 <= b)
					{
						num = 65;
						break;
					}
					goto IL_0b7e;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 103;
						break;
					}
					goto IL_07bf;
				case 31:
					value.nodeIndex = num2;
					return;
				case 58:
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
					value.Change = change;
					value.TipsOn = tipsOn;
					value.TextID = textID;
					value.nodeIndex = num2;
					return;
				case 83:
					if (3 <= b)
					{
						num = 50;
						break;
					}
					goto IL_01e5;
				case 14:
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
					change = value.Change;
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
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ETeamMateWithPlayer>(out *(ETeamMateWithPlayer*)((UIntPtr)(&mate2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<IPCharacterEnum>(out *(IPCharacterEnum*)((UIntPtr)(&mate1IP)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&change)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&tipsOn)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&textID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_1335;
				case 89:
					value._tag = text2;
					goto IL_034c;
				case 75:
					if (8 <= b)
					{
						num = 64;
						break;
					}
					goto IL_063f;
				case 8:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 16;
						break;
					}
					goto IL_07bf;
				case 105:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, ETeamMate, IPCharacterEnum, ETeamMateWithPlayer, IPCharacterEnum, int, bool, int, int>(out *(int*)((UIntPtr)(&cmdNodeID)), out *(int*)((UIntPtr)(&exclusionGroup)), out *(ETeamMate*)((UIntPtr)(&mate)), out *(IPCharacterEnum*)((UIntPtr)(&mate0IP)), out *(ETeamMateWithPlayer*)((UIntPtr)(&mate2)), out *(IPCharacterEnum*)((UIntPtr)(&mate1IP)), out *(int*)((UIntPtr)(&change)), out *(bool*)((UIntPtr)(&tipsOn)), out *(int*)((UIntPtr)(&textID)), out *(int*)((UIntPtr)(&num2)));
					goto IL_05e9;
				case 50:
					value._grouptag = grouptag;
					goto IL_01e5;
				case 99:
					value._ID = iD;
					goto IL_087d;
				case 95:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ETeamMate>(out *(ETeamMate*)((UIntPtr)(&mate)));
					if (b != 9)
					{
						num = 10;
						break;
					}
					goto IL_07bf;
				case 60:
					value.ExclusionGroup = exclusionGroup;
					goto IL_0685;
				case 38:
					{
						value.Mate0 = mate;
						goto IL_0cac;
					}
					IL_0cac:
					num = 97;
					break;
					IL_0ace:
					num = 34;
					break;
					IL_01e5:
					num = 7;
					break;
					IL_0f66:
					num = 40;
					break;
					IL_0685:
					num = 3;
					break;
					IL_0a21:
					num = 24;
					break;
					IL_0be4:
					num = 48;
					break;
					IL_0c73:
					num = 74;
					break;
					IL_0b0a:
					num = 88;
					break;
					IL_0617:
					num = 53;
					break;
					IL_0ada:
					num = 41;
					break;
					IL_08ef:
					num = 46;
					break;
					IL_1335:
					num = 58;
					break;
					IL_05e9:
					num = 39;
					break;
					IL_0ae6:
					num = 62;
					break;
					IL_063f:
					num = 57;
					break;
					IL_07bf:
					num = 52;
					break;
					IL_0723:
					num = 77;
					break;
					IL_10b7:
					num = 69;
					break;
					IL_02e6:
					num = 83;
					break;
					IL_0691:
					num = 94;
					break;
					IL_0a32:
					num = 28;
					break;
					IL_07cb:
					num = 75;
					break;
					IL_1341:
					num = 2;
					break;
					IL_02c4:
					num = 108;
					break;
					IL_0f01:
					num = 106;
					break;
					IL_087d:
					num = 35;
					break;
					IL_0c22:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 1 : 11);
						break;
					}
					goto IL_07bf;
					IL_0a15:
					num = 45;
					break;
					IL_09e1:
					num = 12;
					break;
					IL_034c:
					num = 26;
					break;
					IL_0f25:
					num = 79;
					break;
					IL_0ef5:
					num = 32;
					break;
					IL_0b7e:
					num = 84;
					break;
				}
			}
		}
	}
}
