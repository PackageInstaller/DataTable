namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("使用降压药", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/ServersCmd")]
	[Color("3a8c21", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class UseAssistNode : StoryCmdNodeBase, IStoryServersCmdNode, IStoryWithTipsNode, IMemoryPackable<UseAssistNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class UseAssistNodeFormatter : MemoryPackFormatter<UseAssistNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref UseAssistNode value)
			{
				UseAssistNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref UseAssistNode value)
			{
				UseAssistNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("CharactorSlot")]
		[Game.Base.UniScript.CanvasCore.Design.Name("队员位", 0)]
		[MemoryPackOrder(1)]
		public int Mate0;

		[fsSerializeAs("TipsOn")]
		[Game.Base.UniScript.CanvasCore.Design.Name("UI提示", 0)]
		[MemoryPackOrder(2)]
		public bool TipsOn;

		[fsSerializeAs("TextID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("提示文本", 0)]
		[MemoryPackOrder(3)]
		[PreViewTextIDField]
		public int TextID;

		private const int CmdID = 7;

		public override StoryServersCmdData GetCmdData()
		{
			return new StoryServersCmdData(CmdNodeID, ExclusionGroup, 7)
			{
				args = { (object)Mate0 }
			};
		}

		public void CollectTipsData(List<IStoryTipsData> tipsDatas)
		{
			tipsDatas.Add(new UseAssistTips
			{
				Mate = Mate0
			});
		}

		static UseAssistNode()
		{
			UseAssistNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1030_default;
			__obf_state_1030_default:
				if (!MemoryPackFormatterProvider.IsRegistered<UseAssistNode>())
				{
					goto __obf_state_1030_0;
				}
				goto IL_0065;
			__obf_state_1030_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<UseAssistNode>)(new UseAssistNodeFormatter()));
				goto IL_0065;
			__obf_state_1030_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_1030_1:
				if (!MemoryPackFormatterProvider.IsRegistered<UseAssistNode[]>())
				{
					goto __obf_state_1030_4;
				}
				goto IL_0044;
			__obf_state_1030_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<UseAssistNode[]>)(new ArrayFormatter<UseAssistNode>()));
				goto IL_0044;
			__obf_state_1030_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						goto __obf_state_1030_5;
					}
					return;
				}
			IL_0065:
				goto __obf_state_1030_1;
			IL_0044:
				goto __obf_state_1030_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref UseAssistNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (12) : (12));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.CmdNodeID, in value.ExclusionGroup, in value.Mate0, in value.TipsOn, in value.TextID, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref UseAssistNode? value)
		{
			int num = 31;
			byte b = default;
			int mate = default;
			int iD = default;
			bool tipsOn = default;
			int cmdNodeID = default;
			int exclusionGroup = default;
			int num2 = default;
			int textID = default;
			Dictionary<string, object> inputPortValues = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 84:
					num4 = ExprUtility.Xor((-2121671537), (-2121671549));
					goto IL_0f03;
				case 85:
					value = new UseAssistNode();
					num = (MemoryPackSerializer.release ? 38 : 14);
					break;
				case 52:
					num = ((value != null) ? 87 : 40);
					break;
				case 17:
					num = ((value == null) ? 19 : 62);
					break;
				case 4:
					value._grouptag = grouptag;
					goto IL_01ea;
				case 6:
					if (6 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0198;
				case 1:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0224;
				case 27:
					value._UID = uID;
					goto IL_0e51;
				case 46:
					value._tag = text2;
					goto IL_04fd;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&mate)));
					if (b != 9)
					{
						num = 80;
						break;
					}
					goto IL_03cb;
				case 32:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 51;
						break;
					}
					goto IL_03cb;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 73;
						break;
					}
					goto IL_03cb;
				case 60:
					if (6 <= b)
					{
						num = 49;
						break;
					}
					goto IL_01c6;
				case 65:
					if (7 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0834;
				case 80:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&tipsOn)));
					if (b != 10)
					{
						num = 28;
						break;
					}
					goto IL_03cb;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&mate)));
					if (b != 9)
					{
						num = 26;
						break;
					}
					goto IL_03cb;
				case 38:
					if ((1) <= b)
					{
						num = 27;
						break;
					}
					goto IL_0e51;
				case 5:
					value.CmdNodeID = cmdNodeID;
					goto IL_0834;
				case 25:
					value._ID = iD;
					goto IL_0a55;
				case 22:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 78;
						break;
					}
					goto IL_03cb;
				case 75:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&exclusionGroup)));
					if (b != 8)
					{
						num = 56;
						break;
					}
					goto IL_03cb;
				case 13:
					if (8 <= b)
					{
						num = 64;
						break;
					}
					goto IL_0870;
				case 71:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0345;
				case 39:
					num4 = 12;
					goto IL_0f03;
				case 7:
					value.nodeIndex = num2;
					return;
				case 72:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 9;
						break;
					}
					goto IL_03cb;
				case 42:
					if (2 <= b)
					{
						num = 83;
						break;
					}
					goto IL_024c;
				case 83:
					value._name = text;
					goto IL_024c;
				case 61:
					if (5 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0a55;
				case 10:
					if (11 <= b)
					{
						num = 57;
						break;
					}
					goto IL_0369;
				case 45:
					value.TextID = textID;
					goto IL_0173;
				case 50:
					value.nodeIndex = num2;
					return;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&cmdNodeID)));
					if (b != 7)
					{
						num = 75;
						break;
					}
					goto IL_03cb;
				case 59:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 34;
						break;
					}
					goto IL_03cb;
				case 19:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					cmdNodeID = ExprUtility.Multiply((-1691519837), (0));
					exclusionGroup = ExprUtility.Multiply((-1691519837), (0));
					mate = 0;
					tipsOn = (byte)(0) != 0;
					textID = 0;
					num2 = 0;
					goto IL_07ab;
				case 67:
					if (4 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0a87;
				case 78:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 72;
						break;
					}
					goto IL_03cb;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 44;
						break;
					}
					goto IL_03cb;
				case 12:
					value._inputPortValues = inputPortValues;
					goto IL_0198;
				case 54:
					value._tag = text2;
					goto IL_0a87;
				case 58:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_01ea;
				case 20:
					if (7 <= b)
					{
						num = 11;
						break;
					}
					goto IL_0ef7;
				case 48:
					if ((12) <= b)
					{
						num = 7;
						break;
					}
					return;
				case 86:
					value.TipsOn = tipsOn;
					goto IL_057c;
				case 41:
					value.ExclusionGroup = exclusionGroup;
					goto IL_0b73;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&tipsOn)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 36;
						break;
					}
					goto IL_03cb;
				case 43:
					num = ((b <= b2) ? 17 : 16);
					break;
				case 73:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 24;
						break;
					}
					goto IL_03cb;
				case 33:
					if (8 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0b73;
				case 11:
					value.CmdNodeID = cmdNodeID;
					goto IL_0ef7;
				case 23:
					if (10 <= b)
					{
						num = 86;
						break;
					}
					goto IL_057c;
				case 14:
					if ((1) <= b)
					{
						num = 68;
						break;
					}
					goto IL_05ac;
				case 70:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.CmdNodeID = cmdNodeID;
					value.ExclusionGroup = exclusionGroup;
					value.Mate0 = mate;
					value.TipsOn = tipsOn;
					value.TextID = textID;
					value.nodeIndex = num2;
					return;
				case 63:
					value.Mate0 = mate;
					goto IL_05a0;
				case 21:
					if (9 <= b)
					{
						num = 74;
						break;
					}
					goto IL_0218;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 55;
						break;
					}
					goto IL_03cb;
				case 77:
					if ((12) <= b)
					{
						num = 50;
						break;
					}
					return;
				case 57:
					value.TextID = textID;
					goto IL_0369;
				case 16:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(UseAssistNode)), ((b2)), ((b)));
					return;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					_ = 12;
					goto IL_03cb;
				case 79:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 46;
						break;
					}
					goto IL_04fd;
				case 66:
					if (11 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0173;
				case 64:
					value.ExclusionGroup = exclusionGroup;
					goto IL_0870;
				case 74:
					value.Mate0 = mate;
					goto IL_0218;
				case 40:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int, bool, int, int>(out *(int*)((UIntPtr)(&cmdNodeID)), out *(int*)((UIntPtr)(&exclusionGroup)), out *(int*)((UIntPtr)(&mate)), out *(bool*)((UIntPtr)(&tipsOn)), out *(int*)((UIntPtr)(&textID)), out *(int*)((UIntPtr)(&num2)));
					goto IL_01a4;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 39 : 84);
					}
					else
					{
						num = 30;
					}
					break;
				case 53:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 22;
						break;
					}
					goto IL_03cb;
				case 82:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&exclusionGroup)));
					if (b != 8)
					{
						num = 3;
						break;
					}
					goto IL_03cb;
				case 0:
					value._name = text;
					goto IL_0345;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&textID)));
					if (b != 11)
					{
						num = 29;
						break;
					}
					goto IL_03cb;
				case 68:
					value._UID = uID;
					goto IL_05ac;
				case 35:
					value._ID = iD;
					goto IL_0224;
				case 69:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 59;
						break;
					}
					goto IL_03cb;
				case 87:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					cmdNodeID = value.CmdNodeID;
					exclusionGroup = value.ExclusionGroup;
					mate = value.Mate0;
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
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&mate)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&tipsOn)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&textID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_07eb;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&cmdNodeID)));
					if (b != 7)
					{
						num = 82;
						break;
					}
					goto IL_03cb;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != (12))
					{
					}
					goto IL_03cb;
				case 76:
					b2 = (byte)num3;
					num = ((b == b2) ? 52 : 43);
					break;
				case 15:
					if (10 <= b)
					{
						num = 81;
						break;
					}
					goto IL_0339;
				case 62:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					cmdNodeID = value.CmdNodeID;
					exclusionGroup = value.ExclusionGroup;
					mate = value.Mate0;
					tipsOn = value.TipsOn;
					textID = value.TextID;
					num2 = value.nodeIndex;
					goto IL_07ab;
				case 30:
					value = null;
					return;
				case 2:
					if (3 <= b)
					{
						num = 8;
						break;
					}
					goto IL_079f;
				case 37:
					if (value == null)
					{
						goto IL_01a4;
					}
					goto IL_07eb;
				case 81:
					value.TipsOn = tipsOn;
					goto IL_0339;
				case 18:
					if (9 <= b)
					{
						num = 63;
						break;
					}
					goto IL_05a0;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&textID)));
					if (b != 11)
					{
						num = 47;
						break;
					}
					goto IL_03cb;
				case 51:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 69;
						break;
					}
					goto IL_03cb;
				case 8:
					value._grouptag = grouptag;
					goto IL_079f;
				case 49:
					{
						value._inputPortValues = inputPortValues;
						goto IL_01c6;
					}
					IL_04fd:
					num = 61;
					break;
					IL_024c:
					num = 2;
					break;
					IL_079f:
					num = 67;
					break;
					IL_0339:
					num = 10;
					break;
					IL_07eb:
					num = 70;
					break;
					IL_0e51:
					num = 71;
					break;
					IL_0345:
					num = 58;
					break;
					IL_0870:
					num = 21;
					break;
					IL_01a4:
					num = 85;
					break;
					IL_0224:
					num = 60;
					break;
					IL_0a55:
					num = 6;
					break;
					IL_0218:
					num = 23;
					break;
					IL_05a0:
					num = 15;
					break;
					IL_05ac:
					num = 42;
					break;
					IL_0198:
					num = 65;
					break;
					IL_0b73:
					num = 18;
					break;
					IL_057c:
					num = 66;
					break;
					IL_0834:
					num = 13;
					break;
					IL_0ef7:
					num = 33;
					break;
					IL_01ea:
					num = 79;
					break;
					IL_01c6:
					num = 20;
					break;
					IL_0a87:
					num = 1;
					break;
					IL_07ab:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 32 : 53);
						break;
					}
					goto IL_03cb;
					IL_0f03:
					num3 = num4;
					num = 76;
					break;
					IL_0173:
					num = 77;
					break;
					IL_03cb:
					num = 37;
					break;
					IL_0369:
					num = 48;
					break;
				}
			}
		}
	}
}
