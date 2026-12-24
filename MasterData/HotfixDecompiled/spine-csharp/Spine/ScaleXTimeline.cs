namespace Spine
{
	public class ScaleXTimeline : BoneTimeline1
	{
		public ScaleXTimeline(int frameCount, int bezierCount, int boneIndex)
			: base(frameCount, bezierCount, boneIndex, 3uL)
		{
		}

		protected override void Apply(BonePose pose, BonePose setup, float time, float alpha, MixFrom from, bool add, bool mixOut)
		{
			pose.scaleX = GetScaleValue(time, alpha, from, add, mixOut, pose.scaleX, setup.scaleX);
		}
	}
}
