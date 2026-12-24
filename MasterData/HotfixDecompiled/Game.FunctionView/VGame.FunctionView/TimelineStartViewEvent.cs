namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class TimelineStartViewEvent : AEvent<Evt_TimelineStartView>
	{
		protected override void Run(Scene scene, Evt_TimelineStartView a)
		{
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Evt_InterruptFx evt_InterruptFx = new Evt_InterruptFx
			{
				UnitId = a.UnitId
			};
			TraceRt.ViewEnter((262753570));
			((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_InterruptFx));
			TraceRt.ViewExit();
		}
	}
}
