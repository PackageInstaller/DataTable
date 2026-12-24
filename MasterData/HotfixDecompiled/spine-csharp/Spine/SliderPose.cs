namespace Spine
{
	public class SliderPose : IPose<SliderPose>
	{
		internal float time;

		internal float mix;

		public float Time
		{
			get
			{
				return time;
			}
			set
			{
				time = value;
			}
		}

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

		public void Set(SliderPose pose)
		{
			time = pose.time;
			mix = pose.mix;
		}
	}
}
