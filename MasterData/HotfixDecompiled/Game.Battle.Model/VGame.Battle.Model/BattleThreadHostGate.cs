namespace VGame.Battle.Model
{
	public static class BattleThreadHostGate
	{
		private sealed class NoSessionHost : IBattleSessionHost
		{
			public static readonly NoSessionHost Instance = new NoSessionHost();

			public void OnInitPreBattleCompleted(Scene battleScene)
			{
			}

			public void RequestControlStart(Scene battleScene)
			{
			}

			public bool TryQueueTriggerAI(Scene battleScene, bool onlyInBattle, out ETTask task)
			{
				task = null;
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}

			public bool HasPendingTriggerAI(Scene battleScene)
			{
				return (byte)(0) != 0;
			}

			public ETTask WaitTriggerAIIdle(Scene battleScene)
			{
				return ETTask.CompletedTask;
			}

			public void ResetForNewBattle(Scene battleScene)
			{
			}

			public bool TryGetSimulate(Scene battleScene, out bool simulating, out bool finished)
			{
				simulating = (byte)(0) != 0;
				finished = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}

			public bool TryStopBeforeSceneDispose(Scene battleScene)
			{
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			}
		}

		private sealed class NoWorkerBridge : IBattleWorkerBridge
		{
			public static readonly NoWorkerBridge Instance = new NoWorkerBridge();

			public void AttachWorld(BattleExecutionContext context, Scene battleScene)
			{
			}

			public bool DrainPresentation(BattleExecutionContext context, int maxCommands)
			{
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}

			public void ReleaseContext(BattleExecutionContext context)
			{
			}

			public bool RunExclusiveLogic(BattleExecutionContext context, string operation, System.Action action, bool readOnly = false)
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0020;
				IL_0020:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					action();
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				TraceRt.E1((430971567), (readOnly ? 1 : 0));
				goto IL_0020;
			}

			public bool PostInput(BattleExecutionContext context, in BattleDirectInput input)
			{
				return (byte)(0) != 0;
			}

			public bool PostExternalLogic(BattleExecutionContext context, in BattleExternalLogic request)
			{
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}

			public bool PostDebugAction(BattleExecutionContext context, System.Action action, bool commitOnExit)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_001c;
				IL_001c:
				num = 1;
				goto IL_0008;
				IL_0008:
				while (true)
				{
					switch (num)
					{
					case 1:
						action?.Invoke();
						goto IL_0052;
					case 2:
						return (byte)(1) != 0;
					}
					break;
					IL_0052:
					num = 2;
				}
				TraceRt.E1((380547879), (commitOnExit ? 1 : 0));
				goto IL_001c;
			}

			public bool TicksOnWorkerThread(BattleExecutionContext context)
			{
				return (byte)(0) != 0;
			}

			public bool InCatchUpWindow(BattleExecutionContext context)
			{
				return (byte)(0) != 0;
			}

			unsafe bool IBattleWorkerBridge.PostInput(BattleExecutionContext context, in BattleDirectInput input)
			{
				return ((BattleThreadHostGate.NoWorkerBridge)(this)).PostInput((BattleExecutionContext)(context), in *(BattleDirectInput*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)));
			}

			unsafe bool IBattleWorkerBridge.PostExternalLogic(BattleExecutionContext context, in BattleExternalLogic request)
			{
				return ((BattleThreadHostGate.NoWorkerBridge)(this)).PostExternalLogic((BattleExecutionContext)(context), in *(BattleExternalLogic*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref request)));
			}
		}

		private static Func<bool> isLogicBorrowed;

		private static Func<bool> hasActiveWorker;

		private static Func<System.Action, bool> park;

		private static IBattleSessionHost session = NoSessionHost.Instance;

		private static IBattleWorkerBridge bridge = NoWorkerBridge.Instance;

		public static IBattleSessionHost Session => session;

		public static IBattleWorkerBridge Bridge => bridge;

		public static bool IsLogicBorrowedByCurrentThread
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_004e;
				IL_004e:
				num = 0;
				goto IL_0008;
				IL_0008:
				while (true)
				{
					switch (num)
					{
					case 0:
						num = ((isLogicBorrowed != null) ? 3 : 2);
						continue;
					case 3:
						return isLogicBorrowed();
					case 2:
						return (byte)(0) != 0;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Multiply((-1677004101), (639108136))));
				goto IL_004e;
			}
		}

		public static bool HasActiveWorker
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_002a;
				IL_002a:
				num = 2;
				goto IL_0008;
				IL_0008:
				while (true)
				{
					switch (num)
					{
					case 2:
						num = ((hasActiveWorker != null) ? 3 : 0);
						continue;
					case 3:
						return hasActiveWorker();
					case 0:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Xor((-914573663), (-586787729))));
				goto IL_002a;
			}
		}

		public static bool TryParkWorkersAndRun(System.Action action)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_005f;
			IL_005f:
			num = 3;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 3:
					if (park == null)
					{
						action?.Invoke();
						num = 1;
					}
					else
					{
						num = 0;
					}
					continue;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return park(action);
				}
				break;
			}
			TraceRt.E0((287048702));
			goto IL_005f;
		}

		public static void Install(Func<bool> isLogicBorrowed, Func<System.Action, bool> park, IBattleSessionHost session, IBattleWorkerBridge bridge, Func<bool> hasActiveWorker = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_018f;
			IL_018f:
			num = 10;
			goto IL_000b;
			IL_000b:
			Func<bool> func = default;
			Func<bool> func3 = default;
			IBattleWorkerBridge battleWorkerBridge2 = default;
			IBattleWorkerBridge battleWorkerBridge = default;
			IBattleSessionHost battleSessionHost3 = default;
			IBattleSessionHost battleSessionHost = default;
			Func<System.Action, bool> func6 = default;
			while (true)
			{
				object obj;
				object obj2;
				Func<bool> func2;
				IBattleWorkerBridge battleWorkerBridge3;
				IBattleSessionHost battleSessionHost2;
				Func<bool> func4;
				Func<System.Action, bool> func5;
				switch (num)
				{
				case 7:
					obj = NoWorkerBridge.Instance;
					goto IL_0233;
				case 8:
					obj2 = NoSessionHost.Instance;
					goto IL_01ff;
				case 5:
					BattleThreadHostGate.isLogicBorrowed = func;
					func2 = hasActiveWorker;
					if (TraceRt.On)
					{
						func3 = func2;
						num = 9;
						continue;
					}
					goto IL_01ce;
				case 3:
					battleWorkerBridge3 = battleWorkerBridge2;
					if (TraceRt.On)
					{
						battleWorkerBridge = battleWorkerBridge3;
						num = 11;
						continue;
					}
					goto IL_024d;
				case 14:
					battleSessionHost2 = battleSessionHost3;
					if (TraceRt.On)
					{
						battleSessionHost = battleSessionHost2;
						num = 15;
						continue;
					}
					goto IL_0219;
				case 10:
					func4 = isLogicBorrowed;
					if (TraceRt.On)
					{
						func = func4;
						num = 2;
						continue;
					}
					goto IL_01b6;
				case 13:
					BattleThreadHostGate.park = func6;
					obj2 = session;
					if (obj2 == null)
					{
						battleSessionHost3 = (IBattleSessionHost)obj2;
						num = 8;
						continue;
					}
					goto IL_01ff;
				case 11:
					battleWorkerBridge3 = battleWorkerBridge;
					TraceRt.WO((battleWorkerBridge3), (9818267));
					goto IL_024d;
				case 0:
					BattleThreadHostGate.hasActiveWorker = func3;
					func5 = park;
					if (TraceRt.On)
					{
						func6 = func5;
						num = 1;
						continue;
					}
					goto IL_01e6;
				case 1:
					func5 = func6;
					TraceRt.WO((func5), (ExprUtility.Add((946924779), (-506495459))));
					goto IL_01e6;
				case 9:
					func2 = func3;
					TraceRt.WO((func2), (193510683));
					goto IL_01ce;
				case 15:
					battleSessionHost2 = battleSessionHost;
					TraceRt.WO((battleSessionHost2), (493231897));
					goto IL_0219;
				case 2:
					func4 = func;
					TraceRt.WO((func4), (471361798));
					goto IL_01b6;
				case 12:
					BattleThreadHostGate.session = battleSessionHost;
					obj = bridge;
					if (obj == null)
					{
						battleWorkerBridge2 = (IBattleWorkerBridge)obj;
						num = 7;
						continue;
					}
					goto IL_0233;
				case 4:
					{
						BattleThreadHostGate.bridge = battleWorkerBridge;
						return;
					}
					IL_0233:
					battleWorkerBridge2 = (IBattleWorkerBridge)obj;
					num = 3;
					continue;
					IL_01e6:
					func6 = func5;
					num = 13;
					continue;
					IL_01ce:
					func3 = func2;
					num = 0;
					continue;
					IL_01b6:
					func = func4;
					num = 5;
					continue;
					IL_01ff:
					battleSessionHost3 = (IBattleSessionHost)obj2;
					num = 14;
					continue;
					IL_0219:
					battleSessionHost = battleSessionHost2;
					num = 12;
					continue;
					IL_024d:
					battleWorkerBridge = battleWorkerBridge3;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((266134156));
			goto IL_018f;
		}
	}
}
