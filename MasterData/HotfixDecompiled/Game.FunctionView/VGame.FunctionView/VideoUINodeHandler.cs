namespace VGame.FunctionView
{
	public class VideoUINodeHandler : AExecTriggerNodeHandler<VideoUINode>, ICloseAbleHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Close>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public VideoUINode node;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 6 : 3);
					ETTask eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						default:
							num2 = ((node != null) ? 0 : 2);
							break;
						case 5:
							((ETTask)(eTTask2)).GetResult();
							goto end_IL_0030;
						case 1:
							((EventDispatcherComponent)(((VideoUINode)(node)).eventDispatcherComp)).Dispatch((new Evt_CloseFullScreenVideoPanel
							{
								VideoUrl = node.videoUrl
							}));
							goto end_IL_0030;
						case 3:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ad;
						case 0:
							if (((VideoUINode)(node)).eventDispatcherComp != null)
							{
								num2 = 1;
								break;
							}
							goto end_IL_0030;
						case 2:
							{
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene clientScene = YIUIComponent.ClientScene;
								Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
								{
									PanelName = "FullScreenVideoPanel"
								};
								TraceRt.ViewEnter((159882490));
								ETTask eTTask = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_CloseUIPanel));
								TraceRt.ViewExit();
								eTTask2 = ((ETTask)(eTTask)).GetAwaiter();
								if (!((ETTask)(eTTask2)).IsCompleted)
								{
									num2 = 4;
									break;
								}
								goto IL_00ad;
							}
							IL_00ad:
							num2 = 5;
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
		private struct <Close>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
							{
								PanelName = "FullScreenVideoPanel"
							};
							TraceRt.ViewEnter((463406063));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_CloseUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0116;
						}
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0116;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0116:
							num2 = 2;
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
		private struct <ExecAsync>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public VideoUINodeHandler <>4__this;

			public VideoUINode node;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				VideoUINodeHandler videoUINodeHandler = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 7 : 3);
					ETTask eTTask = default;
					Variable<bool> variable = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f5;
						case 9:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0034;
						case 5:
							if (((Variable<bool>)(variable)).value)
							{
								num2 = 10;
								break;
							}
							goto IL_0158;
						case 1:
							NodeHandlerTools.OnNodeExecute_Skip((TriggerNode)(node), (string)("ISkipableNode"));
							if (node.videoSource != VideoSource.VideoClip)
							{
								num2 = 11;
								break;
							}
							goto end_IL_0034;
						case 8:
							((ETTask)(eTTask)).GetResult();
							variable = ((IBlackboard)(((Node)(node)).graphBlackboard)).GetVariable<bool>((string)("VideoDelayClose"));
							if (variable != null)
							{
								num2 = 5;
								break;
							}
							goto IL_0158;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 10:
							node.DelayClose = (byte)(1) != 0;
							goto IL_0158;
						default:
							num2 = ((num != (1)) ? 6 : 0);
							break;
						case 6:
							((VideoUINodeHandler)(videoUINodeHandler)).RegisterEvent((VideoUINode)(node));
							eTTask = ((ETTask)(((VideoUINode)(node)).LoadAssetAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								break;
							}
							goto IL_00f5;
						case 11:
						{
							node.outputCalled = (byte)(0) != 0;
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_ShowUIPanel<string, VideoEventObserver, VideoFadeData> evt_ShowUIPanel = new Evt_ShowUIPanel<string, VideoEventObserver, VideoFadeData>
							{
								PanelName = "FullScreenVideoPanel",
								p1 = node.videoUrl,
								p2 = new VideoEventObserver
								{
									OnVideoPrepareComplete = node.OnVideoPrepared,
									OnVideoFinish = node.OnVideoFinished,
									OnVideoFadeOutStart = node.OnVideoFadeOutStart
								},
								p3 = ((VideoUINode)(node)).GetFadeData()
							};
							TraceRt.ViewEnter((297858230));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								break;
							}
							goto IL_0204;
						}
						case 0:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0204;
							}
							IL_0204:
							num2 = 9;
							break;
							IL_00f5:
							num2 = 8;
							break;
							IL_0158:
							num2 = 1;
							break;
						}
						continue;
						end_IL_0034:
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
		private struct <OnExec>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private unsafe void MoveNext()
			{
				try
				{
					switch (0)
					{
					default:
						DialogueUtil.TryCallPreCutToNodeExecution((AGlobalScriptBase)(null));
						DialogueUtil.TryCallPreExecution((ICutsceneNode)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public VideoUINode node;

			public Flow flow;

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
					int num2 = ((num != 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							node.cachedFlow = flow;
							node.hasEnter = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							node.outputCalled = (byte)(0) != 0;
							num2 = ((!((FlowNode)(node)).isPreparing) ? 2 : 0);
							continue;
						case 2:
							flag = (byte)(1) != 0;
							break;
						case 0:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_ShowUIPanel<bool> evt_ShowUIPanel = new Evt_ShowUIPanel<bool>
							{
								PanelName = "FullScreenVideoPanel",
								p1 = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
							};
							TraceRt.ViewEnter((421820654));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00fe;
						}
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fe;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							}
							IL_00fe:
							num2 = 4;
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

		protected override void RegisterCustomPorts(VideoUINode flowNode)
		{
						goto __obf_state_275_default;
			__obf_state_275_0:
				{
					TraceRt.ViewEnter((0x2BCB25F1 ^ 947171727));
					FlowOutput skipOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)("SkipOut"), (string)(""));
					TraceRt.ViewExit();
					flowNode.skipOutput = skipOutput;
					return;
				}
			__obf_state_275_default:
				if (flowNode.canSkip)
				{
					goto __obf_state_275_0;
				}
				return;


		}

		public override void OnGraphStarted(VideoUINode flowNode)
		{
		}

		private void RegisterEvent(VideoUINode flowNode)
		{
			((EventDispatcherComponent)(((VideoUINode)(flowNode)).eventDispatcherComp)).RegisterEvent((Action<Evt_DialogueSkip>)(new Action<Evt_DialogueSkip>(flowNode.OnDialogueSkip)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((VideoUINode)(flowNode)).eventDispatcherComp)).RegisterEvent((Action<Evt_PauseCutscene>)(new Action<Evt_PauseCutscene>(flowNode.OnPauseCutscene)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((VideoUINode)(flowNode)).eventDispatcherComp)).RegisterEvent((Action<Evt_ResumeCutscene>)(new Action<Evt_ResumeCutscene>(flowNode.OnResumeCutscene)), (((byte)(0))) != 0);
		}

		private void UnRegisterEvent(VideoUINode flowNode)
		{
			((EventDispatcherComponent)(((VideoUINode)(flowNode)).eventDispatcherComp)).UnRegisterEvent((Action<Evt_DialogueSkip>)(new Action<Evt_DialogueSkip>(flowNode.OnDialogueSkip)));
			((EventDispatcherComponent)(((VideoUINode)(flowNode)).eventDispatcherComp)).UnRegisterEvent((Action<Evt_PauseCutscene>)(new Action<Evt_PauseCutscene>(flowNode.OnPauseCutscene)));
			((EventDispatcherComponent)(((VideoUINode)(flowNode)).eventDispatcherComp)).UnRegisterEvent((Action<Evt_ResumeCutscene>)(new Action<Evt_ResumeCutscene>(flowNode.OnResumeCutscene)));
		}

		[AsyncStateMachine(typeof(<Prepare>d__4))]
		public unsafe override ETTask<bool> Prepare(Flow flow, VideoUINode node)
		{
			<Prepare>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(VideoUINodeHandler.<Prepare>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__5))]
		protected unsafe override ETTask ExecAsync(Flow flow, VideoUINode node)
		{
			<ExecAsync>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(VideoUINodeHandler.<ExecAsync>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void StopAndDelayClose(VideoUINode node)
		{
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene clientScene = YIUIComponent.ClientScene;
			TraceRt.ViewEnter((370024378));
			ETTask eTTask = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (default));
			TraceRt.ViewExit();
			((ETTask)(eTTask)).Coroutine();
			DialogueUtil.SetCutscenePreExecutionAction((System.Action)((System.Action)(() =>
			{
				((VideoUINodeHandler)(this)).Close((VideoUINode)(node));
			})));
		}

		[AsyncStateMachine(typeof(<OnExec>d__7))]
		public unsafe ETTask OnExec()
		{
			<OnExec>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(VideoUINodeHandler.<OnExec>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void OnNodeFinish(VideoUINode node, FlowNode nextNode = null)
		{
			int num = 1;
			object obj5 = default;
			object obj7 = default;
			object obj = default;
			object obj2 = default;
			object obj3 = default;
			while (true)
			{
				object obj4;
				object obj6;
				string text;
				switch (num)
				{
				case 3:
					obj4 = obj5;
					obj6 = obj7;
					text = "NULL";
					goto IL_00ae;
				case 2:
					obj4 = obj5;
					obj6 = obj7;
					TraceRt.ViewEnter((267287438));
					text = ((Node)(nextNode)).name;
					TraceRt.ViewExit();
					goto IL_00ae;
				case 0:
					{
						Log.LogInfo((string)(obj), (string)(obj2), (string)(obj3));
						((VideoUINodeHandler)(this)).UnRegisterEvent((VideoUINode)(node));
						return;
					}
					IL_00ae:
					obj3 = text;
					obj2 = obj6;
					obj = obj4;
					num = 0;
					continue;
				}
				TraceRt.ViewEnter((250509819));
				string text2 = ((Node)(node)).name;
				TraceRt.ViewExit();
				if (nextNode == null)
				{
					obj7 = text2;
					obj5 = "OnNodeFinish flowNode:{0} -> {1}";
					num = 3;
				}
				else
				{
					obj7 = text2;
					obj5 = "OnNodeFinish flowNode:{0} -> {1}";
					num = 2;
				}
			}
		}

		[AsyncStateMachine(typeof(<Close>d__9))]
		public unsafe ETTask Close(AGlobalScriptBase node, int param = 0)
		{
			<Close>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(VideoUINodeHandler.<Close>d__9*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<Close>d__10))]
		public unsafe ETTask Close(VideoUINode node)
		{
			<Close>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(VideoUINodeHandler.<Close>d__10*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void OnPauseCutscene(VideoUINode node, Evt_PauseCutscene param)
		{
			if (node == null)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((VideoUINode)(node)).eventDispatcherComp != null)
					{
						break;
					}
					return;
				case 0:
					((EventDispatcherComponent)(((VideoUINode)(node)).eventDispatcherComp)).Dispatch((default));
					return;
				}
				num = 0;
			}
		}

		public void OnResumeCutscene(VideoUINode node, Evt_ResumeCutscene param)
		{
			if (node == null)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((EventDispatcherComponent)(((VideoUINode)(node)).eventDispatcherComp)).Dispatch((default));
					return;
				}
				if (((VideoUINode)(node)).eventDispatcherComp != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public override void OnNodeSkiped(VideoUINode self, TriggerNode nextNode = null)
		{
			int num = 1;
			VideoUINodeHandler videoUINodeHandler = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!self.hasEnter)
					{
						return;
					}
					num = 2;
					break;
				case 4:
					if (nextNode is ICutToNodeBase)
					{
						return;
					}
					num = 3;
					break;
				case 0:
					((VideoUINodeHandler)(videoUINodeHandler)).StopAndDelayClose((VideoUINode)(self));
					return;
				case 2:
				{
					TraceRt.ViewEnter((86872108));
					VideoUINodeHandler videoUINodeHandler2 = ((Node)(self)).GetHandler<VideoUINodeHandler>();
					TraceRt.ViewExit();
					videoUINodeHandler = videoUINodeHandler2;
					self.hasEnter = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((VideoUINodeHandler)(videoUINodeHandler)).OnNodeFinish((VideoUINode)(self), (FlowNode)(nextNode));
					num = ((!self.DelayClose) ? 4 : 0);
					break;
				}
				case 3:
					((ETTask)(((VideoUINodeHandler)(videoUINodeHandler)).Close((VideoUINode)(self)))).Coroutine();
					return;
				}
			}
		}
	}
}
