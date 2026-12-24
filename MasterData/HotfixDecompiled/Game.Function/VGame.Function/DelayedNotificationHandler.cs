namespace VGame.Function
{
	[FriendOf(typeof(DelayedNotificationComponent))]
	public abstract class DelayedNotificationHandler<T> : IDelayedNotificationHandler where T : IDelayedNotificationData
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Handle>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public IDelayedNotificationData data;

			public DelayedNotificationHandler<T> <>4__this;

			public DelayedNotificationComponent comp;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				DelayedNotificationHandler<T> delayedNotificationHandler = <>4__this;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_00b6;
					}
					if (data is T)
					{
						T val = (T)data;
						delayedNotificationHandler.Comp = comp;
						delayedNotificationHandler.Data = val;
						awaiter = ((ETTask)(delayedNotificationHandler.Handle(comp, val))).GetAwaiter();
						if (!((ETTask)(awaiter)).IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00b6;
					}
					goto end_IL_000e;
					IL_00b6:
					((ETTask)(awaiter)).GetResult();
					end_IL_000e:;
				}
				catch (Exception ex)
				{
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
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

		protected DelayedNotificationComponent Comp;

		protected T Data;

		[AsyncStateMachine(typeof(DelayedNotificationHandler<>.<Handle>d__2))]
		public unsafe ETTask Handle(DelayedNotificationComponent comp, IDelayedNotificationData data)
		{
			<Handle>d__2 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.comp = comp;
			stateMachine.data = data;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&stateMachine.<>t__builder)))->Task;
		}

		protected abstract ETTask Handle(DelayedNotificationComponent comp, T data);

		protected void Continue()
		{
			((DelayedNotificationComponent)(Comp)).EnterOrResumeScope((ENotificationScopeType)((int)Data.ScopeType));
		}
	}
}
