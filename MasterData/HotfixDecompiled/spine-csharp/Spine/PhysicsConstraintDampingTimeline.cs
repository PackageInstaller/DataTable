namespace Spine
{
	public class PhysicsConstraintDampingTimeline : PhysicsConstraintTimeline
	{
		public PhysicsConstraintDampingTimeline(int frameCount, int bezierCount, int constraintIndex)
			: base(frameCount, bezierCount, constraintIndex, Property.PhysicsConstraintDamping)
		{
		}

		protected override float Get(PhysicsConstraintPose pose)
		{
			return pose.damping;
		}

		protected override void Set(PhysicsConstraintPose pose, float value)
		{
			pose.damping = value;
		}

		protected override bool Global(PhysicsConstraintData constraint)
		{
			return constraint.dampingGlobal;
		}
	}
}
