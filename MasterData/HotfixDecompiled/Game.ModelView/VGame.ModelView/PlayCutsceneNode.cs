namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("通用播放cutscene节点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[StoryType(0)]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class PlayCutsceneNode : CutsceneNodeBase, ILoadSceneNode, IStoryAwakePreload, ISkipableNode, IMemoryPackable<PlayCutsceneNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class PlayCutsceneNodeFormatter : MemoryPackFormatter<PlayCutsceneNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PlayCutsceneNode value)
			{
				PlayCutsceneNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref PlayCutsceneNode value)
			{
				PlayCutsceneNode.Deserialize(ref reader, ref value);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <StoryAwakePreLoad>d__41 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlayCutsceneNode <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlayCutsceneNode playCutsceneNode = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask)(DialogueUtil.PrewarmScene((((PlayCutsceneNode)(playCutsceneNode)).LoadSceneID)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00ce;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ce;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00ce:
							num2 = 3;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public static string TIMELINE_PREFAB_PATH;

		[fsSerializeAs("sceneID")]
		[MemoryPackOrder(2)]
		[HideInInspector]
		public int sceneID;

		[fsSerializeAs("bIsA2C")]
		[Game.Base.UniScript.CanvasCore.Design.Name("是否A转C", 0)]
		[MemoryPackOrder(3)]
		public bool bIsA2C = (byte)(1) != 0;

		[fsSerializeAs("canSkip")]
		[MemoryPackOrder(4)]
		[Game.Base.UniScript.CanvasCore.Design.Name("剧情可跳过", 0)]
		public bool canSkip;

		[fsSerializeAs("sceneGroupId")]
		[MemoryPackOrder(5)]
		[HideInInspector]
		public int sceneGroupId;

		[HideInInspector]
		[fsSerializeAs("canTimeout")]
		[MemoryPackOrder(6)]
		[Game.Base.UniScript.CanvasCore.Design.Name("剧情可超时", 0)]
		public bool canTimeout;

		[fsSerializeAs("choiceIds")]
		[MemoryPackOrder(10)]
		[HideInInspector]
		public List<string> choiceIds = new List<string>();

		[fsSerializeAs("choiceNames")]
		[MemoryPackOrder(11)]
		[HideInInspector]
		public List<string> choiceNames = new List<string>();

		[HideInInspector]
		[fsSerializeAs("stopType")]
		[MemoryPackOrder(12)]
		public EDialogueStopType stopType = (EDialogueStopType)2;

		[NonSerialized]
		public FlowOutput timeout;

		[NonSerialized]
		public FlowOutput skipOutput;

		[NonSerialized]
		public Flow cachedFlow;

		[NonSerialized]
		public string waitPanelCloseName;

		[NonSerialized]
		public ETTask waitPanelCloseTcs;

		[NonSerialized]
		public Dictionary<int, FlowOutput> outSelectionDict;

		[NonSerialized]
		public List<IDialogueStep> stepActions;

		bool ISkipableNode.canSkip => canSkip;

		FlowOutput ISkipableNode.skipOutput => skipOutput;

		Flow ISkipableNode.cachedFlow => cachedFlow;

		string ISkipableNode.waitPanelCloseName
		{
			get
			{
				return waitPanelCloseName;
			}
			set
			{
				waitPanelCloseName = value;
			}
		}

		ETTask ISkipableNode.waitPanelCloseTcs
		{
			get
			{
				return waitPanelCloseTcs;
			}
			set
			{
				waitPanelCloseTcs = value;
			}
		}

		public override bool blockOnPrepare => (byte)(1) != 0;

		public override string name
		{
			get
			{
				TraceRt.ViewEnter((ExprUtility.Add((1343362419), (-1092244803))));
				string text = ((Node)(this)).name;
				TraceRt.ViewExit();
				return ZString.Concat((string)(text), (string)(ZString.Format((string)(" [{0}]"), (string)(((PlayCutsceneNode)(this)).GetViewName()))));
			}
		}

		public int LoadSceneID => sceneID;

		public string LoadSceneReason { get; set; }

		public bool NeedStoryAwakePreLoad => sceneID > 0;

		public string GetViewName()
		{
			return res;
		}

		[AsyncStateMachine(typeof(<StoryAwakePreLoad>d__41))]
		public unsafe ETTask StoryAwakePreLoad()
		{
			<StoryAwakePreLoad>d__41 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayCutsceneNode.<StoryAwakePreLoad>d__41*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		static PlayCutsceneNode()
		{
			TIMELINE_PREFAB_PATH = "Assets/Bundles/Cutscenes/";
			PlayCutsceneNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_994_default;
			__obf_state_994_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<PlayCutsceneNode[]>)(new ArrayFormatter<PlayCutsceneNode>()));
				goto IL_004a;
			__obf_state_994_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
				goto IL_00a9;
			__obf_state_994_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<PlayCutsceneNode>)(new PlayCutsceneNodeFormatter()));
				goto IL_00e3;
			__obf_state_994_8:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_994_5;
				}
				goto IL_00cd;
			__obf_state_994_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EDialogueStopType>)(new UnmanagedFormatter<EDialogueStopType>()));
				return;
			__obf_state_994_default:
				if (!MemoryPackFormatterProvider.IsRegistered<PlayCutsceneNode>())
				{
					goto __obf_state_994_6;
				}
				goto IL_00e3;
			__obf_state_994_9:
				if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
				{
					goto __obf_state_994_1;
				}
				goto IL_00a9;
			__obf_state_994_2:
				if (!MemoryPackFormatterProvider.IsRegistered<PlayCutsceneNode[]>())
				{
					goto __obf_state_994_0;
				}
				goto IL_004a;
			__obf_state_994_3:
				if (!MemoryPackFormatterProvider.IsRegistered<EDialogueStopType>())
				{
					goto __obf_state_994_4;
				}
				return;
			__obf_state_994_5:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					goto IL_00cd;
				}
			IL_00e3:
				goto __obf_state_994_2;
			IL_00a9:
				goto __obf_state_994_3;
			IL_004a:
				goto __obf_state_994_8;
			IL_00cd:
				goto __obf_state_994_9;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PlayCutsceneNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (19) : ExprUtility.Add((-603827156), (603827175)));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteString(value.res);
			writer.WriteUnmanaged(in value.sceneID, in value.bIsA2C, in value.canSkip, in value.sceneGroupId, in value.canTimeout);
			writer.WriteValue(in value.choiceIds);
			writer.WriteValue(in value.choiceNames);
			writer.WriteUnmanaged(in value.stopType, in value.nodeIndex, in value.GraphIndex);
			writer.WriteValue(in value.HideGoList);
			writer.WriteValue(in value.ShowGoList);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref PlayCutsceneNode? value)
		{
			int num = 117;
			int graphIndex = default;
			int num4 = default;
			List<string> list2 = default;
			byte b = default;
			bool flag2 = default;
			bool flag3 = default;
			List<string> list = default;
			EDialogueStopType eDialogueStopType = default;
			byte b2 = default;
			int num6 = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int num3 = default;
			int num2 = default;
			bool flag = default;
			List<string> hideGoList = default;
			List<string> showGoList = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text3 = default;
			string text2 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 13:
					value.GraphIndex = graphIndex;
					goto IL_055d;
				case 25:
					value.nodeIndex = num4;
					goto IL_115d;
				case 118:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list2)));
					if (b != 13)
					{
						num = 45;
						break;
					}
					goto IL_1647;
				case 101:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 10)
					{
						num = 19;
						break;
					}
					goto IL_1647;
				case 64:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 95;
						break;
					}
					goto IL_0592;
				case 12:
					if (17 <= b)
					{
						num = 13;
						break;
					}
					goto IL_055d;
				case 2:
					value.choiceIds = list2;
					goto IL_0f1d;
				case 62:
					if (5 <= b)
					{
						num = 86;
						break;
					}
					goto IL_091c;
				case 102:
					if (13 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0f1d;
				case 0:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 20;
						break;
					}
					goto IL_1647;
				case 67:
					if (19 <= b)
					{
						num = 78;
						break;
					}
					return;
				case 88:
					value.choiceIds = list2;
					goto IL_1169;
				case 52:
					if ((12) <= b)
					{
						num = 115;
						break;
					}
					goto IL_0ab6;
				case 82:
					value.bIsA2C = flag3;
					goto IL_0237;
				case 72:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 91;
						break;
					}
					goto IL_1647;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 16)
					{
						num = 28;
						break;
					}
					goto IL_1647;
				case 33:
					if (16 <= b)
					{
						num = 122;
						break;
					}
					goto IL_079c;
				case 40:
					value.choiceNames = list;
					goto IL_0348;
				case 108:
					value.stopType = eDialogueStopType;
					goto IL_143a;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					if (b != 17)
					{
						num = 107;
						break;
					}
					goto IL_1647;
				case 97:
					b2 = (byte)num6;
					num = ((b == b2) ? 26 : 38);
					break;
				case 116:
					value.canSkip = flag2;
					goto IL_0e33;
				case 50:
					if (6 <= b)
					{
						num = 83;
						break;
					}
					goto IL_154b;
				case 10:
					num = ((value == null) ? 119 : 58);
					break;
				case 81:
					if (17 <= b)
					{
						num = 114;
						break;
					}
					goto IL_028f;
				case 100:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list2)));
					if (b != 13)
					{
						num = 34;
						break;
					}
					goto IL_1647;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != ExprUtility.Add((1343776737), (-1343776723)))
					{
						num = 35;
						break;
					}
					goto IL_1647;
				case 113:
					if (2 <= b)
					{
						num = 126;
						break;
					}
					goto IL_0d78;
				case 68:
					if (3 <= b)
					{
						num = 77;
						break;
					}
					goto IL_12bc;
				case 43:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 9)
					{
						num = 15;
						break;
					}
					goto IL_1647;
				case 106:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(PlayCutsceneNode)), ((b2)), ((b)));
					return;
				case 61:
					value._UID = uID;
					goto IL_15fc;
				case 39:
					if (16 <= b)
					{
						num = 25;
						break;
					}
					goto IL_115d;
				case 120:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, bool, bool, int, bool>(out *(int*)((UIntPtr)(&num3)), out *(bool*)((UIntPtr)(&flag3)), out *(bool*)((UIntPtr)(&flag2)), out *(int*)((UIntPtr)(&num2)), out *(bool*)((UIntPtr)(&flag)));
					list2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EDialogueStopType, int, int>(out *(EDialogueStopType*)((UIntPtr)(&eDialogueStopType)), out *(int*)((UIntPtr)(&num4)), out *(int*)((UIntPtr)(&graphIndex)));
					hideGoList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					showGoList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					goto IL_0b0d;
				case 29:
					if (4 <= b)
					{
						num = 23;
						break;
					}
					goto IL_08e0;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != 9)
					{
						num = 101;
						break;
					}
					goto IL_1647;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 8)
					{
						num = 43;
						break;
					}
					goto IL_1647;
				case 42:
					if (ExprUtility.Add((-603827156), (603827175)) <= b)
					{
						num = 94;
						break;
					}
					return;
				case 95:
					value.canTimeout = flag;
					goto IL_0592;
				case 126:
					value._name = text;
					goto IL_0d78;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 70;
						break;
					}
					goto IL_1647;
				case 91:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 6;
						break;
					}
					goto IL_1647;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 10)
					{
						num = 65;
						break;
					}
					goto IL_1647;
				case 22:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 75;
						break;
					}
					goto IL_1647;
				case 128:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != (12))
					{
						num = 100;
						break;
					}
					goto IL_1647;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 18;
						break;
					}
					goto IL_1647;
				case 94:
					value.ShowGoList = showGoList;
					return;
				case 70:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 36;
						break;
					}
					goto IL_1647;
				case 89:
					value.canSkip = flag2;
					goto IL_0dd6;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					if (b != 17)
					{
						num = 96;
						break;
					}
					goto IL_1647;
				case 46:
					if (7 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0b87;
				case 129:
					value.bIsA2C = flag3;
					goto IL_0c88;
				case 11:
					value._inputPortValues = inputPortValues;
					goto IL_1290;
				case 14:
					if (8 <= b)
					{
						num = 124;
						break;
					}
					goto IL_0fb0;
				case 119:
					uID = null;
					text = null;
					grouptag = null;
					text3 = null;
					iD = 0;
					inputPortValues = null;
					text2 = null;
					num3 = 0;
					flag3 = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					list2 = null;
					list = null;
					eDialogueStopType = (EDialogueStopType)(0);
					num4 = ExprUtility.Multiply((-1691519837), (0));
					graphIndex = 0;
					hideGoList = null;
					showGoList = null;
					goto IL_075b;
				case 23:
					value._tag = text3;
					goto IL_08e0;
				case 74:
					if (value == null)
					{
						goto IL_0b0d;
					}
					goto IL_1614;
				case 103:
					if (6 <= b)
					{
						num = 11;
						break;
					}
					goto IL_1290;
				case 48:
					value.HideGoList = hideGoList;
					goto IL_15d6;
				case 57:
					value._name = text;
					goto IL_0928;
				case 83:
					value._inputPortValues = inputPortValues;
					goto IL_154b;
				case 90:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 72;
						break;
					}
					goto IL_1647;
				case 114:
					value.GraphIndex = graphIndex;
					goto IL_028f;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EDialogueStopType>(out *(EDialogueStopType*)((UIntPtr)(&eDialogueStopType)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 31;
						break;
					}
					goto IL_1647;
				case 71:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 8)
					{
						num = 4;
						break;
					}
					goto IL_1647;
				case 127:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EDialogueStopType>(out *(EDialogueStopType*)((UIntPtr)(&eDialogueStopType)));
					if (b != (0x7FE0CA88 ^ 2145438343))
					{
						num = 7;
						break;
					}
					goto IL_1647;
				case 112:
					value = new PlayCutsceneNode();
					num = (MemoryPackSerializer.release ? 24 : 49);
					break;
				case 21:
					value._UID = uID;
					goto IL_0934;
				case 84:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 116;
						break;
					}
					goto IL_0e33;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 125 : 47);
					}
					else
					{
						num = 92;
					}
					break;
				case 54:
					if (ExprUtility.Add((1343776737), (-1343776723)) <= b)
					{
						num = 40;
						break;
					}
					goto IL_0348;
				case 78:
					value.ShowGoList = showGoList;
					return;
				case 38:
					num = ((b <= b2) ? 10 : 106);
					break;
				case 79:
					value.sceneID = num3;
					goto IL_0ede;
				case 86:
					value._ID = iD;
					goto IL_091c;
				case 96:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					if (b != 18)
					{
						num = 59;
						break;
					}
					goto IL_1647;
				case 125:
					num5 = 19;
					goto IL_16f8;
				case 26:
					num = ((value == null) ? 120 : 3);
					break;
				case 76:
					if (11 <= b)
					{
						num = 123;
						break;
					}
					goto IL_0d1a;
				case 49:
					if ((1) <= b)
					{
						num = 61;
						break;
					}
					goto IL_15fc;
				case 85:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 71;
						break;
					}
					goto IL_1647;
				case 63:
					if (18 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0940;
				case 105:
					value._tag = text3;
					goto IL_133c;
				case 123:
					value.sceneGroupId = num2;
					goto IL_0d1a;
				case 16:
					value._ID = iD;
					goto IL_08c8;
				case 107:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					if (b != 18)
					{
						num = 1;
						break;
					}
					goto IL_1647;
				case 104:
					if (13 <= b)
					{
						num = 88;
						break;
					}
					goto IL_1169;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != 14)
					{
						num = 127;
						break;
					}
					goto IL_1647;
				case 121:
					value._grouptag = grouptag;
					goto IL_04f9;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 16)
					{
						num = 30;
						break;
					}
					goto IL_1647;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 85;
						break;
					}
					goto IL_1647;
				case 80:
					if (8 <= b)
					{
						num = 79;
						break;
					}
					goto IL_0ede;
				case 122:
					value.nodeIndex = num4;
					goto IL_079c;
				case 65:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 128;
						break;
					}
					goto IL_1647;
				case 109:
					if (9 <= b)
					{
						num = 129;
						break;
					}
					goto IL_0c88;
				case 93:
					if (11 <= b)
					{
						num = 56;
						break;
					}
					goto IL_0cad;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 17;
						break;
					}
					goto IL_1647;
				case 3:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text3 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text2 = value.res;
					num3 = value.sceneID;
					flag3 = value.bIsA2C;
					flag2 = value.canSkip;
					num2 = value.sceneGroupId;
					flag = value.canTimeout;
					list2 = value.choiceIds;
					list = value.choiceNames;
					eDialogueStopType = value.stopType;
					num4 = value.nodeIndex;
					graphIndex = value.GraphIndex;
					hideGoList = value.HideGoList;
					showGoList = value.ShowGoList;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EDialogueStopType>(out *(EDialogueStopType*)((UIntPtr)(&eDialogueStopType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					goto IL_1614;
				case 99:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 110;
						break;
					}
					goto IL_1363;
				case 124:
					value.sceneID = num3;
					goto IL_0fb0;
				case 111:
					if (3 <= b)
					{
						num = 121;
						break;
					}
					goto IL_04f9;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 118;
						break;
					}
					goto IL_1647;
				case 6:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 53;
						break;
					}
					goto IL_1647;
				case 60:
					if (4 <= b)
					{
						num = 105;
						break;
					}
					goto IL_133c;
				case 32:
					if (10 <= b)
					{
						num = 89;
						break;
					}
					goto IL_0dd6;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					_ = 19;
					goto IL_1647;
				case 66:
					if (9 <= b)
					{
						num = 82;
						break;
					}
					goto IL_0237;
				case 55:
					value.res = text2;
					goto IL_0b87;
				case 47:
					num5 = 19;
					goto IL_16f8;
				case 73:
					if (5 <= b)
					{
						num = 16;
						break;
					}
					goto IL_08c8;
				case 9:
					value.HideGoList = hideGoList;
					goto IL_0940;
				case 5:
					if (2 <= b)
					{
						num = 57;
						break;
					}
					goto IL_0928;
				case 87:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text3;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.res = text2;
					value.sceneID = num3;
					value.bIsA2C = flag3;
					value.canSkip = flag2;
					value.sceneGroupId = num2;
					value.canTimeout = flag;
					value.choiceIds = list2;
					value.choiceNames = list;
					value.stopType = eDialogueStopType;
					value.nodeIndex = num4;
					value.GraphIndex = graphIndex;
					value.HideGoList = hideGoList;
					value.ShowGoList = showGoList;
					return;
				case 24:
					if ((1) <= b)
					{
						num = 21;
						break;
					}
					goto IL_0934;
				case 51:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 0;
						break;
					}
					goto IL_1647;
				case 58:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text3 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text2 = value.res;
					num3 = value.sceneID;
					flag3 = value.bIsA2C;
					flag2 = value.canSkip;
					num2 = value.sceneGroupId;
					flag = value.canTimeout;
					list2 = value.choiceIds;
					list = value.choiceNames;
					eDialogueStopType = value.stopType;
					num4 = value.nodeIndex;
					graphIndex = value.GraphIndex;
					hideGoList = value.HideGoList;
					showGoList = value.ShowGoList;
					goto IL_075b;
				case 44:
					value.choiceNames = list;
					goto IL_05aa;
				case 69:
					if (14 <= b)
					{
						num = 44;
						break;
					}
					goto IL_05aa;
				case 41:
					value.res = text2;
					goto IL_1234;
				case 92:
					value = null;
					return;
				case 75:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 51;
						break;
					}
					goto IL_1647;
				case 27:
					if (18 <= b)
					{
						num = 48;
						break;
					}
					goto IL_15d6;
				case 77:
					value._grouptag = grouptag;
					goto IL_12bc;
				case 115:
					value.canTimeout = flag;
					goto IL_0ab6;
				case 98:
					if (7 <= b)
					{
						num = 41;
						break;
					}
					goto IL_1234;
				case 56:
					value.sceneGroupId = num2;
					goto IL_0cad;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 11)
					{
						num = 37;
						break;
					}
					goto IL_1647;
				case 110:
					value.stopType = eDialogueStopType;
					goto IL_1363;
				case 8:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 108;
						break;
					}
					goto IL_143a;
				case 59:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
						if (b != 19)
						{
						}
						goto IL_1647;
					}
					IL_1234:
					num = 14;
					break;
					IL_05aa:
					num = 8;
					break;
					IL_0ab6:
					num = 104;
					break;
					IL_1169:
					num = 54;
					break;
					IL_08e0:
					num = 73;
					break;
					IL_0b0d:
					num = 112;
					break;
					IL_1363:
					num = 33;
					break;
					IL_15fc:
					num = 5;
					break;
					IL_0cad:
					num = 64;
					break;
					IL_04f9:
					num = 29;
					break;
					IL_12bc:
					num = 60;
					break;
					IL_08c8:
					num = 50;
					break;
					IL_133c:
					num = 62;
					break;
					IL_0d78:
					num = 68;
					break;
					IL_0940:
					num = 42;
					break;
					IL_0d1a:
					num = 52;
					break;
					IL_055d:
					num = 63;
					break;
					IL_16f8:
					num6 = num5;
					num = 97;
					break;
					IL_0ede:
					num = 109;
					break;
					IL_028f:
					num = 27;
					break;
					IL_1647:
					num = 74;
					break;
					IL_091c:
					num = 103;
					break;
					IL_154b:
					num = 46;
					break;
					IL_0934:
					num = 113;
					break;
					IL_0e33:
					num = 93;
					break;
					IL_0f1d:
					num = 69;
					break;
					IL_0928:
					num = 111;
					break;
					IL_15d6:
					num = 67;
					break;
					IL_1614:
					num = 87;
					break;
					IL_075b:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 22 : 90);
						break;
					}
					goto IL_1647;
					IL_143a:
					num = 39;
					break;
					IL_0348:
					num = 99;
					break;
					IL_0fb0:
					num = 66;
					break;
					IL_1290:
					num = 98;
					break;
					IL_0c88:
					num = 32;
					break;
					IL_0b87:
					num = 80;
					break;
					IL_079c:
					num = 12;
					break;
					IL_0dd6:
					num = 76;
					break;
					IL_115d:
					num = 81;
					break;
					IL_0592:
					num = 102;
					break;
					IL_0237:
					num = 84;
					break;
				}
			}
		}
	}
}
