namespace VGame.ModelView.NewbieGuide
{
	[Game.Base.UniScript.CanvasCore.Design.Name("组合引导", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("NewbieGuide/Flow")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	[Color("E79038", "eed9a7")]
	public class GuideCompositeNode : GuideFlowNodeBase, IMemoryPackable<GuideCompositeNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class GuideCompositeNodeFormatter : MemoryPackFormatter<GuideCompositeNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideCompositeNode value)
			{
				GuideCompositeNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GuideCompositeNode value)
			{
				GuideCompositeNode.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("挖孔列表", 0)]
		[fsSerializeAs("Holes")]
		[MemoryPackOrder(1)]
		public List<GuideHole> Holes = new List<GuideHole>();

		[Game.Base.UniScript.CanvasCore.Design.Name("图文表现列表", 0)]
		[fsSerializeAs("Presents")]
		[MemoryPackOrder(2)]
		public List<GuideCompositePresent> Presents = new List<GuideCompositePresent>();

		[Game.Base.UniScript.CanvasCore.Design.Name("完成方式", 0)]
		[fsSerializeAs("CompleteMode")]
		[MemoryPackOrder(4)]
		public EGuideCompleteMode CompleteMode;

		[Game.Base.UniScript.CanvasCore.Design.Name("点击描述位置 — AnyClick", 0)]
		[fsSerializeAs("ClickDescPosition")]
		[MemoryPackOrder(12)]
		public EGuideClickDescPosition ClickDescPosition = (EGuideClickDescPosition)2;

		[Game.Base.UniScript.CanvasCore.Design.Name("挖孔软边(0~1)", 0)]
		[fsSerializeAs("MaskSoftness")]
		[MemoryPackOrder(7)]
		public float MaskSoftness;

		[Game.Base.UniScript.CanvasCore.Design.Name("等待延迟(ms)", 0)]
		[fsSerializeAs("DelayMs")]
		[MemoryPackOrder(5)]
		public int DelayMs;

		[Game.Base.UniScript.CanvasCore.Design.Name("完成事件标识 — WaitEvent(数据窗口编辑)", 0)]
		[fsSerializeAs("CompleteEventKey")]
		[MemoryPackOrder(6)]
		public string CompleteEventKey;

		[Game.Base.UniScript.CanvasCore.Design.Name("完成事件面板名 — WaitEvent(数据窗口编辑)", 0)]
		[fsSerializeAs("CompleteEventPanelPath")]
		[MemoryPackOrder(8)]
		public string CompleteEventPanelPath;

		[Game.Base.UniScript.CanvasCore.Design.Name("完成事件按钮路径 — WaitEvent(数据窗口编辑)", 0)]
		[fsSerializeAs("CompleteEventPath")]
		[MemoryPackOrder(9)]
		public string CompleteEventPath;

		[Game.Base.UniScript.CanvasCore.Design.Name("完成事件绑定名", 0)]
		[fsSerializeAs("CompleteEventBindName")]
		[MemoryPackOrder(10)]
		public string CompleteEventBindName;

		[Game.Base.UniScript.CanvasCore.Design.Name("完成回调前置执行 — WaitEvent(数据窗口编辑)", 0)]
		[fsSerializeAs("CompleteEventPreInvoke")]
		[MemoryPackOrder(11)]
		public bool CompleteEventPreInvoke;

		[Game.Base.UniScript.CanvasCore.Design.Name("无缝进入下一步(成功/失败)", 0)]
		[fsSerializeAs("SeamlessNextOnSuccess")]
		[MemoryPackOrder(13)]
		public bool SeamlessNextOnSuccess;

		[NonSerialized]
		public Flow cachedFlow;

		static GuideCompositeNode()
		{
			GuideCompositeNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_1215_default;
			__obf_state_1215_8:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideCompositeNode>)(new GuideCompositeNodeFormatter()));
				goto IL_0162;
			__obf_state_1215_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0157;
			__obf_state_1215_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EGuideClickDescPosition>)(new UnmanagedFormatter<EGuideClickDescPosition>()));
				return;
			__obf_state_1215_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GuideCompositeNode[]>)(new ArrayFormatter<GuideCompositeNode>()));
				goto IL_00bc;
			__obf_state_1215_0:
				if (!MemoryPackFormatterProvider.IsRegistered<List<GuideCompositePresent>>())
				{
					goto __obf_state_1215_13;
				}
				goto IL_012a;
			__obf_state_1215_9:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideCompositeNode[]>())
				{
					goto __obf_state_1215_5;
				}
				goto IL_00bc;
			__obf_state_1215_2:
				if (!MemoryPackFormatterProvider.IsRegistered<List<GuideHole>>())
				{
					goto __obf_state_1215_10;
				}
				goto IL_01b6;
			__obf_state_1215_3:
				if (!MemoryPackFormatterProvider.IsRegistered<EGuideClickDescPosition>())
				{
					goto __obf_state_1215_1;
				}
				return;
			__obf_state_1215_13:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<GuideCompositePresent>>)(new ListFormatter<GuideCompositePresent>()));
				goto IL_012a;
			__obf_state_1215_11:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EGuideCompleteMode>)(new UnmanagedFormatter<EGuideCompleteMode>()));
				goto IL_008c;
			__obf_state_1215_12:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_1215_6;
				}
				goto IL_0157;
			__obf_state_1215_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GuideCompositeNode>())
				{
					goto __obf_state_1215_8;
				}
				goto IL_0162;
			__obf_state_1215_7:
				if (!MemoryPackFormatterProvider.IsRegistered<EGuideCompleteMode>())
				{
					goto __obf_state_1215_11;
				}
				goto IL_008c;
			__obf_state_1215_10:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<GuideHole>>)(new ListFormatter<GuideHole>()));
					goto IL_01b6;
				}
			IL_00bc:
				goto __obf_state_1215_12;
			IL_008c:
				goto __obf_state_1215_3;
			IL_0157:
				goto __obf_state_1215_2;
			IL_01b6:
				goto __obf_state_1215_0;
			IL_0162:
				goto __obf_state_1215_9;
			IL_012a:
				goto __obf_state_1215_7;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GuideCompositeNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (21) : (21));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			ListFormatter.SerializePackable(ref writer, value.Holes);
			ListFormatter.SerializePackable(ref writer, value.Presents);
			writer.WriteUnmanaged(in value.CompleteMode, in value.DelayMs);
			writer.WriteString(value.CompleteEventKey);
			writer.WriteUnmanaged(in value.MaskSoftness);
			writer.WriteString(value.CompleteEventPanelPath);
			writer.WriteString(value.CompleteEventPath);
			writer.WriteString(value.CompleteEventBindName);
			writer.WriteUnmanaged(in value.CompleteEventPreInvoke, in value.ClickDescPosition, in value.SeamlessNextOnSuccess, in value.CheckpointStepId, in value.IsCheckpoint, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GuideCompositeNode? value)
		{
			int num = 108;
			byte b = default;
			bool completeEventPreInvoke = default;
			bool seamlessNextOnSuccess = default;
			EGuideCompleteMode completeMode = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			List<GuideHole> holes = default;
			List<GuideCompositePresent> presents = default;
			int delayMs = default;
			float maskSoftness = default;
			EGuideClickDescPosition clickDescPosition = default;
			int checkpointStepId = default;
			bool isCheckpoint = default;
			int num3 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			string completeEventKey = default;
			string completeEventPanelPath = default;
			string completeEventPath = default;
			string completeEventBindName = default;
			byte b2 = default;
			int num4 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 41:
					if (3 <= b)
					{
						num = 44;
						break;
					}
					goto IL_1449;
				case 105:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 63;
						break;
					}
					goto IL_028f;
				case 44:
					value._grouptag = grouptag;
					goto IL_1449;
				case 46:
					value.CompleteEventPreInvoke = completeEventPreInvoke;
					goto IL_0dc6;
				case 87:
					value.SeamlessNextOnSuccess = seamlessNextOnSuccess;
					goto IL_0a86;
				case 69:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 91;
						break;
					}
					goto IL_0e5a;
				case 7:
					value.CompleteMode = completeMode;
					goto IL_0849;
				case 35:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					holes = null;
					presents = null;
					completeMode = (EGuideCompleteMode)(0);
					delayMs = 0;
					completeEventKey = null;
					maskSoftness = 1913848805;
					completeEventPanelPath = null;
					completeEventPath = null;
					completeEventBindName = null;
					completeEventPreInvoke = (byte)(0) != 0;
					clickDescPosition = (EGuideClickDescPosition)(0);
					seamlessNextOnSuccess = (byte)(0) != 0;
					checkpointStepId = ExprUtility.Multiply((-1691519837), (0));
					isCheckpoint = (byte)(0) != 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_185b;
				case 76:
					if (18 <= b)
					{
						num = 37;
						break;
					}
					goto IL_10c4;
				case 16:
					value = new GuideCompositeNode();
					num = (MemoryPackSerializer.release ? 98 : 105);
					break;
				case 42:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 103;
						break;
					}
					goto IL_0cfa;
				case 84:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					holes = value.Holes;
					presents = value.Presents;
					completeMode = value.CompleteMode;
					delayMs = value.DelayMs;
					completeEventKey = value.CompleteEventKey;
					maskSoftness = value.MaskSoftness;
					completeEventPanelPath = value.CompleteEventPanelPath;
					completeEventPath = value.CompleteEventPath;
					completeEventBindName = value.CompleteEventBindName;
					completeEventPreInvoke = value.CompleteEventPreInvoke;
					clickDescPosition = value.ClickDescPosition;
					seamlessNextOnSuccess = value.SeamlessNextOnSuccess;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					ListFormatter.DeserializePackable(ref reader, ref *(List<GuideHole?>?*)((UIntPtr)(&holes)));
					ListFormatter.DeserializePackable(ref reader, ref *(List<GuideCompositePresent?>?*)((UIntPtr)(&presents)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuideCompleteMode>(out *(EGuideCompleteMode*)((UIntPtr)(&completeMode)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&delayMs)));
					completeEventKey = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&maskSoftness)));
					completeEventPanelPath = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					completeEventPath = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					completeEventBindName = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&completeEventPreInvoke)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuideClickDescPosition>(out *(EGuideClickDescPosition*)((UIntPtr)(&clickDescPosition)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&seamlessNextOnSuccess)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_11ea;
				case 27:
					value.CompleteEventKey = completeEventKey;
					goto IL_1925;
				case 29:
					num = ((value == null) ? 97 : 84);
					break;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b != 19)
					{
						num = 12;
						break;
					}
					goto IL_0cfa;
				case 125:
					if (17 <= b)
					{
						num = 23;
						break;
					}
					goto IL_14e7;
				case 137:
					value.Presents = presents;
					goto IL_14b6;
				case 15:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 64;
						break;
					}
					goto IL_0a92;
				case 111:
					if (7 <= b)
					{
						num = 112;
						break;
					}
					goto IL_0831;
				case 61:
					value._grouptag = grouptag;
					goto IL_1866;
				case 99:
					if (19 <= b)
					{
						num = 93;
						break;
					}
					goto IL_12e4;
				case 63:
					value._UID = uID;
					goto IL_028f;
				case 74:
					if (13 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0d38;
				case 43:
					if (16 <= b)
					{
						num = 83;
						break;
					}
					goto IL_0897;
				case 0:
					if (value != null)
					{
						goto IL_11ea;
					}
					goto IL_15d0;
				case 112:
					value.Holes = holes;
					goto IL_0831;
				case 131:
					if (16 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0dc6;
				case 114:
					value.MaskSoftness = maskSoftness;
					goto IL_03dc;
				case 107:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 58;
						break;
					}
					goto IL_0cfa;
				case 138:
					num = ((b > b2) ? 21 : 26);
					break;
				case 19:
					value.CompleteEventPath = completeEventPath;
					goto IL_1510;
				case 123:
					num2 = 21;
					goto IL_196c;
				case 54:
					if ((12) <= b)
					{
						num = 133;
						break;
					}
					goto IL_0422;
				case 120:
					completeEventPanelPath = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 13)
					{
						num = 77;
						break;
					}
					goto IL_0cfa;
				case 130:
					value.IsCheckpoint = isCheckpoint;
					goto IL_077c;
				case 65:
					if (17 <= b)
					{
						num = 49;
						break;
					}
					goto IL_184f;
				case 127:
					value._tag = text;
					goto IL_0a9e;
				case 40:
					completeEventPath = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((1343776737), (-1343776723)))
					{
						num = 96;
						break;
					}
					goto IL_0cfa;
				case 13:
					if (7 <= b)
					{
						num = 57;
						break;
					}
					goto IL_1384;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&completeEventPreInvoke)));
					if (b != 16)
					{
						num = 36;
						break;
					}
					goto IL_0cfa;
				case 98:
					if ((1) <= b)
					{
						num = 101;
						break;
					}
					goto IL_0e9a;
				case 100:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&checkpointStepId)));
					if (b != 19)
					{
						num = 92;
						break;
					}
					goto IL_0cfa;
				case 95:
					if (2 <= b)
					{
						num = 2;
						break;
					}
					goto IL_1202;
				case 50:
					if (11 <= b)
					{
						num = 94;
						break;
					}
					goto IL_0e09;
				case 39:
					completeEventPanelPath = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 13)
					{
						num = 40;
						break;
					}
					goto IL_0cfa;
				case 17:
					if (3 <= b)
					{
						num = 61;
						break;
					}
					goto IL_1866;
				case 104:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 42;
						break;
					}
					goto IL_0cfa;
				case 103:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 70;
						break;
					}
					goto IL_0cfa;
				case 97:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					holes = ListFormatter.DeserializePackable<GuideHole>(ref reader);
					presents = ListFormatter.DeserializePackable<GuideCompositePresent>(ref reader);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuideCompleteMode, int>(out *(EGuideCompleteMode*)((UIntPtr)(&completeMode)), out *(int*)((UIntPtr)(&delayMs)));
					completeEventKey = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&maskSoftness)));
					completeEventPanelPath = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					completeEventPath = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					completeEventBindName = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, EGuideClickDescPosition, bool, int, bool, int>(out *(bool*)((UIntPtr)(&completeEventPreInvoke)), out *(EGuideClickDescPosition*)((UIntPtr)(&clickDescPosition)), out *(bool*)((UIntPtr)(&seamlessNextOnSuccess)), out *(int*)((UIntPtr)(&checkpointStepId)), out *(bool*)((UIntPtr)(&isCheckpoint)), out *(int*)((UIntPtr)(&num3)));
					goto IL_15d0;
				case 119:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuideClickDescPosition>(out *(EGuideClickDescPosition*)((UIntPtr)(&clickDescPosition)));
					if (b != 17)
					{
						num = 67;
						break;
					}
					goto IL_0cfa;
				case 21:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GuideCompositeNode)), ((b2)), ((b)));
					return;
				case 128:
					value.CompleteEventPanelPath = completeEventPanelPath;
					goto IL_1233;
				case 11:
					ListFormatter.DeserializePackable(ref reader, ref *(List<GuideHole?>?*)((UIntPtr)(&holes)));
					if (b != 7)
					{
						num = 132;
						break;
					}
					goto IL_0cfa;
				case 31:
					b2 = (byte)num4;
					num = ((b == b2) ? 29 : 138);
					break;
				case 140:
					value._inputPortValues = inputPortValues;
					goto IL_17d2;
				case 93:
					value.CheckpointStepId = checkpointStepId;
					goto IL_12e4;
				case 62:
					value.IsCheckpoint = isCheckpoint;
					goto IL_0daa;
				case 132:
					ListFormatter.DeserializePackable(ref reader, ref *(List<GuideCompositePresent?>?*)((UIntPtr)(&presents)));
					if (b != 8)
					{
						num = 72;
						break;
					}
					goto IL_0cfa;
				case 80:
					if (6 <= b)
					{
						num = 89;
						break;
					}
					goto IL_0788;
				case 72:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuideCompleteMode>(out *(EGuideCompleteMode*)((UIntPtr)(&completeMode)));
					if (b != 9)
					{
						num = 136;
						break;
					}
					goto IL_0cfa;
				case 73:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&completeEventPreInvoke)));
					if (b != 16)
					{
						num = 119;
						break;
					}
					goto IL_0cfa;
				case 94:
					value.CompleteEventKey = completeEventKey;
					goto IL_0e09;
				case 78:
					completeEventKey = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 34;
						break;
					}
					goto IL_0cfa;
				case 141:
					if (20 <= b)
					{
						num = 62;
						break;
					}
					goto IL_0daa;
				case 85:
					if (ExprUtility.Add((-225272162), (225272183)) <= b)
					{
						num = 33;
						break;
					}
					return;
				case 71:
					if (18 <= b)
					{
						num = 87;
						break;
					}
					goto IL_0a86;
				case 45:
					if (ExprUtility.Multiply((-875938825), (1760768908)) <= b)
					{
						num = 130;
						break;
					}
					goto IL_077c;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 11;
						break;
					}
					goto IL_0cfa;
				case 110:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 90;
						break;
					}
					goto IL_17de;
				case 82:
					value.CompleteEventPath = completeEventPath;
					goto IL_083d;
				case 4:
					value.CompleteMode = completeMode;
					goto IL_1121;
				case 60:
					value._ID = iD;
					goto IL_0918;
				case 121:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuideCompleteMode>(out *(EGuideCompleteMode*)((UIntPtr)(&completeMode)));
					if (b != 9)
					{
						num = 86;
						break;
					}
					goto IL_0cfa;
				case 101:
					value._UID = uID;
					goto IL_0e9a;
				case 106:
					ListFormatter.DeserializePackable(ref reader, ref *(List<GuideCompositePresent?>?*)((UIntPtr)(&presents)));
					if (b != 8)
					{
						num = 121;
						break;
					}
					goto IL_0cfa;
				case 116:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&seamlessNextOnSuccess)));
					if (b != 18)
					{
						num = 100;
						break;
					}
					goto IL_0cfa;
				case 28:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					holes = value.Holes;
					presents = value.Presents;
					completeMode = value.CompleteMode;
					delayMs = value.DelayMs;
					completeEventKey = value.CompleteEventKey;
					maskSoftness = value.MaskSoftness;
					completeEventPanelPath = value.CompleteEventPanelPath;
					completeEventPath = value.CompleteEventPath;
					completeEventBindName = value.CompleteEventBindName;
					completeEventPreInvoke = value.CompleteEventPreInvoke;
					clickDescPosition = value.ClickDescPosition;
					seamlessNextOnSuccess = value.SeamlessNextOnSuccess;
					checkpointStepId = value.CheckpointStepId;
					isCheckpoint = value.IsCheckpoint;
					num3 = value.nodeIndex;
					goto IL_185b;
				case 109:
					value._ID = iD;
					goto IL_0a7a;
				case 134:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&maskSoftness)));
					if (b != (12))
					{
						num = 39;
						break;
					}
					goto IL_0cfa;
				case 51:
					if (2 <= b)
					{
						num = 135;
						break;
					}
					goto IL_18f5;
				case 30:
					completeEventBindName = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 73;
						break;
					}
					goto IL_0cfa;
				case 136:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&delayMs)));
					if (b != 10)
					{
						num = 47;
						break;
					}
					goto IL_0cfa;
				case 115:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					ExprUtility.Add((-225272162), (225272183));
					goto IL_0cfa;
				case 79:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 32;
						break;
					}
					goto IL_0cfa;
				case 22:
					if (9 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0849;
				case 90:
					value._tag = text;
					goto IL_17de;
				case 47:
					completeEventKey = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 11)
					{
						num = 134;
						break;
					}
					goto IL_0cfa;
				case 129:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 19;
						break;
					}
					goto IL_1510;
				case 38:
					if (5 <= b)
					{
						num = 109;
						break;
					}
					goto IL_0a7a;
				case 33:
					value.nodeIndex = num3;
					return;
				case 57:
					value.Holes = holes;
					goto IL_1384;
				case 88:
					value.CheckpointStepId = checkpointStepId;
					goto IL_14cf;
				case 14:
					if (14 <= b)
					{
						num = 82;
						break;
					}
					goto IL_083d;
				case 59:
					if (13 <= b)
					{
						num = 128;
						break;
					}
					goto IL_1233;
				case 68:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 56;
						break;
					}
					goto IL_0cfa;
				case 91:
					value.CompleteEventBindName = completeEventBindName;
					goto IL_0e5a;
				case 86:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&delayMs)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 78;
						break;
					}
					goto IL_0cfa;
				case 96:
					completeEventBindName = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 3;
						break;
					}
					goto IL_0cfa;
				case 26:
					num = ((value != null) ? 28 : 35);
					break;
				case 55:
					if (11 <= b)
					{
						num = 27;
						break;
					}
					goto IL_1925;
				case 135:
					value._name = text2;
					goto IL_18f5;
				case 8:
					value = null;
					return;
				case 37:
					value.SeamlessNextOnSuccess = seamlessNextOnSuccess;
					goto IL_10c4;
				case 49:
					value.ClickDescPosition = clickDescPosition;
					goto IL_184f;
				case 83:
					value.CompleteEventPreInvoke = completeEventPreInvoke;
					goto IL_0897;
				case 89:
					value._inputPortValues = inputPortValues;
					goto IL_0788;
				case 75:
					if (8 <= b)
					{
						num = 81;
						break;
					}
					goto IL_0872;
				case 124:
					if (6 <= b)
					{
						num = 140;
						break;
					}
					goto IL_17d2;
				case 32:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 68;
						break;
					}
					goto IL_0cfa;
				case 92:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != 20)
					{
						num = 18;
						break;
					}
					goto IL_0cfa;
				case 81:
					value.Presents = presents;
					goto IL_0872;
				case 23:
					value.ClickDescPosition = clickDescPosition;
					goto IL_14e7;
				case 52:
					value.DelayMs = delayMs;
					goto IL_09e0;
				case 139:
					if (21 <= b)
					{
						num = 102;
						break;
					}
					return;
				case 24:
					if (8 <= b)
					{
						num = 137;
						break;
					}
					goto IL_14b6;
				case 58:
					ListFormatter.DeserializePackable(ref reader, ref *(List<GuideHole?>?*)((UIntPtr)(&holes)));
					if (b != 7)
					{
						num = 106;
						break;
					}
					goto IL_0cfa;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isCheckpoint)));
					if (b != 20)
					{
						num = 115;
						break;
					}
					goto IL_0cfa;
				case 70:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 9;
						break;
					}
					goto IL_0cfa;
				case 102:
					value.nodeIndex = num3;
					return;
				case 2:
					value._name = text2;
					goto IL_1202;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EGuideClickDescPosition>(out *(EGuideClickDescPosition*)((UIntPtr)(&clickDescPosition)));
					if (b != 17)
					{
						num = 116;
						break;
					}
					goto IL_0cfa;
				case 113:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 104;
						break;
					}
					goto IL_0cfa;
				case 56:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 107;
						break;
					}
					goto IL_0cfa;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&seamlessNextOnSuccess)));
					if (b != 18)
					{
						num = 53;
						break;
					}
					goto IL_0cfa;
				case 5:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.Holes = holes;
					value.Presents = presents;
					value.CompleteMode = completeMode;
					value.DelayMs = delayMs;
					value.CompleteEventKey = completeEventKey;
					value.MaskSoftness = maskSoftness;
					value.CompleteEventPanelPath = completeEventPanelPath;
					value.CompleteEventPath = completeEventPath;
					value.CompleteEventBindName = completeEventBindName;
					value.CompleteEventPreInvoke = completeEventPreInvoke;
					value.ClickDescPosition = clickDescPosition;
					value.SeamlessNextOnSuccess = seamlessNextOnSuccess;
					value.CheckpointStepId = checkpointStepId;
					value.IsCheckpoint = isCheckpoint;
					value.nodeIndex = num3;
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 123 : 48);
					}
					else
					{
						num = 8;
					}
					break;
				case 1:
					value.DelayMs = delayMs;
					goto IL_1954;
				case 77:
					completeEventPath = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((1343776737), (-1343776723)))
					{
						num = 30;
						break;
					}
					goto IL_0cfa;
				case 122:
					if (5 <= b)
					{
						num = 60;
						break;
					}
					goto IL_0918;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 21)
					{
					}
					goto IL_0cfa;
				case 66:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 1;
						break;
					}
					goto IL_1954;
				case 133:
					value.MaskSoftness = maskSoftness;
					goto IL_0422;
				case 20:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 52;
						break;
					}
					goto IL_09e0;
				case 48:
					num2 = ExprUtility.Add((-225272162), (225272183));
					goto IL_196c;
				case 10:
					if (4 <= b)
					{
						num = 127;
						break;
					}
					goto IL_0a9e;
				case 126:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 79;
						break;
					}
					goto IL_0cfa;
				case 117:
					if (9 <= b)
					{
						num = 4;
						break;
					}
					goto IL_1121;
				case 6:
					if (19 <= b)
					{
						num = 88;
						break;
					}
					goto IL_14cf;
				case 25:
					value.CompleteEventPanelPath = completeEventPanelPath;
					goto IL_0d38;
				case 118:
					if ((12) <= b)
					{
						num = 114;
						break;
					}
					goto IL_03dc;
				case 64:
					value.CompleteEventBindName = completeEventBindName;
					goto IL_0a92;
				case 34:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<float>(out *(float*)((UIntPtr)(&maskSoftness)));
						if (b != (12))
						{
							num = 120;
							break;
						}
						goto IL_0cfa;
					}
					IL_0e9a:
					num = 95;
					break;
					IL_0a86:
					num = 99;
					break;
					IL_1384:
					num = 75;
					break;
					IL_1954:
					num = 50;
					break;
					IL_0a9e:
					num = 38;
					break;
					IL_0dc6:
					num = 125;
					break;
					IL_184f:
					num = 71;
					break;
					IL_077c:
					num = 85;
					break;
					IL_0422:
					num = 59;
					break;
					IL_196c:
					num4 = num2;
					num = 31;
					break;
					IL_09e0:
					num = 55;
					break;
					IL_1510:
					num = 15;
					break;
					IL_10c4:
					num = 6;
					break;
					IL_0872:
					num = 22;
					break;
					IL_185b:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 113 : 126);
						break;
					}
					goto IL_0cfa;
					IL_03dc:
					num = 74;
					break;
					IL_14cf:
					num = 141;
					break;
					IL_15d0:
					num = 16;
					break;
					IL_1449:
					num = 110;
					break;
					IL_0897:
					num = 65;
					break;
					IL_028f:
					num = 51;
					break;
					IL_0d38:
					num = 14;
					break;
					IL_18f5:
					num = 17;
					break;
					IL_0a7a:
					num = 124;
					break;
					IL_0cfa:
					num = 0;
					break;
					IL_12e4:
					num = 45;
					break;
					IL_0918:
					num = 80;
					break;
					IL_1121:
					num = 20;
					break;
					IL_083d:
					num = 69;
					break;
					IL_17de:
					num = 122;
					break;
					IL_1866:
					num = 10;
					break;
					IL_0831:
					num = 24;
					break;
					IL_0849:
					num = 66;
					break;
					IL_0a92:
					num = 43;
					break;
					IL_14b6:
					num = 117;
					break;
					IL_0788:
					num = 111;
					break;
					IL_0daa:
					num = 139;
					break;
					IL_17d2:
					num = 13;
					break;
					IL_14e7:
					num = 76;
					break;
					IL_1233:
					num = 129;
					break;
					IL_0e5a:
					num = 131;
					break;
					IL_1925:
					num = 118;
					break;
					IL_0e09:
					num = 54;
					break;
					IL_1202:
					num = 41;
					break;
					IL_11ea:
					num = 5;
					break;
				}
			}
		}
	}
}
