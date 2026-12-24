namespace Spine
{
	public abstract class SlotCurveTimeline : CurveTimeline, ISlotTimeline
	{
		private readonly int slotIndex;

		public int SlotIndex => slotIndex;

		public SlotCurveTimeline(int frameCount, int bezierCount, int slotIndex, params ulong[] propertyIds)
			: base(frameCount, bezierCount, propertyIds)
		{
			this.slotIndex = slotIndex;
		}

		public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> events, float alpha, MixFrom from, bool add, bool mixOut, bool appliedPose)
		{
			Slot slot = skeleton.slots.Items[slotIndex];
			if (slot.bone.active)
			{
				Apply(slot, appliedPose ? slot.appliedPose : slot.pose, time, alpha, from, add);
			}
		}

		protected abstract void Apply(Slot slot, SlotPose pose, float time, float alpha, MixFrom from, bool add);
	}
}
