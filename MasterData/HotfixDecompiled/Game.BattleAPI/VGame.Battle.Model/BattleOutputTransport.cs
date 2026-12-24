namespace VGame.Battle.Model
{
	public sealed class BattleOutputTransport
	{
		private readonly SpscBoundedRing<BattleWorkerResult> ring;

		public int Capacity => ((SpscBoundedRing<BattleWorkerResult>)(ring)).Capacity;

		public int Count => ((SpscBoundedRing<BattleWorkerResult>)(ring)).Count;

		public int PeakCount => ((SpscBoundedRing<BattleWorkerResult>)(ring)).PeakCount;

		public long EnqueueCount => ((SpscBoundedRing<BattleWorkerResult>)(ring)).EnqueueCount;

		public long DequeueCount => ((SpscBoundedRing<BattleWorkerResult>)(ring)).DequeueCount;

		public long FullCount => ((SpscBoundedRing<BattleWorkerResult>)(ring)).FullCount;

		public BattleOutputTransport(int capacity)
		{
			ring = new SpscBoundedRing<BattleWorkerResult>(capacity);
		}

		public unsafe bool TryWrite(in BattleWorkerResult result)
		{
			return ((SpscBoundedRing<BattleWorkerResult>)(ring)).TryEnqueue(in *(BattleWorkerResult*)((UIntPtr)Unsafe.AsPointer(ref result)));
		}

		public unsafe bool TryRead(out BattleWorkerResult result)
		{
			return ((SpscBoundedRing<BattleWorkerResult>)(ring)).TryDequeue(out *(BattleWorkerResult*)((UIntPtr)Unsafe.AsPointer(ref result)));
		}

		public void Reset()
		{
			((SpscBoundedRing<BattleWorkerResult>)(ring)).Reset();
		}
	}
}
