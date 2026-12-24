namespace VGame.Battle.Model.EventDef
{
	[ViewScript]
	public struct Evt_ShowTeamEditorBtn : IEventDispatcherArg
	{
		public float time;

		public int preStoryID;

		public int postStoryID;

		public bool bForceOpen;
	}
}
