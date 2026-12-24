namespace VGame.FunctionView
{
	public class LiveRoomNodeHandler : AExecTriggerNodeHandler<LiveRoomNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LiveRoomNodeHandler <>4__this;

			public LiveRoomNode node;

			public Flow flow;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LiveRoomNodeHandler liveRoomNodeHandler = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					Variable<bool> variable = default;
					ETTask eTTask = default;
					int num3 = default;
					while (true)
					{
						int num4;
						switch (num2)
						{
						case 6:
							num4 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0264;
						case 0:
							num4 = (((Variable<bool>)(variable)).value ? 1 : 0);
							goto IL_0264;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bd;
						default:
						{
							liveRoomNodeHandler.cachedNode = node;
							liveRoomNodeHandler.cachedNode.cachedFlow = flow;
							((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_OnUIClose<bool>>)(new Action<Evt_OnUIClose<bool>>(liveRoomNodeHandler.OnCallBack)), (((byte)(0))) != 0);
							LuckyMomentData.CountDownOffset = liveRoomNodeHandler.cachedNode.TinyLuckyMomentCountdownOffset;
							((LiveRoomNode)(liveRoomNodeHandler.cachedNode)).ApplyPreloadedAssets();
							Variable<bool> variable2 = ((IBlackboard)(((Node)(liveRoomNodeHandler.cachedNode)).graphBlackboard)).GetVariable<bool>((string)("IsSubLiveRoom"));
							if (variable2 == null)
							{
								variable = variable2;
								num2 = 6;
							}
							else
							{
								variable = variable2;
								num2 = 0;
							}
							continue;
						}
						case 1:
						{
							bool p = (byte)num3 != 0;
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_ShowUIPanel<LiveRoomData, bool, bool> evt_ShowUIPanel = new Evt_ShowUIPanel<LiveRoomData, bool, bool>
							{
								PanelName = "LiveRoomPanel",
								p1 = liveRoomNodeHandler.cachedNode.Data,
								p2 = p,
								p3 = liveRoomNodeHandler.cachedNode.WithTinyLuckyMoment
							};
							TraceRt.ViewEnter((225720035));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00bd;
						}
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0264:
							num3 = num4;
							num2 = 1;
							continue;
							IL_00bd:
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
		private struct <Prepare>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public LiveRoomNode node;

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
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_005b;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_005b;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (((FlowNode)(node)).isPreparing ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
								break;
							}
							IL_005b:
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

		private LiveRoomNode cachedNode;

		public override void OnNodePreload(LiveRoomNode flowNode, List<string> lstRes)
		{
			((ATriggerNodeHandler<LiveRoomNode>)(this)).OnNodePreload((LiveRoomNode)(flowNode), (List<string>)(lstRes));
			LiveRoomNodeHandler.GatherResources((LiveRoomData)(flowNode.Data), (List<string>)(lstRes));
		}

		internal static void GatherResources(LiveRoomData data, List<string> lstRes)
		{
			if (data == null)
			{
				return;
			}
						goto __obf_state_230_default;
			__obf_state_230_0:
				if (!lstRes.Contains(data.Video))
				{
					goto __obf_state_230_4;
				}
				goto IL_0034;
			__obf_state_230_4:
				lstRes.Add(data.Video);
				goto IL_0034;
			__obf_state_230_1:
				if (!string.IsNullOrEmpty(data.Video))
				{
					goto __obf_state_230_0;
				}
				goto IL_0034;
			__obf_state_230_default:
				if (data.videoSource == VideoSource.VideoClip)
				{
					goto __obf_state_230_1;
				}
				goto IL_0034;
			__obf_state_230_2:
				{
					DialogueUtil.AddSpritePreloadResource((List<string>)(lstRes), (string)(data.Image));
					DialogueUtil.AddSpritePreloadResource((List<string>)(lstRes), (string)(data.Image0));
					DialogueUtil.AddSpritePreloadResource((List<string>)(lstRes), (string)(data.Image1));
					DialogueUtil.AddSpritePreloadResource((List<string>)(lstRes), (string)(data.Image2));
					DialogueUtil.AddSpritePreloadResource((List<string>)(lstRes), (string)(data.Image3));
					DialogueUtil.AddSpritePreloadResource((List<string>)(lstRes), (string)(data.ImageBlocker));
					return;
				}
			IL_0034:
				goto __obf_state_230_2;


		}

		[AsyncStateMachine(typeof(<Prepare>d__3))]
		public unsafe override ETTask<bool> Prepare(Flow flow, LiveRoomNode node)
		{
			<Prepare>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(LiveRoomNodeHandler.<Prepare>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__4))]
		protected unsafe override ETTask ExecAsync(Flow flow, LiveRoomNode node)
		{
			<ExecAsync>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LiveRoomNodeHandler.<ExecAsync>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnCallBack(Evt_OnUIClose<bool> evt)
		{
			int num = 4;
			IBlackboard blackboard2 = default;
			Variable variable = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					blackboard2 = ((Node)(cachedNode)).graphBlackboard;
					variable = ((IBlackboard)(blackboard2)).GetVariable((string)("IsSubLiveRoom"), (System.Type)(null));
					num = ((variable != null) ? 2 : 0);
					break;
				case 0:
				{
					IBlackboard blackboard = blackboard2;
					bool p = evt.p1;
					TraceRt.ViewEnter((20932119));
					((IBlackboard)(blackboard)).AddVariable((string)("IsSubLiveRoom"), ((p ? ((byte)1) : ((byte)0))) != 0);
					TraceRt.ViewExit();
					goto IL_0106;
				}
				case 1:
					num = 5;
					break;
				default:
					if (!(evt.PanelName != "LiveRoomPanel"))
					{
						num = 7;
						break;
					}
					return;
				case 3:
				{
					EventDispatcherComponent eventDispatcherComponent2 = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 1;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 6;
					}
					break;
				}
				case 6:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_OnUIClose<bool>>)(new Action<Evt_OnUIClose<bool>>(OnCallBack)));
					goto case 1;
				case 2:
					((Variable)(variable)).value = (evt.p1);
					goto IL_0106;
				case 5:
					{
						LuckyMomentData.CountDownOffset = 1913848805;
						FlowOutput output = cachedNode.output;
						Flow cachedFlow = cachedNode.cachedFlow;
						TraceRt.ViewEnter((ExprUtility.Add((-1224701881), (1260659133))));
						((FlowOutput)(output)).Call((cachedFlow));
						TraceRt.ViewExit();
						return;
					}
					IL_0106:
					num = 3;
					break;
				}
			}
		}
	}
}
