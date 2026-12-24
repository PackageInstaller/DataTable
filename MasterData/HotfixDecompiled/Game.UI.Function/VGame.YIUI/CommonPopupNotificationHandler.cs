namespace VGame.YIUI
{
	[DelayedNotificationHandler]
	public class CommonPopupNotificationHandler : DelayedNotificationHandler<CommonPopupNotification>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Handle>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CommonPopupNotification data;

			public CommonPopupNotificationHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CommonPopupNotificationHandler CS$<>8__locals3 = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							num2 = ((((CommonPopupNotification)(data)).PopupData.Callback == null) ? 0 : 2);
							continue;
						case 1:
							((ETTask)(eTTask)).GetResult();
							num2 = ((((CommonPopupNotification)(data)).PopupData != null) ? 5 : 8);
							continue;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ad;
						case 8:
							((DelayedNotificationHandler<CommonPopupNotification>)(CS$<>8__locals3)).Continue();
							break;
						case 2:
						{
							CommonPopupData commonPopupData2 = ((CommonPopupNotification)(data)).PopupData;
							commonPopupData2.Callback = (Action<CommonPopupCallbackData>)Delegate.Combine(commonPopupData2.Callback, (Action<CommonPopupCallbackData>)((CommonPopupCallbackData _) =>
							{
								((DelayedNotificationHandler<CommonPopupNotification>)(CS$<>8__locals3)).Continue();
							}));
							goto IL_0103;
						}
						case 0:
							((CommonPopupNotification)(data)).PopupData.Callback = (CommonPopupCallbackData _) =>
							{
								((DelayedNotificationHandler<CommonPopupNotification>)(CS$<>8__locals3)).Continue();
							};
							goto IL_0103;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_01ad;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							{
								CommonPopupData commonPopupData = ((CommonPopupNotification)(data)).PopupData;
								TraceRt.ViewEnter((522704444));
								UIHelper.ShowCommonPopup((CommonPopupData)(commonPopupData));
								TraceRt.ViewExit();
								break;
							}
							IL_0103:
							num2 = 7;
							continue;
							IL_01ad:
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
		protected unsafe override ETTask Handle(DelayedNotificationComponent comp, CommonPopupNotification data)
		{
			<Handle>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
