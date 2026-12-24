namespace VGame.Function
{
	[MessageHandler(SceneType.Client)]
	public class ZoneFightPvpGameEndNotifyHandler : MessageHandler<Scene, ZoneFightPvpGameEndNotify>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			private Scene <currentScene>5__2;

			private bool <hasLockstep>5__3;

			private bool <localFallback>5__4;

			private bool <lockstepOver>5__5;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 13 : 25);
					ref <Run>d__0 reference6 = default;
					int num6 = default;
					ref <Run>d__0 reference2 = default;
					FSPComponent fSPComponent = default;
					PVPArenaComponent pVPArenaComponent = default;
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					ref <Run>d__0 reference4 = default;
					ref <Run>d__0 reference = default;
					int num3 = default;
					while (true)
					{
						ref <Run>d__0 reference5;
						int num5;
						ref <Run>d__0 reference3;
						int num4;
						switch (num2)
						{
						case 15:
							reference6.<lockstepOver>5__5 = (byte)num6 != 0;
							if (!<localFallback>5__4)
							{
								num2 = 23;
								continue;
							}
							goto IL_042a;
						case 9:
							reference5 = ref reference2;
							num5 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_053e;
						case 1:
							((FSPComponent)(fSPComponent)).Close();
							goto case 26;
						case 24:
							pVPArenaComponent = ((Entity)(this.scene)).PVPArenaComp();
							if (pVPArenaComponent != null)
							{
								num2 = 12;
								continue;
							}
							goto IL_042a;
						case 26:
							num2 = 7;
							continue;
						case 23:
							if (!<lockstepOver>5__5)
							{
								num2 = 17;
								continue;
							}
							goto IL_042a;
						case 3:
						{
							Log.LogInfo((string)("[PVP] 对战结束，本地已分出胜负，停帧同步"));
							Scene scene = <currentScene>5__2;
							TraceRt.ViewEnter((ExprUtility.Xor((2031856997), (2033720727))));
							BattleAPI.EndLockstepGame((Scene)(scene));
							TraceRt.ViewExit();
							FSPComponent fSPComponent2 = ((Entity)(<currentScene>5__2)).GetComponent<FSPComponent>();
							if (fSPComponent2 == null)
							{
								fSPComponent = fSPComponent2;
								num2 = 26;
							}
							else
							{
								fSPComponent = fSPComponent2;
								num2 = 1;
							}
							continue;
						}
						case 16:
							reference5 = ref reference2;
							num5 = (BattleAPI.IsLockstepOver((Scene)(<currentScene>5__2)) ? 1 : 0);
							goto IL_053e;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 27 : 10);
							continue;
						case 8:
							num2 = ((!<lockstepOver>5__5) ? 19 : 3);
							continue;
						case 19:
						{
							Scene scene2 = <currentScene>5__2;
							TraceRt.ViewEnter((179336770));
							BattleAPI.LockstepFallbackOrAbort((Scene)(scene2), (string)("offline"));
							TraceRt.ViewExit();
							goto case 26;
						}
						case 7:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 20;
								continue;
							}
							goto IL_02f6;
						case 4:
							num2 = (<hasLockstep>5__3 ? 11 : 22);
							continue;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 18:
							Log.LogInfo((string)("[PVP] 对战结束，已在本地继续打，忽略"));
							break;
						case 5:
							((ETTask<bool>)(eTTask2)).GetResult();
							goto IL_042a;
						case 17:
							if (!<hasLockstep>5__3 || !PvpFallbackSwitch.Enabled)
							{
								num2 = 24;
								continue;
							}
							goto IL_042a;
						case 13:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_036f;
						case 11:
							num2 = (<localFallback>5__4 ? 18 : 8);
							continue;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02f6;
						case 27:
							Log.LogInfo((string)("[PVP][Network] 对战结束"));
							<currentScene>5__2 = ((Scene)(this.scene)).CurrentScene();
							<hasLockstep>5__3 = BattleAPI.HasLockstep((Scene)(<currentScene>5__2));
							if (<hasLockstep>5__3)
							{
								reference4 = ref this;
								num2 = 21;
							}
							else
							{
								reference4 = ref this;
								num2 = 14;
							}
							continue;
						case 20:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 14:
							reference3 = ref reference4;
							num4 = 0;
							goto IL_0512;
						case 22:
							Log.LogWarning((string)("[PVP] 对战结束但 LockStepComponent 未创建，跳过"));
							break;
						case 21:
							reference3 = ref reference4;
							num4 = (BattleAPI.IsLockstepLocalFallback((Scene)(<currentScene>5__2)) ? 1 : 0);
							goto IL_0512;
						case 12:
							eTTask2 = ((ETTask<bool>)(((PVPArenaComponent)(pVPArenaComponent)).ReportAbandonedBattleAsync())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_036f;
						case 6:
							reference.<localFallback>5__4 = (byte)num3 != 0;
							if (<hasLockstep>5__3)
							{
								reference2 = ref this;
								num2 = 16;
							}
							else
							{
								reference2 = ref this;
								num2 = 9;
							}
							continue;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_042a:
							num2 = 4;
							continue;
							IL_0512:
							num3 = num4;
							reference = ref reference3;
							num2 = 6;
							continue;
							IL_036f:
							num2 = 5;
							continue;
							IL_053e:
							num6 = num5;
							reference6 = ref reference5;
							num2 = 15;
							continue;
							IL_02f6:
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
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<currentScene>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<currentScene>5__2 = null;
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
		protected unsafe override ETTask Run(Scene scene, ZoneFightPvpGameEndNotify resp)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ZoneFightPvpGameEndNotifyHandler.<Run>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
