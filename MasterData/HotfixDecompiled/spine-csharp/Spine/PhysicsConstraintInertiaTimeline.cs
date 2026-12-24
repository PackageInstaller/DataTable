namespace Spine
{
	public class PhysicsConstraintInertiaTimeline : PhysicsConstraintTimeline
	{
		public PhysicsConstraintInertiaTimeline(int frameCount, int bezierCount, int constraintIndex)
			: base(frameCount, bezierCount, constraintIndex, Property.PhysicsConstraintInertia)
		{
		}

		protected override float Get(PhysicsConstraintPose pose)
		{
			return pose.inertia;
		}

		protected override void Set(PhysicsConstraintPose pose, float value)
		{
			pose.inertia = value;
		}

		protected override bool Global(PhysicsConstraintData constraint)
		{
			return constraint.inertiaGlobal;
		}
	}
}
