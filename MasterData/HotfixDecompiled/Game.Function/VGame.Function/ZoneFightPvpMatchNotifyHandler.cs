namespace VGame.Function
{
	[MessageHandler(SceneType.Client)]
	public class ZoneFightPvpMatchNotifyHandler : MessageHandler<Scene, ZoneFightPvpMatchNotify>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			public ZoneFightPvpMatchNotify resp;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 7 : 12);
					PVPArenaComponent pVPArenaComponent = default;
					RetInfo retInfo = default;
					int num3 = default;
					int num5 = default;
					ETTask eTTask = default;
					while (true)
					{
						int num4;
						switch (num2)
						{
						case 6:
							if (((PVPArenaComponent)(pVPArenaComponent)).GetCurrentPhase() == (EPVPArenaPhase)(11))
							{
								num2 = 3;
								continue;
							}
							goto IL_00be;
						case 0:
						{
							RetInfo retInfo2 = ((ZoneFightPvpMatchNotify)(resp)).RetInfo;
							if (retInfo2 == null)
							{
								retInfo = retInfo2;
								num2 = 11;
							}
							else
							{
								retInfo = retInfo2;
								num2 = 1;
							}
							continue;
						}
						case 1:
							num4 = ((RetInfo)(retInfo)).RetCode;
							goto IL_02ef;
						case 10:
							num3 = num5;
							Log.LogInfo((string)("[PVPResume][MatchNotify] recv ret={0} phase={1} mode={2}"), (num3), ((int)((PVPArenaComponent)(pVPArenaComponent)).GetCurrentPhase()), (EPVPGameMode)((int)((PVPArenaComponent)(pVPArenaComponent)).GameMode));
							num2 = ((num3 == 0) ? 9 : 2);
							continue;
						default:
							pVPArenaComponent = ((Entity)(scene)).PVPArenaComp();
							num2 = ((pVPArenaComponent != null) ? 0 : 4);
							continue;
						case 3:
							((ETTask)(((PVPInviteComponent)(((PVPArenaComponent)(pVPArenaComponent)).InviteComp())).RollbackReadyOnStartFailed())).Coroutine();
							goto IL_00be;
						case 11:
							num4 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_02ef;
						case 8:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							Log.LogError((string)("[PVP][Network] MatchNotify: PVPArenaComponent 缺失，非 PVP 流程，忽略"));
							break;
						case 2:
							Log.LogWarning((string)("[PVP][Network] 匹配失败, retCode: {0}"), (num3));
							if (((PVPArenaComponent)(pVPArenaComponent)).GameMode == (EPVPGameMode)2)
							{
								num2 = 6;
								continue;
							}
							goto IL_00be;
						case 9:
							Log.LogWarning((string)("[PVP][Network] MatchNotify 带成功码，与约定（仅下发失败）不符，忽略该包"));
							break;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e7;
						case 5:
							((PVPArenaComponent)(pVPArenaComponent)).OnMatchFailed((string)(""));
							NetWorkUtils.ShowErrorMessageFromServer((string)(""), (num3), (Scene)(scene), (System.Action)(null));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_00e7;
						case 13:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00be:
							num2 = 5;
							continue;
							IL_00e7:
							num2 = 13;
							continue;
							IL_02ef:
							num5 = num4;
							num2 = 10;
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
		protected unsafe override ETTask Run(Scene scene, ZoneFightPvpMatchNotify resp)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.resp = resp;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ZoneFightPvpMatchNotifyHandler.<Run>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
