namespace VGame.Function
{
	[Event(SceneType.Client)]
	public class PVPArenaResumeHandler : AAsyncEvent<Evt_LoginData>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Evt_LoginData evt;

			public Scene scene;

			private PVPArenaComponent <arena>5__2;

			private PVPInviteComponent <invite>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = num switch
					{
						2 => 16, 
						1 => 14, 
						0 => 11, 
						3 => 3, 
						_ => 0, 
					};
					ETTask<bool> eTTask2 = default;
					ETTask eTTask = default;
					EPVPArenaPhase ePVPArenaPhase = default;
					BattleResumeData battleResumeData = default;
					object obj2 = default;
					int num3 = default;
					int num5 = default;
					DungeonComponent dungeonComponent2 = default;
					while (true)
					{
						int num4;
						int num6;
						object obj;
						bool flag;
						switch (num2)
						{
						case 36:
							<invite>5__3 = null;
							goto IL_0237;
						case 12:
							<arena>5__2 = ((Entity)(scene)).PVPArenaComp();
							if (<arena>5__2 == null)
							{
								break;
							}
							num2 = 21;
							continue;
						case 22:
							eTTask2 = ((ETTask<bool>)(((PVPInviteComponent)(<invite>5__3)).RequestRoomInfo())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 30;
								continue;
							}
							goto IL_0180;
						case 16:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0111;
						case 7:
							if (((Entity)(scene)).SystemDomainComp() == null)
							{
								break;
							}
							num2 = 12;
							continue;
						case 32:
							num4 = (SceneUtil.IsInBattle() ? 1 : 0);
							goto IL_06eb;
						case 35:
							ePVPArenaPhase = ((PVPArenaComponent)(<arena>5__2)).GetCurrentPhase();
							if (ePVPArenaPhase != (EPVPArenaPhase)7)
							{
								num2 = 29;
								continue;
							}
							goto IL_05af;
						case 27:
							eTTask = ((ETTask)(((PVPInviteComponent)(<invite>5__3)).EnterExistingRoom())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 23;
								continue;
							}
							goto IL_0174;
						case 10:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							battleResumeData = (BattleResumeData)obj2;
							if (battleResumeData != null)
							{
								num2 = 31;
								continue;
							}
							break;
						case 17:
							num6 = num3;
							Log.LogInfo((string)("[PVPResume] 战斗进行中，跳过房间与阶段恢复 phase={0}"), ((int)((PVPArenaComponent)(<arena>5__2)).GetCurrentPhase()));
							goto IL_0707;
						case 11:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0180;
						case 25:
							((ETTask)(eTTask)).GetResult();
							break;
						case 20:
							((ETTask)(eTTask)).GetResult();
							break;
						default:
							if (evt.result == LoginResult.Success)
							{
								num2 = 7;
								continue;
							}
							break;
						case 19:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_05a3;
						case 31:
							if (!PVPArenaResumeHandler.IsPvpDungeon((EDungeonType)((int)battleResumeData.DungeonType)))
							{
								break;
							}
							num2 = 13;
							continue;
						case 23:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							obj = null;
							goto IL_0731;
						case 8:
							if (battleResumeData.DungeonState == 2)
							{
								goto IL_054f;
							}
							goto IL_055b;
						case 28:
							((PVPArenaComponent)(<arena>5__2)).OnPvpResumeAbnormal();
							goto IL_055b;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_05a3;
						case 15:
							num6 = num5;
							if (num6 != 0)
							{
								num3 = num6;
								num2 = 17;
								continue;
							}
							goto IL_0707;
						case 26:
							num4 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_06eb;
						case 18:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 13:
							Log.LogInfo((string)("[PVPResume] ResumeInfo isRelogin={0} dungeon={1} type={2} state={3} phase={4}"), ((evt.isRelogin ? ((byte)1) : ((byte)0))) != 0, (battleResumeData.DungeonID), (EDungeonType)((int)battleResumeData.DungeonType), (battleResumeData.DungeonState), ((int)((PVPArenaComponent)(<arena>5__2)).GetCurrentPhase()));
							if (battleResumeData.DungeonState != 3)
							{
								num2 = 8;
								continue;
							}
							goto IL_054f;
						case 1:
							obj = dungeonComponent2.ResumeData;
							goto IL_0731;
						case 21:
							num2 = ((((PVPArenaComponent)(<arena>5__2)).GetCurrentPhase() != (EPVPArenaPhase)8) ? 26 : 32);
							continue;
						case 2:
							<invite>5__3 = ((PVPArenaComponent)(<arena>5__2)).InviteComp();
							flag = <invite>5__3 != null;
							if (flag)
							{
								num2 = 22;
								continue;
							}
							goto IL_00e0;
						case 9:
							if (!SceneUtil.IsInBattle())
							{
								num2 = 6;
								continue;
							}
							goto IL_05bb;
						case 30:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 34:
							flag = ((ETTask<bool>)(eTTask2)).GetResult();
							goto IL_00e0;
						case 6:
							eTTask = ((ETTask)(((PVPArenaComponent)(<arena>5__2)).RecoverFromEntryFailureAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 18;
								continue;
							}
							goto IL_0111;
						case 37:
							if (num3 == 0)
							{
								num2 = 2;
								continue;
							}
							goto IL_0237;
						case 14:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0174;
						case 29:
							if (ePVPArenaPhase == (EPVPArenaPhase)8)
							{
								goto IL_05af;
							}
							goto IL_05bb;
						case 24:
						{
							DungeonComponent dungeonComponent = ((Entity)(scene)).DungeonComp();
							if (dungeonComponent == null)
							{
								dungeonComponent2 = dungeonComponent;
								num2 = 5;
							}
							else
							{
								dungeonComponent2 = dungeonComponent;
								num2 = 1;
							}
							continue;
						}
						case 33:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0180:
							num2 = 34;
							continue;
							IL_0174:
							num2 = 25;
							continue;
							IL_05bb:
							num2 = 36;
							continue;
							IL_00e0:
							num2 = (flag ? 27 : 35);
							continue;
							IL_05af:
							num2 = 9;
							continue;
							IL_06eb:
							num5 = num4;
							num2 = 15;
							continue;
							IL_0237:
							num2 = 24;
							continue;
							IL_054f:
							num2 = 28;
							continue;
							IL_055b:
							num2 = 19;
							continue;
							IL_0731:
							obj2 = obj;
							num2 = 4;
							continue;
							IL_0111:
							num2 = 20;
							continue;
							IL_05a3:
							num2 = 33;
							continue;
							IL_0707:
							num3 = num6;
							num2 = 37;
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
					<arena>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<arena>5__2 = null;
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
		protected unsafe override ETTask Run(Scene scene, Evt_LoginData evt)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.evt = evt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPArenaResumeHandler.<Run>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool IsPvpDungeon(EDungeonType type)
		{
						goto __obf_state_128_default;
			__obf_state_128_2:
				if (type != (EDungeonType)5)
				{
					goto __obf_state_128_3;
				}
				goto IL_0026;
			__obf_state_128_default:
				if (type != (EDungeonType)3)
				{
					goto __obf_state_128_2;
				}
				goto IL_0026;
			__obf_state_128_3:
				return type == (EDungeonType)9;
			__obf_state_128_1:
				{
					return (byte)(1) != 0;
				}
			IL_0026:
				goto __obf_state_128_1;


		}
	}
}
