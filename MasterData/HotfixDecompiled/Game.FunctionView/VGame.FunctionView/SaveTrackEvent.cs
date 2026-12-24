namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class SaveTrackEvent : AEvent<Evt_PVPSaveTrack>
	{
		protected override void Run(Scene scene, Evt_PVPSaveTrack evt)
		{
			((ETTask)(RecordSafeSaveSystem.SavePvpIncident((Scene)(scene), (evt)))).Coroutine();
		}
	}
}
