namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class UnusedAssetsUnloadedEvent : AEvent<Evt_UnusedAssetsUnloaded>
	{
		protected override void Run(Scene scene, Evt_UnusedAssetsUnloaded args)
		{
			ShaderPreLoader.InvalidateWarmedVariants((string)(args.Reason));
		}
	}
}
