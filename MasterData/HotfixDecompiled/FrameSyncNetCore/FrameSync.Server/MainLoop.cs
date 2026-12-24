namespace FrameSync.Server
{
	public class MainLoop
	{
		public static void Run()
		{
			Debuger.Log();
			while (true)
			{
				Singleton<ServerManager>.Instance.Tick();
				ConsoleInput.Tick();
				Thread.Sleep(1);
			}
		}
	}
}
