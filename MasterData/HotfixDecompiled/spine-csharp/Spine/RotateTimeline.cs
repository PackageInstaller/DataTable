namespace Spine
{
	public class RotateTimeline : BoneTimeline1, IBoneTimeline
	{
		public RotateTimeline(int frameCount, int bezierCount, int boneIndex)
			: base(frameCount, bezierCount, boneIndex, 0uL)
		{
		}

		protected override void Apply(BonePose pose, BonePose setup, float time, float alpha, MixFrom from, bool add, bool mixOut)
		{
			pose.rotation = GetRelativeValue(time, alpha, from, add, pose.rotation, setup.rotation);
		}
	}
}
