namespace VGame.Battle.Function
{
	internal sealed class LocalWorkerMode : IBattleWorkerMode
	{
		private readonly LocalBattleComponent local;

		public string Name => "live PVE";

		public BattleFrameMode FrameMode => (BattleFrameMode)(0);

		public Scene Scene => ((Entity)(local)).CurrentScene();

		public BattlePlayerComponent Player => ((LocalBattleComponent)(local)).BattlePlayerComp;

		public bool CanRunSession => ((LocalBattleComponent)(local)).IsWorkerReady();

		public LocalWorkerMode(LocalBattleComponent local)
		{
			this.local = local;
		}

		public void PrepareAttach(IBattleThreadHost host)
		{
			((LocalBattleComponent)(local)).PrepareWorkerAttach((IBattleThreadHost)(host));
		}

		public unsafe long TickInterval(BattlePlayerComponent player)
		{
			long num = ((BattleLogicClock)(((BattleClock)(((BattleExecutionContext)(((BattlePlayerComponent)(player)).Context)).Clock)).Logic)).OriginalFixedDeltaRaw;
			long val = 1;
			long num2 = num * Stopwatch.Frequency;
			FP one = FP.One;
			return Math.Max(val, ExprUtility.Divide((num2), (((FP*)((nint)(&one)))->RawValue)));
		}

		public void OnAttached(BattleWorkerSession session)
		{
			((LocalBattleComponent)(local)).OnWorkerAttached((BattleWorkerSession)(session));
		}

		public void OnBattleStarted(BattleWorkerSession session)
		{
		}

		public unsafe void OnResult(BattleWorkerSession session, in BattleWorkerResult result)
		{
			((LocalBattleComponent)(local)).OnWorkerResult((BattleWorkerSession)(session), in *(BattleWorkerResult*)((UIntPtr)Unsafe.AsPointer(ref result)));
		}

		public void OnDrained(BattleWorkerSession session)
		{
			((LocalBattleComponent)(local)).OnWorkerDrained((BattleWorkerSession)(session));
		}

		public void OnSessionEnded(BattleWorkerSession session)
		{
			((LocalBattleComponent)(local)).OnWorkerSessionEnded((BattleWorkerSession)(session));
		}

		public void OnFailure(bool duringStartup)
		{
			((LocalBattleComponent)(local)).AbortHostFailure(((duringStartup ? ((byte)1) : ((byte)0))) != 0);
		}

		public void UpdateMainThread(BattleWorkerSession session)
		{
			((LocalBattleComponent)(local)).PumpWorkerFrame();
		}

		public void Submit(BattleWorkerSession session, bool submitInput)
		{
			((LocalBattleComponent)(local)).SubmitWorkerFrames((BattleWorkerSession)(session), ((submitInput ? ((byte)1) : ((byte)0))) != 0);
		}

		public void OnStopped(BattleWorkerSession session)
		{
			((LocalBattleComponent)(local)).OnWorkerStopped();
		}

		unsafe void IBattleWorkerMode.OnResult(BattleWorkerSession session, in BattleWorkerResult result)
		{
			((LocalWorkerMode)(this)).OnResult((BattleWorkerSession)(session), in *(BattleWorkerResult*)((UIntPtr)Unsafe.AsPointer(ref result)));
		}
	}
}
