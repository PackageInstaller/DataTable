namespace VGame.Battle.Function
{
	internal static class BattleSessionLoop
	{
		internal static void FillRoundEndArgs(int[] args, int winner, int randomParam, ulong hash, int endFrame)
		{
			args[ExprUtility.Multiply((-1691519837), (0))] = winner;
			args[1] = 0;
			args[2] = randomParam;
			args[3] = (int)hash;
			args[ExprUtility.Add((2018297415), (-2018297411))] = (int)(hash >> 32);
			args[5] = endFrame;
		}

		internal unsafe static void ApplyPausedInput(BattlePlayerComponent player, SyncFrame input)
		{
			int num = 2;
			BattleExecutionContext.ExecutionScope executionScope4 = default;
			BattleExecutionContext.ExecutionScope executionScope2 = default;
			Action<int> action = default;
			while (true)
			{
				BattleExecutionContext.ExecutionScope executionScope3;
				switch (num)
				{
				default:
					if (!((BattleExecutionContext)(((BattlePlayerComponent)(player)).Context)).TryEnterLogicScope((string)("Battle.PausedInput"), out *(BattleExecutionContext.ExecutionScope*)((UIntPtr)(&executionScope4)), (((byte)(1))) != 0))
					{
						num = 0;
						break;
					}
					executionScope3 = executionScope4;
					goto IL_0063;
				case 0:
					executionScope3 = default;
					goto IL_0063;
				case 1:
					{
						BattleExecutionContext.ExecutionScope executionScope = executionScope2;
						try
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									return;
								case 2:
									action(((BattlePlayerComponent)(player)).FrameIndex);
									return;
								}
								((BattlePlayerComponent)(player)).ExecFrameCmd((SyncFrame)(input));
								Action<int> action2 = ((BattlePlayerComponent)(player)).RecordStepCompleted;
								if (action2 == null)
								{
									action = action2;
									num = 0;
								}
								else
								{
									action = action2;
									num = 2;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)executionScope/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_0063:
					executionScope2 = executionScope3;
					num = 1;
					break;
				}
			}
		}

		internal static void RealStartBattle(Scene scene)
		{
			switch (0)
			{
			default:
			{
				BattlePlayerComponent battlePlayerComponent = ((Entity)(scene)).GetComponent<BattlePlayerComponent>();
				BattleExecutionContext battleExecutionContext = ((BattlePlayerComponent)(battlePlayerComponent)).Context;
				BattleExecutionContext.ExecutionScope executionScope = ((BattleExecutionContext)(battleExecutionContext)).EnterLogicScope((string)("Battle.RealStartBattle"), (((byte)(0))) != 0);
				try
				{
					int num = 5;
					BattleWorldChannel battleWorldChannel = default;
					IBattleLogicTickTimerService battleLogicTickTimerService = default;
					BattleScriptComponent battleScriptComponent = default;
					ulong num2 = default;
					while (true)
					{
						switch (num)
						{
						case 9:
						{
							BattleWorldChannel battleWorldChannel2 = BattleWorldChannel.Find((BattleExecutionContext)(battleExecutionContext));
							if (battleWorldChannel2 == null)
							{
								battleWorldChannel = battleWorldChannel2;
								num = 3;
							}
							else
							{
								battleWorldChannel = battleWorldChannel2;
								num = 8;
							}
							break;
						}
						case 7:
							((IBattleLogicTickTimerService)(battleLogicTickTimerService)).BeginBattle();
							goto case 0;
						case 6:
							FrameSyncDebug.BeginRecording((battlePlayerComponent));
							goto IL_0177;
						default:
							battleScriptComponent = ((Entity)(scene)).GetComponent<BattleScriptComponent>();
							if (((BattleScriptComponent)(battleScriptComponent)).PrepareBattleStart())
							{
								num = 1;
								break;
							}
							return;
						case 2:
							num2 = BattleUtil.GenerateOpeningHash((BattlePlayerComponent)(battlePlayerComponent));
							if (((BattleStateComponent)(((BattlePlayerComponent)(battlePlayerComponent)).BattleStateComp)).ExecutionMode != (BattleExecutionMode)2)
							{
								num = 6;
								break;
							}
							goto IL_0177;
						case 1:
						{
							IBattleLogicTickTimerService obj = ((BattleExecutionContext)(battleExecutionContext)).Timer as IBattleLogicTickTimerService;
							if (obj == null)
							{
								battleLogicTickTimerService = obj;
								num = 0;
							}
							else
							{
								battleLogicTickTimerService = obj;
								num = 7;
							}
							break;
						}
						case 8:
							((BattleWorldChannel)(battleWorldChannel)).FinishPreparation();
							goto case 3;
						case 0:
							num = 9;
							break;
						case 3:
							num = 2;
							break;
						case 4:
							{
								((BattleScriptComponent)(battleScriptComponent)).StartBattleRules(((int)num2), ((int)(num2 >> 32)));
								return;
							}
							IL_0177:
							num = 4;
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)executionScope/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		internal static string HostFailureText(bool duringStartup)
		{
			if (!duringStartup)
			{
				return "战斗运行异常";
			}
			return "战斗启动失败";
		}

		internal static void ShowAbort(Scene clientScene, string message, bool skipPvpCleanup)
		{
			UIHelper.ShowMessageBox((string)(message), (Action<MessageBoxCallbackData>)((Action<MessageBoxCallbackData>)((MessageBoxCallbackData _) =>
			{
				((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(clientScene), (new Evt_RequestBackToLobby
				{
					skipPvpCleanup = skipPvpCleanup
				}));
			})), (MessageBoxStyle)(1), (MessageBoxType)(1), (string)("返回大厅"), (string)(""), (((byte)(1))) != 0, (BtnColor)(1), (System.Action)(null));
		}
	}
}
