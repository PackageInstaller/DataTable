namespace Spine
{
	public class PhysicsConstraintMixTimeline : PhysicsConstraintTimeline
	{
		public PhysicsConstraintMixTimeline(int frameCount, int bezierCount, int constraintIndex)
			: base(frameCount, bezierCount, constraintIndex, Property.PhysicsConstraintMix)
		{
		}

		protected override float Get(PhysicsConstraintPose pose)
		{
			return pose.mix;
		}

		protected override void Set(PhysicsConstraintPose pose, float value)
		{
			pose.mix = value;
		}

		protected override bool Global(PhysicsConstraintData constraint)
		{
			return constraint.mixGlobal;
		}
	}
}
