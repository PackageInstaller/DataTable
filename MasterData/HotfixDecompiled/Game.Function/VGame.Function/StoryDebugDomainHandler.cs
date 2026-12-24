namespace VGame.Function
{
	[SystemDomainHandler(ESystemDomainCategory.Base, ESystemDomainType.StoryDebug)]
	public class StoryDebugDomainHandler : SwitchableSystemDomainHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEnterPostprocess>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoryDebugDomainHandler <>4__this;

			private Scene <clientScene>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryDebugDomainHandler storyDebugDomainHandler = <>4__this;
				try
				{
					int num2 = num switch
					{
						1 => 7, 
						0 => 0, 
						2 => 8, 
						_ => 5, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0153;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0074;
						case 9:
						{
							((ETTask)(eTTask)).GetResult();
							EventSystem eventSystem4 = Singleton<EventSystem>.Instance;
							Scene scene4 = <clientScene>5__2;
							Evt_ShowUIPanel evt_ShowUIPanel3 = new Evt_ShowUIPanel
							{
								PanelName = "DialogueGMPanel"
							};
							TraceRt.ViewEnter((ExprUtility.Multiply((966723371), (1235066147))));
							ETTask eTTask4 = ((EventSystem)(eventSystem4)).PublishAsync((Scene)(scene4), (evt_ShowUIPanel3));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask4)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0147;
						}
						case 6:
						{
							((ETTask)(eTTask)).GetResult();
							EventSystem eventSystem3 = Singleton<EventSystem>.Instance;
							Scene scene3 = <clientScene>5__2;
							Evt_ShowUIPanel evt_ShowUIPanel2 = new Evt_ShowUIPanel
							{
								PanelName = "CAnimDebugPanel"
							};
							TraceRt.ViewEnter((ExprUtility.Add((-427122401), (745157853))));
							ETTask eTTask3 = ((EventSystem)(eventSystem3)).PublishAsync((Scene)(scene3), (evt_ShowUIPanel2));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0074;
						}
						default:
						{
							<clientScene>5__2 = ((Entity)(((SwitchableSystemDomainHandler)(storyDebugDomainHandler)).DomainComp)).ClientScene();
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = <clientScene>5__2;
							Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
							{
								PanelName = "MapLoadingPanel"
							};
							TraceRt.ViewEnter((295656725));
							((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_CloseUIPanel));
							TraceRt.ViewExit();
							EventSystem eventSystem2 = Singleton<EventSystem>.Instance;
							Scene scene2 = <clientScene>5__2;
							Evt_ShowUIPanel evt_ShowUIPanel = new Evt_ShowUIPanel
							{
								PanelName = "StoryEntryDemoPanel"
							};
							TraceRt.ViewEnter((416218942));
							ETTask eTTask2 = ((EventSystem)(eventSystem2)).PublishAsync((Scene)(scene2), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0153;
						}
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0147;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0153:
							num2 = 9;
							continue;
							IL_0147:
							num2 = 6;
							continue;
							IL_0074:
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
					<clientScene>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<clientScene>5__2 = null;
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

		[AsyncStateMachine(typeof(<OnEnterPostprocess>d__0))]
		protected unsafe override ETTask OnEnterPostprocess(SystemDomainSwitchContext context)
		{
			<OnEnterPostprocess>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(StoryDebugDomainHandler.<OnEnterPostprocess>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
