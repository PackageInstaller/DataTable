namespace VGame.Battle.Model.EventDef
{
	public struct Evt_SceneEntry
	{
		public int sceneId;

		public int gameSceneType;

		public bool UseDomainSwitch;

		public bool noShowUI;

		public int storyId;

		public EBattleLoadMode battleLoadMode;
	}
}
