namespace VGame.FunctionView.Biz.Audio
{
	[Event(SceneType.Client)]
	public class TriggerDefaultSignalEvent : AEvent<Evt_TriggerDefaultSignal>
	{
		protected override void Run(Scene scene, Evt_TriggerDefaultSignal evt)
		{
			VGameAudioSignalSystem.TriggerDefaultSignal((AudioSignal)((int)evt.signal));
		}
	}
}
