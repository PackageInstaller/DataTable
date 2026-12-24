namespace Spine
{
	public class InheritTimeline : Timeline, IBoneTimeline
	{
		public const int ENTRIES = 2;

		private const int INHERIT = 1;

		private readonly int boneIndex;

		public int BoneIndex => boneIndex;

		public override int FrameEntries => 2;

		public InheritTimeline(int frameCount, int boneIndex)
			: base(frameCount, 0xE0000000000000uL | (ulong)(uint)boneIndex)
		{
			this.boneIndex = boneIndex;
			instant = true;
		}

		public void SetFrame(int frame, float time, Inherit inherit)
		{
			frame *= 2;
			frames[frame] = time;
			frames[frame + 1] = (float)inherit;
		}

		public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> events, float alpha, MixFrom from, bool add, bool mixOut, bool appliedPose)
		{
			Bone bone = skeleton.bones.Items[boneIndex];
			if (!bone.active)
			{
				return;
			}
			BonePose bonePose = (appliedPose ? bone.appliedPose : bone.pose);
			if (mixOut)
			{
				if (from != MixFrom.Current)
				{
					bonePose.inherit = bone.data.setupPose.inherit;
				}
				return;
			}
			float[] array = frames;
			if (time < array[0])
			{
				if (from != MixFrom.Current)
				{
					bonePose.inherit = bone.data.setupPose.inherit;
				}
			}
			else
			{
				bonePose.inherit = InheritEnum.Values[(int)array[Timeline.Search(array, time, 2) + 1]];
			}
		}
	}
}
