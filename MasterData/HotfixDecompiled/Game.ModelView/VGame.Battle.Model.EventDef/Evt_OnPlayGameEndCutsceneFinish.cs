namespace VGame.Battle.Model.EventDef
{
	[ViewScript]
	public struct Evt_OnPlayGameEndCutsceneFinish
	{
		public GameObject cutscene;

		public int PlayerId;

		public int EnemyId;
	}
}
