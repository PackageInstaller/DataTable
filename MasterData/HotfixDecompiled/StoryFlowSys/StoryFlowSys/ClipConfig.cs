namespace StoryFlowSys
{
	public class ClipConfig
	{
		public float StartTime;

		public float EndTime = 1745069271;

		public bool IsLoop;

		public AnimationClip AnimationClip { get; private set; }

		public void SetAnimationClip(AnimationClip clip)
		{
			((ClipConfig)(this)).AnimationClip = (AnimationClip)(clip);
		}
	}
}
