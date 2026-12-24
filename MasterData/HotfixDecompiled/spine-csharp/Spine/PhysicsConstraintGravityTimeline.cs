namespace Spine
{
	public class PhysicsConstraintGravityTimeline : PhysicsConstraintTimeline
	{
		public PhysicsConstraintGravityTimeline(int frameCount, int bezierCount, int constraintIndex)
			: base(frameCount, bezierCount, constraintIndex, Property.PhysicsConstraintGravity)
		{
			additive = true;
		}

		protected override float Get(PhysicsConstraintPose pose)
		{
			return pose.gravity;
		}

		protected override void Set(PhysicsConstraintPose pose, float value)
		{
			pose.gravity = value;
		}

		protected override bool Global(PhysicsConstraintData constraint)
		{
			return constraint.gravityGlobal;
		}
	}
}
