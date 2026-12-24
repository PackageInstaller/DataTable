namespace Spine
{
	public class IkConstraintPose : IPose<IkConstraintPose>
	{
		internal int bendDirection;

		internal bool compress;

		internal bool stretch;

		internal float mix;

		internal float softness;

		public float Mix
		{
			get
			{
				return mix;
			}
			set
			{
				mix = value;
			}
		}

		public float Softness
		{
			get
			{
				return softness;
			}
			set
			{
				softness = value;
			}
		}

		public int BendDirection
		{
			get
			{
				return bendDirection;
			}
			set
			{
				bendDirection = value;
			}
		}

		public bool Compress
		{
			get
			{
				return compress;
			}
			set
			{
				compress = value;
			}
		}

		public bool Stretch
		{
			get
			{
				return stretch;
			}
			set
			{
				stretch = value;
			}
		}

		public void Set(IkConstraintPose pose)
		{
			mix = pose.mix;
			softness = pose.softness;
			bendDirection = pose.bendDirection;
			compress = pose.compress;
			stretch = pose.stretch;
		}
	}
}
