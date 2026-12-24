namespace Spine
{
	public class SliderTimeline : ConstraintTimeline1
	{
		public SliderTimeline(int frameCount, int bezierCount, int constraintIndex)
			: base(frameCount, bezierCount, constraintIndex, Property.SliderTime)
		{
		}

		public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> events, float alpha, MixFrom from, bool add, bool mixOut, bool appliedPose)
		{
			Slider slider = (Slider)skeleton.constraints.Items[constraintIndex];
			if (slider.active)
			{
				SliderPose sliderPose = (appliedPose ? slider.appliedPose : slider.pose);
				sliderPose.time = GetAbsoluteValue(time, alpha, from, add, sliderPose.time, slider.data.setupPose.time);
			}
		}
	}
}
