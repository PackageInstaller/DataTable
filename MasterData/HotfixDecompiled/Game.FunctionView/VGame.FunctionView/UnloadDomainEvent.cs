namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class UnloadDomainEvent : AAsyncEvent<Evt_UnloadSystemDomainResources>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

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
					UILoadingComponent uILoadingComponent2 = default;
					YIUIComponent yIUIComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0151;
						default:
							eTTask = ((AsyncOperation)(Resources.UnloadUnusedAssets())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0151;
						case 0:
						case 8:
							num2 = 7;
							continue;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							((UILoadingComponent)(uILoadingComponent2)).TrimDynamicFontAtlasesIfCovered();
							goto case 0;
						case 2:
						{
							UILoadingComponent uILoadingComponent = ((YIUIComponent)(yIUIComponent)).GetUIComponent<UILoadingComponent>();
							if (uILoadingComponent == null)
							{
								uILoadingComponent2 = uILoadingComponent;
								num2 = 8;
							}
							else
							{
								uILoadingComponent2 = uILoadingComponent;
								num2 = 1;
							}
							continue;
						}
						case 3:
						{
							((ETTask)(eTTask)).GetResult();
							YIUIComponent instance = YIUIComponent.Instance;
							if (instance == null)
							{
								yIUIComponent = instance;
								num2 = 0;
							}
							else
							{
								yIUIComponent = instance;
								num2 = 2;
							}
							continue;
						}
						case 7:
							{
								ShaderPreLoader.InvalidateWarmedVariants((string)("切系统后卸载未使用资源"));
								break;
							}
							IL_0151:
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

		[AsyncStateMachine(typeof(<Run>d__0))]
		protected unsafe override ETTask Run(Scene scene, Evt_UnloadSystemDomainResources args)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(UnloadDomainEvent.<Run>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
