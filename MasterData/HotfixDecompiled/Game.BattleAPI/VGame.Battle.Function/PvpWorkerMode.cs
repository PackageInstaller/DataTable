namespace VGame.Battle.Function
{
	internal sealed class PvpWorkerMode : IBattleWorkerMode
	{
		private readonly LockStepComponent lockStep;

		public string Name => "PVP";

		public BattleFrameMode FrameMode => (BattleFrameMode)2;

		public Scene Scene => ((LockStepComponent)(lockStep)).BattleScene;

		public BattlePlayerComponent Player
		{
			get
			{
				int num = 2;
				Scene scene = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return null;
					case 0:
						return ((Entity)(scene)).GetComponent<BattlePlayerComponent>();
					}
					Scene scene2 = ((LockStepComponent)(lockStep)).BattleScene;
					if (scene2 == null)
					{
						scene = scene2;
						num = 1;
					}
					else
					{
						scene = scene2;
						num = 0;
					}
				}
			}
		}

		public bool CanRunSession => (byte)(1) != 0;

		public PvpWorkerMode(LockStepComponent lockStep)
		{
			this.lockStep = lockStep;
		}

		public void PrepareAttach(IBattleThreadHost host)
		{
		}

		public long TickInterval(BattlePlayerComponent player)
		{
			return ExprUtility.Multiply((-1691519837), (0));
		}

		public void OnAttached(BattleWorkerSession session)
		{
			((LockStepComponent)(lockStep)).OnWorkerAttached((BattleWorkerSession)(session));
		}

		public void OnBattleStarted(BattleWorkerSession session)
		{
			((LockStepComponent)(lockStep)).OnWorkerBattleStarted();
		}

		public unsafe void OnResult(BattleWorkerSession session, in BattleWorkerResult result)
		{
			((LockStepComponent)(lockStep)).OnWorkerResult((BattleWorkerSession)(session), in *(BattleWorkerResult*)((UIntPtr)Unsafe.AsPointer(ref result)));
		}

		public void OnDrained(BattleWorkerSession session)
		{
			BattleLockstepDriver.FlushDeferredMain((Scene)(((LockStepComponent)(lockStep)).BattleScene));
		}

		public void OnSessionEnded(BattleWorkerSession session)
		{
			((BattleWorkerSession)(session)).Stop((((byte)(1))) != 0, (((byte)(1))) != 0);
		}

		public void OnFailure(bool duringStartup)
		{
			((LockStepComponent)(lockStep)).AbortIfHostLost(((duringStartup ? ((byte)1) : ((byte)0))) != 0);
		}

		public void UpdateMainThread(BattleWorkerSession session)
		{
			((LockStepComponent)(lockStep)).UpdateLockstep((BattleWorkerSession)(session));
		}

		public void Submit(BattleWorkerSession session, bool submitInput)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!((BattleWorkerSession)(session)).BattleStarted) ? 0 : 1);
					break;
				case 1:
					((LockStepComponent)(lockStep)).SubmitWorkerFrames((BattleWorkerSession)(session));
					return;
				case 0:
					((BattleWorkerSession)(session)).RunInlineWork();
					return;
				}
			}
		}

		public void OnStopped(BattleWorkerSession session)
		{
			((PvpWorkerState)(((LockStepComponent)(lockStep)).WorkerState)).ResetForSession();
			((LockStepComponent)(lockStep)).DisableWorker();
		}

		unsafe void IBattleWorkerMode.OnResult(BattleWorkerSession session, in BattleWorkerResult result)
		{
			((PvpWorkerMode)(this)).OnResult((BattleWorkerSession)(session), in *(BattleWorkerResult*)((UIntPtr)Unsafe.AsPointer(ref result)));
		}
	}
}
