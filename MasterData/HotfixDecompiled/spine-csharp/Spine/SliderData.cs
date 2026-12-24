namespace Spine
{
	public class SliderData : ConstraintData<Slider, SliderPose>
	{
		internal Animation animation;

		internal bool additive;

		internal bool loop;

		internal BoneData bone;

		internal TransformConstraintData.FromProperty property;

		internal float offset;

		internal float scale;

		internal bool local;

		public Animation Animation
		{
			get
			{
				return animation;
			}
			set
			{
				animation = value;
			}
		}

		public bool Additive
		{
			get
			{
				return additive;
			}
			set
			{
				additive = value;
			}
		}

		public bool Loop
		{
			get
			{
				return loop;
			}
			set
			{
				loop = value;
			}
		}

		public BoneData Bone
		{
			get
			{
				return bone;
			}
			set
			{
				bone = value;
			}
		}

		public TransformConstraintData.FromProperty Property
		{
			get
			{
				return property;
			}
			set
			{
				property = value;
			}
		}

		public float Offset
		{
			get
			{
				return offset;
			}
			set
			{
				offset = value;
			}
		}

		public float Scale
		{
			get
			{
				return scale;
			}
			set
			{
				scale = value;
			}
		}

		public bool Local
		{
			get
			{
				return local;
			}
			set
			{
				local = value;
			}
		}

		public SliderData(string name)
			: base(name, new SliderPose())
		{
		}

		public override IConstraint Create(Skeleton skeleton)
		{
			return new Slider(this, skeleton);
		}
	}
}
