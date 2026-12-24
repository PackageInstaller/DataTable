namespace Spine
{
	public abstract class BoneTimeline1 : CurveTimeline1, IBoneTimeline
	{
		private readonly int boneIndex;

		public int BoneIndex => boneIndex;

		public BoneTimeline1(int frameCount, int bezierCount, int boneIndex, ulong property)
			: base(frameCount, bezierCount, (property << 53) | (uint)boneIndex)
		{
			this.boneIndex = boneIndex;
			additive = true;
		}

		public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> events, float alpha, MixFrom from, bool add, bool mixOut, bool appliedPose)
		{
			Bone bone = skeleton.bones.Items[boneIndex];
			if (bone.active)
			{
				Apply(appliedPose ? bone.appliedPose : bone.pose, bone.data.setupPose, time, alpha, from, add, mixOut);
			}
		}

		protected abstract void Apply(BonePose pose, BonePose setup, float time, float alpha, MixFrom from, bool add, bool mixOut);
	}
}
