namespace VGame.Battle.API
{
	public static class BattleWorkerPump
	{
		private const int MaxPresentationReplayPerFrame = 4096;

		[LogTrackIgnore]
		public static void Update(Scene currentScene)
		{
			int num = 2;
			BattlePlayerComponent battlePlayerComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					((IBattleWorkerBridge)(BattleThreadHostGate.Bridge)).DrainPresentation((BattleExecutionContext)(((BattlePlayerComponent)(battlePlayerComponent)).Context), (4096));
					return;
				case 5:
					obj = ((BattlePlayerComponent)(battlePlayerComponent)).Context;
					goto IL_00c7;
				case 4:
					if (obj2 != null)
					{
						num = 1;
						break;
					}
					return;
				default:
					battlePlayerComponent = ((Entity)(currentScene)).GetComponent<BattlePlayerComponent>();
					if (battlePlayerComponent == null)
					{
						num = 3;
						break;
					}
					goto IL_007b;
				case 3:
					if (((Entity)(currentScene)).GetComponent<LockStepComponent>() == null)
					{
						return;
					}
					goto IL_007b;
				case 0:
					{
						VGame.Battle.API.BattleWorkerPump.PumpSessions((Scene)(currentScene));
						if (battlePlayerComponent == null)
						{
							obj = null;
							goto IL_00c7;
						}
						num = 5;
						break;
					}
					IL_00c7:
					obj2 = obj;
					num = 4;
					break;
					IL_007b:
					num = 0;
					break;
				}
			}
		}

		private static void PumpSessions(Scene scene)
		{
			int num = 4;
			LockStepComponent lockStepComponent = default;
			LocalBattleComponent localBattleComponent = default;
			BattleRecordComponent battleRecordComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((BattleWorkerSession)(((LockStepComponent)(lockStepComponent)).WorkerSession)).UpdateMainThread();
					goto IL_00ae;
				case 1:
					((BattleWorkerSession)(((LocalBattleComponent)(localBattleComponent)).WorkerSession)).UpdateMainThread();
					goto case 2;
				case 0:
					((BattleWorkerSession)(((BattleRecordComponent)(battleRecordComponent)).WorkerSession)).UpdateMainThread();
					return;
				case 2:
					{
						if (lockStepComponent != null)
						{
							num = 3;
							continue;
						}
						goto IL_00ae;
					}
					IL_00ae:
					if (battleRecordComponent != null)
					{
						num = 0;
						continue;
					}
					return;
				}
				LocalBattleComponent localBattleComponent2 = ((Entity)(scene)).GetComponent<LocalBattleComponent>();
				lockStepComponent = ((Entity)(scene)).GetComponent<LockStepComponent>();
				battleRecordComponent = ((Entity)(scene)).GetComponent<BattleRecordComponent>();
				if (localBattleComponent2 == null)
				{
					localBattleComponent = localBattleComponent2;
					num = 2;
				}
				else
				{
					localBattleComponent = localBattleComponent2;
					num = 1;
				}
			}
		}
	}
}
