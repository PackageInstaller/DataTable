namespace Spine
{
	public class TransformConstraintPose : IPose<TransformConstraintPose>
	{
		internal float mixRotate;

		internal float mixX;

		internal float mixY;

		internal float mixScaleX;

		internal float mixScaleY;

		internal float mixShearY;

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

		public float MixScaleX
		{
			get
			{
				return mixScaleX;
			}
			set
			{
				mixScaleX = value;
			}
		}

		public float MixScaleY
		{
			get
			{
				return mixScaleY;
			}
			set
			{
				mixScaleY = value;
			}
		}

		public float MixShearY
		{
			get
			{
				return mixShearY;
			}
			set
			{
				mixShearY = value;
			}
		}

		public void Set(TransformConstraintPose pose)
		{
			mixRotate = pose.mixRotate;
			mixX = pose.mixX;
			mixY = pose.mixY;
			mixScaleX = pose.mixScaleX;
			mixScaleY = pose.mixScaleY;
			mixShearY = pose.mixShearY;
		}
	}
}
