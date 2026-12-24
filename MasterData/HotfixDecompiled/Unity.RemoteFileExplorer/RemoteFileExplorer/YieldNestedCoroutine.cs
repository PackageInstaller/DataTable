namespace RemoteFileExplorer
{
	public class YieldNestedCoroutine : ICoroutineYield
	{
		public Coroutine coroutine;

		public bool IsDone(float dt)
		{
			return coroutine.Finished;
		}
	}
}
