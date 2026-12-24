namespace Spine
{
	public class ShearXTimeline : BoneTimeline1
	{
		public ShearXTimeline(int frameCount, int bezierCount, int boneIndex)
			: base(frameCount, bezierCount, boneIndex, 5uL)
		{
		}

		protected override void Apply(BonePose pose, BonePose setup, float time, float alpha, MixFrom from, bool add, bool mixOut)
		{
			pose.shearX = GetRelativeValue(time, alpha, from, add, pose.shearX, setup.shearX);
		}
	}
}
