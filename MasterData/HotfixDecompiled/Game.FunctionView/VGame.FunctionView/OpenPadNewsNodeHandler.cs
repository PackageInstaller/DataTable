namespace VGame.FunctionView
{
	public class OpenPadNewsNodeHandler : AExecTriggerNodeHandler<OpenPadNewsNode>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public OpenPadNewsNodeHandler <>4__this;

			public OpenPadNewsNode node;

			internal void <ExecAsync>b__0(Evt_HideNewsGroup param)
			{
				((OpenPadNewsNodeHandler)(<>4__this)).OnNextMsg((OpenPadNewsNode)(node), (param));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public OpenPadNewsNodeHandler <>4__this;

			public OpenPadNewsNode node;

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
					int num2 = ((num != 0) ? 2 : 0);
					<>c__DisplayClass2_0 obj = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							obj = new <>c__DisplayClass2_0();
							obj.<>4__this = <>4__this;
							obj.node = node;
							if (!((FlowNode)(obj.node)).isPreparing)
							{
								num2 = 4;
								continue;
							}
							break;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_005f;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_CloseFullScreenBlockUI evt_CloseFullScreenBlockUI = new Evt_CloseFullScreenBlockUI((EUILayer)(0));
							TraceRt.ViewEnter((ExprUtility.Multiply((-319284765), (-1025305152))));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CloseFullScreenBlockUI));
							TraceRt.ViewExit();
							obj.node.cachedFlow = flow;
							obj.node._onNextMsgHandler = obj.<ExecAsync>b__0;
							((EventDispatcherComponent)(obj.node.eventDispatcherComp)).RegisterEvent((Action<Evt_HideNewsGroup>)(obj.node._onNextMsgHandler), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							eTTask = ((ETTask)(PadOpenHelper.OpenPadNewsAsync((1), (new Evt_ShowNewsGroup
							{
								NewsGroupId = obj.node.NewsGroupId
							}), (string)(obj.node.PadPanel)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_005f;
						}
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_005f:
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

		public override void OnGraphStarted(OpenPadNewsNode flowNode)
		{
			flowNode.eventDispatcherComp = ((Entity)(((Node)(flowNode)).ClientScene())).GetComponent<EventDispatcherComponent>();
		}

		public override void OnGraphStoped(OpenPadNewsNode flowNode)
		{
			((OpenPadNewsNodeHandler)(this)).OnNodeFinish((OpenPadNewsNode)(flowNode), (((byte)(1))) != 0);
		}

		[AsyncStateMachine(typeof(<ExecAsync>d__2))]
		protected unsafe override ETTask ExecAsync(Flow flow, OpenPadNewsNode node)
		{
			<ExecAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.flow = flow;
			obj.node = node;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(OpenPadNewsNodeHandler.<ExecAsync>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnNodeFinish(OpenPadNewsNode node, bool stopped = false)
		{
			((EventDispatcherComponent)(node.eventDispatcherComp)).UnRegisterEvent((Action<Evt_HideNewsGroup>)(node._onNextMsgHandler));
			Story story = ((Node)(node)).GraphAgent<Story>();
			int num = ((Story)(story)).StoryId;
			TraceRt.ViewEnter((197458257));
			string text = ((Node)(node)).name;
			TraceRt.ViewExit();
			Log.LogInfo((string)("OpenPadNewsNode OnNodeFinish storyID={0} {1}"), (num), (string)(text));
		}

		public void OnNextMsg(OpenPadNewsNode node, Evt_HideNewsGroup param)
		{
			((OpenPadNewsNodeHandler)(this)).OnNodeFinish((OpenPadNewsNode)(node), (((byte)(0))) != 0);
			FlowOutput output = node.output;
			Flow cachedFlow = node.cachedFlow;
			TraceRt.ViewEnter((166444385));
			((FlowOutput)(output)).Call((cachedFlow));
			TraceRt.ViewExit();
		}
	}
}
