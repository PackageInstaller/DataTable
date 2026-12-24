namespace Spine
{
	public class SliderMixTimeline : ConstraintTimeline1
	{
		public SliderMixTimeline(int frameCount, int bezierCount, int constraintIndex)
			: base(frameCount, bezierCount, constraintIndex, Property.SliderMix)
		{
			additive = true;
		}

		public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> events, float alpha, MixFrom from, bool add, bool mixOut, bool appliedPose)
		{
			Slider slider = (Slider)skeleton.constraints.Items[constraintIndex];
			if (slider.active)
			{
				SliderPose sliderPose = (appliedPose ? slider.appliedPose : slider.pose);
				sliderPose.mix = GetAbsoluteValue(time, alpha, from, add, sliderPose.mix, slider.data.setupPose.mix);
			}
		}
	}
}
