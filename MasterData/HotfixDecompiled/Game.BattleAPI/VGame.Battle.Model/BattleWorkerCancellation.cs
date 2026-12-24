namespace VGame.Battle.Model
{
	public sealed class BattleWorkerCancellation
	{
		private int cancellationRequested;

		public bool IsCancellationRequested => (uint)Volatile.Read(ref cancellationRequested) > (uint)ExprUtility.Multiply((-1691519837), (0));

		public void Request()
		{
			Interlocked.Exchange(ref cancellationRequested, 1);
		}

		public void Reset()
		{
			Interlocked.Exchange(ref cancellationRequested, 0);
		}
	}
}
