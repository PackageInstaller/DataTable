namespace VGame.Battle.Model
{
	public interface IBattleTimerService : ILogicThreadWait
	{
		long WaitCount { get; }

		ETTask<bool> WaitAsync(FP time, ETCancellationToken cancellationToken = null);

		long NewOnceWaitTimer(FP time, int type, ETTask<bool> completion);

		bool Remove(ref long timerId);
	}
}
