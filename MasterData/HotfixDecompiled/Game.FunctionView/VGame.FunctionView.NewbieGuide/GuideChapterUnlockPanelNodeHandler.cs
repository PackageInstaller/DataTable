namespace VGame.FunctionView.NewbieGuide
{
	public class GuideChapterUnlockPanelNodeHandler : AGuideFlowNodeHandler<GuideChapterUnlockPanelNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GuideChapterUnlockPanelNodeHandler <>4__this;

			public GuideChapterUnlockPanelNode node;

			public Flow flow;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GuideChapterUnlockPanelNodeHandler CS$<>8__locals6 = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					GuideChapterUnlockPanelNodeHandler guideChapterUnlockPanelNodeHandler3 = default;
					GuideGraph guideGraph = default;
					ETTask eTTask = default;
					GuideChapterUnlockPanelNodeHandler guideChapterUnlockPanelNodeHandler = default;
					int cachedGuideId = default;
					while (true)
					{
						GuideChapterUnlockPanelNodeHandler guideChapterUnlockPanelNodeHandler2;
						int num3;
						switch (num2)
						{
						case 6:
							guideChapterUnlockPanelNodeHandler2 = guideChapterUnlockPanelNodeHandler3;
							num3 = 0;
							goto IL_0283;
						case 0:
							guideChapterUnlockPanelNodeHandler2 = guideChapterUnlockPanelNodeHandler3;
							num3 = guideGraph.GuideId;
							goto IL_0283;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b0;
						default:
							CS$<>8__locals6.cachedNode = node;
							CS$<>8__locals6.cachedNode.cachedFlow = flow;
							guideGraph = ((Node)(node)).graph as GuideGraph;
							if (guideGraph == null)
							{
								guideChapterUnlockPanelNodeHandler3 = CS$<>8__locals6;
								num2 = 6;
							}
							else
							{
								guideChapterUnlockPanelNodeHandler3 = CS$<>8__locals6;
								num2 = 0;
							}
							continue;
						case 1:
						{
							guideChapterUnlockPanelNodeHandler.cachedGuideId = cachedGuideId;
							((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideNotifyFinish>)(new Action<Evt_NewbieGuideNotifyFinish>(CS$<>8__locals6.OnFinish)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							System.Action p = () =>
							{
								((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideNotifyFinish
								{
									GuideID = CS$<>8__locals6.cachedGuideId,
									StepID = ExprUtility.Multiply((-1691519837), (0))
								}));
							};
							GuideNodeLayerBlock.BeginWaitPanel((string)("ChapterUnlockPanel"), (string)("章节解锁弹窗"));
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_ShowUIPanel<int, int, System.Action> evt_ShowUIPanel = new Evt_ShowUIPanel<int, int, System.Action>
							{
								PanelName = "ChapterUnlockPanel",
								p1 = node.ScriptId,
								p2 = node.JumpId,
								p3 = p
							};
							TraceRt.ViewEnter((45999284));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							ETTask eTTask3 = eTTask2;
							GuideNodeLayerBlock.ReleaseWhenEventDone((string)("ChapterUnlockPanel"), (ETTask)(eTTask3), (string)("章节解锁弹窗"));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00b0;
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
							IL_0283:
							cachedGuideId = num3;
							guideChapterUnlockPanelNodeHandler = guideChapterUnlockPanelNodeHandler2;
							num2 = 1;
							continue;
							IL_00b0:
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

		private const string ChapterUnlockPanelName = "ChapterUnlockPanel";

		private GuideChapterUnlockPanelNode cachedNode;

		private int cachedGuideId;

		protected override bool CheckFailure(GuideChapterUnlockPanelNode node)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					int scriptId = node.ScriptId;
					TraceRt.ViewEnter((10213931));
					string text2 = ((Node)(node)).name;
					TraceRt.ViewExit();
					Log.Error((string)(ZString.Format((string)("[新手引导] 章节解锁面板节点：剧本配置不存在 ScriptId:{0} 节点:{1}"), (scriptId), (string)(text2))));
					return (byte)(1) != 0;
				}
				case 3:
					if (((TbSystemJump)(((Tables)(CfgManager.tables)).TbSystemJump)).GetOrDefault((node.JumpId)) == null)
					{
						num = 0;
						break;
					}
					goto IL_016f;
				default:
					num = ((((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((node.ScriptId)) == null) ? 5 : 1);
					break;
				case 0:
				{
					int jumpId = node.JumpId;
					TraceRt.ViewEnter((132149658));
					string text = ((Node)(node)).name;
					TraceRt.ViewExit();
					Log.Error((string)(ZString.Format((string)("[新手引导] 章节解锁面板节点：跳转配置不存在 JumpId:{0} 节点:{1}"), (jumpId), (string)(text))));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				case 1:
					if (node.JumpId > 0)
					{
						num = 3;
						break;
					}
					goto IL_016f;
				case 2:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_016f:
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__4))]
		protected unsafe override ETTask ExecAsync(Flow flow, GuideChapterUnlockPanelNode node)
		{
			<ExecAsync>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GuideChapterUnlockPanelNodeHandler.<ExecAsync>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnFinish(Evt_NewbieGuideNotifyFinish evt)
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideNotifyFinish>)(new Action<Evt_NewbieGuideNotifyFinish>(OnFinish)));
			((ETTask)(((AGuideFlowNodeHandler<GuideChapterUnlockPanelNode>)(this)).CompleteAsync((cachedNode.cachedFlow), (GuideChapterUnlockPanelNode)(cachedNode)))).Coroutine();
		}
	}
}
