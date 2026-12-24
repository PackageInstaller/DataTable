namespace VGame.FunctionView
{
	public class GetAssistCardEffectNodeHandler : AExecTriggerNodeHandler<GetAssistCardEffectNode>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CultivationEffectData, bool> <>9__2_0;

			internal bool <SelectOutputPort>b__2_0(CultivationEffectData x)
			{
				return ((CultivationEffectBase)(x.Effect)).NightChatClearNegtiveStatus != null;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public GetAssistCardEffectNodeHandler <>4__this;

			public GetAssistCardEffectNode node;

			internal FlowOutput <ExecAsync>b__0()
			{
				return ((GetAssistCardEffectNodeHandler)(<>4__this)).SelectOutputPort((GetAssistCardEffectNode)(node));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GetAssistCardEffectNodeHandler <>4__this;

			public GetAssistCardEffectNode node;

			private <>c__DisplayClass1_0 <>8__1;

			public Flow flow;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GetAssistCardEffectNodeHandler getAssistCardEffectNodeHandler = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					FlowOutput flowOutput2 = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0058;
						case 2:
							break;
						default:
							<>8__1 = new <>c__DisplayClass1_0();
							<>8__1.<>4__this = <>4__this;
							<>8__1.node = node;
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0058;
						case 3:
						{
							FlowOutput flowOutput3 = flowOutput2;
							Flow flow = this.flow;
							TraceRt.ViewEnter((4159298));
							((FlowOutput)(flowOutput3)).Call((flow));
							TraceRt.ViewExit();
							break;
						}
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								FlowOutput flowOutput = ((ATriggerNodeHandler)(getAssistCardEffectNodeHandler)).ResolveOutputPort((FlowNode)(<>8__1.node), (Func<FlowOutput>)((Func<FlowOutput>)(() => ((GetAssistCardEffectNodeHandler)(<>8__1.<>4__this)).SelectOutputPort((GetAssistCardEffectNode)(<>8__1.node)))));
								if (flowOutput == null)
								{
									flowOutput2 = flowOutput;
									num2 = 2;
								}
								else
								{
									flowOutput2 = flowOutput;
									num2 = 3;
								}
								continue;
							}
							IL_0058:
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

		protected override void RegisterCustomPorts(GetAssistCardEffectNode flowNode)
		{
			TraceRt.ViewEnter((ExprUtility.Multiply((-304349023), (147749902))));
			FlowOutput yesOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)("生效中调用的引脚"), (string)(""));
			TraceRt.ViewExit();
			flowNode.yesOutput = yesOutput;
			TraceRt.ViewEnter((133302741));
			FlowOutput noOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)("不生效调用的引脚"), (string)(""));
			TraceRt.ViewExit();
			flowNode.noOutput = noOutput;
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__1))]
		protected unsafe override ETTask ExecAsync(Flow flow, GetAssistCardEffectNode node)
		{
			<ExecAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GetAssistCardEffectNodeHandler.<ExecAsync>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private FlowOutput SelectOutputPort(GetAssistCardEffectNode node)
		{
			int num = 1;
			CultivationScriptComponent cultivationScriptComponent3 = default;
			Func<CultivationEffectData, bool> func2 = default;
			int num3 = default;
			CultivationScriptComponent cultivationScriptComponent2 = default;
			while (true)
			{
				CultivationScriptComponent cultivationScriptComponent;
				int num2;
				Func<CultivationEffectData, bool> func;
				CultivationEffectData cultivationEffectData;
				switch (num)
				{
				case 2:
					cultivationScriptComponent = cultivationScriptComponent3;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					func = <>c.<>9__2_0;
					if (func == null)
					{
						func2 = func;
						num3 = num2;
						cultivationScriptComponent2 = cultivationScriptComponent;
						num = 5;
						break;
					}
					goto IL_0114;
				case 0:
					cultivationEffectData = ((CultivationScriptComponent)(cultivationScriptComponent2)).GetActiveAssistCardEffect((((byte)num3)) != 0, (Func<CultivationEffectData, bool>)(func2), (Func<Item_AssistCardData, bool>)(null));
					goto IL_0057;
				default:
					cultivationScriptComponent3 = ((CultivationComponent)(((Entity)(((Node)(node)).ClientScene())).CultivationComp())).ScriptComp();
					if (cultivationScriptComponent3 == null)
					{
						return null;
					}
					num = 6;
					break;
				case 5:
					cultivationScriptComponent = cultivationScriptComponent2;
					num2 = num3;
					func = (<>c.<>9__2_0 = (CultivationEffectData x) => ((CultivationEffectBase)(x.Effect)).NightChatClearNegtiveStatus != null);
					goto IL_0114;
				case 4:
					return node.noOutput;
				case 6:
					cultivationEffectData = null;
					if (node.EffectType == (GetAssistCardEffectNode.EAssistCardEffectType)(1))
					{
						num = 2;
						break;
					}
					goto IL_0057;
				case 3:
					{
						return node.yesOutput;
					}
					IL_0057:
					num = ((cultivationEffectData == null) ? 4 : 3);
					break;
					IL_0114:
					func2 = func;
					num3 = num2;
					cultivationScriptComponent2 = cultivationScriptComponent;
					num = 0;
					break;
				}
			}
		}

		public override FlowNode GetSimulatedNextNode(GetAssistCardEffectNode flowNode)
		{
			return ((ATriggerNodeHandler)(this)).GetNextNodeByPort((FlowOutput)(((GetAssistCardEffectNodeHandler)(this)).SelectOutputPort((GetAssistCardEffectNode)(flowNode))));
		}
	}
}
