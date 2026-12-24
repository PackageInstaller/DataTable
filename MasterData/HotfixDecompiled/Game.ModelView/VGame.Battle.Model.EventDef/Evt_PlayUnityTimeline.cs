namespace VGame.Battle.Model.EventDef
{
	[ViewScript]
	public struct Evt_PlayUnityTimeline : IEventDispatcherArg
	{
		public int UnitId;

		public string AssetPath;

		public bool IsCharacter;

		public eTimelineAttachType AttachType;
	}
}
