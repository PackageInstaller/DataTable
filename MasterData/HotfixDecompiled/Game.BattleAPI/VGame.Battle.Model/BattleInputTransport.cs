namespace VGame.Battle.Model
{
	public sealed class BattleInputTransport
	{
		private readonly SpscBoundedRing<BattleWorkerCommand> ring;

		public int Capacity => ((SpscBoundedRing<BattleWorkerCommand>)(ring)).Capacity;

		public int Count => ((SpscBoundedRing<BattleWorkerCommand>)(ring)).Count;

		public int PeakCount => ((SpscBoundedRing<BattleWorkerCommand>)(ring)).PeakCount;

		public long EnqueueCount => ((SpscBoundedRing<BattleWorkerCommand>)(ring)).EnqueueCount;

		public long DequeueCount => ((SpscBoundedRing<BattleWorkerCommand>)(ring)).DequeueCount;

		public long FullCount => ((SpscBoundedRing<BattleWorkerCommand>)(ring)).FullCount;

		public BattleInputTransport(int capacity)
		{
			ring = new SpscBoundedRing<BattleWorkerCommand>(capacity);
		}

		public unsafe bool TryWrite(in BattleWorkerCommand command)
		{
			return ((SpscBoundedRing<BattleWorkerCommand>)(ring)).TryEnqueue(in *(BattleWorkerCommand*)((UIntPtr)Unsafe.AsPointer(ref command)));
		}

		public unsafe bool TryRead(out BattleWorkerCommand command)
		{
			return ((SpscBoundedRing<BattleWorkerCommand>)(ring)).TryDequeue(out *(BattleWorkerCommand*)((UIntPtr)Unsafe.AsPointer(ref command)));
		}

		public void Reset()
		{
			((SpscBoundedRing<BattleWorkerCommand>)(ring)).Reset();
		}
	}
}
