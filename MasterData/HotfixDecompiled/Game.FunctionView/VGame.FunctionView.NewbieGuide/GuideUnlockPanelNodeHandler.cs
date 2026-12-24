namespace VGame.FunctionView.NewbieGuide
{
	public class GuideUnlockPanelNodeHandler : AGuideFlowNodeHandler<GuideUnlockPanelNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GuideUnlockPanelNodeHandler <>4__this;

			public GuideUnlockPanelNode node;

			public Flow flow;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GuideUnlockPanelNodeHandler CS$<>8__locals6 = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 2);
					ETTask eTTask = default;
					GuideUnlockPanelNodeHandler guideUnlockPanelNodeHandler3 = default;
					int cachedGuideId = default;
					GuideGraph guideGraph = default;
					GuideUnlockPanelNodeHandler guideUnlockPanelNodeHandler2 = default;
					while (true)
					{
						GuideUnlockPanelNodeHandler guideUnlockPanelNodeHandler;
						int num3;
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0248;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
						{
							guideUnlockPanelNodeHandler3.cachedGuideId = cachedGuideId;
							((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideNotifyFinish>)(new Action<Evt_NewbieGuideNotifyFinish>(CS$<>8__locals6.OnFinish)), (((byte)(0))) != 0);
							System.Action p = () =>
							{
								((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideNotifyFinish
								{
									GuideID = CS$<>8__locals6.cachedGuideId,
									StepID = 0
								}));
							};
							GuideNodeLayerBlock.BeginWaitPanel((string)("FeatureUnlockPanel"), (string)("功能解锁弹窗"));
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_ShowUIPanel<int, int, int, string, System.Action> evt_ShowUIPanel = new Evt_ShowUIPanel<int, int, int, string, System.Action>
							{
								PanelName = "FeatureUnlockPanel",
								p1 = node.UnlockTextID,
								p2 = node.TitleTextID,
								p3 = node.ContentTextID,
								p4 = node.Icon,
								p5 = p
							};
							TraceRt.ViewEnter((176045446));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							ETTask eTTask3 = eTTask2;
							GuideNodeLayerBlock.ReleaseWhenEventDone((string)("FeatureUnlockPanel"), (ETTask)(eTTask3), (string)("功能解锁弹窗"));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0248;
						}
						default:
							CS$<>8__locals6.cachedNode = node;
							CS$<>8__locals6.cachedNode.cachedFlow = flow;
							guideGraph = ((Node)(node)).graph as GuideGraph;
							if (guideGraph == null)
							{
								guideUnlockPanelNodeHandler2 = CS$<>8__locals6;
								num2 = 4;
							}
							else
							{
								guideUnlockPanelNodeHandler2 = CS$<>8__locals6;
								num2 = 0;
							}
							continue;
						case 4:
							guideUnlockPanelNodeHandler = guideUnlockPanelNodeHandler2;
							num3 = 0;
							goto IL_0292;
						case 0:
							guideUnlockPanelNodeHandler = guideUnlockPanelNodeHandler2;
							num3 = guideGraph.GuideId;
							goto IL_0292;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0292:
							cachedGuideId = num3;
							guideUnlockPanelNodeHandler3 = guideUnlockPanelNodeHandler;
							num2 = 6;
							continue;
							IL_0248:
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

		private const string FeatureUnlockPanelName = "FeatureUnlockPanel";

		private GuideUnlockPanelNode cachedNode;

		private int cachedGuideId;

		[AsyncStateMachine(typeof(<ExecAsync>d__3))]
		protected unsafe override ETTask ExecAsync(Flow flow, GuideUnlockPanelNode node)
		{
			<ExecAsync>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideUnlockPanelNodeHandler.<ExecAsync>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnFinish(Evt_NewbieGuideNotifyFinish evt)
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideNotifyFinish>)(new Action<Evt_NewbieGuideNotifyFinish>(OnFinish)));
			((ETTask)(((AGuideFlowNodeHandler<GuideUnlockPanelNode>)(this)).CompleteAsync((cachedNode.cachedFlow), (GuideUnlockPanelNode)(cachedNode)))).Coroutine();
		}
	}
}
