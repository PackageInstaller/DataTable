namespace VGame.Battle.API
{
	[LogTrackIgnore]
	[Event(SceneType.Client)]
	public class LogicFixedUpdateEvent : AEvent<Evt_FixedUpdate>
	{
		protected override void Run(Scene scene, Evt_FixedUpdate evt)
		{
			((EventDispatcherComponent)(((Entity)(scene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
		}
	}
}
