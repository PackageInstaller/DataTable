namespace Spine
{
	public class PhysicsConstraintWindTimeline : PhysicsConstraintTimeline
	{
		public PhysicsConstraintWindTimeline(int frameCount, int bezierCount, int constraintIndex)
			: base(frameCount, bezierCount, constraintIndex, Property.PhysicsConstraintWind)
		{
			additive = true;
		}

		protected override float Get(PhysicsConstraintPose pose)
		{
			return pose.wind;
		}

		protected override void Set(PhysicsConstraintPose pose, float value)
		{
			pose.wind = value;
		}

		protected override bool Global(PhysicsConstraintData constraint)
		{
			return constraint.windGlobal;
		}
	}
}
