namespace VGame.Function.NewbieGuide
{
	[SystemDomainHandler(ESystemDomainCategory.Base, ESystemDomainType.Newbie)]
	public class NewbieDomainHandler : SwitchableSystemDomainHandler
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public bool bLoadFinish;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEnterPreprocess>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieDomainHandler <>4__this;

			private <>c__DisplayClass1_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieDomainHandler newbieDomainHandler = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 6 : 1);
					ETTask eTTask = default;
					PlayerComponent playerComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							((ETTask)(eTTask)).GetResult();
							goto IL_0331;
						case 3:
							eTTask = ((ETTask)(((TimerComponent)(Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								break;
							}
							goto IL_0214;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0087;
						case 5:
							if (<>8__1.bLoadFinish)
							{
								goto end_IL_0037;
							}
							num2 = 3;
							break;
						case 9:
							((ETTask)(NewbieHelper.NewbieEnterGame((System.Action)(new System.Action(LoadFinish))))).Coroutine();
							goto IL_0331;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 11:
							if (!((PlayerComponent)(playerComponent)).bFromLogin)
							{
								goto IL_0090;
							}
							num2 = 9;
							break;
						case 12:
							<>8__1 = new <>c__DisplayClass1_0();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								break;
							}
							goto IL_0087;
						case 4:
							((ETTask)(eTTask)).GetResult();
							playerComponent = ((Entity)(((SwitchableSystemDomainHandler)(newbieDomainHandler)).DomainComp)).PlayerComp();
							<>8__1.bLoadFinish = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							if (playerComponent != null)
							{
								num2 = 11;
								break;
							}
							goto IL_0090;
						default:
							num2 = ((num != (1)) ? 12 : 8);
							break;
						case 7:
						{
							int num3 = ((LocalStorageComponent)(((Entity)(((SwitchableSystemDomainHandler)(newbieDomainHandler)).DomainComp)).LocalStorageComp())).GetIntGlobalPref((string)("[Newbie]_PrefaceProgress"), (0));
							<>8__1.bLoadFinish = (byte)(1) != 0;
							((ETTask)(NewbieHelper.OnPlayStory((2000101), (num3), (System.Action)(null)))).Coroutine();
							goto IL_0331;
						}
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0214;
						case 10:
							{
								num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							}
							IL_0087:
							num2 = 4;
							break;
							IL_0331:
							num2 = 5;
							break;
							IL_0090:
							num2 = 7;
							break;
							IL_0214:
							num2 = 0;
							break;
						}
						continue;
						end_IL_0037:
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
				void LoadFinish()
				{
					((<>c__DisplayClass1_0)(object)this).bLoadFinish = (byte)(1) != 0;
				}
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

		public override LoadingConfig GetLoadingConfig(SystemDomainSwitchContext context)
		{
			return new LoadingConfig
			{
				UIPath = string.Empty,
				OverrideSceneLevel = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0),
				OverrideSystemLevel = ((byte)(1) != 0)
			};
		}

		[AsyncStateMachine(typeof(<OnEnterPreprocess>d__1))]
		protected unsafe override ETTask OnEnterPreprocess(SystemDomainSwitchContext context)
		{
			<OnEnterPreprocess>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(NewbieDomainHandler.<OnEnterPreprocess>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
