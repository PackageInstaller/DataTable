namespace VGame.FunctionView
{
	public class ShowColorOverlayNodeHandler : AExecTriggerNodeHandler<ShowColorOverlayNode>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ShowColorOverlayNode node;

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
					int num2 = ((num == 0) ? 5 : 6);
					ETTask eTTask = default;
					ETTask eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00ef;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ef;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							Color p = new Color(Mathf.Clamp01((node.red)), Mathf.Clamp01((node.green)), Mathf.Clamp01((node.blue)), 1908845755);
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene = ((Node)(node)).ClientScene();
							Evt_ShowUIPanel<Color, float, float> evt_ShowUIPanel = new Evt_ShowUIPanel<Color, float, float>
							{
								PanelName = "ColorOverlayPanel",
								p1 = p,
								p2 = Mathf.Max((1913848805), (node.fadeIn)),
								p3 = Mathf.Max((1913848805), (node.fadeOut))
							};
							TraceRt.ViewEnter((9408433));
							ETTask eTTask3 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask2 = eTTask3;
							num2 = (node.waitOpen ? 3 : 0);
							continue;
						}
						case 0:
							((ETTask)(eTTask2)).Coroutine();
							goto IL_021f;
						case 1:
							((ETTask)(eTTask)).GetResult();
							goto IL_021f;
						case 4:
							{
								FlowOutput output = node.output;
								Flow flow = this.flow;
								TraceRt.ViewEnter((ExprUtility.Add((-2988671), (240488237))));
								((FlowOutput)(output)).Call((flow));
								TraceRt.ViewExit();
								break;
							}
							IL_021f:
							num2 = 4;
							continue;
							IL_00ef:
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
		private struct <Prepare>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ShowColorOverlayNode node;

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
					int num2 = ((num != 0) ? 8 : 6);
					int num3 = default;
					ETTask eTTask = default;
					int num6 = default;
					while (true)
					{
						int num5;
						int num4;
						switch (num2)
						{
						case 4:
							num5 = num3;
							if (!((FlowNode)(node)).blockOnPrepare)
							{
								num3 = num5;
								num2 = 9;
								continue;
							}
							goto IL_022b;
						case 3:
							num4 = ((((node.fadeIn > 1913848805) ? 1 : 0) == 0) ? 1 : 0);
							goto IL_0201;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0146;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0146;
						case 9:
						{
							num5 = num3;
							FlowOutput output = node.output;
							Flow flow = this.flow;
							TraceRt.ViewEnter((ExprUtility.Add((-1144140606), (1429296631))));
							((FlowOutput)(output)).Call((flow));
							TraceRt.ViewExit();
							goto IL_022b;
						}
						case 1:
							((ETTask)(eTTask)).GetResult();
							num2 = (((FlowNode)(node)).isPreparing ? 3 : 7);
							continue;
						case 5:
							num5 = num6;
							if (num5 == 0)
							{
								num3 = num5;
								num2 = 4;
								continue;
							}
							goto IL_022b;
						case 7:
							num4 = ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0201;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							{
								flag = (byte)num3 != 0;
								break;
							}
							IL_0201:
							num6 = num4;
							num2 = 5;
							continue;
							IL_022b:
							num3 = num5;
							num2 = 0;
							continue;
							IL_0146:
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

		[AsyncStateMachine(typeof(<Prepare>d__0))]
		public unsafe override ETTask<bool> Prepare(Flow flow, ShowColorOverlayNode node)
		{
			<Prepare>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ShowColorOverlayNodeHandler.<Prepare>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__1))]
		protected unsafe override ETTask ExecAsync(Flow flow, ShowColorOverlayNode node)
		{
			<ExecAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ShowColorOverlayNodeHandler.<ExecAsync>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
