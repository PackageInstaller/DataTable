namespace VGame.Battle.Function
{
	internal interface IBattleWorkerDriver
	{
		bool IsDriving { get; }

		bool Stop();
	}
}
