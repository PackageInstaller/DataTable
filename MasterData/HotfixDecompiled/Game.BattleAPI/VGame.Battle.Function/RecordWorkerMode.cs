namespace VGame.Battle.Function
{
	internal sealed class RecordWorkerMode : IBattleWorkerMode
	{
		private readonly BattleRecordComponent record;

		public string Name => "replay";

		public BattleFrameMode FrameMode => (BattleFrameMode)(1);

		public Scene Scene => ((Entity)(record)).CurrentScene();

		public BattlePlayerComponent Player => ((BattleRecordComponent)(record)).BattlePlayerComp;

		public bool CanRunSession => ((BattleRecordComponent)(record)).IsWorkerReady();

		public RecordWorkerMode(BattleRecordComponent record)
		{
			this.record = record;
		}

		public void PrepareAttach(IBattleThreadHost host)
		{
		}

		public long TickInterval(BattlePlayerComponent player)
		{
			return 0;
		}

		public void OnAttached(BattleWorkerSession session)
		{
			((BattleRecordComponent)(record)).OnWorkerAttached((BattleWorkerSession)(session));
		}

		public void OnBattleStarted(BattleWorkerSession session)
		{
			((BattleRecordComponent)(record)).WorkerState.LastFixedPulse = ((BattleClock)(((BattleExecutionContext)(((BattlePlayerComponent)(((BattleWorkerSession)(session)).Player)).Context)).Clock)).MainFixedPulseIndex;
		}

		public unsafe void OnResult(BattleWorkerSession session, in BattleWorkerResult result)
		{
			((BattleRecordComponent)(record)).OnWorkerResult((BattleWorkerSession)(session), in *(BattleWorkerResult*)((UIntPtr)Unsafe.AsPointer(ref result)));
		}

		public void OnDrained(BattleWorkerSession session)
		{
		}

		public void OnSessionEnded(BattleWorkerSession session)
		{
			((BattleRecordComponent)(record)).TryFinishPresentedBattle();
		}

		public void OnFailure(bool duringStartup)
		{
			((BattleRecordComponent)(record)).Running = (((byte)(0))) != 0;
			BattleSessionLoop.ShowAbort((Scene)(((Entity)(record)).ClientScene()), (string)(BattleSessionLoop.HostFailureText(((duringStartup ? ((byte)1) : ((byte)0))) != 0)), (((byte)(1))) != 0);
		}

		public void UpdateMainThread(BattleWorkerSession session)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((BattleWorkerSession)(session)).Attached)
					{
						return;
					}
					break;
				case 0:
					((BattleRecordComponent)(record)).AdvanceWorkerOpening((BattleWorkerSession)(session));
					((BattleWorkerSession)(session)).PumpFrame((((byte)(0))) != 0);
					return;
				}
				num = 0;
			}
		}

		public void Submit(BattleWorkerSession session, bool submitInput)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((BattleRecordComponent)(record)).SubmitWorkerFrames((BattleWorkerSession)(session));
					return;
				default:
					num = (((BattleWorkerSession)(session)).BattleStarted ? 0 : 1);
					break;
				case 1:
					((BattleWorkerSession)(session)).RunInlineWork();
					return;
				}
			}
		}

		public void OnStopped(BattleWorkerSession session)
		{
		}

		unsafe void IBattleWorkerMode.OnResult(BattleWorkerSession session, in BattleWorkerResult result)
		{
			((RecordWorkerMode)(this)).OnResult((BattleWorkerSession)(session), in *(BattleWorkerResult*)((UIntPtr)Unsafe.AsPointer(ref result)));
		}
	}
}
