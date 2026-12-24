namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("对话&气泡节点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[StoryType(2, 0)]
	[Color("E79038", "009038")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class DialogueNode : CutsceneNodeBase, ILoadSceneNode, IStoryAwakePreload, ISkipableNode, IStoryDynamicOptionNode, IMemoryPackable<DialogueNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class DialogueNodeFormatter : MemoryPackFormatter<DialogueNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DialogueNode value)
			{
				DialogueNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DialogueNode value)
			{
				DialogueNode.Deserialize(ref reader, ref value);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <StoryAwakePreLoad>d__60 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DialogueNode <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DialogueNode dialogueNode = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(DialogueUtil.PrewarmScene((((DialogueNode)(dialogueNode)).LoadSceneID)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00de;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00de;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00de:
							num2 = 1;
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
				<>1__state = -2;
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

		[fsSerializeAs("choiceNames")]
		[MemoryPackOrder(1)]
		[HideInInspector]
		public List<string> choiceNams = new List<string>();

		[fsSerializeAs("sceneID")]
		[MemoryPackOrder(2)]
		[HideInInspector]
		public int sceneID;

		[fsSerializeAs("sceneGroupId")]
		[MemoryPackOrder(15)]
		[HideInInspector]
		public int sceneGroupId;

		[fsSerializeAs("characterSceneID")]
		[MemoryPackOrder(2)]
		[HideInInspector]
		public List<CharacterOpenScene> characterSceneID = new List<CharacterOpenScene>();

		[fsSerializeAs("characterSlots")]
		[MemoryPackOrder(3)]
		[Game.Base.UniScript.CanvasCore.Design.Name("角色站位编辑", 0)]
		public List<CharacterSlot> characterSlots = new List<CharacterSlot>();

		[fsSerializeAs("choiceIds")]
		[MemoryPackOrder(4)]
		[HideInInspector]
		public List<string> choiceIds = new List<string>();

		[fsSerializeAs("canSkip")]
		[MemoryPackOrder(5)]
		[Game.Base.UniScript.CanvasCore.Design.Name("剧情可跳过", 0)]
		public bool canSkip = (byte)(1) != 0;

		[fsSerializeAs("hideSkipBtn")]
		[MemoryPackOrder(6)]
		[Game.Base.UniScript.CanvasCore.Design.Name("隐藏跳过按钮", 0)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("canSkip", 1)]
		public bool hideSkipBtn;

		[HideInInspector]
		[fsSerializeAs("canTimeout")]
		[MemoryPackOrder(7)]
		[Game.Base.UniScript.CanvasCore.Design.Name("剧情可超时", 0)]
		public bool canTimeout;

		[HideInInspector]
		[fsSerializeAs("LoadingID")]
		[MemoryPackOrder(8)]
		public int LoadingID;

		[HideInInspector]
		[fsSerializeAs("stopType")]
		[MemoryPackOrder(10)]
		public EDialogueStopType stopType = (EDialogueStopType)2;

		[fsSerializeAs("canRepeat")]
		[MemoryPackOrder(11)]
		[Game.Base.UniScript.CanvasCore.Design.Name("节点可重复进入", 0)]
		public bool canRepeat;

		[fsSerializeAs("repeatChoice")]
		[MemoryPackOrder(12)]
		[Game.Base.UniScript.CanvasCore.Design.Name("记录已选选项", 0)]
		public bool repeatChoice;

		[fsSerializeAs("repeatChoiceHideButton")]
		[MemoryPackOrder(13)]
		[Game.Base.UniScript.CanvasCore.Design.Name("隐藏已选选项", 0)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("repeatChoice", 1)]
		public bool repeatChoiceHide;

		[HideInInspector]
		[fsSerializeAs("CharacterConfigs")]
		[Game.Base.UniScript.CanvasCore.Design.Name("角色配置", 0)]
		[MemoryPackOrder(14)]
		public Dictionary<IPCharacterEnum, int> CharacterConfigs = new Dictionary<IPCharacterEnum, int>();

		[fsSerializeAs("branchNames")]
		[MemoryPackOrder(15)]
		[HideInInspector]
		public List<string> branchNames = new List<string>();

		[fsSerializeAs("branchIDs")]
		[MemoryPackOrder(16)]
		[HideInInspector]
		public List<string> branchIDs = new List<string>();

		[NonSerialized]
		public FlowOutput skipOutput;

		[NonSerialized]
		public FlowOutput timeout;

		[NonSerialized]
		public Dictionary<int, FlowOutput> outSelectionDict;

		[NonSerialized]
		public Dictionary<string, FlowOutput> outBranchFlows;

		public Flow cachedFlow;

		public int index;

		public List<IDialogueStep> stepActions;

		public List<int> hasChoiceIds = new List<int>();

		public int selectIdx = -1;

		[NonSerialized]
		public bool IsSkipped;

		[NonSerialized]
		public string waitPanelCloseName;

		[NonSerialized]
		public ETTask waitPanelCloseTcs;

		[NonSerialized]
		public ETTask loadSceneTcs;

		public bool NeedStoryAwakePreLoad => ((DialogueNode)(this)).LoadSceneID > ExprUtility.Multiply((-1691519837), (0));

		public int LoadSceneID
		{
			get
			{
				int num = 2;
				ET.Scene scene = default;
				StoryComponent storyComponent = default;
				int result = default;
				object obj = default;
				CharacterOpenScene current = default;
				while (true)
				{
					object obj2;
					switch (num)
					{
					case 1:
						obj2 = ((Entity)(scene)).GetComponent<StoryComponent>();
						goto IL_00b4;
					case 0:
						if (((StoryComponent)(storyComponent)).CharacterSlots.Count > 0)
						{
							num = 3;
							continue;
						}
						break;
					default:
					{
						result = sceneID;
						ET.Scene clientScene = YIUIComponent.ClientScene;
						if (clientScene == null)
						{
							scene = clientScene;
							num = 4;
						}
						else
						{
							scene = clientScene;
							num = 1;
						}
						continue;
					}
					case 4:
						obj2 = null;
						goto IL_00b4;
					case 5:
						storyComponent = (StoryComponent)obj;
						if (storyComponent != null)
						{
							num = 0;
							continue;
						}
						break;
					case 3:
						{
							IPCharacterEnum iPCharacterEnum = ((CharacterTeamSlot)(((StoryComponent)(storyComponent)).CharacterSlots[0])).GetCharacterEnum();
							List<CharacterOpenScene>.Enumerator enumerator = characterSceneID.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0132:
									num = 2;
									while (true)
									{
										switch (num)
										{
										case 1:
											result = current.sceneID;
											goto end_IL_00fd;
										case 2:
											if (!enumerator.MoveNext())
											{
												goto end_IL_00fd;
											}
											num = 0;
											continue;
										}
										current = enumerator.Current;
										if (current.characterIP == iPCharacterEnum)
										{
											num = 1;
											continue;
										}
										goto IL_0132;
										continue;
										end_IL_00fd:
										break;
									}
									break;
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							break;
						}
						IL_00b4:
						obj = obj2;
						num = 5;
						continue;
					}
					break;
				}
				return result;
			}
		}

		public int LoadSceneStateId
		{
			get
			{
				int num = 0;
				StoryComponent storyComponent = default;
				int sceneStateId = default;
				ET.Scene scene = default;
				object obj2 = default;
				CharacterOpenScene current = default;
				while (true)
				{
					object obj;
					switch (num)
					{
					case 1:
						if (((StoryComponent)(storyComponent)).CharacterSlots.Count > 0)
						{
							num = 3;
							continue;
						}
						break;
					case 4:
						obj = null;
						goto IL_00b1;
					default:
					{
						sceneStateId = sceneGroupId;
						ET.Scene clientScene = YIUIComponent.ClientScene;
						if (clientScene == null)
						{
							scene = clientScene;
							num = 4;
						}
						else
						{
							scene = clientScene;
							num = 5;
						}
						continue;
					}
					case 2:
						storyComponent = (StoryComponent)obj2;
						if (storyComponent != null)
						{
							num = 1;
							continue;
						}
						break;
					case 5:
						obj = ((Entity)(scene)).GetComponent<StoryComponent>();
						goto IL_00b1;
					case 3:
						{
							IPCharacterEnum iPCharacterEnum = ((CharacterTeamSlot)(((StoryComponent)(storyComponent)).CharacterSlots[0])).GetCharacterEnum();
							List<CharacterOpenScene>.Enumerator enumerator = characterSceneID.GetEnumerator();
							try
							{
								while (true)
								{
									IL_010f:
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 1:
											if (enumerator.MoveNext())
											{
												num = 2;
												continue;
											}
											goto end_IL_00fa;
										case 0:
											sceneStateId = current.sceneStateId;
											goto end_IL_00fa;
										}
										current = enumerator.Current;
										if (current.characterIP == iPCharacterEnum)
										{
											num = 0;
											continue;
										}
										goto IL_010f;
										continue;
										end_IL_00fa:
										break;
									}
									break;
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							break;
						}
						IL_00b1:
						obj2 = obj;
						num = 2;
						continue;
					}
					break;
				}
				return sceneStateId;
			}
		}

		public string LoadSceneReason { get; set; }

		public override string name
		{
			get
			{
				TriggerGraph triggerGraph = default;
				string text = default;
								goto __obf_state_939_default;
				__obf_state_939_0:
					if (triggerGraph.storyType == 2)
					{
						goto __obf_state_939_1;
					}
					goto IL_003d;
				__obf_state_939_1:
					text = "气泡节点";
					goto IL_0099;
				__obf_state_939_default:
					{
						TraceRt.ViewEnter((290074125));
						string text2 = ((Node)(this)).name;
						TraceRt.ViewExit();
						text = text2;
						triggerGraph = ((Node)(this)).graph as TriggerGraph;
						if (triggerGraph != null)
						{
							goto __obf_state_939_0;
						}
						goto IL_003d;
					}
				__obf_state_939_2:
					{
						return ZString.Concat((string)(text), (string)(ZString.Format((string)(" [{0}]"), (string)(((DialogueNode)(this)).GetViewName()))));
					}
				IL_003d:
					text = "对话节点";
					goto IL_0099;
				IL_0099:
					goto __obf_state_939_2;


			}
		}

		public override bool blockOnPrepare => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		protected override bool ShowGoListInInspector => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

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

		public string GetViewName()
		{
			return res;
		}

		public int GetSlotLightTemplateID(int slotID)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0026;
				case 5:
					num = ((characterSlots[num2].SpeakerPosition == (SpeakerPosition)slotID) ? 4 : 3);
					break;
				case 4:
					return characterSlots[num2].LightTemplateID;
				case 0:
					num = ((num2 < characterSlots.Count) ? 5 : 1);
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0026;
				case 1:
					{
						return ExprUtility.Multiply((-1691519837), (0));
					}
					IL_0026:
					num = 0;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<StoryAwakePreLoad>d__60))]
		public unsafe ETTask StoryAwakePreLoad()
		{
			<StoryAwakePreLoad>d__60 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DialogueNode.<StoryAwakePreLoad>d__60*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void GatherDynamicPoolID(List<int> poolIDs)
		{
			int num = 13;
			int num3 = default;
			DialogueText dialogueText = default;
			IDialogueChoiceStep dialogueChoiceStep = default;
			IDialogueChoiceStep dialogueChoiceStep2 = default;
			CDialogueChoice cDialogueChoice = default;
			int result = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (num3 >= ((DialogueText)(dialogueText)).Choices.Count)
					{
						return;
					}
					num = 1;
					continue;
				case 0:
					dialogueChoiceStep = dialogueChoiceStep2;
					goto IL_015f;
				case 14:
					if (((IDialogueChoiceStep)(dialogueChoiceStep2)).HasChoice)
					{
						num = 0;
						continue;
					}
					goto IL_020d;
				case 12:
					int.TryParse(((CDialogueChoice)(cDialogueChoice)).ChoiceParam, out result);
					if (result != 0)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					cDialogueChoice = ((DialogueText)(dialogueText)).Choices[num3];
					if (((CDialogueChoice)(cDialogueChoice)).ChoiceType == 3)
					{
						num = 12;
						continue;
					}
					break;
				case 4:
					dialogueChoiceStep2 = stepActions[num2] as IDialogueChoiceStep;
					if (dialogueChoiceStep2 != null)
					{
						num = 14;
						continue;
					}
					goto IL_020d;
				case 10:
					dialogueChoiceStep = null;
					num2 = stepActions.Count - (1);
					goto IL_0059;
				case 11:
					num3 += 1;
					goto IL_0134;
				case 6:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0134;
				case 2:
					if (((DialogueText)(dialogueText)).UI != (UIType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return;
					}
					num = 6;
					continue;
				default:
					if (stepActions == null)
					{
						return;
					}
					num = 10;
					continue;
				case 9:
					if (num2 >= 0)
					{
						num = 4;
						continue;
					}
					goto IL_015f;
				case 3:
					poolIDs.Add(result);
					break;
				case 8:
					dialogueText = ((IDialogueChoiceStep)(dialogueChoiceStep)).GetChoiceDialogueCfg();
					if (dialogueText == null)
					{
						return;
					}
					num = 2;
					continue;
				case 5:
					{
						num2 -= 1;
						goto IL_0059;
					}
					IL_015f:
					if (dialogueChoiceStep != null)
					{
						num = 8;
						continue;
					}
					return;
					IL_0134:
					num = 7;
					continue;
					IL_0059:
					num = 9;
					continue;
					IL_020d:
					num = 5;
					continue;
				}
				num = 11;
			}
		}

		static DialogueNode()
		{
			DialogueNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_940_default;
			__obf_state_940_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<IPCharacterEnum>)(new UnmanagedFormatter<IPCharacterEnum>()));
				return;
			__obf_state_940_default:
				if (!MemoryPackFormatterProvider.IsRegistered<DialogueNode>())
				{
					goto __obf_state_940_14;
				}
				goto IL_0180;
			__obf_state_940_5:
				if (!MemoryPackFormatterProvider.IsRegistered<IPCharacterEnum>())
				{
					goto __obf_state_940_0;
				}
				return;
			__obf_state_940_12:
				if (!MemoryPackFormatterProvider.IsRegistered<List<CharacterSlot>>())
				{
					goto __obf_state_940_15;
				}
				goto IL_018b;
			__obf_state_940_11:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_940_7;
				}
				goto IL_01a1;
			__obf_state_940_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DialogueNode[]>)(new ArrayFormatter<DialogueNode>()));
				goto IL_01fb;
			__obf_state_940_13:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<EDialogueStopType>)(new UnmanagedFormatter<EDialogueStopType>()));
				goto IL_008e;
			__obf_state_940_8:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<IPCharacterEnum, int>>())
				{
					goto __obf_state_940_6;
				}
				goto IL_012f;
			__obf_state_940_2:
				if (!MemoryPackFormatterProvider.IsRegistered<DialogueNode[]>())
				{
					goto __obf_state_940_3;
				}
				goto IL_01fb;
			__obf_state_940_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
				goto IL_00cc;
			__obf_state_940_10:
				if (!MemoryPackFormatterProvider.IsRegistered<List<CharacterOpenScene>>())
				{
					goto __obf_state_940_16;
				}
				goto IL_0056;
			__obf_state_940_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_01a1;
			__obf_state_940_9:
				if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
				{
					goto __obf_state_940_1;
				}
				goto IL_00cc;
			__obf_state_940_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<IPCharacterEnum, int>>)(new DictionaryFormatter<IPCharacterEnum, int>()));
				goto IL_012f;
			__obf_state_940_15:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<CharacterSlot>>)(new ListFormatter<CharacterSlot>()));
				goto IL_018b;
			__obf_state_940_16:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<CharacterOpenScene>>)(new ListFormatter<CharacterOpenScene>()));
				goto IL_0056;
			__obf_state_940_17:
				if (!MemoryPackFormatterProvider.IsRegistered<EDialogueStopType>())
				{
					goto __obf_state_940_13;
				}
				goto IL_008e;
			__obf_state_940_14:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<DialogueNode>)(new DialogueNodeFormatter()));
					goto IL_0180;
				}
			IL_018b:
				goto __obf_state_940_17;
			IL_0056:
				goto __obf_state_940_12;
			IL_00cc:
				goto __obf_state_940_10;
			IL_0180:
				goto __obf_state_940_2;
			IL_012f:
				goto __obf_state_940_5;
			IL_008e:
				goto __obf_state_940_8;
			IL_01fb:
				goto __obf_state_940_11;
			IL_01a1:
				goto __obf_state_940_9;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DialogueNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 28 : 28);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteString(value.res);
			writer.WriteValue(in value.choiceNams);
			writer.WriteUnmanaged(in value.sceneID);
			ListFormatter.SerializePackable(ref writer, value.characterSceneID);
			ListFormatter.SerializePackable(ref writer, value.characterSlots);
			writer.WriteValue(in value.choiceIds);
			writer.WriteUnmanaged(in value.canSkip, in value.hideSkipBtn, in value.canTimeout, in value.LoadingID, in value.stopType, in value.canRepeat, in value.repeatChoice, in value.repeatChoiceHide);
			writer.WriteValue(in value.CharacterConfigs);
			writer.WriteUnmanaged(in value.sceneGroupId);
			writer.WriteValue(in value.branchNames);
			writer.WriteValue(in value.branchIDs);
			writer.WriteUnmanaged(in value.nodeIndex, in value.GraphIndex);
			writer.WriteValue(in value.HideGoList);
			writer.WriteValue(in value.ShowGoList);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DialogueNode? value)
		{
			int num = 79;
			List<string> list5 = default;
			int num4 = default;
			List<string> showGoList = default;
			byte b = default;
			List<string> list4 = default;
			Dictionary<IPCharacterEnum, int> characterConfigs = default;
			bool flag3 = default;
			int graphIndex = default;
			List<string> hideGoList = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			List<string> list = default;
			int num2 = default;
			List<CharacterOpenScene> list2 = default;
			List<CharacterSlot> list3 = default;
			bool flag = default;
			bool flag2 = default;
			int loadingID = default;
			EDialogueStopType eDialogueStopType = default;
			bool flag4 = default;
			bool flag5 = default;
			bool flag6 = default;
			int num3 = default;
			List<string> list6 = default;
			byte b2 = default;
			int num5 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			string text3 = default;
			while (true)
			{
				switch (num)
				{
				case 91:
					value.branchNames = list5;
					goto IL_0f40;
				case 167:
					value.nodeIndex = num4;
					goto IL_0aab;
				case 164:
					value.ShowGoList = showGoList;
					return;
				case 2:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 5;
						break;
					}
					goto IL_127c;
				case 27:
					if (ExprUtility.Add((-225272162), (225272183)) <= b)
					{
						num = 8;
						break;
					}
					goto IL_0594;
				case 7:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 36;
						break;
					}
					goto IL_127c;
				case 89:
					value.branchNames = list5;
					goto IL_1ee3;
				case 174:
					value.nodeIndex = num4;
					goto IL_10c5;
				case 110:
					value.choiceIds = list4;
					goto IL_1db1;
				case 70:
					if ((0x7FE0CA88 ^ 2145438343) <= b)
					{
						num = 145;
						break;
					}
					goto IL_0a49;
				case 157:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<IPCharacterEnum, int>?*)((UIntPtr)(&characterConfigs)));
					if (b != 21)
					{
						num = 101;
						break;
					}
					goto IL_127c;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 19;
						break;
					}
					goto IL_127c;
				case 128:
					value.GraphIndex = graphIndex;
					goto IL_142f;
				case 178:
					if ((12) <= b)
					{
						num = 110;
						break;
					}
					goto IL_1db1;
				case 21:
					value.HideGoList = hideGoList;
					goto IL_15c6;
				case 18:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					text3 = null;
					list = null;
					num2 = 0;
					list2 = null;
					list3 = null;
					list4 = null;
					flag = (byte)(0) != 0;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					loadingID = 0;
					eDialogueStopType = (EDialogueStopType)(0);
					flag4 = (byte)(0) != 0;
					flag5 = (byte)(0) != 0;
					flag6 = (byte)(0) != 0;
					characterConfigs = null;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					list5 = null;
					list6 = null;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					graphIndex = 0;
					hideGoList = null;
					showGoList = null;
					goto IL_1eaa;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != ExprUtility.Add((1343776737), (-1343776723)))
					{
						num = 48;
						break;
					}
					goto IL_127c;
				case 133:
					if (17 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0f6a;
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					if (b != ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 38;
						break;
					}
					goto IL_127c;
				case 23:
					value.stopType = eDialogueStopType;
					goto IL_0f6a;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&loadingID)));
					if (b != 16)
					{
						num = 40;
						break;
					}
					goto IL_127c;
				case 90:
					b2 = (byte)num5;
					num = ((b != b2) ? 156 : 109);
					break;
				case 34:
					if (3 <= b)
					{
						num = 108;
						break;
					}
					goto IL_0be9;
				case 9:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text3 = value.res;
					list = value.choiceNams;
					num2 = value.sceneID;
					list2 = value.characterSceneID;
					list3 = value.characterSlots;
					list4 = value.choiceIds;
					flag = value.canSkip;
					flag2 = value.hideSkipBtn;
					flag3 = value.canTimeout;
					loadingID = value.LoadingID;
					eDialogueStopType = value.stopType;
					flag4 = value.canRepeat;
					flag5 = value.repeatChoice;
					flag6 = value.repeatChoiceHide;
					characterConfigs = value.CharacterConfigs;
					num3 = value.sceneGroupId;
					list5 = value.branchNames;
					list6 = value.branchIDs;
					num4 = value.nodeIndex;
					graphIndex = value.GraphIndex;
					hideGoList = value.HideGoList;
					showGoList = value.ShowGoList;
					goto IL_1eaa;
				case 50:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 2;
						break;
					}
					goto IL_127c;
				case 80:
					value._inputPortValues = inputPortValues;
					goto IL_2077;
				case 175:
					if (18 <= b)
					{
						num = 20;
						break;
					}
					goto IL_1d2c;
				case 115:
					value.sceneGroupId = num3;
					goto IL_1128;
				case 97:
					value._inputPortValues = inputPortValues;
					goto IL_1300;
				case 14:
					value.repeatChoiceHide = flag6;
					goto IL_0ce1;
				case 5:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 13;
						break;
					}
					goto IL_127c;
				case 77:
					if (9 <= b)
					{
						num = 55;
						break;
					}
					goto IL_083a;
				case 67:
					value.CharacterConfigs = characterConfigs;
					goto IL_11e3;
				case 22:
					if (ExprUtility.Xor((2145438344), (2145438343)) <= b)
					{
						num = 134;
						break;
					}
					goto IL_0bdd;
				case 11:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(DialogueNode)), ((b2)), ((b)));
					return;
				case 56:
					value.repeatChoiceHide = flag6;
					goto IL_0acf;
				case 154:
					ListFormatter.DeserializePackable(ref reader, ref *(List<CharacterSlot?>?*)((UIntPtr)(&list3)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 172;
						break;
					}
					goto IL_127c;
				case 166:
					if ((1) <= b)
					{
						num = 171;
						break;
					}
					goto IL_0de6;
				case 84:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					_ = 28;
					goto IL_127c;
				case 81:
					value.branchIDs = list6;
					goto IL_0eeb;
				case 10:
					value.hideSkipBtn = flag2;
					goto IL_0ca1;
				case 94:
					if (6 <= b)
					{
						num = 80;
						break;
					}
					goto IL_2077;
				case 55:
					value.sceneID = num2;
					goto IL_083a;
				case 62:
					value.canRepeat = flag4;
					goto IL_0b9d;
				case 139:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 4;
						break;
					}
					goto IL_127c;
				case 170:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					if (b != ExprUtility.Multiply((-875938825), (1760768908)))
					{
						num = 157;
						break;
					}
					goto IL_127c;
				case 69:
					if (23 <= b)
					{
						num = 89;
						break;
					}
					goto IL_1ee3;
				case 46:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 99;
						break;
					}
					goto IL_127c;
				case 72:
					value._tag = text2;
					goto IL_14d4;
				case 165:
					value.sceneGroupId = num3;
					goto IL_1089;
				case 143:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 50;
						break;
					}
					goto IL_127c;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != 19)
					{
						num = 85;
						break;
					}
					goto IL_127c;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&loadingID)));
					if (b != 16)
					{
						num = 64;
						break;
					}
					goto IL_127c;
				case 8:
					value.CharacterConfigs = characterConfigs;
					goto IL_0594;
				case 150:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != ExprUtility.Xor((1470916642), (1470916667)))
					{
						num = 45;
						break;
					}
					goto IL_127c;
				case 111:
					if (ExprUtility.Multiply((-1698596379), (-1555418321)) <= b)
					{
						num = 33;
						break;
					}
					goto IL_1efb;
				case 1:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 75;
						break;
					}
					goto IL_127c;
				case 65:
					if ((25) <= b)
					{
						num = 174;
						break;
					}
					goto IL_10c5;
				case 32:
					value.canSkip = flag;
					goto IL_1979;
				case 49:
					if (22 <= b)
					{
						num = 165;
						break;
					}
					goto IL_1089;
				case 52:
					value.res = text3;
					goto IL_0a1b;
				case 129:
					if (2 <= b)
					{
						num = 123;
						break;
					}
					goto IL_0992;
				case 74:
					if (19 <= b)
					{
						num = 181;
						break;
					}
					goto IL_1df7;
				case 41:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 112;
						break;
					}
					goto IL_127c;
				case 144:
					if (5 <= b)
					{
						num = 161;
						break;
					}
					goto IL_0600;
				case 3:
					if (10 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0adb;
				case 145:
					value.canTimeout = flag3;
					goto IL_0a49;
				case 64:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EDialogueStopType>(out *(EDialogueStopType*)((UIntPtr)(&eDialogueStopType)));
					if (b != 17)
					{
						num = 107;
						break;
					}
					goto IL_127c;
				case 123:
					value._name = text;
					goto IL_0992;
				case 152:
					if ((0x663CB294 ^ 1715253903) <= b)
					{
						num = 21;
						break;
					}
					goto IL_15c6;
				case 88:
					if (4 <= b)
					{
						num = 72;
						break;
					}
					goto IL_14d4;
				case 176:
					if (value == null)
					{
						goto IL_1751;
					}
					goto IL_1a77;
				case 76:
					value.canSkip = flag;
					goto IL_1e5e;
				case 173:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					if (b != 19)
					{
						num = 170;
						break;
					}
					goto IL_127c;
				case 30:
					value.choiceIds = list4;
					goto IL_07c3;
				case 148:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					if (b != 28)
					{
					}
					goto IL_127c;
				case 171:
					value._UID = uID;
					goto IL_0de6;
				case 20:
					value.canRepeat = flag4;
					goto IL_1d2c;
				case 159:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					if (b != (0x663CB294 ^ 1715253903))
					{
						num = 84;
						break;
					}
					goto IL_127c;
				case 104:
					if (5 <= b)
					{
						num = 149;
						break;
					}
					goto IL_14b0;
				case 106:
					value.GraphIndex = graphIndex;
					goto IL_17f2;
				case 132:
					ListFormatter.DeserializePackable(ref reader, ref *(List<CharacterSlot?>?*)((UIntPtr)(&list3)));
					if (b != 11)
					{
						num = 93;
						break;
					}
					goto IL_127c;
				case 47:
					if (28 <= b)
					{
						num = 164;
						break;
					}
					return;
				case 0:
					if (13 <= b)
					{
						num = 76;
						break;
					}
					goto IL_1e5e;
				case 92:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 41;
						break;
					}
					goto IL_127c;
				case 153:
					if (19 <= b)
					{
						num = 113;
						break;
					}
					goto IL_0ed2;
				case 119:
					if (14 <= b)
					{
						num = 42;
						break;
					}
					goto IL_1fd3;
				case 116:
					value.stopType = eDialogueStopType;
					goto IL_0eba;
				case 85:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					if (b != 20)
					{
						num = 96;
						break;
					}
					goto IL_127c;
				case 151:
					value.LoadingID = loadingID;
					goto IL_13e4;
				case 78:
					value.characterSceneID = list2;
					goto IL_0c63;
				case 98:
					if (26 <= b)
					{
						num = 106;
						break;
					}
					goto IL_17f2;
				case 53:
					if ((0x663CB294 ^ 1715253903) <= b)
					{
						num = 142;
						break;
					}
					goto IL_1ddf;
				case 102:
					value.ShowGoList = showGoList;
					return;
				case 25:
					if (3 <= b)
					{
						num = 135;
						break;
					}
					goto IL_03a8;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 14)
					{
						num = 60;
						break;
					}
					goto IL_127c;
				case 117:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 127;
						break;
					}
					goto IL_155a;
				case 120:
					value.choiceNams = list;
					goto IL_088c;
				case 28:
					if (8 <= b)
					{
						num = 68;
						break;
					}
					goto IL_1538;
				case 168:
					if (17 <= b)
					{
						num = 116;
						break;
					}
					goto IL_0eba;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 7;
						break;
					}
					goto IL_127c;
				case 113:
					value.repeatChoice = flag5;
					goto IL_0ed2;
				case 58:
					value.sceneID = num2;
					goto IL_1e21;
				case 57:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 13)
					{
						num = 31;
						break;
					}
					goto IL_127c;
				case 161:
					value._ID = iD;
					goto IL_0600;
				case 141:
					if (8 <= b)
					{
						num = 120;
						break;
					}
					goto IL_088c;
				case 71:
					if (21 <= b)
					{
						num = 67;
						break;
					}
					goto IL_11e3;
				case 86:
					if (6 <= b)
					{
						num = 97;
						break;
					}
					goto IL_1300;
				case 112:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != 8)
					{
						num = 124;
						break;
					}
					goto IL_127c;
				case 125:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != (25))
					{
						num = 95;
						break;
					}
					goto IL_127c;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 13)
					{
						num = 54;
						break;
					}
					goto IL_127c;
				case 33:
					value.characterSlots = list3;
					goto IL_1efb;
				case 134:
					value.canTimeout = flag3;
					goto IL_0bdd;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					if (b != 8)
					{
						num = 130;
						break;
					}
					goto IL_127c;
				case 42:
					value.hideSkipBtn = flag2;
					goto IL_1fd3;
				case 100:
					ListFormatter.DeserializePackable(ref reader, ref *(List<CharacterOpenScene?>?*)((UIntPtr)(&list2)));
					if (b != 10)
					{
						num = 154;
						break;
					}
					goto IL_127c;
				case 162:
					if (16 <= b)
					{
						num = 151;
						break;
					}
					goto IL_13e4;
				case 44:
					if (ExprUtility.Add((2138361805), (-2138361779)) <= b)
					{
						num = 128;
						break;
					}
					goto IL_142f;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					if (b != 26)
					{
						num = 169;
						break;
					}
					goto IL_127c;
				case 26:
					if (7 <= b)
					{
						num = 61;
						break;
					}
					goto IL_11b3;
				case 169:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					if (b != (0x663CB294 ^ 1715253903))
					{
						num = 148;
						break;
					}
					goto IL_127c;
				case 16:
					if (16 <= b)
					{
						num = 158;
						break;
					}
					goto IL_0dae;
				case 135:
					value._grouptag = grouptag;
					goto IL_03a8;
				case 155:
					value._tag = text2;
					goto IL_0e6b;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EDialogueStopType>(out *(EDialogueStopType*)((UIntPtr)(&eDialogueStopType)));
					if (b != 17)
					{
						num = 137;
						break;
					}
					goto IL_127c;
				case 130:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 9)
					{
						num = 121;
						break;
					}
					goto IL_127c;
				case 95:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					if (b != 26)
					{
						num = 159;
						break;
					}
					goto IL_127c;
				case 59:
					if (22 <= b)
					{
						num = 115;
						break;
					}
					goto IL_1128;
				case 142:
					value.HideGoList = hideGoList;
					goto IL_1ddf;
				case 131:
					if (20 <= b)
					{
						num = 56;
						break;
					}
					goto IL_0acf;
				case 93:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list4)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 6;
						break;
					}
					goto IL_127c;
				case 39:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 78;
						break;
					}
					goto IL_0c63;
				case 114:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.res = text3;
					value.choiceNams = list;
					value.sceneID = num2;
					value.characterSceneID = list2;
					value.characterSlots = list3;
					value.choiceIds = list4;
					value.canSkip = flag;
					value.hideSkipBtn = flag2;
					value.canTimeout = flag3;
					value.LoadingID = loadingID;
					value.stopType = eDialogueStopType;
					value.canRepeat = flag4;
					value.repeatChoice = flag5;
					value.repeatChoiceHide = flag6;
					value.CharacterConfigs = characterConfigs;
					value.sceneGroupId = num3;
					value.branchNames = list5;
					value.branchIDs = list6;
					value.nodeIndex = num4;
					value.GraphIndex = graphIndex;
					value.HideGoList = hideGoList;
					value.ShowGoList = showGoList;
					return;
				case 126:
					if ((25) <= b)
					{
						num = 167;
						break;
					}
					goto IL_0aab;
				case 158:
					value.LoadingID = loadingID;
					goto IL_0dae;
				case 63:
					num = ((value == null) ? 18 : 9);
					break;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 146;
						break;
					}
					num5 = (MemoryPackSerializer.release ? 28 : 28);
					num = 90;
					break;
				case 177:
					if (2 <= b)
					{
						num = 160;
						break;
					}
					goto IL_152c;
				case 35:
					value = new DialogueNode();
					num = (MemoryPackSerializer.release ? 117 : 166);
					break;
				case 179:
					if (13 <= b)
					{
						num = 32;
						break;
					}
					goto IL_1979;
				case 136:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					list2 = ListFormatter.DeserializePackable<CharacterOpenScene>(ref reader);
					list3 = ListFormatter.DeserializePackable<CharacterSlot>(ref reader);
					list4 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, bool, int, EDialogueStopType, bool, bool, bool>(out *(bool*)((UIntPtr)(&flag)), out *(bool*)((UIntPtr)(&flag2)), out *(bool*)((UIntPtr)(&flag3)), out *(int*)((UIntPtr)(&loadingID)), out *(EDialogueStopType*)((UIntPtr)(&eDialogueStopType)), out *(bool*)((UIntPtr)(&flag4)), out *(bool*)((UIntPtr)(&flag5)), out *(bool*)((UIntPtr)(&flag6)));
					characterConfigs = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<IPCharacterEnum, int>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					list5 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					list6 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&num4)), out *(int*)((UIntPtr)(&graphIndex)));
					hideGoList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					showGoList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					goto IL_1751;
				case 83:
					if ((12) <= b)
					{
						num = 30;
						break;
					}
					goto IL_07c3;
				case 137:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 18)
					{
						num = 173;
						break;
					}
					goto IL_127c;
				case 101:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != ExprUtility.Multiply((-1705688535), (-2088206810)))
					{
						num = 138;
						break;
					}
					goto IL_127c;
				case 73:
					if (4 <= b)
					{
						num = 155;
						break;
					}
					goto IL_0e6b;
				case 172:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list4)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 57;
						break;
					}
					goto IL_127c;
				case 124:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 9)
					{
						num = 100;
						break;
					}
					goto IL_127c;
				case 107:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					if (b != 18)
					{
						num = 29;
						break;
					}
					goto IL_127c;
				case 122:
					value.branchIDs = list6;
					goto IL_0898;
				case 51:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != ExprUtility.Multiply((-1705688535), (-2088206810)))
					{
						num = 105;
						break;
					}
					goto IL_127c;
				case 17:
					if ((24) <= b)
					{
						num = 122;
						break;
					}
					goto IL_0898;
				case 82:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text3 = value.res;
					list = value.choiceNams;
					num2 = value.sceneID;
					list2 = value.characterSceneID;
					list3 = value.characterSlots;
					list4 = value.choiceIds;
					flag = value.canSkip;
					flag2 = value.hideSkipBtn;
					flag3 = value.canTimeout;
					loadingID = value.LoadingID;
					eDialogueStopType = value.stopType;
					flag4 = value.canRepeat;
					flag5 = value.repeatChoice;
					flag6 = value.repeatChoiceHide;
					characterConfigs = value.CharacterConfigs;
					num3 = value.sceneGroupId;
					list5 = value.branchNames;
					list6 = value.branchIDs;
					num4 = value.nodeIndex;
					graphIndex = value.GraphIndex;
					hideGoList = value.HideGoList;
					showGoList = value.ShowGoList;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					ListFormatter.DeserializePackable(ref reader, ref *(List<CharacterOpenScene?>?*)((UIntPtr)(&list2)));
					ListFormatter.DeserializePackable(ref reader, ref *(List<CharacterSlot?>?*)((UIntPtr)(&list3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&loadingID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<EDialogueStopType>(out *(EDialogueStopType*)((UIntPtr)(&eDialogueStopType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag6)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<IPCharacterEnum, int>?*)((UIntPtr)(&characterConfigs)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list6)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					goto IL_1a77;
				case 99:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 1;
						break;
					}
					goto IL_127c;
				case 147:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list6)));
					if (b != (24))
					{
						num = 125;
						break;
					}
					goto IL_127c;
				case 140:
					if (20 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0ce1;
				case 103:
					if ((24) <= b)
					{
						num = 81;
						break;
					}
					goto IL_0eeb;
				case 37:
					value.characterSceneID = list2;
					goto IL_0adb;
				case 24:
					if (18 <= b)
					{
						num = 62;
						break;
					}
					goto IL_0b9d;
				case 121:
					ListFormatter.DeserializePackable(ref reader, ref *(List<CharacterOpenScene?>?*)((UIntPtr)(&list2)));
					if (b != 10)
					{
						num = 132;
						break;
					}
					goto IL_127c;
				case 149:
					value._ID = iD;
					goto IL_14b0;
				case 180:
					if (7 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0a1b;
				case 61:
					value.res = text3;
					goto IL_11b3;
				case 43:
					if (28 <= b)
					{
						num = 102;
						break;
					}
					return;
				case 146:
					value = null;
					return;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 92;
						break;
					}
					goto IL_127c;
				case 96:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<IPCharacterEnum, int>?*)((UIntPtr)(&characterConfigs)));
					if (b != ExprUtility.Add((-225272162), (225272183)))
					{
						num = 51;
						break;
					}
					goto IL_127c;
				case 75:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 139;
						break;
					}
					goto IL_127c;
				case 15:
					if (14 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0ca1;
				case 68:
					value.choiceNams = list;
					goto IL_1538;
				case 87:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list6)));
					if (b != ExprUtility.Xor((-1461353317), (-1461353341)))
					{
						num = 150;
						break;
					}
					goto IL_127c;
				case 163:
					if (11 <= b)
					{
						num = 66;
						break;
					}
					goto IL_12b4;
				case 160:
					value._name = text;
					goto IL_152c;
				case 127:
					value._UID = uID;
					goto IL_155a;
				case 109:
					num = ((value != null) ? 82 : 136);
					break;
				case 105:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list5)));
					if (b != 23)
					{
						num = 147;
						break;
					}
					goto IL_127c;
				case 118:
					if (9 <= b)
					{
						num = 58;
						break;
					}
					goto IL_1e21;
				case 66:
					value.characterSlots = list3;
					goto IL_12b4;
				case 138:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&list5)));
					if (b != 23)
					{
						num = 87;
						break;
					}
					goto IL_127c;
				case 181:
					value.repeatChoice = flag5;
					goto IL_1df7;
				case 108:
					value._grouptag = grouptag;
					goto IL_0be9;
				case 156:
					num = ((b > b2) ? 11 : 63);
					break;
				case 12:
					{
						if (23 <= b)
						{
							num = 91;
							break;
						}
						goto IL_0f40;
					}
					IL_0a1b:
					num = 28;
					break;
					IL_1979:
					num = 15;
					break;
					IL_1eaa:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 143 : 46);
						break;
					}
					goto IL_127c;
					IL_12b4:
					num = 83;
					break;
					IL_0594:
					num = 59;
					break;
					IL_1efb:
					num = 178;
					break;
					IL_15c6:
					num = 43;
					break;
					IL_1089:
					num = 12;
					break;
					IL_0898:
					num = 126;
					break;
					IL_14d4:
					num = 144;
					break;
					IL_0f40:
					num = 103;
					break;
					IL_142f:
					num = 152;
					break;
					IL_0b9d:
					num = 153;
					break;
					IL_152c:
					num = 34;
					break;
					IL_0ca1:
					num = 22;
					break;
					IL_127c:
					num = 176;
					break;
					IL_0eeb:
					num = 65;
					break;
					IL_0de6:
					num = 129;
					break;
					IL_0acf:
					num = 71;
					break;
					IL_0e6b:
					num = 104;
					break;
					IL_0dae:
					num = 133;
					break;
					IL_11b3:
					num = 141;
					break;
					IL_0bdd:
					num = 16;
					break;
					IL_11e3:
					num = 49;
					break;
					IL_083a:
					num = 3;
					break;
					IL_0a49:
					num = 162;
					break;
					IL_0ce1:
					num = 27;
					break;
					IL_1300:
					num = 26;
					break;
					IL_1e21:
					num = 39;
					break;
					IL_1128:
					num = 69;
					break;
					IL_1538:
					num = 118;
					break;
					IL_088c:
					num = 77;
					break;
					IL_155a:
					num = 177;
					break;
					IL_1d2c:
					num = 74;
					break;
					IL_03a8:
					num = 73;
					break;
					IL_2077:
					num = 180;
					break;
					IL_1ddf:
					num = 47;
					break;
					IL_0c63:
					num = 111;
					break;
					IL_13e4:
					num = 168;
					break;
					IL_1db1:
					num = 0;
					break;
					IL_0eba:
					num = 175;
					break;
					IL_1fd3:
					num = 70;
					break;
					IL_0ed2:
					num = 140;
					break;
					IL_0be9:
					num = 88;
					break;
					IL_10c5:
					num = 98;
					break;
					IL_17f2:
					num = 53;
					break;
					IL_14b0:
					num = 86;
					break;
					IL_07c3:
					num = 179;
					break;
					IL_1ee3:
					num = 17;
					break;
					IL_1e5e:
					num = 119;
					break;
					IL_1a77:
					num = 114;
					break;
					IL_1751:
					num = 35;
					break;
					IL_0adb:
					num = 163;
					break;
					IL_0aab:
					num = 44;
					break;
					IL_0600:
					num = 94;
					break;
					IL_0f6a:
					num = 24;
					break;
					IL_1df7:
					num = 131;
					break;
					IL_0992:
					num = 25;
					break;
				}
			}
		}
	}
}
