namespace VGame.FunctionView
{
	internal sealed class ShowcaseBattleEntryOptions
	{
		public BattleEntryData Entry;

		public string EntryPanelName;

		public string StageTwoLoadingPanelName;

		public bool WaitEntryConfirm;

		public Func<Scene, ETTask> StageOneSceneCreatedAsync;

		public Func<Scene, ETTask> SetupFrameDriverAsync;

		public Func<Scene, ETTask> WaitBattleSyncAsync;

		public Action<Scene> OnEnteredBattle;

		public Func<ALoader> GetResLoader;
	}
}
