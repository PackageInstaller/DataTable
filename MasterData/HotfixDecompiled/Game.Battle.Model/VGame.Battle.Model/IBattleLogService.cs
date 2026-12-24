namespace VGame.Battle.Model
{
	public interface IBattleLogService
	{
		long InfoCount { get; }

		long WarningCount { get; }

		long ErrorCount { get; }

		void Info(string message);

		void Warning(string message);

		void Error(string message);
	}
}
