namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class StartFakeEvent : AEvent<Evt_ExitFakeView>
	{
		protected override void Run(Scene scene, Evt_ExitFakeView argv)
		{
			FakeViewComponentSystem.SetFakeViewState((Scene)(scene), (((byte)(0))) != 0);
		}
	}
}
