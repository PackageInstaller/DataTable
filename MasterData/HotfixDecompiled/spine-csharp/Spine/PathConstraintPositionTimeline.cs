namespace Spine
{
	public class PathConstraintPositionTimeline : ConstraintTimeline1
	{
		public PathConstraintPositionTimeline(int frameCount, int bezierCount, int constraintIndex)
			: base(frameCount, bezierCount, constraintIndex, Property.PathConstraintPosition)
		{
			additive = true;
		}

		public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> events, float alpha, MixFrom from, bool add, bool mixOut, bool appliedPose)
		{
			PathConstraint pathConstraint = (PathConstraint)skeleton.constraints.Items[constraintIndex];
			if (pathConstraint.active)
			{
				PathConstraintPose pathConstraintPose = (appliedPose ? pathConstraint.appliedPose : pathConstraint.pose);
				pathConstraintPose.position = GetAbsoluteValue(time, alpha, from, add, pathConstraintPose.position, pathConstraint.data.setupPose.position);
			}
		}
	}
}
