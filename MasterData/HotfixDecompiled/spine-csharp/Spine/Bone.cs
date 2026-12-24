namespace Spine
{
	public class Bone : PosedActive<BoneData, BonePose>
	{
		public static bool yDown;

		internal Bone parent;

		internal ExposedList<Bone> children = new ExposedList<Bone>(4);

		internal bool sorted;

		public Bone Parent => parent;

		public ExposedList<Bone> Children => children;

		public Bone(BoneData data, Bone parent)
			: base(data, new BonePose(), new BonePose())
		{
			this.parent = parent;
			appliedPose.bone = this;
			constrainedPose.bone = this;
		}

		public Bone(Bone bone, Bone parent)
			: this(bone.data, parent)
		{
			pose.Set(bone.pose);
		}
	}
}
