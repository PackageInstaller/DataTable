namespace StoryFlowSys
{
	[ExecuteAlways]
	public class PerformConfigMeta
	{
		public AnimationClip animationClip;

		public AnimationClip additiveAnimClip;

		public float startCutTime;

		public float startThenLoopMidTime;

		public float endCutTime;

		public PlayingMode playingMode;

		public bool mirror;

		public bool loop;

		public BlendType transABBlendType;

		public float transABFullTime;

		public BlendType transStaticBlendType;

		public float transStaticFullTime;

		public AnimationCurve transABCustomCurve;

		public AnimationCurve transStaticCustomCurve;

		public float weight;

		public List<BodyAnimEventItem> animEvents;
	}
}
