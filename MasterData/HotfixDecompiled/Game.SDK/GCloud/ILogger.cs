namespace GCloud
{
	public interface ILogger
	{
		void Log(object message);

		void LogError(object message);

		void LogException(Exception exception);
	}
}
