namespace VGame.Battle.Model
{
	public class SceneSwitchContext
	{
		public readonly ISceneEntrySetup EntrySetup;

		public readonly int? PrevSceneID;

		public readonly cfg.common.ESceneType PrevSceneType;

		public readonly int SceneID;

		public readonly cfg.common.ESceneType SceneType;

		public readonly string SceneRes;

		public readonly Func<ETTask> SceneCreated;

		public readonly Func<ETTask> BeforeCloseLoading;

		public readonly int DungeonID;

		public readonly EBattleLoadMode BattleLoadMode;

		public string LoadingPanelName;

		public SceneSwitchContext(int? prevSceneID, cfg.common.ESceneType prevSceneType, int sceneID, cfg.common.ESceneType sceneType, string sceneRes, Func<ETTask> sceneCreated, Func<ETTask> beforeCloseLoading, int dungeonID, string loadingPanelName, EBattleLoadMode battleLoadMode = EBattleLoadMode.Full, ISceneEntrySetup entrySetup = null)
		{
			EntrySetup = entrySetup;
			PrevSceneID = prevSceneID;
			PrevSceneType = prevSceneType;
			SceneID = sceneID;
			SceneType = sceneType;
			SceneRes = sceneRes;
			SceneCreated = sceneCreated;
			BeforeCloseLoading = beforeCloseLoading;
			DungeonID = dungeonID;
			LoadingPanelName = loadingPanelName;
			BattleLoadMode = battleLoadMode;
		}
	}
}
