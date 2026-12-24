namespace VGame.FunctionView.NewbieGuide
{
	public class GuideFacePopNodeHandler : AGuideFlowNodeHandler<GuideFacePopNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GuideFacePopNodeHandler <>4__this;

			public GuideFacePopNode node;

			public Flow flow;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GuideFacePopNodeHandler guideFacePopNodeHandler = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
						{
							((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideNotifyFinish>)(new Action<Evt_NewbieGuideNotifyFinish>(guideFacePopNodeHandler.OnFinish)), (((byte)(0))) != 0);
							GuideNodeLayerBlock.BeginWaitPanel((string)("NewbieGuideFacePopStylePanel"), (string)("拍脸图"));
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_UI_NewbieGuideOpenFacePop evt_UI_NewbieGuideOpenFacePop = new Evt_UI_NewbieGuideOpenFacePop
							{
								ParamId = node.TipsID
							};
							TraceRt.ViewEnter((ExprUtility.Add((1515190104), (-1445815065))));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_UI_NewbieGuideOpenFacePop));
							TraceRt.ViewExit();
							ETTask eTTask3 = eTTask2;
							GuideNodeLayerBlock.ReleaseWhenEventDone((string)("NewbieGuideFacePopStylePanel"), (ETTask)(eTTask3), (string)("拍脸图"));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0222;
						}
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0222;
						default:
							guideFacePopNodeHandler.cachedNode = node;
							guideFacePopNodeHandler.cachedNode.cachedFlow = flow;
							num2 = ((((TbTutorialTipsConf)(((Tables)(CfgManager.tables)).TbTutorialTipsConf)).DataMap.GetValueOrDefault(node.TipsID) == null) ? 5 : 3);
							continue;
						case 5:
							Log.Error((string)(ZString.Format((string)("{0}TipsID不在表中,非法ID"), (node.TipsID))));
							((AGuideFlowNodeHandler<GuideFacePopNode>)(guideFacePopNodeHandler)).CallFailure((flow), (GuideFacePopNode)(node));
							break;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0222:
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

		private const string FacePopPanelName = "NewbieGuideFacePopStylePanel";

		private GuideFacePopNode cachedNode;

		[AsyncStateMachine(typeof(<ExecAsync>d__2))]
		protected unsafe override ETTask ExecAsync(Flow flow, GuideFacePopNode node)
		{
			<ExecAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideFacePopNodeHandler.<ExecAsync>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnFinish(Evt_NewbieGuideNotifyFinish evt)
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideNotifyFinish>)(new Action<Evt_NewbieGuideNotifyFinish>(OnFinish)));
			((ETTask)(((AGuideFlowNodeHandler<GuideFacePopNode>)(this)).CompleteAsync((cachedNode.cachedFlow), (GuideFacePopNode)(cachedNode)))).Coroutine();
		}

		public override void OnGraphStoped(GuideFacePopNode node)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (node != cachedNode)
					{
						return;
					}
					break;
				case 1:
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideNotifyFinish>)(new Action<Evt_NewbieGuideNotifyFinish>(OnFinish)));
					return;
				}
				num = 1;
			}
		}
	}
}
