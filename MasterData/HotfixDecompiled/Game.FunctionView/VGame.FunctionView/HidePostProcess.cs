namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class HidePostProcess : AEvent<Evt_HidePostProcess>
	{
		protected override void Run(Scene scene, Evt_HidePostProcess argv)
		{
			((UIPostProcessComponent)(UIPostProcessComponentSystem.GetOrAdd((Scene)(scene)))).DelVolume((argv.VolumeId));
		}
	}
}
