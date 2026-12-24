namespace Spine
{
	public class PathConstraintPose : IPose<PathConstraintPose>
	{
		internal float position;

		internal float spacing;

		internal float mixRotate;

		internal float mixX;

		internal float mixY;

		public float Position
		{
			get
			{
				return position;
			}
			set
			{
				position = value;
			}
		}

		public float Spacing
		{
			get
			{
				return spacing;
			}
			set
			{
				spacing = value;
			}
		}

		public float MixRotate
		{
			get
			{
				return mixRotate;
			}
			set
			{
				mixRotate = value;
			}
		}

		public float MixX
		{
			get
			{
				return mixX;
			}
			set
			{
				mixX = value;
			}
		}

		public float MixY
		{
			get
			{
				return mixY;
			}
			set
			{
				mixY = value;
			}
		}

		public void Set(PathConstraintPose pose)
		{
			position = pose.position;
			spacing = pose.spacing;
			mixRotate = pose.mixRotate;
			mixX = pose.mixX;
			mixY = pose.mixY;
		}
	}
}
