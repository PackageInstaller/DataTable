namespace VGame.Battle.Function
{
	internal interface IBattleWorkerMode
	{
		string Name { get; }

		BattleFrameMode FrameMode { get; }

		Scene Scene { get; }

		BattlePlayerComponent Player { get; }

		bool CanRunSession { get; }

		void PrepareAttach(IBattleThreadHost host);

		long TickInterval(BattlePlayerComponent player);

		void OnAttached(BattleWorkerSession session);

		void OnBattleStarted(BattleWorkerSession session);

		void OnResult(BattleWorkerSession session, in BattleWorkerResult result);

		void OnDrained(BattleWorkerSession session);

		void OnSessionEnded(BattleWorkerSession session);

		void OnFailure(bool duringStartup);

		void UpdateMainThread(BattleWorkerSession session);

		void Submit(BattleWorkerSession session, bool submitInput);

		void OnStopped(BattleWorkerSession session);
	}
}
