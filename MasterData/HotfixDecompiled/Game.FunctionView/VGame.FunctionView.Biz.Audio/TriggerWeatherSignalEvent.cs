namespace VGame.FunctionView.Biz.Audio
{
	[Event(SceneType.Client)]
	public class TriggerWeatherSignalEvent : AEvent<Evt_TriggerWeatherSignal>
	{
		protected override void Run(Scene scene, Evt_TriggerWeatherSignal evt)
		{
			VGameAudioSignalSystem.TriggerWeatherSignal((cfg.Cultivation.EWeatherType)((int)evt.WeatherType));
		}
	}
}
