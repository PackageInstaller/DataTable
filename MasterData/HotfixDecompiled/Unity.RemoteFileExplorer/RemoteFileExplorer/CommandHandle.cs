namespace RemoteFileExplorer
{
	public class CommandHandle : ICoroutineYield
	{
		public bool Finished;

		public string Error;

		public Command Command;

		public bool IsDone(float dt)
		{
			return Finished;
		}
	}
}
