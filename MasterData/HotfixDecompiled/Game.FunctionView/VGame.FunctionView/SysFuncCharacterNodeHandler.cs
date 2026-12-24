namespace VGame.FunctionView
{
	public class SysFuncCharacterNodeHandler : AExecTriggerNodeHandler<SysFuncCharacterNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SysFuncCharacterNodeHandler <>4__this;

			public SysFuncCharacterNode flowNode;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SysFuncCharacterNodeHandler sysFuncCharacterNodeHandler = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_007f;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007f;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((SysFuncCharacterNodeHandler)(sysFuncCharacterNodeHandler)).RegisterEvent((SysFuncCharacterNode)(flowNode));
								break;
							}
							IL_007f:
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

		protected override void RegisterCustomPorts(SysFuncCharacterNode flowNode)
		{
			TraceRt.ViewEnter((151410255));
			FlowOutput interact = ((FlowNode)(flowNode)).AddFlowOutput((string)("Interaction"), (string)(""));
			TraceRt.ViewExit();
			flowNode.interact = interact;
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__1))]
		protected unsafe override ETTask ExecAsync(Flow flow, SysFuncCharacterNode flowNode)
		{
			<ExecAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flowNode = flowNode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SysFuncCharacterNodeHandler.<ExecAsync>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public override void OnGraphStoped(SysFuncCharacterNode flowNode)
		{
			((SysFuncCharacterNodeHandler)(this)).OnNodeFinish((SysFuncCharacterNode)(flowNode));
		}

		public void OnNodeFinish(SysFuncCharacterNode flowNode)
		{
			((SysFuncCharacterNodeHandler)(this)).UnRegisterEvent((SysFuncCharacterNode)(flowNode));
		}

		private void RegisterEvent(SysFuncCharacterNode flowNode)
		{
			((EventDispatcherComponent)(flowNode.eventDispatcherComp)).RegisterEvent((Action<Evt_CultivationInteract>)(new Action<Evt_CultivationInteract>(flowNode.OnCultivationInteract)), (((byte)(0))) != 0);
		}

		private void UnRegisterEvent(SysFuncCharacterNode flowNode)
		{
			((EventDispatcherComponent)(flowNode.eventDispatcherComp)).UnRegisterEvent((Action<Evt_CultivationInteract>)(new Action<Evt_CultivationInteract>(flowNode.OnCultivationInteract)));
		}

		public void OnInteract(SysFuncCharacterNode self, Evt_CultivationInteract evtDialogueSelectComplete)
		{
			((SysFuncCharacterNodeHandler)(this)).OnNodeFinish((SysFuncCharacterNode)(self));
		}
	}
}
