namespace VGame.UniScript.Impl
{
	public static class CLIP_PlayAnimationViewExtensions
	{
		public static CLIP_PlayAnimationView GetAnimationView(this CLIP_PlayAnimation clip)
		{
			TraceRt.ViewEnter((463362426));
			IClipPlayAnimationView clipPlayAnimationView = ((CLIP_PlayAnimation)(clip)).GetView();
			TraceRt.ViewExit();
			return (CLIP_PlayAnimationView)clipPlayAnimationView;
		}

		public static BlendConfig QueryBlend(this CLIP_PlayAnimation clip, CAnimation from, CAnimation to, FP fromTime, FP startCut)
		{
			return ((CLIP_PlayAnimationView)(((CLIP_PlayAnimation)(clip)).GetAnimationView())).QueryBlend((CAnimation)(from), (CAnimation)(to), (fromTime), (startCut));
		}

		public static CAnimation GetAnimCfg(this CLIP_PlayAnimation clip, AnimationClip animation)
		{
			return ((CLIP_PlayAnimationView)(((CLIP_PlayAnimation)(clip)).GetAnimationView())).GetAnimCfg((AnimationClip)(animation));
		}
	}
}
