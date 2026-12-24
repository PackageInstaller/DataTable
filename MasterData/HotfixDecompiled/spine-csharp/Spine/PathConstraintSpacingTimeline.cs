namespace Spine
{
	public class PathConstraintSpacingTimeline : ConstraintTimeline1
	{
		public PathConstraintSpacingTimeline(int frameCount, int bezierCount, int constraintIndex)
			: base(frameCount, bezierCount, constraintIndex, Property.PathConstraintSpacing)
		{
		}

		public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> events, float alpha, MixFrom from, bool add, bool mixOut, bool appliedPose)
		{
			PathConstraint pathConstraint = (PathConstraint)skeleton.constraints.Items[constraintIndex];
			if (pathConstraint.active)
			{
				PathConstraintPose pathConstraintPose = (appliedPose ? pathConstraint.appliedPose : pathConstraint.pose);
				pathConstraintPose.spacing = GetAbsoluteValue(time, alpha, from, add: false, pathConstraintPose.spacing, pathConstraint.data.setupPose.spacing);
			}
		}
	}
}
