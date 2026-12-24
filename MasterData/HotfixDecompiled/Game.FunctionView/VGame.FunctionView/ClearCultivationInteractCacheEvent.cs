namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class ClearCultivationInteractCacheEvent : AEvent<Evt_ClearCultivationInteractCache>
	{
		protected override void Run(Scene scene, Evt_ClearCultivationInteractCache evt)
		{
			CultivationAnimPlaybackTracker.Clear();
			CultivationBlendCutsceneUtil.Clear();
		}
	}
}
