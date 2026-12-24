namespace Spine
{
	public class PhysicsConstraintMassTimeline : PhysicsConstraintTimeline
	{
		public PhysicsConstraintMassTimeline(int frameCount, int bezierCount, int constraintIndex)
			: base(frameCount, bezierCount, constraintIndex, Property.PhysicsConstraintMass)
		{
		}

		protected override float Get(PhysicsConstraintPose pose)
		{
			return 1f / pose.massInverse;
		}

		protected override void Set(PhysicsConstraintPose pose, float value)
		{
			pose.massInverse = 1f / value;
		}

		protected override bool Global(PhysicsConstraintData constraint)
		{
			return constraint.massGlobal;
		}
	}
}
