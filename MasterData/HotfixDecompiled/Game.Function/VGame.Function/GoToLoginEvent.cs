namespace VGame.Function
{
	[Event(SceneType.Client)]
	public class GoToLoginEvent : AAsyncEvent<Evt_GoToLogin>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 5 : 12);
					ETTask eTTask = default;
					Scene scene2 = default;
					DataAnalysisComponent dataAnalysisComponent2 = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
						case 7:
							num2 = 6;
							continue;
						case 6:
						{
							Scene scene4 = this.scene;
							TraceRt.ViewEnter((263445619));
							ETTask eTTask2 = SceneChangeHelper.GotoLoginAsync((Scene)(scene4), (string)(""));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_0232;
						}
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 11 : 10);
							continue;
						case 1:
						{
							((ETTask)(eTTask)).GetResult();
							Scene scene3 = this.scene;
							if (scene3 == null)
							{
								scene2 = scene3;
								num2 = 3;
							}
							else
							{
								scene2 = scene3;
								num2 = 8;
							}
							continue;
						}
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0232;
						case 4:
							((DataAnalysisComponent)(dataAnalysisComponent2)).ClearOssLogQueue();
							goto case 3;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0265;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
						{
							DataAnalysisComponent dataAnalysisComponent = ((Entity)(scene2)).DataAnalysisComp();
							if (dataAnalysisComponent == null)
							{
								dataAnalysisComponent2 = dataAnalysisComponent;
								num2 = 7;
							}
							else
							{
								dataAnalysisComponent2 = dataAnalysisComponent;
								num2 = 4;
							}
							continue;
						}
						case 11:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0265;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								TssDataReporteHandle.Stop();
								CosTmpKeyHandle.Stop();
								((ConnectorComponent)(((Entity)(this.scene)).GetComponent<ConnectorComponent>())).CloseConnection();
								((SystemDomainComponent)(((Entity)(this.scene)).SystemDomainComp())).ResetPersistentDomainComponents();
								((DungeonComponent)(((Entity)(this.scene)).DungeonComp())).Clear((((byte)(0))) != 0);
								((PlayerComponent)(((Entity)(this.scene)).PlayerComp())).Clear();
								EventSystem eventSystem = Singleton<EventSystem>.Instance;
								Scene scene = this.scene;
								TraceRt.ViewEnter((ExprUtility.Multiply((1578521983), (-1634989685))));
								((EventSystem)(eventSystem)).Publish((Scene)(scene), (default));
								TraceRt.ViewExit();
								break;
							}
							IL_0232:
							num2 = 2;
							continue;
							IL_0265:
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

		[AsyncStateMachine(typeof(<Run>d__0))]
		protected unsafe override ETTask Run(Scene scene, Evt_GoToLogin evt)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GoToLoginEvent.<Run>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
