namespace VGame.ModelView.Biz.Profile
{
	[Event(SceneType.Client)]
	public class FoldScreenMetricsChangeEvent : AEvent<Evt_FoldScreenMetricsChange>
	{
		protected override void Run(ET.Scene scene, Evt_FoldScreenMetricsChange a)
		{
			FoldScreenStatusHolder.MarkFoldable();
			LetterboxAutoRegister.EnsureBootstrapIfNeeded();
			WindowSizeResolver.Apply((a.Width), (a.Height));
		}
	}
}
