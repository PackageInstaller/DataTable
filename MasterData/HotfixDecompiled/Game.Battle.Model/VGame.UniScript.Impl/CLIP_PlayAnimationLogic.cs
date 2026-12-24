namespace VGame.UniScript.Impl
{
	public static class CLIP_PlayAnimationLogic
	{
		public static FP GetAnimTime(this CLIP_PlayAnimation clip, FP time)
		{
			return (time) + (((FP)(clip.startCutFrame)) * (EngineTime.fixedDeltaTime_Orignal));
		}
	}
}
