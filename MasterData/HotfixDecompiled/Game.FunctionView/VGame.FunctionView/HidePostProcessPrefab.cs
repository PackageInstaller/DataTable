namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class HidePostProcessPrefab : AEvent<Evt_HidePostProcessPrefab>
	{
		protected override void Run(Scene scene, Evt_HidePostProcessPrefab argv)
		{
			((UIPostProcessComponent)(UIPostProcessComponentSystem.GetOrAdd((Scene)(scene)))).DelVolumePrefab((argv.VolumeId));
		}
	}
}
