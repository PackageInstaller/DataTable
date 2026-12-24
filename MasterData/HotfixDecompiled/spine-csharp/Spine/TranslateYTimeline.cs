namespace Spine
{
	public class TranslateYTimeline : BoneTimeline1
	{
		public TranslateYTimeline(int frameCount, int bezierCount, int boneIndex)
			: base(frameCount, bezierCount, boneIndex, 2uL)
		{
		}

		protected override void Apply(BonePose pose, BonePose setup, float time, float alpha, MixFrom from, bool add, bool mixOut)
		{
			pose.y = GetRelativeValue(time, alpha, from, add, pose.y, setup.y);
		}
	}
}
