namespace StoryFlowSys
{
	[ExecuteAlways]
	public class CinemaPerformConfigMeta
	{
		public AnimationClip animationClip;

		public AnimationClip additiveAnimClip;

		public float startCutTime;

		public float endCutTime;

		public bool loop;

		public BlendType transABBlendType;

		public float transABFullTime;

		public AnimationCurve transABCustomCurve;
	}
}
