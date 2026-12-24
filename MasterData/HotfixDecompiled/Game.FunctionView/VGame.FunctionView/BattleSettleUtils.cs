namespace VGame.FunctionView
{
	public static class BattleSettleUtils
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Action<MessageBoxCallbackData> <>9__13_0;

			public static Predicate<SkillCountInfo> <>9__30_1;

			internal void <PrologueEndBattleSettle>b__13_0(MessageBoxCallbackData data)
			{
				ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
				Scene scene = SceneUtil.FirstClientScene();
				TraceRt.ViewEnter((274023654));
				((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (default));
				TraceRt.ViewExit();
			}

			internal bool <ConvertSettleDataFromServer>b__30_1(SkillCountInfo skill)
			{
				return (uint)skill.State > (uint)(0);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass30_0
		{
			public CharacterSettleInfo characterInfo;

			internal bool <ConvertSettleDataFromServer>b__0(CharacterSettleData character)
			{
				int num = 2;
				List<SkillCountInfo> list2 = default;
				Predicate<SkillCountInfo> match = default;
				while (true)
				{
					List<SkillCountInfo> list;
					Predicate<SkillCountInfo> predicate;
					switch (num)
					{
					case 4:
						return list2.Exists(match);
					case 5:
						list = list2;
						predicate = (<>c.<>9__30_1 = (SkillCountInfo skill) => (uint)skill.State > (uint)(0));
						goto IL_00bd;
					case 0:
						if (character.styleID == ((CharacterSettleInfo)(characterInfo)).StyleId)
						{
							num = 3;
							break;
						}
						goto IL_00a5;
					case 3:
						list = character.SkillInfos;
						predicate = <>c.<>9__30_1;
						if (predicate == null)
						{
							match = predicate;
							list2 = list;
							num = 5;
							break;
						}
						goto IL_00bd;
					default:
						if (character.vTypeID == ((CharacterSettleInfo)(characterInfo)).VtypeId)
						{
							num = 0;
							break;
						}
						goto IL_00a5;
					case 1:
						{
							return (byte)(0) != 0;
						}
						IL_00bd:
						match = predicate;
						list2 = list;
						num = 4;
						break;
						IL_00a5:
						num = 1;
						break;
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass9_0
		{
			public DungeonComponent dungeonComp;

			internal ETTask <VtuberChallengeEndBattleSettle>b__0()
			{
				return BattleSettleUtils.VtuberChallengeReturnToChallengeAsync((DungeonComponent)(dungeonComp));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CheckRestartBattle>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BattleSettlementData viewData;

			private int <dungeonID>5__2;

			private EDungeonType <dungeonType>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 6 : 3);
					ETTask<bool> eTTask = default;
					while (true)
					{
						bool flag2;
						switch (num2)
						{
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_018f;
						default:
						{
							DungeonComponent dungeonComponent = ((Entity)(YIUIComponent.ClientScene)).DungeonComp();
							<dungeonID>5__2 = ((DungeonComponent)(dungeonComponent)).GetDungeonID();
							<dungeonType>5__3 = ((DungeonComponent)(dungeonComponent)).GetDungeonType();
							Log.LogInfo((string)("[Battle][Settle] 战斗流程：检查是否允许回溯，战斗 ID：{0}，战斗类型：{1}"), (<dungeonID>5__2), (EDungeonType)((int)<dungeonType>5__3));
							flag2 = (byte)(0) != 0;
							if (<dungeonType>5__3 == (EDungeonType)(1))
							{
								num2 = 0;
								continue;
							}
							goto IL_019b;
						}
						case 0:
							eTTask = ((ETTask<bool>)(BattleSettleUtils.CultivationCheckRestartBattle((viewData)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_018f;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							Log.LogInfo((string)("[Battle][Settle] 战斗流程：无法回溯，继续结算，战斗 ID：{0}，战斗类型：{1}"), (<dungeonID>5__2), (EDungeonType)((int)<dungeonType>5__3));
							flag = (byte)(0) != 0;
							break;
						case 2:
							flag2 = ((ETTask<bool>)(eTTask)).GetResult();
							goto IL_019b;
						case 1:
							{
								Log.LogInfo((string)("[Battle][Settle] 战斗流程：允许回溯，切换至回溯流程，战斗 ID：{0}，战斗类型：{1}"), (<dungeonID>5__2), (EDungeonType)((int)<dungeonType>5__3));
								flag = (byte)(1) != 0;
								break;
							}
							IL_018f:
							num2 = 2;
							continue;
							IL_019b:
							num2 = ((!flag2) ? 4 : 1);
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CoachEndBattleSettle>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleSettlementData viewData;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 0 : 6);
					ETTask<bool> eTTask2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask2 = ((ETTask<bool>)(((DungeonComponent)(((Entity)(YIUIComponent.ClientScene)).DungeonComp())).RequestFightPveEnd())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0126;
						case 5:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							num2 = ((num != (1)) ? 4 : 7);
							continue;
						case 0:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0126;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0137;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 2:
							((ETTask<bool>)(eTTask2)).GetResult();
							BattleSettleUtils.RecordCoachBattleHistory((BattleSettleData)(viewData.SettleData));
							eTTask = ((ETTask)(SceneChangeHelper.GotoLobbyAsync((Scene)(YIUIComponent.ClientScene), (ESystemDomainType)(14), (string)(""), (Func<ETTask>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0137;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0137:
							num2 = 1;
							continue;
							IL_0126:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CultivationCheckRestartBattle>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BattleSettlementData viewData;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 1 : 9);
					int num6 = default;
					ETTask eTTask = default;
					DungeonComponent dungeonComponent = default;
					BattleSettleData battleSettleData = default;
					int num4 = default;
					while (true)
					{
						int num3;
						switch (num2)
						{
						case 2:
							if (num6 > 0 && !RewindPanelState.IsShown)
							{
								num2 = 0;
								continue;
							}
							goto IL_0072;
						case 7:
							((ETTask)(eTTask)).GetResult();
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 0:
						{
							RewindPanelState.IsShown = (byte)(1) != 0;
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_ShowUIPanel<BattleSettlementData> evt_ShowUIPanel = new Evt_ShowUIPanel<BattleSettlementData>
							{
								PanelName = "BattleStatisticsDefeatPanel",
								p1 = viewData
							};
							TraceRt.ViewEnter((ExprUtility.Xor((633917371), (905071491))));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_007b;
						}
						default:
						{
							dungeonComponent = ((Entity)(YIUIComponent.ClientScene)).DungeonComp();
							BattleSettleData settleData = viewData.SettleData;
							if (settleData == null)
							{
								battleSettleData = settleData;
								num2 = 5;
							}
							else
							{
								battleSettleData = settleData;
								num2 = 3;
							}
							continue;
						}
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
						{
							int num5 = num4;
							num6 = ((DungeonComponent)(dungeonComponent)).GetCultivationMaxRetryCount();
							if (num5 == 0)
							{
								num2 = 2;
								continue;
							}
							goto IL_0072;
						}
						case 5:
							num3 = 0;
							goto IL_025d;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007b;
						case 3:
							num3 = (((BattleSettleData)(battleSettleData)).IsWin ? 1 : 0);
							goto IL_025d;
						case 4:
							{
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							}
							IL_025d:
							num4 = num3;
							num2 = 8;
							continue;
							IL_007b:
							num2 = 7;
							continue;
							IL_0072:
							num2 = 4;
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CultivationEndBattleSettle>d__5 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 1 : 7);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							Log.LogError((string)("[Settle] 养成白天战斗结算流程，养成外切换阶段失败"));
							goto end_IL_002c;
						case 3:
							Log.LogInfo((string)("[Settle] 养成战斗结算流程彻底结束"));
							goto end_IL_002c;
						default:
							num2 = ((num == (1)) ? 9 : 5);
							break;
						case 9:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_005f;
						case 0:
							((ETTask<bool>)(eTTask)).GetResult();
							eTTask = ((ETTask<bool>)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).TransferToNextStageAsyncWhenBattleSettleEnd((cfg.Cultivation.EScheduleStageType)(520)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 8;
								break;
							}
							goto IL_005f;
						case 7:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ef;
						case 6:
							num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 3 : 2);
							break;
						case 5:
							eTTask = ((ETTask<bool>)(((DungeonComponent)(((Entity)(YIUIComponent.ClientScene)).DungeonComp())).RequestFightPveEnd())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								break;
							}
							goto IL_00ef;
						case 4:
							{
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
								return;
							}
							IL_00ef:
							num2 = 0;
							break;
							IL_005f:
							num2 = 6;
							break;
						}
						continue;
						end_IL_002c:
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
		private struct <CultivationNightEndBattleSettle>d__6 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 0 : 8);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							((ETTask<bool>)(eTTask)).GetResult();
							eTTask = ((ETTask<bool>)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).TransferToNextStageAsyncWhenBattleSettleEnd((cfg.Cultivation.EScheduleStageType)(97)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_01ad;
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 7 : 6);
							continue;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ba;
						case 7:
							Log.LogInfo((string)("[Settle] 养成夜晚战斗结算流程彻底结束"));
							break;
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ad;
						default:
							num2 = ((num == (1)) ? 1 : 9);
							continue;
						case 9:
							eTTask = ((ETTask<bool>)(((DungeonComponent)(((Entity)(YIUIComponent.ClientScene)).DungeonComp())).RequestFightPveEnd())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00ba;
						case 6:
							{
								Log.LogError((string)("[Settle] 养成夜晚战斗结算流程，养成外切换阶段失败"));
								break;
							}
							IL_01ad:
							num2 = 5;
							continue;
							IL_00ba:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CultivationRestartBattle>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			private DungeonComponent <dungeonComp>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = num switch
					{
						1 => 7, 
						2 => 15, 
						0 => 19, 
						3 => 1, 
						_ => 13, 
					};
					ETTask<bool> eTTask3 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 19:
							eTTask3 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_04c6;
						case 2:
							((ETTask)(eTTask)).GetResult();
							goto IL_04d2;
						case 15:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0307;
						case 8:
							flag = (byte)(0) != 0;
							break;
						case 9:
							num = (<>1__state = 1);
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask3)), ref this);
							return;
						case 5:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask3 = ((ETTask<bool>)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).BackToMatchingStage())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask3)).IsCompleted)
							{
								num2 = 18;
								continue;
							}
							goto IL_04c6;
						case 11:
							<dungeonComp>5__2 = ((Entity)(YIUIComponent.ClientScene)).DungeonComp();
							eTTask3 = ((ETTask<bool>)(((DungeonComponent)(<dungeonComp>5__2)).RequestFightPveBacktrack())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask3)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_0496;
						case 18:
							num = (<>1__state = 0);
							<>u__1 = eTTask3;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask3)), ref this);
							return;
						case 14:
							num2 = (((ETTask<bool>)(eTTask3)).GetResult() ? 6 : 8);
							continue;
						case 3:
							num2 = ((!((ETTask<bool>)(eTTask3)).GetResult()) ? 4 : 11);
							continue;
						case 0:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							eTTask3 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0496;
						case 6:
							Log.LogInfo((string)("[Battle][Settle] 战斗流程：养成回溯成功，可回溯上限：{0}，已回溯次数：{1}"), (((DungeonComponent)(<dungeonComp>5__2)).GetCultivationMaxRetryCount()), (((DungeonComponent)(<dungeonComp>5__2)).GetCultivationUsedRetryCount()));
							((DungeonComponent)(<dungeonComp>5__2)).SetBattleBacktracking((((byte)(1))) != 0);
							num2 = (((SystemDomainComponent)(((Entity)(YIUIComponent.ClientScene)).SystemDomainComp())).IsDomainActive((ESystemDomainType)(2)) ? 17 : 12);
							continue;
						case 12:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_BattleSettlementPVEBacktrack evt_BattleSettlementPVEBacktrack = new Evt_BattleSettlementPVEBacktrack
							{
								BacktrackPanelName = "BattleStatisticsDefaultEffectPanel"
							};
							TraceRt.ViewEnter((ExprUtility.Multiply((786570177), (-1613623737))));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_BattleSettlementPVEBacktrack));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_016e;
						}
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016e;
						case 17:
							eTTask = ((ETTask)(((DungeonComponent)(<dungeonComp>5__2)).EnterCultivationBattleAsync((EDungeonType)(1), (EPreBattleType)(1), (((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0307;
						case 4:
							flag = (byte)(0) != 0;
							break;
						case 10:
							((ETTask)(eTTask)).GetResult();
							goto IL_04d2;
						case 16:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_04c6:
							num2 = 3;
							continue;
							IL_016e:
							num2 = 2;
							continue;
							IL_0307:
							num2 = 10;
							continue;
							IL_04d2:
							num2 = 16;
							continue;
							IL_0496:
							num2 = 14;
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
					<dungeonComp>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<dungeonComp>5__2 = null;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <DefaultBattleSettle>d__15 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 2 : 0);
					CurrentScenesComponent currentScenesComponent = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							currentScenesComponent = ((Entity)(((Entity)(YIUIComponent.ClientScene)).ClientScene())).GetComponent<CurrentScenesComponent>();
							if (currentScenesComponent != null)
							{
								num2 = 1;
								break;
							}
							goto end_IL_0030;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0030;
						case 1:
						{
							long num3 = ((Entity)(((CurrentScenesComponent)(currentScenesComponent)).Scene)).Id;
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_EnterPVE evt_EnterPVE = new Evt_EnterPVE
							{
								sceneId = (int)num3
							};
							TraceRt.ViewEnter((116740798));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_EnterPVE));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								break;
							}
							goto IL_004d;
						}
						case 0:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_004d;
							}
							IL_004d:
							num2 = 4;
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
		private struct <EndBattleSettle>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleSettlementData viewData;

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
						2 => 21, 
						3 => 18, 
						0 => 12, 
						5 => 16, 
						4 => 13, 
						1 => 19, 
						6 => 5, 
						_ => 23, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 17:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0030;
						case 25:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 27:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0030;
						case 2:
							eTTask = ((ETTask)(BattleSettleUtils.PrologueEndBattleSettle())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_049a;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_04ec;
						case 19:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01cc;
						case 22:
							eTTask = ((ETTask)(BattleSettleUtils.CultivationEndBattleSettle())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 27;
								continue;
							}
							goto IL_04ec;
						case 14:
							eTTask = ((ETTask)(BattleSettleUtils.PVPEndBattleSettle())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0454;
						case 26:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0030;
						case 0:
							num = (<>1__state = 5);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 15:
							eTTask = ((ETTask)(BattleSettleUtils.VtuberChallengeEndBattleSettle((viewData)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 25;
								continue;
							}
							goto IL_02f5;
						case 1:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0030;
						case 18:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02f5;
						case 16:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0454;
						case 4:
							eTTask = ((ETTask)(BattleSettleUtils.CultivationNightEndBattleSettle())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 20;
								continue;
							}
							goto IL_01cc;
						case 21:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0448;
						case 8:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0030;
						case 11:
							eTTask = ((ETTask)(BattleSettleUtils.DefaultBattleSettle())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 24;
								continue;
							}
							goto IL_0394;
						case 28:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0030;
						case 20:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0030;
						case 7:
							num = (<>1__state = ExprUtility.Add((2018297415), (-2018297411)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 24:
							num = (<>1__state = 6);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0394;
						case 9:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_049a;
						case 10:
							{
								eTTask = ((ETTask)(BattleSettleUtils.CoachEndBattleSettle((viewData)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 9;
									continue;
								}
								goto IL_0448;
							}
							IL_0394:
							num2 = 17;
							continue;
							IL_0448:
							num2 = 8;
							continue;
							IL_049a:
							num2 = 3;
							continue;
							IL_02f5:
							num2 = 28;
							continue;
							IL_0454:
							num2 = 26;
							continue;
							IL_01cc:
							num2 = 6;
							continue;
							IL_04ec:
							num2 = 1;
							continue;
						}
						DungeonComponent dungeonComponent = ((Entity)(YIUIComponent.ClientScene)).DungeonComp();
						EDungeonType eDungeonType = ((DungeonComponent)(dungeonComponent)).GetDungeonType();
						int num3 = ((DungeonComponent)(dungeonComponent)).GetDungeonID();
						Log.LogInfo((string)("[Battle][Settle] 战斗流程：结束结算，战斗 ID：{0}，战斗类型：{1}"), (num3), (EDungeonType)((int)eDungeonType));
						switch (eDungeonType - (1))
						{
						case EDungeonType.CharacterRoom:
						case EDungeonType.Prologue:
						case EDungeonType.VtuberChallenge:
							num2 = 14;
							break;
						case EDungeonType.FairMatchPVP:
							num2 = 2;
							break;
						case EDungeonType.CultivationNight:
							num2 = 15;
							break;
						default:
							num2 = 11;
							break;
						case EDungeonType.Unknown:
							num2 = 22;
							break;
						case EDungeonType.Coach:
							num2 = 4;
							break;
						case EDungeonType.CustomRoom:
							num2 = 10;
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
		private struct <OpenBattleSettleScene>d__42 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleSettlementData viewData;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask<SceneCharacterManager> eTTask = default;
					Scene scene = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<SceneCharacterManager>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
							if (scene == null)
							{
								break;
							}
							num2 = 0;
							continue;
						case 3:
							eTTask = (ETTask<SceneCharacterManager>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0052;
						case 0:
							eTTask = ((ETTask<SceneCharacterManager>)(BattleSettleComponentSystem.OpenSettlementScene((Scene)(scene), (viewData), (Func<bool>)(BattleSettleSceneHelper.BeginSceneOpen((Scene)(scene)))))).GetAwaiter();
							if (!((ETTask<SceneCharacterManager>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0052;
						case 4:
							{
								((ETTask<SceneCharacterManager>)(eTTask)).GetResult();
								break;
							}
							IL_0052:
							num2 = 4;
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
		private struct <OpenBattleSettlementPanel>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleSettlementData viewData;

			private Scene <battleScene>5__2;

			private Func<bool> <isCurrent>5__3;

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
						3 => 21, 
						0 => 19, 
						2 => 3, 
						1 => 10, 
						_ => 18, 
					};
					EventDispatcherComponent eventDispatcherComponent3 = default;
					EventDispatcherComponent eventDispatcherComponent2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							((EventDispatcherComponent)(eventDispatcherComponent3)).FireEvent((new Evt_CloseCutscene
							{
								Reason = "结算界面已打开"
							}));
							goto case 2;
						case 7:
							((EventDispatcherComponent)(eventDispatcherComponent2)).FireEvent((new Evt_CloseCutscene
							{
								Reason = "跳过结算界面"
							}));
							break;
						case 8:
						{
							ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene3 = YIUIComponent.ClientScene;
							Evt_BattleSettlementEnd evt_BattleSettlementEnd = new Evt_BattleSettlementEnd
							{
								ViewData = viewData
							};
							TraceRt.ViewEnter((167344103));
							ETTask eTTask4 = ((ET.EventSystem)(eventSystem3)).PublishAsync((Scene)(clientScene3), (evt_BattleSettlementEnd));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask4)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_015d;
						}
						case 5:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
						{
							<isCurrent>5__3 = BattleSettleSceneHelper.BeginSceneOpen((Scene)(<battleScene>5__2));
							Scene scene = <battleScene>5__2;
							int num3 = 1;
							TraceRt.ViewEnter((58313161));
							BattleAPI.SetInBattleSettle((Scene)(scene), (((byte)num3)) != 0);
							TraceRt.ViewExit();
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
							{
								PanelName = "BattleAgainstEndingPanel"
							};
							TraceRt.ViewEnter((787318780 ^ 0x38370EBF));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_CloseUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_02c4;
						}
						case 12:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 13:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							num2 = 16;
							continue;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0094;
						case 17:
							break;
						case 19:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02c4;
						case 15:
						{
							BattleSettleSceneHelper.RegisterScoreScene((Scene)(<battleScene>5__2), (viewData), (Func<bool>)(<isCurrent>5__3));
							ET.EventSystem eventSystem4 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene4 = YIUIComponent.ClientScene;
							Evt_ShowUIPanel<BattleSettlementData> evt_ShowUIPanel = new Evt_ShowUIPanel<BattleSettlementData>
							{
								PanelName = "BattleSettlementOutcomePanel",
								p1 = viewData
							};
							TraceRt.ViewEnter((513988945));
							ETTask eTTask5 = ((ET.EventSystem)(eventSystem4)).PublishAsync((Scene)(clientScene4), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask5)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0411;
						}
						case 20:
							num2 = ((!BattleSettleUtils.ShouldShowUI((viewData.SettleData.DungeonID))) ? 8 : 15);
							continue;
						case 0:
							((ETTask)(eTTask)).GetResult();
							if (!<isCurrent>5__3())
							{
								break;
							}
							num2 = 20;
							continue;
						case 14:
						{
							((ETTask)(eTTask)).GetResult();
							EventDispatcherComponent eventDispatcherComponent4 = YIUIComponent.EventDispatcher;
							if (eventDispatcherComponent4 == null)
							{
								eventDispatcherComponent3 = eventDispatcherComponent4;
								num2 = 2;
							}
							else
							{
								eventDispatcherComponent3 = eventDispatcherComponent4;
								num2 = 9;
							}
							continue;
						}
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0411;
						case 21:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_015d;
						case 11:
						{
							((ETTask)(eTTask)).GetResult();
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene2 = YIUIComponent.ClientScene;
							Evt_CloseUIPanel evt_CloseUIPanel2 = new Evt_CloseUIPanel
							{
								PanelName = "BattleSettlementWinnerPanel"
							};
							TraceRt.ViewEnter((ExprUtility.Xor((841707813), (770430871))));
							ETTask eTTask3 = ((ET.EventSystem)(eventSystem2)).PublishAsync((Scene)(clientScene2), (evt_CloseUIPanel2));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0094;
						}
						case 6:
						{
							((ETTask)(eTTask)).GetResult();
							EventDispatcherComponent eventDispatcherComponent = YIUIComponent.EventDispatcher;
							if (eventDispatcherComponent == null)
							{
								eventDispatcherComponent2 = eventDispatcherComponent;
								num2 = 17;
							}
							else
							{
								eventDispatcherComponent2 = eventDispatcherComponent;
								num2 = 7;
							}
							continue;
						}
						case 16:
							((ETTask<bool>)(BattleSettleSceneHelper.WaitForScoreScene((viewData)))).Coroutine();
							break;
						default:
							{
								<battleScene>5__2 = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
								if (<battleScene>5__2 != null)
								{
									num2 = 1;
									continue;
								}
								break;
							}
							IL_02c4:
							num2 = 11;
							continue;
							IL_015d:
							num2 = 6;
							continue;
							IL_0411:
							num2 = 14;
							continue;
							IL_0094:
							num2 = 0;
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
					<battleScene>5__2 = null;
					<isCurrent>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<battleScene>5__2 = null;
				<isCurrent>5__3 = null;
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
		private struct <PVPEndBattleSettle>d__14 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b1;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask)(((PVPArenaComponent)(((Entity)(YIUIComponent.ClientScene)).PVPArenaComp())).SettleBackToMain())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00b1;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00b1:
							num2 = 0;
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
		private struct <PreloadBattleSettleCameraCacs>d__41 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GameObject settleSceneAsset;

			public ALoader loader;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2;
					if (num == 0)
					{
						num2 = 4;
						goto IL_0161;
					}
					num2 = 0;
					BattleSettleCameraAnimController battleSettleCameraAnimController = default;
					HashSet<string> hashSet = default;
					while (true)
					{
						switch (num2)
						{
						default:
							battleSettleCameraAnimController = ((GameObject)(settleSceneAsset)).GetComponentInChildren<BattleSettleCameraAnimController>((((byte)(1))) != 0);
							if (!(UnityEngine.Object)(battleSettleCameraAnimController) == (UnityEngine.Object)(null))
							{
								goto IL_0080;
							}
							goto end_IL_002d;
						case 1:
						{
							hashSet = new HashSet<string>();
							((BattleSettleCameraAnimController)(battleSettleCameraAnimController)).CollectCacKeys((ICollection<string>)(hashSet));
							HashSet<string>.Enumerator enumerator = hashSet.GetEnumerator();
							try
							{
								while (true)
								{
									IL_00d7:
									num2 = 1;
									while (true)
									{
										switch (num2)
										{
										case 1:
											if (!((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
											{
												goto end_IL_00ab;
											}
											num2 = 0;
											continue;
										}
										string text = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
										((ALoader)(loader)).AddLoadTask<CameraAnimationCruve>((string)(text));
										goto IL_00d7;
										continue;
										end_IL_00ab:
										break;
									}
									break;
								}
							}
							finally
							{
								num2 = 0;
								while (true)
								{
									switch (num2)
									{
									default:
										if (num < ExprUtility.Multiply((-1691519837), (0)))
										{
											goto IL_011f;
										}
										break;
									case 1:
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
										break;
									}
									break;
									IL_011f:
									num2 = 1;
								}
							}
							num2 = 3;
							break;
						}
						}
						goto IL_0161;
						IL_0080:
						num2 = 1;
						continue;
						end_IL_002d:
						break;
					}
					goto end_IL_0024;
					IL_0161:
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = ((ETTask)(((ALoader)(loader)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0190;
						default:
							if (((HashSet<string>)(hashSet)).Count > 0)
							{
								num2 = 2;
								continue;
							}
							break;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							((ETTask)(eTTask)).GetResult();
							break;
						case 4:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0190;
							}
							IL_0190:
							num2 = 1;
							continue;
						}
						break;
					}
					end_IL_0024:;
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
		private struct <PreloadBattleSettlementUI>d__39 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder<GameObject> <>t__builder;

			public AssetScopeBinder.LoaderLease lease;

			private ALoader <loader>5__2;

			private GameObject <prefab>5__3;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GameObject result;
				try
				{
					int num2 = ((num == 0) ? 9 : 2);
					ETTask awaiter = default;
					object obj = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							((ETTask)(awaiter)).GetResult();
							obj = ((!BattleSettleUtils.IsLeaseActive((lease))) ? null : <prefab>5__3);
							num2 = 4;
							continue;
						case 13:
							<prefab>5__3 = AssetCache.GetCachedAsset<GameObject>((string)(BattleSettleScene));
							num2 = ((UnityEngine.Object)(<prefab>5__3) ? 3 : 14);
							continue;
						case 3:
							awaiter = ((ETTask)(BattleSettleUtils.PreloadBattleSettleCameraCacs((GameObject)(<prefab>5__3), (ALoader)(<loader>5__2)))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_0134;
						case 0:
							result = null;
							break;
						case 9:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02be;
						case 6:
							((ALoader)(<loader>5__2)).AddLoadTask<GameObject>((string)("VGameUI/BattleSettlementOutcome/Prefabs/BattleSettlementOutcomePanel.prefab"));
							((ALoader)(<loader>5__2)).AddLoadTask<GameObject>((string)(BattleSettleScene));
							((ALoader)(<loader>5__2)).AddLoadTask<GameObject>((string)(BattleSettlementOutcomeRewardItem));
							((ALoader)(<loader>5__2)).AddLoadTask<GameObject>((string)(BattleSettlementOutcomeUnlockItem));
							awaiter = ((ETTask)(((ALoader)(<loader>5__2)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_02be;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						case 1:
							<loader>5__2 = lease.Loader;
							num2 = (BattleSettleUtils.IsLeaseActive((lease)) ? 6 : 0);
							continue;
						case 11:
							result = null;
							break;
						case 14:
							Log.LogError((string)("[BattleSettlement] Failed to load {0}"), (string)(BattleSettleScene));
							result = null;
							break;
						case 5:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0134;
						case 10:
							((ETTask)(awaiter)).GetResult();
							num2 = (BattleSettleUtils.IsLeaseActive((lease)) ? 13 : 11);
							continue;
						case 12:
							num = (<>1__state = 1);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 5 : 1);
							continue;
						case 4:
							{
								result = (GameObject)obj;
								break;
							}
							IL_02be:
							num2 = 10;
							continue;
							IL_0134:
							num2 = 7;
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
					Exception exception = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<loader>5__2 = null;
					<prefab>5__3 = null;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<loader>5__2 = null;
				<prefab>5__3 = null;
				<>t__builder.SetResult(result);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PrologueEndBattleSettle>d__13 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 7 : 4);
					ETTask<bool> eTTask2 = default;
					object obj2 = default;
					Action<MessageBoxCallbackData> action2 = default;
					ETTask eTTask = default;
					while (true)
					{
						object obj;
						Action<MessageBoxCallbackData> action;
						switch (num2)
						{
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 0:
						{
							object obj3 = obj2;
							Action<MessageBoxCallbackData> action3 = action2;
							int num3 = 1;
							int num4 = 1;
							int num5 = 1;
							int num6 = 1;
							TraceRt.ViewEnter((268675137));
							UIHelper.ShowMessageBox((string)(obj3), (Action<MessageBoxCallbackData>)(action3), (MessageBoxStyle)(num3), (MessageBoxType)(num4), (string)("退出"), (string)(""), (((byte)num5)) != 0, (BtnColor)(num6), (System.Action)(null));
							TraceRt.ViewExit();
							goto end_IL_0030;
						}
						case 3:
							num2 = (((ETTask<bool>)(eTTask2)).GetResult() ? 8 : 11);
							continue;
						default:
							num2 = ((num != (1)) ? 10 : 9);
							continue;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bc;
						case 1:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0030;
						case 7:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02aa;
						case 10:
							eTTask2 = ((ETTask<bool>)(NewbieHelper.SavePrefaceStage((ExprUtility.Multiply((854684019), (-1103638829)))))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_02aa;
						case 2:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							eTTask = ((ETTask)(SceneChangeHelper.GotoLobbyAsync((Scene)(YIUIComponent.ClientScene), (ESystemDomainType)(ExprUtility.Multiply((1223181943), (-1989768581))), (string)("SystemErrorPanel"), (Func<ETTask>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00bc;
						case 6:
							obj = obj2;
							action = (<>c.<>9__13_0 = (MessageBoxCallbackData data) =>
							{
								ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
								Scene scene = SceneUtil.FirstClientScene();
								TraceRt.ViewEnter((274023654));
								((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (default));
								TraceRt.ViewExit();
							});
							break;
						case 11:
							{
								obj = "网络同步失败，请重启游戏";
								action = <>c.<>9__13_0;
								if (action == null)
								{
									action2 = action;
									obj2 = obj;
									num2 = 6;
									continue;
								}
								break;
							}
							IL_02aa:
							num2 = 3;
							continue;
							IL_00bc:
							num2 = 1;
							continue;
						}
						action2 = action;
						obj2 = obj;
						num2 = 0;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RestartBattle>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleSettlementData viewData;

			private int <dungeonID>5__2;

			private EDungeonType <dungeonType>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 6 : 1);
					ETTask eTTask2 = default;
					ETTask<bool> eTTask = default;
					while (true)
					{
						bool flag;
						switch (num2)
						{
						case 9:
							Log.LogError((string)("[Battle][Settle] 战斗流程：回溯失败，强制结算，战斗 ID：{0}，战斗类型：{1}"), (<dungeonID>5__2), (EDungeonType)((int)<dungeonType>5__3));
							eTTask2 = ((ETTask)(BattleSettleUtils.EndBattleSettle((viewData)))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 7;
								break;
							}
							goto IL_02a9;
						case 4:
						{
							DungeonComponent dungeonComponent = ((Entity)(YIUIComponent.ClientScene)).DungeonComp();
							<dungeonID>5__2 = ((DungeonComponent)(dungeonComponent)).GetDungeonID();
							<dungeonType>5__3 = ((DungeonComponent)(dungeonComponent)).GetDungeonType();
							Log.LogInfo((string)("[Battle][Settle] 战斗流程：执行回溯，战斗 ID：{0}，战斗类型：{1}"), (<dungeonID>5__2), (EDungeonType)((int)<dungeonType>5__3));
							flag = (byte)(0) != 0;
							if (((DungeonComponent)(dungeonComponent)).GetDungeonType() == (EDungeonType)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 3;
								break;
							}
							goto IL_02a1;
						}
						case 5:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02a9;
						case 0:
							((ETTask)(eTTask2)).GetResult();
							goto end_IL_0030;
						case 2:
							flag = ((ETTask<bool>)(eTTask)).GetResult();
							goto IL_02a1;
						default:
							num2 = ((num != (1)) ? 4 : 5);
							break;
						case 6:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02b5;
						case 3:
							eTTask = ((ETTask<bool>)(BattleSettleUtils.CultivationRestartBattle())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 8;
								break;
							}
							goto IL_02b5;
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 8:
							{
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
								return;
							}
							IL_02b5:
							num2 = 2;
							break;
							IL_02a1:
							if (!flag)
							{
								num2 = 9;
								break;
							}
							goto end_IL_0030;
							IL_02a9:
							num2 = 0;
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
		private struct <ShowBattleSettleScene>d__43 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<SceneCharacterManager> <>t__builder;

			public GameObject prefab;

			public Func<bool> isCurrent;

			public AssetScopeBinder.LoaderLease lease;

			public Func<GameObject, bool> bindScene;

			public BattleSettlementData viewData;

			private GameObject <instance>5__2;

			private bool <prepared>5__3;

			private SceneCharacterManager <manager>5__4;

			private AsyncLockComponent <>7__wrap4;

			private object <>u__1;

			private CinemachineBrain <brain>5__6;

			private CinemachineBlendDefinition.Style <style>5__7;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SceneCharacterManager sceneCharacterManager;
				try
				{
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						default:
							if ((uint)num > (uint)2)
							{
								goto IL_004f;
							}
							break;
						case 1:
							<instance>5__2 = null;
							<prepared>5__3 = (byte)(0) != 0;
							break;
						}
						break;
						IL_004f:
						num2 = 1;
					}
					try
					{
						ETTask eTTask2 = default;
						ETTask<AsyncLockComponent> eTTask = default;
						AsyncLockComponent asyncLockComponent;
						switch (num)
						{
						default:
							num2 = 3;
							goto IL_007c;
						case 0:
							num2 = 2;
							goto IL_007c;
						case 1:
							try
							{
								num2 = 4;
								ref <ShowBattleSettleScene>d__43 reference5 = default;
								Camera camera = default;
								ref <ShowBattleSettleScene>d__43 reference6 = default;
								object obj2 = default;
								ref <ShowBattleSettleScene>d__43 reference2 = default;
								ref <ShowBattleSettleScene>d__43 reference3 = default;
								int num4 = default;
								while (true)
								{
									ref <ShowBattleSettleScene>d__43 reference4;
									object obj;
									ref <ShowBattleSettleScene>d__43 reference;
									int num3;
									switch (num2)
									{
									case 1:
										sceneCharacterManager = null;
										goto end_IL_01a2;
									case 2:
										if (!BattleSettleUtils.IsLeaseActive((lease)))
										{
											goto IL_02c0;
										}
										num2 = 6;
										continue;
									case 9:
										reference4 = ref reference5;
										obj = ((UnityEngine.Component)(camera)).GetComponent<CinemachineBrain>();
										goto IL_033a;
									case 0:
										reference4 = ref reference5;
										obj = null;
										goto IL_033a;
									case 8:
										reference6.<brain>5__6 = (CinemachineBrain)obj2;
										if (!(UnityEngine.Object)(<brain>5__6) != (UnityEngine.Object)(null))
										{
											reference2 = ref this;
											num2 = 11;
										}
										else
										{
											reference2 = ref this;
											num2 = 10;
										}
										continue;
									case 6:
										camera = ((UICameraMgr)(UICameraMgr.Instance)).GetMainCamera();
										if (!(UnityEngine.Object)(camera))
										{
											reference5 = ref this;
											num2 = 0;
										}
										else
										{
											reference5 = ref this;
											num2 = 9;
										}
										continue;
									default:
										if (num != ExprUtility.Xor((-2097817526), (-2097817525)))
										{
											num2 = 7;
											continue;
										}
										break;
									case 7:
										if ((UnityEngine.Object)(prefab))
										{
											num2 = 3;
											continue;
										}
										goto IL_02c0;
									case 3:
										if (isCurrent())
										{
											num2 = 2;
											continue;
										}
										goto IL_02c0;
									case 5:
										reference3.<style>5__7 = (CinemachineBlendDefinition.Style)num4;
										break;
									case 10:
										reference = ref reference2;
										num3 = (int)<brain>5__6.m_DefaultBlend.m_Style;
										goto IL_0366;
									case 11:
										{
											reference = ref reference2;
											num3 = 7;
											goto IL_0366;
										}
										IL_0366:
										num4 = num3;
										reference3 = ref reference;
										num2 = 5;
										continue;
										IL_033a:
										obj2 = obj;
										reference6 = ref reference4;
										num2 = 8;
										continue;
										IL_02c0:
										num2 = 1;
										continue;
									}
									try
									{
										num2 = 4;
										while (true)
										{
											switch (num2)
											{
											default:
												num2 = ((num == (1)) ? 0 : 5);
												continue;
											case 2:
												<brain>5__6.m_DefaultBlend.m_Style = (CinemachineBlendDefinition.Style)ExprUtility.Multiply((-1691519837), (0));
												goto IL_0429;
											case 0:
												eTTask2 = (ETTask)<>u__1;
												<>u__1 = null;
												num = (<>1__state = -1);
												goto IL_0435;
											case 3:
												if (!bindScene(<instance>5__2))
												{
													num2 = 9;
													continue;
												}
												goto IL_04d8;
											case 6:
												num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
												<>u__1 = eTTask2;
												((ETAsyncTaskMethodBuilder<SceneCharacterManager>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
												return;
											case 5:
												if ((UnityEngine.Object)(<brain>5__6) != (UnityEngine.Object)(null))
												{
													num2 = 2;
													continue;
												}
												goto IL_0429;
											case 9:
												sceneCharacterManager = null;
												goto end_IL_01a2;
											case 8:
												<instance>5__2 = BattleSettleSceneHelper.CreateBattleSettleScene((GameObject)(prefab));
												if (bindScene != null)
												{
													num2 = 3;
													continue;
												}
												goto IL_04d8;
											case 7:
												eTTask2 = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
												if (!((ETTask)(eTTask2)).IsCompleted)
												{
													num2 = 6;
													continue;
												}
												goto IL_0435;
											case 1:
												{
													((ETTask)(eTTask2)).GetResult();
													break;
												}
												IL_0435:
												num2 = 1;
												continue;
												IL_0429:
												num2 = 8;
												continue;
												IL_04d8:
												num2 = 7;
												continue;
											}
											break;
										}
									}
									finally
									{
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											default:
												if (num < 0)
												{
													num2 = 0;
													continue;
												}
												break;
											case 0:
												if ((UnityEngine.Object)(<brain>5__6) != (UnityEngine.Object)(null))
												{
													num2 = 2;
													continue;
												}
												break;
											case 2:
												<brain>5__6.m_DefaultBlend.m_Style = <style>5__7;
												break;
											}
											break;
										}
									}
									switch (0)
									{
									default:
										<brain>5__6 = null;
										break;
									}
									goto IL_0815;
									continue;
									end_IL_01a2:
									break;
								}
							}
							finally
							{
								num2 = 2;
								while (true)
								{
									switch (num2)
									{
									default:
										if (num < 0)
										{
											num2 = 1;
											continue;
										}
										break;
									case 0:
										((IDisposable)<>7__wrap4).Dispose();
										break;
									case 1:
										if (<>7__wrap4 != null)
										{
											num2 = 0;
											continue;
										}
										break;
									}
									break;
								}
							}
							goto end_IL_0073;
						case 2:
							{
								num2 = 6;
								break;
							}
							IL_007c:
							while (true)
							{
								switch (num2)
								{
								case 2:
									eTTask = (ETTask<AsyncLockComponent>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0137;
								default:
									eTTask = ((ETTask<AsyncLockComponent>)(((AsyncLockMgr)(YIUIFramework.Singleton<AsyncLockMgr>.Inst)).Wait((typeof(BattleSettleSceneHelper).TypeHandle.Value.ToInt64()), (-1)))).GetAwaiter();
									if (!((ETTask<AsyncLockComponent>)(eTTask)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_0137;
								case 1:
									break;
								case 0:
									{
										num = (<>1__state = 0);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder<SceneCharacterManager>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<AsyncLockComponent>*)((UIntPtr)(&eTTask)), ref this);
										return;
									}
									IL_0137:
									num2 = 1;
									continue;
								}
								break;
							}
							asyncLockComponent = ((ETTask<AsyncLockComponent>)(eTTask)).GetResult();
							<>7__wrap4 = asyncLockComponent;
							goto case 1;
							IL_0815:
							num2 = 13;
							break;
						}
						ref <ShowBattleSettleScene>d__43 reference10 = default;
						int num7 = default;
						object obj3 = default;
						ref <ShowBattleSettleScene>d__43 reference8 = default;
						BattleSettlementScoreData battleSettlementScoreData = default;
						int[] array = default;
						int num5 = default;
						while (true)
						{
							ref <ShowBattleSettleScene>d__43 reference7;
							ref <ShowBattleSettleScene>d__43 reference9;
							int num6;
							switch (num2)
							{
							case 7:
								if (!BattleSettleUtils.IsLeaseActive((lease)))
								{
									goto IL_072e;
								}
								num2 = 3;
								continue;
							case 2:
								num = (<>1__state = 2);
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder<SceneCharacterManager>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
								return;
							case 1:
								reference10.<prepared>5__3 = (byte)num7 != 0;
								obj3 = ((!<prepared>5__3) ? null : <manager>5__4);
								num2 = 0;
								continue;
							default:
								<>7__wrap4 = null;
								if ((UnityEngine.Object)(<instance>5__2))
								{
									num2 = 8;
									continue;
								}
								goto IL_072e;
							case 14:
								reference7 = ref reference8;
								if (isCurrent())
								{
									reference8 = ref reference7;
									num2 = 9;
									continue;
								}
								goto IL_0994;
							case 8:
								if (isCurrent())
								{
									num2 = 7;
									continue;
								}
								goto IL_072e;
							case 3:
								<manager>5__4 = ((GameObject)(<instance>5__2)).GetComponent<SceneCharacterManager>();
								num2 = ((UnityEngine.Object)(<manager>5__4) ? 17 : 15);
								continue;
							case 9:
								reference9 = ref reference8;
								num6 = (BattleSettleUtils.IsLeaseActive((lease)) ? 1 : 0);
								goto IL_09a2;
							case 4:
								sceneCharacterManager = null;
								break;
							case 11:
								eTTask2 = ((ETTask)(BattleSettleSceneHelper.CreateCharacters((SceneCharacterManager)(<manager>5__4), ((battleSettlementScoreData.isWin ? ((byte)1) : ((byte)0))) != 0, (array)))).GetAwaiter();
								if (!((ETTask)(eTTask2)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_085e;
							case 5:
								reference9 = ref reference8;
								num6 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_09a2;
							case 16:
								array[num5] = battleSettlementScoreData.dataList[num5].characterId;
								num5 += 1;
								goto IL_0746;
							case 12:
								num2 = ((num5 >= battleSettlementScoreData.dataList.Count) ? 11 : 16);
								continue;
							case 17:
								battleSettlementScoreData = BattleSettlementScoreHelper.GetBattleSettlementScoreData((BattleSettleData)(viewData.SettleData));
								array = new int[battleSettlementScoreData.dataList.Count];
								num5 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_0746;
							case 15:
								Log.LogError((string)("[BattleSettlement] SceneCharacterManager is missing."));
								sceneCharacterManager = null;
								break;
							case 10:
								((ETTask)(eTTask2)).GetResult();
								reference7 = ref this;
								if ((UnityEngine.Object)(<manager>5__4))
								{
									reference8 = ref reference7;
									num2 = 14;
									continue;
								}
								goto IL_0994;
							case 6:
								eTTask2 = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_085e;
							case 0:
								{
									sceneCharacterManager = (SceneCharacterManager)obj3;
									break;
								}
								IL_072e:
								num2 = 4;
								continue;
								IL_0994:
								reference8 = ref reference7;
								num2 = 5;
								continue;
								IL_0746:
								num2 = 12;
								continue;
								IL_085e:
								num2 = 10;
								continue;
								IL_09a2:
								num7 = num6;
								reference10 = ref reference9;
								num2 = 1;
								continue;
							}
							break;
						}
						end_IL_0073:;
					}
					finally
					{
						num2 = 2;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 1;
									continue;
								}
								break;
							case 0:
								BattleSettleSceneHelper.DestroySceneIfCurrent((GameObject)(<instance>5__2));
								break;
							case 1:
								if (!<prepared>5__3)
								{
									num2 = 0;
									continue;
								}
								break;
							}
							break;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<instance>5__2 = null;
					((ETAsyncTaskMethodBuilder<SceneCharacterManager>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<instance>5__2 = null;
				((ETAsyncTaskMethodBuilder<SceneCharacterManager>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((SceneCharacterManager)(sceneCharacterManager));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<SceneCharacterManager>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <VtuberChallengeEndBattleSettle>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private <>c__DisplayClass9_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 0 : 3);
					ETTask<bool> eTTask2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 3:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d3;
						default:
							num2 = ((num != (1)) ? 2 : 6);
							continue;
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0061;
						case 5:
							((ETTask<bool>)(eTTask2)).GetResult();
							ActivityCenterComponentSystem.SetPendingRestoreActId((BattleSettleUtils.ResolveVtuberChallengeActId((DungeonComponent)(<>8__1.dungeonComp))));
							eTTask = ((ETTask)(SceneChangeHelper.GotoLobbyAsync((Scene)(YIUIComponent.ClientScene), (ESystemDomainType)(17), (string)(""), (Func<ETTask>)((Func<ETTask>)(() => BattleSettleUtils.VtuberChallengeReturnToChallengeAsync((DungeonComponent)(<>8__1.dungeonComp))))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0061;
						case 2:
							<>8__1 = new <>c__DisplayClass9_0();
							<>8__1.dungeonComp = ((Entity)(YIUIComponent.ClientScene)).DungeonComp();
							eTTask2 = ((ETTask<bool>)(((DungeonComponent)(<>8__1.dungeonComp)).RequestFightPveEnd())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00d3;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0061:
							num2 = 7;
							continue;
							IL_00d3:
							num2 = 5;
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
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
		private struct <VtuberChallengeReturnToChallengeAsync>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DungeonComponent dungeonComp;

			private ActivityCenterComponent <center>5__2;

			private int <actId>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					switch (num)
					{
					case 0:
						break;
					default:
						goto IL_01d7;
					case 2:
						goto IL_0502;
					case 1:
						goto IL_06ed;
					}
					int num2 = 10;
					goto IL_0030;
					IL_06a3:
					num2 = 9;
					goto IL_0433;
					IL_06ed:
					num2 = 14;
					goto IL_0433;
					IL_0502:
					num2 = 2;
					goto IL_0433;
					IL_01d7:
					num2 = 4;
					goto IL_0030;
					IL_0030:
					ETTask<bool> eTTask = default;
					ZoneAct2Detail zoneAct2Detail = default;
					object obj2 = default;
					RepeatedField<ZoneAct2BatchInfo> repeatedField = default;
					int num3 = default;
					int num4 = default;
					ZoneAct2BatchInfo zoneAct2BatchInfo = default;
					ZoneAct2BatchInfo current = default;
					ActivityData activityData2 = default;
					ZoneActClientDetailInfo zoneActClientDetailInfo = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 17:
							obj = null;
							goto IL_0332;
						case 9:
							break;
						case 10:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_029d;
						default:
							goto IL_00fe;
						case 6:
							obj = null;
							goto IL_0332;
						case 2:
							Log.LogError((string)("[Settle][VtuberChallenge] 回流失败：找不到主播挑战活动"));
							goto end_IL_0030;
						case 13:
							goto IL_0161;
						case 3:
							obj = ((ZoneAct2Detail)(zoneAct2Detail)).BatchList;
							goto IL_0332;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							Log.LogError((string)("[Settle][VtuberChallenge] 回流刷新活动详情失败，actId={0}"), (<actId>5__3));
							goto IL_008a;
						case 11:
							if (!((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 8;
								continue;
							}
							goto IL_008a;
						case 12:
							obj = null;
							goto IL_0332;
						case 16:
							Log.LogError((string)("[Settle][VtuberChallenge] 回流失败：ActivityCenterComponent 为空"));
							goto end_IL_0030;
						case 1:
							goto IL_023c;
						case 5:
							goto IL_0253;
						case 14:
							goto IL_0282;
						case 15:
							eTTask = ((ETTask<bool>)(((ActivityCenterComponent)(<center>5__2)).RequestActDetail((<actId>5__3)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_029d;
						case 7:
							goto IL_0340;
							IL_0332:
							obj2 = obj;
							num2 = 9;
							continue;
							IL_008a:
							num2 = 14;
							continue;
							IL_029d:
							num2 = 11;
							continue;
						}
						repeatedField = (RepeatedField<ZoneAct2BatchInfo>)obj2;
						num3 = ((DungeonComponent)(dungeonComp)).GetVtuberChallengeBatchId();
						num4 = ((DungeonComponent)(dungeonComp)).GetVtuberIpId();
						zoneAct2BatchInfo = null;
						if (repeatedField != null)
						{
							num2 = 7;
							continue;
						}
						goto IL_0716;
						IL_0340:
						IEnumerator<ZoneAct2BatchInfo> enumerator = repeatedField.GetEnumerator();
						try
						{
							while (true)
							{
								IL_03b4:
								num2 = 2;
								while (true)
								{
									switch (num2)
									{
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0354;
										}
										num2 = 3;
										continue;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num2 = 4;
											continue;
										}
										break;
									case 4:
										if (((ZoneAct2BatchInfo)(current)).BatchId != num3)
										{
											num2 = 1;
											continue;
										}
										goto IL_03a5;
									case 0:
										zoneAct2BatchInfo = current;
										goto end_IL_0354;
									case 1:
										{
											if (BattleSettleUtils.FindVtuberInBatch((ZoneAct2BatchInfo)(current), (num4)) == null)
											{
												break;
											}
											goto IL_03a5;
										}
										IL_03a5:
										num2 = 0;
										continue;
									}
									goto IL_03b4;
									continue;
									end_IL_0354:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								if (num < 0)
								{
									enumerator?.Dispose();
								}
								break;
							}
						}
						goto IL_0716;
						IL_0282:
						ActivityData activityData = ((ActivityCenterComponent)(<center>5__2)).GetActivity((<actId>5__3));
						if (activityData == null)
						{
							activityData2 = activityData;
							num2 = 12;
						}
						else
						{
							activityData2 = activityData;
							num2 = 13;
						}
						continue;
						IL_023c:
						ZoneAct2Detail zoneAct2Detail2 = ((ZoneActClientDetailInfo)(zoneActClientDetailInfo)).Act2Detail;
						if (zoneAct2Detail2 == null)
						{
							zoneAct2Detail = zoneAct2Detail2;
							num2 = 17;
						}
						else
						{
							zoneAct2Detail = zoneAct2Detail2;
							num2 = 3;
						}
						continue;
						IL_00fe:
						<center>5__2 = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
						num2 = ((<center>5__2 == null) ? 16 : 5);
						continue;
						IL_0253:
						<actId>5__3 = BattleSettleUtils.ResolveVtuberChallengeActId((DungeonComponent)(dungeonComp));
						num2 = ((<actId>5__3 != 0) ? 15 : 2);
						continue;
						IL_0161:
						ZoneActClientDetailInfo detail = activityData2.Detail;
						if (detail == null)
						{
							zoneActClientDetailInfo = detail;
							num2 = 6;
						}
						else
						{
							zoneActClientDetailInfo = detail;
							num2 = 1;
						}
						continue;
						end_IL_0030:
						break;
					}
					goto end_IL_0024;
					IL_0433:
					ETTask eTTask2 = default;
					ActivityData activityData4 = default;
					ZoneActClientDetailInfo zoneActClientDetailInfo2 = default;
					int p = default;
					object obj3 = default;
					while (true)
					{
						object obj4;
						switch (num2)
						{
						case 7:
						{
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene2 = YIUIComponent.ClientScene;
							Evt_ShowUIPanel<ZoneAct2BatchInfo, int> evt_ShowUIPanel2 = new Evt_ShowUIPanel<ZoneAct2BatchInfo, int>
							{
								PanelName = "NormalChallengePanel",
								p1 = zoneAct2BatchInfo,
								p2 = num4
							};
							TraceRt.ViewEnter((505134764));
							ETTask eTTask4 = ((ET.EventSystem)(eventSystem2)).PublishAsync((Scene)(clientScene2), (evt_ShowUIPanel2));
							TraceRt.ViewExit();
							eTTask2 = ((ETTask)(eTTask4)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 16;
								continue;
							}
							goto IL_06d8;
						}
						case 11:
							obj4 = activityData4.Detail;
							goto IL_0820;
						case 15:
							if (((ZoneAct2BatchInfo)(zoneAct2BatchInfo)).ActivityInfo != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_0742;
						case 6:
						{
							int p2 = ActivityCenterComponentSystem.GetFinalBossPassMax((ZoneActClientDetailInfo)(zoneActClientDetailInfo2));
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_ShowUIPanel<ZoneAct2BatchInfo, int, int> evt_ShowUIPanel = new Evt_ShowUIPanel<ZoneAct2BatchInfo, int, int>
							{
								PanelName = "FinalChallengePanel",
								p1 = zoneAct2BatchInfo,
								p2 = p,
								p3 = p2
							};
							TraceRt.ViewEnter((ExprUtility.Multiply((1159371251), (1391394003))));
							ETTask eTTask3 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask2 = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0684;
						}
						case 3:
						{
							p = 0;
							ActivityData activityData3 = ((ActivityCenterComponent)(<center>5__2)).GetActivity((<actId>5__3));
							if (activityData3 == null)
							{
								activityData4 = activityData3;
								num2 = 17;
							}
							else
							{
								activityData4 = activityData3;
								num2 = 11;
							}
							continue;
						}
						case 16:
							num = (<>1__state = 2);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 9:
							Log.LogError((string)("[Settle][VtuberChallenge] 回流失败：刷新后的批次列表中未找到当前批次，batchId={0} vtuberIpId={1}"), (num3), (num4));
							goto end_IL_0433;
						case 13:
							p = ((ZoneAct2Detail)(((ZoneActClientDetailInfo)(zoneActClientDetailInfo2)).Act2Detail)).FinalBossPassCount;
							goto IL_0600;
						case 0:
							if (((ZoneActClientDetailInfo)(zoneActClientDetailInfo2)).Act2Detail != null)
							{
								num2 = 13;
								continue;
							}
							goto IL_0600;
						case 5:
							((ETTask)(eTTask2)).GetResult();
							goto end_IL_0433;
						case 17:
							obj4 = null;
							goto IL_0820;
						default:
							if (((RepeatedField<ZoneAct2VtuberBrief>)(((ZoneAct2BatchInfo)(zoneAct2BatchInfo)).VtuberList)).Count != 0)
							{
								num2 = 15;
								continue;
							}
							break;
						case 2:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_06d8;
						case 4:
							zoneActClientDetailInfo2 = (ZoneActClientDetailInfo)obj3;
							if (zoneActClientDetailInfo2 != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_0600;
						case 14:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0684;
						case 8:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 1:
							if (((CActivityInfo)(((ZoneAct2BatchInfo)(zoneAct2BatchInfo)).ActivityInfo)).IsFinalBattle)
							{
								num2 = 3;
								continue;
							}
							goto IL_0742;
						case 12:
							{
								((ETTask)(eTTask2)).GetResult();
								goto end_IL_0433;
							}
							IL_0684:
							num2 = 5;
							continue;
							IL_06d8:
							num2 = 12;
							continue;
							IL_0742:
							num2 = 7;
							continue;
							IL_0600:
							num2 = 6;
							continue;
							IL_0820:
							obj3 = obj4;
							num2 = 4;
							continue;
						}
						goto IL_06a3;
						continue;
						end_IL_0433:
						break;
					}
					goto end_IL_0024;
					IL_0716:
					if (zoneAct2BatchInfo != null)
					{
						num2 = 10;
						goto IL_0433;
					}
					goto IL_06a3;
					end_IL_0024:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<center>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<center>5__2 = null;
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

		public const string BattleSettlementOutcomePanelResLoadPath = "VGameUI/BattleSettlementOutcome/Prefabs/BattleSettlementOutcomePanel.prefab";

		public static string BattleSettleScene = "VGameUI/BattleSettlementOutcome/Prefabs/DependentRes/BattleSettleScene.prefab";

		public static string BattleSettlementOutcomeRewardItem = "VGameUI/BattleSettlementOutcome/Prefabs/DependentRes/Item/BattleSettlementOutcomeRewardItem.prefab";

		public static string BattleSettlementOutcomeUnlockItem = "VGameUI/BattleSettlementOutcome/Prefabs/DependentRes/Item/BattleSettlementOutcomeUnlockItem.prefab";

		[AsyncStateMachine(typeof(<CheckRestartBattle>d__0))]
		public unsafe static ETTask<bool> CheckRestartBattle(BattleSettlementData viewData)
		{
			<CheckRestartBattle>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.viewData = viewData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleSettleUtils.<CheckRestartBattle>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CultivationCheckRestartBattle>d__1))]
		private unsafe static ETTask<bool> CultivationCheckRestartBattle(BattleSettlementData viewData)
		{
			<CultivationCheckRestartBattle>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.viewData = viewData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleSettleUtils.<CultivationCheckRestartBattle>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RestartBattle>d__2))]
		public unsafe static ETTask RestartBattle(BattleSettlementData viewData)
		{
			<RestartBattle>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.viewData = viewData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleSettleUtils.<RestartBattle>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CultivationRestartBattle>d__3))]
		private unsafe static ETTask<bool> CultivationRestartBattle()
		{
			<CultivationRestartBattle>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleSettleUtils.<CultivationRestartBattle>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EndBattleSettle>d__4))]
		public unsafe static ETTask EndBattleSettle(BattleSettlementData viewData)
		{
			<EndBattleSettle>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.viewData = viewData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleSettleUtils.<EndBattleSettle>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CultivationEndBattleSettle>d__5))]
		private unsafe static ETTask CultivationEndBattleSettle()
		{
			<CultivationEndBattleSettle>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleSettleUtils.<CultivationEndBattleSettle>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CultivationNightEndBattleSettle>d__6))]
		private unsafe static ETTask CultivationNightEndBattleSettle()
		{
			<CultivationNightEndBattleSettle>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleSettleUtils.<CultivationNightEndBattleSettle>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CoachEndBattleSettle>d__7))]
		private unsafe static ETTask CoachEndBattleSettle(BattleSettlementData viewData)
		{
			<CoachEndBattleSettle>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.viewData = viewData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleSettleUtils.<CoachEndBattleSettle>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void RecordCoachBattleHistory(BattleSettleData data)
		{
			EnumFightResult matchResult = (EnumFightResult)data.MatchResult;
			((CoachComponent)(((Entity)(YIUIComponent.ClientScene)).CoachComp())).SetLastMatchResult((EnumFightResult)((int)matchResult));
		}

		[AsyncStateMachine(typeof(<VtuberChallengeEndBattleSettle>d__9))]
		private unsafe static ETTask VtuberChallengeEndBattleSettle(BattleSettlementData viewData)
		{
			<VtuberChallengeEndBattleSettle>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleSettleUtils.<VtuberChallengeEndBattleSettle>d__9*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static int ResolveVtuberChallengeActId(DungeonComponent dungeonComp)
		{
			int num = 5;
			ActivityCenterComponent activityCenterComponent = default;
			ActivityData activityData2 = default;
			int? num3 = default;
			while (true)
			{
				int? num5;
				switch (num)
				{
				case 4:
				{
					ActivityCenterComponent activityCenterComponent2 = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
					if (activityCenterComponent2 == null)
					{
						activityCenterComponent = activityCenterComponent2;
						num = 0;
					}
					else
					{
						activityCenterComponent = activityCenterComponent2;
						num = 3;
					}
					break;
				}
				case 3:
				{
					ActivityData activityData = ((ActivityCenterComponent)(activityCenterComponent)).FindActivityByType((EActShowType)(2));
					if (activityData == null)
					{
						activityData2 = activityData;
						num = 6;
					}
					else
					{
						activityData2 = activityData;
						num = 1;
					}
					break;
				}
				case 1:
					num5 = activityData2.ActId;
					goto IL_00d1;
				case 0:
					num5 = null;
					goto IL_00d1;
				case 6:
					num5 = null;
					goto IL_00d1;
				default:
				{
					int num4 = ((DungeonComponent)(dungeonComp)).GetVtuberChallengeActId();
					if (num4 == 0)
					{
						num = 4;
						break;
					}
					return num4;
				}
				case 2:
					{
						int? num2 = num3;
						return num2.GetValueOrDefault();
					}
					IL_00d1:
					num3 = num5;
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<VtuberChallengeReturnToChallengeAsync>d__11))]
		private unsafe static ETTask VtuberChallengeReturnToChallengeAsync(DungeonComponent dungeonComp)
		{
			<VtuberChallengeReturnToChallengeAsync>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.dungeonComp = dungeonComp;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleSettleUtils.<VtuberChallengeReturnToChallengeAsync>d__11*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static ZoneAct2VtuberBrief FindVtuberInBatch(ZoneAct2BatchInfo batch, int vtuberIpId)
		{
			object obj;
			if (batch == null)
			{
				obj = null;
				goto IL_0049;
			}
			int num = 2;
			goto IL_0008;
			IL_0008:
			object obj2 = default;
			ZoneAct2VtuberBrief current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (obj2 != null)
					{
						goto IL_001c;
					}
					return null;
				case 0:
				{
					using (IEnumerator<ZoneAct2VtuberBrief> enumerator = ((ZoneAct2BatchInfo)(batch)).VtuberList.GetEnumerator())
					{
						while (true)
						{
							IL_00bc:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (!enumerator.MoveNext())
									{
										goto end_IL_006c;
									}
									num = 1;
									continue;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 3;
										continue;
									}
									break;
								case 3:
									if (((ZoneAct2VtuberBrief)(current)).VtuberIpId == vtuberIpId)
									{
										num = 0;
										continue;
									}
									break;
								case 0:
									return current;
								}
								goto IL_00bc;
								continue;
								end_IL_006c:
								break;
							}
							break;
						}
					}
					return null;
				}
				}
				break;
				IL_001c:
				num = 0;
			}
			obj = ((ZoneAct2BatchInfo)(batch)).VtuberList;
			goto IL_0049;
			IL_0049:
			obj2 = obj;
			num = 1;
			goto IL_0008;
		}

		[AsyncStateMachine(typeof(<PrologueEndBattleSettle>d__13))]
		private unsafe static ETTask PrologueEndBattleSettle()
		{
			<PrologueEndBattleSettle>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleSettleUtils.<PrologueEndBattleSettle>d__13*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PVPEndBattleSettle>d__14))]
		private unsafe static ETTask PVPEndBattleSettle()
		{
			<PVPEndBattleSettle>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleSettleUtils.<PVPEndBattleSettle>d__14*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<DefaultBattleSettle>d__15))]
		private unsafe static ETTask DefaultBattleSettle()
		{
			<DefaultBattleSettle>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleSettleUtils.<DefaultBattleSettle>d__15*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static bool ShouldShowUI(int scriptID)
		{
			int num = 1;
			TbDungeonConf tbDungeonConf = default;
			CDungeonConf cDungeonConf = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					obj2 = null;
					goto IL_0092;
				case 4:
					obj2 = ((TbDungeonConf)(tbDungeonConf)).GetOrDefault((scriptID));
					goto IL_0092;
				case 0:
					cDungeonConf = (CDungeonConf)obj;
					num = ((cDungeonConf != null) ? 5 : 2);
					continue;
				case 2:
					return (byte)(1) != 0;
				case 5:
					{
						return ((CDungeonConf)(cDungeonConf)).FinishType == (EBattleFinishType)ExprUtility.Multiply((-1691519837), (0));
					}
					IL_0092:
					obj = obj2;
					num = 0;
					continue;
				}
				TbDungeonConf tbDungeonConf2 = ((Tables)(CfgManager.tables)).TbDungeonConf;
				if (tbDungeonConf2 == null)
				{
					tbDungeonConf = tbDungeonConf2;
					num = 3;
				}
				else
				{
					tbDungeonConf = tbDungeonConf2;
					num = 4;
				}
			}
		}

		public static BattleSettlementData GetCultivationSettleData(BattleSettleData settleData, EDungeonType dungeonType)
		{
			if (settleData == null)
			{
				settleData = new BattleSettleData();
			}
			List<BattleSettlementUnlock> list2 = default;
			List<BattleSettlementReward> list = default;
						goto __obf_state_81_default;
			__obf_state_81_0:
				if (((DungeonComponent)(((Entity)(YIUIComponent.ClientScene)).DungeonComp())).GetMatchScheduleType() == (cfg.Cultivation.EScheduleType)3)
				{
					goto __obf_state_81_2;
				}
				goto IL_0061;
			__obf_state_81_7:
				list2 = new List<BattleSettlementUnlock>();
				if (settleData.UnlockShopLevel > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_81_5;
				}
				goto IL_01b8;
			__obf_state_81_3:
				list = new List<BattleSettlementReward>
				{
					new BattleSettlementReward
					{
						RewardNameTextId = ExprUtility.Add((-76428267), (76729069)),
						rewardNum = settleData.Points,
						suffix = "PT",
						RewardType = (EBattleSettlementRewardType)ExprUtility.Multiply((-1691519837), (0))
					},
					new BattleSettlementReward
					{
						RewardNameTextId = 300803,
						rewardNum = settleData.Fans,
						suffix = "",
						RewardType = (EBattleSettlementRewardType)(1)
					}
				};
				if (dungeonType == (EDungeonType)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_81_0;
				}
				goto IL_0061;
			__obf_state_81_5:
				list2.Add(new BattleSettlementUnlock
				{
					unlockName = ZString.Format((string)("心得卡商店Lv.{0}"), (settleData.UnlockShopLevel))
				});
				goto IL_01b8;
			__obf_state_81_2:
				list.Add(new BattleSettlementReward
				{
					RewardNameTextId = 300804,
					rewardNum = settleData.ScoreDelta,
					RewardType = (EBattleSettlementRewardType)2
				});
				goto IL_0061;
			__obf_state_81_8:
				return new BattleSettlementData
				{
					RewardList = new List<BattleSettlementReward>(),
					UnlockList = new List<BattleSettlementUnlock>(),
					SettleData = settleData
				};
			__obf_state_81_default:
				if (dungeonType == (EDungeonType)(1))
				{
					goto __obf_state_81_1;
				}
				goto IL_0073;
			__obf_state_81_1:
				if (BattleSettleUtils.IsCultivationFinalMatch())
				{
					goto __obf_state_81_8;
				}
				goto IL_0073;
			__obf_state_81_6:
				{
					return new BattleSettlementData
					{
						RewardList = list,
						UnlockList = list2,
						SettleData = settleData
					};
				}
			IL_0061:
				goto __obf_state_81_7;
			IL_01b8:
				goto __obf_state_81_6;
			IL_0073:
				goto __obf_state_81_3;


		}

		private static bool IsCultivationFinalMatch()
		{
			int num = 4;
			int num2 = default;
			int num4 = default;
			CultivationComponent cultivationComponent = default;
			Scene clientScene = default;
			DungeonComponent dungeonComponent = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 2:
					num2 = num4;
					num = ((num2 > ExprUtility.Multiply((-1691519837), (0))) ? 3 : 1);
					continue;
				case 3:
					cultivationComponent = ((Entity)(clientScene)).CultivationComp();
					num = ((cultivationComponent == null) ? 7 : 0);
					continue;
				case 6:
					num3 = ((DungeonComponent)(dungeonComponent)).GetMatchScheduleID();
					goto IL_00f8;
				case 1:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 5:
					num3 = 0;
					goto IL_00f8;
				case 0:
					{
						return ((CultivationComponent)(cultivationComponent)).IsLastPlayableMatchSchedule((num2));
					}
					IL_00f8:
					num4 = num3;
					num = 2;
					continue;
				}
				clientScene = YIUIComponent.ClientScene;
				DungeonComponent dungeonComponent2 = ((Entity)(clientScene)).DungeonComp();
				if (dungeonComponent2 == null)
				{
					dungeonComponent = dungeonComponent2;
					num = 5;
				}
				else
				{
					dungeonComponent = dungeonComponent2;
					num = 6;
				}
			}
		}

		public static BattleSettlementData GetCommonSettleData(BattleSettleData settleData)
		{
			return new BattleSettlementData
			{
				RewardList = new List<BattleSettlementReward>(),
				UnlockList = new List<BattleSettlementUnlock>(),
				SettleData = settleData
			};
		}

		public static BattleSettlementData GetPvpSettleData(BattleSettleData settleData)
		{
			return new BattleSettlementData
			{
				RewardList = new List<BattleSettlementReward>(),
				UnlockList = new List<BattleSettlementUnlock>(),
				SettleData = settleData
			};
		}

		public static BattleSettleData CreateSettleDataFromBattle(bool isWin, Scene currentScene)
		{
			int num = 5;
			BattleSettleData battleSettleData9 = default;
			int matchResult2 = default;
			BattleSettleData battleSettleData6 = default;
			BattleSettleTeam battleSettleTeam = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num3 = default;
			BattleSettleTeam battleSettleTeam2 = default;
			BattleSettleSource battleSettleSource = default;
			BattleSettleData battleSettleData = default;
			DungeonComponent dungeonComponent = default;
			BattleSettleData battleSettleData4 = default;
			BattleReport report = default;
			object obj2 = default;
			BattleSettleData battleSettleData2 = default;
			int matchResult = default;
			while (true)
			{
				BattleSettleData battleSettleData5;
				object obj;
				BattleSettleData battleSettleData8;
				int num5;
				BattleSettleData battleSettleData7;
				BattleSettleData battleSettleData3;
				int num2;
				switch (num)
				{
				case 2:
					battleSettleData9.MatchResult = (EBattleResultType)matchResult2;
					goto IL_0276;
				case 1:
					battleSettleData5 = battleSettleData6;
					if (!(battleSettleTeam.Hp) > ((FP)(ExprUtility.Multiply((-1691519837), (0)))))
					{
						goto IL_039e;
					}
					battleSettleData6 = battleSettleData5;
					num = 11;
					break;
				case 8:
					obj = ((BattleWorldSnapshot)(battleWorldSnapshot)).Settle;
					goto IL_0382;
				case 6:
				{
					TraceRt.ViewEnter((186817415));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(currentScene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						num = 8;
						break;
					}
					obj = null;
					goto IL_0382;
				}
				case 11:
					battleSettleData8 = battleSettleData6;
					num5 = 1;
					goto IL_03ba;
				case 7:
				{
					num3 = ((BattleWorldSnapshot)(battleWorldSnapshot)).MyTeamId;
					int num4 = ((BattleWorldSnapshot)(battleWorldSnapshot)).OpponentTeamId;
					battleSettleTeam2 = ((BattleSettleSource)(battleSettleSource)).TeamOf((num3));
					battleSettleTeam = ((BattleSettleSource)(battleSettleSource)).TeamOf((num4));
					battleSettleData.FightDetail = BattleStatisticComponentNetWorkSystem.GetFightDetail((BattleSettleSource)(battleSettleSource), (num3));
					battleSettleData.Teams.Add(BattleStatisticComponentNetWorkSystem.GetTeamSettleInfo((BattleSettleSource)(battleSettleSource), (num3)));
					battleSettleData.Teams.Add(BattleStatisticComponentNetWorkSystem.GetTeamSettleInfo((BattleSettleSource)(battleSettleSource), (num4)));
					num = (isWin ? 18 : 9);
					break;
				}
				case 4:
					battleSettleData.DungeonID = ((DungeonComponent)(dungeonComponent)).GetDungeonID();
					num = ((currentScene != null) ? 6 : 3);
					break;
				case 14:
					battleSettleData7 = battleSettleData4;
					if (!(battleSettleTeam2.Hp) > ((FP)(ExprUtility.Multiply((-1691519837), (0)))))
					{
						goto IL_03d8;
					}
					battleSettleData4 = battleSettleData7;
					num = 10;
					break;
				case 0:
					BattleSettleUtils.SetBattleSettlementCharacterList(((isWin ? ((byte)1) : ((byte)0))) != 0, (BattleSettleSource)(battleSettleSource), (num3), (List<CharacterSettleData>)(battleSettleData.Characters));
					BattleSettleUtils.SetBattleSettleCharacterSkillUseData((BattleSettleSource)(battleSettleSource), (num3), (List<CharacterSettleData>)(battleSettleData.Characters));
					report = battleSettleSource.Report;
					if (report == null)
					{
						return battleSettleData;
					}
					num = 12;
					break;
				case 17:
					battleSettleData3 = battleSettleData4;
					num2 = 4;
					goto IL_03f4;
				default:
					battleSettleData = new BattleSettleData();
					battleSettleData.Characters = new List<CharacterSettleData>();
					battleSettleData.Teams = new List<TeamSettleInfo>();
					Log.LogInfo((string)("[Settle] CreateSettleDataFromBattle isWin:{0}"), ((isWin ? ((byte)1) : ((byte)0))) != 0);
					dungeonComponent = ((Entity)(YIUIComponent.ClientScene)).DungeonComp();
					num = ((dungeonComponent != null) ? 4 : 13);
					break;
				case 19:
					battleSettleData8 = battleSettleData6;
					num5 = 3;
					goto IL_03ba;
				case 15:
					battleSettleSource = (BattleSettleSource)obj2;
					num = ((battleWorldSnapshot == null || battleSettleSource == null) ? 16 : 7);
					break;
				case 13:
					Log.Error((string)("[Settle] CreateSettleDataFromBattle dungeonComp is null"));
					return battleSettleData;
				case 3:
					Log.Error((string)("[Settle] CreateSettleDataFromBattle currentScene is null"));
					return battleSettleData;
				case 9:
					battleSettleData7 = battleSettleData;
					if (battleSettleTeam2 != null)
					{
						battleSettleData4 = battleSettleData7;
						num = 14;
						break;
					}
					goto IL_03d8;
				case 16:
					Log.Error((string)("[Settle] CreateSettleDataFromBattle settle source is null"));
					return battleSettleData;
				case 18:
					battleSettleData5 = battleSettleData;
					if (battleSettleTeam != null)
					{
						battleSettleData6 = battleSettleData5;
						num = 1;
						break;
					}
					goto IL_039e;
				case 10:
					battleSettleData3 = battleSettleData4;
					num2 = 2;
					goto IL_03f4;
				case 20:
					battleSettleData2.MatchResult = (EBattleResultType)matchResult;
					goto IL_0276;
				case 12:
					{
						BattleSettleUtils.SetReportData((List<CharacterSettleData>)(battleSettleData.Characters), (List<CharacterBattleReport>)(report.characterReports));
						return battleSettleData;
					}
					IL_0382:
					obj2 = obj;
					num = 15;
					break;
					IL_039e:
					battleSettleData6 = battleSettleData5;
					num = 19;
					break;
					IL_03ba:
					matchResult = num5;
					battleSettleData2 = battleSettleData8;
					num = 20;
					break;
					IL_03f4:
					matchResult2 = num2;
					battleSettleData9 = battleSettleData3;
					num = 2;
					break;
					IL_0276:
					num = 0;
					break;
					IL_03d8:
					battleSettleData4 = battleSettleData7;
					num = 17;
					break;
				}
			}
		}

		public unsafe static void SetBattleSettlementCharacterList(bool isWin, BattleSettleSource source, int teamId, List<CharacterSettleData> characters)
		{
			int num;
			if (source != null)
			{
				num = 9;
				goto IL_000c;
			}
			object obj = null;
			goto IL_0334;
			IL_000c:
			BattleSettleTeam battleSettleTeam = default;
			object obj2 = default;
			FP fP = default;
			BattleSettleMember battleSettleMember = default;
			List<BattleSettleMember> members = default;
			int num3 = default;
			int num2 = default;
			CharacterSettleData characterSettleData = default;
			while (true)
			{
				FP fP2;
				switch (num)
				{
				case 6:
					battleSettleTeam = (BattleSettleTeam)obj2;
					if (battleSettleTeam == null || characters == null)
					{
						return;
					}
					num = 10;
					continue;
				case 7:
				{
					FP fP3 = fP;
					float num4 = ((FP*)((nint)(&fP3)))->AsFloat();
					Log.Info((string)(ZString.Format((string)("结算积分 SettleScore: {0}"), (num4))));
					characters.Add(new CharacterSettleData
					{
						vTypeID = battleSettleMember.ConfigId,
						outputDamage = ((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref battleSettleMember.Damage)))->AsInt(),
						explosivePointCount = ((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref battleSettleMember.BoomPoint)))->AsInt(),
						TotalTreatment = ((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref battleSettleMember.Heal)))->AsInt(),
						takeDamage = ((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref battleSettleMember.TakeDamage)))->AsInt(),
						killCount = ((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref battleSettleMember.Kills)))->AsInt(),
						score = (long)Mathf.Round((ExprUtility.Multiply((num4), (-649406715))))
					});
					goto IL_0280;
				}
				case 10:
					members = battleSettleTeam.Members;
					num3 = 0;
					goto IL_0253;
				case 1:
					num3 += 1;
					goto IL_0253;
				case 13:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0169;
				case 0:
					battleSettleMember = members[num3];
					if (battleSettleMember != null)
					{
						if (isWin)
						{
							fP2 = battleSettleMember.ScoreWin;
							goto IL_0342;
						}
						num = 14;
						continue;
					}
					num = 2;
					continue;
				case 8:
					characterSettleData = characters[num2];
					goto IL_015d;
				case 15:
					num = ((num3 < members.Count) ? 0 : 11);
					continue;
				case 3:
					characterSettleData = characters[0];
					num2 = 1;
					goto IL_0169;
				case 14:
					fP2 = battleSettleMember.ScoreLose;
					goto IL_0342;
				case 2:
					Log.LogError((string)(ZString.Format((string)("SetBattleSettlementCharacterList: TeamCode({0}) 角色为 null，跳过结算"), (num3))));
					goto IL_0280;
				case 12:
					num = ((num2 < characters.Count) ? 4 : 5);
					continue;
				case 4:
					if (characters[num2].score > characterSettleData.score)
					{
						num = 8;
						continue;
					}
					goto IL_015d;
				case 11:
					if (characters.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						continue;
					}
					return;
				case 5:
					{
						characterSettleData.isMvp = (byte)(1) != 0;
						return;
					}
					IL_0342:
					fP = fP2;
					num = 7;
					continue;
					IL_0169:
					num = 12;
					continue;
					IL_015d:
					num = 13;
					continue;
					IL_0253:
					num = 15;
					continue;
					IL_0280:
					num = 1;
					continue;
				}
				break;
			}
			obj = ((BattleSettleSource)(source)).TeamOf((teamId));
			goto IL_0334;
			IL_0334:
			obj2 = obj;
			num = 6;
			goto IL_000c;
		}

		public unsafe static void SetBattleSettleCharacterSkillUseData(BattleSettleSource source, int teamId, List<CharacterSettleData> characters)
		{
			int num;
			if (source != null)
			{
				num = 1;
				goto IL_0009;
			}
			object obj = null;
			goto IL_0054;
			IL_0009:
			BattleSettleTeam battleSettleTeam = default;
			object obj2 = default;
			Dictionary<int, CharacterSettleData> dictionary = default;
			BattleSettleMember battleSettleMember = default;
			List<BattleSettleMember> members = default;
			int num2 = default;
			CharacterSettleData value2 = default;
			CharacterStatisticData value = default;
			TeamStatisticData statistic = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					battleSettleTeam = (BattleSettleTeam)obj2;
					if (battleSettleTeam != null && characters != null)
					{
						goto IL_0027;
					}
					return;
				case 0:
				{
					VGame.Core.Pool.PooledObject<Dictionary<int, CharacterSettleData>> pooledObject = VGame.Core.Pool.DictionaryPool<int, CharacterSettleData>.Get(out *(Dictionary<int, CharacterSettleData>*)((UIntPtr)(&dictionary)));
					try
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 12:
								battleSettleMember = members[num2];
								num = ((battleSettleMember == null) ? 5 : 10);
								break;
							case 2:
								value2.BuffInfos = new List<VGame.ModelView.BuffTokenCountInfo>(4);
								value2.BuffInfos.Add(new VGame.ModelView.BuffTokenCountInfo
								{
									BuffId = (0x17CF41DD ^ 399458647),
									Count = ((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref battleSettleMember.FocusTimes)))->AsInt()
								});
								value2.BuffInfos.Add(new VGame.ModelView.BuffTokenCountInfo
								{
									BuffId = 139,
									Count = ((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref battleSettleMember.DodgeTimes)))->AsInt()
								});
								value2.BuffInfos.Add(new VGame.ModelView.BuffTokenCountInfo
								{
									BuffId = (140),
									Count = ((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref battleSettleMember.CrushTimes)))->AsInt()
								});
								value2.BuffInfos.Add(new VGame.ModelView.BuffTokenCountInfo
								{
									BuffId = 141,
									Count = ((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref battleSettleMember.BlockTimes)))->AsInt()
								});
								value = null;
								if (statistic != null)
								{
									num = 7;
									break;
								}
								goto IL_00d3;
							case 6:
								if (num2 >= members.Count)
								{
									return;
								}
								num = 12;
								break;
							case 9:
								num = ((num3 < characters.Count) ? 3 : 11);
								break;
							case 4:
								Log.LogError((string)(ZString.Format((string)("SetBattleSettleCharacterSkillUseData: ConfigId({0}) 在结算数据中找不到，跳过"), (battleSettleMember.ConfigId))));
								goto IL_0201;
							case 10:
								num = (dictionary.TryGetValue(battleSettleMember.ConfigId, out value2) ? 2 : 4);
								break;
							case 5:
								Log.LogError((string)(ZString.Format((string)("SetBattleSettleCharacterSkillUseData: idx({0}) 角色为 null，跳过"), (num2))));
								goto IL_0201;
							default:
								num3 = 0;
								goto IL_00ca;
							case 3:
								dictionary.Add(characters[num3].vTypeID, characters[num3]);
								num3 = ExprUtility.Add((num3), (1));
								goto IL_00ca;
							case 8:
								value2.SkillInfos = BattleSettleUtils.CreateCharacterSkillStatistics((battleSettleMember.ConfigId), (battleSettleMember.Style), (CharacterStatisticData)(value));
								goto IL_0201;
							case 7:
								statistic.CharacterData.TryGetValue(battleSettleMember.ConfigId, out value);
								goto IL_00d3;
							case 0:
								num2 += ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_026b;
							case 11:
								{
									statistic = battleSettleTeam.Statistic;
									members = battleSettleTeam.Members;
									num2 = 0;
									goto IL_026b;
								}
								IL_026b:
								num = 6;
								break;
								IL_00ca:
								num = 9;
								break;
								IL_00d3:
								num = 8;
								break;
								IL_0201:
								num = 0;
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				break;
				IL_0027:
				num = 0;
			}
			obj = ((BattleSettleSource)(source)).TeamOf((teamId));
			goto IL_0054;
			IL_0054:
			obj2 = obj;
			num = 2;
			goto IL_0009;
		}

		private static Dictionary<int, CNumericSkill> GetCharacterSkillCandidates(int characterId, int styleId)
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, CNumericSkill> dictionary = new Dictionary<int, CNumericSkill>();
				List<CNumericSkill>.Enumerator enumerator = ((TBNumericSkill)(((Tables)(CfgManager.tables)).TBNumericSkill)).DataList.GetEnumerator();
				try
				{
					CNumericSkill current = default;
					CNumericSkill value = default;
					ECharacterPassiveType eCharacterPassiveType = default;
					CharacterPassiveSkill characterPassiveSkill = default;
					while (true)
					{
						int num = 9;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (((CNumericSkill)(current)).VTypeID == characterId)
								{
									num = 5;
									continue;
								}
								break;
							case 3:
								if (((CNumericSkill)(current)).PSkillLevel >= ((CNumericSkill)(value)).PSkillLevel)
								{
									break;
								}
								goto IL_0236;
							case 10:
								eCharacterPassiveType = ((CharacterPassiveSkill)(characterPassiveSkill)).SkillType;
								if (eCharacterPassiveType != (ECharacterPassiveType)3)
								{
									num = 8;
									continue;
								}
								goto IL_0197;
							case 1:
								if (((CNumericSkill)(current)).PSkillID != 0)
								{
									num = 7;
									continue;
								}
								break;
							case 6:
								if (dictionary.TryGetValue(((CNumericSkill)(current)).PSkillID, out value))
								{
									num = 3;
									continue;
								}
								goto IL_0236;
							case 9:
								if (enumerator.MoveNext())
								{
									num = 11;
									continue;
								}
								return dictionary;
							case 4:
								if (eCharacterPassiveType != (ECharacterPassiveType)(4))
								{
									num = 2;
									continue;
								}
								goto IL_0197;
							case 8:
								if (eCharacterPassiveType != (ECharacterPassiveType)5)
								{
									num = 4;
									continue;
								}
								goto IL_0197;
							case 2:
								if (eCharacterPassiveType != (ECharacterPassiveType)6)
								{
									break;
								}
								goto IL_0197;
							case 7:
								characterPassiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((((CNumericSkill)(current)).PSkillID), (((CNumericSkill)(current)).PSkillLevel)) as CharacterPassiveSkill;
								if (characterPassiveSkill != null)
								{
									num = 10;
									continue;
								}
								break;
							case 5:
								if (((CNumericSkill)(current)).StyleID == styleId)
								{
									num = 1;
									continue;
								}
								break;
							case 0:
								{
									dictionary[((CNumericSkill)(current)).PSkillID] = current;
									break;
								}
								IL_0236:
								num = 0;
								continue;
								IL_0197:
								num = 6;
								continue;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private static List<SkillCountInfo> CreateCharacterSkillStatistics(int characterId, int styleId, CharacterStatisticData statistics)
		{
			int num = ((statistics == null) ? 4 : 0);
			int num11 = default;
			bool flag = default;
			int num15 = default;
			int num13 = default;
			int num14 = default;
			List<SkillCountInfo> list5 = default;
			Dictionary<int, CNumericSkill> dictionary = default;
			List<SkillCountInfo> list7 = default;
			CNumericSkill cNumericSkill5 = default;
			int num7 = default;
			List<SkillCountInfo> list2 = default;
			CNumericSkill cNumericSkill2 = default;
			int num3 = default;
			CharacterSkillStatisticData value = default;
			List<SkillCountInfo> list6 = default;
			CNumericSkill cNumericSkill4 = default;
			KeyValuePair<int, CNumericSkill> current = default;
			List<SkillCountInfo> list3 = default;
			CNumericSkill cNumericSkill3 = default;
			int num5 = default;
			int num6 = default;
			while (true)
			{
				int num16;
				int num10;
				int num12;
				Dictionary<int, CNumericSkill> dictionary2;
				switch (num)
				{
				case 0:
					num16 = ((statistics.StyleId > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_00d5;
				case 7:
					num10 = num11;
					num12 = statistics.StyleId;
					goto IL_00ff;
				default:
					num16 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00d5;
				case 5:
					num10 = num11;
					num12 = styleId;
					goto IL_00ff;
				case 2:
					flag = (byte)num15 != 0;
					if (!flag)
					{
						num11 = characterId;
						num = 5;
					}
					else
					{
						num11 = characterId;
						num = 7;
					}
					break;
				case 1:
					dictionary2 = BattleSettleUtils.GetCharacterSkillCandidates((num13), (num14));
					list5 = new List<SkillCountInfo>(dictionary2.Count);
					if (!flag)
					{
						dictionary = dictionary2;
						num = 3;
						break;
					}
					goto IL_011d;
				case 3:
					dictionary2 = dictionary;
					Log.Warning((string)(ZString.Format((string)("[Settle]角色 {0} 缺少本场技能统计"), (characterId))));
					goto IL_011d;
				case 6:
					{
						Dictionary<int, CNumericSkill>.Enumerator enumerator = dictionary.GetEnumerator();
						try
						{
							while (true)
							{
								IL_02ac:
								num = 7;
								while (true)
								{
									List<SkillCountInfo> list;
									CNumericSkill cNumericSkill;
									int num2;
									int num4;
									List<SkillCountInfo> list8;
									CNumericSkill cNumericSkill6;
									int num8;
									switch (num)
									{
									case 1:
										list7.Add(BattleSettleUtils.ToSkillData((CNumericSkill)(cNumericSkill5), (ESettlementSkillState)(num7), (0)));
										break;
									case 4:
										list = list2;
										cNumericSkill = cNumericSkill2;
										num2 = num3;
										num4 = ExprUtility.Xor((-2097817526), (-2097817525));
										goto IL_0305;
									case 7:
										if (!enumerator.MoveNext())
										{
											goto end_IL_013f;
										}
										num = 9;
										continue;
									case 10:
									{
										CNumericSkill cNumericSkill7 = ((TBNumericSkill)(((Tables)(CfgManager.tables)).TBNumericSkill)).GetOrDefault((value.NumericSkillId));
										List<SkillCountInfo> list9 = list5;
										int num9 = 1;
										if (!value.IsPassive)
										{
											num3 = num9;
											cNumericSkill2 = cNumericSkill7;
											list2 = list9;
											num = 5;
										}
										else
										{
											num3 = num9;
											cNumericSkill2 = cNumericSkill7;
											list2 = list9;
											num = 4;
										}
										continue;
									}
									case 5:
										list = list2;
										cNumericSkill = cNumericSkill2;
										num2 = num3;
										num4 = value.UseCount;
										goto IL_0305;
									case 8:
										list8 = list6;
										cNumericSkill6 = cNumericSkill4;
										num8 = 2;
										goto IL_0339;
									case 2:
										list8 = list6;
										cNumericSkill6 = cNumericSkill4;
										num8 = ExprUtility.Multiply((-1691519837), (0));
										goto IL_0339;
									case 3:
									{
										List<SkillCountInfo> list4 = list5;
										CNumericSkill value2 = current.Value;
										if (!flag)
										{
											cNumericSkill4 = value2;
											list6 = list4;
											num = 2;
										}
										else
										{
											cNumericSkill4 = value2;
											list6 = list4;
											num = 8;
										}
										continue;
									}
									case 0:
										if (statistics.Skills.TryGetValue(current.Key, out value))
										{
											num = 10;
											continue;
										}
										goto IL_0272;
									case 6:
										list3.Add(BattleSettleUtils.ToSkillData((CNumericSkill)(cNumericSkill3), (ESettlementSkillState)(num5), (num6)));
										break;
									default:
										{
											current = enumerator.Current;
											if (flag)
											{
												num = 0;
												continue;
											}
											goto IL_0272;
										}
										IL_0305:
										num6 = num4;
										num5 = num2;
										cNumericSkill3 = cNumericSkill;
										list3 = list;
										num = 6;
										continue;
										IL_0272:
										num = 3;
										continue;
										IL_0339:
										num7 = num8;
										cNumericSkill5 = cNumericSkill6;
										list7 = list8;
										num = 1;
										continue;
									}
									goto IL_02ac;
									continue;
									end_IL_013f:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						switch (0)
						{
						default:
							list5.Sort(CompareCharacterSkillStatistics);
							return list5;
						}
					}
					IL_00ff:
					num14 = num12;
					num13 = num10;
					num = 1;
					break;
					IL_011d:
					dictionary = dictionary2;
					num = 6;
					break;
					IL_00d5:
					num15 = num16;
					num = 2;
					break;
				}
			}
		}

		public static int CompareCharacterSkillStatistics(SkillCountInfo a, SkillCountInfo b)
		{
			int num = 14;
			CNumericSkill cNumericSkill2 = default;
			CNumericSkill cNumericSkill = default;
			CharacterPassiveSkill characterPassiveSkill = default;
			object obj5 = default;
			object obj10 = default;
			int num7 = default;
			int num3 = default;
			int num8 = default;
			int num2 = default;
			object obj9 = default;
			object obj3 = default;
			object obj2 = default;
			int num4 = default;
			while (true)
			{
				int num9;
				object obj7;
				object obj6;
				object obj4;
				int num5;
				object obj8;
				int num6;
				switch (num)
				{
				case 2:
					num9 = 0;
					goto IL_02db;
				default:
					cNumericSkill2 = ((TBNumericSkill)(((Tables)(CfgManager.tables)).TBNumericSkill)).GetOrDefault((a.NumericSkillId));
					cNumericSkill = ((TBNumericSkill)(((Tables)(CfgManager.tables)).TBNumericSkill)).GetOrDefault((b.NumericSkillId));
					if (cNumericSkill2 == null)
					{
						obj7 = null;
						goto IL_025b;
					}
					num = 9;
					break;
				case 7:
					num9 = 1;
					goto IL_02db;
				case 0:
					characterPassiveSkill = (CharacterPassiveSkill)obj5;
					if (cNumericSkill == null)
					{
						obj6 = null;
						goto IL_0269;
					}
					num = 16;
					break;
				case 12:
					obj4 = obj10;
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02a1;
				case 8:
					obj4 = obj10;
					num5 = 0;
					goto IL_02a1;
				case 15:
					num = ((num7 != 0) ? 2 : 7);
					break;
				case 4:
					obj8 = obj10;
					if (((CharacterPassiveSkill)(characterPassiveSkill)).SkillType != (ECharacterPassiveType)5)
					{
						goto IL_0285;
					}
					obj10 = obj8;
					num = 8;
					break;
				case 13:
					num3 = num8;
					num = ((num2 != num3) ? 1 : 3);
					break;
				case 6:
					obj8 = obj9;
					if (characterPassiveSkill != null)
					{
						obj10 = obj8;
						num = 4;
						break;
					}
					goto IL_0285;
				case 16:
					obj6 = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((((CNumericSkill)(cNumericSkill)).PSkillID), (((CNumericSkill)(cNumericSkill)).PSkillLevel)) as CharacterPassiveSkill;
					goto IL_0269;
				case 10:
					num6 = 0;
					goto IL_02cd;
				case 11:
					num6 = ((((CharacterPassiveSkill)(obj3)).SkillType == (ECharacterPassiveType)5) ? 1 : 0);
					goto IL_02cd;
				case 9:
					obj7 = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((((CNumericSkill)(cNumericSkill2)).PSkillID), (((CNumericSkill)(cNumericSkill2)).PSkillLevel)) as CharacterPassiveSkill;
					goto IL_025b;
				case 3:
					return a.ID.CompareTo(b.ID);
				case 5:
				{
					object obj = obj2;
					num2 = num4;
					if (obj == null)
					{
						obj3 = obj;
						num = 10;
					}
					else
					{
						obj3 = obj;
						num = 11;
					}
					break;
				}
				case 1:
					{
						return num2.CompareTo(num3);
					}
					IL_02a1:
					num4 = num5;
					obj2 = obj4;
					num = 5;
					break;
					IL_02cd:
					num7 = num6;
					num = 15;
					break;
					IL_025b:
					obj5 = obj7;
					num = 0;
					break;
					IL_0269:
					obj9 = obj6;
					num = 6;
					break;
					IL_02db:
					num8 = num9;
					num = 13;
					break;
					IL_0285:
					obj10 = obj8;
					num = 12;
					break;
				}
			}
		}

		private static SkillCountInfo ToSkillData(CNumericSkill conf, ESettlementSkillState state, int useTime = 0)
		{
			return new SkillCountInfo
			{
				ID = ((CNumericSkill)(conf)).PSkillID,
				NumericSkillId = ((CNumericSkill)(conf)).Id,
				Count = useTime,
				State = state
			};
		}

		public unsafe static void SetReportData(List<CharacterSettleData> characters, List<CharacterBattleReport> characterBattleReports)
		{
			switch (0)
			{
			default:
			{
				Dictionary<IPCharacterEnum, CharacterBattleReport> dictionary = default;
				VGame.Core.Pool.PooledObject<Dictionary<IPCharacterEnum, CharacterBattleReport>> pooledObject = VGame.Core.Pool.DictionaryPool<IPCharacterEnum, CharacterBattleReport>.Get(out *(Dictionary<IPCharacterEnum, CharacterBattleReport>*)((UIntPtr)(&dictionary)));
				try
				{
					switch (0)
					{
					default:
					{
						List<CharacterBattleReport>.Enumerator enumerator = characterBattleReports.GetEnumerator();
						int num;
						try
						{
							while (true)
							{
								IL_008a:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0057;
										}
										num = 0;
										continue;
									}
									CharacterBattleReport current = enumerator.Current;
									dictionary[current.ipID] = current;
									goto IL_008a;
									continue;
									end_IL_0057:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 0;
						int num3 = default;
						CCharacter cCharacter = default;
						CharacterSettleData characterSettleData5 = default;
						int isOnStage = default;
						CharacterSettleData characterSettleData2 = default;
						CUnit cUnit = default;
						CharacterSettleData characterSettleData3 = default;
						while (true)
						{
							CharacterSettleData characterSettleData;
							int num2;
							switch (num)
							{
							case 1:
								num3 += 1;
								goto IL_0181;
							default:
								num3 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_0181;
							case 3:
								if (dictionary.ContainsKey(((CCharacter)(cCharacter)).IpId))
								{
									num = 8;
									continue;
								}
								goto IL_010f;
							case 9:
								characterSettleData5.isOnStage = isOnStage;
								goto IL_010f;
							case 2:
								characterSettleData = characterSettleData2;
								num2 = 0;
								break;
							case 7:
								cCharacter = cUnit as CCharacter;
								if (cCharacter != null)
								{
									num = 3;
									continue;
								}
								goto IL_010f;
							case 4:
								characterSettleData3 = characters[num3];
								cUnit = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((characterSettleData3.vTypeID));
								if (cUnit != null)
								{
									num = 7;
									continue;
								}
								goto IL_010f;
							case 6:
								if (num3 < characters.Count)
								{
									num = 4;
									continue;
								}
								return;
							case 8:
							{
								CharacterBattleReport characterBattleReport = dictionary[((CCharacter)(cCharacter)).IpId];
								characterSettleData3.ipID = characterBattleReport.ipID;
								characterSettleData3.teamIndex = characterBattleReport.teamIdx;
								characterSettleData3.vTypeID = characterBattleReport.vType;
								characterSettleData3.styleID = characterBattleReport.style;
								CharacterSettleData characterSettleData4 = characterSettleData3;
								if (!characterBattleReport.bOnStage)
								{
									characterSettleData2 = characterSettleData4;
									num = 2;
								}
								else
								{
									characterSettleData2 = characterSettleData4;
									num = 5;
								}
								continue;
							}
							case 5:
								{
									characterSettleData = characterSettleData2;
									num2 = 1;
									break;
								}
								IL_0181:
								num = 6;
								continue;
								IL_010f:
								num = 1;
								continue;
							}
							isOnStage = num2;
							characterSettleData5 = characterSettleData;
							num = 9;
						}
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private static List<SkillCountInfo> ConvertServerCharacterSkills(int characterId, int styleId, IEnumerable<SkillUseCountInfo> reportedSkills)
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, CNumericSkill> dictionary = BattleSettleUtils.GetCharacterSkillCandidates((characterId), (styleId));
				Dictionary<int, SkillCountInfo> dictionary2 = new Dictionary<int, SkillCountInfo>();
				using (IEnumerator<SkillUseCountInfo> enumerator = reportedSkills.GetEnumerator())
				{
					SkillCountInfo value = default;
					CNumericSkill cNumericSkill = default;
					SkillUseCountInfo current = default;
					int num2 = default;
					while (true)
					{
						IL_01ac:
						int num = 3;
						while (true)
						{
							int num3;
							switch (num)
							{
							case 3:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0043;
								}
								num = 2;
								continue;
							case 10:
								if (((CNumericSkill)(((TBNumericSkill)(((Tables)(CfgManager.tables)).TBNumericSkill)).GetOrDefault((value.NumericSkillId)))).PSkillLevel >= ((CNumericSkill)(cNumericSkill)).PSkillLevel)
								{
									break;
								}
								goto IL_028c;
							case 4:
								if (!dictionary.ContainsKey(((CNumericSkill)(cNumericSkill)).PSkillID))
								{
									goto IL_0211;
								}
								num = 1;
								continue;
							default:
								current = enumerator.Current;
								cNumericSkill = ((TBNumericSkill)(((Tables)(CfgManager.tables)).TBNumericSkill)).GetOrDefault((((SkillUseCountInfo)(current)).SkillId));
								if (cNumericSkill != null)
								{
									num = 9;
									continue;
								}
								goto IL_0211;
							case 6:
								num3 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_0298;
							case 8:
								num3 = 1;
								goto IL_0298;
							case 7:
							{
								ESettlementSkillState eSettlementSkillState = (ESettlementSkillState)num2;
								dictionary2[((CNumericSkill)(cNumericSkill)).PSkillID] = BattleSettleUtils.ToSkillData((CNumericSkill)(cNumericSkill), (ESettlementSkillState)((int)eSettlementSkillState), (((SkillUseCountInfo)(current)).Count));
								break;
							}
							case 1:
								if (dictionary2.TryGetValue(((CNumericSkill)(cNumericSkill)).PSkillID, out value))
								{
									num = 10;
									continue;
								}
								goto IL_028c;
							case 5:
								if (((CNumericSkill)(cNumericSkill)).StyleID == styleId)
								{
									num = 4;
									continue;
								}
								goto IL_0211;
							case 11:
								num = ((((SkillUseCountInfo)(current)).Count > 0) ? 8 : 6);
								continue;
							case 0:
								Log.Warning((string)(ZString.Format((string)("[BattleStatisticsSkillDebug]角色={0} 风格={1} 无效回传 NumericSkillId={2}"), (characterId), (styleId), (((SkillUseCountInfo)(current)).SkillId))));
								break;
							case 9:
								{
									if (((CNumericSkill)(cNumericSkill)).VTypeID == characterId)
									{
										num = 5;
										continue;
									}
									goto IL_0211;
								}
								IL_028c:
								num = 11;
								continue;
								IL_0211:
								num = 0;
								continue;
								IL_0298:
								num2 = num3;
								num = 7;
								continue;
							}
							goto IL_01ac;
							continue;
							end_IL_0043:
							break;
						}
						break;
					}
				}
				switch (0)
				{
				default:
				{
					List<SkillCountInfo> list = new List<SkillCountInfo>(dictionary.Count);
					Dictionary<int, CNumericSkill>.Enumerator enumerator2 = dictionary.GetEnumerator();
					try
					{
						List<SkillCountInfo> list3 = default;
						SkillCountInfo value2 = default;
						KeyValuePair<int, CNumericSkill> current2 = default;
						SkillCountInfo item = default;
						List<SkillCountInfo> list4 = default;
						while (true)
						{
							IL_0321:
							int num = 4;
							while (true)
							{
								List<SkillCountInfo> list2;
								SkillCountInfo skillCountInfo;
								switch (num)
								{
								case 3:
									list2 = list3;
									skillCountInfo = value2;
									break;
								default:
									current2 = enumerator2.Current;
									if (!dictionary2.TryGetValue(current2.Key, out value2))
									{
										list3 = list;
										num = 1;
									}
									else
									{
										list3 = list;
										num = 3;
									}
									continue;
								case 4:
									if (enumerator2.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_02f0;
								case 1:
									list2 = list3;
									skillCountInfo = BattleSettleUtils.ToSkillData((CNumericSkill)(current2.Value), (ESettlementSkillState)(0), (0));
									break;
								case 2:
									goto IL_037d;
								}
								item = skillCountInfo;
								list4 = list2;
								num = 2;
								continue;
								IL_037d:
								list4.Add(item);
								goto IL_0321;
								continue;
								end_IL_02f0:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					switch (0)
					{
					default:
						list.Sort(CompareCharacterSkillStatistics);
						return list;
					}
				}
				}
			}
			}
		}

		public static BattleSettleData ConvertSettleDataFromServer(BattleSettleInfo info, BattleSettleData localSettle = null)
		{
			if (info == null)
			{
				return null;
			}
			switch (0)
			{
			default:
			{
				List<CharacterSettleData> list = new List<CharacterSettleData>();
				using (IEnumerator<CharacterSettleInfo> enumerator = ((BattleSettleInfo)(info)).CharacterSettleInfoList.GetEnumerator())
				{
					int? num2 = default;
					object obj3 = default;
					object obj6 = default;
					object obj8 = default;
					object obj = default;
					<>c__DisplayClass30_0 obj2 = default;
					List<SkillCountInfo> skillInfos = default;
					List<VGame.ModelView.BuffTokenCountInfo> list2 = default;
					while (true)
					{
						IL_02cc:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_02b2;
								}
								num = 7;
								while (true)
								{
									object obj5;
									object obj4;
									object obj7;
									int? num3;
									switch (num)
									{
									case 8:
										obj5 = null;
										goto IL_01d9;
									case 10:
										if (num2 != ((BattleSettleInfo)(info)).DungeonId)
										{
											obj4 = null;
											goto IL_01af;
										}
										num = 0;
										continue;
									case 3:
									{
										object obj9 = obj3;
										if (obj9 == null)
										{
											obj6 = obj9;
											num = 8;
										}
										else
										{
											obj6 = obj9;
											num = 9;
										}
										continue;
									}
									case 2:
										obj7 = obj8;
										if (obj7 == null)
										{
											obj = obj7;
											num = 4;
											continue;
										}
										goto IL_01f5;
									case 6:
										num3 = null;
										goto IL_01a1;
									case 1:
										num3 = localSettle.DungeonID;
										goto IL_01a1;
									case 0:
										obj4 = localSettle.Characters.Find(obj2.<ConvertSettleDataFromServer>b__0);
										goto IL_01af;
									default:
										obj2 = new <>c__DisplayClass30_0();
										obj2.characterInfo = enumerator.Current;
										num = ((localSettle == null) ? 6 : 1);
										continue;
									case 4:
										obj7 = BattleSettleUtils.ConvertServerCharacterSkills((((CharacterSettleInfo)(obj2.characterInfo)).VtypeId), (((CharacterSettleInfo)(obj2.characterInfo)).StyleId), (IEnumerable<SkillUseCountInfo>)(((CharacterSettleInfo)(obj2.characterInfo)).SkillUseCountInfoList));
										goto IL_01f5;
									case 9:
										obj5 = ((CharacterSettleData)obj6).SkillInfos;
										goto IL_01d9;
									case 5:
										{
											skillInfos = (List<SkillCountInfo>)obj;
											list2 = new List<VGame.ModelView.BuffTokenCountInfo>();
											using (IEnumerator<Vcm.Protocol.BuffTokenCountInfo> enumerator2 = ((CharacterSettleInfo)(obj2.characterInfo)).BuffTokenCountInfoList.GetEnumerator())
											{
												while (true)
												{
													IL_0283:
													num = 1;
													while (true)
													{
														switch (num)
														{
														case 1:
															if (enumerator2.MoveNext())
															{
																num = 0;
																continue;
															}
															goto end_IL_022e;
														}
														Vcm.Protocol.BuffTokenCountInfo current = enumerator2.Current;
														list2.Add(new VGame.ModelView.BuffTokenCountInfo
														{
															BuffId = ((Vcm.Protocol.BuffTokenCountInfo)(current)).BuffId,
															Count = ((Vcm.Protocol.BuffTokenCountInfo)(current)).TriggerCount
														});
														goto IL_0283;
														continue;
														end_IL_022e:
														break;
													}
													break;
												}
											}
											num = 1;
											break;
										}
										IL_01af:
										obj3 = obj4;
										num = 3;
										continue;
										IL_01d9:
										obj8 = obj5;
										num = 2;
										continue;
										IL_01a1:
										num2 = num3;
										num = 10;
										continue;
										IL_01f5:
										obj = obj7;
										num = 5;
										continue;
									}
									break;
								}
								continue;
							}
							list.Add(new CharacterSettleData
							{
								ipID = (IPCharacterEnum)((CharacterSettleInfo)(obj2.characterInfo)).CharacterId,
								outputDamage = ((CharacterSettleInfo)(obj2.characterInfo)).TotalDamage,
								explosivePointCount = ((CharacterSettleInfo)(obj2.characterInfo)).GetExplosivePointCount,
								takeDamage = ((CharacterSettleInfo)(obj2.characterInfo)).TakeDamage,
								TotalTreatment = ((CharacterSettleInfo)(obj2.characterInfo)).TotalTreatment,
								killCount = ((CharacterSettleInfo)(obj2.characterInfo)).KillCount,
								score = ((CharacterSettleInfo)(obj2.characterInfo)).BattleScore,
								isMvp = ((uint)((CharacterSettleInfo)(obj2.characterInfo)).IsMvp > (uint)(0)),
								SkillInfos = skillInfos,
								BuffInfos = list2,
								vTypeID = ((CharacterSettleInfo)(obj2.characterInfo)).VtypeId,
								styleID = ((CharacterSettleInfo)(obj2.characterInfo)).StyleId,
								isOnStage = ((CharacterSettleInfo)(obj2.characterInfo)).IsOnStage,
								teamIndex = ((CharacterSettleInfo)(obj2.characterInfo)).TeamIndex
							});
							goto IL_02cc;
							continue;
							end_IL_02b2:
							break;
						}
						break;
					}
				}
				switch (0)
				{
				default:
				{
					List<TeamSettleInfo> list3 = new List<TeamSettleInfo>();
					using (IEnumerator<TeamSettleInfo> enumerator3 = ((BattleSettleInfo)(info)).TeamSettleInfo.GetEnumerator())
					{
						while (true)
						{
							IL_048b:
							int num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator3.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_0465;
								}
								TeamSettleInfo current2 = enumerator3.Current;
								list3.Add(current2);
								goto IL_048b;
								continue;
								end_IL_0465:
								break;
							}
							break;
						}
					}
					return 0 switch
					{
						_ => new BattleSettleData
						{
							DungeonID = ((BattleSettleInfo)(info)).DungeonId,
							MatchResult = (EBattleResultType)((BattleSettleInfo)(info)).MatchResult,
							Characters = list,
							Teams = list3,
							RemainTimes = ((BattleSettleInfo)(info)).RemainTimes,
							Fans = ((BattleSettleInfo)(info)).Fans,
							Points = ((BattleSettleInfo)(info)).RewardPoints,
							UnlockShopLevel = ((BattleSettleInfo)(info)).UnlockShopLevel,
							Score = ((BattleSettleInfo)(info)).Score,
							ScoreDelta = ((BattleSettleInfo)(info)).ScoreDelta,
							IsFinalScoreMatch = ((uint)((BattleSettleInfo)(info)).IsFinalScoreMatch > (uint)(0)),
							IsPromotionPass = ((uint)((BattleSettleInfo)(info)).IsPromotionPass > (uint)ExprUtility.Multiply((-1691519837), (0))),
							PromotionThreshold = ((BattleSettleInfo)(info)).PromotionThreshold,
							ChangePressure = ((BattleSettleInfo)(info)).ChangePressure
						}, 
					};
				}
				}
			}
			}
		}

		public static BattleSettleInfo ConvertSettleDataToServer(BattleSettleData data)
		{
			if (data != null)
			{
				switch (0)
				{
				default:
				{
					List<CharacterSettleInfo> list = new List<CharacterSettleInfo>();
					List<CharacterSettleData>.Enumerator enumerator = data.Characters.GetEnumerator();
					try
					{
						CharacterSettleData current = default;
						List<SkillUseCountInfo> list4 = default;
						List<Vcm.Protocol.BuffTokenCountInfo> list6 = default;
						CharacterSettleInfo characterSettleInfo4 = default;
						CharacterSettleInfo characterSettleInfo2 = default;
						List<CharacterSettleInfo> list3 = default;
						int num3 = default;
						CharacterSettleInfo characterSettleInfo6 = default;
						CharacterSettleInfo characterSettleInfo7 = default;
						List<CharacterSettleInfo> list8 = default;
						while (true)
						{
							IL_0227:
							int num = 0;
							while (true)
							{
								List<CharacterSettleInfo> list2;
								CharacterSettleInfo characterSettleInfo;
								CharacterSettleInfo characterSettleInfo3;
								int num2;
								switch (num)
								{
								case 0:
								{
									if (!enumerator.MoveNext())
									{
										goto end_IL_01f0;
									}
									switch (0)
									{
									}
									current = enumerator.Current;
									list4 = new List<SkillUseCountInfo>();
									List<SkillCountInfo>.Enumerator enumerator2 = current.SkillInfos.GetEnumerator();
									try
									{
										while (true)
										{
											IL_00df:
											num = 1;
											while (true)
											{
												switch (num)
												{
												case 1:
													if (enumerator2.MoveNext())
													{
														num = 0;
														continue;
													}
													goto end_IL_0080;
												}
												SkillCountInfo current2 = enumerator2.Current;
												List<SkillUseCountInfo> list5 = list4;
												SkillUseCountInfo skillUseCountInfo = new SkillUseCountInfo();
												((SkillUseCountInfo)(skillUseCountInfo)).SkillId = (current2.NumericSkillId);
												((SkillUseCountInfo)(skillUseCountInfo)).Count = (current2.Count);
												list5.Add(skillUseCountInfo);
												goto IL_00df;
												continue;
												end_IL_0080:
												break;
											}
											break;
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									switch (0)
									{
									}
									list6 = new List<Vcm.Protocol.BuffTokenCountInfo>();
									List<VGame.ModelView.BuffTokenCountInfo>.Enumerator enumerator3 = current.BuffInfos.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0162:
											num = 1;
											while (true)
											{
												switch (num)
												{
												case 1:
													if (!enumerator3.MoveNext())
													{
														goto end_IL_0151;
													}
													num = 0;
													continue;
												}
												VGame.ModelView.BuffTokenCountInfo current3 = enumerator3.Current;
												List<Vcm.Protocol.BuffTokenCountInfo> list7 = list6;
												Vcm.Protocol.BuffTokenCountInfo buffTokenCountInfo = new Vcm.Protocol.BuffTokenCountInfo();
												((Vcm.Protocol.BuffTokenCountInfo)(buffTokenCountInfo)).BuffId = (current3.BuffId);
												((Vcm.Protocol.BuffTokenCountInfo)(buffTokenCountInfo)).TriggerCount = (current3.Count);
												list7.Add(buffTokenCountInfo);
												goto IL_0162;
												continue;
												end_IL_0151:
												break;
											}
											break;
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									num = 1;
									continue;
								}
								default:
								{
									CharacterSettleInfo characterSettleInfo5 = new CharacterSettleInfo();
									((CharacterSettleInfo)(characterSettleInfo5)).CharacterId = ((int)current.ipID);
									((CharacterSettleInfo)(characterSettleInfo5)).TotalDamage = (current.outputDamage);
									((CharacterSettleInfo)(characterSettleInfo5)).GetExplosivePointCount = (current.explosivePointCount);
									((CharacterSettleInfo)(characterSettleInfo5)).TakeDamage = (current.takeDamage);
									((CharacterSettleInfo)(characterSettleInfo5)).TotalTreatment = (current.TotalTreatment);
									((CharacterSettleInfo)(characterSettleInfo5)).KillCount = (current.killCount);
									((CharacterSettleInfo)(characterSettleInfo5)).BattleScore = (current.score);
									if (!current.isMvp)
									{
										characterSettleInfo4 = characterSettleInfo5;
										characterSettleInfo2 = characterSettleInfo5;
										list3 = list;
										num = 4;
									}
									else
									{
										characterSettleInfo4 = characterSettleInfo5;
										characterSettleInfo2 = characterSettleInfo5;
										list3 = list;
										num = 2;
									}
									continue;
								}
								case 3:
									goto IL_02be;
								case 2:
									list2 = list3;
									characterSettleInfo = characterSettleInfo2;
									characterSettleInfo3 = characterSettleInfo4;
									num2 = 1;
									break;
								case 4:
									list2 = list3;
									characterSettleInfo = characterSettleInfo2;
									characterSettleInfo3 = characterSettleInfo4;
									num2 = 0;
									break;
								}
								num3 = num2;
								characterSettleInfo6 = characterSettleInfo3;
								characterSettleInfo7 = characterSettleInfo;
								list8 = list2;
								num = 3;
								continue;
								IL_02be:
								List<CharacterSettleInfo> list9 = list8;
								CharacterSettleInfo characterSettleInfo8 = characterSettleInfo7;
								((CharacterSettleInfo)(characterSettleInfo6)).IsMvp = (num3);
								((RepeatedField<SkillUseCountInfo>)(((CharacterSettleInfo)(characterSettleInfo8)).SkillUseCountInfoList)).Add((IEnumerable<SkillUseCountInfo>)(list4));
								((RepeatedField<Vcm.Protocol.BuffTokenCountInfo>)(((CharacterSettleInfo)(characterSettleInfo8)).BuffTokenCountInfoList)).Add((IEnumerable<Vcm.Protocol.BuffTokenCountInfo>)(list6));
								((CharacterSettleInfo)(characterSettleInfo8)).VtypeId = (current.vTypeID);
								((CharacterSettleInfo)(characterSettleInfo8)).StyleId = (current.styleID);
								((CharacterSettleInfo)(characterSettleInfo8)).IsOnStage = (current.isOnStage);
								((CharacterSettleInfo)(characterSettleInfo8)).TeamIndex = (current.teamIndex);
								list9.Add(characterSettleInfo8);
								goto IL_0227;
								continue;
								end_IL_01f0:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					switch (0)
					{
					default:
					{
						BattleSettleInfo battleSettleInfo = new BattleSettleInfo();
						((BattleSettleInfo)(battleSettleInfo)).DungeonId = (data.DungeonID);
						((BattleSettleInfo)(battleSettleInfo)).MatchResult = ((int)data.MatchResult);
						((RepeatedField<CharacterSettleInfo>)(((BattleSettleInfo)(battleSettleInfo)).CharacterSettleInfoList)).Add((IEnumerable<CharacterSettleInfo>)(list));
						((BattleSettleInfo)(battleSettleInfo)).RemainTimes = (data.RemainTimes);
						((BattleSettleInfo)(battleSettleInfo)).Fans = (data.Fans);
						((BattleSettleInfo)(battleSettleInfo)).RewardPoints = (data.Points);
						((BattleSettleInfo)(battleSettleInfo)).UnlockShopLevel = (data.UnlockShopLevel);
						((BattleSettleInfo)(battleSettleInfo)).Score = (data.Score);
						((BattleSettleInfo)(battleSettleInfo)).ScoreDelta = (data.ScoreDelta);
						return battleSettleInfo;
					}
					}
				}
				}
			}
			return null;
		}

		public static void CloseAllSettlementPanel()
		{
			BattleSettleSceneHelper.DestorySettleScene();
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene clientScene = YIUIComponent.ClientScene;
			Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
			{
				PanelName = "BattleStatisticsDefeatPanel"
			};
			TraceRt.ViewEnter((ExprUtility.Add((-1494273302), (1566625207))));
			((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_CloseUIPanel));
			TraceRt.ViewExit();
			ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
			Scene clientScene2 = YIUIComponent.ClientScene;
			Evt_CloseUIPanel evt_CloseUIPanel2 = new Evt_CloseUIPanel
			{
				PanelName = "BattleSettlementOutcomePanel"
			};
			TraceRt.ViewEnter((14649398));
			((ET.EventSystem)(eventSystem2)).Publish((Scene)(clientScene2), (evt_CloseUIPanel2));
			TraceRt.ViewExit();
			ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
			Scene clientScene3 = YIUIComponent.ClientScene;
			Evt_CloseUIPanel evt_CloseUIPanel3 = new Evt_CloseUIPanel
			{
				PanelName = "CultivationPromotionResultPanel"
			};
			TraceRt.ViewEnter((465979003));
			((ET.EventSystem)(eventSystem3)).Publish((Scene)(clientScene3), (evt_CloseUIPanel3));
			TraceRt.ViewExit();
			ET.EventSystem eventSystem4 = ET.Singleton<ET.EventSystem>.Instance;
			Scene clientScene4 = YIUIComponent.ClientScene;
			Evt_CloseUIPanel evt_CloseUIPanel4 = new Evt_CloseUIPanel
			{
				PanelName = "BattleSettlementScorePanel"
			};
			TraceRt.ViewEnter((471366104));
			((ET.EventSystem)(eventSystem4)).Publish((Scene)(clientScene4), (evt_CloseUIPanel4));
			TraceRt.ViewExit();
			ET.EventSystem eventSystem5 = ET.Singleton<ET.EventSystem>.Instance;
			Scene clientScene5 = YIUIComponent.ClientScene;
			Evt_CloseUIPanel evt_CloseUIPanel5 = new Evt_CloseUIPanel
			{
				PanelName = "BattleStatisticsPanel"
			};
			TraceRt.ViewEnter((ExprUtility.Add((-1987390770), (2067036439))));
			((ET.EventSystem)(eventSystem5)).Publish((Scene)(clientScene5), (evt_CloseUIPanel5));
			TraceRt.ViewExit();
		}

		[AsyncStateMachine(typeof(<OpenBattleSettlementPanel>d__33))]
		public unsafe static ETTask OpenBattleSettlementPanel(BattleSettlementData viewData)
		{
			<OpenBattleSettlementPanel>d__33 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.viewData = viewData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleSettleUtils.<OpenBattleSettlementPanel>d__33*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void OnOpenBattleSettlementWinner(Evt_UI_OpenBattleSettlementWinner evt)
		{
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene clientScene = YIUIComponent.ClientScene;
			Evt_ShowUIPanel<IPCharacterEnum> evt_ShowUIPanel = new Evt_ShowUIPanel<IPCharacterEnum>
			{
				PanelName = "BattleSettlementWinnerPanel",
				p1 = evt.IPCharacterEnum
			};
			TraceRt.ViewEnter((471467724));
			((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (evt_ShowUIPanel));
			TraceRt.ViewExit();
		}

		[AsyncStateMachine(typeof(<PreloadBattleSettlementUI>d__39))]
		public static Task<GameObject> PreloadBattleSettlementUI(AssetScopeBinder.LoaderLease lease)
		{
			<PreloadBattleSettlementUI>d__39 stateMachine = default;
			stateMachine.<>t__builder = AsyncTaskMethodBuilder<GameObject>.Create();
			stateMachine.lease = lease;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		private static bool IsLeaseActive(AssetScopeBinder.LoaderLease lease)
		{
			int num = 1;
			LoaderComponent loaderComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 2:
					return ((LoaderComponent)(loaderComponent)).IsLeaseActive((ALoader)(lease.Loader), (lease.LeaseId));
				}
				LoaderComponent loaderComponent2 = ET.Singleton<LoaderComponent>.Instance;
				if (loaderComponent2 == null)
				{
					loaderComponent = loaderComponent2;
					num = 0;
				}
				else
				{
					loaderComponent = loaderComponent2;
					num = 2;
				}
			}
		}

		[AsyncStateMachine(typeof(<PreloadBattleSettleCameraCacs>d__41))]
		private unsafe static ETTask PreloadBattleSettleCameraCacs(GameObject settleSceneAsset, ALoader loader)
		{
			<PreloadBattleSettleCameraCacs>d__41 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.settleSceneAsset = settleSceneAsset;
			obj.loader = loader;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleSettleUtils.<PreloadBattleSettleCameraCacs>d__41*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenBattleSettleScene>d__42))]
		public unsafe static ETTask OpenBattleSettleScene(BattleSettlementData viewData)
		{
			<OpenBattleSettleScene>d__42 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.viewData = viewData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleSettleUtils.<OpenBattleSettleScene>d__42*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowBattleSettleScene>d__43))]
		internal unsafe static ETTask<SceneCharacterManager> ShowBattleSettleScene(BattleSettlementData viewData, GameObject prefab, AssetScopeBinder.LoaderLease lease, Func<bool> isCurrent, Func<GameObject, bool> bindScene = null)
		{
			<ShowBattleSettleScene>d__43 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<SceneCharacterManager>.Create();
			obj.viewData = viewData;
			obj.prefab = prefab;
			obj.lease = lease;
			obj.isCurrent = isCurrent;
			obj.bindScene = bindScene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<SceneCharacterManager>*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleSettleUtils.<ShowBattleSettleScene>d__43*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<SceneCharacterManager>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
