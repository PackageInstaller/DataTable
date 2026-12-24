namespace VGame.Battle.Function
{
	public sealed class BattleSceneEntrySetup : ISceneEntrySetup
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PrepareAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BattleSceneEntrySetup <>4__this;

			public Scene clientScene;

			private BattleSetupData <setup>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleSceneEntrySetup battleSceneEntrySetup = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 9 : 4);
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					int[] array = default;
					while (true)
					{
						switch (num2)
						{
						case 10:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(BattleSceneEntrySetup.<PrepareAsync>d__2*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 7:
							if (!((BattleSetupData)(<setup>5__2)).IsRecordMode)
							{
								num2 = 14;
								continue;
							}
							goto IL_030b;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_020c;
						case 15:
						{
							BattleSetupData battleSetupData = <setup>5__2;
							int[] array2 = new int[ExprUtility.Xor((-2097817526), (-2097817525))];
							array2[ExprUtility.Multiply((-1691519837), (0))] = ((BattleSetupData)(<setup>5__2)).TeamDatas[0].Item1;
							((BattleSetupData)(battleSetupData)).OpeningTacticRoleIds = (array2);
							goto IL_030b;
						}
						case 16:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref *(BattleSceneEntrySetup.<PrepareAsync>d__2*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 3:
							<setup>5__2 = ((BattleEntryData)(battleSceneEntrySetup.entry)).Setup;
							if (!((BattleSetupData)(<setup>5__2)).IsRecordMode)
							{
								num2 = 6;
								continue;
							}
							goto IL_03f4;
						case 14:
							if (((BattleEntryData)(battleSceneEntrySetup.entry)).ExecutionMode == BattleExecutionMode.PVE)
							{
								num2 = 15;
								continue;
							}
							goto IL_030b;
						case 8:
							flag = (byte)(1) != 0;
							break;
						case 12:
							array = ((BattleSetupData)(<setup>5__2)).OpeningTacticRoleIds;
							if (array != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_0186;
						default:
							num2 = ((num == (1)) ? 2 : 3);
							continue;
						case 0:
							eTTask2 = ((ETTask<bool>)(((BattleSetupData)(<setup>5__2)).CheckTeamDatasAsync())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 16;
								continue;
							}
							goto IL_02dc;
						case 2:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02dc;
						case 6:
							eTTask = ((ETTask)(((EventSystem)(Singleton<EventSystem>.Instance)).PublishAsync((Scene)(clientScene), (new Evt_SceneChangeLoadBattlePrepare
							{
								Entry = battleSceneEntrySetup.entry
							})))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_020c;
						case 1:
							if (array.Length > 0)
							{
								num2 = 8;
								continue;
							}
							goto IL_0186;
						case 17:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 5:
							num2 = (((ETTask<bool>)(eTTask2)).GetResult() ? 7 : 17);
							continue;
						case 13:
							((ETTask)(eTTask)).GetResult();
							goto IL_03f4;
						case 11:
							{
								Log.Error((string)("战斗缺少中场确认玩家名单"));
								flag = (byte)(0) != 0;
								break;
							}
							IL_030b:
							num2 = 12;
							continue;
							IL_03f4:
							num2 = 0;
							continue;
							IL_02dc:
							num2 = 5;
							continue;
							IL_020c:
							num2 = 13;
							continue;
							IL_0186:
							num2 = 11;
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
					<setup>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<setup>5__2 = null;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly BattleEntryData entry;

		public BattleSceneEntrySetup(BattleEntryData entry)
		{
			this.entry = entry;
		}

		[AsyncStateMachine(typeof(<PrepareAsync>d__2))]
		public unsafe ETTask<bool> PrepareAsync(Scene clientScene)
		{
			<PrepareAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.clientScene = clientScene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleSceneEntrySetup.<PrepareAsync>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void Initialize(Scene currentScene)
		{
			((Entity)(currentScene)).AddComponent<BattleStateComponent, BattleEntryData>((BattleEntryData)(entry), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}
	}
}
