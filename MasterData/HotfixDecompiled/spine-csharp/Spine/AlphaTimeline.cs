namespace Spine
{
	public class AlphaTimeline : CurveTimeline1, ISlotTimeline
	{
		private readonly int slotIndex;

		public int SlotIndex => slotIndex;

		public AlphaTimeline(int frameCount, int bezierCount, int slotIndex)
			: base(frameCount, bezierCount, 0x120000000000000uL | (ulong)(uint)slotIndex)
		{
			this.slotIndex = slotIndex;
		}

		public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> events, float alpha, MixFrom from, bool add, bool mixOut, bool appliedPose)
		{
			Slot slot = skeleton.slots.Items[slotIndex];
			if (!slot.bone.active)
			{
				return;
			}
			SlotPose slotPose = (appliedPose ? slot.appliedPose : slot.pose);
			Color color = slotPose.GetColor();
			float[] array = frames;
			if (time < array[0])
			{
				float a = slot.data.setupPose.GetColor().a;
				switch (from)
				{
				case MixFrom.Setup:
					color.a = a;
					slotPose.SetColor(color);
					break;
				case MixFrom.First:
					color.a += (a - color.a) * alpha;
					slotPose.SetColor(color);
					break;
				}
				return;
			}
			float num = GetCurveValue(time);
			if (alpha != 1f)
			{
				if (from == MixFrom.Setup)
				{
					Color color2 = slot.data.setupPose.GetColor();
					num = color2.a + (num - color2.a) * alpha;
				}
				else
				{
					num = color.a + (num - color.a) * alpha;
				}
			}
			color.a = MathUtils.Clamp01(num);
			slotPose.SetColor(color);
		}
	}
}
