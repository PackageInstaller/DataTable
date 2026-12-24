namespace VGame.FunctionView
{
	public class LoadSceneNodeHandler : CutsceneNodeBaseHandler<LoadSceneNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LoadSceneNode flowNode;

			public Flow flow;

			private unsafe void MoveNext()
			{
				try
				{
					int num = 0;
					GameObject gameObject = default;
					while (true)
					{
						switch (num)
						{
						case 3:
							num = 2;
							continue;
						default:
						{
							GameObject gameObject2 = ((CutsceneNodeBase)(flowNode)).sceneObj;
							if ((object)gameObject2 == null)
							{
								gameObject = gameObject2;
								num = 3;
							}
							else
							{
								gameObject = gameObject2;
								num = 1;
							}
							continue;
						}
						case 1:
							((GameObject)(gameObject)).Active((((byte)(1))) != 0);
							goto case 3;
						case 2:
						{
							FlowOutput output = flowNode.output;
							Flow flow = this.flow;
							TraceRt.ViewEnter((147281458));
							((FlowOutput)(output)).Call((flow));
							TraceRt.ViewExit();
							break;
						}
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
		private struct <Prepare>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public LoadSceneNode node;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 11 : 7);
					int num4 = default;
					string value = default;
					CBasesScene cBasesScene = default;
					ETTask eTTask = default;
					StoryScene storyScene = default;
					string text2 = default;
					Story story = default;
					while (true)
					{
						switch (num2)
						{
						case 12:
							num4 = ((LoadSceneNode)(node)).LoadSceneID;
							value = null;
							cBasesScene = ((TbScene)(((Tables)(CfgManager.tables)).TbScene)).GetOrDefault((num4));
							if (cBasesScene != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_0172;
						case 3:
							value = ((CBasesScene)(cBasesScene)).SceneReskey;
							goto IL_0172;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0367;
						case 9:
						{
							int num5 = LoadSceneNodeHandler.ResolveLightInfoId((LoadSceneNode)(node));
							eTTask = ((ETTask)(LoadStorySceneUtil.LoadStoryScene((num4), (LoadSceneNode)(node), (StoryScene)(storyScene), (Cutscene)(null), (((byte)(1))) != 0, (string)(((LoadSceneNode)(node)).LoadSceneReason), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ALoader)(null), (num5)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_0367;
						}
						default:
							num2 = (((FlowNode)(node)).prepared ? 6 : 12);
							continue;
						case 10:
							text2 += ((Story)(story)).StoryId;
							goto IL_01c1;
						case 0:
							text2 += num4;
							((LoadSceneNode)(node)).LoadSceneReason = (string)(text2);
							((CutsceneNodeBase)(node)).hasEnter = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
							storyScene = null;
							if (cBasesScene is StoryScene)
							{
								num2 = 1;
								continue;
							}
							goto IL_0241;
						case 13:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 4:
						{
							((ETTask)(eTTask)).GetResult();
							LoadSceneNode loadSceneNode2 = node;
							int num3 = 1;
							TraceRt.ViewEnter((109788709));
							((FlowNode)(loadSceneNode2)).prepared = (((byte)num3)) != 0;
							TraceRt.ViewExit();
							goto IL_0229;
						}
						case 1:
							storyScene = cBasesScene as StoryScene;
							goto IL_0241;
						case 2:
						{
							LoadSceneNode loadSceneNode = node;
							TraceRt.ViewEnter((109787073));
							string text = ((Node)(loadSceneNode)).name;
							TraceRt.ViewExit();
							text2 = text;
							story = ((Node)(node)).GraphAgent<Story>();
							if (story != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_01c1;
						}
						case 5:
							if (!string.IsNullOrEmpty(value))
							{
								num2 = 2;
								continue;
							}
							goto IL_0229;
						case 8:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_0172:
							num2 = 5;
							continue;
							IL_0229:
							num2 = 8;
							continue;
							IL_0367:
							num2 = 4;
							continue;
							IL_0241:
							num2 = 9;
							continue;
							IL_01c1:
							num2 = 0;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		public override void OnNodePreload(LoadSceneNode flowNode, List<string> lstRes)
		{
			int num2 = default;
			SceneLightData sceneLightData = default;
						goto __obf_state_231_default;
			__obf_state_231_default:
				((CutsceneNodeBaseHandler<LoadSceneNode>)(this)).OnNodePreload((LoadSceneNode)(flowNode), (List<string>)(lstRes));
				num2 = ((LoadSceneNode)(flowNode)).LoadSceneID;
				if (num2 > 0)
				{
					goto __obf_state_231_2;
				}
				return;
			__obf_state_231_7:
				if (!lstRes.Contains(((SceneLightData)(sceneLightData)).SceneWeatherData))
				{
					goto __obf_state_231_5;
				}
				return;
			__obf_state_231_6:
				if (!lstRes.Contains(((SceneLightData)(sceneLightData)).SceneLightmapData))
				{
					goto __obf_state_231_0;
				}
				goto IL_015c;
			__obf_state_231_3:
				if (!string.IsNullOrEmpty(((SceneLightData)(sceneLightData)).SceneLightmapData))
				{
					goto __obf_state_231_6;
				}
				goto IL_015c;
			__obf_state_231_2:
				{
					LoadStorySceneUtil.AddScenePrefabDependencies((CBasesScene)(((TbScene)(((Tables)(CfgManager.tables)).TbScene)).GetOrDefault((num2))), (List<string>)(lstRes));
					int num3 = LoadSceneNodeHandler.ResolveLightInfoId((LoadSceneNode)(flowNode));
					sceneLightData = LoadStorySceneUtil.GetSceneLightDataByInfoId((num2), (num3));
					if (sceneLightData != null)
					{
						goto __obf_state_231_3;
					}
					return;
				}
			__obf_state_231_0:
				lstRes.Add(((SceneLightData)(sceneLightData)).SceneLightmapData);
				goto IL_015c;
			__obf_state_231_5:
				lstRes.Add(((SceneLightData)(sceneLightData)).SceneWeatherData);
				return;
			__obf_state_231_4:
				{
					if (!string.IsNullOrEmpty(((SceneLightData)(sceneLightData)).SceneWeatherData))
					{
						goto __obf_state_231_7;
					}
					return;
				}
			IL_015c:
				goto __obf_state_231_4;


		}

		protected override void RegisterCustomPorts(LoadSceneNode flowNode)
		{
			LoadSceneNode loadSceneNode = flowNode;
			LoadSceneNode loadSceneNode2 = flowNode;
			TraceRt.ViewEnter((1265096001 ^ 0x55E7A22F));
			ValueInput<string> blackBarName = ((FlowNode)(loadSceneNode2)).AddValueInput<string>((string)("Value"), (string)(""));
			TraceRt.ViewExit();
			loadSceneNode.blackBarName = blackBarName;
			LoadSceneNode loadSceneNode3 = flowNode;
			LoadSceneNode loadSceneNode4 = flowNode;
			TraceRt.ViewEnter((106588095));
			ValueInput<int> inputSceneID = ((FlowNode)(loadSceneNode4)).AddValueInput<int>((string)("InitSceneID"), (string)(""));
			TraceRt.ViewExit();
			loadSceneNode3.inputSceneID = inputSceneID;
			LoadSceneNode loadSceneNode5 = flowNode;
			LoadSceneNode loadSceneNode6 = flowNode;
			TraceRt.ViewEnter((258875817));
			ValueInput<int> inputSceneStateID = ((FlowNode)(loadSceneNode6)).AddValueInput<int>((string)("InitSceneStateID"), (string)(""));
			TraceRt.ViewExit();
			loadSceneNode5.inputSceneStateID = inputSceneStateID;
			LoadSceneNode loadSceneNode7 = flowNode;
			LoadSceneNode loadSceneNode8 = flowNode;
			TraceRt.ViewEnter((532437912));
			ValueInput<int> inputWeatherID = ((FlowNode)(loadSceneNode8)).AddValueInput<int>((string)("InitWeatherID"), (string)(""));
			TraceRt.ViewExit();
			loadSceneNode7.inputWeatherID = inputWeatherID;
			LoadSceneNode loadSceneNode9 = flowNode;
			LoadSceneNode loadSceneNode10 = flowNode;
			ValueHandler<GameObject> valueHandler = () => ((CutsceneNodeBase)(flowNode)).sceneObj;
			TraceRt.ViewEnter((455010541));
			ValueOutput<GameObject> sceneObjOutput = ((FlowNode)(loadSceneNode10)).AddValueOutput((string)("outScene"), (ValueHandler<GameObject>)(valueHandler), (string)(""));
			TraceRt.ViewExit();
			loadSceneNode9.sceneObjOutput = sceneObjOutput;
		}

		[AsyncStateMachine(typeof(<Prepare>d__2))]
		public unsafe override ETTask<bool> Prepare(Flow flow, LoadSceneNode node)
		{
			<Prepare>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(LoadSceneNodeHandler.<Prepare>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__3))]
		protected unsafe override ETTask ExecAsync(Flow flow, LoadSceneNode flowNode)
		{
			<ExecAsync>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.flow = flow;
			obj.flowNode = flowNode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LoadSceneNodeHandler.<ExecAsync>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public override void OnGraphStoped(LoadSceneNode flowNode)
		{
			DialogueUtil.SetCutscenePreExecutionCallback((Action<Scene, ICutsceneNode, bool, ICutsceneNode>)(new Action<Scene, ICutsceneNode, bool, ICutsceneNode>(OnCutscenePreExecute)), (Scene)(((Node)(flowNode)).ClientScene()), (ICutsceneNode)(flowNode), (((byte)(1))) != 0);
		}

		private static int ResolveLightInfoId(LoadSceneNode node)
		{
			int num = 7;
			SceneLightData sceneLightData = default;
			int num8 = default;
			int num6 = default;
			int num3 = default;
			int num5 = default;
			int num2 = default;
			while (true)
			{
				int num7;
				int num4;
				switch (num)
				{
				case 5:
					num7 = (int)((SceneLightData)(sceneLightData)).SceneWeatherId;
					goto IL_0160;
				case 3:
					sceneLightData = LoadStorySceneUtil.GetSceneLightDataByInfoId((((LoadSceneNode)(node)).LoadSceneID), (node.sceneGroupId));
					if (num8 == 0)
					{
						num = ((sceneLightData == null) ? 0 : 4);
						break;
					}
					num4 = num8;
					goto IL_0152;
				default:
					num8 = ((ValueInput<int>)(node.inputSceneStateID)).value;
					num6 = ((LoadSceneNode)(node)).WeatherID;
					num = ((num8 != 0 || num6 != 0) ? 3 : 9);
					break;
				case 4:
					num4 = ((SceneLightData)(sceneLightData)).SceneStateId;
					goto IL_0152;
				case 6:
					num7 = (int)LoadStorySceneUtil.GetWeatherType((num6));
					goto IL_0160;
				case 1:
					num7 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0160;
				case 2:
					num3 = num5;
					if (num6 != 0)
					{
						num = 6;
					}
					else
					{
						num = ((sceneLightData == null) ? 1 : 5);
					}
					break;
				case 9:
					return node.sceneGroupId;
				case 0:
					num4 = 0;
					goto IL_0152;
				case 8:
					{
						cfg.Cultivation.EWeatherType eWeatherType = (cfg.Cultivation.EWeatherType)num2;
						return LoadStorySceneUtil.ResolveSceneLightInfoId((((LoadSceneNode)(node)).LoadSceneID), (num3), (cfg.Cultivation.EWeatherType)((int)eWeatherType));
					}
					IL_0152:
					num5 = num4;
					num = 2;
					break;
					IL_0160:
					num2 = num7;
					num = 8;
					break;
				}
			}
		}

		private void OnCutscenePreExecute(Scene sceneCache, ICutsceneNode nodeCache, bool bUnloadScene, ICutsceneNode curNode = null)
		{
			int num = 1;
			LoadSceneNode loadSceneNode = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				default:
					loadSceneNode = (LoadSceneNode)nodeCache;
					if (!((CutsceneNodeBase)(loadSceneNode)).hasEnter)
					{
						return;
					}
					num = ((!bUnloadScene) ? 0 : 2);
					break;
				case 3:
					bUnloadScene = (byte)num3 != 0;
					((ICutsceneNode)(nodeCache)).hasEnter = (((byte)(0))) != 0;
					if (!bUnloadScene)
					{
						return;
					}
					num = 4;
					break;
				case 0:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00b8;
				case 2:
					num2 = (((DialogueUtil.JudgeNodeSceneReasonIsSame((ICutsceneNode)(loadSceneNode), (ICutsceneNode)(curNode)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_00b8;
				case 4:
					{
						DialogueUtil.UnloadScene((Scene)(sceneCache), (GameObject)(((CutsceneNodeBase)(loadSceneNode)).sceneObj), (List<GameObject>)(((CutsceneNodeBase)(loadSceneNode)).additiveSceneObjs), (string)(((LoadSceneNode)(loadSceneNode)).LoadSceneReason), (Dictionary<GameObject, ActorStateInfo>)(null));
						return;
					}
					IL_00b8:
					num3 = num2;
					num = 3;
					break;
				}
			}
		}
	}
}
