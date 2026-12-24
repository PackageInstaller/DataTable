namespace Game.Base.Runtime
{
	public interface ILogicThreadWait
	{
		ETTask<bool> WaitFrameAsync(ETCancellationToken cancellationToken = null);

		ETTask<bool> WaitSecondsAsync(float seconds, ETCancellationToken cancellationToken = null);
	}
}
