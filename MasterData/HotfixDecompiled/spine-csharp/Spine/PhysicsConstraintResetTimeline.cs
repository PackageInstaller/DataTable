namespace Spine
{
	public class PhysicsConstraintResetTimeline : Timeline, IConstraintTimeline
	{
		internal new static readonly ulong[] propertyIds = new ulong[1] { 28uL };

		private readonly int constraintIndex;

		public int ConstraintIndex => constraintIndex;

		public override int FrameCount => frames.Length;

		public PhysicsConstraintResetTimeline(int frameCount, int constraintIndex)
			: base(frameCount, propertyIds)
		{
			this.constraintIndex = constraintIndex;
			instant = true;
		}

		public void SetFrame(int frame, float time)
		{
			frames[frame] = time;
		}

		public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixFrom from, bool add, bool mixOut, bool appliedPose)
		{
			PhysicsConstraint physicsConstraint = null;
			if (constraintIndex != -1)
			{
				physicsConstraint = (PhysicsConstraint)skeleton.constraints.Items[constraintIndex];
				if (!physicsConstraint.active)
				{
					return;
				}
			}
			float[] array = frames;
			if (lastTime > time)
			{
				Apply(skeleton, lastTime, 2.1474836E+09f, null, alpha, MixFrom.Current, add: false, mixOut: false, appliedPose: false);
				lastTime = -1f;
			}
			else if (lastTime >= array[array.Length - 1])
			{
				return;
			}
			if (time < array[0] || (!(lastTime < array[0]) && !(time >= array[Timeline.Search(array, lastTime) + 1])))
			{
				return;
			}
			if (physicsConstraint != null)
			{
				physicsConstraint.Reset(skeleton);
				return;
			}
			PhysicsConstraint[] items = skeleton.physics.Items;
			int i = 0;
			for (int count = skeleton.physics.Count; i < count; i++)
			{
				physicsConstraint = items[i];
				if (physicsConstraint.active)
				{
					physicsConstraint.Reset(skeleton);
				}
			}
		}
	}
}
