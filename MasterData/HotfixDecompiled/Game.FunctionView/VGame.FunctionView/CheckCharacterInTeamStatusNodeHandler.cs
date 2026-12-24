namespace VGame.FunctionView
{
	public class CheckCharacterInTeamStatusNodeHandler : AExecTriggerNodeHandler<CheckCharacterInTeamStatusNode>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public CheckCharacterInTeamStatusNodeHandler <>4__this;

			public CheckCharacterInTeamStatusNode flowNode;

			internal FlowOutput <ExecAsync>b__0()
			{
				return ((CheckCharacterInTeamStatusNodeHandler)(<>4__this)).SelectOutputPort((CheckCharacterInTeamStatusNode)(flowNode));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CheckCharacterInTeamStatusNodeHandler <>4__this;

			public CheckCharacterInTeamStatusNode flowNode;

			private <>c__DisplayClass3_0 <>8__1;

			public Flow flow;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CheckCharacterInTeamStatusNodeHandler checkCharacterInTeamStatusNodeHandler = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					FlowOutput flowOutput2 = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							break;
						default:
							<>8__1 = new <>c__DisplayClass3_0();
							<>8__1.<>4__this = <>4__this;
							<>8__1.flowNode = flowNode;
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_005d;
						case 5:
						{
							FlowOutput flowOutput3 = flowOutput2;
							Flow flow = this.flow;
							TraceRt.ViewEnter((0x46C880C2 ^ 1391791739));
							((FlowOutput)(flowOutput3)).Call((flow));
							TraceRt.ViewExit();
							break;
						}
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
						{
							((ETTask)(eTTask)).GetResult();
							FlowOutput flowOutput = ((ATriggerNodeHandler)(checkCharacterInTeamStatusNodeHandler)).ResolveOutputPort((FlowNode)(<>8__1.flowNode), (Func<FlowOutput>)((Func<FlowOutput>)(() => ((CheckCharacterInTeamStatusNodeHandler)(<>8__1.<>4__this)).SelectOutputPort((CheckCharacterInTeamStatusNode)(<>8__1.flowNode)))));
							if (flowOutput == null)
							{
								flowOutput2 = flowOutput;
								num2 = 3;
							}
							else
							{
								flowOutput2 = flowOutput;
								num2 = 5;
							}
							continue;
						}
						case 0:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_005d;
							}
							IL_005d:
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
				<>1__state = -2;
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

		protected override bool RegisterDefaultOutput => (byte)(0) != 0;

		protected override void RegisterCustomPorts(CheckCharacterInTeamStatusNode flowNode)
		{
			TraceRt.ViewEnter((217042102));
			FlowOutput normalOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)("正常"), (string)(""));
			TraceRt.ViewExit();
			flowNode.normalOutput = normalOutput;
			TraceRt.ViewEnter((110959645));
			FlowOutput leaveOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)("离队"), (string)(""));
			TraceRt.ViewExit();
			flowNode.leaveOutput = leaveOutput;
			TraceRt.ViewEnter((424012073));
			FlowOutput substituteOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)("替代物"), (string)(""));
			TraceRt.ViewExit();
			flowNode.substituteOutput = substituteOutput;
			TraceRt.ViewEnter((35041106));
			FlowOutput otherOutput = ((FlowNode)(flowNode)).AddFlowOutput((string)("其他"), (string)(""));
			TraceRt.ViewExit();
			flowNode.otherOutput = otherOutput;
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__3))]
		protected unsafe override ETTask ExecAsync(Flow flow, CheckCharacterInTeamStatusNode flowNode)
		{
			<ExecAsync>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.flowNode = flowNode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CheckCharacterInTeamStatusNodeHandler.<ExecAsync>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private FlowOutput SelectOutputPort(CheckCharacterInTeamStatusNode flowNode)
		{
			int num = 2;
			IPCharacterEnum iPCharacterEnum = default;
			IStoryDataProvider storyDataProvider = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					iPCharacterEnum = flowNode.CharacterIP;
					goto IL_00c5;
				default:
					storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
					num = ((storyDataProvider != null) ? 3 : 1);
					break;
				case 5:
					num = (((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((IPCharacterEnum)((int)iPCharacterEnum)) ? 6 : 4);
					break;
				case 7:
					iPCharacterEnum = ((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition(((int)flowNode.Position));
					goto IL_00c5;
				case 4:
					return flowNode.otherOutput;
				case 3:
					num = ((flowNode.Position != (Position)(4)) ? 7 : 0);
					break;
				case 1:
					return flowNode.otherOutput;
				case 6:
					{
						cfg.Cultivation.EFormInTeam eFormInTeam = ((IStoryDataProvider)(storyDataProvider)).GetCharacterTeamStateByIP((IPCharacterEnum)((int)iPCharacterEnum));
						return ((CheckCharacterInTeamStatusNodeHandler)(this)).GetOutputByTeamState((CheckCharacterInTeamStatusNode)(flowNode), (cfg.Cultivation.EFormInTeam)((int)eFormInTeam));
					}
					IL_00c5:
					num = 5;
					break;
				}
			}
		}

		public override FlowNode GetSimulatedNextNode(CheckCharacterInTeamStatusNode flowNode)
		{
			return ((ATriggerNodeHandler)(this)).GetNextNodeByPort((FlowOutput)(((CheckCharacterInTeamStatusNodeHandler)(this)).SelectOutputPort((CheckCharacterInTeamStatusNode)(flowNode))));
		}

		private FlowOutput GetOutputByTeamState(CheckCharacterInTeamStatusNode flowNode, cfg.Cultivation.EFormInTeam teamState)
		{
			return (teamState switch
			{
				cfg.Cultivation.EFormInTeam.Exit => 0, 
				cfg.Cultivation.EFormInTeam.Normal => 2, 
				cfg.Cultivation.EFormInTeam.TemporarilyOut => 1, 
				_ => 3, 
			}) switch
			{
				0 => flowNode.leaveOutput, 
				1 => flowNode.substituteOutput, 
				3 => flowNode.otherOutput, 
				_ => flowNode.normalOutput, 
			};
		}
	}
}
