namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class ResetOpeningPosesEvent : AEvent<Evt_ResetOpeningPoses>
	{
		protected override void Run(Scene scene, Evt_ResetOpeningPoses args)
		{
			((BattleViewWorldComponent)(((Entity)(scene)).GetComponent<BattleViewWorldComponent>())).ResetOpeningPoses();
		}
	}
}
