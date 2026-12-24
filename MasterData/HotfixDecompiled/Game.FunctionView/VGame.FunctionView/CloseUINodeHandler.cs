namespace VGame.FunctionView
{
	public class CloseUINodeHandler : AExecTriggerNodeHandler<CloseUINode>, ICloseAbleHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Close>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CloseUINodeHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CloseUINodeHandler closeUINodeHandler = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
							{
								PanelName = closeUINodeHandler.cachedNode.UIName
							};
							TraceRt.ViewEnter((414738123));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_CloseUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00c3;
						}
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c3;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00c3:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CloseUINodeHandler <>4__this;

			public CloseUINode node;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CloseUINodeHandler closeUINodeHandler = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 13 : 11);
					ETTask eTTask = default;
					FlowNode flowNode = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync(((long)ExprUtility.Multiply((node.Delay), (474423589))), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_00ad;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0151;
						default:
							num2 = ((num != (1)) ? 4 : 2);
							continue;
						case 4:
							flowNode = ((ATriggerNodeHandler)(closeUINodeHandler)).GetOutputNode<FlowNode>((FlowOutput)(node.output));
							if (flowNode != null)
							{
								num2 = 12;
								continue;
							}
							goto IL_0268;
						case 12:
							if (flowNode is ICutToNodeBase)
							{
								break;
							}
							goto IL_0268;
						case 3:
							((ETTask)(eTTask)).GetResult();
							goto IL_0117;
						case 10:
							((ETTask)(eTTask)).GetResult();
							if (node.UIName == "LoginPanel")
							{
								num2 = 0;
								continue;
							}
							goto IL_0323;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ad;
						case 7:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
							{
								PanelName = node.UIName
							};
							TraceRt.ViewEnter((ExprUtility.Multiply((1411118015), (-1522904309))));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_CloseUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0151;
						}
						case 9:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							if (node.Delay > 1913848805)
							{
								num2 = 6;
								continue;
							}
							goto IL_0117;
						case 0:
						{
							int num3 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((224286723));
							UIHelper.ShowVideoBg((((byte)num3)) != 0);
							TraceRt.ViewExit();
							goto IL_0323;
						}
						case 1:
							{
								((CloseUINodeHandler)(closeUINodeHandler)).OnExec();
								break;
							}
							IL_00ad:
							num2 = 3;
							continue;
							IL_0151:
							num2 = 10;
							continue;
							IL_0323:
							num2 = 1;
							continue;
							IL_0117:
							num2 = 7;
							continue;
							IL_0268:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnExec>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private unsafe void MoveNext()
			{
				try
				{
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Prepare>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CloseUINodeHandler <>4__this;

			public CloseUINode node;

			public Flow flow;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				CloseUINodeHandler closeUINodeHandler = <>4__this;
				bool flag;
				try
				{
					switch (0)
					{
					default:
					{
						closeUINodeHandler.cachedNode = node;
						FlowOutput output = node.output;
						Flow flow = this.flow;
						TraceRt.ViewEnter((120293945));
						((FlowOutput)(output)).Call((flow));
						TraceRt.ViewExit();
						flag = (((FlowNode)(node)).isPreparing ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
						break;
					}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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

		private CloseUINode cachedNode;

		[AsyncStateMachine(typeof(<Prepare>d__1))]
		public unsafe override ETTask<bool> Prepare(Flow flow, CloseUINode node)
		{
			<Prepare>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CloseUINodeHandler.<Prepare>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__2))]
		protected unsafe override ETTask ExecAsync(Flow flow, CloseUINode node)
		{
			<ExecAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CloseUINodeHandler.<ExecAsync>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnExec>d__3))]
		public unsafe ETTask OnExec()
		{
			<OnExec>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CloseUINodeHandler.<OnExec>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<Close>d__4))]
		public unsafe ETTask Close(AGlobalScriptBase caller, int param = 0)
		{
			<Close>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CloseUINodeHandler.<Close>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
