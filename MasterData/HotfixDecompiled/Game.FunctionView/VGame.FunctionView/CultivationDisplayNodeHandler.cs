namespace VGame.FunctionView
{
	public class CultivationDisplayNodeHandler : CutsceneNodeBaseHandler<CultivationDisplayNode>
	{
		private sealed class EnterBlendHandoff : IDisposable
		{
			public readonly CultivationDisplayNode Node;

			public readonly ETCancellationToken PlaybackFinished = new ETCancellationToken();

			private readonly Cutscene blend;

			private int targetStoryID;

			private int targetInstanceID;

			public EnterBlendHandoff(CultivationDisplayNode node, Cutscene blend)
			{
				Node = node;
				this.blend = blend;
			}

			public bool TryBind(int storyID, int instanceID)
			{
								goto __obf_state_157_default;
				__obf_state_157_default:
					if (targetStoryID == 0)
					{
						goto __obf_state_157_2;
					}
					goto IL_005c;
				__obf_state_157_1:
					return (byte)(0) != 0;
				__obf_state_157_2:
					if (storyID > 0)
					{
						goto __obf_state_157_0;
					}
					goto IL_005c;
				__obf_state_157_0:
					{
						targetStoryID = storyID;
						targetInstanceID = instanceID;
						Cutscene.OnCutsceneStarted += (Action<Cutscene>)(new Action<Cutscene>(OnCutsceneStarted));
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
				IL_005c:
					goto __obf_state_157_1;


			}

			private void OnCutsceneStarted(Cutscene cutscene)
			{
				int num = 0;
				DialogueNode dialogueNode = default;
				int? num3 = default;
				Story story2 = default;
				while (true)
				{
					int? num5;
					switch (num)
					{
					case 1:
						dialogueNode = cutscene.fromNode as DialogueNode;
						if (dialogueNode != null)
						{
							num = 5;
							continue;
						}
						return;
					case 2:
					{
						int? num2 = num3;
						int num4 = targetInstanceID;
						if (ExprUtility.And(((num2.GetValueOrDefault() == num4) ? 1 : 0), (num2.HasValue ? 1 : 0)) != 0)
						{
							num = 3;
							continue;
						}
						return;
					}
					default:
						if (cutscene.OwnerStoryId == targetStoryID)
						{
							num = 1;
							continue;
						}
						return;
					case 3:
						((CultivationDisplayNodeHandler.EnterBlendHandoff)(this)).Dispose();
						return;
					case 6:
						num5 = ((Story)(story2)).InstanceID;
						break;
					case 4:
						num5 = null;
						break;
					case 5:
					{
						Story story = ((Node)(dialogueNode)).GraphAgent<Story>();
						if (story == null)
						{
							story2 = story;
							num = 4;
						}
						else
						{
							story2 = story;
							num = 6;
						}
						continue;
					}
					}
					num3 = num5;
					num = 2;
				}
			}

			public void Dispose()
			{
								goto __obf_state_158_default;
				__obf_state_158_3:
					if (Node.isPlayingBlendCutscene)
					{
						goto __obf_state_158_1;
					}
					goto IL_0120;
				__obf_state_158_1:
					((Cutscene)(blend)).ClearOnStopEvent();
					Node.isPlayingBlendCutscene = (byte)(0) != 0;
					CultivationDisplayNodeHandler.OnCutscenePreExecute((Scene)(((Node)(Node)).ClientScene()), (ICutsceneNode)(Node), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ICutsceneNode)(null));
					goto IL_0120;
				__obf_state_158_4:
					pendingEnterBlend = null;
					Cutscene.OnCutsceneStarted -= (Action<Cutscene>)(new Action<Cutscene>(OnCutsceneStarted));
					if ((UnityEngine.Object)(blend) != (UnityEngine.Object)(null))
					{
						goto __obf_state_158_5;
					}
					goto IL_0120;
				__obf_state_158_5:
					if ((UnityEngine.Object)(((CutsceneNodeBase)(Node)).cutscene) == (UnityEngine.Object)(blend))
					{
						goto __obf_state_158_3;
					}
					goto IL_0120;
				__obf_state_158_default:
					if (pendingEnterBlend == this)
					{
						goto __obf_state_158_4;
					}
					return;
				__obf_state_158_2:
					{
						((ETCancellationToken)(PlaybackFinished)).Cancel();
						return;
					}
				IL_0120:
					goto __obf_state_158_2;


			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass15_0
		{
			public CultivationDisplayNodeHandler <>4__this;

			public CultivationDisplayNode node;

			internal void <Exec>b__0(Cutscene.StopMode stopMode)
			{
				((CultivationDisplayNodeHandler)(<>4__this)).OnCutsceneEnd((CultivationDisplayNode)(node));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass28_0
		{
			public CultivationDisplayNodeHandler <>4__this;

			public CultivationDisplayNode node;

			internal void <PlayMainCutsceneAfterBlend>b__0(Cutscene.StopMode stopMode)
			{
				((CultivationDisplayNodeHandler)(<>4__this)).OnCutsceneEnd((CultivationDisplayNode)(node));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass29_0
		{
			public EnterBlendHandoff handoff;

			internal void <PlayEnterBlendCutscene>b__0(Cutscene.StopMode _)
			{
				((ETCancellationToken)(handoff.PlaybackFinished)).Cancel();
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass8_0
		{
			public CultivationDisplayNode node;

			internal bool <GetCutsceneDependencies>b__0(CharacterTeamSlot slot)
			{
				return ((slot == null) ? 0 : 1) switch
				{
					0 => (byte)(0) != 0, 
					_ => ((CharacterTeamSlot)(slot)).GetPosition() == node.characterPosition, 
				};
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayEnterBlendCutscene>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationDisplayNode node;

			public CultivationDisplayNodeHandler <>4__this;

			public string blendPath;

			private <>c__DisplayClass29_0 <>8__1;

			private Cutscene <blend>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationDisplayNodeHandler cultivationDisplayNodeHandler = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_01a0;
					}
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						default:
							<>8__1 = new <>c__DisplayClass29_0();
							((Cutscene)(((CutsceneNodeBase)(node)).cutscene)).ClearOnStopEvent();
							CultivationDisplayNodeHandler.OnCutscenePreExecute((Scene)(((Node)(node)).ClientScene()), (ICutsceneNode)(node), (((byte)(0))) != 0, (ICutsceneNode)(null));
							node.isPlayingBlendCutscene = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							((CultivationDisplayNodeHandler)(cultivationDisplayNodeHandler)).LoadAndInitCutscene((CultivationDisplayNode)(node), (string)(blendPath), (((byte)(1))) != 0);
							<blend>5__2 = ((CutsceneNodeBase)(node)).cutscene;
							num2 = ((!(UnityEngine.Object)(<blend>5__2) == (UnityEngine.Object)(null)) ? 2 : 1);
							continue;
						case 2:
							((CutsceneNodeBase)(node)).hasEnter = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
							<>8__1.handoff = new EnterBlendHandoff(node, <blend>5__2);
							pendingEnterBlend = <>8__1.handoff;
							break;
						case 1:
							node.isPlayingBlendCutscene = (byte)(0) != 0;
							goto end_IL_0037;
						}
						goto IL_01a0;
						continue;
						end_IL_0037:
						break;
					}
					goto end_IL_002b;
					IL_01a0:
					try
					{
						num2 = ((num != 0) ? 0 : 1);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 5:
								((ETTask)(eTTask)).GetResult();
								goto IL_026a;
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_025e;
							case 6:
								if (!((ETCancellationToken)(<>8__1.handoff.PlaybackFinished)).IsCancel())
								{
									num2 = 4;
									continue;
								}
								break;
							default:
								((CultivationDisplayNodeHandler)(cultivationDisplayNodeHandler)).InitGenernalCutsceneInfo((CultivationDisplayNode)(node));
								<blend>5__2.KeepLastFrame = (byte)(1) != 0;
								((Cutscene)(<blend>5__2)).Play((-406687305), (Action<Cutscene.StopMode>)((Action<Cutscene.StopMode>)((Cutscene.StopMode _) =>
								{
									((ETCancellationToken)(<>8__1.handoff.PlaybackFinished)).Cancel();
								})));
								if (!((ETCancellationToken)(<>8__1.handoff.PlaybackFinished)).IsCancel())
								{
									num2 = 2;
									continue;
								}
								goto IL_026a;
							case 2:
								eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((15000), (ETCancellationToken)(<>8__1.handoff.PlaybackFinished), (((byte)(0))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_025e;
							case 4:
								{
									Log.Info((string)(ZString.Format((string)("[CultivationDisplayNodeHandler] 站位 {0} 的进入过渡超时: {1}"), (node.characterPosition), (string)(blendPath))));
									break;
								}
								IL_026a:
								num2 = 6;
								continue;
								IL_025e:
								num2 = 5;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 3;
						while (true)
						{
							switch (num2)
							{
							case 0:
								if (((Cutscene)(<blend>5__2)).isActive)
								{
									num2 = 6;
									continue;
								}
								goto IL_044c;
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 1;
									continue;
								}
								break;
							case 2:
								if ((UnityEngine.Object)(<blend>5__2))
								{
									num2 = 0;
									continue;
								}
								goto IL_044c;
							case 4:
								if (((ETCancellationToken)(<>8__1.handoff.PlaybackFinished)).IsCancel())
								{
									num2 = 2;
									continue;
								}
								goto IL_044c;
							case 1:
								if (pendingEnterBlend == <>8__1.handoff)
								{
									num2 = 4;
									continue;
								}
								break;
							case 6:
								if (!((Cutscene)(<blend>5__2)).isPaused)
								{
									goto IL_044c;
								}
								break;
							case 5:
								{
									((CultivationDisplayNodeHandler.EnterBlendHandoff)(<>8__1.handoff)).Dispose();
									break;
								}
								IL_044c:
								num2 = 5;
								continue;
							}
							break;
						}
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
					<blend>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>8__1 = null;
				<blend>5__2 = null;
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
		private struct <Prepare>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationDisplayNode node;

			public Flow flow;

			public CultivationDisplayNodeHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationDisplayNodeHandler cultivationDisplayNodeHandler = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 15);
					string text3 = default;
					CultivationDisplayNode cultivationDisplayNode3 = default;
					CultivationDisplayNodeHandler cultivationDisplayNodeHandler3 = default;
					CultivationDisplayNodeHandler cultivationDisplayNodeHandler4 = default;
					CultivationDisplayNode cultivationDisplayNode5 = default;
					object obj = default;
					ETTask eTTask = default;
					string text2 = default;
					string text4 = default;
					while (true)
					{
						CultivationDisplayNodeHandler cultivationDisplayNodeHandler2;
						CultivationDisplayNode cultivationDisplayNode2;
						string text;
						switch (num2)
						{
						case 13:
							((CutsceneNodeBase)(node)).hasEnter = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
							num2 = (((CultivationDisplayNodeHandler)(cultivationDisplayNodeHandler)).Initialize((CultivationDisplayNode)(node), out *(string*)((UIntPtr)(&text3))) ? 0 : 17);
							continue;
						case 1:
						{
							node.pendingBlendCutscenePath = ((CultivationDisplayNodeHandler)(cultivationDisplayNodeHandler)).GetBlendCutscenePath((CultivationDisplayNode)(node));
							node.isPlayingBlendCutscene = (string.IsNullOrEmpty(node.pendingBlendCutscenePath) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
							CultivationDisplayNode cultivationDisplayNode4 = node;
							if (!node.isPlayingBlendCutscene)
							{
								cultivationDisplayNode3 = cultivationDisplayNode4;
								cultivationDisplayNodeHandler3 = cultivationDisplayNodeHandler;
								num2 = 16;
							}
							else
							{
								cultivationDisplayNode3 = cultivationDisplayNode4;
								cultivationDisplayNodeHandler3 = cultivationDisplayNodeHandler;
								num2 = 4;
							}
							continue;
						}
						case 5:
							((CultivationDisplayNodeHandler)(cultivationDisplayNodeHandler4)).LoadAndInitCutscene((CultivationDisplayNode)(cultivationDisplayNode5), (string)(obj), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((CultivationDisplayNodeHandler)(cultivationDisplayNodeHandler)).InitGenernalCutsceneInfo((CultivationDisplayNode)(node));
							if (((FlowNode)(node)).isPreparing)
							{
								num2 = 2;
								continue;
							}
							goto IL_02e7;
						case 8:
							eTTask = ((ETTask)(((Cutscene)(((CutsceneNodeBase)(node)).cutscene)).Prepare((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_033c;
						case 12:
							Log.Info((string)(text2));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 10:
							CultivationShow0Tracker.Begin((node.characterPosition));
							goto IL_0275;
						case 14:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							text4 = ((CultivationDisplayNodeHandler)(cultivationDisplayNodeHandler)).GetCutscenePath((CultivationDisplayNode)(node));
							if (node.animState == (ECultivationAnimState)3)
							{
								num2 = 11;
								continue;
							}
							goto IL_0275;
						case 16:
							cultivationDisplayNodeHandler2 = cultivationDisplayNodeHandler3;
							cultivationDisplayNode2 = cultivationDisplayNode3;
							text = text4;
							goto IL_0488;
						case 17:
							Log.Info((string)(text3));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 0:
							num2 = ((!((CultivationDisplayNodeHandler)(cultivationDisplayNodeHandler)).SkipInitialShow((CultivationDisplayNode)(node), out *(string*)((UIntPtr)(&text2)))) ? 7 : 12);
							continue;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_033c;
						case 11:
							if (node.pickedVariant == ECultivationAnimVariant.Show0)
							{
								num2 = 10;
								continue;
							}
							goto IL_0275;
						default:
							node.cachedFlow = flow;
							((CultivationDisplayNodeHandler)(cultivationDisplayNodeHandler)).RegisterEvents((CultivationDisplayNode)(node));
							num2 = ((!((FlowNode)(node)).prepared) ? 13 : 9);
							continue;
						case 9:
							flag = (((FlowNode)(node)).isPreparing ? 1 : 0) == 0;
							break;
						case 2:
							if ((UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene) != (UnityEngine.Object)(null))
							{
								num2 = 8;
								continue;
							}
							goto IL_02e7;
						case 4:
							cultivationDisplayNodeHandler2 = cultivationDisplayNodeHandler3;
							cultivationDisplayNode2 = cultivationDisplayNode3;
							text = node.pendingBlendCutscenePath;
							goto IL_0488;
						case 18:
							((ETTask)(eTTask)).GetResult();
							goto IL_02e7;
						case 6:
							{
								CultivationDisplayNode cultivationDisplayNode = node;
								int num3 = ExprUtility.Xor((-2097817526), (-2097817525));
								TraceRt.ViewEnter((180365025));
								((FlowNode)(cultivationDisplayNode)).prepared = (((byte)num3)) != 0;
								TraceRt.ViewExit();
								flag = (((FlowNode)(node)).isPreparing ? 1 : 0) == 0;
								break;
							}
							IL_033c:
							num2 = 18;
							continue;
							IL_0488:
							obj = text;
							cultivationDisplayNode5 = cultivationDisplayNode2;
							cultivationDisplayNodeHandler4 = cultivationDisplayNodeHandler2;
							num2 = 5;
							continue;
							IL_02e7:
							num2 = 6;
							continue;
							IL_0275:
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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

		private const long EnterBlendTimeoutMs = 15000L;

		private static EnterBlendHandoff pendingEnterBlend;

		protected override bool RegisterDefaultOutput => (byte)(0) != 0;

		internal static IDisposable BindBubbleStory(Scene scene, Evt_PlayStoryList evt)
		{
			int num = 6;
			CultivationComponent cultivationComponent = default;
			CultivationStoryComponent cultivationStoryComponent2 = default;
			EnterBlendHandoff enterBlendHandoff4 = default;
			PlayStoryData playStoryData2 = default;
			List<PlayStoryData> list = default;
			int num4 = default;
			EnterBlendHandoff enterBlendHandoff2 = default;
			object obj2 = default;
			EnterBlendHandoff enterBlendHandoff = default;
			int num3 = default;
			while (true)
			{
				object obj;
				EnterBlendHandoff enterBlendHandoff5;
				int num5;
				int num2;
				switch (num)
				{
				case 12:
				{
					CultivationComponent cultivationComponent2 = ((Entity)(scene)).CultivationComp();
					if (cultivationComponent2 == null)
					{
						cultivationComponent = cultivationComponent2;
						num = 13;
					}
					else
					{
						cultivationComponent = cultivationComponent2;
						num = 17;
					}
					break;
				}
				case 1:
					obj = ((CultivationStoryComponent)(cultivationStoryComponent2)).GetLogicStoryByInstanceID((evt.LogicArgs.InstanceID));
					goto IL_0271;
				case 9:
					obj = null;
					goto IL_0271;
				case 10:
					enterBlendHandoff5 = enterBlendHandoff4;
					num5 = playStoryData2.StoryID;
					goto IL_029c;
				case 15:
					enterBlendHandoff5 = enterBlendHandoff4;
					num5 = 0;
					goto IL_029c;
				case 0:
					num2 = ((((list.Count == (1)) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0231;
				case 4:
					if (num4 == 0)
					{
						num = 12;
						break;
					}
					goto IL_0217;
				case 14:
					num2 = 1;
					goto IL_0231;
				case 13:
					obj = null;
					goto IL_0271;
				default:
					enterBlendHandoff2 = pendingEnterBlend;
					if (enterBlendHandoff2 != null)
					{
						num = 16;
						break;
					}
					goto IL_0217;
				case 5:
					if (((Node)(enterBlendHandoff2.Node)).ClientScene() == scene)
					{
						num = 3;
						break;
					}
					goto IL_0217;
				case 11:
				{
					List<PlayStoryData> storyList = evt.StoryList;
					if (storyList == null)
					{
						list = storyList;
						num = 14;
					}
					else
					{
						list = storyList;
						num = 0;
					}
					break;
				}
				case 3:
					if (evt.LogicArgs.SystemType == (ESystemType)2)
					{
						num = 11;
						break;
					}
					goto IL_0217;
				case 16:
					if (((ETCancellationToken)(enterBlendHandoff2.PlaybackFinished)).IsCancel())
					{
						num = 5;
						break;
					}
					goto IL_0217;
				case 2:
				{
					EnterBlendHandoff enterBlendHandoff3 = enterBlendHandoff2;
					PlayStoryData playStoryData = evt.StoryList[0];
					if (playStoryData == null)
					{
						playStoryData2 = playStoryData;
						enterBlendHandoff4 = enterBlendHandoff3;
						num = 15;
					}
					else
					{
						playStoryData2 = playStoryData;
						enterBlendHandoff4 = enterBlendHandoff3;
						num = 10;
					}
					break;
				}
				case 7:
					if (obj2 is CultivationBubbleLogicStoryData)
					{
						num = 2;
						break;
					}
					goto IL_0217;
				case 8:
					if (!((CultivationDisplayNodeHandler.EnterBlendHandoff)(enterBlendHandoff)).TryBind((num3), (evt.LogicArgs.InstanceID)))
					{
						return null;
					}
					return enterBlendHandoff2;
				case 17:
					{
						CultivationStoryComponent cultivationStoryComponent = ((CultivationComponent)(cultivationComponent)).StoryComp();
						if (cultivationStoryComponent == null)
						{
							cultivationStoryComponent2 = cultivationStoryComponent;
							num = 9;
						}
						else
						{
							cultivationStoryComponent2 = cultivationStoryComponent;
							num = 1;
						}
						break;
					}
					IL_0217:
					return null;
					IL_0231:
					num4 = num2;
					num = 4;
					break;
					IL_029c:
					num3 = num5;
					enterBlendHandoff = enterBlendHandoff5;
					num = 8;
					break;
					IL_0271:
					obj2 = obj;
					num = 7;
					break;
				}
			}
		}

		protected override void RegisterCustomPorts(CultivationDisplayNode node)
		{
						goto __obf_state_159_default;
			__obf_state_159_2:
				{
					TraceRt.ViewEnter((0x3AD077D7 ^ 585975587));
					FlowOutput interactOutput = ((FlowNode)(node)).AddFlowOutput((string)("InteractOut"), (string)(""));
					TraceRt.ViewExit();
					node.interactOutput = interactOutput;
					goto IL_006a;
				}
			__obf_state_159_1:
				if (node.showInteractOutput)
				{
					goto __obf_state_159_2;
				}
				goto IL_006a;
			__obf_state_159_default:
				if (node.showCutsceneEndOutput)
				{
					goto __obf_state_159_7;
				}
				goto IL_00a4;
			__obf_state_159_7:
				{
					TraceRt.ViewEnter((118008919));
					FlowOutput cutsceneEndOutput = ((FlowNode)(node)).AddFlowOutput((string)("CutsceneEndOut"), (string)(""));
					TraceRt.ViewExit();
					node.cutsceneEndOutput = cutsceneEndOutput;
					goto IL_00a4;
				}
			__obf_state_159_0:
				if (node.showMainIdleOutput)
				{
					goto __obf_state_159_3;
				}
				return;
			__obf_state_159_5:
				if (node.showScheduleOutput)
				{
					goto __obf_state_159_6;
				}
				goto IL_0072;
			__obf_state_159_3:
				{
					TraceRt.ViewEnter((189445731));
					FlowOutput mainIdleOutput = ((FlowNode)(node)).AddFlowOutput((string)("MainIdleOut"), (string)(""));
					TraceRt.ViewExit();
					node.mainIdleOutput = mainIdleOutput;
					return;
				}
			__obf_state_159_6:
				{
					TraceRt.ViewEnter((ExprUtility.Xor((-798323877), (-1044419453))));
					FlowOutput scheduleOutput = ((FlowNode)(node)).AddFlowOutput((string)("ScheduleOut"), (string)(""));
					TraceRt.ViewExit();
					node.scheduleOutput = scheduleOutput;
					goto IL_0072;
				}
			IL_0072:
				goto __obf_state_159_0;
			IL_006a:
				goto __obf_state_159_5;
			IL_00a4:
				goto __obf_state_159_1;


		}

		public override void OnNodePreload(CultivationDisplayNode node, List<string> lstRes)
		{
			int num2 = default;
			string item = default;
						goto __obf_state_160_default;
			__obf_state_160_0:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0084;
			__obf_state_160_default:
				((CutsceneNodeBaseHandler<CultivationDisplayNode>)(this)).OnNodePreload((CultivationDisplayNode)(node), (List<string>)(lstRes));
				node.cutscenePreloadPaths.Clear();
				((CultivationDisplayNodeHandler)(this)).CollectNodeCutscenePaths((CultivationDisplayNode)(node), (List<string>)(node.cutscenePreloadPaths));
				num2 = 0;
				goto IL_0084;
			__obf_state_160_3:
				lstRes.Add(item);
				goto IL_00a3;
			__obf_state_160_4:
				item = node.cutscenePreloadPaths[num2];
				if (!lstRes.Contains(item))
				{
					goto __obf_state_160_3;
				}
				goto IL_00a3;
			__obf_state_160_2:
				{
					if (num2 < node.cutscenePreloadPaths.Count)
					{
						goto __obf_state_160_4;
					}
					return;
				}
			IL_0084:
				goto __obf_state_160_2;
			IL_00a3:
				goto __obf_state_160_0;


		}

		public override CutsceneResourceManifest GetCutsceneDependencies(CultivationDisplayNode node, List<string> lstRes, List<Func<ETTask>> lstExtra)
		{
			int num = 8;
			Cutscene cutscene = default;
			object obj2 = default;
			int num3 = default;
			StoryComponent storyComponent2 = default;
			object obj6 = default;
			<>c__DisplayClass8_0 obj = default;
			CharacterTeamSlot characterTeamSlot = default;
			GameObject gameObject = default;
			int? num4 = default;
			int valueOrDefault = default;
			string text = default;
			object obj5 = default;
			CutsceneResourceManifest cutsceneResourceManifest = default;
			Scene scene = default;
			while (true)
			{
				object obj3;
				object obj7;
				int? num2;
				switch (num)
				{
				case 16:
					cutscene = (Cutscene)obj2;
					num = ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null) ? 5 : 2);
					continue;
				case 11:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01ad;
				case 4:
					obj3 = ((StoryComponent)(storyComponent2)).PreloadCharacterSlots;
					goto IL_02d0;
				case 1:
					obj3 = null;
					goto IL_02d0;
				case 18:
					obj3 = null;
					goto IL_02d0;
				case 14:
				{
					CharacterTeamSlot characterTeamSlot2 = ((List<CharacterTeamSlot>)obj6).Find((Predicate<CharacterTeamSlot>)obj.<GetCutsceneDependencies>b__0);
					if (characterTeamSlot2 == null)
					{
						characterTeamSlot = characterTeamSlot2;
						num = 10;
					}
					else
					{
						characterTeamSlot = characterTeamSlot2;
						num = 9;
					}
					continue;
				}
				case 13:
					obj7 = ((GameObject)(gameObject)).GetComponent<Cutscene>();
					goto IL_0324;
				case 0:
				{
					int? num5 = num4;
					valueOrDefault = num5.GetValueOrDefault();
					num3 = 0;
					goto IL_01ad;
				}
				case 3:
					text = obj.node.cutscenePreloadPaths[num3];
					gameObject = AssetCache.GetCachedAsset<GameObject>((string)(text));
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 13;
						continue;
					}
					obj7 = null;
					goto IL_0324;
				case 17:
				{
					object obj4 = obj5;
					if (obj4 == null)
					{
						obj6 = obj4;
						num = 7;
					}
					else
					{
						obj6 = obj4;
						num = 14;
					}
					continue;
				}
				case 5:
					Log.Error((string)(ZString.Format((string)("[CultivationDisplayNodeHandler] Cutscene prefab missing while collecting manifest: {0}"), (string)(text))));
					goto IL_01a1;
				case 2:
				{
					CutsceneResourceManifest cutsceneResourceManifest2 = CultivationDisplayNodeHandler.GetPositionResourceManifest((Cutscene)(cutscene), (obj.node.characterPosition), (valueOrDefault), (List<string>)(lstRes), (List<Func<ETTask>>)(lstExtra));
					obj.node.cutsceneResourceManifests[text] = cutsceneResourceManifest2;
					((CutsceneResourceManifest)(cutsceneResourceManifest)).MergeFrom((CutsceneResourceManifest)(cutsceneResourceManifest2));
					goto IL_01a1;
				}
				case 6:
				{
					StoryComponent storyComponent = ((Entity)(scene)).GetComponent<StoryComponent>();
					if (storyComponent == null)
					{
						storyComponent2 = storyComponent;
						num = 1;
					}
					else
					{
						storyComponent2 = storyComponent;
						num = 4;
					}
					continue;
				}
				case 10:
					num2 = null;
					goto IL_0316;
				case 15:
					num = ((num3 >= obj.node.cutscenePreloadPaths.Count) ? 12 : 3);
					continue;
				case 9:
					num2 = ((CharacterTeamSlot)(characterTeamSlot)).GetCurrentCharacterID();
					goto IL_0316;
				case 7:
					num2 = null;
					goto IL_0316;
				case 12:
					{
						obj.node.cutsceneResourceManifest = cutsceneResourceManifest;
						return cutsceneResourceManifest;
					}
					IL_0316:
					num4 = num2;
					num = 0;
					continue;
					IL_01a1:
					num = 11;
					continue;
					IL_02d0:
					obj5 = obj3;
					num = 17;
					continue;
					IL_01ad:
					num = 15;
					continue;
					IL_0324:
					obj2 = obj7;
					num = 16;
					continue;
				}
				obj = new <>c__DisplayClass8_0();
				obj.node = node;
				obj.node.cutsceneResourceManifests.Clear();
				cutsceneResourceManifest = new CutsceneResourceManifest();
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 18;
				}
				else
				{
					scene = clientScene;
					num = 6;
				}
			}
		}

		private unsafe static CutsceneResourceManifest GetPositionResourceManifest(Cutscene cutscene, int position, int characterId, List<string> lstRes, List<Func<ETTask>> lstExtra)
		{
			int num = 2;
			List<(DialogueActorGroup, int)> list = default;
			DialogueActorGroup dialogueActorGroup = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (characterId > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						break;
					}
					goto IL_0029;
				case 1:
					if (cutscene.groups != null)
					{
						num = 0;
						break;
					}
					goto IL_0029;
				case 3:
					return ((Cutscene)(cutscene)).GetResourceManifest((List<string>)(lstRes), (List<Func<ETTask>>)(lstExtra));
				case 0:
					{
						VGame.Core.Pool.PooledObject<List<(DialogueActorGroup, int)>> pooledObject = VGame.Core.Pool.ListPool<(DialogueActorGroup, int)>.Get(out *(List<(DialogueActorGroup, int)>*)((UIntPtr)(&list)));
						try
						{
							try
							{
								switch (0)
								{
								default:
								{
									List<CutsceneGroup>.Enumerator enumerator = cutscene.groups.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0126:
											num = 3;
											while (true)
											{
												switch (num)
												{
												case 2:
													list.Add((dialogueActorGroup, dialogueActorGroup.CharacterID));
													dialogueActorGroup.CharacterID = characterId;
													break;
												case 0:
													if (ExprUtility.Subtract((dialogueActorGroup.SlotID), (1)) == position)
													{
														num = 2;
														continue;
													}
													break;
												default:
													dialogueActorGroup = enumerator.Current as DialogueActorGroup;
													if ((object)dialogueActorGroup != null)
													{
														num = 0;
														continue;
													}
													break;
												case 3:
													if (enumerator.MoveNext())
													{
														num = 1;
														continue;
													}
													goto end_IL_00b5;
												}
												goto IL_0126;
												continue;
												end_IL_00b5:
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
										_ => ((Cutscene)(cutscene)).GetResourceManifest((List<string>)(lstRes), (List<Func<ETTask>>)(lstExtra)), 
									};
								}
								}
							}
							finally
							{
								switch (0)
								{
								default:
								{
									List<(DialogueActorGroup, int)>.Enumerator enumerator2 = list.GetEnumerator();
									try
									{
										while (true)
										{
											IL_01ea:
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
													goto end_IL_01d9;
												}
												(DialogueActorGroup, int) current = enumerator2.Current;
												current.Item1.CharacterID = current.Item2;
												goto IL_01ea;
												continue;
												end_IL_01d9:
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
					IL_0029:
					num = 3;
					break;
				}
			}
		}

		private void CollectNodeCutscenePaths(CultivationDisplayNode node, List<string> result)
		{
			int num = 1;
			CultivationResolvedActionGroup cultivationResolvedActionGroup = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!string.IsNullOrEmpty(node.res))
					{
						num = 0;
						break;
					}
					goto IL_005d;
				case 4:
					num = (((CultivationDisplayNodeHandler)(this)).GetIsSignBoard((CultivationDisplayNode)(node)) ? 5 : 3);
					break;
				case 3:
					cultivationResolvedActionGroup = ((CultivationDisplayNodeHandler)(this)).GetActionGroups((CultivationDisplayNode)(node));
					if (cultivationResolvedActionGroup != null)
					{
						num = 2;
						break;
					}
					return;
				case 0:
					((CultivationDisplayNodeHandler)(this)).AddCutscenePath((string)(node.res), (List<string>)(result));
					goto IL_005d;
				case 5:
					((CultivationDisplayNodeHandler)(this)).AddCutscenePath((string)(((CultivationDisplayNodeHandler)(this)).GetSignBoardAnimStateCutscenePath((node.characterPosition))), (List<string>)(result));
					return;
				case 2:
					{
						((CultivationDisplayNodeHandler)(this)).CollectAnimStateCutscenePaths((ECultivationAnimState)((int)node.animState), (CultivationResolvedActionGroup)(cultivationResolvedActionGroup), (List<string>)(result));
						return;
					}
					IL_005d:
					num = 4;
					break;
				}
			}
		}

		private void CollectAnimStateCutscenePaths(ECultivationAnimState animState, CultivationResolvedActionGroup actionGroup, List<string> result)
		{
			int num;
			switch (animState)
			{
			default:
				return;
			case ECultivationAnimState.Idle:
				num = 3;
				break;
			case ECultivationAnimState.ScheduleShow:
				num = 2;
				break;
			case ECultivationAnimState.CommonShow:
				num = 0;
				break;
			case ECultivationAnimState.InitialShow:
				num = 1;
				break;
			}
			switch (num)
			{
			case 0:
				((CultivationDisplayNodeHandler)(this)).AddCutscenePath((string)(((CultivationResolvedActionGroup)(actionGroup)).Commonshow1), (List<string>)(result));
				((CultivationDisplayNodeHandler)(this)).AddCutscenePath((string)(((CultivationResolvedActionGroup)(actionGroup)).Commonshow2), (List<string>)(result));
				break;
			default:
				((CultivationDisplayNodeHandler)(this)).AddCutscenePath((string)(((CultivationResolvedActionGroup)(actionGroup)).Show0), (List<string>)(result));
				((CultivationDisplayNodeHandler)(this)).AddCutscenePath((string)(((CultivationResolvedActionGroup)(actionGroup)).Idle1), (List<string>)(result));
				((CultivationDisplayNodeHandler)(this)).AddCutscenePath((string)(((CultivationResolvedActionGroup)(actionGroup)).Idle2), (List<string>)(result));
				break;
			case 3:
				((CultivationDisplayNodeHandler)(this)).AddCutscenePath((string)(((CultivationResolvedActionGroup)(actionGroup)).Idle1), (List<string>)(result));
				((CultivationDisplayNodeHandler)(this)).AddCutscenePath((string)(((CultivationResolvedActionGroup)(actionGroup)).Idle2), (List<string>)(result));
				((CultivationDisplayNodeHandler)(this)).AddCutscenePath((string)(((CultivationResolvedActionGroup)(actionGroup)).BlendCutscene1), (List<string>)(result));
				((CultivationDisplayNodeHandler)(this)).AddCutscenePath((string)(((CultivationResolvedActionGroup)(actionGroup)).BlendCutscene2), (List<string>)(result));
				((CultivationDisplayNodeHandler)(this)).AddCutscenePath((string)(((CultivationResolvedActionGroup)(actionGroup)).BlendCutscene3), (List<string>)(result));
				((CultivationDisplayNodeHandler)(this)).AddCutscenePath((string)(((CultivationResolvedActionGroup)(actionGroup)).BlendCutscene4), (List<string>)(result));
				break;
			case 2:
				((CultivationDisplayNodeHandler)(this)).AddCutscenePath((string)(((CultivationResolvedActionGroup)(actionGroup)).Scheduleshow), (List<string>)(result));
				break;
			}
		}

		private string GetSignBoardAnimStateCutscenePath(int characterPosition)
		{
			int num = 4;
			CCultivationStandby cCultivationStandby = default;
			CSignBoardCutscene cSignBoardCutscene = default;
			while (true)
			{
				switch (num)
				{
				default:
					cCultivationStandby = CultivationDisplayUtility.GetStandbyCfg();
					if (cCultivationStandby == null)
					{
						return string.Empty;
					}
					num = 3;
					break;
				case 5:
					return ((CSignBoardCutscene)(cSignBoardCutscene)).PlayerACutscene;
				case 3:
					cSignBoardCutscene = ((TBSignBoardInfo)(((Tables)(CfgManager.tables)).TBSignBoardInfo)).GetOrDefault((((CCultivationStandby)(cCultivationStandby)).ID));
					if (cSignBoardCutscene != null)
					{
						switch (characterPosition)
						{
						case 3:
							num = 0;
							break;
						case 2:
							num = 1;
							break;
						case 0:
							num = 5;
							break;
						case 1:
							num = 2;
							break;
						default:
							return string.Empty;
						}
						break;
					}
					return string.Empty;
				case 1:
					return ((CSignBoardCutscene)(cSignBoardCutscene)).PlayerCCutscene;
				case 2:
					return ((CSignBoardCutscene)(cSignBoardCutscene)).PlayerBCutscene;
				case 0:
					return ((CSignBoardCutscene)(cSignBoardCutscene)).PlayerDCutscene;
				}
			}
		}

		private void AddCutscenePath(string path, List<string> result)
		{
						goto __obf_state_161_default;
			__obf_state_161_2:
				result.Add(path);
				return;
			__obf_state_161_default:
				if (!string.IsNullOrEmpty(path))
				{
					goto __obf_state_161_0;
				}
				return;
			__obf_state_161_0:
				if (!result.Contains(path))
				{
					goto __obf_state_161_2;
				}
				return;


		}

		[AsyncStateMachine(typeof(<Prepare>d__14))]
		public unsafe override ETTask<bool> Prepare(Flow flow, CultivationDisplayNode node)
		{
			<Prepare>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationDisplayNodeHandler.<Prepare>d__14*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void Exec(Flow flow, CultivationDisplayNode node)
		{
			<>c__DisplayClass15_0 obj = default;
						goto __obf_state_162_default;
			__obf_state_162_0:
				((CultivationDisplayNodeHandler)(this)).UpdateEntryBubbleVisibility((CultivationDisplayNode)(obj.node));
				((Cutscene)(((CutsceneNodeBase)(obj.node)).cutscene)).Play((-406687305), (Action<Cutscene.StopMode>)(new Action<Cutscene.StopMode>(obj.<Exec>b__0)));
				goto IL_002a;
			__obf_state_162_default:
				obj = new <>c__DisplayClass15_0();
				obj.<>4__this = this;
				obj.node = node;
				if ((UnityEngine.Object)(((CutsceneNodeBase)(obj.node)).cutscene) != (UnityEngine.Object)(null))
				{
					goto __obf_state_162_0;
				}
				goto IL_002a;
			__obf_state_162_2:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					Evt_CloseFullScreenBlockUI evt_CloseFullScreenBlockUI = new Evt_CloseFullScreenBlockUI((EUILayer)(0));
					TraceRt.ViewEnter((437712633));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CloseFullScreenBlockUI));
					TraceRt.ViewExit();
					return;
				}
			IL_002a:
				goto __obf_state_162_2;


		}

		private void UpdateEntryBubbleVisibility(CultivationDisplayNode node)
		{
			EventDispatcherComponent eventDispatcherComponent = default;
						goto __obf_state_163_default;
			__obf_state_163_2:
				if (node.animState != ECultivationAnimState.Idle)
				{
					goto IL_0055;
				}
				goto __obf_state_163_4;
			__obf_state_163_3:
				((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((default));
				return;
			__obf_state_163_0:
				eventDispatcherComponent = YIUIComponent.EventDispatcher;
				if (eventDispatcherComponent != null)
				{
					goto __obf_state_163_1;
				}
				return;
			__obf_state_163_default:
				if (!node.isMainCutscene)
				{
					return;
				}
				goto __obf_state_163_0;
			__obf_state_163_1:
				if (!node.isPlayingBlendCutscene)
				{
					goto __obf_state_163_2;
				}
				goto IL_0055;
			__obf_state_163_4:
				{
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((default));
					return;
				}
			IL_0055:
				goto __obf_state_163_3;


		}

		private void RegisterEvents(CultivationDisplayNode node)
		{
			int num = 1;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					eventDispatcherComponent = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent != null)
					{
						break;
					}
					return;
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_CultivationInteract_StopCutscene>)(new Action<Evt_CultivationInteract_StopCutscene>(node.OnCultivationInteractStopCutscene)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_CultivationInteract_CallOutput>)(new Action<Evt_CultivationInteract_CallOutput>(node.OnCultivationInteractCallOutput)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_CultivationSchedule_StopCutscene>)(new Action<Evt_CultivationSchedule_StopCutscene>(node.OnCultivationScheduleStopCutscene)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_CultivationSchedule_CallOutput>)(new Action<Evt_CultivationSchedule_CallOutput>(node.OnCultivationScheduleCallOutput)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_SetCultivationInteractIdleState>)(new Action<Evt_SetCultivationInteractIdleState>(node.OnSetCultivationInteractIdleState)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_CultivationPlayBlendCutscene>)(new Action<Evt_CultivationPlayBlendCutscene>(node.OnCultivationPlayBlendCutscene)), (((byte)(0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private void UnRegisterEvents(CultivationDisplayNode node)
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					eventDispatcherComponent = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent != null)
					{
						break;
					}
					return;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_CultivationInteract_StopCutscene>)(new Action<Evt_CultivationInteract_StopCutscene>(node.OnCultivationInteractStopCutscene)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_CultivationInteract_CallOutput>)(new Action<Evt_CultivationInteract_CallOutput>(node.OnCultivationInteractCallOutput)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_CultivationSchedule_StopCutscene>)(new Action<Evt_CultivationSchedule_StopCutscene>(node.OnCultivationScheduleStopCutscene)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_CultivationSchedule_CallOutput>)(new Action<Evt_CultivationSchedule_CallOutput>(node.OnCultivationScheduleCallOutput)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_SetCultivationInteractIdleState>)(new Action<Evt_SetCultivationInteractIdleState>(node.OnSetCultivationInteractIdleState)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_CultivationPlayBlendCutscene>)(new Action<Evt_CultivationPlayBlendCutscene>(node.OnCultivationPlayBlendCutscene)));
					return;
				}
				num = 1;
			}
		}

		public void OnCutsceneEnd(CultivationDisplayNode node)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CultivationDisplayNodeHandler)(this)).OnNodeFinish((CultivationDisplayNode)(node), (((byte)(0))) != 0);
					((CultivationDisplayNodeHandler)(this)).UnRegisterEvents((CultivationDisplayNode)(node));
					if (node.cutsceneEndOutput != null)
					{
						num = 3;
						break;
					}
					return;
				default:
					num = (node.isPlayingBlendCutscene ? 2 : 1);
					break;
				case 3:
				{
					FlowOutput cutsceneEndOutput = node.cutsceneEndOutput;
					Flow cachedFlow = node.cachedFlow;
					TraceRt.ViewEnter((195822447));
					((FlowOutput)(cutsceneEndOutput)).Call((cachedFlow));
					TraceRt.ViewExit();
					return;
				}
				case 2:
					((CultivationDisplayNodeHandler)(this)).PlayMainCutsceneAfterBlend((CultivationDisplayNode)(node));
					return;
				}
			}
		}

		public override void OnGraphStoped(CultivationDisplayNode node)
		{
			((CultivationDisplayNodeHandler)(this)).UnRegisterEvents((CultivationDisplayNode)(node));
			((CultivationDisplayNodeHandler)(this)).OnNodeFinish((CultivationDisplayNode)(node), (((byte)(1))) != 0);
		}

		private void EndShow0(CultivationDisplayNode node)
		{
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return;
				default:
					if (node.animState == (ECultivationAnimState)3)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					if (CultivationShow0Tracker.End((node.characterPosition)))
					{
						num = 3;
						break;
					}
					return;
				case 3:
				{
					EventDispatcherComponent eventDispatcherComponent2 = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 4;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 0;
					}
					break;
				}
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((default));
					return;
				}
			}
		}

		public void OnNodeFinish(CultivationDisplayNode node, bool graphStopped = false)
		{
			int num = 7;
			Cutscene cutscene = default;
			EnterBlendHandoff enterBlendHandoff = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 8:
					obj = null;
					goto IL_012b;
				case 4:
					((Cutscene)(cutscene)).ClearOnStopEvent();
					goto case 6;
				case 1:
					obj = enterBlendHandoff.Node;
					goto IL_012b;
				case 5:
					((CultivationDisplayNodeHandler.EnterBlendHandoff)(pendingEnterBlend)).Dispose();
					goto IL_0108;
				case 0:
					if (obj2 == node)
					{
						num = 3;
						continue;
					}
					goto IL_0108;
				case 3:
				{
					Cutscene cutscene2 = ((CutsceneNodeBase)(node)).cutscene;
					if ((object)cutscene2 == null)
					{
						cutscene = cutscene2;
						num = 6;
					}
					else
					{
						cutscene = cutscene2;
						num = 4;
					}
					continue;
				}
				case 6:
					num = 5;
					continue;
				case 2:
					{
						DialogueUtil.SetCutscenePreExecutionCallback((Action<Scene, ICutsceneNode, bool, ICutsceneNode>)(new Action<Scene, ICutsceneNode, bool, ICutsceneNode>(OnCutscenePreExecute)), (Scene)(((Node)(node)).ClientScene()), (ICutsceneNode)(node), (((byte)(1))) != 0);
						return;
					}
					IL_012b:
					obj2 = obj;
					num = 0;
					continue;
					IL_0108:
					num = 2;
					continue;
				}
				((CultivationDisplayNodeHandler)(this)).EndShow0((CultivationDisplayNode)(node));
				int num2 = 0;
				TraceRt.ViewEnter((122800403));
				((FlowNode)(node)).prepared = (((byte)num2)) != 0;
				TraceRt.ViewExit();
				node.isPlayingBlendCutscene = (byte)(0) != 0;
				node.pendingBlendCutscenePath = string.Empty;
				EnterBlendHandoff enterBlendHandoff2 = pendingEnterBlend;
				if (enterBlendHandoff2 == null)
				{
					enterBlendHandoff = enterBlendHandoff2;
					num = 8;
				}
				else
				{
					enterBlendHandoff = enterBlendHandoff2;
					num = 1;
				}
			}
		}

		private static void OnCutscenePreExecute(Scene sceneCache, ICutsceneNode unloadNode, bool bUnloadScene, ICutsceneNode curNode = null)
		{
			int num = 1;
			CultivationDisplayNode cultivationDisplayNode = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				default:
					cultivationDisplayNode = unloadNode as CultivationDisplayNode;
					if (cultivationDisplayNode != null)
					{
						num = 3;
						continue;
					}
					return;
				case 4:
					bUnloadScene = (byte)num3 != 0;
					DialogueUtil.UnloadCutsceneNode((Scene)(((Node)(cultivationDisplayNode)).ClientScene()), (ICutsceneNode)(cultivationDisplayNode), ((bUnloadScene ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0, (-1));
					((CutsceneNodeBase)(cultivationDisplayNode)).cutscene = (Cutscene)(null);
					((ICutsceneNode)(unloadNode)).hasEnter = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					return;
				case 0:
					num2 = (((DialogueUtil.JudgeNodeSceneReasonIsSame((ICutsceneNode)(unloadNode), (ICutsceneNode)(curNode)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					break;
				case 2:
					num2 = 0;
					break;
				case 3:
					if (!((ICutsceneNode)(unloadNode)).hasEnter)
					{
						return;
					}
					num = (bUnloadScene ? 0 : 2);
					continue;
				}
				num3 = num2;
				num = 4;
			}
		}

		private bool Initialize(CultivationDisplayNode node, out string reason)
		{
			int num = 9;
			IStoryDataProvider storyDataProvider = default;
			IPCharacterEnum iPCharacterEnum = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					node.actionGroup = ((CultivationDisplayNodeHandler)(this)).GetActionGroups((CultivationDisplayNode)(node));
					num = ((node.actionGroup == null) ? 7 : 5);
					break;
				case 7:
					reason = ZString.Format((string)("[CultivationDisplayNodeHandler] {0} 没有动作组"), (node.characterPosition));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					reason = string.Empty;
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					if (storyDataProvider != null)
					{
						num = 2;
						break;
					}
					goto IL_0175;
				case 0:
					if (((IStoryDataProvider)(storyDataProvider)).GetCharacterTeamStateByIP((IPCharacterEnum)((int)iPCharacterEnum)) == (cfg.Cultivation.EFormInTeam)2)
					{
						num = 1;
						break;
					}
					goto IL_0175;
				case 6:
					reason = ZString.Format((string)("[CultivationDisplayNodeHandler] 角色{0}不在队伍中"), (node.characterPosition));
					return (byte)(0) != 0;
				case 2:
					iPCharacterEnum = ((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition((node.characterPosition));
					num = (((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((IPCharacterEnum)((int)iPCharacterEnum)) ? 0 : 6);
					break;
				case 1:
					reason = ZString.Format((string)("[CultivationDisplayNodeHandler] 角色{0}不在队伍中"), (node.characterPosition));
					return (byte)(0) != 0;
				case 8:
					num = ((!((CultivationDisplayNodeHandler)(this)).GetIsSignBoard((CultivationDisplayNode)(node))) ? 4 : 3);
					break;
				case 5:
					{
						return (byte)(1) != 0;
					}
					IL_0175:
					num = 8;
					break;
				}
			}
		}

		private bool SkipInitialShow(CultivationDisplayNode node, out string reason)
		{
			int num = 11;
			FlowOutput flowOutput3 = default;
			IStoryDataProvider storyDataProvider = default;
			FlowOutput flowOutput7 = default;
			CultivationResolvedActionGroup actionGroup = default;
			FlowOutput flowOutput5 = default;
			int num2 = default;
			FlowOutput flowOutput = default;
			FlowOutput flowOutput8 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				case 18:
					num = 21;
					break;
				case 2:
				{
					FlowOutput mainIdleOutput = node.mainIdleOutput;
					Flow cachedFlow3 = node.cachedFlow;
					TraceRt.ViewEnter((76793968));
					((FlowOutput)(mainIdleOutput)).Call((cachedFlow3));
					TraceRt.ViewExit();
					goto case 3;
				}
				case 23:
				{
					FlowOutput flowOutput2 = flowOutput3;
					Flow cachedFlow = node.cachedFlow;
					TraceRt.ViewEnter((199393057));
					((FlowOutput)(flowOutput2)).Call((cachedFlow));
					TraceRt.ViewExit();
					goto case 14;
				}
				case 25:
					num = 29;
					break;
				case 17:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = (((CultivationDisplayNodeHandler)(this)).GetIsSignBoard((CultivationDisplayNode)(node)) ? 28 : 7);
					break;
				case 10:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 28:
				{
					reason = ZString.Format((string)("[CultivationDisplayNodeHandler] {0} 暂离，使用立牌动画"), (node.characterPosition));
					FlowOutput cutsceneEndOutput4 = node.cutsceneEndOutput;
					if (cutsceneEndOutput4 == null)
					{
						flowOutput7 = cutsceneEndOutput4;
						num = 19;
					}
					else
					{
						flowOutput7 = cutsceneEndOutput4;
						num = 20;
					}
					break;
				}
				case 7:
					actionGroup = node.actionGroup;
					if (storyDataProvider != null)
					{
						num = 5;
						break;
					}
					goto IL_015b;
				case 6:
				{
					int num3 = ((IStoryDataProvider)(storyDataProvider)).GetStoryCharacterIdByIP((IPCharacterEnum)((int)((CultivationResolvedActionGroup)(actionGroup)).Id));
					num = (((CultivationDisplayNodeHandler)(this)).HasPlayedAnim((ECultivationAnimState)(3), (num3)) ? 8 : 24);
					break;
				}
				case 16:
				{
					FlowOutput flowOutput4 = flowOutput5;
					Flow cachedFlow2 = node.cachedFlow;
					TraceRt.ViewEnter((ExprUtility.Xor((-871770079), (-566533777))));
					((FlowOutput)(flowOutput4)).Call((cachedFlow2));
					TraceRt.ViewExit();
					goto case 25;
				}
				case 13:
				{
					reason = ZString.Format((string)("[CultivationDisplayNodeHandler] {0} 没有InitialShow动画"), (node.characterPosition));
					FlowOutput cutsceneEndOutput = node.cutsceneEndOutput;
					if (cutsceneEndOutput == null)
					{
						flowOutput3 = cutsceneEndOutput;
						num = 14;
					}
					else
					{
						flowOutput3 = cutsceneEndOutput;
						num = 23;
					}
					break;
				}
				case 19:
					num = 10;
					break;
				default:
					reason = string.Empty;
					num = ((node.animState != (ECultivationAnimState)3) ? 15 : 17);
					break;
				case 29:
					return (byte)(1) != 0;
				case 5:
					num2 = ((IStoryDataProvider)(storyDataProvider)).GetEditingCharacterPosition();
					if (num2 != -1)
					{
						num = 27;
						break;
					}
					goto IL_015b;
				case 21:
					return (byte)(1) != 0;
				case 30:
				{
					FlowOutput flowOutput10 = flowOutput;
					Flow cachedFlow6 = node.cachedFlow;
					TraceRt.ViewEnter((461713106));
					((FlowOutput)(flowOutput10)).Call((cachedFlow6));
					TraceRt.ViewExit();
					goto case 3;
				}
				case 0:
				{
					FlowOutput flowOutput9 = flowOutput8;
					Flow cachedFlow5 = node.cachedFlow;
					TraceRt.ViewEnter((494618756));
					((FlowOutput)(flowOutput9)).Call((cachedFlow5));
					TraceRt.ViewExit();
					goto case 3;
				}
				case 1:
				{
					reason = ZString.Format((string)("[CultivationDisplayNodeHandler] {0} 不是编辑中的角色"), (node.characterPosition));
					FlowOutput cutsceneEndOutput3 = node.cutsceneEndOutput;
					if (cutsceneEndOutput3 == null)
					{
						flowOutput8 = cutsceneEndOutput3;
						num = 3;
					}
					else
					{
						flowOutput8 = cutsceneEndOutput3;
						num = 0;
					}
					break;
				}
				case 20:
				{
					FlowOutput flowOutput6 = flowOutput7;
					Flow cachedFlow4 = node.cachedFlow;
					TraceRt.ViewEnter((0x3700049 ^ 96797055));
					((FlowOutput)(flowOutput6)).Call((cachedFlow4));
					TraceRt.ViewExit();
					goto case 19;
				}
				case 8:
				{
					reason = ZString.Format((string)("[CultivationDisplayNodeHandler] {0} 已经播过InitialShow动画"), (node.characterPosition));
					FlowOutput cutsceneEndOutput2 = node.cutsceneEndOutput;
					if (cutsceneEndOutput2 == null)
					{
						flowOutput5 = cutsceneEndOutput2;
						num = 25;
					}
					else
					{
						flowOutput5 = cutsceneEndOutput2;
						num = 16;
					}
					break;
				}
				case 26:
					reason = ZString.Format((string)("[CultivationDisplayNodeHandler] {0} 是编辑中的角色"), (node.characterPosition));
					num = ((node.mainIdleOutput == null) ? 22 : 2);
					break;
				case 15:
					return (byte)(0) != 0;
				case 27:
					num = ((node.characterPosition != num2) ? 1 : 26);
					break;
				case 4:
					if (string.IsNullOrEmpty(((CultivationResolvedActionGroup)(actionGroup)).Show0))
					{
						num = 13;
					}
					else
					{
						num = ((storyDataProvider == null) ? 12 : 6);
					}
					break;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)(1) != 0;
				case 22:
				{
					FlowOutput interactOutput = node.interactOutput;
					if (interactOutput == null)
					{
						flowOutput = interactOutput;
						num = 18;
					}
					else
					{
						flowOutput = interactOutput;
						num = 30;
					}
					break;
				}
				case 14:
					num = 9;
					break;
				case 24:
					{
						return (byte)(0) != 0;
					}
					IL_015b:
					num = 4;
					break;
				}
			}
		}

		private void LoadAndInitCutscene(CultivationDisplayNode node, string path, bool isEnterStoryBlend = false)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 4:
					((CultivationDisplayNodeHandler)(this)).InitMainCutsceneInfo((CultivationDisplayNode)(node), ((((node.isPlayingBlendCutscene ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					return;
				default:
					((CultivationDisplayNodeHandler)(this)).LoadCutscene((CultivationDisplayNode)(node), (string)(path));
					num = (isEnterStoryBlend ? 1 : 2);
					break;
				case 1:
					((CultivationDisplayNodeHandler)(this)).InitMainCutsceneInfo((CultivationDisplayNode)(node), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 2:
					num = ((!node.isMainCutscene) ? 0 : 4);
					break;
				case 0:
					((CultivationDisplayNodeHandler)(this)).InitSubCutsceneInfo((CultivationDisplayNode)(node));
					return;
				}
			}
		}

		private unsafe string GetBlendCutscenePath(CultivationDisplayNode node)
		{
			int num = 5;
			IStoryDataProvider storyDataProvider = default;
			CultivationResolvedActionGroup actionGroup = default;
			ECultivationAnimVariant eCultivationAnimVariant = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					if (storyDataProvider == null)
					{
						return string.Empty;
					}
					num = 4;
					break;
				case 3:
					actionGroup = node.actionGroup;
					if (actionGroup != null)
					{
						num = 2;
						break;
					}
					return string.Empty;
				case 0:
					num = ((eCultivationAnimVariant != (ECultivationAnimVariant)(1)) ? 1 : 6);
					break;
				case 1:
					return ((CultivationResolvedActionGroup)(actionGroup)).BlendCutscene4;
				case 4:
					num2 = ((IStoryDataProvider)(storyDataProvider)).GetStoryCharacterIdByIP((IPCharacterEnum)((int)((CultivationResolvedActionGroup)(actionGroup)).Id));
					if (node.pickedVariant == (ECultivationAnimVariant)2)
					{
						num = 7;
						break;
					}
					return string.Empty;
				case 7:
					if (CultivationBlendCutsceneUtil.TryConsumeStoryReturn((num2), out *(ECultivationAnimVariant*)((UIntPtr)(&eCultivationAnimVariant))))
					{
						num = 0;
						break;
					}
					return string.Empty;
				default:
					if (!((CultivationDisplayNodeHandler)(this)).GetIsSignBoard((CultivationDisplayNode)(node)))
					{
						num = 3;
						break;
					}
					return string.Empty;
				case 6:
					return ((CultivationResolvedActionGroup)(actionGroup)).BlendCutscene2;
				}
			}
		}

		private void PlayMainCutsceneAfterBlend(CultivationDisplayNode node)
		{
			<>c__DisplayClass28_0 obj = default;
						goto __obf_state_164_default;
			__obf_state_164_3:
				((CutsceneNodeBase)(obj.node)).hasEnter = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
				((CultivationDisplayNodeHandler)(this)).UpdateEntryBubbleVisibility((CultivationDisplayNode)(obj.node));
				((Cutscene)(((CutsceneNodeBase)(obj.node)).cutscene)).Play((-406687305), (Action<Cutscene.StopMode>)(new Action<Cutscene.StopMode>(obj.<PlayMainCutsceneAfterBlend>b__0)));
				return;
			__obf_state_164_default:
				obj = new <>c__DisplayClass28_0();
				obj.<>4__this = this;
				obj.node = node;
				obj.node.isPlayingBlendCutscene = (byte)(0) != 0;
				obj.node.pendingBlendCutscenePath = string.Empty;
				if ((UnityEngine.Object)(((CutsceneNodeBase)(obj.node)).cutscene) != (UnityEngine.Object)(null))
				{
					goto __obf_state_164_1;
				}
				goto IL_0129;
			__obf_state_164_1:
				CultivationDisplayNodeHandler.OnCutscenePreExecute((Scene)(((Node)(obj.node)).ClientScene()), (ICutsceneNode)(obj.node), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ICutsceneNode)(null));
				goto IL_0129;
			__obf_state_164_0:
				{
					((CultivationDisplayNodeHandler)(this)).LoadAndInitCutscene((CultivationDisplayNode)(obj.node), (string)(((CultivationDisplayNodeHandler)(this)).GetCutscenePath((CultivationDisplayNode)(obj.node))), (((byte)(0))) != 0);
					((CultivationDisplayNodeHandler)(this)).InitGenernalCutsceneInfo((CultivationDisplayNode)(obj.node));
					if ((UnityEngine.Object)(((CutsceneNodeBase)(obj.node)).cutscene) != (UnityEngine.Object)(null))
					{
						goto __obf_state_164_3;
					}
					return;
				}
			IL_0129:
				goto __obf_state_164_0;


		}

		[AsyncStateMachine(typeof(<PlayEnterBlendCutscene>d__29))]
		private unsafe ETTask PlayEnterBlendCutscene(CultivationDisplayNode node, string blendPath)
		{
			<PlayEnterBlendCutscene>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.node = node;
			obj.blendPath = blendPath;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationDisplayNodeHandler.<PlayEnterBlendCutscene>d__29*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private string GetCutscenePath(CultivationDisplayNode node)
		{
			int num = 2;
			CultivationResolvedActionGroup actionGroup = default;
			IStoryDataProvider storyDataProvider = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = (((CultivationDisplayNodeHandler)(this)).GetIsSignBoard((CultivationDisplayNode)(node)) ? 1 : 0);
					break;
				case 1:
					return ((CultivationDisplayNodeHandler)(this)).GetSignBoardAnimStateCutscenePath((node.characterPosition));
				case 0:
					actionGroup = node.actionGroup;
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					if (storyDataProvider != null)
					{
						num = 3;
						break;
					}
					return string.Empty;
				case 3:
				{
					int num2 = ((IStoryDataProvider)(storyDataProvider)).GetStoryCharacterIdByIP((IPCharacterEnum)((int)((CultivationResolvedActionGroup)(actionGroup)).Id));
					return ((CultivationDisplayNodeHandler)(this)).GetVariantPath((CultivationResolvedActionGroup)(actionGroup), (ECultivationAnimVariant)((int)(node.pickedVariant = ((CultivationDisplayNodeHandler)(this)).PickVariant((CultivationDisplayNode)(node), (num2)))));
				}
				}
			}
		}

		private ECultivationAnimVariant PickVariant(CultivationDisplayNode node, int characterID)
		{
			int num = 6;
			CultivationResolvedActionGroup actionGroup = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					return (ECultivationAnimVariant)(1);
				case 8:
					num = (string.IsNullOrEmpty(((CultivationResolvedActionGroup)(actionGroup)).Show0) ? 3 : 0);
					continue;
				case 5:
					if (!((CultivationDisplayNodeHandler)(this)).HasPlayedAnim((ECultivationAnimState)(3), (characterID)))
					{
						num = 8;
						continue;
					}
					if (flag)
					{
						return (ECultivationAnimVariant)2;
					}
					num = 7;
					continue;
				case 3:
					return (ECultivationAnimVariant)(1);
				case 1:
					return (ECultivationAnimVariant)(4);
				case 2:
					return (ECultivationAnimVariant)(1);
				case 0:
					return (ECultivationAnimVariant)(0);
				case 4:
					return (ECultivationAnimVariant)(1);
				}
				actionGroup = node.actionGroup;
				flag = ((CultivationDisplayNodeHandler)(this)).HasPlayedAnim((ECultivationAnimState)(1), (characterID));
				switch (node.animState)
				{
				case ECultivationAnimState.InitialShow:
					num = 5;
					break;
				case ECultivationAnimState.Idle:
					if (!flag)
					{
						num = 2;
						break;
					}
					return (ECultivationAnimVariant)2;
				case ECultivationAnimState.CommonShow:
					if (!flag)
					{
						return (ECultivationAnimVariant)3;
					}
					num = 1;
					break;
				case ECultivationAnimState.ScheduleShow:
					return (ECultivationAnimVariant)5;
				default:
					num = 4;
					break;
				}
			}
		}

		private string GetVariantPath(CultivationResolvedActionGroup actionGroup, ECultivationAnimVariant variant)
		{
			int num;
			switch (variant)
			{
			case ECultivationAnimVariant.CommonShow2:
				num = 3;
				goto IL_0008;
			case ECultivationAnimVariant.Idle1:
				num = 1;
				goto IL_0008;
			case ECultivationAnimVariant.Idle2:
				num = 4;
				goto IL_0008;
			case ECultivationAnimVariant.Show0:
				num = 5;
				goto IL_0008;
			case ECultivationAnimVariant.CommonShow1:
				num = 2;
				goto IL_0008;
			case ECultivationAnimVariant.ScheduleShow:
				num = 0;
				goto IL_0008;
			default:
				{
					return string.Empty;
				}
				IL_0008:
				return num switch
				{
					0 => ((CultivationResolvedActionGroup)(actionGroup)).Scheduleshow, 
					4 => ((CultivationResolvedActionGroup)(actionGroup)).Idle2, 
					2 => ((CultivationResolvedActionGroup)(actionGroup)).Commonshow1, 
					3 => ((CultivationResolvedActionGroup)(actionGroup)).Commonshow2, 
					1 => ((CultivationResolvedActionGroup)(actionGroup)).Idle1, 
					_ => ((CultivationResolvedActionGroup)(actionGroup)).Show0, 
				};
			}
		}

		private void LoadCutscene(CultivationDisplayNode node, string path)
		{
						goto __obf_state_165_default;
			__obf_state_165_default:
				if ((UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene) != (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_165_0;
			__obf_state_165_2:
				Log.Error((string)(ZString.Format((string)("[CultivationDisplayNodeHandler] 角色站位 {0} 的 {1} cutscene 未预载: {2}"), (node.characterPosition), (ECultivationAnimState)((int)node.animState), (string)(path))));
				return;
			__obf_state_165_0:
				((CutsceneNodeBase)(node)).cutscene = (Cutscene)(DialogueUtil.InstantiateManagedCutscene((CutsceneNodeBase)(node), (string)(path)));
				if ((UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene) == (UnityEngine.Object)(null))
				{
					goto __obf_state_165_2;
				}
				return;


		}

		private void InitMainCutsceneInfo(CultivationDisplayNode node, bool activateCamera)
		{
			int num = 1;
			Cutscene cutscene2 = default;
			CCameraTransTrack cCameraTransTrack = default;
			CCultivationStandby cCultivationStandby = default;
			CSingleCameraTransClip cSingleCameraTransClip = default;
			Cutscene cutscene5 = default;
			Cutscene cutscene3 = default;
			int num4 = default;
			Cutscene cutscene9 = default;
			Cutscene cutscene11 = default;
			int num2 = default;
			DialogueActorGroup dialogueActorGroup = default;
			int num3 = default;
			GameObject gameObject = default;
			while (true)
			{
				Cutscene cutscene7;
				Cutscene cutscene6;
				Cutscene cutscene4;
				int num5;
				Cutscene cutscene8;
				Cutscene cutscene10;
				switch (num)
				{
				case 2:
					cutscene7 = cutscene2;
					cCameraTransTrack.CamTemplateID = ((CCultivationStandby)(cCultivationStandby)).TemplateID;
					cSingleCameraTransClip = ((CCameraTransTrack)(cCameraTransTrack)).FindFirstCameraTransClip();
					goto IL_01c1;
				case 0:
					cutscene7 = cutscene5;
					((Cutscene)(cutscene3)).defaultWrapMode = (Cutscene.WrapMode)(num4);
					cCultivationStandby = CultivationDisplayUtility.GetStandbyCfg();
					cCameraTransTrack = ((CutsceneGroup)(((Cutscene)(cutscene7)).directorGroup)).FindTrack((System.Type)(typeof(CCameraTransTrack))) as CCameraTransTrack;
					cSingleCameraTransClip = null;
					if ((UnityEngine.Object)(cCameraTransTrack) != (UnityEngine.Object)(null))
					{
						cutscene2 = cutscene7;
						num = 2;
						break;
					}
					goto IL_01c1;
				case 6:
					cutscene6 = cutscene9;
					cutscene4 = cutscene11;
					num5 = 0;
					goto IL_01a1;
				case 5:
					Log.Error((string)("[CultivationDisplayNodeHandler] InitMainCutsceneInfo: cutscene is null"));
					return;
				case 7:
					cutscene8 = ((CutsceneNodeBase)(node)).cutscene;
					cutscene8.sourceGraph = ((Node)(node)).graph;
					((CutsceneGroup)(((Cutscene)(cutscene8)).directorGroup)).isActive = ((activateCamera ? ((byte)1) : ((byte)0))) != 0;
					cutscene10 = cutscene8;
					if (!node.isPlayingBlendCutscene)
					{
						cutscene11 = cutscene10;
						cutscene9 = cutscene8;
						num = 4;
						break;
					}
					goto IL_0181;
				case 3:
					cutscene6 = cutscene9;
					cutscene4 = cutscene11;
					num5 = 1;
					goto IL_01a1;
				case 4:
					cutscene8 = cutscene9;
					cutscene10 = cutscene11;
					if (node.animState != ECultivationAnimState.Idle)
					{
						goto IL_0181;
					}
					cutscene11 = cutscene10;
					cutscene9 = cutscene8;
					num = 3;
					break;
				default:
					num = ((!(UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene) == (UnityEngine.Object)(null)) ? 7 : 5);
					break;
				case 8:
					{
						Cutscene cutscene = cutscene2;
						StoryComponent storyComponent = ((Entity)(((Node)(node)).ClientScene())).GetComponent<StoryComponent>();
						List<CutsceneGroup>.Enumerator enumerator = cutscene.groups.GetEnumerator();
						try
						{
							while (true)
							{
								num = 4;
								while (true)
								{
									switch (num)
									{
									case 8:
										if (num2 != -1)
										{
											num = 1;
											continue;
										}
										break;
									case 12:
										if (((CutsceneGroup)(dialogueActorGroup)).tracks.Count != 0)
										{
											num = 8;
											continue;
										}
										break;
									case 5:
										cSingleCameraTransClip.CamID = ((CCultivationStandby)(cCultivationStandby)).PlayerACamID;
										break;
									case 10:
										cSingleCameraTransClip.CamID = ((CCultivationStandby)(cCultivationStandby)).PlayerBCamID;
										break;
									case 0:
										((StoryComponent)(storyComponent)).SetCharacterGameObject((num2), (GameObject)(((CutsceneGroup)(dialogueActorGroup)).actor));
										if ((UnityEngine.Object)(cSingleCameraTransClip) != (UnityEngine.Object)(null))
										{
											num = 7;
											continue;
										}
										break;
									case 4:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 9;
										continue;
									case 3:
										cSingleCameraTransClip.CamID = ((CCultivationStandby)(cCultivationStandby)).PlayerDCamID;
										break;
									case 6:
										cSingleCameraTransClip.CamID = ((CCultivationStandby)(cCultivationStandby)).PlayerCCamID;
										break;
									case 7:
									{
										int slotID = dialogueActorGroup.SlotID;
										switch (slotID - ExprUtility.Xor((-2097817526), (-2097817525)))
										{
										case 0:
											num = 5;
											continue;
										case 3:
											num = 3;
											continue;
										case 1:
											num = 10;
											continue;
										case 2:
											num = 6;
											continue;
										}
										break;
									}
									case 11:
										num3 = ExprUtility.Subtract((dialogueActorGroup.SlotID), (1));
										num2 = ((StoryComponent)(storyComponent)).GetCharacterSlotIndexByPosition((num3));
										if (num3 == node.characterPosition)
										{
											num = 12;
											continue;
										}
										break;
									case 1:
										dialogueActorGroup.CharacterID = ((StoryComponent)(storyComponent)).GetCharacterID((num2));
										dialogueActorGroup.ShowSignBoardCharId = -1;
										((StoryComponent)(storyComponent)).SetOverrideCharacterID((num2), (-1));
										gameObject = DialogueUtil.GetObjectFromPool((((CultivationDisplayNodeHandler)(this)).GetShowCharacterID((DialogueActorGroup)(dialogueActorGroup), (num3))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)(0))) != 0);
										if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
										{
											num = 2;
											continue;
										}
										goto IL_0396;
									default:
										dialogueActorGroup = enumerator.Current as DialogueActorGroup;
										if ((object)dialogueActorGroup != null)
										{
											num = 11;
											continue;
										}
										break;
									case 2:
										{
											((CutsceneGroup)(dialogueActorGroup)).actor = (GameObject)(gameObject);
											((GameObject)(((CutsceneGroup)(dialogueActorGroup)).actor)).Active((((byte)(1))) != 0);
											goto IL_0396;
										}
										IL_0396:
										num = 0;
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
					IL_01a1:
					num4 = num5;
					cutscene3 = cutscene4;
					cutscene5 = cutscene6;
					num = 0;
					break;
					IL_01c1:
					cutscene2 = cutscene7;
					num = 8;
					break;
					IL_0181:
					cutscene11 = cutscene10;
					cutscene9 = cutscene8;
					num = 6;
					break;
				}
			}
		}

		private void InitSubCutsceneInfo(CultivationDisplayNode node)
		{
			int num = 3;
			Cutscene cutscene7 = default;
			Cutscene cutscene5 = default;
			Cutscene cutscene2 = default;
			Cutscene cutscene3 = default;
			int num2 = default;
			DialogueActorGroup dialogueActorGroup = default;
			int num3 = default;
			int num5 = default;
			int num4 = default;
			GameObject gameObject = default;
			while (true)
			{
				Cutscene cutscene9;
				Cutscene cutscene8;
				Cutscene cutscene4;
				Cutscene cutscene6;
				int num6;
				switch (num)
				{
				case 0:
					cutscene9 = ((CutsceneNodeBase)(node)).cutscene;
					cutscene8 = cutscene9;
					if (!node.isPlayingBlendCutscene)
					{
						cutscene7 = cutscene8;
						cutscene5 = cutscene9;
						num = 2;
						break;
					}
					goto IL_00dc;
				case 2:
					cutscene9 = cutscene5;
					cutscene8 = cutscene7;
					if (node.animState != ECultivationAnimState.Idle)
					{
						goto IL_00dc;
					}
					cutscene7 = cutscene8;
					cutscene5 = cutscene9;
					num = 5;
					break;
				case 1:
					Log.Error((string)("[CultivationDisplayNodeHandler] InitSubCutsceneInfo: cutscene is null"));
					return;
				default:
					num = ((UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene) == (UnityEngine.Object)(null) ? 1 : 0);
					break;
				case 4:
					cutscene4 = cutscene5;
					cutscene6 = cutscene7;
					num6 = 0;
					goto IL_00fc;
				case 5:
					cutscene4 = cutscene5;
					cutscene6 = cutscene7;
					num6 = 1;
					goto IL_00fc;
				case 6:
					{
						Cutscene cutscene = cutscene2;
						((Cutscene)(cutscene3)).defaultWrapMode = (Cutscene.WrapMode)(num2);
						StoryComponent storyComponent = ((Entity)(((Node)(node)).ClientScene())).GetComponent<StoryComponent>();
						((CutsceneGroup)(((Cutscene)(cutscene)).directorGroup)).isActive = (((byte)(0))) != 0;
						List<CutsceneGroup>.Enumerator enumerator = cutscene.groups.GetEnumerator();
						try
						{
							while (true)
							{
								num = 4;
								while (true)
								{
									switch (num)
									{
									default:
										dialogueActorGroup = enumerator.Current as DialogueActorGroup;
										if ((object)dialogueActorGroup != null)
										{
											num = 8;
											continue;
										}
										break;
									case 2:
										dialogueActorGroup.CharacterID = ((StoryComponent)(storyComponent)).GetCharacterID((num3));
										dialogueActorGroup.ShowSignBoardCharId = -1;
										((StoryComponent)(storyComponent)).SetOverrideCharacterID((num3), (-1));
										num5 = ((CultivationDisplayNodeHandler)(this)).GetShowCharacterID((DialogueActorGroup)(dialogueActorGroup), (num4));
										if (num5 > ExprUtility.Multiply((-1691519837), (0)))
										{
											num = 7;
											continue;
										}
										break;
									case 6:
										((CutsceneGroup)(dialogueActorGroup)).actor = (GameObject)(gameObject);
										goto IL_0335;
									case 7:
										gameObject = DialogueUtil.GetObjectFromPool((num5), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (1), (((byte)(0))) != 0);
										if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
										{
											num = 6;
											continue;
										}
										goto IL_0335;
									case 8:
										num4 = dialogueActorGroup.SlotID - (1);
										num3 = ((StoryComponent)(storyComponent)).GetCharacterSlotIndexByPosition((num4));
										if (num4 == node.characterPosition)
										{
											num = 3;
											continue;
										}
										break;
									case 4:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 1;
										continue;
									case 0:
										((StoryComponent)(storyComponent)).SetCharacterGameObject((num3), (GameObject)(((CutsceneGroup)(dialogueActorGroup)).actor));
										break;
									case 5:
										if (num3 != -1)
										{
											num = 2;
											continue;
										}
										break;
									case 3:
										{
											if (((CutsceneGroup)(dialogueActorGroup)).tracks.Count != 0)
											{
												num = 5;
												continue;
											}
											break;
										}
										IL_0335:
										num = 0;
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
					IL_00fc:
					num2 = num6;
					cutscene3 = cutscene6;
					cutscene2 = cutscene4;
					num = 6;
					break;
					IL_00dc:
					cutscene7 = cutscene8;
					cutscene5 = cutscene9;
					num = 4;
					break;
				}
			}
		}

		private int GetShowCharacterID(DialogueActorGroup dialogueActorGroup, int slotIndex)
		{
			int num = 3;
			cfg.Cultivation.EActionStage eActionStage = default;
			IStoryDataProvider storyDataProvider = default;
			CSignBoardCharacter cSignBoardCharacter = default;
			IPCharacterEnum iPCharacterEnum = default;
			cfg.Cultivation.EFormInTeam eFormInTeam = default;
			int characterID = default;
			SignBoardCharacterInfo current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					eActionStage = CultivationDisplayUtility.GetActionStage((cfg.Cultivation.EScheduleStageType)((int)((IStoryDataProvider)(storyDataProvider)).GetScheduleStage()));
					cSignBoardCharacter = ((TBSignBoardCharacterInfo)(((Tables)(CfgManager.tables)).TBSignBoardCharacterInfo)).GetOrDefault((IPCharacterEnum)((int)iPCharacterEnum));
					if (cSignBoardCharacter != null)
					{
						num = 0;
						break;
					}
					goto IL_0089;
				case 5:
					if (eFormInTeam == (cfg.Cultivation.EFormInTeam)2)
					{
						return -1;
					}
					num = 2;
					break;
				case 1:
					eFormInTeam = ((IStoryDataProvider)(storyDataProvider)).GetCharacterTeamStateByIP((IPCharacterEnum)((int)iPCharacterEnum));
					if (eFormInTeam == cfg.Cultivation.EFormInTeam.Normal)
					{
						return characterID;
					}
					num = 5;
					break;
				default:
					characterID = dialogueActorGroup.CharacterID;
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					if (storyDataProvider == null)
					{
						return characterID;
					}
					num = 6;
					break;
				case 6:
					iPCharacterEnum = ((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition((slotIndex));
					if (!((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((IPCharacterEnum)((int)iPCharacterEnum)))
					{
						return characterID;
					}
					num = 1;
					break;
				case 0:
					if (((CSignBoardCharacter)(cSignBoardCharacter)).SignBoardCharacterList.Count != 0)
					{
						num = 4;
						break;
					}
					goto IL_0089;
				case 4:
					{
						List<SignBoardCharacterInfo>.Enumerator enumerator = ((CSignBoardCharacter)(cSignBoardCharacter)).SignBoardCharacterList.GetEnumerator();
						try
						{
							while (true)
							{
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
										return characterID;
									case 0:
										dialogueActorGroup.ShowSignBoardCharId = ((SignBoardCharacterInfo)(current)).SignBoardChracterId;
										return ((SignBoardCharacterInfo)(current)).SignBoardChracterId;
									}
									current = enumerator.Current;
									if (((SignBoardCharacterInfo)(current)).ActionStage != eActionStage)
									{
										break;
									}
									num = 0;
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
					IL_0089:
					return -1;
				}
			}
		}

		private void InitGenernalCutsceneInfo(CultivationDisplayNode node)
		{
			int num = 0;
			CultivationInteractableTrigger cultivationInteractableTrigger = default;
			int num6 = default;
			Story story = default;
			CultivationInteractableTrigger cultivationInteractableTrigger3 = default;
			int characterID = default;
			DialogueActorGroup dialogueActorGroup = default;
			int num4 = default;
			bool flag = default;
			int num5 = default;
			bool value = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					Log.Error((string)("[CultivationDisplayNodeHandler] InitGenernalCutsceneInfo: cutscene is null"));
					return;
				default:
					num = ((UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene) == (UnityEngine.Object)(null) ? 1 : 2);
					break;
				case 2:
				{
					((CultivationDisplayNodeHandler)(this)).MatchCutsceneLengthToBodyAnim((CultivationDisplayNode)(node));
					((CutsceneNodeBase)(node)).cutscene.SkipDialogueSetCharacterSlots = (byte)(1) != 0;
					StoryComponent storyComponent = ((Entity)(((Node)(node)).ClientScene())).GetComponent<StoryComponent>();
					List<CutsceneGroup>.Enumerator enumerator = ((CutsceneNodeBase)(node)).cutscene.groups.GetEnumerator();
					try
					{
						while (true)
						{
							num = 11;
							while (true)
							{
								CultivationInteractableTrigger cultivationInteractableTrigger2;
								int num2;
								switch (num)
								{
								case 19:
								{
									CultivationInteractableTrigger cultivationInteractableTrigger4 = cultivationInteractableTrigger;
									((Behaviour)(cultivationInteractableTrigger4)).enabled = (((byte)(1))) != 0;
									cultivationInteractableTrigger4.index = num6;
									break;
								}
								case 18:
									story = ((Node)(node)).GraphAgent<Story>();
									num = ((story == null) ? 22 : 4);
									continue;
								case 9:
									if (node.animState != ECultivationAnimState.Idle)
									{
										num = 17;
										continue;
									}
									goto IL_0523;
								case 2:
									if (node.animState != (ECultivationAnimState)(1))
									{
										num = 9;
										continue;
									}
									goto IL_0523;
								case 14:
									if ((UnityEngine.Object)(cultivationInteractableTrigger3) != (UnityEngine.Object)(null))
									{
										num = 8;
										continue;
									}
									break;
								case 10:
									characterID = dialogueActorGroup.CharacterID;
									if (!node.isPlayingBlendCutscene)
									{
										num = 12;
										continue;
									}
									goto IL_04de;
								case 7:
									if (num4 != -1)
									{
										num = 10;
										continue;
									}
									break;
								case 13:
									if (!node.isPlayingBlendCutscene)
									{
										num = 18;
										continue;
									}
									break;
								case 21:
									cultivationInteractableTrigger2 = GameObjectExt.GetOrAddComponent<CultivationInteractableTrigger>((GameObject)(((CutsceneGroup)(dialogueActorGroup)).actor));
									goto IL_0546;
								case 17:
									flag = (byte)(1) != 0;
									num5 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_0523;
								case 1:
								{
									bool flag2 = ((CultivationDisplayNodeHandler)(this)).HasPlayedAnim((ECultivationAnimState)(1), (characterID));
									((CultivationDisplayNodeHandler)(this)).NotifyCharacterInteractStateChange((num5), (characterID), ((flag2 ? ((byte)1) : ((byte)0))) != 0, (CultivationDisplayNode)(node), (value));
									goto IL_04de;
								}
								case 5:
									if (((CutsceneGroup)(dialogueActorGroup)).tracks.Count != 0)
									{
										num = 7;
										continue;
									}
									break;
								case 15:
								{
									int num7 = num3;
									cultivationInteractableTrigger3 = ((GameObject)(((CutsceneGroup)(dialogueActorGroup)).actor)).GetComponent<CultivationInteractableTrigger>();
									num = ((num7 == 0) ? 3 : 14);
									continue;
								}
								case 12:
									value = ((CultivationDisplayNodeHandler)(this)).HasPlayedAnim((ECultivationAnimState)(3), (characterID));
									CultivationAnimPlaybackTracker.MarkPlayed((ECultivationAnimState)((int)node.animState), (characterID));
									CultivationAnimPlaybackTracker.MarkVariantPlayed((ECultivationAnimVariant)((int)node.pickedVariant), (characterID));
									CultivationAnimPlaybackTracker.SetLastVariant((ECultivationAnimVariant)((int)node.pickedVariant), (characterID));
									num5 = (int)node.animState;
									flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									num = ((node.animState != (ECultivationAnimState)3) ? 2 : 0);
									continue;
								default:
									dialogueActorGroup = enumerator.Current as DialogueActorGroup;
									if ((object)dialogueActorGroup != null)
									{
										num = 16;
										continue;
									}
									break;
								case 16:
									num6 = dialogueActorGroup.SlotID - (1);
									num4 = ((StoryComponent)(storyComponent)).GetCharacterSlotIndexByPosition((num6));
									if (num6 == node.characterPosition)
									{
										num = 5;
										continue;
									}
									break;
								case 0:
									num5 = -1;
									goto IL_0523;
								case 11:
									if (enumerator.MoveNext())
									{
										num = 6;
										continue;
									}
									return;
								case 3:
								{
									BoxCollider boxCollider = GameObjectExt.GetOrAddComponent<BoxCollider>((GameObject)(((CutsceneGroup)(dialogueActorGroup)).actor));
									((BoxCollider)(boxCollider)).center = (new Vector3(1913848805, 1908845755, 1913848805));
									((BoxCollider)(boxCollider)).size = (new Vector3(1671585825, -1492999995, 1671585825));
									if (!(UnityEngine.Object)(cultivationInteractableTrigger3) != (UnityEngine.Object)(null))
									{
										num = 21;
										continue;
									}
									cultivationInteractableTrigger2 = cultivationInteractableTrigger3;
									goto IL_0546;
								}
								case 8:
									((Behaviour)(cultivationInteractableTrigger3)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
									break;
								case 22:
									num2 = 0;
									goto IL_0538;
								case 20:
									if ((UnityEngine.Object)(((CutsceneGroup)(dialogueActorGroup)).actor))
									{
										num = 13;
										continue;
									}
									break;
								case 4:
									{
										num2 = (((Story)(story)).IsReviewing ? 1 : 0);
										goto IL_0538;
									}
									IL_0546:
									cultivationInteractableTrigger = cultivationInteractableTrigger2;
									num = 19;
									continue;
									IL_0538:
									num3 = num2;
									num = 15;
									continue;
									IL_0523:
									if (!flag)
									{
										num = 1;
										continue;
									}
									goto IL_04de;
									IL_04de:
									num = 20;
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
				}
			}
		}

		private void MatchCutsceneLengthToBodyAnim(CultivationDisplayNode node)
		{
			int num = 3;
			IStoryDataProvider storyDataProvider = default;
			CAnimBodyTransClip cAnimBodyTransClip = default;
			DialogueActorGroup dialogueActorGroup = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				case 1:
					if (node.animState == ECultivationAnimState.Idle)
					{
						return;
					}
					num = 5;
					break;
				case 2:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					if (storyDataProvider != null)
					{
						num = 4;
						break;
					}
					goto IL_00a1;
				case 4:
					if (CultivationUtil.GetActionStage((cfg.Cultivation.EScheduleStageType)((int)((IStoryDataProvider)(storyDataProvider)).GetScheduleStage())) == (cfg.Cultivation.EActionStage)2)
					{
						return;
					}
					goto IL_00a1;
				case 5:
					if (node.isPlayingBlendCutscene)
					{
						return;
					}
					num = 2;
					break;
				case 0:
					{
						float num2 = 338362722;
						List<CutsceneGroup>.Enumerator enumerator = ((CutsceneNodeBase)(node)).cutscene.groups.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01ad:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 2:
										cAnimBodyTransClip = ((CultivationDisplayNodeHandler)(this)).GetLastBodyTransClip((DialogueActorGroup)(dialogueActorGroup));
										if (!(UnityEngine.Object)(cAnimBodyTransClip) == (UnityEngine.Object)(null))
										{
											num = 0;
											continue;
										}
										break;
									case 0:
									{
										float val = ((CAnimBodyTransClip)(cAnimBodyTransClip)).MatchAnimLength();
										val = Math.Min(val, ((BaseDialogueActorActionClip<CAnimBodyTransParams>)(cAnimBodyTransClip)).GetCfg().animEndTime);
										float val2 = ((Slate.ActionClip)(cAnimBodyTransClip)).startTime + val;
										num2 = Math.Max(num2, val2);
										break;
									}
									default:
										dialogueActorGroup = enumerator.Current as DialogueActorGroup;
										if ((object)dialogueActorGroup != null)
										{
											num = 2;
											continue;
										}
										break;
									case 3:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_00eb;
									}
									goto IL_01ad;
									continue;
									end_IL_00eb:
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
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								if (!float.IsNegativeInfinity(num2))
								{
									break;
								}
								return;
							case 1:
								((Cutscene)(((CutsceneNodeBase)(node)).cutscene)).length = (num2 + 755033775);
								return;
							}
							num = 1;
						}
					}
					IL_00a1:
					num = 0;
					break;
				}
			}
		}

		private CAnimBodyTransClip GetLastBodyTransClip(DialogueActorGroup dialogueActorGroup)
		{
			int num = 3;
			CutsceneTrack cutsceneTrack = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((CutsceneTrack)(cutsceneTrack)).clips.Count == 0)
					{
						goto IL_0026;
					}
					num = 0;
					continue;
				case 2:
					if (((CutsceneTrack)(cutsceneTrack)).clips != null)
					{
						num = 1;
						continue;
					}
					goto IL_0026;
				case 0:
					{
						List<Slate.ActionClip> list = ((CutsceneTrack)(cutsceneTrack)).clips;
						return list[list.Count - ExprUtility.Xor((-2097817526), (-2097817525))] as CAnimBodyTransClip;
					}
					IL_0026:
					return null;
				}
				cutsceneTrack = ((CutsceneGroup)(dialogueActorGroup)).FindTrack((System.Type)(typeof(CAnimBodyTransTrack)));
				if (!(UnityEngine.Object)(cutsceneTrack) == (UnityEngine.Object)(null))
				{
					num = 2;
					continue;
				}
				return null;
			}
		}

		private CultivationResolvedActionGroup GetActionGroups(CultivationDisplayNode node)
		{
			int num = 2;
			IPCharacterEnum iPCharacterEnum = default;
			IStoryDataProvider storyDataProvider = default;
			CCultivationStandby cCultivationStandby = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					iPCharacterEnum = ((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition((node.characterPosition));
					if (!((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((IPCharacterEnum)((int)iPCharacterEnum)))
					{
						return null;
					}
					num = 0;
					continue;
				case 0:
					return CultivationDisplayUtility.GetActionCfgByIp((IPCharacterEnum)((int)iPCharacterEnum), (((CCultivationStandby)(cCultivationStandby)).TemplateID), (node.characterPosition + (1)));
				}
				cCultivationStandby = CultivationDisplayUtility.GetStandbyCfg();
				storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
				if (storyDataProvider != null)
				{
					num = 1;
					continue;
				}
				return null;
			}
		}

		private bool GetIsSignBoard(CultivationDisplayNode node)
		{
			int num = 3;
			IStoryDataProvider storyDataProvider = default;
			IPCharacterEnum iPCharacterEnum = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider == null) ? 2 : 1);
					break;
				case 5:
					num = ((((IStoryDataProvider)(storyDataProvider)).GetCharacterTeamStateByIP((IPCharacterEnum)((int)iPCharacterEnum)) != (cfg.Cultivation.EFormInTeam)(1)) ? 0 : 6);
					break;
				case 1:
					iPCharacterEnum = ((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition((node.characterPosition));
					num = ((!((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((IPCharacterEnum)((int)iPCharacterEnum))) ? 4 : 5);
					break;
				case 4:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 6:
					return (byte)(1) != 0;
				}
			}
		}

		private bool HasPlayedAnim(ECultivationAnimState animState, int characterID)
		{
			return CultivationAnimPlaybackTracker.HasPlayed((ECultivationAnimState)((int)animState), (characterID));
		}

		private void NotifyCharacterInteractStateChange(int animState, int characterID, bool isSpecialState, CultivationDisplayNode node, bool? playedInitialOverride = null)
		{
			int num = 4;
			Story story = default;
			int num2 = default;
			while (true)
			{
				bool flag;
				switch (num)
				{
				default:
					story = ((Node)(node)).GraphAgent<Story>();
					if (story != null)
					{
						num = 2;
						break;
					}
					goto IL_0066;
				case 1:
				{
					bool? flag2 = playedInitialOverride;
					if (!flag2.HasValue)
					{
						num = 3;
						break;
					}
					flag = flag2 == true;
					goto IL_0097;
				}
				case 2:
					if (((Story)(story)).IsReviewing)
					{
						return;
					}
					goto IL_0066;
				case 3:
					flag = ((CultivationDisplayNodeHandler)(this)).HasPlayedAnim((ECultivationAnimState)(3), (characterID));
					goto IL_0097;
				case 0:
					{
						bool playedInitial = (byte)num2 != 0;
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene scene = ((Node)(node)).ClientScene();
						Evt_UI_CultivationCharacterInteractStateChanged evt_UI_CultivationCharacterInteractStateChanged = new Evt_UI_CultivationCharacterInteractStateChanged
						{
							StoryCharacterID = characterID,
							AnimeState = animState,
							IsSpecial = isSpecialState,
							PlayedInitial = playedInitial
						};
						TraceRt.ViewEnter((472220022));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_UI_CultivationCharacterInteractStateChanged));
						TraceRt.ViewExit();
						return;
					}
					IL_0066:
					num = 1;
					break;
					IL_0097:
					num2 = (flag ? 1 : 0);
					num = 0;
					break;
				}
			}
		}

		public void OnCultivationInteractStopCutscene(CultivationDisplayNode node, Evt_CultivationInteract_StopCutscene evt)
		{
						goto __obf_state_166_default;
			__obf_state_166_0:
				((Cutscene)(((CutsceneNodeBase)(node)).cutscene)).ClearOnStopEvent();
				goto IL_005b;
			__obf_state_166_default:
				if (((CultivationDisplayNodeHandler)(this)).ShouldHandleCultivationInteract((CultivationDisplayNode)(node), (evt.CharacterPosition)))
				{
					goto __obf_state_166_3;
				}
				return;
			__obf_state_166_3:
				if ((UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene) != (UnityEngine.Object)(null))
				{
					goto __obf_state_166_0;
				}
				goto IL_005b;
			__obf_state_166_1:
				{
					((CultivationDisplayNodeHandler)(this)).OnNodeFinish((CultivationDisplayNode)(node), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			IL_005b:
				goto __obf_state_166_1;


		}

		public void OnCultivationInteractCallOutput(CultivationDisplayNode node, Evt_CultivationInteract_CallOutput evt)
		{
			int num = 1;
			FlowOutput flowOutput = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					FlowOutput flowOutput2 = flowOutput;
					Flow cachedFlow = node.cachedFlow;
					TraceRt.ViewEnter((201568972));
					((FlowOutput)(flowOutput2)).Call((cachedFlow));
					TraceRt.ViewExit();
					goto case 0;
				}
				case 0:
					num = 4;
					break;
				case 2:
				{
					FlowOutput interactOutput = node.interactOutput;
					if (interactOutput == null)
					{
						flowOutput = interactOutput;
						num = 0;
					}
					else
					{
						flowOutput = interactOutput;
						num = 3;
					}
					break;
				}
				default:
					if (!((CultivationDisplayNodeHandler)(this)).ShouldHandleCultivationInteract((CultivationDisplayNode)(node), (evt.CharacterPosition)))
					{
						return;
					}
					num = 2;
					break;
				case 4:
					((CultivationDisplayNodeHandler)(this)).UnRegisterEvents((CultivationDisplayNode)(node));
					return;
				}
			}
		}

		public void OnCultivationScheduleStopCutscene(CultivationDisplayNode node, Evt_CultivationSchedule_StopCutscene evt)
		{
						goto __obf_state_167_default;
			__obf_state_167_0:
				CultivationAnimPlaybackTracker.MarkPlayed((ECultivationAnimState)(1), (evt.StoryCharacterID));
				((CultivationDisplayNodeHandler)(this)).NotifyCharacterInteractStateChange((ExprUtility.Multiply((-1691519837), (0))), (evt.StoryCharacterID), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (CultivationDisplayNode)(node), (null));
				goto IL_0094;
			__obf_state_167_default:
				if (!((CultivationDisplayNodeHandler)(this)).ShouldHandleCultivationSchedule((CultivationDisplayNode)(node), (evt.CharacterPosition)))
				{
					return;
				}
				goto __obf_state_167_1;
			__obf_state_167_3:
				if ((UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene) != (UnityEngine.Object)(null))
				{
					goto __obf_state_167_2;
				}
				goto IL_0089;
			__obf_state_167_2:
				((Cutscene)(((CutsceneNodeBase)(node)).cutscene)).ClearOnStopEvent();
				goto IL_0089;
			__obf_state_167_1:
				if (node.animState == (ECultivationAnimState)(1))
				{
					goto __obf_state_167_0;
				}
				goto IL_0094;
			__obf_state_167_4:
				{
					((CultivationDisplayNodeHandler)(this)).OnNodeFinish((CultivationDisplayNode)(node), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			IL_0094:
				goto __obf_state_167_3;
			IL_0089:
				goto __obf_state_167_4;


		}

		public void OnCultivationScheduleCallOutput(CultivationDisplayNode node, Evt_CultivationSchedule_CallOutput evt)
		{
			int num = 2;
			FlowOutput flowOutput2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					FlowOutput scheduleOutput = node.scheduleOutput;
					if (scheduleOutput == null)
					{
						flowOutput2 = scheduleOutput;
						num = 1;
					}
					else
					{
						flowOutput2 = scheduleOutput;
						num = 0;
					}
					break;
				}
				default:
					if (!((CultivationDisplayNodeHandler)(this)).ShouldHandleCultivationSchedule((CultivationDisplayNode)(node), (evt.CharacterPosition)))
					{
						return;
					}
					num = 4;
					break;
				case 1:
					num = 3;
					break;
				case 0:
				{
					FlowOutput flowOutput = flowOutput2;
					Flow cachedFlow = node.cachedFlow;
					TraceRt.ViewEnter((172194849));
					((FlowOutput)(flowOutput)).Call((cachedFlow));
					TraceRt.ViewExit();
					goto case 1;
				}
				case 3:
					((CultivationDisplayNodeHandler)(this)).UnRegisterEvents((CultivationDisplayNode)(node));
					return;
				}
			}
		}

		private bool ShouldHandleCultivationInteract(CultivationDisplayNode node, int characterPosition)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 4:
					return node.isMainCutscene;
				default:
					num = ((characterPosition == -1) ? 4 : 1);
					break;
				case 1:
					num = ((characterPosition != node.characterPosition) ? 2 : 0);
					break;
				case 0:
					return (node.isMainCutscene ? 1 : 0) == 0;
				case 2:
					return node.isMainCutscene;
				}
			}
		}

		private bool ShouldHandleCultivationSchedule(CultivationDisplayNode node, int characterPosition)
		{
			int num = 0;
			int num2 = default;
			IStoryDataProvider storyDataProvider = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ((IStoryDataProvider)(storyDataProvider)).GetEditingCharacterPosition();
					if (node.animState != (ECultivationAnimState)2)
					{
						num = 3;
						break;
					}
					goto IL_008b;
				default:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider == null) ? 1 : 2);
					break;
				case 3:
					if (characterPosition == node.characterPosition)
					{
						num = 4;
						break;
					}
					goto IL_008b;
				case 1:
					return (byte)(0) != 0;
				case 4:
					return num2 == characterPosition;
				case 5:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_008b:
					num = 5;
					break;
				}
			}
		}

		public void OnSetCultivationInteractIdleState(CultivationDisplayNode node, Evt_SetCultivationInteractIdleState evt)
		{
						goto __obf_state_168_default;
			__obf_state_168_default:
				if (node.characterPosition == evt.CharacterPosition)
				{
					goto __obf_state_168_0;
				}
				return;
			__obf_state_168_0:
				if (evt.IsSpecial)
				{
					goto __obf_state_168_2;
				}
				return;
			__obf_state_168_2:
				CultivationAnimPlaybackTracker.MarkPlayed((ECultivationAnimState)(1), (evt.StoryCharacterID));
				((CultivationDisplayNodeHandler)(this)).NotifyCharacterInteractStateChange((1), (evt.StoryCharacterID), ((evt.IsSpecial ? ((byte)1) : ((byte)0))) != 0, (CultivationDisplayNode)(node), (null));
				return;


		}

		public void OnCultivationPlayBlendCutscene(CultivationDisplayNode node, Evt_CultivationPlayBlendCutscene evt)
		{
			int num = 3;
			EnterBlendHandoff enterBlendHandoff2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (node.characterPosition != evt.CharacterPosition)
					{
						return;
					}
					num = 8;
					break;
				case 6:
					if ((UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				case 1:
					if (string.IsNullOrEmpty(evt.BlendCutscenePath))
					{
						return;
					}
					num = 10;
					break;
				case 8:
					if (node.animState != ECultivationAnimState.Idle)
					{
						return;
					}
					num = 4;
					break;
				case 5:
					((CultivationDisplayNodeHandler.EnterBlendHandoff)(enterBlendHandoff2)).Dispose();
					goto case 7;
				default:
					if (evt.Playback != null)
					{
						return;
					}
					num = 2;
					break;
				case 7:
					num = 9;
					break;
				case 4:
					if (!((FlowNode)(node)).prepared)
					{
						return;
					}
					num = 0;
					break;
				case 0:
					if (node.isPlayingBlendCutscene)
					{
						return;
					}
					num = 6;
					break;
				case 10:
				{
					EnterBlendHandoff enterBlendHandoff = pendingEnterBlend;
					if (enterBlendHandoff == null)
					{
						enterBlendHandoff2 = enterBlendHandoff;
						num = 7;
					}
					else
					{
						enterBlendHandoff2 = enterBlendHandoff;
						num = 5;
					}
					break;
				}
				case 9:
					evt.Playback = ((CultivationDisplayNodeHandler)(this)).PlayEnterBlendCutscene((CultivationDisplayNode)(node), (string)(evt.BlendCutscenePath));
					return;
				}
			}
		}
	}
}
