namespace VGame.Battle.Function
{
	internal sealed class LocalBattleWorkerState
	{
		public long CommandSequence;

		public long LastFixedPulse;

		public BattleWorkerCommand PendingCommand;

		public bool HasPendingCommand;

		private BattleRecordSnapshot recordSnapshot;

		public bool Completed;

		private int resetAfterCloseAiRequested;

		public readonly Queue<TriggerAIRequest> TriggerAIQueue = new Queue<TriggerAIRequest>();

		public ETTask TriggerAIInFlight;

		public int TriggerAIInFlightTicket;

		public long TriggerAIInFlightSessionId;

		public bool TriggerAIInFlightOnlyInBattle;

		public int TriggerAITicket;

		private int triggerAICompletedTicket;

		private int catchUpEnded;

		private int roundBeginPending;

		public bool CatchUpSettled;

		public bool ResetAfterCloseAiRequested => (uint)Volatile.Read(ref resetAfterCloseAiRequested) > (uint)(0);

		public bool WaitingForReset
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((LocalBattleWorkerState)(this)).ResetAfterCloseAiRequested;
					case 1:
						return (byte)(1) != 0;
					}
					num = ((!Completed) ? 2 : 1);
				}
			}
		}

		public bool CatchUpEndPending => (uint)Volatile.Read(ref catchUpEnded) > (uint)ExprUtility.Multiply((-1691519837), (0));

		public bool RoundBeginPending => (uint)Volatile.Read(ref roundBeginPending) > (uint)(0);

		public BattleRecordSnapshot TakeRecordSnapshot()
		{
			return Interlocked.Exchange(ref recordSnapshot, null);
		}

		public void SetRecordSnapshot(BattleRecordSnapshot value)
		{
			Interlocked.Exchange(ref recordSnapshot, value);
		}

		public void RequestResetAfterCloseAi()
		{
			Interlocked.Exchange(ref resetAfterCloseAiRequested, 1);
		}

		public void ClearResetAfterCloseAiRequest()
		{
			Interlocked.Exchange(ref resetAfterCloseAiRequested, 0);
		}

		public int TakeResetAfterCloseAiRequest()
		{
			return Interlocked.Exchange(ref resetAfterCloseAiRequested, ExprUtility.Multiply((-1691519837), (0)));
		}

		public void CompleteTriggerAI(int ticket)
		{
			Volatile.Write(ref triggerAICompletedTicket, ticket);
		}

		public bool IsTriggerAICompleted(int ticket)
		{
			return Volatile.Read(ref triggerAICompletedTicket) == ticket;
		}

		public void MarkCatchUpEnded()
		{
			Interlocked.Exchange(ref catchUpEnded, 1);
		}

		public bool TakeCatchUpEnded()
		{
			return (uint)Interlocked.Exchange(ref catchUpEnded, 0) > (uint)ExprUtility.Multiply((-1691519837), (0));
		}

		public void RequestRoundBegin()
		{
			Interlocked.Exchange(ref roundBeginPending, 1);
		}

		public bool TakeRoundBegin()
		{
			return (uint)Interlocked.Exchange(ref roundBeginPending, 0) > (uint)(0);
		}
	}
}
