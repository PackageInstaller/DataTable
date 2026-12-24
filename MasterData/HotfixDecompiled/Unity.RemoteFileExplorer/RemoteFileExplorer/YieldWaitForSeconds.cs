namespace RemoteFileExplorer
{
	public class YieldWaitForSeconds : ICoroutineYield
	{
		private float timeLeft;

		public YieldWaitForSeconds(float timeLeft)
		{
			this.timeLeft = timeLeft;
		}

		public bool IsDone(float dt)
		{
			timeLeft -= dt;
			return timeLeft <= 0f;
		}
	}
}
