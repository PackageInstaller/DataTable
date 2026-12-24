namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("剧情引用节点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("StoryTree")]
	[NodeGroup("StoryTree")]
	[Color("A6D8FF", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class StoryRefNode : TriggerNode, IStoryTreeNode, IMemoryPackable<StoryRefNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class StoryRefNodeFormatter : MemoryPackFormatter<StoryRefNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StoryRefNode value)
			{
				StoryRefNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref StoryRefNode value)
			{
				StoryRefNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("storyId")]
		[Game.Base.UniScript.CanvasCore.Design.Name("引用剧情ID", 0)]
		[MemoryPackOrder(2)]
		public int storyId;

		[fsSerializeAs("storyLevel")]
		[Game.Base.UniScript.CanvasCore.Design.Name("剧情层级", 0)]
		[MemoryPackOrder(3)]
		public int StoryLevel;

		[fsSerializeAs("isImportant")]
		[Game.Base.UniScript.CanvasCore.Design.Name("重要剧情节点", 0)]
		[MemoryPackOrder(5)]
		public bool IsImportant;

		[fsSerializeAs("forceHorizontalAlign")]
		[Game.Base.UniScript.CanvasCore.Design.Name("水平对齐节点", 0)]
		[MemoryPackOrder(6)]
		public bool ForceHorizontalAlign;

		[fsSerializeAs("alignParentStoryId")]
		[Game.Base.UniScript.CanvasCore.Design.Name("水平对齐父节点", 0)]
		[MemoryPackOrder(7)]
		public int AlignParentStoryId;

		[ExposeField]
		[fsSerializeAs("_portCount")]
		[Game.Base.UniScript.CanvasCore.Design.Name("后继分支数", 0)]
		[MemoryPackOrder(4)]
		[MemoryPackInclude]
		[GatherPortsCallback]
		[DelayedField]
		internal int _portCount = 1;

		[NonSerialized]
		private List<FlowOutput> _outputs;

		protected override void RegisterPorts()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					List<FlowOutput> outputs = _outputs;
					string text = num2.ToString();
					TraceRt.ViewEnter((ExprUtility.Add((286808512), (148141255))));
					FlowOutput item = ((FlowNode)(this)).AddFlowOutput((string)(text), (string)(""));
					TraceRt.ViewExit();
					outputs.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_009a;
				}
				case 0:
					num = ((num2 >= _portCount) ? 2 : 1);
					break;
				default:
					_outputs = new List<FlowOutput>(_portCount);
					num2 = 0;
					goto IL_009a;
				case 2:
					{
						FlowHandler flowHandler = OnFlowIn;
						TraceRt.ViewEnter((490579585));
						FlowInput flowInput = ((FlowNode)(this)).AddFlowInput((string)("In"), (FlowHandler)(flowHandler), (string)(""));
						TraceRt.ViewExit();
						input = flowInput;
						return;
					}
					IL_009a:
					num = 0;
					break;
				}
			}
		}

		private void OnFlowIn(Flow flow)
		{
			int num2 = default;
						goto __obf_state_1045_default;
			__obf_state_1045_3:
				if (num2 >= _outputs.Count)
				{
					return;
				}
				goto __obf_state_1045_1;
			__obf_state_1045_1:
				{
					FlowOutput flowOutput = _outputs[num2];
					TraceRt.ViewEnter((ExprUtility.Multiply((114198487), (-1328384453))));
					((FlowOutput)(flowOutput)).Call((flow));
					TraceRt.ViewExit();
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00b9;
				}
			__obf_state_1045_0:
				num2 = 0;
				goto IL_00b9;
			__obf_state_1045_default:
				{
					if (_outputs == null)
					{
						return;
					}
					goto __obf_state_1045_0;
				}
			IL_00b9:
				goto __obf_state_1045_3;


		}

		public override void OnPortConnected(Port port, Port otherPort)
		{
			((FlowNode)(this)).OnPortConnected((Port)(port), (Port)(otherPort));
		}

		static StoryRefNode()
		{
			StoryRefNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1046_default;
			__obf_state_1046_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<StoryRefNode[]>)(new ArrayFormatter<StoryRefNode>()));
				goto IL_005d;
			__obf_state_1046_default:
				if (!MemoryPackFormatterProvider.IsRegistered<StoryRefNode>())
				{
					goto __obf_state_1046_0;
				}
				goto IL_003f;
			__obf_state_1046_3:
				if (!MemoryPackFormatterProvider.IsRegistered<StoryRefNode[]>())
				{
					goto __obf_state_1046_5;
				}
				goto IL_005d;
			__obf_state_1046_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<StoryRefNode>)(new StoryRefNodeFormatter()));
				goto IL_003f;
			__obf_state_1046_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1046_1;
				}
				return;
			__obf_state_1046_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_003f:
				goto __obf_state_1046_3;
			IL_005d:
				goto __obf_state_1046_4;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref StoryRefNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 13 : 13);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.storyId, in value.StoryLevel, in value._portCount, in value.IsImportant, in value.ForceHorizontalAlign, in value.AlignParentStoryId, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref StoryRefNode? value)
		{
			int num = 31;
			byte b = default;
			int portCount = default;
			int iD = default;
			int alignParentStoryId = default;
			Dictionary<string, object> inputPortValues = default;
			int storyLevel = default;
			bool forceHorizontalAlign = default;
			int num3 = default;
			byte b2 = default;
			int num2 = default;
			bool isImportant = default;
			int num4 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 87:
					if (5 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0f80;
				case 46:
					value._UID = uID;
					goto IL_0bfa;
				case 61:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&portCount)));
					if (b != 9)
					{
						num = 20;
						break;
					}
					goto IL_023f;
				case 24:
					value._grouptag = grouptag;
					goto IL_0622;
				case 25:
					value._tag = text2;
					goto IL_075c;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 82;
						break;
					}
					goto IL_023f;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&alignParentStoryId)));
					if (b != (12))
					{
						num = 32;
						break;
					}
					goto IL_023f;
				case 10:
					value._ID = iD;
					goto IL_0f80;
				case 59:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&alignParentStoryId)));
					if (b != (12))
					{
						num = 47;
						break;
					}
					goto IL_023f;
				case 81:
					if (13 <= b)
					{
						num = 52;
						break;
					}
					return;
				case 48:
					value._inputPortValues = inputPortValues;
					goto IL_0673;
				case 60:
					if ((1) <= b)
					{
						num = 46;
						break;
					}
					goto IL_0bfa;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&storyLevel)));
					if (b != 8)
					{
						num = 61;
						break;
					}
					goto IL_023f;
				case 83:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 71;
						break;
					}
					goto IL_023f;
				case 7:
					value.ForceHorizontalAlign = forceHorizontalAlign;
					goto IL_0db4;
				case 53:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 36;
						break;
					}
					goto IL_08fb;
				case 72:
					value.AlignParentStoryId = alignParentStoryId;
					goto IL_0547;
				case 52:
					value.nodeIndex = num3;
					return;
				case 74:
					value._name = text;
					goto IL_0cbf;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 11;
						break;
					}
					goto IL_023f;
				case 18:
					num = ((b <= b2) ? 85 : 91);
					break;
				case 14:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 68;
						break;
					}
					goto IL_09a9;
				case 2:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.storyId;
					storyLevel = value.StoryLevel;
					portCount = value._portCount;
					isImportant = value.IsImportant;
					forceHorizontalAlign = value.ForceHorizontalAlign;
					alignParentStoryId = value.AlignParentStoryId;
					num3 = value.nodeIndex;
					goto IL_0e3f;
				case 23:
					if (13 <= b)
					{
						num = 12;
						break;
					}
					return;
				case 68:
					value.IsImportant = isImportant;
					goto IL_09a9;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 13)
					{
					}
					goto IL_023f;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num4 = (MemoryPackSerializer.release ? 13 : 13);
						num = 70;
					}
					else
					{
						num = 44;
					}
					break;
				case 63:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 83;
						break;
					}
					goto IL_023f;
				case 9:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int, bool, bool, int, int>(out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&storyLevel)), out *(int*)((UIntPtr)(&portCount)), out *(bool*)((UIntPtr)(&isImportant)), out *(bool*)((UIntPtr)(&forceHorizontalAlign)), out *(int*)((UIntPtr)(&alignParentStoryId)), out *(int*)((UIntPtr)(&num3)));
					goto IL_03e7;
				case 79:
					if (8 <= b)
					{
						num = 86;
						break;
					}
					goto IL_04f4;
				case 45:
					if (6 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0673;
				case 69:
					value._tag = text2;
					goto IL_0a49;
				case 89:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 7;
						break;
					}
					goto IL_0db4;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
						num = 30;
						break;
					}
					goto IL_023f;
				case 73:
					if (7 <= b)
					{
						num = 50;
						break;
					}
					goto IL_07fd;
				case 88:
					if (10 <= b)
					{
						num = 3;
						break;
					}
					goto IL_056c;
				case 19:
					value._grouptag = grouptag;
					goto IL_0a55;
				case 66:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 22;
						break;
					}
					goto IL_023f;
				case 28:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 80;
						break;
					}
					goto IL_08c1;
				case 91:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(StoryRefNode)), ((b2)), ((b)));
					return;
				case 64:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 63;
						break;
					}
					goto IL_023f;
				case 4:
					if ((12) <= b)
					{
						num = 72;
						break;
					}
					goto IL_0547;
				case 42:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_03cf;
				case 86:
					value.StoryLevel = storyLevel;
					goto IL_04f4;
				case 84:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&forceHorizontalAlign)));
					if (b != 11)
					{
						num = 59;
						break;
					}
					goto IL_023f;
				case 29:
					value._portCount = portCount;
					goto IL_0ccb;
				case 22:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 26;
						break;
					}
					goto IL_023f;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isImportant)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 6;
						break;
					}
					goto IL_023f;
				case 12:
					value.nodeIndex = num3;
					return;
				case 16:
					value._portCount = portCount;
					goto IL_08a9;
				case 56:
					if (4 <= b)
					{
						num = 25;
						break;
					}
					goto IL_075c;
				case 85:
					num = ((value == null) ? 34 : 2);
					break;
				case 41:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 57;
						break;
					}
					goto IL_0d90;
				case 71:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 38;
						break;
					}
					goto IL_023f;
				case 76:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&storyLevel)));
					if (b != 8)
					{
						num = 27;
						break;
					}
					goto IL_023f;
				case 5:
					num = ((value == null) ? 9 : 43);
					break;
				case 8:
					if (7 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0ffa;
				case 80:
					value.AlignParentStoryId = alignParentStoryId;
					goto IL_08c1;
				case 70:
					b2 = (byte)num4;
					num = ((b != b2) ? 18 : 5);
					break;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 13;
					goto IL_023f;
				case 50:
					value.storyId = num2;
					goto IL_07fd;
				case 49:
					if (2 <= b)
					{
						num = 74;
						break;
					}
					goto IL_0cbf;
				case 36:
					value._UID = uID;
					goto IL_08fb;
				case 15:
					if (8 <= b)
					{
						num = 77;
						break;
					}
					goto IL_03f3;
				case 82:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 67;
						break;
					}
					goto IL_023f;
				case 39:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.storyId = num2;
					value.StoryLevel = storyLevel;
					value._portCount = portCount;
					value.IsImportant = isImportant;
					value.ForceHorizontalAlign = forceHorizontalAlign;
					value.AlignParentStoryId = alignParentStoryId;
					value.nodeIndex = num3;
					return;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 7)
					{
						num = 76;
						break;
					}
					goto IL_023f;
				case 21:
					value = new StoryRefNode();
					num = ((!MemoryPackSerializer.release) ? 60 : 53);
					break;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&forceHorizontalAlign)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 62;
						break;
					}
					goto IL_023f;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&portCount)));
					if (b != 9)
					{
						num = 37;
						break;
					}
					goto IL_023f;
				case 40:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 66;
						break;
					}
					goto IL_023f;
				case 34:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					num2 = 0;
					storyLevel = 0;
					portCount = 0;
					isImportant = (byte)(0) != 0;
					forceHorizontalAlign = (byte)(0) != 0;
					alignParentStoryId = 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0e3f;
				case 65:
					if (3 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0622;
				case 54:
					if (9 <= b)
					{
						num = 16;
						break;
					}
					goto IL_08a9;
				case 77:
					value.StoryLevel = storyLevel;
					goto IL_03f3;
				case 33:
					if (9 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0ccb;
				case 17:
					value._inputPortValues = inputPortValues;
					goto IL_024b;
				case 90:
					if (4 <= b)
					{
						num = 69;
						break;
					}
					goto IL_0a49;
				case 0:
					value._name = text;
					goto IL_03cf;
				case 13:
					value.storyId = num2;
					goto IL_0ffa;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isImportant)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 84;
						break;
					}
					goto IL_023f;
				case 1:
					value._ID = iD;
					goto IL_06f7;
				case 58:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 40;
						break;
					}
					goto IL_023f;
				case 43:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.storyId;
					storyLevel = value.StoryLevel;
					portCount = value._portCount;
					isImportant = value.IsImportant;
					forceHorizontalAlign = value.ForceHorizontalAlign;
					alignParentStoryId = value.AlignParentStoryId;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&storyLevel)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&portCount)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isImportant)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&forceHorizontalAlign)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&alignParentStoryId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_0d9c;
				case 75:
					if (6 <= b)
					{
						num = 17;
						break;
					}
					goto IL_024b;
				case 78:
					if (5 <= b)
					{
						num = 1;
						break;
					}
					goto IL_06f7;
				case 3:
					value.IsImportant = isImportant;
					goto IL_056c;
				case 35:
					if (value == null)
					{
						goto IL_03e7;
					}
					goto IL_0d9c;
				case 55:
					if (3 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0a55;
				case 44:
					value = null;
					return;
				case 57:
					value.ForceHorizontalAlign = forceHorizontalAlign;
					goto IL_0d90;
				case 26:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
						if (b != 5)
						{
							num = 51;
							break;
						}
						goto IL_023f;
					}
					IL_04f4:
					num = 54;
					break;
					IL_03e7:
					num = 21;
					break;
					IL_0d9c:
					num = 39;
					break;
					IL_06f7:
					num = 75;
					break;
					IL_0f80:
					num = 45;
					break;
					IL_024b:
					num = 8;
					break;
					IL_0673:
					num = 73;
					break;
					IL_023f:
					num = 35;
					break;
					IL_0e3f:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 58 : 64);
						break;
					}
					goto IL_023f;
					IL_03f3:
					num = 33;
					break;
					IL_0bfa:
					num = 49;
					break;
					IL_0ffa:
					num = 79;
					break;
					IL_09a9:
					num = 89;
					break;
					IL_0d90:
					num = 4;
					break;
					IL_075c:
					num = 87;
					break;
					IL_08a9:
					num = 14;
					break;
					IL_0cbf:
					num = 65;
					break;
					IL_0ccb:
					num = 88;
					break;
					IL_0547:
					num = 23;
					break;
					IL_03cf:
					num = 55;
					break;
					IL_08fb:
					num = 42;
					break;
					IL_08c1:
					num = 81;
					break;
					IL_0a55:
					num = 90;
					break;
					IL_0db4:
					num = 28;
					break;
					IL_056c:
					num = 41;
					break;
					IL_07fd:
					num = 15;
					break;
					IL_0622:
					num = 56;
					break;
					IL_0a49:
					num = 78;
					break;
				}
			}
		}
	}
}
