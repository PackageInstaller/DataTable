namespace VGame.FunctionView
{
	public class EnterLiveRoomNodeHandler : AExecTriggerNodeHandler<EnterLiveRoomNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public EnterLiveRoomNode node;

			public Flow flow;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 0 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							((ETTask)(eTTask)).GetResult();
							if (((FlowNode)(node)).isPreparing)
							{
								num2 = 2;
								continue;
							}
							goto end_IL_0030;
						case 1:
							((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_OnUIClose<bool>>)(new Action<Evt_OnUIClose<bool>>(node.OnCallBack)), (((byte)(0))) != 0);
							if (((ValueInput<int>)(node.volumnIdInput)).value > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 6;
								continue;
							}
							goto IL_005c;
						case 6:
						{
							int volumeId = ((ValueInput<int>)(node.volumnIdInput)).value;
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							Evt_HidePostProcess evt_HidePostProcess = new Evt_HidePostProcess
							{
								VolumeId = volumeId
							};
							TraceRt.ViewEnter((ExprUtility.Xor((384401806), (523430699))));
							((ET.EventSystem)(eventSystem2)).Publish((Scene)(scene), (evt_HidePostProcess));
							TraceRt.ViewExit();
							goto IL_005c;
						}
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 7:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_ShowUIPanel<EnterLiveRoomNode> evt_ShowUIPanel = new Evt_ShowUIPanel<EnterLiveRoomNode>
							{
								PanelName = "EnterLiveRoomPanel",
								p1 = node
							};
							TraceRt.ViewEnter((141297319));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							break;
						}
						default:
							node.cachedFlow = flow;
							if (!((FlowNode)(node)).prepared)
							{
								num2 = 1;
								continue;
							}
							goto end_IL_0030;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							{
								EnterLiveRoomNode enterLiveRoomNode = node;
								int num3 = 1;
								TraceRt.ViewEnter((520626592));
								((FlowNode)(enterLiveRoomNode)).prepared = (((byte)num3)) != 0;
								TraceRt.ViewExit();
								goto end_IL_0030;
							}
							IL_005c:
							num2 = 7;
							continue;
						}
						num2 = 5;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		public override void OnNodePreload(EnterLiveRoomNode flowNode, List<string> lstRes)
		{
			((ATriggerNodeHandler<EnterLiveRoomNode>)(this)).OnNodePreload((EnterLiveRoomNode)(flowNode), (List<string>)(lstRes));
			DialogueUtil.AddSpritePreloadResource((List<string>)(lstRes), (string)(flowNode.ImgBg));
		}

		protected override void RegisterCustomPorts(EnterLiveRoomNode flowNode)
		{
			TraceRt.ViewEnter((225546709));
			ValueInput<int> volumnIdInput = ((FlowNode)(flowNode)).AddValueInput<int>((string)("volumnId"), (string)(""));
			TraceRt.ViewExit();
			flowNode.volumnIdInput = volumnIdInput;
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__2))]
		protected unsafe override ETTask ExecAsync(Flow flow, EnterLiveRoomNode node)
		{
			<ExecAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(EnterLiveRoomNodeHandler.<ExecAsync>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
