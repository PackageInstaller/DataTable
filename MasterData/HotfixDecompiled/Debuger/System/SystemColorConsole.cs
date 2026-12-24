namespace System
{
	public class SystemColorConsole : IDebugerConsole
	{
		public void Log(string msg, object context = null)
		{
			Console.WriteLine(msg);
		}

		public void LogWarning(string msg, object context = null)
		{
			ConsoleColor foregroundColor = Console.ForegroundColor;
			Console.ForegroundColor = ConsoleColor.Yellow;
			Console.WriteLine(msg);
			Console.ForegroundColor = foregroundColor;
		}

		public void LogError(string msg, object context = null)
		{
			ConsoleColor foregroundColor = Console.ForegroundColor;
			Console.ForegroundColor = ConsoleColor.Red;
			Console.WriteLine(msg);
			Console.ForegroundColor = foregroundColor;
		}
	}
}
