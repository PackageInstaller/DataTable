namespace VGame.FunctionView
{
	public class DialogueNodeHandler : CutsceneNodeBaseHandler<DialogueNode>
	{
		private readonly struct ActorGroupSnapshot(DialogueActorGroup group)
		{
			private readonly DialogueActorGroup group = group;

			private readonly int characterId = group.CharacterID;

			private readonly int slotId = group.SlotID;

			private readonly bool ignoreActorSlot = group.IgnoreActorSlot;

			private readonly int cultivationPosition = group.CultivationPosition;

			private readonly AvatarType avatarType = group.avatarType;

			public void Restore()
			{
				group.CharacterID = characterId;
				group.SlotID = slotId;
				group.IgnoreActorSlot = ignoreActorSlot;
				group.CultivationPosition = cultivationPosition;
				group.avatarType = avatarType;
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<IDialogueStep> <>9__13_0;

			public static System.Action <>9__34_0;

			public static System.Action <>9__34_1;

			internal int <GatherStepActions>b__13_0(IDialogueStep s1, IDialogueStep s2)
			{
				return ((IDialogueStep)(s1)).GetStepStartTime().CompareTo(((IDialogueStep)(s2)).GetStepStartTime());
			}

			internal void <OnTriggerSkip>b__34_0()
			{
				((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).Dispatch((default));
			}

			internal void <OnTriggerSkip>b__34_1()
			{
				((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).Dispatch((default));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass33_0
		{
			public DialogueNodeHandler <>4__this;

			public DialogueNode flowNode;

			internal void <ExecAsync>b__0(Cutscene.StopMode stopMode)
			{
				((DialogueNodeHandler)(<>4__this)).OnCutsceneEnd((DialogueNode)(flowNode));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass36_0
		{
			public DialogueNodeHandler <>4__this;

			public DialogueNode flowNode;

			public ETTask loadSceneTask;

			internal void <LoadCutscene>b__0(CutsceneNodeBase node)
			{
				((DialogueNodeHandler)(<>4__this)).InitCutsceneInfo((CutsceneNodeBase)(node));
				((DialogueNodeHandler)(<>4__this)).BindStoryMusicClip((DialogueNode)(flowNode));
				((DialogueNodeHandler)(<>4__this)).BindStorySignalClip((DialogueNode)(flowNode));
				((ETTask)(((DialogueNodeHandler)(<>4__this)).LoadSceneAndComplete((DialogueNode)(flowNode), (ETTask)(loadSceneTask)))).Coroutine();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DialogueNodeHandler <>4__this;

			public DialogueNode flowNode;

			private <>c__DisplayClass33_0 <>8__1;

			private bool <hasloading>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DialogueNodeHandler dialogueNodeHandler = <>4__this;
				try
				{
					ETTask<bool> eTTask = default;
					float num4 = default;
					int num2;
					Cutscene cutscene3 = default;
					StoryComponent storyComponent = default;
					Story story = default;
					FlowNode flowNode = default;
					IDialogueChoiceStep dialogueChoiceStep = default;
					BinderConnection binderConnection = default;
					int keepLastFrame = default;
					Cutscene cutscene = default;
					object obj2 = default;
					switch (num)
					{
					case 0:
						num2 = 15;
						goto IL_0037;
					default:
						num2 = 7;
						goto IL_0037;
					case 1:
					{
						bool flag2;
						try
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								default:
									num2 = ((num == (1)) ? 1 : 3);
									continue;
								case 3:
									eTTask = ((ETTask<bool>)(((Cutscene)(((CutsceneNodeBase)(<>8__1.flowNode)).cutscene)).PlayAsync((num4), (Action<Cutscene.StopMode>)((Action<Cutscene.StopMode>)((Cutscene.StopMode stopMode) =>
									{
										((DialogueNodeHandler)(<>8__1.<>4__this)).OnCutsceneEnd((DialogueNode)(<>8__1.flowNode));
									}))))).GetAwaiter();
									if (!((ETTask<bool>)(eTTask)).IsCompleted)
									{
										num2 = 4;
										continue;
									}
									goto IL_0608;
								case 4:
									num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 1:
									eTTask = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0608;
								case 2:
									{
										flag2 = ((ETTask<bool>)(eTTask)).GetResult();
										break;
									}
									IL_0608:
									num2 = 2;
									continue;
								}
								break;
							}
						}
						finally
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								case 1:
									DialogueUtil.TryCallPreCutToNodeExecution((AGlobalScriptBase)(<>8__1.flowNode));
									break;
								default:
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										num2 = 1;
										continue;
									}
									break;
								}
								break;
							}
						}
						if (flag2)
						{
							goto IL_07c6;
						}
						goto end_IL_002b;
					}
					case 2:
						{
							num2 = 1;
							break;
						}
						IL_0037:
						while (true)
						{
							Cutscene cutscene2;
							int num3;
							object obj;
							switch (num2)
							{
							case 17:
								break;
							case 14:
								cutscene2 = cutscene3;
								num3 = 1;
								goto IL_04e0;
							case 9:
								goto IL_00b2;
							case 12:
								eTTask = ((ETTask<bool>)(((StoryComponent)(((Entity)(((Node)(<>8__1.flowNode)).ClientScene())).GetComponent<StoryComponent>())).CheckHasLoadingExecute((<>8__1.flowNode.LoadingID)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 5;
									continue;
								}
								goto IL_0403;
							case 8:
								goto IL_0148;
							case 16:
								((StoryComponent)(storyComponent)).StopStoryForReviewAbort((Story)(story));
								break;
							case 15:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0403;
							case 10:
								goto IL_01dc;
							case 1:
								cutscene2 = cutscene3;
								num3 = ((flowNode is ICutToNodeBase) ? 1 : 0);
								goto IL_04e0;
							default:
								goto IL_0200;
							case 13:
							{
								story = ((Node)(<>8__1.flowNode)).GraphAgent<Story>();
								DialogueNode dialogueNode = <>8__1.flowNode;
								TraceRt.ViewEnter((56659878));
								string text = ((Node)(dialogueNode)).name;
								TraceRt.ViewExit();
								Log.LogInfo((string)(ZString.Format((string)("[StoryReview]指引交互节点无可达引脚，结束回顾剧情。node:{0} nodeIndex:{1}"), (string)(text), (((CutsceneNodeBase)(<>8__1.flowNode)).GetNodeIndex()))));
								((DialogueNodeHandler)(dialogueNodeHandler)).OnNodeFinish((DialogueNode)(<>8__1.flowNode), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (FlowNode)(null));
								DialogueUtil.TryCallPreCutToNodeExecution((AGlobalScriptBase)(<>8__1.flowNode));
								if (story == null)
								{
									break;
								}
								num2 = 3;
								continue;
							}
							case 4:
								goto IL_032a;
							case 6:
								obj = null;
								goto IL_04b6;
							case 0:
								num4 = Mathf.Max((num4), (((IDialogueChoiceStep)(dialogueChoiceStep)).GetChoiceStartTime()));
								goto IL_019e;
							case 5:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 3:
								goto IL_03e1;
							case 11:
								num4 = 755033775;
								if (<>8__1.flowNode.hasChoiceIds.Count > 0)
								{
									num2 = 2;
									continue;
								}
								goto IL_019e;
							case 18:
								obj = ((Connection)(binderConnection)).targetNode;
								goto IL_04b6;
							case 2:
								{
									dialogueChoiceStep = ((DialogueNodeHandler)(dialogueNodeHandler)).FindLastChoiceAction((DialogueNode)(<>8__1.flowNode));
									if (dialogueChoiceStep != null)
									{
										num2 = 0;
										continue;
									}
									goto IL_019e;
								}
								IL_04e0:
								keepLastFrame = num3;
								cutscene = cutscene2;
								num2 = 10;
								continue;
								IL_0403:
								num2 = 9;
								continue;
								IL_019e:
								num2 = 4;
								continue;
								IL_04b6:
								obj2 = obj;
								num2 = 8;
								continue;
							}
							break;
							IL_03e1:
							StoryComponent storyComponent2 = ((Entity)(story)).GetParent<StoryComponent>();
							if (storyComponent2 == null)
							{
								storyComponent = storyComponent2;
								num2 = 17;
							}
							else
							{
								storyComponent = storyComponent2;
								num2 = 16;
							}
							continue;
							IL_00b2:
							bool flag = ((ETTask<bool>)(eTTask)).GetResult();
							<hasloading>5__2 = flag;
							if ((UnityEngine.Object)(((CutsceneNodeBase)(<>8__1.flowNode)).cutscene) != (UnityEngine.Object)(null))
							{
								num2 = 11;
								continue;
							}
							goto IL_07c6;
							IL_0200:
							<>8__1 = new <>c__DisplayClass33_0();
							<>8__1.<>4__this = <>4__this;
							<>8__1.flowNode = this.flowNode;
							num2 = ((!((DialogueNodeHandler)(dialogueNodeHandler)).ShouldAbortReviewGuidedInteraction((DialogueNode)(<>8__1.flowNode))) ? 12 : 13);
							continue;
							IL_032a:
							FlowOutput output = <>8__1.flowNode.output;
							TraceRt.ViewEnter((288628205));
							BinderConnection binderConnection2 = ((Port)(output)).GetFirstOutputConnection();
							TraceRt.ViewExit();
							if (binderConnection2 == null)
							{
								binderConnection = binderConnection2;
								num2 = 6;
							}
							else
							{
								binderConnection = binderConnection2;
								num2 = 18;
							}
							continue;
							IL_0148:
							flowNode = (FlowNode)obj2;
							Cutscene cutscene4 = ((CutsceneNodeBase)(<>8__1.flowNode)).cutscene;
							if (!(flowNode is Finish))
							{
								cutscene3 = cutscene4;
								num2 = 1;
							}
							else
							{
								cutscene3 = cutscene4;
								num2 = 14;
							}
						}
						goto end_IL_002b;
						IL_01dc:
						cutscene.KeepLastFrame = (byte)keepLastFrame != 0;
						goto case 1;
						IL_07c6:
						num2 = 4;
						break;
					}
					ETTask eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
						{
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene = ((Node)(<>8__1.flowNode)).ClientScene();
							TraceRt.ViewEnter((54273246));
							ETTask eTTask3 = ((ET.EventSystem)(eventSystem2)).PublishAsync((Scene)(scene), (default));
							TraceRt.ViewExit();
							eTTask2 = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_07ae;
						}
						default:
							if (<hasloading>5__2)
							{
								num2 = 5;
								continue;
							}
							goto IL_07d2;
						case 1:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_07ae;
						case 0:
							((ETTask)(eTTask2)).GetResult();
							goto IL_07d2;
						case 2:
							num = (<>1__state = 2);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 3:
							{
								NodeHandlerTools.OnNodeExecute_Skip((TriggerNode)(<>8__1.flowNode), (string)("ISkipableNode"));
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene clientScene = YIUIComponent.ClientScene;
								Evt_CloseFullScreenBlockUI evt_CloseFullScreenBlockUI = new Evt_CloseFullScreenBlockUI((EUILayer)ExprUtility.Multiply((-1691519837), (0)));
								TraceRt.ViewEnter((333784869));
								((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CloseFullScreenBlockUI));
								TraceRt.ViewExit();
								break;
							}
							IL_07ae:
							num2 = 0;
							continue;
							IL_07d2:
							num2 = 3;
							continue;
						}
						break;
					}
					end_IL_002b:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadCutscene>d__36 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<Cutscene> <>t__builder;

			public DialogueNodeHandler <>4__this;

			public DialogueNode flowNode;

			private <>c__DisplayClass36_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Cutscene cutscene;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<Cutscene>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							<>8__1 = new <>c__DisplayClass36_0();
							<>8__1.<>4__this = <>4__this;
							<>8__1.flowNode = flowNode;
							<>8__1.loadSceneTask = ETTask.Create((((byte)(0))) != 0);
							NodeHandlerTools.InstantiateCutscene((CutsceneNodeBase)(<>8__1.flowNode), (Action<CutsceneNodeBase>)((Action<CutsceneNodeBase>)((CutsceneNodeBase node) =>
							{
								((DialogueNodeHandler)(<>8__1.<>4__this)).InitCutsceneInfo((CutsceneNodeBase)(node));
								((DialogueNodeHandler)(<>8__1.<>4__this)).BindStoryMusicClip((DialogueNode)(<>8__1.flowNode));
								((DialogueNodeHandler)(<>8__1.<>4__this)).BindStorySignalClip((DialogueNode)(<>8__1.flowNode));
								((ETTask)(((DialogueNodeHandler)(<>8__1.<>4__this)).LoadSceneAndComplete((DialogueNode)(<>8__1.flowNode), (ETTask)(<>8__1.loadSceneTask)))).Coroutine();
							})), (string)(null), (((byte)(1))) != 0);
							eTTask = ((ETTask)(<>8__1.loadSceneTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0052;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0052;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								cutscene = ((CutsceneNodeBase)(<>8__1.flowNode)).cutscene;
								break;
							}
							IL_0052:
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder<Cutscene>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				((ETAsyncTaskMethodBuilder<Cutscene>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((Cutscene)(cutscene));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<Cutscene>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadScene>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public DialogueNode flowNode;

			public Cutscene cutscene;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 5 : 8);
					SceneLoaderComponent sceneLoaderComponent = default;
					ETTask awaiter = default;
					StoryScene storyScene = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 10:
							cutscene.StoryScene = ((CutsceneNodeBase)(flowNode)).sceneObj;
							cutscene.ChangedCharacterDict = ((CutsceneNodeBase)(flowNode)).ChangedCharacterDict;
							goto end_IL_0030;
						case 2:
							sceneLoaderComponent = ((Entity)(((Node)(flowNode)).ClientScene())).GetComponent<SceneLoaderComponent>();
							if (sceneLoaderComponent != null)
							{
								num2 = 0;
								break;
							}
							goto end_IL_0030;
						case 8:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f0;
						case 0:
							cutscene.StoryScene = ((SceneLoaderComponent)(sceneLoaderComponent)).CurrentScene;
							goto end_IL_0030;
						case 7:
							storyScene = ((TbStoryScene)(((Tables)(CfgManager.tables)).TbStoryScene)).GetOrDefault((num3));
							if (storyScene != null)
							{
								num2 = 4;
								break;
							}
							goto IL_00b5;
						case 6:
						{
							DialogueNode dialogueNode = flowNode;
							TraceRt.ViewEnter((204825145));
							string text = ((Node)(dialogueNode)).name;
							TraceRt.ViewExit();
							Log.LogInfo((string)("{0} active=true scene={1}"), (string)(text), (GameObject)(((CutsceneNodeBase)(flowNode)).sceneObj));
							goto IL_00e4;
						}
						default:
							num3 = ((DialogueNode)(flowNode)).LoadSceneID;
							num2 = ((num3 <= 0) ? 2 : 7);
							break;
						case 9:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 1:
							if ((UnityEngine.Object)(((CutsceneNodeBase)(flowNode)).sceneObj))
							{
								num2 = 6;
								break;
							}
							goto IL_00e4;
						case 3:
							((ETTask)(awaiter)).GetResult();
							goto IL_00b5;
						case 4:
							{
								((DialogueNode)(flowNode)).LoadSceneReason = (string)(DialogueUtil.GetSceneReason((ICutsceneNode)(flowNode), (num3)));
								awaiter = ((ETTask)(LoadStorySceneUtil.LoadStoryScene((num3), (DialogueNode)(flowNode), (StoryScene)(storyScene), (Cutscene)(cutscene), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (string)(((DialogueNode)(flowNode)).LoadSceneReason), (((byte)(1))) != 0, (ALoader)(null), (((DialogueNode)(flowNode)).LoadSceneStateId)))).GetAwaiter();
								if (!((ETTask)(awaiter)).IsCompleted)
								{
									num2 = 9;
									break;
								}
								goto IL_00f0;
							}
							IL_00f0:
							num2 = 3;
							break;
							IL_00e4:
							num2 = 10;
							break;
							IL_00b5:
							num2 = 1;
							break;
						}
						continue;
						end_IL_0030:
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception exception = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadSceneAndComplete>d__39 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DialogueNode flowNode;

			public ETTask tcs;

			private TaskAwaiter <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					switch (0)
					{
					default:
						try
						{
							int num2 = ((num == 0) ? 2 : 0);
							TaskAwaiter taskAwaiter = default;
							while (true)
							{
								switch (num2)
								{
								case 2:
									taskAwaiter = <>u__1;
									<>u__1 = default;
									num = (<>1__state = -1);
									goto IL_0088;
								case 1:
									num = (<>1__state = 0);
									<>u__1 = taskAwaiter;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(TaskAwaiter*)((UIntPtr)(&taskAwaiter)), ref this);
									return;
								default:
									taskAwaiter = DialogueNodeHandler.LoadScene((DialogueNode)(flowNode), (Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene)).GetAwaiter();
									if (!taskAwaiter.IsCompleted)
									{
										num2 = 1;
										continue;
									}
									goto IL_0088;
								case 3:
									{
										taskAwaiter.GetResult();
										break;
									}
									IL_0088:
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
							default:
							{
								Exception ex2 = ex;
								Log.LogError((string)("load scene error: {0}"), (Exception)(ex2));
								break;
							}
							}
						}
						finally
						{
							int num2 = 0;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < 0)
									{
										goto IL_0179;
									}
									break;
								case 1:
									((ETTask)(tcs)).SetResult();
									break;
								}
								break;
								IL_0179:
								num2 = 1;
							}
						}
						break;
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnSkipBubbleClick>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MessageBoxStyle style;

			public Func<ETTask> closeAction;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 0 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007c;
						default:
							if (style == (MessageBoxStyle)(1))
							{
								num2 = 2;
								continue;
							}
							goto IL_00a3;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
							goto IL_00a3;
						case 1:
							eTTask = ((ETTask)(closeAction())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_007c;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_007c:
							num2 = 4;
							continue;
							IL_00a3:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DialogueNode node;

			public DialogueNodeHandler <>4__this;

			public Flow flow;

			private DialogueNode <>7__wrap1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DialogueNodeHandler dialogueNodeHandler = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 8 : 1);
					ETTask<Cutscene> eTTask2 = default;
					ETTask eTTask = default;
					Cutscene cutscene4 = default;
					int ownerStoryId = default;
					Cutscene cutscene2 = default;
					Story story2 = default;
					while (true)
					{
						Cutscene cutscene3;
						int num4;
						switch (num2)
						{
						case 1:
							eTTask2 = (ETTask<Cutscene>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_042e;
						case 9:
							((DialogueNodeHandler)(dialogueNodeHandler)).CallOutput((DialogueNode)(node));
							flag = (byte)(0) != 0;
							break;
						case 13:
							eTTask = ((ETTask)(((Cutscene)(((CutsceneNodeBase)(node)).cutscene)).Prepare((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0325;
						case 10:
						{
							Cutscene cutscene5 = ((ETTask<Cutscene>)(eTTask2)).GetResult();
							((CutsceneNodeBase)(<>7__wrap1)).cutscene = (Cutscene)(cutscene5);
							<>7__wrap1 = null;
							goto IL_01d1;
						}
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<Cutscene>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 19:
							num2 = ((UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene) == (UnityEngine.Object)(null) ? 12 : 16);
							continue;
						case 20:
							((CutsceneNodeBase)(node)).hasEnter = (((byte)(1))) != 0;
							((DialogueNode)(node)).LoadSceneReason = (string)(null);
							if ((UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene) == (UnityEngine.Object)(null))
							{
								num2 = 5;
								continue;
							}
							goto IL_01d1;
						case 14:
							node.cachedFlow = flow;
							DialogueNodeHandler.RegisterEvent((DialogueNode)(node));
							num2 = (((FlowNode)(node)).prepared ? 7 : 20);
							continue;
						case 3:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							<>7__wrap1 = node;
							eTTask2 = ((ETTask<Cutscene>)(((DialogueNodeHandler)(dialogueNodeHandler)).LoadCutscene((DialogueNode)(node), (string)(System.IO.Path.GetFileNameWithoutExtension(node.res))))).GetAwaiter();
							if (!((ETTask<Cutscene>)(eTTask2)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_042e;
						case 15:
							cutscene4.OwnerStoryId = ownerStoryId;
							((DialogueNodeHandler)(dialogueNodeHandler)).GatherStepActions((DialogueNode)(node));
							if ((UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene) != (UnityEngine.Object)(null))
							{
								num2 = 13;
								continue;
							}
							goto IL_0394;
						case 18:
							cutscene3 = cutscene2;
							num4 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0557;
						case 7:
							flag = (((FlowNode)(node)).isPreparing ? 1 : 0) == 0;
							break;
						case 21:
							cutscene3 = cutscene2;
							num4 = ((Story)(story2)).StoryId;
							goto IL_0557;
						default:
							num2 = ((num != (1)) ? 0 : 11);
							continue;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0325;
						case 16:
						{
							Cutscene cutscene = ((CutsceneNodeBase)(node)).cutscene;
							Story story = ((Node)(node)).GraphAgent<Story>();
							if (story == null)
							{
								story2 = story;
								cutscene2 = cutscene;
								num2 = 18;
							}
							else
							{
								story2 = story;
								cutscene2 = cutscene;
								num2 = 21;
							}
							continue;
						}
						case 0:
							((CutsceneNodeBase)(node)).callOutput = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
							if (node.canRepeat)
							{
								num2 = 6;
								continue;
							}
							goto IL_0202;
						case 12:
							Log.LogError((string)("node.cutscenePrefab is null"));
							flag = (byte)(0) != 0;
							break;
						case 6:
							if (node.hasChoiceIds.Count == node.choiceIds.Count)
							{
								num2 = 9;
								continue;
							}
							goto IL_0202;
						case 17:
							((ETTask)(eTTask)).GetResult();
							goto IL_0394;
						case 4:
							{
								DialogueNode dialogueNode = node;
								int num3 = 1;
								TraceRt.ViewEnter((116918450));
								((FlowNode)(dialogueNode)).prepared = (((byte)num3)) != 0;
								TraceRt.ViewExit();
								flag = (((FlowNode)(node)).isPreparing ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
								break;
							}
							IL_0325:
							num2 = 17;
							continue;
							IL_0202:
							num2 = 14;
							continue;
							IL_0557:
							ownerStoryId = num4;
							cutscene4 = cutscene3;
							num2 = 15;
							continue;
							IL_0394:
							num2 = 4;
							continue;
							IL_01d1:
							num2 = 19;
							continue;
							IL_042e:
							num2 = 10;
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public unsafe override CutsceneResourceManifest GetCutsceneDependencies(DialogueNode node, List<string> lstRes, List<Func<ETTask>> lstExtra)
		{
			int num = 4;
			Cutscene cutscene = default;
			object obj6 = default;
			StoryComponent storyComponent2 = default;
			Scene clientScene = default;
			object obj = default;
			List<CharacterTeamSlot> list2 = default;
			List<CharacterTeamSlot> list4 = default;
			CharacterTeamSlot current = default;
			object obj3 = default;
			List<CharacterTeamSlot> list6 = default;
			List<ActorGroupSnapshot> list8 = default;
			CultivationComponent cultivationComponent = default;
			object obj5 = default;
			CharacterTeamSlot characterTeamSlot2 = default;
			int num2 = default;
			DialogueActorGroup current3 = default;
			bool flag = default;
			while (true)
			{
				object obj7;
				object obj8;
				switch (num)
				{
				case 11:
					cutscene = (Cutscene)obj6;
					if (!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					return null;
				case 0:
					obj7 = ((GameObject)(((CutsceneNodeBase)(node)).cutscenePrefab)).GetComponent<Cutscene>();
					goto IL_0182;
				case 2:
					if (node.characterSlots.Count != 0)
					{
						num = 6;
						break;
					}
					goto IL_0141;
				case 8:
					return ((CutsceneNodeBaseHandler<DialogueNode>)(this)).GetCutsceneDependencies((DialogueNode)(node), (List<string>)(lstRes), (List<Func<ETTask>>)(lstExtra));
				case 6:
					if (!string.IsNullOrEmpty(node.res))
					{
						num = 5;
						break;
					}
					goto IL_0141;
				case 1:
					obj8 = ((StoryComponent)(storyComponent2)).PreloadCharacterSlots;
					goto IL_01ac;
				case 5:
					((CutsceneNodeBase)(node)).cutscenePrefab = (GameObject)(AssetCache.GetCachedAsset<GameObject>((string)(node.res)));
					if (!(UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscenePrefab) != (UnityEngine.Object)(null))
					{
						obj7 = null;
						goto IL_0182;
					}
					num = 0;
					break;
				case 7:
					obj8 = null;
					goto IL_01ac;
				case 9:
					clientScene = YIUIComponent.ClientScene;
					if (clientScene != null)
					{
						num = 10;
						break;
					}
					obj8 = null;
					goto IL_01ac;
				case 10:
				{
					StoryComponent storyComponent = ((Entity)(clientScene)).GetComponent<StoryComponent>();
					if (storyComponent == null)
					{
						storyComponent2 = storyComponent;
						num = 7;
					}
					else
					{
						storyComponent2 = storyComponent;
						num = 1;
					}
					break;
				}
				default:
					if (node.characterSlots != null)
					{
						num = 2;
						break;
					}
					goto IL_0141;
				case 3:
					{
						List<CharacterTeamSlot> list = (List<CharacterTeamSlot>)obj;
						VGame.Core.Pool.PooledObject<List<CharacterTeamSlot>> pooledObject = VGame.Core.Pool.ListPool<CharacterTeamSlot>.Get(out *(List<CharacterTeamSlot>*)((UIntPtr)(&list2)));
						try
						{
							if (list != null)
							{
								switch (0)
								{
								}
								List<CharacterTeamSlot>.Enumerator enumerator = list.GetEnumerator();
								try
								{
									while (true)
									{
										IL_021f:
										num = 2;
										while (true)
										{
											List<CharacterTeamSlot> list5;
											object obj2;
											switch (num)
											{
											case 3:
												list5 = list4;
												obj2 = ((CharacterTeamSlot)(current)).Clone();
												break;
											case 0:
												list5 = list4;
												obj2 = null;
												break;
											case 2:
												if (enumerator.MoveNext())
												{
													num = 1;
													continue;
												}
												goto end_IL_0202;
											case 4:
												goto IL_0253;
											default:
											{
												current = enumerator.Current;
												List<CharacterTeamSlot> list3 = list2;
												if (current == null)
												{
													list4 = list3;
													num = 0;
												}
												else
												{
													list4 = list3;
													num = 3;
												}
												continue;
											}
											}
											obj3 = obj2;
											list6 = list5;
											num = 4;
											continue;
											IL_0253:
											list6.Add((CharacterTeamSlot)obj3);
											goto IL_021f;
											continue;
											end_IL_0202:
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
							}
							switch (0)
							{
							default:
							{
								List<DialogueActorGroup> list7 = ((DialogueNodeHandler)(this)).GetAllDialogueActorGroup((Cutscene)(cutscene), (HashSet<DialogueActorGroup>)(null));
								VGame.Core.Pool.PooledObject<List<ActorGroupSnapshot>> pooledObject2 = VGame.Core.Pool.ListPool<DialogueNodeHandler.ActorGroupSnapshot>.Get(out *(List<DialogueNodeHandler.ActorGroupSnapshot>*)((UIntPtr)(&list8)));
								try
								{
									switch (0)
									{
									default:
									{
										List<DialogueActorGroup>.Enumerator enumerator2 = list7.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0371:
												num = 1;
												while (true)
												{
													switch (num)
													{
													case 1:
														if (enumerator2.MoveNext())
														{
															num = 0;
															continue;
														}
														goto end_IL_0333;
													}
													DialogueActorGroup current2 = enumerator2.Current;
													list8.Add(new ActorGroupSnapshot(current2));
													goto IL_0371;
													continue;
													end_IL_0333:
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
												((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
										try
										{
											object obj4;
											if (clientScene == null)
											{
												obj4 = null;
												goto IL_0417;
											}
											num = 2;
											goto IL_03b3;
											IL_03b3:
											while (true)
											{
												switch (num)
												{
												case 0:
													obj4 = null;
													break;
												default:
												{
													CultivationComponent cultivationComponent2 = ((Entity)(clientScene)).CultivationComp();
													if (cultivationComponent2 == null)
													{
														cultivationComponent = cultivationComponent2;
														num = 0;
													}
													else
													{
														cultivationComponent = cultivationComponent2;
														num = 3;
													}
													continue;
												}
												case 3:
													obj4 = ((CultivationComponent)(cultivationComponent)).ScriptComp();
													break;
												case 1:
												{
													CultivationScriptComponent cultivationScriptComponent = (CultivationScriptComponent)obj5;
													enumerator2 = list7.GetEnumerator();
													try
													{
														while (true)
														{
															IL_04c6:
															num = 4;
															while (true)
															{
																switch (num)
																{
																case 6:
																	((CharacterTeamSlot)(characterTeamSlot2)).SetOverrideCharacterID((-1));
																	goto case 5;
																case 3:
																	num2 = ((DialogueNodeHandler)(this)).ResolveActorSlot((DialogueNode)(node), (DialogueActorGroup)(current3), (List<CharacterTeamSlot>)(list2), out *(bool*)((UIntPtr)(&flag)));
																	if (num2 == 0)
																	{
																		break;
																	}
																	if (flag)
																	{
																		num = 0;
																		continue;
																	}
																	goto case 5;
																case 1:
																{
																	CharacterTeamSlot characterTeamSlot = list2[num2 - (1)];
																	if (characterTeamSlot == null)
																	{
																		characterTeamSlot2 = characterTeamSlot;
																		num = 5;
																	}
																	else
																	{
																		characterTeamSlot2 = characterTeamSlot;
																		num = 6;
																	}
																	continue;
																}
																case 5:
																	num = 8;
																	continue;
																default:
																	current3 = enumerator2.Current;
																	if (current3.SlotID != 0)
																	{
																		num = 3;
																		continue;
																	}
																	break;
																case 0:
																	if (num2 > 0)
																	{
																		num = 7;
																		continue;
																	}
																	goto case 5;
																case 7:
																	if (num2 <= list2.Count)
																	{
																		num = 1;
																		continue;
																	}
																	goto case 5;
																case 8:
																	DialogueNodeHandler.ApplyCultivationSlotSwap((DialogueActorGroup)(current3), (List<DialogueActorGroup>)(list7), (List<CharacterTeamSlot>)(list2), (CultivationScriptComponent)(cultivationScriptComponent));
																	break;
																case 4:
																	if (!enumerator2.MoveNext())
																	{
																		goto end_IL_043b;
																	}
																	num = 2;
																	continue;
																}
																goto IL_04c6;
																continue;
																end_IL_043b:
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
															((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
															break;
														}
													}
													return 0 switch
													{
														_ => CutsceneNodeBaseHandler<DialogueNode>.CollectCutsceneManifest((CutsceneNodeBase)(node), (Cutscene)(cutscene), (List<string>)(lstRes), (List<Func<ETTask>>)(lstExtra)), 
													};
												}
												}
												break;
											}
											goto IL_0417;
											IL_0417:
											obj5 = obj4;
											num = 1;
											goto IL_03b3;
										}
										finally
										{
											switch (0)
											{
											default:
											{
												List<ActorGroupSnapshot>.Enumerator enumerator3 = list8.GetEnumerator();
												try
												{
													while (true)
													{
														IL_062d:
														num = 1;
														while (true)
														{
															switch (num)
															{
															case 1:
																if (!enumerator3.MoveNext())
																{
																	goto end_IL_0611;
																}
																num = 0;
																continue;
															}
															ActorGroupSnapshot current4 = enumerator3.Current;
															((DialogueNodeHandler.ActorGroupSnapshot*)((nint)(&current4)))->Restore();
															goto IL_062d;
															continue;
															end_IL_0611:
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
														((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
														break;
													}
												}
												break;
											}
											}
										}
									}
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
							}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_0182:
					obj6 = obj7;
					num = 11;
					break;
					IL_0141:
					num = 8;
					break;
					IL_01ac:
					obj = obj8;
					num = 3;
					break;
				}
			}
		}

		public unsafe override void OnNodePreload(DialogueNode flowNode, List<string> lstRes)
		{
			switch (0)
			{
			default:
			{
				((CutsceneNodeBaseHandler<DialogueNode>)(this)).OnNodePreload((DialogueNode)(flowNode), (List<string>)(lstRes));
				((DialogueNodeHandler)(this)).GetSceneReskey((((DialogueNode)(flowNode)).LoadSceneID), (flowNode.sceneGroupId), (List<string>)(lstRes));
				DialogueNodeHandler.GetSlotLightTemplateReskeys((DialogueNode)(flowNode), (List<string>)(lstRes));
				HashSet<int> hashSet = default;
				VGame.Core.Pool.PooledObject<HashSet<int>> pooledObject = VGame.Core.Pool.HashSetPool<int>.Get(out *(HashSet<int>*)((UIntPtr)(&hashSet)));
				try
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						default:
							StoryCharacterPreloadUtil.CollectSlotOverrideCharacterIds((List<CharacterSlot>)(flowNode.characterSlots), (HashSet<int>)(hashSet));
							if (((HashSet<int>)(hashSet)).Count == 0)
							{
								return;
							}
							break;
						case 0:
							StoryCharacterPreloadUtil.AddCharacterPrefabPaths((IReadOnlyCollection<int>)(hashSet), (List<string>)(lstRes));
							return;
						}
						num = 0;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private static void GetSlotLightTemplateReskeys(DialogueNode flowNode, List<string> lst)
		{
			switch (0)
			{
			default:
			{
				List<CharacterSlot>.Enumerator enumerator = flowNode.characterSlots.GetEnumerator();
				try
				{
					CharacterSlot current = default;
					CEditorLightTemplateTable cEditorLightTemplateTable = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (current.LightTemplateID > 0)
								{
									num = 2;
									continue;
								}
								break;
							case 3:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							case 4:
								if (!string.IsNullOrEmpty(((CEditorLightTemplateTable)(cEditorLightTemplateTable)).FileName))
								{
									num = 5;
									continue;
								}
								break;
							case 2:
								cEditorLightTemplateTable = ((TbCEditorLightTemplateTable)(((Tables)(CfgManager.tables)).TbCEditorLightTemplateTable)).GetOrDefault((current.LightTemplateID));
								if (cEditorLightTemplateTable != null)
								{
									num = 4;
									continue;
								}
								break;
							case 1:
								lst.Add(((CEditorLightTemplateTable)(cEditorLightTemplateTable)).FileName);
								break;
							case 5:
								if (!lst.Contains(((CEditorLightTemplateTable)(cEditorLightTemplateTable)).FileName))
								{
									num = 1;
									continue;
								}
								break;
							}
							break;
						}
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
			}
			}
		}

		public void GetSceneReskey(int sceneID, int sceneLightInfoId, List<string> lst)
		{
			SceneLightData sceneLightData = default;
			StoryScene storyScene = default;
						goto __obf_state_175_default;
			__obf_state_175_2:
				if (!string.IsNullOrEmpty(((SceneLightData)(sceneLightData)).SceneLightmapData))
				{
					goto __obf_state_175_6;
				}
				goto IL_0077;
			__obf_state_175_default:
				storyScene = ((TbStoryScene)(((Tables)(CfgManager.tables)).TbStoryScene)).GetOrDefault((sceneID));
				if (storyScene == null)
				{
					return;
				}
				goto __obf_state_175_3;
			__obf_state_175_7:
				lst.Add(((SceneLightData)(sceneLightData)).SceneWeatherData);
				return;
			__obf_state_175_0:
				if (!lst.Contains(((SceneLightData)(sceneLightData)).SceneWeatherData))
				{
					goto __obf_state_175_7;
				}
				return;
			__obf_state_175_1:
				lst.Add(((SceneLightData)(sceneLightData)).SceneLightmapData);
				goto IL_0077;
			__obf_state_175_4:
				if (!string.IsNullOrEmpty(((SceneLightData)(sceneLightData)).SceneWeatherData))
				{
					goto __obf_state_175_0;
				}
				return;
			__obf_state_175_6:
				if (!lst.Contains(((SceneLightData)(sceneLightData)).SceneLightmapData))
				{
					goto __obf_state_175_1;
				}
				goto IL_0077;
			__obf_state_175_3:
				{
					LoadStorySceneUtil.AddScenePrefabDependencies((CBasesScene)(storyScene), (List<string>)(lst));
					sceneLightData = LoadStorySceneUtil.GetSceneLightDataByInfoId((sceneID), (sceneLightInfoId));
					if (sceneLightData != null)
					{
						goto __obf_state_175_2;
					}
					return;
				}
			IL_0077:
				goto __obf_state_175_4;


		}

		protected override void RegisterCustomPorts(DialogueNode flowNode)
		{
			int num = 7;
			int num2 = default;
			int num3 = default;
			EDialogueStopType stopType = default;
			GameObject gameObject = default;
			DialogueNode dialogueNode2 = default;
			DialogueNode dialogueNode3 = default;
			object obj2 = default;
			int num4 = default;
			while (true)
			{
				DialogueNode dialogueNode;
				object obj;
				switch (num)
				{
				case 6:
					flowNode.outSelectionDict = new Dictionary<int, FlowOutput>();
					num2 = 0;
					goto IL_0308;
				case 18:
					if (flowNode.canTimeout)
					{
						num = 10;
						break;
					}
					goto IL_04c2;
				case 15:
				{
					Dictionary<int, FlowOutput> outSelectionDict2 = flowNode.outSelectionDict;
					int key3 = Convert.ToInt32(flowNode.choiceIds[num3]);
					string text5 = ZString.Format((string)("{0}|{1}"), (string)(flowNode.choiceIds[num3]), (string)(flowNode.choiceNams[num3]));
					TraceRt.ViewEnter((221805212));
					FlowOutput value3 = ((FlowNode)(flowNode)).AddFlowOutput((string)(text5), (string)(""));
					TraceRt.ViewExit();
					outSelectionDict2.Add(key3, value3);
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_01af;
				}
				case 0:
					if (num2 >= flowNode.choiceIds.Count)
					{
						goto IL_02c0;
					}
					num = 17;
					break;
				case 20:
					stopType = flowNode.stopType;
					num = ((stopType != (EDialogueStopType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 11 : 5);
					break;
				case 5:
					flowNode.outSelectionDict = new Dictionary<int, FlowOutput>();
					num3 = 0;
					goto IL_01af;
				case 9:
				{
					GameObject gameObject2 = ((CutsceneNodeBase)(flowNode)).cutscenePrefab;
					if ((object)gameObject2 == null)
					{
						gameObject = gameObject2;
						dialogueNode2 = flowNode;
						num = 19;
					}
					else
					{
						gameObject = gameObject2;
						dialogueNode2 = flowNode;
						num = 1;
					}
					break;
				}
				case 8:
				{
					TraceRt.ViewEnter((ExprUtility.Multiply((669537537), (-176552505))));
					FlowOutput skipOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)("SkipOut"), (string)(""));
					TraceRt.ViewExit();
					flowNode.skipOutput = skipOutput;
					return;
				}
				case 11:
					if (stopType == (EDialogueStopType)2)
					{
						num = 6;
						break;
					}
					goto IL_02c0;
				case 14:
					((CutsceneNodeBase)(dialogueNode3)).cutscene = (Cutscene)(obj2);
					((DialogueNodeHandler)(this)).GatherCutsceneInfo((DialogueNode)(flowNode));
					goto IL_01a3;
				case 16:
					flowNode.outBranchFlows = new Dictionary<string, FlowOutput>();
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_03ec;
				case 19:
					dialogueNode = dialogueNode2;
					obj = null;
					goto IL_04ee;
				case 4:
					if ((UnityEngine.Object)(((CutsceneNodeBase)(flowNode)).cutscene) == (UnityEngine.Object)(null))
					{
						num = 20;
						break;
					}
					goto IL_02c0;
				case 2:
					num = (Threader.applicationIsPlaying ? 4 : 9);
					break;
				case 10:
				{
					TraceRt.ViewEnter((228739492));
					FlowOutput timeout = ((FlowNode)(flowNode)).AddFlowOutput((string)("超时"), (string)(""));
					TraceRt.ViewExit();
					flowNode.timeout = timeout;
					goto IL_04c2;
				}
				case 3:
					if (num4 < flowNode.branchIDs.Count)
					{
						num = 13;
						break;
					}
					goto IL_01a3;
				case 13:
				{
					Dictionary<string, FlowOutput> outBranchFlows = flowNode.outBranchFlows;
					string key2 = flowNode.branchIDs[num4];
					string text3 = flowNode.branchNames[num4];
					string text4 = flowNode.branchIDs[num4];
					TraceRt.ViewEnter((222443576));
					FlowOutput value2 = ((FlowNode)(flowNode)).AddFlowOutput((string)(text3), (string)(text4));
					TraceRt.ViewExit();
					outBranchFlows.Add(key2, value2);
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_03ec;
				}
				case 12:
					if (flowNode.canSkip)
					{
						num = 8;
						break;
					}
					return;
				case 1:
					dialogueNode = dialogueNode2;
					obj = ((GameObject)(gameObject)).GetComponent<Cutscene>();
					goto IL_04ee;
				default:
					if (flowNode.res != null)
					{
						num = 2;
						break;
					}
					goto IL_01a3;
				case 21:
					if (num3 < flowNode.choiceIds.Count)
					{
						num = 15;
						break;
					}
					goto IL_02c0;
				case 17:
					{
						int key = DialogueUtil.GetLastBracketInt((string)(flowNode.choiceIds[num2]));
						Dictionary<int, FlowOutput> outSelectionDict = flowNode.outSelectionDict;
						string text = flowNode.choiceNams[num2];
						string text2 = flowNode.choiceIds[num2];
						TraceRt.ViewEnter((400510596));
						FlowOutput value = ((FlowNode)(flowNode)).AddFlowOutput((string)(text), (string)(text2));
						TraceRt.ViewExit();
						outSelectionDict.Add(key, value);
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0308;
					}
					IL_0308:
					num = 0;
					break;
					IL_04c2:
					num = 12;
					break;
					IL_02c0:
					num = 16;
					break;
					IL_04ee:
					obj2 = obj;
					dialogueNode3 = dialogueNode;
					num = 14;
					break;
					IL_03ec:
					num = 3;
					break;
					IL_01a3:
					num = 18;
					break;
					IL_01af:
					num = 21;
					break;
				}
			}
		}

		private unsafe void GatherCutsceneInfo(DialogueNode flowNode)
		{
			int num = 8;
			CDialogueChoice cDialogueChoice = default;
			DialogueText dialogueText = default;
			int num3 = default;
			RandomOptionData randomOptionData = default;
			IDialogueChoiceStep dialogueChoiceStep = default;
			GuidedInteractionPanel guidedInteractionPanel = default;
			int num2 = default;
			GameObject gameObject = default;
			GuidedInteractionClip guidedInteractionClip = default;
			Dictionary<int, FlowOutput> dictionary = default;
			while (true)
			{
				string text4;
				Dictionary<int, FlowOutput> outSelectionDict4;
				int key3;
				string text5;
				FlowOutput value3;
				switch (num)
				{
				case 19:
					num = 5;
					break;
				case 7:
					cDialogueChoice = ((DialogueText)(dialogueText)).Choices[num3];
					if (((CDialogueChoice)(cDialogueChoice)).ChoiceType == 3)
					{
						num = 3;
						break;
					}
					num = 0;
					goto IL_05d1;
				case 3:
					randomOptionData = ((TbOptionRandomPool)(((Tables)(CfgManager.tables)).TbOptionRandomPool)).GetOrDefault((int.Parse(((CDialogueChoice)(cDialogueChoice)).ChoiceParam)));
					if (randomOptionData != null)
					{
						num = 17;
						break;
					}
					goto IL_05ea;
				case 13:
					dialogueChoiceStep = ((DialogueNodeHandler)(this)).FindLastChoiceAction((DialogueNode)(flowNode));
					num = ((dialogueChoiceStep != null) ? 1 : 9);
					break;
				case 18:
				{
					GuidedInteractionCompBase guidedInteractionCompBase = guidedInteractionPanel.AllGuidedInteractionComp[num2];
					int compId = guidedInteractionCompBase.CompId;
					flowNode.choiceIds.Add(compId.ToString());
					flowNode.choiceNams.Add(guidedInteractionCompBase.CompName);
					Dictionary<int, FlowOutput> outSelectionDict2 = flowNode.outSelectionDict;
					int key2 = compId;
					string text3 = ZString.Format((string)("{0}|{1}"), (string)(flowNode.choiceIds[num2]), (string)(flowNode.choiceNams[num2]));
					TraceRt.ViewEnter((382065096));
					FlowOutput value2 = ((FlowNode)(flowNode)).AddFlowOutput((string)(text3), (string)(""));
					TraceRt.ViewExit();
					outSelectionDict2.Add(key2, value2);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00ae;
				}
				case 4:
					guidedInteractionPanel = ((GameObject)(gameObject)).GetComponent<GuidedInteractionPanel>();
					flowNode.outSelectionDict = new Dictionary<int, FlowOutput>();
					num2 = 0;
					goto IL_00ae;
				case 10:
					flowNode.outSelectionDict = new Dictionary<int, FlowOutput>();
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_05fc;
				case 16:
					flowNode.stopType = (EDialogueStopType)(1);
					gameObject = ResManager.Load<GameObject>((string)(((GuidedInteractionClip)(guidedInteractionClip)).GetPanelPath()));
					num = ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null) ? 12 : 4);
					break;
				case 15:
					dictionary.Clear();
					goto case 19;
				case 5:
					flowNode.choiceIds.Clear();
					flowNode.choiceNams.Clear();
					flowNode.branchIDs.Clear();
					flowNode.branchNames.Clear();
					if ((UnityEngine.Object)(((CutsceneNodeBase)(flowNode)).cutscene) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 11;
					break;
				case 12:
					Log.Error((string)(ZString.Format((string)("PanelPrefab is null, panelPath={0}"), (string)(((GuidedInteractionClip)(guidedInteractionClip)).GetPanelPath()))));
					return;
				case 11:
					((DialogueNodeHandler)(this)).GatherStepActions((DialogueNode)(flowNode));
					if (flowNode.stepActions.Count > 0)
					{
						num = 6;
						break;
					}
					return;
				case 0:
					if (((DialogueText)(dialogueText)).UI != (UIType)16)
					{
						return;
					}
					goto IL_0339;
				case 6:
					num = ((!((DialogueNodeHandler)(this)).FindLastGuidedInteraction((DialogueNode)(flowNode), out *(GuidedInteractionClip*)((UIntPtr)(&guidedInteractionClip)))) ? 13 : 16);
					break;
				default:
				{
					flowNode.stopType = (EDialogueStopType)ExprUtility.Multiply((-1691519837), (0));
					flowNode.canTimeout = (byte)(0) != 0;
					flowNode.timeout = null;
					Dictionary<int, FlowOutput> outSelectionDict3 = flowNode.outSelectionDict;
					if (outSelectionDict3 == null)
					{
						dictionary = outSelectionDict3;
						num = 19;
					}
					else
					{
						dictionary = outSelectionDict3;
						num = 15;
					}
					break;
				}
				case 14:
					if (((DialogueText)(dialogueText)).UI != (UIType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 0;
						break;
					}
					goto IL_0339;
				case 9:
					flowNode.stopType = (EDialogueStopType)(0);
					return;
				case 1:
					flowNode.stopType = (EDialogueStopType)2;
					dialogueText = ((IDialogueChoiceStep)(dialogueChoiceStep)).GetChoiceDialogueCfg();
					if (dialogueText != null)
					{
						num = 14;
						break;
					}
					return;
				case 2:
					if (num2 < guidedInteractionPanel.AllGuidedInteractionComp.Count)
					{
						num = 18;
						break;
					}
					return;
				case 17:
					{
						List<SingleOptionData>.Enumerator enumerator = ((RandomOptionData)(randomOptionData)).OptionList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0591:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_04c3;
										}
										num = 0;
										continue;
									}
									SingleOptionData current = enumerator.Current;
									string text = ZString.Format((string)("Opt-{0}[{1}]"), (((DialogueText)(dialogueText)).GroupID), (((SingleOptionData)(current)).OptionID));
									flowNode.choiceIds.Add(text);
									flowNode.choiceNams.Add(((SingleOptionData)(current)).Content);
									Dictionary<int, FlowOutput> outSelectionDict = flowNode.outSelectionDict;
									int key = ((SingleOptionData)(current)).OptionID;
									string text2 = ((SingleOptionData)(current)).Content;
									TraceRt.ViewEnter((360161264));
									FlowOutput value = ((FlowNode)(flowNode)).AddFlowOutput((string)(text2), (string)(text));
									TraceRt.ViewExit();
									outSelectionDict.Add(key, value);
									goto IL_0591;
									continue;
									end_IL_04c3:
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
						goto IL_05ea;
					}
					IL_00ae:
					num = 2;
					break;
					IL_010f:
					num = 7;
					break;
					IL_068c:
					num3 += 1;
					goto IL_05fc;
					IL_05fc:
					num = 3;
					goto IL_05d1;
					IL_0339:
					num = 10;
					break;
					IL_05ea:
					num = 1;
					goto IL_05d1;
					IL_05d1:
					while (true)
					{
						switch (num)
						{
						case 1:
							goto IL_068c;
						case 3:
							goto IL_06ad;
						case 2:
							flowNode.canTimeout = ((DialogueText)(dialogueText)).Time > 0;
							return;
						}
						break;
						IL_06ad:
						if (num3 >= ((DialogueText)(dialogueText)).Choices.Count)
						{
							num = 2;
							continue;
						}
						goto IL_010f;
					}
					text4 = ZString.Format((string)("Opt-{0}[{1}]"), (((DialogueText)(dialogueText)).GroupID), (num3));
					flowNode.choiceIds.Add(text4);
					flowNode.choiceNams.Add(((CDialogueChoice)(cDialogueChoice)).ChoiceContent);
					outSelectionDict4 = flowNode.outSelectionDict;
					key3 = num3;
					text5 = ((CDialogueChoice)(cDialogueChoice)).ChoiceContent;
					TraceRt.ViewEnter((419065999));
					value3 = ((FlowNode)(flowNode)).AddFlowOutput((string)(text5), (string)(text4));
					TraceRt.ViewExit();
					outSelectionDict4.Add(key3, value3);
					goto IL_05ea;
				}
			}
		}

		private void FillReviewBlockReasons(DialogueNode flowNode, IDialogueChoiceStep choiceAction)
		{
			if (choiceAction == null || flowNode == null)
			{
				return;
			}
			int num = 7;
			Story story = default;
			IDialogueChoiceStep dialogueChoiceStep3 = default;
			IDialogueChoiceStep dialogueChoiceStep = default;
			int num2 = default;
			KeyValuePair<int, FlowOutput> current = default;
			EReviewChoiceBlockReason eReviewChoiceBlockReason = default;
			while (true)
			{
				IDialogueChoiceStep dialogueChoiceStep2;
				int num3;
				switch (num)
				{
				default:
					((IDialogueChoiceStep)(choiceAction)).ReviewBlockReasons = (Dictionary<int, EReviewChoiceBlockReason>)(null);
					((IDialogueChoiceStep)(choiceAction)).ReviewTimeoutBlocked = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					story = ((Node)(flowNode)).GraphAgent<Story>();
					if (story != null)
					{
						num = 1;
						break;
					}
					return;
				case 2:
					dialogueChoiceStep2 = dialogueChoiceStep3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01c6;
				case 9:
					((IDialogueChoiceStep)(dialogueChoiceStep)).ReviewTimeoutBlocked = (((byte)num2)) != 0;
					if (flowNode.outSelectionDict == null)
					{
						return;
					}
					num = 3;
					break;
				case 4:
					dialogueChoiceStep2 = dialogueChoiceStep3;
					num3 = (((((StoryReviewSession)(((Story)(story)).ReviewSession)).IsPinReachable((FlowOutput)(flowNode.timeout)) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_01c6;
				case 3:
					if (flowNode.outSelectionDict.Count <= 0)
					{
						return;
					}
					num = 5;
					break;
				case 0:
					if (flowNode.timeout != null)
					{
						dialogueChoiceStep3 = choiceAction;
						num = 4;
					}
					else
					{
						dialogueChoiceStep3 = choiceAction;
						num = 2;
					}
					break;
				case 1:
					if (!((Story)(story)).IsReviewing)
					{
						return;
					}
					num = 8;
					break;
				case 6:
					if (!((StoryReviewSession)(((Story)(story)).ReviewSession)).IsAdditionStory)
					{
						num = 0;
						break;
					}
					return;
				case 8:
					if (((Story)(story)).ReviewSession != null)
					{
						num = 6;
						break;
					}
					return;
				case 5:
					{
						Dictionary<int, EReviewChoiceBlockReason> dictionary = null;
						Dictionary<int, FlowOutput>.Enumerator enumerator = flowNode.outSelectionDict.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0202:
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										eReviewChoiceBlockReason = ((StoryReviewSession)(((Story)(story)).ReviewSession)).GetPinBlockReason((FlowOutput)(current.Value));
										if (eReviewChoiceBlockReason != EReviewChoiceBlockReason.None)
										{
											if (dictionary == null)
											{
												dictionary = new Dictionary<int, EReviewChoiceBlockReason>();
											}
											num = 2;
											continue;
										}
										break;
									case 2:
										dictionary[current.Key] = eReviewChoiceBlockReason;
										break;
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_01ed;
										}
										num = 1;
										continue;
									}
									goto IL_0202;
									continue;
									end_IL_01ed:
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
						switch (0)
						{
						}
						((IDialogueChoiceStep)(choiceAction)).ReviewBlockReasons = (Dictionary<int, EReviewChoiceBlockReason>)(dictionary);
						return;
					}
					IL_01c6:
					num2 = num3;
					dialogueChoiceStep = dialogueChoiceStep2;
					num = 9;
					break;
				}
			}
		}

		private bool FindLastGuidedInteraction(DialogueNode flowNode, out GuidedInteractionClip guidedInteractionClip)
		{
			int num = 2;
			int num2 = default;
			GuidedInteractionClip guidedInteractionClip2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 -= 1;
					goto IL_0051;
				case 4:
					num = ((num2 >= 0) ? 3 : 5);
					break;
				case 3:
					guidedInteractionClip2 = flowNode.stepActions[num2] as GuidedInteractionClip;
					num = (((object)guidedInteractionClip2 == null) ? 1 : 0);
					break;
				case 0:
					guidedInteractionClip = guidedInteractionClip2;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					num2 = flowNode.stepActions.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0051;
				case 5:
					{
						guidedInteractionClip = null;
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0051:
					num = 4;
					break;
				}
			}
		}

		private unsafe void ApplyReviewGuidedInteractionFilter(DialogueNode flowNode)
		{
			if (flowNode == null)
			{
				return;
			}
			int num = 5;
			Story story = default;
			GuidedInteractionClip guidedInteractionClip = default;
			KeyValuePair<int, FlowOutput> current = default;
			int current2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!((Story)(story)).IsReviewing)
					{
						return;
					}
					num = 9;
					break;
				default:
					if (flowNode.stopType != (EDialogueStopType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return;
					}
					num = 1;
					break;
				case 7:
					if (!((DialogueNodeHandler)(this)).FindLastGuidedInteraction((DialogueNode)(flowNode), out *(GuidedInteractionClip*)((UIntPtr)(&guidedInteractionClip))))
					{
						return;
					}
					num = 6;
					break;
				case 6:
					if ((UnityEngine.Object)(guidedInteractionClip) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 4;
					break;
				case 9:
					if (((Story)(story)).ReviewSession == null)
					{
						return;
					}
					num = 0;
					break;
				case 2:
					if (flowNode.outSelectionDict == null)
					{
						return;
					}
					num = 8;
					break;
				case 8:
					if (flowNode.outSelectionDict.Count <= 0)
					{
						return;
					}
					num = 7;
					break;
				case 0:
					if (((StoryReviewSession)(((Story)(story)).ReviewSession)).IsAdditionStory)
					{
						return;
					}
					num = 2;
					break;
				case 1:
					story = ((Node)(flowNode)).GraphAgent<Story>();
					if (story == null)
					{
						return;
					}
					num = 3;
					break;
				case 4:
				{
					List<int> list = null;
					Dictionary<int, FlowOutput>.Enumerator enumerator = flowNode.outSelectionDict.GetEnumerator();
					try
					{
						while (true)
						{
							IL_01ba:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 2:
									list.Add(current.Key);
									break;
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0196;
									}
									num = 1;
									continue;
								default:
									current = enumerator.Current;
									if (!((StoryReviewSession)(((Story)(story)).ReviewSession)).IsPinReachable((FlowOutput)(current.Value)))
									{
										if (list == null)
										{
											list = new List<int>();
										}
										num = 2;
										continue;
									}
									break;
								}
								goto IL_01ba;
								continue;
								end_IL_0196:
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
					num = 1;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (flowNode.hasChoiceIds != null)
							{
								num = 2;
								continue;
							}
							break;
						default:
							if (flowNode.canRepeat)
							{
								num = 0;
								continue;
							}
							break;
						case 2:
						{
							List<int>.Enumerator enumerator2 = flowNode.hasChoiceIds.GetEnumerator();
							try
							{
								while (true)
								{
									IL_02f8:
									num = 2;
									while (true)
									{
										switch (num)
										{
										case 1:
											list.Add(current2);
											break;
										case 0:
											if (!list.Contains(current2))
											{
												num = 1;
												continue;
											}
											break;
										case 2:
											if (!enumerator2.MoveNext())
											{
												goto end_IL_02af;
											}
											num = 3;
											continue;
										default:
											current2 = enumerator2.Current;
											if (list == null)
											{
												list = new List<int>();
											}
											num = 0;
											continue;
										}
										goto IL_02f8;
										continue;
										end_IL_02af:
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
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							break;
						}
						}
						break;
					}
					if (list == null)
					{
						return;
					}
					num = 0;
					while (true)
					{
						switch (num)
						{
						default:
							if (list.Count == 0)
							{
								return;
							}
							break;
						case 1:
							GuidedInteractionClip.TryApplySelectedIDs((GuidedInteractionClip)(guidedInteractionClip), (List<int>)(list));
							return;
						}
						num = 1;
					}
				}
				}
			}
		}

		private bool ShouldAbortReviewGuidedInteraction(DialogueNode flowNode)
		{
			int num;
			if (flowNode != null)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_0101;
			IL_0101:
			num = 3;
			goto IL_000c;
			IL_000c:
			Story story = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					story = ((Node)(flowNode)).GraphAgent<Story>();
					if (story != null)
					{
						num = 4;
						continue;
					}
					goto IL_014c;
				case 3:
					return (byte)(0) != 0;
				case 10:
					if (flowNode.outSelectionDict.Count <= 0)
					{
						goto IL_0134;
					}
					num = 5;
					continue;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(0) != 0;
				case 9:
					if (((Story)(story)).ReviewSession != null)
					{
						num = 2;
						continue;
					}
					goto IL_014c;
				case 6:
					if (flowNode.outSelectionDict != null)
					{
						num = 10;
						continue;
					}
					goto IL_0134;
				case 2:
					if (!((StoryReviewSession)(((Story)(story)).ReviewSession)).IsAdditionStory)
					{
						num = 6;
						continue;
					}
					goto IL_014c;
				case 4:
					if (((Story)(story)).IsReviewing)
					{
						num = 9;
						continue;
					}
					goto IL_014c;
				case 5:
					{
						Dictionary<int, FlowOutput>.Enumerator enumerator = flowNode.outSelectionDict.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01c8:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_01a8;
										}
										num = 2;
										continue;
									case 0:
										return (byte)(0) != 0;
									}
									KeyValuePair<int, FlowOutput> current = enumerator.Current;
									if (((StoryReviewSession)(((Story)(story)).ReviewSession)).IsPinReachable((FlowOutput)(current.Value)))
									{
										num = 0;
										continue;
									}
									goto IL_01c8;
									continue;
									end_IL_01a8:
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
						return 0 switch
						{
							_ => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, 
						};
					}
					IL_0134:
					num = 1;
					continue;
					IL_014c:
					num = 8;
					continue;
				}
				if (flowNode.stopType != (EDialogueStopType)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					break;
				}
				num = 7;
			}
			goto IL_0101;
		}

		private IDialogueChoiceStep FindLastChoiceAction(DialogueNode flowNode)
		{
			int num2 = default;
			IDialogueChoiceStep dialogueChoiceStep = default;
						goto __obf_state_176_default;
			__obf_state_176_default:
				num2 = flowNode.stepActions.Count - (1);
				goto IL_0074;
			__obf_state_176_3:
				if (((IDialogueChoiceStep)(dialogueChoiceStep)).HasChoice)
				{
					return dialogueChoiceStep;
				}
				goto IL_00a4;
			__obf_state_176_1:
				dialogueChoiceStep = flowNode.stepActions[num2] as IDialogueChoiceStep;
				if (dialogueChoiceStep != null)
				{
					goto __obf_state_176_3;
				}
				goto IL_00a4;
			__obf_state_176_4:
				if (num2 >= 0)
				{
					goto __obf_state_176_1;
				}
				return null;
			__obf_state_176_2:
				{
					num2 -= 1;
					goto IL_0074;
				}
			IL_0074:
				goto __obf_state_176_4;
			IL_00a4:
				goto __obf_state_176_2;


		}

		private bool IsDynamicChoiceSelect(DialogueNode flowNode, DialogueText dialogueCfg, int selectIdx)
		{
			int num;
			if (dialogueCfg != null)
			{
				num = 6;
				goto IL_0009;
			}
			goto IL_0089;
			IL_0089:
			num = 5;
			goto IL_0009;
			IL_0009:
			RandomOptionData randomOptionData = default;
			object obj2 = default;
			CDialogueChoice current = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 4:
					if (selectIdx < ((DialogueText)(dialogueCfg)).Choices.Count)
					{
						num = 2;
						continue;
					}
					goto IL_00ca;
				case 2:
					return ((CDialogueChoice)(((DialogueText)(dialogueCfg)).Choices[selectIdx])).ChoiceType == 3;
				default:
					if (((DialogueText)(dialogueCfg)).Choices != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					if (selectIdx >= 0)
					{
						num = 4;
						continue;
					}
					goto IL_00ca;
				case 1:
					if (flowNode.outSelectionDict == null)
					{
						break;
					}
					num = 0;
					continue;
				case 3:
					{
						List<CDialogueChoice>.Enumerator enumerator = ((DialogueText)(dialogueCfg)).Choices.GetEnumerator();
						try
						{
							while (true)
							{
								switch (0)
								{
								default:
									if (!enumerator.MoveNext())
									{
										break;
									}
									num = 3;
									while (true)
									{
										object obj;
										switch (num)
										{
										case 2:
											obj = ((RandomOptionData)(randomOptionData)).OptionList;
											goto IL_01c7;
										case 4:
											if (obj2 != null)
											{
												num = 0;
												continue;
											}
											break;
										default:
											current = enumerator.Current;
											if (((CDialogueChoice)(current)).ChoiceType == 3)
											{
												num = 1;
												continue;
											}
											break;
										case 1:
										{
											int.TryParse(((CDialogueChoice)(current)).ChoiceParam, out var result);
											randomOptionData = ((TbOptionRandomPool)(((Tables)(CfgManager.tables)).TbOptionRandomPool)).GetOrDefault((result));
											if (randomOptionData == null)
											{
												obj = null;
												goto IL_01c7;
											}
											num = 2;
											continue;
										}
										case 0:
											{
												List<SingleOptionData>.Enumerator enumerator2 = ((RandomOptionData)(randomOptionData)).OptionList.GetEnumerator();
												try
												{
													while (true)
													{
														IL_020e:
														num = 0;
														while (true)
														{
															switch (num)
															{
															case 0:
																if (!enumerator2.MoveNext())
																{
																	goto end_IL_01f0;
																}
																num = 2;
																continue;
															case 1:
																return (byte)(1) != 0;
															}
															if (((SingleOptionData)(enumerator2.Current)).OptionID == selectIdx)
															{
																num = 1;
																continue;
															}
															goto IL_020e;
															continue;
															end_IL_01f0:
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
														((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
														break;
													}
												}
												break;
											}
											IL_01c7:
											obj2 = obj;
											num = 4;
											continue;
										}
										break;
									}
									continue;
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
						return 0 switch
						{
							_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
						};
					}
					IL_00ca:
					num = 3;
					continue;
				}
				break;
			}
			goto IL_0089;
		}

		private unsafe void GatherStepActions(DialogueNode flowNode)
		{
			int num = 0;
			CutsceneGroup current = default;
			CutsceneTrack current2 = default;
			IDialogueStep dialogueStep = default;
			SayAction sayAction = default;
			Story story = default;
			List<IDialogueStep> list = default;
			GuidedInteractionClip guidedInteractionClip = default;
			IDialogueChoiceStep dialogueChoiceStep2 = default;
			Comparison<IDialogueStep> comparison = default;
			IDialogueChoiceStep dialogueChoiceStep = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((CutsceneNodeBase)(flowNode)).cutscene) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
				{
					flowNode.stepActions = new List<IDialogueStep>();
					List<CutsceneGroup>.Enumerator enumerator = ((CutsceneNodeBase)(flowNode)).cutscene.groups.GetEnumerator();
					try
					{
						while (true)
						{
							switch (0)
							{
							default:
								if (!enumerator.MoveNext())
								{
									break;
								}
								num = 1;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
										{
											goto IL_00ab;
										}
										break;
									case 0:
									{
										List<CutsceneTrack>.Enumerator enumerator2 = ((CutsceneGroup)(current)).tracks.GetEnumerator();
										try
										{
											while (true)
											{
												switch (0)
												{
												default:
													if (!enumerator2.MoveNext())
													{
														break;
													}
													num = 1;
													while (true)
													{
														switch (num)
														{
														default:
															current2 = enumerator2.Current;
															if (!(UnityEngine.Object)(current2) == (UnityEngine.Object)(null))
															{
																goto IL_00fc;
															}
															break;
														case 0:
														{
															List<Slate.ActionClip>.Enumerator enumerator3 = ((CutsceneTrack)(current2)).clips.GetEnumerator();
															try
															{
																while (true)
																{
																	IL_017f:
																	num = 3;
																	while (true)
																	{
																		switch (num)
																		{
																		case 3:
																			if (!enumerator3.MoveNext())
																			{
																				goto end_IL_012f;
																			}
																			num = 0;
																			continue;
																		default:
																			dialogueStep = enumerator3.Current as IDialogueStep;
																			if (dialogueStep != null)
																			{
																				num = 1;
																				continue;
																			}
																			break;
																		case 4:
																			flowNode.stepActions.Add(dialogueStep);
																			break;
																		case 1:
																			sayAction = dialogueStep as SayAction;
																			if ((object)sayAction != null)
																			{
																				num = 2;
																				continue;
																			}
																			goto IL_0188;
																		case 2:
																			{
																				if (sayAction.SubtitleLayer == (EDialogueSubtitleLayer)(1))
																				{
																					break;
																				}
																				goto IL_0188;
																			}
																			IL_0188:
																			num = 4;
																			continue;
																		}
																		goto IL_017f;
																		continue;
																		end_IL_012f:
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
																	((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
																	break;
																}
															}
															break;
														}
														}
														break;
														IL_00fc:
														num = 0;
													}
													continue;
												}
												break;
											}
										}
										finally
										{
											switch (0)
											{
											default:
												((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
										break;
									}
									}
									break;
									IL_00ab:
									num = 0;
								}
								continue;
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
					num = 9;
					while (true)
					{
						List<IDialogueStep> list2;
						Comparison<IDialogueStep> comparison2;
						switch (num)
						{
						case 12:
							story = ((Node)(flowNode)).GraphAgent<Story>();
							if (story != null)
							{
								num = 14;
								continue;
							}
							return;
						case 14:
							if (((Story)(story)).IsReviewing)
							{
								num = 13;
								continue;
							}
							return;
						case 1:
							((DialogueNodeHandler)(this)).ApplyReviewGuidedInteractionFilter((DialogueNode)(flowNode));
							return;
						case 3:
							list2 = list;
							comparison2 = (<>c.<>9__13_0 = (IDialogueStep s1, IDialogueStep s2) => ((IDialogueStep)(s1)).GetStepStartTime().CompareTo(((IDialogueStep)(s2)).GetStepStartTime()));
							break;
						case 2:
							((DialogueNodeHandler)(this)).FindLastGuidedInteraction((DialogueNode)(flowNode), out *(GuidedInteractionClip*)((UIntPtr)(&guidedInteractionClip)));
							if ((UnityEngine.Object)(guidedInteractionClip) != (UnityEngine.Object)(null))
							{
								num = 8;
								continue;
							}
							goto IL_0381;
						case 6:
							if (flowNode.repeatChoice)
							{
								num = 0;
								continue;
							}
							goto IL_0300;
						case 5:
							((IDialogueChoiceStep)(dialogueChoiceStep2)).SelectedIDs = (List<int>)(flowNode.hasChoiceIds);
							((IDialogueChoiceStep)(dialogueChoiceStep2)).HideSelectedBtn = ((flowNode.repeatChoiceHide ? ((byte)1) : ((byte)0))) != 0;
							goto IL_0300;
						default:
							list2 = flowNode.stepActions;
							comparison2 = <>c.<>9__13_0;
							if (comparison2 == null)
							{
								comparison = comparison2;
								list = list2;
								num = 3;
								continue;
							}
							break;
						case 8:
							guidedInteractionClip.SelectedIDs = flowNode.hasChoiceIds;
							goto IL_0381;
						case 10:
							if (flowNode.canRepeat)
							{
								num = 2;
								continue;
							}
							goto IL_0381;
						case 13:
							dialogueChoiceStep = ((DialogueNodeHandler)(this)).FindLastChoiceAction((DialogueNode)(flowNode));
							if (dialogueChoiceStep != null)
							{
								num = 4;
								continue;
							}
							goto IL_045c;
						case 11:
							list.Sort(comparison);
							if (flowNode.repeatChoiceHide)
							{
								num = 7;
								continue;
							}
							goto IL_050e;
						case 0:
							dialogueChoiceStep2 = ((DialogueNodeHandler)(this)).FindLastChoiceAction((DialogueNode)(flowNode));
							if (dialogueChoiceStep2 != null)
							{
								num = 5;
								continue;
							}
							goto IL_0300;
						case 7:
							flowNode.repeatChoice = (byte)(1) != 0;
							goto IL_050e;
						case 4:
							{
								((IDialogueChoiceStep)(dialogueChoiceStep)).SelectedIDs = (List<int>)(flowNode.hasChoiceIds);
								((IDialogueChoiceStep)(dialogueChoiceStep)).HideSelectedBtn = (((byte)(0))) != 0;
								((DialogueNodeHandler)(this)).FillReviewBlockReasons((DialogueNode)(flowNode), (IDialogueChoiceStep)(dialogueChoiceStep));
								goto IL_045c;
							}
							IL_050e:
							num = 6;
							continue;
							IL_0381:
							num = 12;
							continue;
							IL_045c:
							num = 1;
							continue;
							IL_0300:
							num = 10;
							continue;
						}
						comparison = comparison2;
						list = list2;
						num = 11;
					}
				}
				}
				num = 1;
			}
		}

		private unsafe void InitCutsceneInfo(CutsceneNodeBase node)
		{
			int num = 0;
			Cutscene cutscene4 = default;
			DialogueNode dialogueNode = default;
			Cutscene cutscene2 = default;
			Story story = default;
			Cutscene cutscene = default;
			int ownerStoryId = default;
			DialogueActorGroup current = default;
			int characterID = default;
			int num2 = default;
			GameObject gameObject = default;
			bool flag = default;
			while (true)
			{
				Cutscene cutscene3;
				int num3;
				switch (num)
				{
				case 1:
					cutscene3 = cutscene4;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ae;
				default:
					dialogueNode = node as DialogueNode;
					if (dialogueNode != null)
					{
						num = 4;
						break;
					}
					return;
				case 4:
				{
					cutscene2 = ((CutsceneNodeBase)(dialogueNode)).cutscene;
					Cutscene cutscene5 = cutscene2;
					Story story2 = ((Node)(dialogueNode)).GraphAgent<Story>();
					if (story2 == null)
					{
						story = story2;
						cutscene4 = cutscene5;
						num = 1;
					}
					else
					{
						story = story2;
						cutscene4 = cutscene5;
						num = 2;
					}
					break;
				}
				case 2:
					cutscene3 = cutscene4;
					num3 = ((Story)(story)).StoryId;
					goto IL_00ae;
				case 3:
					{
						cutscene.OwnerStoryId = ownerStoryId;
						GameObjectExt.GetOrAddComponent<PhysicsRaycaster>((GameObject)(((UnityEngine.Component)(((Cutscene)(cutscene2)).camera)).gameObject));
						cutscene2.sourceGraph = ((Node)(dialogueNode)).graph;
						HashSet<DialogueActorGroup> hashSet = new HashSet<DialogueActorGroup>();
						List<DialogueActorGroup> list = ((DialogueNodeHandler)(this)).GetAllDialogueActorGroup((Cutscene)(cutscene2), (HashSet<DialogueActorGroup>)(hashSet));
						StoryComponent storyComponent = ((Entity)(((Node)(dialogueNode)).ClientScene())).GetComponent<StoryComponent>();
						CultivationScriptComponent cultivationScriptComponent = ((CultivationComponent)(((Entity)(((Node)(dialogueNode)).ClientScene())).CultivationComp())).ScriptComp();
						List<DialogueActorGroup>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								num = 5;
								while (true)
								{
									switch (num)
									{
									case 5:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 8;
										continue;
									case 3:
										((CutsceneGroup)(current)).actor = (GameObject)(((UnityEngine.Component)(cutscene2)).gameObject);
										break;
									case 6:
									{
										characterID = current.CharacterID;
										DialogueNode dialogueNode2 = dialogueNode;
										TraceRt.ViewEnter((440053537));
										string text = ((Node)(dialogueNode2)).name;
										TraceRt.ViewExit();
										Log.LogInfo((string)("{0} slotIndex:{1} characterID:{2} showCharacterId:{3} "), (string)(text), (num2), (((StoryComponent)(storyComponent)).GetCharacterID((ExprUtility.Subtract((num2), (1))))), (characterID));
										gameObject = DialogueUtil.GetDialogueActorFromPool((characterID));
										if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
										{
											num = 7;
											continue;
										}
										goto IL_0381;
									}
									case 4:
										current.ShowSignBoardCharId = -1;
										num2 = ((DialogueNodeHandler)(this)).ResolveActorSlot((DialogueNode)(dialogueNode), (DialogueActorGroup)(current), (List<CharacterTeamSlot>)(((StoryComponent)(storyComponent)).CharacterSlots), out *(bool*)((UIntPtr)(&flag)));
										if (num2 == 0)
										{
											num = 3;
											continue;
										}
										if (flag)
										{
											num = 0;
											continue;
										}
										goto IL_029d;
									case 1:
										((StoryComponent)(storyComponent)).SetCharacterGameObject((num2), (GameObject)(((CutsceneGroup)(current)).actor));
										DialogueNodeHandler.ApplyCultivationSlotSwap((DialogueActorGroup)(current), (List<DialogueActorGroup>)(list), (List<CharacterTeamSlot>)(((StoryComponent)(storyComponent)).CharacterSlots), (CultivationScriptComponent)(cultivationScriptComponent));
										break;
									default:
										current = enumerator.Current;
										if (current.SlotID != 0)
										{
											num = 4;
											continue;
										}
										break;
									case 7:
										((CutsceneGroup)(current)).actor = (GameObject)(gameObject);
										if (((HashSet<DialogueActorGroup>)(hashSet)).Contains((DialogueActorGroup)(current)))
										{
											num = 2;
											continue;
										}
										goto IL_0381;
									case 2:
										cutscene2.SubCutscenePooledActors.Add(new Cutscene.SubCutscenePooledActor
										{
											Group = current,
											CharacterId = characterID,
											Actor = gameObject
										});
										goto IL_0381;
									case 0:
										{
											((StoryComponent)(storyComponent)).SetOverrideCharacterID((num2 - (1)), (-1));
											goto IL_029d;
										}
										IL_029d:
										num = 6;
										continue;
										IL_0381:
										num = 1;
										continue;
									}
									break;
								}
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
					}
					IL_00ae:
					ownerStoryId = num3;
					cutscene = cutscene3;
					num = 3;
					break;
				}
			}
		}

		private static int GetSlotCharacterId(List<CharacterTeamSlot> slots, int slotId)
		{
			if (slots != null)
			{
				int num = 0;
				CharacterTeamSlot characterTeamSlot = default;
				while (true)
				{
					switch (num)
					{
					case 4:
						return -1;
					case 1:
						if (slotId > slots.Count)
						{
							break;
						}
						num = 3;
						continue;
					case 3:
					{
						CharacterTeamSlot characterTeamSlot2 = slots[slotId - (1)];
						if (characterTeamSlot2 == null)
						{
							characterTeamSlot = characterTeamSlot2;
							num = 4;
						}
						else
						{
							characterTeamSlot = characterTeamSlot2;
							num = 2;
						}
						continue;
					}
					default:
						if (slotId > 0)
						{
							num = 1;
							continue;
						}
						break;
					case 2:
						return ((CharacterTeamSlot)(characterTeamSlot)).GetCurrentCharacterID();
					}
					break;
				}
			}
			return -1;
		}

		private unsafe int ResolveActorSlot(DialogueNode node, DialogueActorGroup group, List<CharacterTeamSlot> slots, out bool clearOverride)
		{
			int num = 1;
			int num2 = default;
			CharacterSlot characterSlot = default;
			DialogueActorGroup dialogueActorGroup2 = default;
			int num3 = default;
			DialogueActorGroup dialogueActorGroup = default;
			int characterID = default;
			while (true)
			{
				DialogueActorGroup dialogueActorGroup3;
				int num4;
				switch (num)
				{
				case 5:
					if (((DialogueNodeHandler)(this)).GetCharacterSlot((DialogueNode)(node), (num2), out *(CharacterSlot*)((UIntPtr)(&characterSlot))))
					{
						num = 11;
						break;
					}
					goto IL_0103;
				case 9:
					dialogueActorGroup3 = dialogueActorGroup2;
					num4 = num3;
					goto IL_01bf;
				case 11:
					clearOverride = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num = ((characterSlot.SpeakerPosition != SpeakerPosition.SP_SELF) ? 0 : 4);
					break;
				case 8:
					dialogueActorGroup3 = dialogueActorGroup2;
					num4 = DialogueNodeHandler.GetSlotCharacterId((List<CharacterTeamSlot>)(slots), (num2));
					goto IL_01bf;
				case 6:
					if (((DialogueNodeHandler)(this)).SlotInvalid((DialogueNode)(node), ((int)characterSlot.SpeakerPosition)))
					{
						num = 7;
						break;
					}
					goto IL_0103;
				default:
					num2 = group.SlotID;
					num3 = -1;
					clearOverride = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					if (!group.IgnoreActorSlot)
					{
						num = 5;
						break;
					}
					goto IL_0103;
				case 0:
					if (num2 >= 13)
					{
						num = 2;
						break;
					}
					goto IL_005a;
				case 7:
					num3 = DialogueUtil.GetCharacterID((IPCharacterEnum)((int)characterSlot.CharacterEnum), (AvatarType)((int)characterSlot.AvatarType), (NpcCharacterEnum)((int)characterSlot.NpcCharacterEnum));
					group.avatarType = characterSlot.AvatarType;
					goto IL_0103;
				case 4:
					return ExprUtility.Multiply((-1691519837), (0));
				case 3:
					if (num3 <= 0)
					{
						dialogueActorGroup2 = group;
						num = 8;
					}
					else
					{
						dialogueActorGroup2 = group;
						num = 9;
					}
					break;
				case 2:
					num2 -= 8;
					goto IL_005a;
				case 10:
					{
						dialogueActorGroup.CharacterID = characterID;
						return num2;
					}
					IL_0103:
					num = 3;
					break;
					IL_005a:
					num = 6;
					break;
					IL_01bf:
					characterID = num4;
					dialogueActorGroup = dialogueActorGroup3;
					num = 10;
					break;
				}
			}
		}

		private static void ApplyCultivationSlotSwap(DialogueActorGroup group, List<DialogueActorGroup> groups, List<CharacterTeamSlot> slots, CultivationScriptComponent scriptComp)
		{
			int num = 4;
			int num2 = default;
			int num8 = default;
			DialogueActorGroup dialogueActorGroup2 = default;
			CultivationCharacterData cultivationCharacterData = default;
			IStoryDataProvider storyDataProvider = default;
			int? num6 = default;
			int? num5 = default;
			DialogueActorGroup dialogueActorGroup3 = default;
			int cultivationPosition = default;
			DialogueActorGroup current = default;
			while (true)
			{
				int num7;
				int? num4;
				DialogueActorGroup dialogueActorGroup;
				int num3;
				switch (num)
				{
				case 2:
					num2 = num8;
					if (num2 < 0)
					{
						dialogueActorGroup2 = group;
						num = 6;
					}
					else
					{
						dialogueActorGroup2 = group;
						num = 13;
					}
					break;
				case 10:
				{
					CultivationCharacterData cultivationCharacterData2 = ((CultivationScriptComponent)(scriptComp)).GetCharacterByStoryID((group.CharacterID));
					if (cultivationCharacterData2 == null)
					{
						cultivationCharacterData = cultivationCharacterData2;
						num = 11;
					}
					else
					{
						cultivationCharacterData = cultivationCharacterData2;
						num = 5;
					}
					break;
				}
				case 3:
					num7 = ((IStoryDataProvider)(storyDataProvider)).GetCharacterPositionByStoryID((group.CharacterID));
					goto IL_01fb;
				case 12:
					num6 = num5;
					if (!num6.HasValue)
					{
						num7 = -1;
						goto IL_01fb;
					}
					num = 7;
					break;
				case 5:
					num4 = cultivationCharacterData.Position;
					goto IL_01ed;
				case 1:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					if (storyDataProvider != null)
					{
						num = 3;
					}
					else
					{
						num = ((scriptComp != null) ? 10 : 0);
					}
					break;
				case 7:
					num7 = num6.GetValueOrDefault();
					goto IL_01fb;
				case 0:
					num4 = null;
					goto IL_01ed;
				case 14:
					if (group.CharacterID == DialogueNodeHandler.GetSlotCharacterId((List<CharacterTeamSlot>)(slots), (group.SlotID)))
					{
						return;
					}
					num = 9;
					break;
				case 11:
					num4 = null;
					goto IL_01ed;
				case 13:
					dialogueActorGroup = dialogueActorGroup2;
					num3 = num2;
					goto IL_0225;
				default:
					if (group.UseCultivationPosition)
					{
						num = 1;
						break;
					}
					return;
				case 8:
					dialogueActorGroup3.CultivationPosition = cultivationPosition;
					if (num2 < 0)
					{
						return;
					}
					num = 14;
					break;
				case 6:
					dialogueActorGroup = dialogueActorGroup2;
					num3 = group.SlotID - (1);
					goto IL_0225;
				case 9:
					{
						List<DialogueActorGroup>.Enumerator enumerator = groups.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 2:
										current.SlotID = group.SlotID;
										current.IgnoreActorSlot = (byte)(1) != 0;
										return;
									case 0:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 1;
										continue;
									}
									current = enumerator.Current;
									if (current.SlotID != num2 + (1))
									{
										break;
									}
									num = 2;
								}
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
					}
					IL_01ed:
					num5 = num4;
					num = 12;
					break;
					IL_0225:
					cultivationPosition = num3;
					dialogueActorGroup3 = dialogueActorGroup;
					num = 8;
					break;
					IL_01fb:
					num8 = num7;
					num = 2;
					break;
				}
			}
		}

		private List<DialogueActorGroup> GetAllDialogueActorGroup(Cutscene pCutscene, HashSet<DialogueActorGroup> subCutsceneGroups = null)
		{
			switch (0)
			{
			default:
			{
				List<DialogueActorGroup> list = new List<DialogueActorGroup>();
				List<CutsceneGroup>.Enumerator enumerator = pCutscene.groups.GetEnumerator();
				try
				{
					DialogueActorGroup dialogueActorGroup = default;
					CutsceneGroup cutsceneGroup2 = default;
					SubCutscene subCutscene = default;
					DialogueActorGroup dialogueActorGroup2 = default;
					while (true)
					{
						switch (0)
						{
						}
						if (enumerator.MoveNext())
						{
							int num = 1;
							while (true)
							{
								CutsceneGroup cutsceneGroup;
								switch (num)
								{
								default:
									cutsceneGroup = enumerator.Current;
									dialogueActorGroup = cutsceneGroup as DialogueActorGroup;
									if ((object)dialogueActorGroup != null)
									{
										cutsceneGroup2 = cutsceneGroup;
										num = 0;
										continue;
									}
									goto IL_0084;
								case 0:
									cutsceneGroup = cutsceneGroup2;
									list.Add(dialogueActorGroup);
									goto IL_0084;
								case 2:
									break;
									IL_0084:
									cutsceneGroup2 = cutsceneGroup;
									num = 2;
									continue;
								}
								break;
							}
							List<CutsceneTrack>.Enumerator enumerator2 = ((CutsceneGroup)(cutsceneGroup2)).tracks.GetEnumerator();
							try
							{
								while (true)
								{
									switch (0)
									{
									default:
									{
										if (!enumerator2.MoveNext())
										{
											break;
										}
										switch (0)
										{
										}
										List<Slate.ActionClip>.Enumerator enumerator3 = ((CutsceneTrack)(enumerator2.Current)).clips.GetEnumerator();
										try
										{
											while (true)
											{
												switch (0)
												{
												default:
													if (!enumerator3.MoveNext())
													{
														break;
													}
													num = 3;
													while (true)
													{
														switch (num)
														{
														case 1:
															if (!(UnityEngine.Object)(subCutscene) == (UnityEngine.Object)(null))
															{
																num = 4;
																continue;
															}
															goto IL_0134;
														default:
															subCutscene = enumerator3.Current as SubCutscene;
															if ((object)subCutscene != null)
															{
																num = 1;
																continue;
															}
															break;
														case 2:
															Log.LogError((string)("SubCutscene is null. CurCutscene:{0}"), (string)(((UnityEngine.Object)(pCutscene)).name));
															break;
														case 4:
															if (!(UnityEngine.Object)(subCutscene.subCutscene) == (UnityEngine.Object)(null))
															{
																num = 0;
																continue;
															}
															goto IL_0134;
														case 0:
															{
																List<CutsceneGroup>.Enumerator enumerator4 = subCutscene.subCutscene.groups.GetEnumerator();
																try
																{
																	while (true)
																	{
																		IL_0203:
																		num = 1;
																		while (true)
																		{
																			switch (num)
																			{
																			case 0:
																				list.Add(dialogueActorGroup2);
																				if (subCutsceneGroups != null)
																				{
																					num = 3;
																					continue;
																				}
																				break;
																			default:
																				dialogueActorGroup2 = enumerator4.Current as DialogueActorGroup;
																				if ((object)dialogueActorGroup2 != null)
																				{
																					num = 0;
																					continue;
																				}
																				break;
																			case 3:
																				((HashSet<DialogueActorGroup>)(subCutsceneGroups)).Add((DialogueActorGroup)(dialogueActorGroup2));
																				break;
																			case 1:
																				if (enumerator4.MoveNext())
																				{
																					num = 2;
																					continue;
																				}
																				goto end_IL_01b7;
																			}
																			goto IL_0203;
																			continue;
																			end_IL_01b7:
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
																		((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
																		break;
																	}
																}
																break;
															}
															IL_0134:
															num = 2;
															continue;
														}
														break;
													}
													continue;
												}
												break;
											}
										}
										finally
										{
											switch (0)
											{
											default:
												((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
										continue;
									}
									}
									break;
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							continue;
						}
						return list;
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
			}
			}
		}

		public bool GetCharacterSlot(DialogueNode self, int SpeakerPosition, out CharacterSlot characterSlot)
		{
			switch (0)
			{
			default:
			{
				List<CharacterSlot>.Enumerator enumerator = self.characterSlots.GetEnumerator();
				try
				{
					CharacterSlot current = default;
					while (true)
					{
						IL_0086:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								characterSlot = current;
								return (byte)(1) != 0;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_002e;
							}
							current = enumerator.Current;
							if (current.SpeakerPosition == (SpeakerPosition)SpeakerPosition)
							{
								num = 0;
								continue;
							}
							goto IL_0086;
							continue;
							end_IL_002e:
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
				switch (0)
				{
				default:
					characterSlot = new CharacterSlot();
					return (byte)(0) != 0;
				}
			}
			}
		}

		public bool SlotInvalid(DialogueNode self, int speakerPosition)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (speakerPosition > 4)
					{
						goto IL_009f;
					}
					num = 2;
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					if (speakerPosition >= (1))
					{
						num = 5;
						break;
					}
					goto IL_009f;
				case 4:
					return ((speakerPosition > 18) ? 1 : 0) == 0;
				case 1:
					num = ((speakerPosition < 13) ? 3 : 4);
					break;
				case 2:
					{
						return (byte)(1) != 0;
					}
					IL_009f:
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<LoadScene>d__21))]
		private static System.Threading.Tasks.Task LoadScene(DialogueNode flowNode, Cutscene cutscene)
		{
			<LoadScene>d__21 stateMachine = default;
			stateMachine.<>t__builder = AsyncTaskMethodBuilder.Create();
			stateMachine.flowNode = flowNode;
			stateMachine.cutscene = cutscene;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public override FlowNode GetSimulatedNextNode(DialogueNode flowNode)
		{
			if (flowNode == null)
			{
				return null;
			}
			int num = 4;
			while (true)
			{
				FlowNode flowNode2;
				switch (num)
				{
				case 2:
					flowNode2 = ((ATriggerNodeHandler)(this)).GetNextNodeByPort((FlowOutput)(((IEnumerable<KeyValuePair<int, FlowOutput>>)(flowNode.outSelectionDict)).First().Value));
					if (flowNode2 != null)
					{
						return flowNode2;
					}
					goto IL_006c;
				case 0:
					if (flowNode.outSelectionDict != null)
					{
						num = 3;
						continue;
					}
					goto IL_006c;
				case 3:
					if (flowNode.outSelectionDict.Count > 0)
					{
						num = 2;
						continue;
					}
					goto IL_006c;
				case 1:
					{
						return ((DialogueNodeHandler)(this)).GetFirstConnectedBranchNextNode((DialogueNode)(flowNode));
					}
					IL_006c:
					num = 1;
					continue;
				}
				flowNode2 = ((ATriggerNodeHandler)(this)).GetNextNodeByPort((FlowOutput)(flowNode.output));
				if (flowNode2 == null)
				{
					num = 0;
					continue;
				}
				return flowNode2;
			}
		}

		private unsafe FlowNode GetFirstConnectedBranchNextNode(DialogueNode flowNode)
		{
			int num = 1;
			List<string> branchIDs = default;
			int num2 = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (DialogueNodeHandler.TryGetBranchPort((DialogueNode)(flowNode), (string)(branchIDs[num2]), out *(FlowOutput*)((UIntPtr)(&flowOutput))))
					{
						num = 2;
						continue;
					}
					goto IL_0028;
				case 5:
					if (num2 < branchIDs.Count)
					{
						num = 0;
						continue;
					}
					return null;
				case 2:
				{
					FlowNode flowNode2 = ((ATriggerNodeHandler)(this)).GetNextNodeByPort((FlowOutput)(flowOutput));
					if (flowNode2 != null)
					{
						return flowNode2;
					}
					goto IL_0028;
				}
				case 3:
					num2 += 1;
					goto IL_0033;
				case 4:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0033;
					}
					IL_0033:
					num = 5;
					continue;
					IL_0028:
					num = 3;
					continue;
				}
				branchIDs = flowNode.branchIDs;
				if (branchIDs != null)
				{
					num = 4;
					continue;
				}
				return null;
			}
		}

		private static bool TryGetBranchPort(DialogueNode flowNode, string branchId, out FlowOutput port)
		{
			int num = 0;
			Port value = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				switch (num)
				{
				default:
					port = null;
					num = (string.IsNullOrEmpty(branchId) ? 6 : 7);
					break;
				case 1:
					if (flowNode.outputPorts != null)
					{
						num = 5;
						break;
					}
					goto IL_00a1;
				case 3:
					if (flowNode.outBranchFlows.TryGetValue(branchId, out port))
					{
						num = 8;
						break;
					}
					goto IL_005a;
				case 8:
					if (port != null)
					{
						num = 2;
						break;
					}
					goto IL_005a;
				case 2:
					return (byte)(1) != 0;
				case 5:
					if (flowNode.outputPorts.TryGetValue(branchId, out value))
					{
						num = 4;
						break;
					}
					goto IL_00a1;
				case 4:
					flowOutput = value as FlowOutput;
					if (flowOutput != null)
					{
						num = 10;
						break;
					}
					goto IL_00a1;
				case 7:
					if (flowNode.outBranchFlows != null)
					{
						num = 3;
						break;
					}
					goto IL_005a;
				case 10:
					port = flowOutput;
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				case 9:
					{
						port = null;
						return (byte)(0) != 0;
					}
					IL_00a1:
					num = 9;
					break;
					IL_005a:
					num = 1;
					break;
				}
			}
		}

		public override void OnGraphStoped(DialogueNode flowNode)
		{
			int num = 13;
			BinderConnection binderConnection2 = default;
			FlowNode flowNode2 = default;
			object obj6 = default;
			int num2 = default;
			BinderConnection binderConnection4 = default;
			Dictionary<int, FlowOutput> dictionary2 = default;
			BinderConnection binderConnection3 = default;
			int num5 = default;
			object obj3 = default;
			Dictionary<int, FlowOutput> dictionary = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				object obj5;
				int num3;
				int num4;
				object obj4;
				switch (num)
				{
				case 20:
					obj = ((Connection)(binderConnection2)).targetNode;
					goto IL_030e;
				case 4:
				{
					int selectIdx = flowNode.selectIdx;
					FlowOutput flowOutput = flowNode.outSelectionDict[selectIdx];
					TraceRt.ViewEnter((ExprUtility.Add((1974103237), (-1772986995))));
					BinderConnection binderConnection = ((Port)(flowOutput)).GetFirstOutputConnection();
					TraceRt.ViewExit();
					if (binderConnection == null)
					{
						binderConnection2 = binderConnection;
						num = 10;
					}
					else
					{
						binderConnection2 = binderConnection;
						num = 20;
					}
					break;
				}
				case 17:
					flowNode2 = (FlowNode)obj6;
					goto IL_01b5;
				case 3:
					obj5 = null;
					goto IL_0383;
				case 9:
					num3 = 0;
					goto IL_035c;
				case 0:
					if (num2 != 0)
					{
						num = 4;
						break;
					}
					goto IL_01b5;
				case 1:
				{
					FlowOutput output = flowNode.output;
					TraceRt.ViewEnter((451154123));
					BinderConnection binderConnection6 = ((Port)(output)).GetFirstOutputConnection();
					TraceRt.ViewExit();
					if (binderConnection6 == null)
					{
						binderConnection4 = binderConnection6;
						num = 19;
					}
					else
					{
						binderConnection4 = binderConnection6;
						num = 14;
					}
					break;
				}
				case 18:
				{
					Dictionary<int, FlowOutput> outSelectionDict2 = flowNode.outSelectionDict;
					if (outSelectionDict2 == null)
					{
						dictionary2 = outSelectionDict2;
						num = 21;
					}
					else
					{
						dictionary2 = outSelectionDict2;
						num = 11;
					}
					break;
				}
				case 12:
				{
					FlowOutput value = ((IEnumerable<KeyValuePair<int, FlowOutput>>)(flowNode.outSelectionDict)).First().Value;
					TraceRt.ViewEnter((312246143));
					BinderConnection binderConnection5 = ((Port)(value)).GetFirstOutputConnection();
					TraceRt.ViewExit();
					if (binderConnection5 == null)
					{
						binderConnection3 = binderConnection5;
						num = 3;
					}
					else
					{
						binderConnection3 = binderConnection5;
						num = 16;
					}
					break;
				}
				case 11:
					num4 = (dictionary2.ContainsKey(flowNode.selectIdx) ? 1 : 0);
					goto IL_02e7;
				case 14:
					obj4 = ((Connection)(binderConnection4)).targetNode;
					goto IL_0335;
				case 10:
					obj = null;
					goto IL_030e;
				case 5:
					if (num5 != 0)
					{
						num = 12;
						break;
					}
					goto IL_01ba;
				case 16:
					obj5 = ((Connection)(binderConnection3)).targetNode;
					goto IL_0383;
				case 15:
					flowNode2 = null;
					if (flowNode.selectIdx >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 18;
						break;
					}
					goto IL_01b5;
				case 19:
					obj4 = null;
					goto IL_0335;
				case 21:
					num4 = 0;
					goto IL_02e7;
				case 22:
					flowNode2 = (FlowNode)obj3;
					goto IL_01ba;
				case 2:
					num3 = ((dictionary.Count > 0) ? 1 : 0);
					goto IL_035c;
				case 6:
					flowNode2 = (FlowNode)obj2;
					if (flowNode2 == null)
					{
						num = 7;
						break;
					}
					goto IL_01ba;
				case 7:
				{
					Dictionary<int, FlowOutput> outSelectionDict = flowNode.outSelectionDict;
					if (outSelectionDict == null)
					{
						dictionary = outSelectionDict;
						num = 9;
					}
					else
					{
						dictionary = outSelectionDict;
						num = 2;
					}
					break;
				}
				default:
					if (((CutsceneNodeBase)(flowNode)).hasEnter)
					{
						num = 15;
						break;
					}
					return;
				case 8:
					{
						((DialogueNodeHandler)(this)).OnNodeFinish((DialogueNode)(flowNode), (((byte)(1))) != 0, (FlowNode)(flowNode2));
						return;
					}
					IL_035c:
					num5 = num3;
					num = 5;
					break;
					IL_0335:
					obj2 = obj4;
					num = 6;
					break;
					IL_02e7:
					num2 = num4;
					num = 0;
					break;
					IL_0383:
					obj3 = obj5;
					num = 22;
					break;
					IL_01b5:
					if (flowNode2 == null)
					{
						num = 1;
						break;
					}
					goto IL_01ba;
					IL_030e:
					obj6 = obj;
					num = 17;
					break;
					IL_01ba:
					num = 8;
					break;
				}
			}
		}

		private void OnNodeFinish(DialogueNode flowNode, bool stopped = false, FlowNode nextNode = null)
		{
			int num = 5;
			object obj4 = default;
			object obj2 = default;
			object obj5 = default;
			object obj6 = default;
			object obj7 = default;
			while (true)
			{
				object obj;
				object obj3;
				string text;
				switch (num)
				{
				default:
				{
					TraceRt.ViewEnter((341927336));
					string text2 = ((Node)(flowNode)).name;
					TraceRt.ViewExit();
					if (nextNode == null)
					{
						obj4 = text2;
						obj2 = "OnNodeFinish flowNode:{0} -> {1} stopped={2}";
						num = 1;
					}
					else
					{
						obj4 = text2;
						obj2 = "OnNodeFinish flowNode:{0} -> {1} stopped={2}";
						num = 3;
					}
					break;
				}
				case 2:
					((Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene)).OnPreDisabled();
					goto IL_008b;
				case 1:
					obj = obj2;
					obj3 = obj4;
					text = "NULL";
					goto IL_014d;
				case 4:
				{
					Log.LogInfo((string)(obj5), (string)(obj6), (string)(obj7), ((stopped ? ((byte)1) : ((byte)0))) != 0);
					DialogueNodeHandler.UnRegisterEvent((DialogueNode)(flowNode));
					int num2 = 0;
					TraceRt.ViewEnter((101723853));
					((FlowNode)(flowNode)).prepared = (((byte)num2)) != 0;
					TraceRt.ViewExit();
					if ((UnityEngine.Object)(((CutsceneNodeBase)(flowNode)).cutscene) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_008b;
				}
				case 3:
					obj = obj2;
					obj3 = obj4;
					TraceRt.ViewEnter((392260193));
					text = ((Node)(nextNode)).name;
					TraceRt.ViewExit();
					goto IL_014d;
				case 0:
					{
						DialogueUtil.SetCutscenePreExecutionCallback((Action<Scene, ICutsceneNode, bool, ICutsceneNode>)(new Action<Scene, ICutsceneNode, bool, ICutsceneNode>(OnCutscenePreExecute)), (Scene)(((Node)(flowNode)).ClientScene()), (ICutsceneNode)(flowNode), (((byte)(1))) != 0);
						return;
					}
					IL_014d:
					obj7 = text;
					obj6 = obj3;
					obj5 = obj;
					num = 4;
					break;
					IL_008b:
					num = 0;
					break;
				}
			}
		}

		private void OnCutscenePreExecute(Scene sceneCache, ICutsceneNode unloadNode, bool bUnloadScene, ICutsceneNode curNode = null)
		{
			int num = 4;
			int num5 = default;
			int num2 = default;
			ILoadSceneNode loadSceneNode = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				default:
					if (!((ICutsceneNode)(unloadNode)).hasEnter)
					{
						return;
					}
					num = (bUnloadScene ? 0 : 3);
					break;
				case 1:
					bUnloadScene = (byte)num5 != 0;
					num2 = -1;
					loadSceneNode = unloadNode as ILoadSceneNode;
					if (loadSceneNode != null)
					{
						num = 2;
						break;
					}
					goto IL_0036;
				case 0:
					num4 = (((DialogueUtil.JudgeNodeSceneReasonIsSame((ICutsceneNode)(curNode), (ICutsceneNode)(unloadNode)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_00b8;
				case 2:
					num2 = ((ILoadSceneNode)(loadSceneNode)).LoadSceneID;
					goto IL_0036;
				case 3:
					num4 = 0;
					goto IL_00b8;
				case 5:
					{
						DialogueUtil.UnloadCutsceneNode((Scene)(sceneCache), (ICutsceneNode)(unloadNode), ((bUnloadScene ? ((byte)1) : ((byte)0))) != 0, (((byte)(1))) != 0, (num2));
						((ICutsceneNode)(unloadNode)).hasEnter = (((byte)(0))) != 0;
						FlowNode flowNode = (FlowNode)unloadNode;
						int num3 = 0;
						TraceRt.ViewEnter((0x3459BAA1 ^ 756991087));
						((FlowNode)(flowNode)).prepared = (((byte)num3)) != 0;
						TraceRt.ViewExit();
						return;
					}
					IL_00b8:
					num5 = num4;
					num = 1;
					break;
					IL_0036:
					num = 5;
					break;
				}
			}
		}

		private void OnCutsceneEnd(DialogueNode flowNode)
		{
						goto __obf_state_177_default;
			__obf_state_177_0:
				if (((DialogueNodeHandler)(this)).IsLastStepActionSkippable((DialogueNode)(flowNode)))
				{
					goto __obf_state_177_2;
				}
				return;
			__obf_state_177_2:
				{
					TraceRt.ViewEnter((0x227DBA16 ^ 579054043));
					string text = ((Node)(flowNode)).name;
					TraceRt.ViewExit();
					Log.LogInfo((string)("{0} cutscene end"), (string)(text));
					((DialogueNodeHandler)(this)).CallOutput((DialogueNode)(flowNode));
					return;
				}
			__obf_state_177_default:
				if (!SingletonMgr.IsQuitting)
				{
					goto __obf_state_177_0;
				}
				return;


		}

		private bool IsLastStepActionSkippable(DialogueNode flowNode)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					List<IDialogueStep> stepActions = flowNode.stepActions;
					num = ((!((IDialogueStep)(stepActions[stepActions.Count - (1)])).Skippable()) ? 2 : 4);
					break;
				}
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					num = ((flowNode.stepActions.Count == 0) ? 3 : 0);
					break;
				case 4:
					return (byte)(1) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		private static void RegisterEvent(DialogueNode flowNode)
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_DialogueSelectComplete>)(new Action<Evt_DialogueSelectComplete>(flowNode.OnDialogueSelectComplete)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_DialogueVideoSelectComplete>)(new Action<Evt_DialogueVideoSelectComplete>(flowNode.OnDialogueVideoSelectComplete)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_DialogueSkip>)(new Action<Evt_DialogueSkip>(flowNode.OnDialogueSkip)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_PlayPhoneActionFinish>)(new Action<Evt_PlayPhoneActionFinish>(flowNode.OnPlayPhoneActionFinish)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_CultivationSettleFinishClick>)(new Action<Evt_CultivationSettleFinishClick>(flowNode.OnCultivateSettleFinishClick)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_DialogueTimeout>)(new Action<Evt_DialogueTimeout>(flowNode.OnDialogueTimeout)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_GuidedInteractionOnTrigger>)(new Action<Evt_GuidedInteractionOnTrigger>(flowNode.OnGuidedInteractionOnTrigger)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_PauseCutscene>)(new Action<Evt_PauseCutscene>(flowNode.OnPauseCutscene)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_ResumeCutscene>)(new Action<Evt_ResumeCutscene>(flowNode.OnResumeCutscene)), (((byte)(0))) != 0);
		}

		private static void UnRegisterEvent(DialogueNode flowNode)
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_DialogueSelectComplete>)(new Action<Evt_DialogueSelectComplete>(flowNode.OnDialogueSelectComplete)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_DialogueVideoSelectComplete>)(new Action<Evt_DialogueVideoSelectComplete>(flowNode.OnDialogueVideoSelectComplete)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_DialogueSkip>)(new Action<Evt_DialogueSkip>(flowNode.OnDialogueSkip)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_PlayPhoneActionFinish>)(new Action<Evt_PlayPhoneActionFinish>(flowNode.OnPlayPhoneActionFinish)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_DialogueTimeout>)(new Action<Evt_DialogueTimeout>(flowNode.OnDialogueTimeout)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_GuidedInteractionOnTrigger>)(new Action<Evt_GuidedInteractionOnTrigger>(flowNode.OnGuidedInteractionOnTrigger)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_PauseCutscene>)(new Action<Evt_PauseCutscene>(flowNode.OnPauseCutscene)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_ResumeCutscene>)(new Action<Evt_ResumeCutscene>(flowNode.OnResumeCutscene)));
		}

		[AsyncStateMachine(typeof(<Prepare>d__32))]
		public unsafe override ETTask<bool> Prepare(Flow flow, DialogueNode node)
		{
			<Prepare>d__32 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(DialogueNodeHandler.<Prepare>d__32*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__33))]
		protected unsafe override ETTask ExecAsync(Flow flow, DialogueNode flowNode)
		{
			<ExecAsync>d__33 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flowNode = flowNode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DialogueNodeHandler.<ExecAsync>d__33*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnTriggerSkip(SkipOperation op, string text)
		{
			if (op != SkipOperation.Skip)
			{
				return;
			}
			int num = 1;
			ET.EventSystem eventSystem4 = default;
			Scene scene4 = default;
			ref Evt_ShowUIPanel<OutBattlePopupData> reference4 = default;
			OutBattlePopupData outBattlePopupData7 = default;
			OutBattlePopupData outBattlePopupData6 = default;
			System.Action onOpenAction = default;
			System.Action onCloseAction = default;
			OutBattlePopupData outBattlePopupData3 = default;
			OutBattlePopupData outBattlePopupData2 = default;
			ref Evt_ShowUIPanel<OutBattlePopupData> reference2 = default;
			Scene scene2 = default;
			ET.EventSystem eventSystem2 = default;
			Evt_ShowUIPanel<OutBattlePopupData> evt_ShowUIPanel2 = default;
			while (true)
			{
				ET.EventSystem eventSystem3;
				Scene scene3;
				ref Evt_ShowUIPanel<OutBattlePopupData> reference3;
				OutBattlePopupData outBattlePopupData4;
				OutBattlePopupData outBattlePopupData5;
				System.Action action;
				ET.EventSystem eventSystem5;
				Scene scene5;
				ref Evt_ShowUIPanel<OutBattlePopupData> reference5;
				OutBattlePopupData outBattlePopupData8;
				OutBattlePopupData outBattlePopupData9;
				System.Action action2;
				switch (num)
				{
				case 0:
					eventSystem3 = eventSystem4;
					scene3 = scene4;
					reference3 = ref reference4;
					outBattlePopupData4 = outBattlePopupData7;
					outBattlePopupData5 = outBattlePopupData6;
					action = (<>c.<>9__34_0 = () =>
					{
						((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).Dispatch((default));
					});
					goto IL_0123;
				case 3:
					eventSystem5 = eventSystem4;
					scene5 = scene4;
					reference5 = ref reference4;
					outBattlePopupData8 = outBattlePopupData7;
					outBattlePopupData6.OnOpenAction = onOpenAction;
					outBattlePopupData9 = outBattlePopupData8;
					action2 = <>c.<>9__34_1;
					if (action2 == null)
					{
						onCloseAction = action2;
						outBattlePopupData3 = outBattlePopupData9;
						outBattlePopupData2 = outBattlePopupData8;
						reference2 = ref reference5;
						scene2 = scene5;
						eventSystem2 = eventSystem5;
						num = 2;
						break;
					}
					goto IL_0150;
				case 2:
					eventSystem5 = eventSystem2;
					scene5 = scene2;
					reference5 = ref reference2;
					outBattlePopupData8 = outBattlePopupData2;
					outBattlePopupData9 = outBattlePopupData3;
					action2 = (<>c.<>9__34_1 = () =>
					{
						((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).Dispatch((default));
					});
					goto IL_0150;
				default:
				{
					MessageBoxStyle style = (MessageBoxStyle)3;
					eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
					scene3 = YIUIComponent.ClientScene;
					evt_ShowUIPanel2 = new Evt_ShowUIPanel<OutBattlePopupData>
					{
						PanelName = "OutBattlePopupPanel"
					};
					reference3 = ref evt_ShowUIPanel2;
					outBattlePopupData4 = new OutBattlePopupData
					{
						PopupState = (CommonPopupState)(1),
						Title = "剧情概要",
						Style = style,
						ContentText = text
					};
					outBattlePopupData5 = outBattlePopupData4;
					action = <>c.<>9__34_0;
					if (action == null)
					{
						onOpenAction = action;
						outBattlePopupData6 = outBattlePopupData5;
						outBattlePopupData7 = outBattlePopupData4;
						reference4 = ref reference3;
						scene4 = scene3;
						eventSystem4 = eventSystem3;
						num = 0;
						break;
					}
					goto IL_0123;
				}
				case 4:
					{
						ET.EventSystem eventSystem = eventSystem2;
						Scene scene = scene2;
						ref Evt_ShowUIPanel<OutBattlePopupData> reference = ref reference2;
						OutBattlePopupData outBattlePopupData = outBattlePopupData2;
						outBattlePopupData3.OnCloseAction = onCloseAction;
						outBattlePopupData.Callback = OnSkipBubbleClick;
						reference.p1 = outBattlePopupData;
						Evt_ShowUIPanel<OutBattlePopupData> evt_ShowUIPanel = evt_ShowUIPanel2;
						TraceRt.ViewEnter((362980203));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowUIPanel));
						TraceRt.ViewExit();
						return;
					}
					IL_0123:
					onOpenAction = action;
					outBattlePopupData6 = outBattlePopupData5;
					outBattlePopupData7 = outBattlePopupData4;
					reference4 = ref reference3;
					scene4 = scene3;
					eventSystem4 = eventSystem3;
					num = 3;
					break;
					IL_0150:
					onCloseAction = action2;
					outBattlePopupData3 = outBattlePopupData9;
					outBattlePopupData2 = outBattlePopupData8;
					reference2 = ref reference5;
					scene2 = scene5;
					eventSystem2 = eventSystem5;
					num = 4;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnSkipBubbleClick>d__35))]
		private unsafe ETTask OnSkipBubbleClick(MessageBoxStyle style, Func<ETTask> closeAction)
		{
			<OnSkipBubbleClick>d__35 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.style = style;
			obj.closeAction = closeAction;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DialogueNodeHandler.<OnSkipBubbleClick>d__35*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadCutscene>d__36))]
		private unsafe ETTask<Cutscene> LoadCutscene(DialogueNode flowNode, string name)
		{
			<LoadCutscene>d__36 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<Cutscene>.Create();
			obj.<>4__this = this;
			obj.flowNode = flowNode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<Cutscene>*)((nint)(&obj.<>t__builder)))->Start(ref *(DialogueNodeHandler.<LoadCutscene>d__36*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<Cutscene>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void BindStoryMusicClip(DialogueNode flowNode)
		{
			CStoryMusicClip cStoryMusicClip = default;
			int num2 = default;
						goto __obf_state_178_default;
			__obf_state_178_1:
				if (((CStoryMusicClip)(cStoryMusicClip)).WwiseClipInfoList.Count == 0)
				{
					return;
				}
				goto __obf_state_178_4;
			__obf_state_178_3:
				if (((CStoryMusicClip)(cStoryMusicClip)).WwiseClipInfoList == null)
				{
					return;
				}
				goto __obf_state_178_1;
			__obf_state_178_default:
				if ((UnityEngine.Object)(((CutsceneNodeBase)(flowNode)).cutscene) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_178_2;
			__obf_state_178_2:
				num2 = ((Story)(((Node)(flowNode)).GraphAgent<Story>())).StoryId;
				cStoryMusicClip = ((TbStoryMusicClip)(((Tables)(CfgManager.tables)).TbStoryMusicClip)).Get((num2), (string)(System.IO.Path.GetFileNameWithoutExtension(flowNode.res)));
				if (cStoryMusicClip != null)
				{
					goto __obf_state_178_3;
				}
				return;
			__obf_state_178_4:
				((Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene)).SetStoryMusicClips((List<WwiseClipInfo>)(((CStoryMusicClip)(cStoryMusicClip)).WwiseClipInfoList));
				Log.LogInfo((string)("BindStoryMusicClip storyID={0} graphIndex={1} clipCount={2}"), (num2), (flowNode.GraphIndex), (((CStoryMusicClip)(cStoryMusicClip)).WwiseClipInfoList.Count));
				return;


		}

		private void BindStorySignalClip(DialogueNode flowNode)
		{
			CStorySignalClip cStorySignalClip = default;
			int num2 = default;
						goto __obf_state_179_default;
			__obf_state_179_3:
				if (((CStorySignalClip)(cStorySignalClip)).SignalClipInfoList.Count != 0)
				{
					goto __obf_state_179_2;
				}
				return;
			__obf_state_179_0:
				if (((CStorySignalClip)(cStorySignalClip)).SignalClipInfoList != null)
				{
					goto __obf_state_179_3;
				}
				return;
			__obf_state_179_4:
				num2 = ((Story)(((Node)(flowNode)).GraphAgent<Story>())).StoryId;
				cStorySignalClip = ((TbStorySignalClip)(((Tables)(CfgManager.tables)).TbStorySignalClip)).Get((num2), (string)(System.IO.Path.GetFileNameWithoutExtension(flowNode.res)));
				if (cStorySignalClip != null)
				{
					goto __obf_state_179_0;
				}
				return;
			__obf_state_179_default:
				if ((UnityEngine.Object)(((CutsceneNodeBase)(flowNode)).cutscene) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_179_4;
			__obf_state_179_2:
				((Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene)).SetStorySignalClips((List<SignalClip>)(((CStorySignalClip)(cStorySignalClip)).SignalClipInfoList));
				Log.LogInfo((string)("BindStorySignalClip storyID={0} graphIndex={1} clipCount={2}"), (num2), (flowNode.GraphIndex), (((CStorySignalClip)(cStorySignalClip)).SignalClipInfoList.Count));
				return;


		}

		[AsyncStateMachine(typeof(<LoadSceneAndComplete>d__39))]
		private unsafe ETTask LoadSceneAndComplete(DialogueNode flowNode, ETTask tcs)
		{
			<LoadSceneAndComplete>d__39 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.flowNode = flowNode;
			obj.tcs = tcs;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DialogueNodeHandler.<LoadSceneAndComplete>d__39*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void CallOutput(DialogueNode flowNode)
		{
			int num = 0;
			BinderConnection binderConnection2 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
				{
					FlowOutput output2 = flowNode.output;
					TraceRt.ViewEnter((349228186));
					BinderConnection binderConnection = ((Port)(output2)).GetFirstOutputConnection();
					TraceRt.ViewExit();
					if (binderConnection == null)
					{
						binderConnection2 = binderConnection;
						num = 5;
					}
					else
					{
						binderConnection2 = binderConnection;
						num = 1;
					}
					break;
				}
				case 2:
					if (((FlowNode)(flowNode)).isPreparing)
					{
						return;
					}
					num = 3;
					break;
				case 5:
					obj2 = null;
					goto IL_00bc;
				case 1:
					obj2 = ((Connection)(binderConnection2)).targetNode;
					goto IL_00bc;
				default:
					if (((CutsceneNodeBase)(flowNode)).callOutput)
					{
						return;
					}
					num = 2;
					break;
				case 4:
					{
						FlowNode flowNode2 = (FlowNode)obj;
						((DialogueNodeHandler)(this)).OnNodeFinish((DialogueNode)(flowNode), (((byte)(0))) != 0, (FlowNode)(flowNode2));
						((CutsceneNodeBase)(flowNode)).callOutput = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
						((DialogueNodeHandler)(this)).CallBranchOutput((DialogueNode)(flowNode));
						FlowOutput output = flowNode.output;
						Flow cachedFlow = flowNode.cachedFlow;
						TraceRt.ViewEnter((380876502));
						((FlowOutput)(output)).Call((cachedFlow));
						TraceRt.ViewExit();
						return;
					}
					IL_00bc:
					obj = obj2;
					num = 4;
					break;
				}
			}
		}

		private void CallBranchOutput(DialogueNode flowNode)
		{
			Port value = default;
						goto __obf_state_180_default;
			__obf_state_180_3:
				if (string.IsNullOrEmpty(((CutsceneNodeBase)(flowNode)).cutscene.BranchId))
				{
					return;
				}
				goto __obf_state_180_1;
			__obf_state_180_1:
				if (flowNode.outputPorts.TryGetValue(((CutsceneNodeBase)(flowNode)).cutscene.BranchId, out value))
				{
					goto __obf_state_180_0;
				}
				return;
			__obf_state_180_default:
				if ((UnityEngine.Object)(((CutsceneNodeBase)(flowNode)).cutscene) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_180_3;
			__obf_state_180_0:
				{
					FlowOutput flowOutput = (FlowOutput)value;
					Flow cachedFlow = flowNode.cachedFlow;
					TraceRt.ViewEnter((109298884));
					((FlowOutput)(flowOutput)).Call((cachedFlow));
					TraceRt.ViewExit();
					return;
				}


		}

		public void NextAction(DialogueNode flowNode, System.Type stepType, int stepConfigID, int selectIdx)
		{
			int num = 5;
			Story story = default;
			IDialogueChoiceStep dialogueChoiceStep = default;
			int num2 = default;
			Story story2 = default;
			FlowOutput value = default;
			DialogueText dialogueText = default;
			object obj = default;
			BinderConnection binderConnection = default;
			object obj3 = default;
			int num3 = default;
			while (true)
			{
				object obj2;
				object obj4;
				int num4;
				bool flag;
				switch (num)
				{
				case 17:
				{
					((Story)(story)).StoryFinishInfo.SelectedDynamicChoiceChoice.Add(selectIdx);
					TraceRt.ViewEnter((13300885));
					string text = ((Node)(flowNode)).name;
					TraceRt.ViewExit();
					Log.Info((string)(ZString.Format((string)("[Story][DynamicChoice]记录动态选项 optionID:{0} node:{1}"), (selectIdx), (string)(text))));
					goto IL_02b7;
				}
				case 2:
				{
					Log.LogInfo((string)("exec flowNode.outSelectionDict[{0}]"), (selectIdx));
					IDialogueChoiceStep dialogueChoiceStep2 = ((DialogueNodeHandler)(this)).FindLastChoiceAction((DialogueNode)(flowNode));
					if (dialogueChoiceStep2 == null)
					{
						dialogueChoiceStep = dialogueChoiceStep2;
						num = 4;
					}
					else
					{
						dialogueChoiceStep = dialogueChoiceStep2;
						num = 10;
					}
					continue;
				}
				case 29:
					obj2 = null;
					break;
				case 27:
					if (flowNode.repeatChoice)
					{
						num = 18;
						continue;
					}
					goto IL_03e2;
				case 25:
					if (stepConfigID == ((IDialogueStep)(flowNode.stepActions[num2])).GetStepCfgID())
					{
						num = 12;
						continue;
					}
					goto IL_00a3;
				case 21:
					if (!((Story)(story)).IsReviewing)
					{
						num = 22;
						continue;
					}
					goto IL_02b7;
				case 4:
					obj4 = null;
					goto IL_0727;
				case 35:
					Log.LogInfo((string)("next action stepActions={0} stepType={1} stepConfigID={2} selectIdx={3} "), (flowNode.stepActions.Count), (System.Type)(stepType), (stepConfigID), (selectIdx));
					flowNode.selectIdx = selectIdx;
					num2 = 0;
					goto IL_0401;
				case 3:
					if (num2 >= flowNode.stepActions.Count)
					{
						return;
					}
					num = 24;
					continue;
				case 8:
					((Story)(story2)).OssReportData.SelectOption.Add(selectIdx);
					Log.Info((string)(ZString.Format((string)("[Story][OssReport]埋点数据记录 剧情选项. 选项Index:{0}"), (selectIdx))));
					goto IL_00a3;
				case 7:
					if (flowNode.outSelectionDict.TryGetValue(selectIdx, out value))
					{
						num = 19;
						continue;
					}
					goto IL_049e;
				case 9:
					dialogueText = (DialogueText)obj;
					story = ((Node)(flowNode)).GraphAgent<Story>();
					if (story != null)
					{
						num = 31;
						continue;
					}
					goto IL_049e;
				case 32:
				{
					FlowOutput flowOutput2 = flowNode.outSelectionDict[selectIdx];
					TraceRt.ViewEnter((ExprUtility.Add((-1403019922), (1737209623))));
					BinderConnection binderConnection2 = ((Port)(flowOutput2)).GetFirstOutputConnection();
					TraceRt.ViewExit();
					if (binderConnection2 == null)
					{
						binderConnection = binderConnection2;
						num = 29;
					}
					else
					{
						binderConnection = binderConnection2;
						num = 28;
					}
					continue;
				}
				case 13:
					if (!((Story)(story2)).IsReviewing)
					{
						num = 8;
						continue;
					}
					goto IL_00a3;
				case 23:
					((DialogueNodeHandler)(this)).CallOutput((DialogueNode)(flowNode));
					goto IL_00a3;
				case 16:
					flowNode.hasChoiceIds.Add(selectIdx);
					goto IL_03e2;
				case 15:
					num2 += 1;
					goto IL_0401;
				case 14:
					num4 = ((flowNode.stepActions[num2].GetType() == typeof(PlayCallPhoneAction)) ? 1 : 0);
					goto IL_06fd;
				case 11:
					flag = stepType == flowNode.stepActions[num2].GetType();
					goto IL_06c8;
				case 31:
					if (((Story)(story)).IsReviewing)
					{
						num = 6;
						continue;
					}
					goto IL_049e;
				case 0:
				{
					((Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene)).ClearPausePoints();
					IDialogueStep dialogueStep = flowNode.stepActions[ExprUtility.Add((num2), (1))];
					((ETTask)(((Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene)).ResumeAndSeekAsync((((IDialogueStep)(dialogueStep)).GetStepStartTime())))).Coroutine();
					goto IL_00a3;
				}
				case 10:
					obj4 = ((IDialogueChoiceStep)(dialogueChoiceStep)).GetChoiceDialogueCfg();
					goto IL_0727;
				default:
					if (flowNode.stepActions == null)
					{
						return;
					}
					num = 35;
					continue;
				case 24:
					flag = (byte)(0) != 0;
					num = ((!(stepType == typeof(PlayPhoneAction))) ? 11 : 20);
					continue;
				case 12:
					num = ((num2 != flowNode.stepActions.Count - (1)) ? 0 : 33);
					continue;
				case 19:
					if (!((StoryReviewSession)(((Story)(story)).ReviewSession)).IsPinReachable((FlowOutput)(value)))
					{
						num = 34;
						continue;
					}
					goto IL_049e;
				case 30:
				{
					FlowNode flowNode2 = (FlowNode)obj3;
					((DialogueNodeHandler)(this)).OnNodeFinish((DialogueNode)(flowNode), (((byte)(0))) != 0, (FlowNode)(flowNode2));
					((DialogueNodeHandler)(this)).CallBranchOutput((DialogueNode)(flowNode));
					FlowOutput flowOutput = flowNode.outSelectionDict[selectIdx];
					Flow cachedFlow = flowNode.cachedFlow;
					TraceRt.ViewEnter((271691085));
					((FlowOutput)(flowOutput)).Call((cachedFlow));
					TraceRt.ViewExit();
					story2 = ((Node)(flowNode)).GraphAgent<Story>();
					if (story2 != null)
					{
						num = 13;
						continue;
					}
					goto IL_00a3;
				}
				case 1:
					num4 = 1;
					goto IL_06fd;
				case 33:
				{
					FlowNode flowNode2 = null;
					num = ((selectIdx < ExprUtility.Multiply((-1691519837), (0))) ? 23 : 2);
					continue;
				}
				case 22:
					if (((DialogueNodeHandler)(this)).IsDynamicChoiceSelect((DialogueNode)(flowNode), (DialogueText)(dialogueText), (selectIdx)))
					{
						num = 17;
						continue;
					}
					goto IL_02b7;
				case 34:
				{
					TraceRt.ViewEnter((467158845));
					string text2 = ((Node)(flowNode)).name;
					TraceRt.ViewExit();
					Log.LogInfo((string)(ZString.Format((string)("[StoryReview]玩家选择了不可达选项，已拦截。node:{0} selectIdx:{1}"), (string)(text2), (selectIdx))));
					return;
				}
				case 6:
					if (!((StoryReviewSession)(((Story)(story)).ReviewSession)).IsAdditionStory)
					{
						num = 7;
						continue;
					}
					goto IL_049e;
				case 18:
					if (!flowNode.hasChoiceIds.Contains(selectIdx))
					{
						num = 16;
						continue;
					}
					goto IL_03e2;
				case 26:
					flag = (byte)num3 != 0;
					goto IL_06c8;
				case 28:
					obj2 = ((Connection)(binderConnection)).targetNode;
					break;
				case 20:
					{
						num = ((!(flowNode.stepActions[num2].GetType() == typeof(PlayPhoneAction))) ? 14 : 1);
						continue;
					}
					IL_03e2:
					if (story != null)
					{
						num = 21;
						continue;
					}
					goto IL_02b7;
					IL_049e:
					num = 27;
					continue;
					IL_02b7:
					num = 32;
					continue;
					IL_0401:
					num = 3;
					continue;
					IL_0727:
					obj = obj4;
					num = 9;
					continue;
					IL_06c8:
					if (flag)
					{
						num = 25;
						continue;
					}
					goto IL_00a3;
					IL_06fd:
					num3 = num4;
					num = 26;
					continue;
					IL_00a3:
					num = 15;
					continue;
				}
				obj3 = obj2;
				num = 30;
			}
		}

		public override void OnNodeSkiped(DialogueNode flowNode, TriggerNode nextNode = null)
		{
			if (flowNode == null)
			{
				return;
			}
						goto __obf_state_181_default;
			__obf_state_181_default:
				if ((UnityEngine.Object)(((CutsceneNodeBase)(flowNode)).cutscene) != (UnityEngine.Object)(null))
				{
					goto __obf_state_181_2;
				}
				goto IL_001c;
			__obf_state_181_2:
				((Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene)).Pause();
				goto IL_001c;
			__obf_state_181_0:
				{
					flowNode.IsSkipped = (byte)(1) != 0;
					((DialogueNodeHandler)(this)).OnNodeFinish((DialogueNode)(flowNode), (((byte)(0))) != 0, (FlowNode)(nextNode));
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
					((StoryFlowAnimCore)(StoryFlowSys.MonoSingleton<StoryFlowAnimCore>.instance)).Speed = (1908845755);
					((DialogueNodeHandler)(this)).CallBranchOutput((DialogueNode)(flowNode));
					((CutsceneNodeBase)(flowNode)).callOutput = (((byte)(1))) != 0;
					return;
				}
			IL_001c:
				goto __obf_state_181_0;


		}

		public void Timeout(DialogueNode flowNode, Evt_DialogueTimeout evtDialogueTimeout)
		{
			int num = 6;
			BinderConnection binderConnection = default;
			Story story = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 7:
				{
					FlowOutput timeout2 = flowNode.timeout;
					TraceRt.ViewEnter((221205324));
					BinderConnection binderConnection2 = ((Port)(timeout2)).GetFirstOutputConnection();
					TraceRt.ViewExit();
					binderConnection = binderConnection2;
					if (binderConnection == null)
					{
						num = 4;
						break;
					}
					if (binderConnection != null)
					{
						num = 1;
						break;
					}
					obj2 = null;
					goto IL_01e0;
				}
				case 8:
					if (((Story)(story)).IsReviewing)
					{
						num = 0;
						break;
					}
					goto IL_0071;
				case 0:
					if (!((StoryReviewSession)(((Story)(story)).ReviewSession)).IsAdditionStory)
					{
						num = 5;
						break;
					}
					goto IL_0071;
				case 1:
					obj2 = ((Connection)(binderConnection)).targetNode;
					goto IL_01e0;
				case 9:
					story = ((Node)(flowNode)).GraphAgent<Story>();
					if (story != null)
					{
						num = 8;
						break;
					}
					goto IL_0071;
				case 3:
				{
					TraceRt.ViewEnter((241073053));
					string text2 = ((Node)(flowNode)).name;
					TraceRt.ViewExit();
					Log.LogInfo((string)(ZString.Format((string)("[StoryReview]超时引脚不可达，已拦截按超时推进。node:{0}"), (string)(text2))));
					return;
				}
				default:
					if (flowNode.timeout != null)
					{
						num = 9;
						break;
					}
					return;
				case 4:
				{
					TraceRt.ViewEnter((423948640));
					string text = ((Node)(flowNode)).name;
					TraceRt.ViewExit();
					Log.Error((string)(ZString.Format((string)("Timeout connection is null, please check. Cur node:{0}"), (string)(text))));
					return;
				}
				case 5:
					if (!((StoryReviewSession)(((Story)(story)).ReviewSession)).IsPinReachable((FlowOutput)(flowNode.timeout)))
					{
						num = 3;
						break;
					}
					goto IL_0071;
				case 2:
					{
						FlowNode flowNode2 = (FlowNode)obj;
						((DialogueNodeHandler)(this)).OnNodeFinish((DialogueNode)(flowNode), (((byte)(0))) != 0, (FlowNode)(flowNode2));
						((DialogueNodeHandler)(this)).CallBranchOutput((DialogueNode)(flowNode));
						FlowOutput timeout = flowNode.timeout;
						Flow cachedFlow = flowNode.cachedFlow;
						TraceRt.ViewEnter((46207848));
						((FlowOutput)(timeout)).Call((cachedFlow));
						TraceRt.ViewExit();
						return;
					}
					IL_01e0:
					obj = obj2;
					num = 2;
					break;
					IL_0071:
					num = 7;
					break;
				}
			}
		}

		public void OnGuidedInteractionOnTrigger(DialogueNode self, int pTriggerId)
		{
			int num = 9;
			BinderConnection binderConnection = default;
			Story story = default;
			object obj = default;
			FlowOutput value = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 11:
					self.hasChoiceIds.Add(pTriggerId);
					goto IL_011d;
				case 7:
					obj2 = null;
					goto IL_02ae;
				default:
					if (self.stopType != (EDialogueStopType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						return;
					}
					num = 0;
					break;
				case 10:
					if (!self.hasChoiceIds.Contains(pTriggerId))
					{
						num = 11;
						break;
					}
					goto IL_011d;
				case 14:
					obj2 = ((Connection)(binderConnection)).targetNode;
					goto IL_02ae;
				case 1:
					if (((Story)(story)).IsReviewing)
					{
						num = 13;
						break;
					}
					goto IL_0227;
				case 0:
					if (self.outSelectionDict != null)
					{
						num = 3;
						break;
					}
					return;
				case 2:
					story = ((Node)(self)).GraphAgent<Story>();
					if (story != null)
					{
						num = 1;
						break;
					}
					goto IL_0227;
				case 12:
				{
					FlowNode flowNode = (FlowNode)obj;
					((DialogueNodeHandler)(this)).OnNodeFinish((DialogueNode)(self), (((byte)(0))) != 0, (FlowNode)(flowNode));
					((DialogueNodeHandler)(this)).CallBranchOutput((DialogueNode)(self));
					FlowOutput flowOutput2 = value;
					Flow cachedFlow = self.cachedFlow;
					TraceRt.ViewEnter((281465210));
					((FlowOutput)(flowOutput2)).Call((cachedFlow));
					TraceRt.ViewExit();
					return;
				}
				case 4:
				{
					FlowOutput flowOutput = value;
					TraceRt.ViewEnter((37546511));
					BinderConnection binderConnection2 = ((Port)(flowOutput)).GetFirstOutputConnection();
					TraceRt.ViewExit();
					if (binderConnection2 == null)
					{
						binderConnection = binderConnection2;
						num = 7;
					}
					else
					{
						binderConnection = binderConnection2;
						num = 14;
					}
					break;
				}
				case 8:
					if (self.canRepeat)
					{
						num = 10;
						break;
					}
					goto IL_011d;
				case 13:
					if (!((StoryReviewSession)(((Story)(story)).ReviewSession)).IsAdditionStory)
					{
						num = 15;
						break;
					}
					goto IL_0227;
				case 15:
					if (!((StoryReviewSession)(((Story)(story)).ReviewSession)).IsPinReachable((FlowOutput)(value)))
					{
						num = 6;
						break;
					}
					goto IL_0227;
				case 6:
				{
					TraceRt.ViewEnter((442024376));
					string text = ((Node)(self)).name;
					TraceRt.ViewExit();
					Log.LogInfo((string)(ZString.Format((string)("[StoryReview]玩家触发了不可达引导交互选项，已拦截。node:{0} triggerId:{1}"), (string)(text), (pTriggerId))));
					return;
				}
				case 3:
					num = ((!self.outSelectionDict.TryGetValue(pTriggerId, out value)) ? 5 : 2);
					break;
				case 5:
					{
						object[] array = new object[ExprUtility.Xor((-2097817526), (-2097817525))];
						array[ExprUtility.Multiply((-1691519837), (0))] = pTriggerId;
						UnityEngine.Debug.LogErrorFormat((string)("OnGuidedInteractionOnTrigger: TriggerId not found, Id:{0}"), (array));
						return;
					}
					IL_02ae:
					obj = obj2;
					num = 12;
					break;
					IL_0227:
					num = 8;
					break;
					IL_011d:
					num = 4;
					break;
				}
			}
		}
	}
}
