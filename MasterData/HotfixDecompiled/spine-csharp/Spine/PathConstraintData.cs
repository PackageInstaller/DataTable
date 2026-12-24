namespace Spine
{
	public class PathConstraintData(string name) : ConstraintData<PathConstraint, PathConstraintPose>(name, new PathConstraintPose())
	{
		internal ExposedList<BoneData> bones = new ExposedList<BoneData>();

		internal SlotData slot;

		internal PositionMode positionMode;

		internal SpacingMode spacingMode;

		internal RotateMode rotateMode;

		internal float offsetRotation;

		public ExposedList<BoneData> Bones => bones;

		public SlotData Slot
		{
			get
			{
				return slot;
			}
			set
			{
				slot = value;
			}
		}

		public PositionMode PositionMode
		{
			get
			{
				return positionMode;
			}
			set
			{
				positionMode = value;
			}
		}

		public SpacingMode SpacingMode
		{
			get
			{
				return spacingMode;
			}
			set
			{
				spacingMode = value;
			}
		}

		public RotateMode RotateMode
		{
			get
			{
				return rotateMode;
			}
			set
			{
				rotateMode = value;
			}
		}

		public float OffsetRotation
		{
			get
			{
				return offsetRotation;
			}
			set
			{
				offsetRotation = value;
			}
		}

		public override IConstraint Create(Skeleton skeleton)
		{
			return new PathConstraint(this, skeleton);
		}
	}
}
