namespace VGame.YIUI
{
	[DelayedNotificationHandler]
	[FriendOf(typeof(DelayedNotificationComponent))]
	public class PresentationSequenceHandler : DelayedNotificationHandler<PresentationSequenceNotification>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Handle>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DelayedNotificationComponent comp;

			public PresentationSequenceNotification data;

			public PresentationSequenceHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PresentationSequenceHandler presentationSequenceHandler = <>4__this;
				try
				{
					PresentationContext presentationContext = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						presentationContext = new PresentationContext
						{
							Comp = comp,
							Scope = comp.CurrentScope,
							Generation = comp.Generation
						};
					}
					try
					{
						int num2 = ((num != 0) ? 1 : 0);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00ae;
							default:
								eTTask = ((ETTask)(((PresentationSequence)(((PresentationSequenceNotification)(data)).Sequence)).Run((PresentationContext)(presentationContext)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_00ae;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00ae:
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
						default:
						{
							Exception ex2 = ex;
							Log.LogError((string)("[Presentation] 序列执行异常: seq={0}, msg={1}"), (string)(((PresentationSequence)(((PresentationSequenceNotification)(data)).Sequence)).DebugName), (string)(ex2.Message));
							break;
						}
						}
					}
					finally
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 1:
								((DelayedNotificationHandler<PresentationSequenceNotification>)(presentationSequenceHandler)).Continue();
								break;
							default:
								if (num < 0)
								{
									num2 = 1;
									continue;
								}
								break;
							}
							break;
						}
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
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

		[AsyncStateMachine(typeof(<Handle>d__0))]
		protected unsafe override ETTask Handle(DelayedNotificationComponent comp, PresentationSequenceNotification data)
		{
			<Handle>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.comp = comp;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
