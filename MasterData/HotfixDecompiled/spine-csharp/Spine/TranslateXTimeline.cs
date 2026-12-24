namespace Spine
{
	public class TranslateXTimeline : BoneTimeline1
	{
		public TranslateXTimeline(int frameCount, int bezierCount, int boneIndex)
			: base(frameCount, bezierCount, boneIndex, 1uL)
		{
		}

		protected override void Apply(BonePose pose, BonePose setup, float time, float alpha, MixFrom from, bool add, bool mixOut)
		{
			pose.x = GetRelativeValue(time, alpha, from, add, pose.x, setup.x);
		}
	}
}
