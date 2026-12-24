namespace VGame.FunctionView
{
	public class PlayCutsceneNodeHandler : CutsceneNodeBaseHandler<PlayCutsceneNode>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<IDialogueStep> <>9__19_0;

			internal int <GatherStepActions>b__19_0(IDialogueStep s1, IDialogueStep s2)
			{
				return ((IDialogueStep)(s1)).GetStepStartTime().CompareTo(((IDialogueStep)(s2)).GetStepStartTime());
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass6_0
		{
			public Cutscene cutscene;

			public PlayCutsceneNodeHandler <>4__this;

			public PlayCutsceneNode flowNode;

			internal void <ExecAsync>b__0(Cutscene.StopMode stopMode)
			{
				Log.Info((string)(ZString.Format((string)("[Story][PlayCutsceneNodeHandler]Cutscene end, cutscene:{0}"), (string)(((UnityEngine.Object)(cutscene)).name))));
				((PlayCutsceneNodeHandler)(<>4__this)).OnCutsceneEnd((PlayCutsceneNode)(flowNode));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlayCutsceneNodeHandler <>4__this;

			public PlayCutsceneNode flowNode;

			private <>c__DisplayClass6_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlayCutsceneNodeHandler playCutsceneNodeHandler = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 15);
					ETTask<bool> eTTask = default;
					Cutscene cutscene3 = default;
					FlowNode flowNode = default;
					Cutscene cutscene = default;
					int keepLastFrame = default;
					BinderConnection binderConnection2 = default;
					object obj2 = default;
					while (true)
					{
						Cutscene cutscene2;
						object obj;
						Cutscene cutscene4;
						int num3;
						bool flag;
						switch (num2)
						{
						case 15:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00be;
						case 5:
							cutscene2 = cutscene3;
							if (!(flowNode is ICutToNodeBase))
							{
								cutscene3 = cutscene2;
								num2 = 9;
								continue;
							}
							goto IL_03ea;
						case 8:
							obj = null;
							goto IL_03c0;
						case 6:
							cutscene.KeepLastFrame = (byte)keepLastFrame != 0;
							goto IL_0251;
						default:
							<>8__1 = new <>c__DisplayClass6_0();
							<>8__1.<>4__this = <>4__this;
							<>8__1.flowNode = this.flowNode;
							NodeHandlerTools.OnNodeExecute_Skip((TriggerNode)(<>8__1.flowNode), (string)("ISkipableNode"));
							num2 = ((!((Cutscene)(((CutsceneNodeBase)(<>8__1.flowNode)).cutscene)).UsesStoryFlowSequencerRuntime()) ? 14 : 10);
							continue;
						case 4:
							obj = ((Connection)(binderConnection2)).targetNode;
							goto IL_03c0;
						case 9:
							cutscene4 = cutscene3;
							num3 = (<>8__1.flowNode.bIsA2C ? 1 : 0);
							goto IL_03f8;
						case 13:
							flag = (((ETTask<bool>)(eTTask)).GetResult() ? 1 : 0) == 0;
							goto IL_025d;
						case 12:
							cutscene4 = cutscene3;
							num3 = 1;
							goto IL_03f8;
						case 0:
							flowNode = (FlowNode)obj2;
							cutscene2 = ((CutsceneNodeBase)(<>8__1.flowNode)).cutscene;
							if (!(flowNode is Finish))
							{
								cutscene3 = cutscene2;
								num2 = 5;
								continue;
							}
							goto IL_03ea;
						case 2:
							eTTask = ((ETTask<bool>)(((Cutscene)(<>8__1.cutscene)).PlayAsync((1913848805), (Action<Cutscene.StopMode>)((Action<Cutscene.StopMode>)((Cutscene.StopMode stopMode) =>
							{
								Log.Info((string)(ZString.Format((string)("[Story][PlayCutsceneNodeHandler]Cutscene end, cutscene:{0}"), (string)(((UnityEngine.Object)(<>8__1.cutscene)).name))));
								((PlayCutsceneNodeHandler)(<>8__1.<>4__this)).OnCutsceneEnd((PlayCutsceneNode)(<>8__1.flowNode));
							}))))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00be;
						case 14:
						{
							FlowOutput output = <>8__1.flowNode.output;
							TraceRt.ViewEnter((ExprUtility.Xor((8765652), (259269775))));
							BinderConnection binderConnection = ((Port)(output)).GetFirstOutputConnection();
							TraceRt.ViewExit();
							if (binderConnection == null)
							{
								binderConnection2 = binderConnection;
								num2 = 8;
							}
							else
							{
								binderConnection2 = binderConnection;
								num2 = 4;
							}
							continue;
						}
						case 10:
							((CutsceneNodeBase)(<>8__1.flowNode)).cutscene.KeepLastFrame = (byte)(1) != 0;
							goto IL_0251;
						case 7:
							((CutsceneNodeBase)(<>8__1.flowNode)).cutscene.StoryCutsceneType = (EStoryCutsceneType)2;
							<>8__1.cutscene = ((CutsceneNodeBase)(<>8__1.flowNode)).cutscene;
							flag = (UnityEngine.Object)(<>8__1.cutscene) == (UnityEngine.Object)(null);
							if (!flag)
							{
								num2 = 2;
								continue;
							}
							goto IL_025d;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 11:
							{
								((PlayCutsceneNodeHandler)(playCutsceneNodeHandler)).BeginCharacterActorPerformances((Cutscene)(<>8__1.cutscene));
								<>8__1.cutscene.ChangedCharacterDict = ((CutsceneNodeBase)(<>8__1.flowNode)).ChangedCharacterDict;
								((Entity)(((Node)(<>8__1.flowNode)).ClientScene())).GetComponent<StoryComponent>();
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene clientScene = YIUIComponent.ClientScene;
								Evt_CloseFullScreenBlockUI evt_CloseFullScreenBlockUI = new Evt_CloseFullScreenBlockUI((EUILayer)(0));
								TraceRt.ViewEnter((146465751));
								((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CloseFullScreenBlockUI));
								TraceRt.ViewExit();
								break;
							}
							IL_0251:
							num2 = 7;
							continue;
							IL_03c0:
							obj2 = obj;
							num2 = 0;
							continue;
							IL_025d:
							if (flag)
							{
								break;
							}
							num2 = 11;
							continue;
							IL_00be:
							num2 = 13;
							continue;
							IL_03f8:
							keepLastFrame = num3;
							cutscene = cutscene4;
							num2 = 6;
							continue;
							IL_03ea:
							cutscene3 = cutscene2;
							num2 = 12;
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
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <Prepare>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PlayCutsceneNode node;

			public Flow flow;

			public PlayCutsceneNodeHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PlayCutsceneNodeHandler playCutsceneNodeHandler = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 10 : 15);
					ETTask eTTask = default;
					StoryScene storyScene = default;
					GameObject gameObject = default;
					while (true)
					{
						switch (num2)
						{
						case 19:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0140;
						case 18:
							((ETTask)(eTTask)).GetResult();
							((Entity)(((Node)(node)).ClientScene())).GetComponent<StoryComponent>();
							goto IL_00e2;
						case 7:
							((PlayCutsceneNode)(node)).LoadSceneReason = (string)(null);
							storyScene = ((TbStoryScene)(((Tables)(CfgManager.tables)).TbStoryScene)).GetOrDefault((node.sceneID));
							if (storyScene != null)
							{
								num2 = 14;
								continue;
							}
							goto IL_02a3;
						case 5:
							((PlayCutsceneNodeHandler)(playCutsceneNodeHandler)).GatherStepActions((PlayCutsceneNode)(node));
							goto IL_02d5;
						case 14:
							((PlayCutsceneNode)(node)).LoadSceneReason = (string)(DialogueUtil.GetSceneReason((ICutsceneNode)(node), (node.sceneID)));
							eTTask = ((ETTask)(LoadStorySceneUtil.LoadStoryScene((node.sceneID), (PlayCutsceneNode)(node), (StoryScene)(storyScene), (Cutscene)(null), (((byte)(1))) != 0, (string)(((PlayCutsceneNode)(node)).LoadSceneReason), (((byte)(0))) != 0, (ALoader)(null), (node.sceneGroupId)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0162;
						case 8:
						{
							GameObject gameObject2 = ((CutsceneNodeBase)(node)).sceneObj;
							if ((object)gameObject2 == null)
							{
								gameObject = gameObject2;
								num2 = 3;
							}
							else
							{
								gameObject = gameObject2;
								num2 = 1;
							}
							continue;
						}
						case 13:
							((CutsceneNodeBase)(node)).hasEnter = (((byte)(1))) != 0;
							((CutsceneNodeBase)(node)).callOutput = (((byte)(0))) != 0;
							node.cachedFlow = flow;
							((PlayCutsceneNodeHandler)(playCutsceneNodeHandler)).RegisterEvent((PlayCutsceneNode)(node));
							num2 = ((!((FlowNode)(node)).prepared) ? 16 : 11);
							continue;
						case 4:
							if (((FlowNode)(node)).isPreparing)
							{
								num2 = 17;
								continue;
							}
							goto IL_00e2;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							NodeHandlerTools.InstantiateCutscene((CutsceneNodeBase)(node), (Action<CutsceneNodeBase>)(new Action<CutsceneNodeBase>(playCutsceneNodeHandler.InitCutsceneCharacters)), (string)(null), (((byte)(0))) != 0);
							if ((UnityEngine.Object)(((CutsceneNodeBase)(node)).cutscene) != (UnityEngine.Object)(null))
							{
								num2 = 4;
								continue;
							}
							goto IL_02d5;
						case 15:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0162;
						case 1:
							((GameObject)(gameObject)).Active((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							goto case 3;
						case 17:
							eTTask = ((ETTask)(((Cutscene)(((CutsceneNodeBase)(node)).cutscene)).Prepare((((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_0140;
						case 9:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							num2 = 0;
							continue;
						case 16:
							((CutsceneNodeBase)(node)).hasEnter = (((byte)(1))) != 0;
							if (node.sceneID > 0)
							{
								num2 = 7;
								continue;
							}
							goto case 3;
						case 6:
							((ETTask)(eTTask)).GetResult();
							goto IL_02a3;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 13 : 19);
							continue;
						case 11:
							flag = (((FlowNode)(node)).isPreparing ? 1 : 0) == 0;
							break;
						case 12:
							{
								PlayCutsceneNode playCutsceneNode = node;
								int num3 = 1;
								TraceRt.ViewEnter((130293075));
								((FlowNode)(playCutsceneNode)).prepared = (((byte)num3)) != 0;
								TraceRt.ViewExit();
								flag = (((FlowNode)(node)).isPreparing ? 1 : 0) == 0;
								break;
							}
							IL_0162:
							num2 = 6;
							continue;
							IL_02d5:
							num2 = 12;
							continue;
							IL_0140:
							num2 = 18;
							continue;
							IL_02a3:
							num2 = 8;
							continue;
							IL_00e2:
							num2 = 5;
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

		public override void OnNodePreload(PlayCutsceneNode flowNode, List<string> lstRes)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((CutsceneNodeBaseHandler<PlayCutsceneNode>)(this)).OnNodePreload((PlayCutsceneNode)(flowNode), (List<string>)(lstRes));
					if (flowNode.sceneID > 0)
					{
						break;
					}
					return;
				case 0:
					((PlayCutsceneNodeHandler)(this)).GetSceneReskey((List<string>)(lstRes), (flowNode.sceneID), (flowNode.sceneGroupId));
					return;
				}
				num = 0;
			}
		}

		private void GetSceneReskey(List<string> lstRes, int sceneID, int sceneLightInfoId)
		{
			SceneLightData sceneLightData = default;
			StoryScene storyScene = default;
						goto __obf_state_253_default;
			__obf_state_253_3:
				if (!lstRes.Contains(((SceneLightData)(sceneLightData)).SceneLightmapData))
				{
					goto __obf_state_253_5;
				}
				goto IL_0110;
			__obf_state_253_7:
				if (!string.IsNullOrEmpty(((SceneLightData)(sceneLightData)).SceneWeatherData))
				{
					goto __obf_state_253_0;
				}
				return;
			__obf_state_253_0:
				if (!lstRes.Contains(((SceneLightData)(sceneLightData)).SceneWeatherData))
				{
					goto __obf_state_253_1;
				}
				return;
			__obf_state_253_1:
				lstRes.Add(((SceneLightData)(sceneLightData)).SceneWeatherData);
				return;
			__obf_state_253_5:
				lstRes.Add(((SceneLightData)(sceneLightData)).SceneLightmapData);
				goto IL_0110;
			__obf_state_253_default:
				storyScene = ((TbStoryScene)(((Tables)(CfgManager.tables)).TbStoryScene)).GetOrDefault((sceneID));
				if (storyScene == null)
				{
					return;
				}
				goto __obf_state_253_6;
			__obf_state_253_6:
				LoadStorySceneUtil.AddScenePrefabDependencies((CBasesScene)(storyScene), (List<string>)(lstRes));
				sceneLightData = LoadStorySceneUtil.GetSceneLightDataByInfoId((sceneID), (sceneLightInfoId));
				if (sceneLightData != null)
				{
					goto __obf_state_253_4;
				}
				return;
			__obf_state_253_4:
				{
					if (!string.IsNullOrEmpty(((SceneLightData)(sceneLightData)).SceneLightmapData))
					{
						goto __obf_state_253_3;
					}
					goto IL_0110;
				}
			IL_0110:
				goto __obf_state_253_7;


		}

		protected override void RegisterCustomPorts(PlayCutsceneNode flowNode)
		{
			int num = 9;
			int num2 = default;
			PlayCutsceneNode playCutsceneNode2 = default;
			PlayCutsceneNode playCutsceneNode = default;
			object obj = default;
			GameObject gameObject2 = default;
			while (true)
			{
				PlayCutsceneNode playCutsceneNode3;
				object obj2;
				switch (num)
				{
				case 6:
					flowNode.outSelectionDict = new Dictionary<int, FlowOutput>();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ee;
				case 8:
					playCutsceneNode3 = playCutsceneNode2;
					obj2 = null;
					goto IL_029a;
				case 5:
					((CutsceneNodeBase)(playCutsceneNode)).cutscene = (Cutscene)(obj);
					((PlayCutsceneNodeHandler)(this)).GatherCutsceneInfo((PlayCutsceneNode)(flowNode));
					goto IL_01fc;
				case 12:
				{
					TraceRt.ViewEnter((87614589));
					FlowOutput skipOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)("SkipOut"), (string)(""));
					TraceRt.ViewExit();
					flowNode.skipOutput = skipOutput;
					return;
				}
				case 7:
					num = (Threader.applicationIsPlaying ? 10 : 11);
					break;
				case 4:
					playCutsceneNode3 = playCutsceneNode2;
					obj2 = ((GameObject)(gameObject2)).GetComponent<Cutscene>();
					goto IL_029a;
				case 11:
				{
					GameObject gameObject = ((CutsceneNodeBase)(flowNode)).cutscenePrefab;
					if ((object)gameObject == null)
					{
						gameObject2 = gameObject;
						playCutsceneNode2 = flowNode;
						num = 8;
					}
					else
					{
						gameObject2 = gameObject;
						playCutsceneNode2 = flowNode;
						num = 4;
					}
					break;
				}
				case 13:
					if (num2 >= flowNode.choiceIds.Count)
					{
						goto IL_01fc;
					}
					num = 1;
					break;
				case 3:
					if (flowNode.canSkip)
					{
						num = 12;
						break;
					}
					return;
				case 10:
					if ((UnityEngine.Object)(((CutsceneNodeBase)(flowNode)).cutscene) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_01fc;
				case 2:
				{
					TraceRt.ViewEnter((ExprUtility.Xor((281076597), (182892055))));
					FlowOutput timeout = ((FlowNode)(flowNode)).AddFlowOutput((string)("超时"), (string)(""));
					TraceRt.ViewExit();
					flowNode.timeout = timeout;
					goto IL_0176;
				}
				default:
					if (flowNode.res != null)
					{
						num = 7;
						break;
					}
					goto IL_01fc;
				case 0:
					if (flowNode.canTimeout)
					{
						num = 2;
						break;
					}
					goto IL_0176;
				case 1:
					{
						Dictionary<int, FlowOutput> outSelectionDict = flowNode.outSelectionDict;
						int key = num2;
						string text = flowNode.choiceNames[num2];
						string text2 = flowNode.choiceIds[num2];
						TraceRt.ViewEnter((353955219));
						FlowOutput value = ((FlowNode)(flowNode)).AddFlowOutput((string)(text), (string)(text2));
						TraceRt.ViewExit();
						outSelectionDict.Add(key, value);
						num2 += 1;
						goto IL_00ee;
					}
					IL_00ee:
					num = 13;
					break;
					IL_0176:
					num = 3;
					break;
					IL_01fc:
					num = 0;
					break;
					IL_029a:
					obj = obj2;
					playCutsceneNode = playCutsceneNode3;
					num = 5;
					break;
				}
			}
		}

		private void RegisterEvent(PlayCutsceneNode flowNode)
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_DialogueSkip>)(new Action<Evt_DialogueSkip>(flowNode.OnDialogueSkip)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_PauseCutscene>)(new Action<Evt_PauseCutscene>(flowNode.OnPauseCutscene)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_ResumeCutscene>)(new Action<Evt_ResumeCutscene>(flowNode.OnResumeCutscene)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_DialogueSelectComplete>)(new Action<Evt_DialogueSelectComplete>(flowNode.OnDialogueSelectComplete)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_DialogueTimeout>)(new Action<Evt_DialogueTimeout>(flowNode.OnDialogueTimeout)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private void UnRegisterEvent(PlayCutsceneNode flowNode)
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_DialogueSkip>)(new Action<Evt_DialogueSkip>(flowNode.OnDialogueSkip)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_PauseCutscene>)(new Action<Evt_PauseCutscene>(flowNode.OnPauseCutscene)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_ResumeCutscene>)(new Action<Evt_ResumeCutscene>(flowNode.OnResumeCutscene)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_DialogueSelectComplete>)(new Action<Evt_DialogueSelectComplete>(flowNode.OnDialogueSelectComplete)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_DialogueTimeout>)(new Action<Evt_DialogueTimeout>(flowNode.OnDialogueTimeout)));
		}

		[AsyncStateMachine(typeof(<Prepare>d__5))]
		public unsafe override ETTask<bool> Prepare(Flow flow, PlayCutsceneNode node)
		{
			<Prepare>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayCutsceneNodeHandler.<Prepare>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__6))]
		protected unsafe override ETTask ExecAsync(Flow flow, PlayCutsceneNode flowNode)
		{
			<ExecAsync>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flowNode = flowNode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PlayCutsceneNodeHandler.<ExecAsync>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void InitCutsceneCharacters(CutsceneNodeBase node)
		{
			int num = 0;
			PlayCutsceneNode playCutsceneNode = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((PlayCutsceneNodeHandler)(this)).SetupCharacterActorGroupsForSequencer((Cutscene)(((CutsceneNodeBase)(playCutsceneNode)).cutscene));
					return;
				case 3:
					num = (((Cutscene)(((CutsceneNodeBase)(playCutsceneNode)).cutscene)).UsesStoryFlowSequencerRuntime() ? 2 : 1);
					continue;
				case 1:
					((PlayCutsceneNodeHandler)(this)).SetupCharacterActorGroupsLegacy((PlayCutsceneNode)(playCutsceneNode));
					return;
				}
				playCutsceneNode = node as PlayCutsceneNode;
				if (playCutsceneNode == null)
				{
					return;
				}
				num = 3;
			}
		}

		private void SetupCharacterActorGroupsLegacy(PlayCutsceneNode flowNode)
		{
			int num = 3;
			StorySceneManager storySceneManager2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!flowNode.bIsA2C)
					{
						return;
					}
					num = 0;
					break;
				case 2:
					Log.Info((string)("Generate StationTemplateManager In A Cutscene with Character Slot Action"));
					((StorySceneManager)(StationTemplateManager.instance)).readyTransCameraAToC = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					goto IL_001e;
				case 0:
					if ((UnityEngine.Object)(StationTemplateManager.instance))
					{
						num = 2;
						break;
					}
					goto IL_001e;
				case 1:
					{
						using (IEnumerator<CutsceneGroup> enumerator = ((Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene)).EnumerateGroupsIncludingSubCutscenes().GetEnumerator())
						{
							while (true)
							{
								IL_00f2:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_00c0;
									}
									CutsceneGroup current = enumerator.Current;
									((PlayCutsceneNodeHandler)(this)).SetupLegacyCharacterActorGroup((CutsceneGroup)(current), (Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene));
									goto IL_00f2;
									continue;
									end_IL_00c0:
									break;
								}
								break;
							}
						}
						num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								if ((UnityEngine.Object)(StationTemplateManager.instance) != (UnityEngine.Object)(null))
								{
									num = 1;
									break;
								}
								return;
							case 0:
								((StorySceneManager)(storySceneManager2)).ClearTemplates();
								return;
							case 3:
								return;
							case 1:
							{
								StorySceneManager storySceneManager = StationTemplateManager.instance;
								if ((object)storySceneManager == null)
								{
									storySceneManager2 = storySceneManager;
									num = 3;
								}
								else
								{
									storySceneManager2 = storySceneManager;
									num = 0;
								}
								break;
							}
							}
						}
					}
					IL_001e:
					num = 1;
					break;
				}
			}
		}

		private void SetupLegacyCharacterActorGroup(CutsceneGroup cutsceneGroup, Cutscene ownerCutscene)
		{
			int num = 8;
			CharacterActorGroup characterActorGroup = default;
			GameObject gameObject = default;
			CharacterActionTrack characterActionTrack2 = default;
			CharacterPlayAnimationClip characterPlayAnimationClip = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 4:
					((CharacterActorGroup)(characterActorGroup)).SetLocalActor((GameObject)(gameObject), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((CutsceneGroup)(characterActorGroup)).actor)).Active((((byte)(1))) != 0);
					goto IL_008b;
				case 5:
				{
					CharacterPlayAnimationClip characterPlayAnimationClip2 = ((CutsceneTrack)(characterActionTrack2)).FindClip<CharacterPlayAnimationClip>();
					if ((object)characterPlayAnimationClip2 == null)
					{
						characterPlayAnimationClip = characterPlayAnimationClip2;
						num = 2;
					}
					else
					{
						characterPlayAnimationClip = characterPlayAnimationClip2;
						num = 7;
					}
					break;
				}
				case 6:
					gameObject = DialogueUtil.GetObjectFromPool((characterActorGroup.CharacterID), (((byte)(1))) != 0, (1), (((byte)(0))) != 0);
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_008b;
				default:
					characterActorGroup = cutsceneGroup as CharacterActorGroup;
					if ((object)characterActorGroup != null)
					{
						num = 3;
						break;
					}
					return;
				case 1:
					return;
				case 0:
				{
					characterActorGroup.CacheCutsceneId = ownerCutscene.id;
					characterActorGroup.ReleaseLocalActorInstanceOverrideCallback = OnCharacterActorGroupReleaseLocalActorInstanceOverrideCallback;
					CharacterActionTrack characterActionTrack = ((CutsceneGroup)(characterActorGroup)).FindTrack<CharacterActionTrack>();
					if ((object)characterActionTrack == null)
					{
						characterActionTrack2 = characterActionTrack;
						num = 1;
					}
					else
					{
						characterActionTrack2 = characterActionTrack;
						num = 5;
					}
					break;
				}
				case 3:
					if (((CutsceneGroup)(cutsceneGroup)).isActive)
					{
						num = 6;
						break;
					}
					return;
				case 7:
					{
						((CharacterPlayAnimationClip)(characterPlayAnimationClip)).SetWillBlendOutNextCutscene((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return;
					}
					IL_008b:
					num = 0;
					break;
				}
			}
		}

		private void SetupCharacterActorGroupsForSequencer(Cutscene cutscene)
		{
			switch (0)
			{
			default:
			{
				using IEnumerator<CutsceneGroup> enumerator = ((Cutscene)(cutscene)).EnumerateGroupsIncludingSubCutscenes().GetEnumerator();
				CharacterActorGroup characterActorGroup = default;
				GameObject gameObject = default;
				CutsceneGroup current = default;
				while (true)
				{
					int num = 4;
					while (true)
					{
						switch (num)
						{
						case 4:
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 7;
							continue;
						case 5:
							((CharacterActorGroup)(characterActorGroup)).SetLocalActor((GameObject)(gameObject), (((byte)(0))) != 0);
							((GameObject)(((CutsceneGroup)(characterActorGroup)).actor)).Active((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							goto IL_0088;
						case 3:
							if (((CutsceneGroup)(current)).isActive)
							{
								num = 1;
								continue;
							}
							break;
						case 8:
							gameObject = DialogueUtil.GetObjectFromPool((characterActorGroup.CharacterID), (((byte)(1))) != 0, (1), (((byte)(0))) != 0);
							num = ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null) ? 5 : 2);
							continue;
						case 0:
							characterActorGroup.CacheCutsceneId = cutscene.id;
							characterActorGroup.ReleaseLocalActorInstanceOverrideCallback = OnCharacterActorGroupReleaseLocalActorInstanceOverrideCallback;
							break;
						default:
							current = enumerator.Current;
							characterActorGroup = current as CharacterActorGroup;
							if ((object)characterActorGroup != null)
							{
								num = 3;
								continue;
							}
							break;
						case 1:
							num = ((characterActorGroup.CharacterID <= ExprUtility.Multiply((-1691519837), (0))) ? 6 : 8);
							continue;
						case 6:
							((ETTask)(((CharacterHostActorGroup)(characterActorGroup)).Prepare())).Coroutine();
							goto IL_0088;
						case 2:
							{
								((ETTask)(((CharacterHostActorGroup)(characterActorGroup)).Prepare())).Coroutine();
								goto IL_0088;
							}
							IL_0088:
							num = 0;
							continue;
						}
						break;
					}
				}
			}
			}
		}

		private void BeginCharacterActorPerformances(Cutscene cutscene)
		{
			int num = 1;
			CutsceneGroup current = default;
			CharacterActorGroup characterActorGroup = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((Cutscene)(cutscene)).UsesStoryFlowSequencerRuntime())
					{
						return;
					}
					break;
				case 0:
				{
					bool flag = StoryFlowDialogueBootstrap.ReportActorStartupResetState((cutscene));
					using IEnumerator<CutsceneGroup> enumerator = ((Cutscene)(cutscene)).EnumerateGroupsIncludingSubCutscenes().GetEnumerator();
					while (true)
					{
						num = 6;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								characterActorGroup = current as CharacterActorGroup;
								if ((object)characterActorGroup != null)
								{
									num = 4;
									continue;
								}
								break;
							case 6:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
								continue;
							case 0:
								if (!(UnityEngine.Object)(((CutsceneGroup)(characterActorGroup)).actor) == (UnityEngine.Object)(null))
								{
									num = 3;
									continue;
								}
								break;
							case 5:
								if (!((CharacterActorGroup)(characterActorGroup)).IsSceneProp)
								{
									num = 0;
									continue;
								}
								break;
							case 1:
								if (characterActorGroup.CharacterID > ExprUtility.Multiply((-1691519837), (0)))
								{
									num = 5;
									continue;
								}
								break;
							case 4:
								if (((CutsceneGroup)(current)).isActive)
								{
									num = 1;
									continue;
								}
								break;
							case 3:
								StoryFlowDialogueBootstrap.BeginCharacterActorPerformance((GameObject)(((CutsceneGroup)(characterActorGroup)).actor), (characterActorGroup.CharacterID), (cutscene), ((flag ? ((byte)1) : ((byte)0))) != 0);
								break;
							}
							break;
						}
					}
				}
				}
				num = 0;
			}
		}

		private void OnCharacterActorGroupReleaseLocalActorInstanceOverrideCallback(CharacterActorGroup actorGroup)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(actorGroup))
					{
						break;
					}
					return;
				case 0:
					StoryFlowDialogueBootstrap.EndCharacterActorPerformance((GameObject)(((CutsceneGroup)(actorGroup)).actor), (actorGroup), (((byte)(0))) != 0);
					DialogueUtil.ReturnObjectToPool((actorGroup.CharacterID), (GameObject)(((CutsceneGroup)(actorGroup)).actor), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((CutsceneGroup)(actorGroup)).actor = (GameObject)(null);
					return;
				}
				num = 0;
			}
		}

		private void OnCutsceneEnd(PlayCutsceneNode flowNode)
		{
			int num = 4;
			object obj = default;
			BinderConnection binderConnection2 = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
				{
					int num2 = 0;
					TraceRt.ViewEnter((106121121));
					((FlowNode)(flowNode)).prepared = (((byte)num2)) != 0;
					TraceRt.ViewExit();
					((PlayCutsceneNodeHandler)(this)).UnRegisterEvent((PlayCutsceneNode)(flowNode));
					if (!((CutsceneNodeBase)(flowNode)).callOutput)
					{
						num = 0;
						continue;
					}
					return;
				}
				case 3:
				{
					FlowNode flowNode2 = (FlowNode)obj;
					((PlayCutsceneNodeHandler)(this)).OnNodeFinish((PlayCutsceneNode)(flowNode), (((byte)(0))) != 0, (FlowNode)(flowNode2));
					FlowOutput output2 = flowNode.output;
					Flow cachedFlow = flowNode.cachedFlow;
					TraceRt.ViewEnter((292437605));
					((FlowOutput)(output2)).Call((cachedFlow));
					TraceRt.ViewExit();
					return;
				}
				case 1:
					obj2 = null;
					break;
				case 2:
					obj2 = ((Connection)(binderConnection2)).targetNode;
					break;
				case 0:
				{
					((CutsceneNodeBase)(flowNode)).callOutput = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					FlowOutput output = flowNode.output;
					TraceRt.ViewEnter((227311358));
					BinderConnection binderConnection = ((Port)(output)).GetFirstOutputConnection();
					TraceRt.ViewExit();
					if (binderConnection == null)
					{
						binderConnection2 = binderConnection;
						num = 1;
					}
					else
					{
						binderConnection2 = binderConnection;
						num = 2;
					}
					continue;
				}
				}
				obj = obj2;
				num = 3;
			}
		}

		public override void OnGraphStoped(PlayCutsceneNode flowNode)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((CutsceneNodeBase)(flowNode)).hasEnter)
					{
						return;
					}
					break;
				case 1:
					((PlayCutsceneNodeHandler)(this)).OnNodeFinish((PlayCutsceneNode)(flowNode), (((byte)(1))) != 0, (FlowNode)(null));
					return;
				}
				num = 1;
			}
		}

		private void OnNodeFinish(PlayCutsceneNode flowNode, bool stopped = false, FlowNode nextNode = null)
		{
						goto __obf_state_254_default;
			__obf_state_254_2:
				((Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene)).OnPreDisabled();
				goto IL_005b;
			__obf_state_254_default:
				if ((UnityEngine.Object)(((CutsceneNodeBase)(flowNode)).cutscene) != (UnityEngine.Object)(null))
				{
					goto __obf_state_254_2;
				}
				goto IL_005b;
			__obf_state_254_0:
				{
					int num2 = 0;
					TraceRt.ViewEnter((ExprUtility.Multiply((973947375), (1613036875))));
					((FlowNode)(flowNode)).prepared = (((byte)num2)) != 0;
					TraceRt.ViewExit();
					DialogueUtil.SetCutscenePreExecutionCallback((Action<Scene, ICutsceneNode, bool, ICutsceneNode>)(new Action<Scene, ICutsceneNode, bool, ICutsceneNode>(OnCutscenePreExecute)), (Scene)(((Node)(flowNode)).ClientScene()), (ICutsceneNode)(flowNode), (((byte)(1))) != 0);
					return;
				}
			IL_005b:
				goto __obf_state_254_0;


		}

		public override void OnNodeSkiped(PlayCutsceneNode flowNode, TriggerNode nextNode = null)
		{
			if (flowNode == null)
			{
				return;
			}
						goto __obf_state_255_default;
			__obf_state_255_default:
				if ((UnityEngine.Object)(((CutsceneNodeBase)(flowNode)).cutscene) != (UnityEngine.Object)(null))
				{
					goto __obf_state_255_0;
				}
				goto IL_004c;
			__obf_state_255_0:
				((Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene)).Pause();
				goto IL_004c;
			__obf_state_255_1:
				{
					((PlayCutsceneNodeHandler)(this)).OnNodeFinish((PlayCutsceneNode)(flowNode), (((byte)(0))) != 0, (FlowNode)(nextNode));
					((StoryFlowAnimCore)(StoryFlowSys.MonoSingleton<StoryFlowAnimCore>.instance)).Speed = (1908845755);
					((CutsceneNodeBase)(flowNode)).callOutput = (((byte)(1))) != 0;
					return;
				}
			IL_004c:
				goto __obf_state_255_1;


		}

		private void OnCutscenePreExecute(Scene sceneCache, ICutsceneNode unloadNode, bool bUnloadScene, ICutsceneNode curNode = null)
		{
			int num = 2;
			int num2 = default;
			ILoadSceneNode loadSceneNode = default;
			int num4 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 3:
					num2 = ((ILoadSceneNode)(loadSceneNode)).LoadSceneID;
					goto IL_0087;
				case 1:
					bUnloadScene = (byte)num4 != 0;
					num2 = -1;
					loadSceneNode = unloadNode as ILoadSceneNode;
					if (loadSceneNode != null)
					{
						num = 3;
						break;
					}
					goto IL_0087;
				default:
					if (!((ICutsceneNode)(unloadNode)).hasEnter)
					{
						return;
					}
					num = ((!bUnloadScene) ? 4 : 0);
					break;
				case 4:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00c1;
				case 0:
					num3 = (((DialogueUtil.JudgeNodeSceneReasonIsSame((ICutsceneNode)(unloadNode), (ICutsceneNode)(curNode)) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_00c1;
				case 5:
					{
						DialogueUtil.UnloadCutsceneNode((Scene)(sceneCache), (ICutsceneNode)(unloadNode), ((bUnloadScene ? ((byte)1) : ((byte)0))) != 0, (((byte)(1))) != 0, (num2));
						((ICutsceneNode)(unloadNode)).hasEnter = (((byte)(0))) != 0;
						return;
					}
					IL_00c1:
					num4 = num3;
					num = 1;
					break;
					IL_0087:
					num = 5;
					break;
				}
			}
		}

		private void GatherCutsceneInfo(PlayCutsceneNode flowNode)
		{
			int num = 11;
			DialogueText dialogueText = default;
			int num2 = default;
			Dictionary<int, FlowOutput> dictionary = default;
			IDialogueChoiceStep dialogueChoiceStep = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((DialogueText)(dialogueText)).UI != (UIType)(1))
					{
						return;
					}
					num = 9;
					break;
				case 10:
				{
					string text = ZString.Format((string)("Opt-{0}[{1}]"), (((DialogueText)(dialogueText)).GroupID), (num2));
					flowNode.choiceIds.Add(text);
					flowNode.choiceNames.Add(((CDialogueChoice)(((DialogueText)(dialogueText)).Choices[num2])).ChoiceContent);
					Dictionary<int, FlowOutput> outSelectionDict = flowNode.outSelectionDict;
					int key = num2;
					string text2 = ((CDialogueChoice)(((DialogueText)(dialogueText)).Choices[num2])).ChoiceContent;
					TraceRt.ViewEnter((4192691));
					FlowOutput value = ((FlowNode)(flowNode)).AddFlowOutput((string)(text2), (string)(text));
					TraceRt.ViewExit();
					outSelectionDict.Add(key, value);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0128;
				}
				case 1:
					flowNode.choiceIds.Clear();
					flowNode.choiceNames.Clear();
					if (!(UnityEngine.Object)(((CutsceneNodeBase)(flowNode)).cutscene) == (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					return;
				case 12:
					((PlayCutsceneNodeHandler)(this)).GatherStepActions((PlayCutsceneNode)(flowNode));
					if (flowNode.stepActions.Count <= 0)
					{
						return;
					}
					num = 0;
					break;
				case 2:
					num = 1;
					break;
				default:
				{
					Dictionary<int, FlowOutput> outSelectionDict2 = flowNode.outSelectionDict;
					if (outSelectionDict2 == null)
					{
						dictionary = outSelectionDict2;
						num = 2;
					}
					else
					{
						dictionary = outSelectionDict2;
						num = 6;
					}
					break;
				}
				case 0:
					dialogueChoiceStep = ((PlayCutsceneNodeHandler)(this)).FindLastChoiceAction((PlayCutsceneNode)(flowNode));
					num = ((dialogueChoiceStep != null) ? 7 : 5);
					break;
				case 5:
					flowNode.stopType = (EDialogueStopType)(0);
					return;
				case 9:
					flowNode.outSelectionDict = new Dictionary<int, FlowOutput>();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0128;
				case 7:
					flowNode.stopType = (EDialogueStopType)2;
					dialogueText = ((IDialogueChoiceStep)(dialogueChoiceStep)).GetChoiceDialogueCfg();
					if (dialogueText != null)
					{
						num = 4;
						break;
					}
					return;
				case 6:
					dictionary.Clear();
					goto case 2;
				case 8:
					num = ((num2 >= ((DialogueText)(dialogueText)).Choices.Count) ? 3 : 10);
					break;
				case 3:
					{
						flowNode.canTimeout = ((DialogueText)(dialogueText)).Time > 0;
						return;
					}
					IL_0128:
					num = 8;
					break;
				}
			}
		}

		private void GatherStepActions(PlayCutsceneNode flowNode)
		{
			int num = 0;
			IDialogueStep dialogueStep = default;
			List<IDialogueStep> list = default;
			Comparison<IDialogueStep> comparison = default;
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
							{
								if (!enumerator.MoveNext())
								{
									break;
								}
								switch (0)
								{
								}
								List<CutsceneTrack>.Enumerator enumerator2 = ((CutsceneGroup)(enumerator.Current)).tracks.GetEnumerator();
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
													IL_00fc:
													num = 1;
													while (true)
													{
														switch (num)
														{
														case 0:
															flowNode.stepActions.Add(dialogueStep);
															break;
														case 1:
															if (!enumerator3.MoveNext())
															{
																goto end_IL_00e7;
															}
															num = 2;
															continue;
														default:
															dialogueStep = enumerator3.Current as IDialogueStep;
															if (dialogueStep != null)
															{
																num = 0;
																continue;
															}
															break;
														}
														goto IL_00fc;
														continue;
														end_IL_00e7:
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
						List<IDialogueStep> list2;
						Comparison<IDialogueStep> comparison2;
						switch (num)
						{
						case 2:
							list2 = list;
							comparison2 = (<>c.<>9__19_0 = (IDialogueStep s1, IDialogueStep s2) => ((IDialogueStep)(s1)).GetStepStartTime().CompareTo(((IDialogueStep)(s2)).GetStepStartTime()));
							break;
						default:
							list2 = flowNode.stepActions;
							comparison2 = <>c.<>9__19_0;
							if (comparison2 == null)
							{
								comparison = comparison2;
								list = list2;
								num = 2;
								continue;
							}
							break;
						case 0:
							list.Sort(comparison);
							return;
						}
						comparison = comparison2;
						list = list2;
						num = 0;
					}
				}
				}
				num = 1;
			}
		}

		private IDialogueChoiceStep FindLastChoiceAction(PlayCutsceneNode flowNode)
		{
			int num = 4;
			int num2 = default;
			IDialogueChoiceStep dialogueChoiceStep = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 >= 0)
					{
						num = 2;
						continue;
					}
					return null;
				case 2:
					dialogueChoiceStep = flowNode.stepActions[num2] as IDialogueChoiceStep;
					if (dialogueChoiceStep != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					if (((IDialogueChoiceStep)(dialogueChoiceStep)).HasChoice)
					{
						return dialogueChoiceStep;
					}
					break;
				default:
					num2 = ExprUtility.Subtract((flowNode.stepActions.Count), (1));
					goto IL_004c;
				case 0:
					{
						num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_004c;
					}
					IL_004c:
					num = 3;
					continue;
				}
				num = 0;
			}
		}

		private void CallOutput(PlayCutsceneNode flowNode)
		{
			int num = 4;
			BinderConnection binderConnection = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					obj2 = ((Connection)(binderConnection)).targetNode;
					goto IL_00c2;
				case 2:
				{
					FlowOutput output2 = flowNode.output;
					TraceRt.ViewEnter((481986363));
					BinderConnection binderConnection2 = ((Port)(output2)).GetFirstOutputConnection();
					TraceRt.ViewExit();
					if (binderConnection2 == null)
					{
						binderConnection = binderConnection2;
						num = 0;
					}
					else
					{
						binderConnection = binderConnection2;
						num = 3;
					}
					break;
				}
				default:
					if (!((CutsceneNodeBase)(flowNode)).callOutput)
					{
						num = 1;
						break;
					}
					return;
				case 0:
					obj2 = null;
					goto IL_00c2;
				case 1:
					if (((FlowNode)(flowNode)).isPreparing)
					{
						return;
					}
					num = 2;
					break;
				case 5:
					{
						FlowNode flowNode2 = (FlowNode)obj;
						((PlayCutsceneNodeHandler)(this)).OnNodeFinish((PlayCutsceneNode)(flowNode), (((byte)(0))) != 0, (FlowNode)(flowNode2));
						((CutsceneNodeBase)(flowNode)).callOutput = (((byte)(1))) != 0;
						FlowOutput output = flowNode.output;
						Flow cachedFlow = flowNode.cachedFlow;
						TraceRt.ViewEnter((91444459));
						((FlowOutput)(output)).Call((cachedFlow));
						TraceRt.ViewExit();
						return;
					}
					IL_00c2:
					obj = obj2;
					num = 5;
					break;
				}
			}
		}

		public void NextAction(PlayCutsceneNode flowNode, System.Type stepType, int stepConfigID, int selectIdx)
		{
			int num = 6;
			int num2 = default;
			int num4 = default;
			object obj2 = default;
			BinderConnection binderConnection2 = default;
			while (true)
			{
				bool flag;
				int num3;
				object obj;
				switch (num)
				{
				case 14:
					flag = (byte)(0) != 0;
					num = ((stepType == typeof(PlayPhoneAction)) ? 1 : 18);
					continue;
				case 17:
					num2 += 1;
					goto IL_01dd;
				case 3:
					flag = (byte)num4 != 0;
					goto IL_00a4;
				case 11:
				{
					((Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene)).ClearPausePoints();
					IDialogueStep dialogueStep = flowNode.stepActions[ExprUtility.Add((num2), (1))];
					((ETTask)(((Cutscene)(((CutsceneNodeBase)(flowNode)).cutscene)).ResumeAndSeekAsync((((IDialogueStep)(dialogueStep)).GetStepStartTime())))).Coroutine();
					goto IL_0115;
				}
				case 7:
				{
					FlowNode flowNode2 = (FlowNode)obj2;
					((PlayCutsceneNodeHandler)(this)).OnNodeFinish((PlayCutsceneNode)(flowNode), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (FlowNode)(flowNode2));
					FlowOutput flowOutput2 = flowNode.outSelectionDict[selectIdx];
					Flow cachedFlow = flowNode.cachedFlow;
					TraceRt.ViewEnter((ExprUtility.Xor((-2038511086), (-2059931781))));
					((FlowOutput)(flowOutput2)).Call((cachedFlow));
					TraceRt.ViewExit();
					((Story)(((Node)(flowNode)).GraphAgent<Story>())).OssReportData.SelectOption.Add(selectIdx);
					Log.Info((string)(ZString.Format((string)("[Story][OssReport]埋点数据记录 剧情选项. 选项Index:{0}"), (selectIdx))));
					goto IL_0115;
				}
				default:
					if (flowNode.stepActions == null)
					{
						return;
					}
					num = 15;
					continue;
				case 9:
					((PlayCutsceneNodeHandler)(this)).CallOutput((PlayCutsceneNode)(flowNode));
					goto IL_0115;
				case 18:
					flag = stepType == flowNode.stepActions[num2].GetType();
					goto IL_00a4;
				case 16:
					num3 = ((flowNode.stepActions[num2].GetType() == typeof(PlayCallPhoneAction)) ? 1 : 0);
					goto IL_0416;
				case 10:
					num = ((num2 != ExprUtility.Subtract((flowNode.stepActions.Count), (1))) ? 11 : 13);
					continue;
				case 4:
					if (num2 < flowNode.stepActions.Count)
					{
						num = 14;
						continue;
					}
					return;
				case 8:
					if (stepConfigID == ((IDialogueStep)(flowNode.stepActions[num2])).GetStepCfgID())
					{
						num = 10;
						continue;
					}
					goto IL_0115;
				case 12:
					obj = ((Connection)(binderConnection2)).targetNode;
					break;
				case 13:
				{
					FlowNode flowNode2 = null;
					num = ((selectIdx < 0) ? 9 : 2);
					continue;
				}
				case 0:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0416;
				case 15:
					Log.LogInfo((string)("next action stepActions={0} stepType={1} stepConfigID={2} selectIdx={3} "), (flowNode.stepActions.Count), (System.Type)(stepType), (stepConfigID), (selectIdx));
					num2 = 0;
					goto IL_01dd;
				case 2:
				{
					Log.LogInfo((string)("exec flowNode.outSelectionDict[{0}]"), (selectIdx));
					FlowOutput flowOutput = flowNode.outSelectionDict[selectIdx];
					TraceRt.ViewEnter((208460090));
					BinderConnection binderConnection = ((Port)(flowOutput)).GetFirstOutputConnection();
					TraceRt.ViewExit();
					if (binderConnection == null)
					{
						binderConnection2 = binderConnection;
						num = 5;
					}
					else
					{
						binderConnection2 = binderConnection;
						num = 12;
					}
					continue;
				}
				case 1:
					num = ((!(flowNode.stepActions[num2].GetType() == typeof(PlayPhoneAction))) ? 16 : 0);
					continue;
				case 5:
					{
						obj = null;
						break;
					}
					IL_01dd:
					num = 4;
					continue;
					IL_00a4:
					if (flag)
					{
						num = 8;
						continue;
					}
					goto IL_0115;
					IL_0115:
					num = 17;
					continue;
					IL_0416:
					num4 = num3;
					num = 3;
					continue;
				}
				obj2 = obj;
				num = 7;
			}
		}

		public void Timeout(PlayCutsceneNode flowNode, Evt_DialogueTimeout evtDialogueTimeout)
		{
			int num = 0;
			BinderConnection binderConnection2 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
					if (flowNode.timeout == null)
					{
						return;
					}
					num = 4;
					break;
				case 3:
				{
					TraceRt.ViewEnter((223617420));
					string text = ((Node)(flowNode)).name;
					TraceRt.ViewExit();
					Log.Error((string)(ZString.Format((string)("Timeout connection is null, please check. Cur node:{0}"), (string)(text))));
					return;
				}
				case 2:
					obj2 = ((Connection)(binderConnection2)).targetNode;
					goto IL_00ea;
				case 4:
				{
					FlowOutput timeout2 = flowNode.timeout;
					TraceRt.ViewEnter((78848161));
					BinderConnection binderConnection = ((Port)(timeout2)).GetFirstOutputConnection();
					TraceRt.ViewExit();
					binderConnection2 = binderConnection;
					if (binderConnection2 != null)
					{
						if (binderConnection2 != null)
						{
							num = 2;
							break;
						}
						obj2 = null;
						goto IL_00ea;
					}
					num = 3;
					break;
				}
				case 1:
					{
						FlowNode flowNode2 = (FlowNode)obj;
						((PlayCutsceneNodeHandler)(this)).OnNodeFinish((PlayCutsceneNode)(flowNode), (((byte)(0))) != 0, (FlowNode)(flowNode2));
						FlowOutput timeout = flowNode.timeout;
						Flow cachedFlow = flowNode.cachedFlow;
						TraceRt.ViewEnter((ExprUtility.Add((-1916072896), (-2049469497))));
						((FlowOutput)(timeout)).Call((cachedFlow));
						TraceRt.ViewExit();
						return;
					}
					IL_00ea:
					obj = obj2;
					num = 1;
					break;
				}
			}
		}
	}
}
