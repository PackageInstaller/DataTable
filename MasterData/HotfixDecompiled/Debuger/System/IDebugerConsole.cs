namespace System
{
	public interface IDebugerConsole
	{
		void Log(string msg, object context = null);

		void LogWarning(string msg, object context = null);

		void LogError(string msg, object context = null);
	}
}
