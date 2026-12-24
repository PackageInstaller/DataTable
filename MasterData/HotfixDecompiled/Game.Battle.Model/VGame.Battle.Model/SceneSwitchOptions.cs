namespace VGame.Battle.Model
{
	public struct SceneSwitchOptions
	{
		public ISceneEntrySetup EntrySetup;

		public int SceneID;

		public Func<ETTask> SceneCreated;

		public Func<ETTask> BeforeCloseLoading;

		public string LoadingPanelName;

		public EBattleLoadMode BattleLoadMode;

		public SystemDomainSwitchOptions DomainOptions;
	}
}
