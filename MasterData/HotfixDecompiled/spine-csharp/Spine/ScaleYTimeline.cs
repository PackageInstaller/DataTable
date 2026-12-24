namespace Spine
{
	public class ScaleYTimeline : BoneTimeline1
	{
		public ScaleYTimeline(int frameCount, int bezierCount, int boneIndex)
			: base(frameCount, bezierCount, boneIndex, 4uL)
		{
		}

		protected override void Apply(BonePose pose, BonePose setup, float time, float alpha, MixFrom from, bool add, bool mixOut)
		{
			pose.scaleY = GetScaleValue(time, alpha, from, add, mixOut, pose.scaleY, setup.scaleY);
		}
	}
}
