namespace VGame.Function
{
	[Event(SceneType.Client)]
	public class PVPMatchSuccessEvent_Handler : AEvent<PVPMatchSuccessEvent>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public Scene scene;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask awaiter = default;
					while (true)
					{
						switch (num2)
						{
						default:
							awaiter = ((ETTask)(((PVPArenaComponent)(((Entity)(scene)).PVPArenaComp())).OnMatchSuccess())).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_004c;
						case 3:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004c;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 1:
							{
								((ETTask)(awaiter)).GetResult();
								break;
							}
							IL_004c:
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
					Exception exception = ex;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[AsyncStateMachine(typeof(<Run>d__0))]
		protected override void Run(Scene scene, PVPMatchSuccessEvent args)
		{
			<Run>d__0 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.scene = scene;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}
	}
}
