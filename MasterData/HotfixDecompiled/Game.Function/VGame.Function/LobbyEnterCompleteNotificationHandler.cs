namespace VGame.Function
{
	[DelayedNotificationHandler]
	public class LobbyEnterCompleteNotificationHandler : DelayedNotificationHandler<LobbyEnterCompleteNotificationData>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Handle>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LobbyEnterCompleteNotificationData data;

			private Scene <scene>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 7 : 6);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 11:
						{
							EventSystem eventSystem2 = Singleton<EventSystem>.Instance;
							Scene scene2 = <scene>5__2;
							Evt_ShowUIPanel evt_ShowUIPanel = new Evt_ShowUIPanel
							{
								PanelName = "LobbyPanel"
							};
							TraceRt.ViewEnter((117993324));
							ETTask eTTask3 = ((EventSystem)(eventSystem2)).PublishAsync((Scene)(scene2), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								break;
							}
							goto IL_020d;
						}
						case 0:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 9:
							if (!((LobbyEnterCompleteNotificationData)(data)).SkipLobbyStory)
							{
								num2 = 3;
								break;
							}
							goto IL_0161;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0110;
						case 1:
							Log.LogError((string)("[Lobby] 大厅进场完成通知派发时 ClientScene 为空，无法播放大厅剧情"));
							goto end_IL_0030;
						case 2:
							((ETTask)(eTTask)).GetResult();
							goto IL_0161;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_020d;
						case 12:
							if (!((LobbyEnterCompleteNotificationData)(data)).SkipLobbyPanel)
							{
								num2 = 11;
								break;
							}
							goto end_IL_0030;
						default:
							num2 = ((num != (1)) ? 5 : 4);
							break;
						case 3:
						{
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = <scene>5__2;
							TraceRt.ViewEnter((145025613));
							ETTask eTTask2 = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								break;
							}
							goto IL_0110;
						}
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 10:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0030;
						case 5:
							{
								<scene>5__2 = SceneUtil.FirstClientScene();
								num2 = ((<scene>5__2 != null) ? 9 : 1);
								break;
							}
							IL_0110:
							num2 = 2;
							break;
							IL_020d:
							num2 = 10;
							break;
							IL_0161:
							num2 = 12;
							break;
						}
						continue;
						end_IL_0030:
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
					<scene>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<scene>5__2 = null;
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
		protected unsafe override ETTask Handle(DelayedNotificationComponent comp, LobbyEnterCompleteNotificationData data)
		{
			<Handle>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LobbyEnterCompleteNotificationHandler.<Handle>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
