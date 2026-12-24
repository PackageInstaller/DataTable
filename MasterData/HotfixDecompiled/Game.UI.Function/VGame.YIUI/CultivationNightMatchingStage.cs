namespace VGame.YIUI
{
	[CultivationStageBinding(cfg.Cultivation.EScheduleStageType.NightMatching)]
	public class CultivationNightMatchingStage : CultivationScheduleStage
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CultivationCharacterDungeonData, int> <>9__1_0;

			internal int <EnterPostprocess>b__1_0(CultivationCharacterDungeonData x)
			{
				return (int)x.CharacterIP;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnterPostprocess>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationNightMatchingStage <>4__this;

			public CultivationStageSwitchContext context;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationNightMatchingStage cultivationNightMatchingStage = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 13 : 11);
					ETTask eTTask = default;
					DungeonComponent dungeonComponent3 = default;
					CultivationNightDungeonData cultivationNightDungeonData2 = default;
					CultivationNightDungeonData cultivationNightDungeonData4 = default;
					IEnumerable<CultivationCharacterData> enumerable = default;
					Func<CultivationCharacterData, CultivationCharacterDungeonData> func = default;
					Func<CultivationCharacterDungeonData, int> func2 = default;
					CultivationNightBattleOptionData cultivationNightBattleOptionData = default;
					DungeonComponent dungeonComponent = default;
					EDungeonType eDungeonType = default;
					CultivationScriptComponent cultivationScriptComponent = default;
					CultivationScheduleComponent cultivationScheduleComponent = default;
					while (true)
					{
						DungeonComponent dungeonComponent4;
						CultivationNightDungeonData cultivationNightDungeonData5;
						CultivationNightDungeonData cultivationNightDungeonData7;
						IEnumerable<CultivationCharacterData> enumerable2;
						Func<CultivationCharacterData, CultivationCharacterDungeonData> func3;
						Func<CultivationCharacterDungeonData, int> func4;
						switch (num2)
						{
						case 3:
							eTTask = ((ETTask)(((CultivationNightMatchingStage)(cultivationNightMatchingStage)).<>n__0((context)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00cc;
						case 9:
						{
							DungeonComponent dungeonComponent2 = dungeonComponent3;
							CultivationNightDungeonData cultivationNightDungeonData = cultivationNightDungeonData2;
							CultivationNightDungeonData cultivationNightDungeonData3 = cultivationNightDungeonData4;
							Dictionary<int, CultivationCharacterDungeonData> dictionary = ServerDataConverter.ToMap((IEnumerable<CultivationCharacterData>)(enumerable), (Func<CultivationCharacterData, CultivationCharacterDungeonData>)(func), (Func<CultivationCharacterDungeonData, int>)(func2));
							TraceRt.ViewEnter((67147060));
							((CultivationNightDungeonData)(cultivationNightDungeonData3)).Characters = (Dictionary<int, CultivationCharacterDungeonData>)(dictionary);
							TraceRt.ViewExit();
							cultivationNightDungeonData.BattleInstanceID = cultivationNightBattleOptionData.NightBattleInstanceID;
							((DungeonComponent)(dungeonComponent2)).SetCultivationNightDungeonData((CultivationNightDungeonData)(cultivationNightDungeonData));
							((DungeonComponent)(dungeonComponent)).SetDungeonTeamData((DungeonTeamData)(new DungeonTeamData
							{
								SaveData = cultivationNightBattleOptionData.SaveData,
								ExtraBuildData = cultivationNightBattleOptionData.ExtraBuildData
							}), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							((DungeonComponent)(dungeonComponent)).SetEnemyInfoUnlockStatus((EBattleIntelType)(-1), (((byte)(0))) != 0);
							eTTask = ((ETTask)(((DungeonComponent)(dungeonComponent)).EnterCultivationBattleAsync((EDungeonType)((int)eDungeonType), (EPreBattleType)(2), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_01c5;
						}
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num == (1)) ? 12 : 3);
							continue;
						case 1:
							dungeonComponent4 = dungeonComponent3;
							cultivationNightDungeonData5 = cultivationNightDungeonData2;
							cultivationNightDungeonData7 = cultivationNightDungeonData4;
							enumerable2 = enumerable;
							func3 = func;
							func4 = (<>c.<>9__1_0 = (CultivationCharacterDungeonData x) => (int)x.CharacterIP);
							goto IL_04a3;
						case 8:
							((CultivationComponent)(((CultivationScheduleStage)(cultivationNightMatchingStage)).Owner)).TransferToNextStage((cfg.Cultivation.EScheduleStageType)((int)((CultivationScheduleStage)(cultivationNightMatchingStage)).StageType));
							break;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c5;
						case 5:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
						{
							((DungeonComponent)(dungeonComponent)).SetDungeonBasicData((cultivationNightBattleOptionData.DungeonID), (EDungeonType)((int)eDungeonType), (cultivationNightBattleOptionData.LevelID));
							dungeonComponent4 = dungeonComponent;
							cultivationNightDungeonData5 = new CultivationNightDungeonData();
							CultivationNightDungeonData cultivationNightDungeonData6 = cultivationNightDungeonData5;
							bool flag = ((CultivationArchiveComponent)(((CultivationComponent)(((CultivationScheduleStage)(cultivationNightMatchingStage)).Owner)).ArchiveComp())).IsAllMatchConditionAchieved();
							TraceRt.ViewEnter((499292059));
							((CultivationNightDungeonData)(cultivationNightDungeonData6)).IsAllMatchConditionAchieved = ((flag ? ((byte)1) : ((byte)0))) != 0;
							TraceRt.ViewExit();
							cultivationNightDungeonData7 = cultivationNightDungeonData5;
							enumerable2 = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacters((Func<CultivationCharacterData, bool>)(null));
							func3 = CultivationBattleComponentSystem.GetCultivationCharacterDungeonData;
							func4 = <>c.<>9__1_0;
							if (func4 == null)
							{
								func2 = func4;
								func = func3;
								enumerable = enumerable2;
								cultivationNightDungeonData4 = cultivationNightDungeonData7;
								cultivationNightDungeonData2 = cultivationNightDungeonData5;
								dungeonComponent3 = dungeonComponent4;
								num2 = 1;
								continue;
							}
							goto IL_04a3;
						}
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00cc;
						case 4:
							cultivationScheduleComponent = ((CultivationComponent)(((CultivationScheduleStage)(cultivationNightMatchingStage)).Owner)).ScheduleComp();
							cultivationNightBattleOptionData = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetSelectedNightBattleOption();
							num2 = ((cultivationNightBattleOptionData == null) ? 10 : 2);
							continue;
						case 0:
							((ETTask)(eTTask)).GetResult();
							eDungeonType = (EDungeonType)7;
							cultivationScriptComponent = ((CultivationComponent)(((CultivationScheduleStage)(cultivationNightMatchingStage)).Owner)).ScriptComp();
							dungeonComponent = ((Entity)(((CultivationScheduleStage)(cultivationNightMatchingStage)).Owner)).DungeonComp();
							num2 = ((!((DungeonComponent)(dungeonComponent)).NeedsResumeBattleButEnd()) ? 4 : 8);
							continue;
						case 10:
							Log.Error((string)(ZString.Format((string)("[Cultivation][Stage] {0},DungeonID{1}"), (cfg.Cultivation.EScheduleStageType)((int)((CultivationScheduleStage)(cultivationNightMatchingStage)).Owner.ScheduleStage), (cultivationScheduleComponent.SelectedNightBattleInstanceID))));
							break;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01c5:
							num2 = 7;
							continue;
							IL_00cc:
							num2 = 0;
							continue;
							IL_04a3:
							func2 = func4;
							func = func3;
							enumerable = enumerable2;
							cultivationNightDungeonData4 = cultivationNightDungeonData7;
							cultivationNightDungeonData2 = cultivationNightDungeonData5;
							dungeonComponent3 = dungeonComponent4;
							num2 = 9;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnterPreprocess>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0075;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0075;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0075:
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

		[AsyncStateMachine(typeof(<EnterPreprocess>d__0))]
		public unsafe override ETTask EnterPreprocess(CultivationStageSwitchContext context)
		{
			<EnterPreprocess>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnterPostprocess>d__1))]
		public unsafe override ETTask EnterPostprocess(CultivationStageSwitchContext context)
		{
			<EnterPostprocess>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.context = context;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
