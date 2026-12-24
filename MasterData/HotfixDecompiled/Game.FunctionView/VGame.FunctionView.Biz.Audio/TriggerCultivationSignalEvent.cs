namespace VGame.FunctionView.Biz.Audio
{
	[Event(SceneType.Client)]
	public class TriggerCultivationSignalEvent : AEvent<Evt_TriggerCultivationSignal>
	{
		protected override void Run(Scene scene, Evt_TriggerCultivationSignal evt)
		{
			VGameAudioSignalSystem.TriggerCultivationSignal((AudioSignal)((int)evt.signal));
		}
	}
}
