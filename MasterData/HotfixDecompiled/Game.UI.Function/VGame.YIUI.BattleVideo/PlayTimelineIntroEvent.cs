namespace VGame.YIUI.BattleVideo
{
	[Event(SceneType.Current)]
	public sealed class PlayTimelineIntroEvent : AEvent<Evt_PlayTimelineIntro>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Open>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TimelineIntroPlayback playback;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					switch (0)
					{
					default:
						try
						{
							int num2 = ((num == 0) ? 3 : 4);
							ETTask eTTask = default;
							PanelMgr panelMgr = default;
							while (true)
							{
								switch (num2)
								{
								case 1:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								case 0:
									eTTask = ((ETTask)(((PanelMgr)(panelMgr)).OpenPanelAsync<BattleVideoPanel, TimelineIntroPlayback>((TimelineIntroPlayback)(playback), (EWindowOpenOption)(0)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 1;
										continue;
									}
									break;
								default:
									panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
									if (panelMgr != null)
									{
										num2 = 0;
										continue;
									}
									goto end_IL_0050;
								case 2:
									((ETTask)(eTTask)).GetResult();
									goto end_IL_0050;
								case 3:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									break;
								}
								num2 = 2;
								continue;
								end_IL_0050:
								break;
							}
						}
						finally
						{
							int num2 = 1;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < 0)
									{
										num2 = 2;
										continue;
									}
									break;
								case 0:
									playback.Finished = (byte)(1) != 0;
									break;
								case 2:
									if (playback.Close == null)
									{
										num2 = 0;
										continue;
									}
									break;
								}
								break;
							}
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

		protected override void Run(Scene scene, Evt_PlayTimelineIntro args)
		{
			args.Playback.Started = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			((ETTask)(PlayTimelineIntroEvent.Open((TimelineIntroPlayback)(args.Playback)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<Open>d__1))]
		private unsafe static ETTask Open(TimelineIntroPlayback playback)
		{
			<Open>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.playback = playback;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
