namespace Spine
{
	public class PhysicsConstraintStrengthTimeline : PhysicsConstraintTimeline
	{
		public PhysicsConstraintStrengthTimeline(int frameCount, int bezierCount, int constraintIndex)
			: base(frameCount, bezierCount, constraintIndex, Property.PhysicsConstraintStrength)
		{
		}

		protected override float Get(PhysicsConstraintPose pose)
		{
			return pose.strength;
		}

		protected override void Set(PhysicsConstraintPose pose, float value)
		{
			pose.strength = value;
		}

		protected override bool Global(PhysicsConstraintData constraint)
		{
			return constraint.strengthGlobal;
		}
	}
}
