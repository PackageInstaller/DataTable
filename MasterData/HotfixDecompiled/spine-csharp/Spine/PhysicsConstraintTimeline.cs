namespace Spine
{
	public abstract class PhysicsConstraintTimeline : ConstraintTimeline1
	{
		public PhysicsConstraintTimeline(int frameCount, int bezierCount, int constraintIndex, Property property)
			: base(frameCount, bezierCount, constraintIndex, property)
		{
		}

		public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> events, float alpha, MixFrom from, bool add, bool mixOut, bool appliedPose)
		{
			if (add && !additive)
			{
				add = false;
			}
			if (constraintIndex == -1)
			{
				float value = ((time >= frames[0]) ? GetCurveValue(time) : 0f);
				PhysicsConstraint[] items = skeleton.physics.Items;
				int i = 0;
				for (int count = skeleton.physics.Count; i < count; i++)
				{
					PhysicsConstraint physicsConstraint = items[i];
					if (physicsConstraint.active && Global(physicsConstraint.data))
					{
						PhysicsConstraintPose pose = (appliedPose ? physicsConstraint.appliedPose : physicsConstraint.pose);
						Set(pose, GetAbsoluteValue(time, alpha, from, add, Get(pose), Get(physicsConstraint.data.setupPose), value));
					}
				}
			}
			else
			{
				PhysicsConstraint physicsConstraint2 = (PhysicsConstraint)skeleton.constraints.Items[constraintIndex];
				if (physicsConstraint2.active)
				{
					PhysicsConstraintPose pose2 = (appliedPose ? physicsConstraint2.appliedPose : physicsConstraint2.pose);
					Set(pose2, GetAbsoluteValue(time, alpha, from, add, Get(pose2), Get(physicsConstraint2.data.setupPose)));
				}
			}
		}

		protected abstract float Get(PhysicsConstraintPose pose);

		protected abstract void Set(PhysicsConstraintPose pose, float value);

		protected abstract bool Global(PhysicsConstraintData constraint);
	}
}
