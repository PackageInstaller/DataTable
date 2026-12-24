namespace VGame.UniScript.Impl
{
	public class CLIP_PropPointHandler : AActionClipHandler<CLIP_PropPoint>
	{
		public override void OnEnter(CLIP_PropPoint clip)
		{
			((CLIP_PropPoint)(clip)).UpdateTransform();
			TraceRt.ViewEnter((465188796));
			((AActionClipHandler<CLIP_PropPoint>)(this)).OnEnter((CLIP_PropPoint)(clip));
			TraceRt.ViewExit();
		}

		public override void OnExit(CLIP_PropPoint clip)
		{
			((CLIP_PropPoint)(clip)).ResetTransform();
			TraceRt.ViewEnter((ExprUtility.Add((-219197213), (313514333))));
			((AActionClipHandler<CLIP_PropPoint>)(this)).OnExit((CLIP_PropPoint)(clip));
			TraceRt.ViewExit();
		}
	}
}
