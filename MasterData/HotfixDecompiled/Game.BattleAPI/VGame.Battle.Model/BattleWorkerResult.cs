namespace VGame.Battle.Model
{
	public readonly struct BattleWorkerResult(long sequence, BattleWorkerResultKind kind, int frameIndex, long executionTimestampTicks, int errorCode, string errorMessage, long sessionId = 0L, bool hasSyncHash = false, int syncHashLow = 0, int syncHashHigh = 0, bool hasPvpEnd = false, int pvpWinGroup = 0, int pvpRoundTick = 0, ulong pvpResultDigest = 0uL, bool markSyncHashFrame = false, int pvpEndFrame = -1)
	{
		public long Sequence { get; } = sequence;

		public BattleWorkerResultKind Kind { get; } = kind;

		public int FrameIndex { get; } = frameIndex;

		public long ExecutionTimestampTicks { get; } = executionTimestampTicks;

		public int ErrorCode { get; } = errorCode;

		public string ErrorMessage { get; } = errorMessage;

		public long SessionId { get; } = sessionId;

		public bool HasSyncHash { get; } = hasSyncHash;

		public int SyncHashLow { get; } = syncHashLow;

		public int SyncHashHigh { get; } = syncHashHigh;

		public bool HasPvpEnd { get; } = hasPvpEnd;

		public int PvpWinGroup { get; } = pvpWinGroup;

		public int PvpRoundTick { get; } = pvpRoundTick;

		public ulong PvpResultDigest { get; } = pvpResultDigest;

		public int PvpEndFrame { get; } = pvpEndFrame;

		public bool MarkSyncHashFrame { get; } = markSyncHashFrame;

		public unsafe BattleWorkerResult WithSessionId(long sessionId)
		{
			return new BattleWorkerResult(((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref this)))->Sequence, ((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref this)))->Kind, ((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref this)))->FrameIndex, ((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref this)))->ExecutionTimestampTicks, ((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref this)))->ErrorCode, ((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref this)))->ErrorMessage, sessionId, ((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref this)))->HasSyncHash, ((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref this)))->SyncHashLow, ((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref this)))->SyncHashHigh, ((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref this)))->HasPvpEnd, ((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref this)))->PvpWinGroup, ((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref this)))->PvpRoundTick, ((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref this)))->PvpResultDigest, ((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref this)))->MarkSyncHashFrame, ((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref this)))->PvpEndFrame);
		}

		public unsafe BattleWorkerResult WithExecutionTimestamp(long ticks)
		{
			return new BattleWorkerResult(((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref this)))->Sequence, ((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref this)))->Kind, ((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref this)))->FrameIndex, ticks, ((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref this)))->ErrorCode, ((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref this)))->ErrorMessage, ((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref this)))->SessionId, ((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref this)))->HasSyncHash, ((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref this)))->SyncHashLow, ((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref this)))->SyncHashHigh, ((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref this)))->HasPvpEnd, ((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref this)))->PvpWinGroup, ((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref this)))->PvpRoundTick, ((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref this)))->PvpResultDigest, ((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref this)))->MarkSyncHashFrame, ((BattleWorkerResult*)((nint)Unsafe.AsPointer(ref this)))->PvpEndFrame);
		}
	}
}
