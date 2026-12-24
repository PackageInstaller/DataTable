namespace Spine
{
	public class ShearYTimeline : BoneTimeline1
	{
		public ShearYTimeline(int frameCount, int bezierCount, int boneIndex)
			: base(frameCount, bezierCount, boneIndex, 6uL)
		{
		}

		protected override void Apply(BonePose pose, BonePose setup, float time, float alpha, MixFrom from, bool add, bool mixOut)
		{
			pose.shearY = GetRelativeValue(time, alpha, from, add, pose.shearY, setup.shearY);
		}
	}
}
