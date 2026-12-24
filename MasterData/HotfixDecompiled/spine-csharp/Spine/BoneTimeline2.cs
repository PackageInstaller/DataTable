namespace Spine
{
	public abstract class BoneTimeline2 : CurveTimeline, IBoneTimeline
	{
		public const int ENTRIES = 3;

		internal const int VALUE1 = 1;

		internal const int VALUE2 = 2;

		private readonly int boneIndex;

		public override int FrameEntries => 3;

		public int BoneIndex => boneIndex;

		public BoneTimeline2(int frameCount, int bezierCount, int boneIndex, ulong property1, ulong property2)
			: base(frameCount, bezierCount, (property1 << 53) | (uint)boneIndex, (property2 << 53) | (uint)boneIndex)
		{
			this.boneIndex = boneIndex;
			additive = true;
		}

		public void SetFrame(int frame, float time, float value1, float value2)
		{
			frame *= 3;
			frames[frame] = time;
			frames[frame + 1] = value1;
			frames[frame + 2] = value2;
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
