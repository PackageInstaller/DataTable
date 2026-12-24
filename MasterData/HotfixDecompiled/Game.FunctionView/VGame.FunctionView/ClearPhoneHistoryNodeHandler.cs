namespace VGame.FunctionView
{
	public class ClearPhoneHistoryNodeHandler : AExecTriggerNodeHandler<ClearPhoneHistoryNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ClearPhoneHistoryNode node;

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
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00c5;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c5;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (((FlowNode)(node)).isPreparing ? 1 : 0) == 0;
								break;
							}
							IL_00c5:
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

		[AsyncStateMachine(typeof(<Prepare>d__0))]
		public unsafe override ETTask<bool> Prepare(Flow flow, ClearPhoneHistoryNode node)
		{
			<Prepare>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ClearPhoneHistoryNodeHandler.<Prepare>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void Exec(Flow flow, ClearPhoneHistoryNode node)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((FlowNode)(node)).isPreparing)
					{
						return;
					}
					break;
				case 1:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene clientScene = YIUIComponent.ClientScene;
					TraceRt.ViewEnter((ExprUtility.Add((-194795518), (626205943))));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (default));
					TraceRt.ViewExit();
					Log.Info((string)("[ClearPhoneHistoryNode] 已发出清空手机聊天记录事件"));
					FlowOutput output = node.output;
					TraceRt.ViewEnter((381533048));
					((FlowOutput)(output)).Call((flow));
					TraceRt.ViewExit();
					return;
				}
				}
				num = 1;
			}
		}
	}
}
