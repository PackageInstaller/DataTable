namespace Spine
{
	public class IkConstraintData(string name) : ConstraintData<IkConstraint, IkConstraintPose>(name, new IkConstraintPose())
	{
		internal ExposedList<BoneData> bones = new ExposedList<BoneData>(2);

		internal BoneData target;

		internal ScaleYMode scaleY;

		public ExposedList<BoneData> Bones => bones;

		public BoneData Target
		{
			get
			{
				return target;
			}
			set
			{
				target = value;
			}
		}

		public ScaleYMode ScaleY
		{
			get
			{
				return scaleY;
			}
			set
			{
				scaleY = value;
			}
		}

		public override IConstraint Create(Skeleton skeleton)
		{
			return new IkConstraint(this, skeleton);
		}
	}
}
