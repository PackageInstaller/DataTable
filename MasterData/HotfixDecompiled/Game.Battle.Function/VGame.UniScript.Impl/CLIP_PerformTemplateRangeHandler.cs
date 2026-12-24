namespace VGame.UniScript.Impl
{
	public class CLIP_PerformTemplateRangeHandler : AActionClipHandler<CLIP_PerformTemplateRange>
	{
		public override void OnEnter(CLIP_PerformTemplateRange clip)
		{
		}

		public override void OnExit(CLIP_PerformTemplateRange clip)
		{
			((AActionClipHandler<CLIP_PerformTemplateRange>)(this)).OnExit((CLIP_PerformTemplateRange)(clip));
		}

		public override void OnRootDestroyed(CLIP_PerformTemplateRange clip)
		{
			((AActionClipHandler<CLIP_PerformTemplateRange>)(this)).OnRootDestroyed((CLIP_PerformTemplateRange)(clip));
		}
	}
}
