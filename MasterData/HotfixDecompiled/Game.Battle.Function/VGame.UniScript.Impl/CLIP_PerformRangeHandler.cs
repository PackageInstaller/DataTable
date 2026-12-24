namespace VGame.UniScript.Impl
{
	public class CLIP_PerformRangeHandler : AActionClipHandler<CLIP_PerformRange>
	{
		public override void OnEnter(CLIP_PerformRange clip)
		{
		}

		public override void OnExit(CLIP_PerformRange clip)
		{
			((AActionClipHandler<CLIP_PerformRange>)(this)).OnExit((CLIP_PerformRange)(clip));
		}

		public override void OnRootDestroyed(CLIP_PerformRange clip)
		{
			((AActionClipHandler<CLIP_PerformRange>)(this)).OnRootDestroyed((CLIP_PerformRange)(clip));
		}
	}
}
