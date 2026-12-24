namespace RemoteFileExplorer
{
	public class YieldDefault : ICoroutineYield
	{
		public bool IsDone(float dt)
		{
			return true;
		}
	}
}
