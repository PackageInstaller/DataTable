namespace Spine
{
	public class SequenceTimeline : Timeline, ISlotTimeline
	{
		public const int ENTRIES = 3;

		private const int MODE = 1;

		private const int DELAY = 2;

		private readonly int slotIndex;

		private readonly Attachment attachment;

		public override int FrameEntries => 3;

		public int SlotIndex => slotIndex;

		public Attachment Attachment => attachment;

		public SequenceTimeline(int frameCount, int slotIndex, Attachment attachment)
			: base(frameCount, 0x3A0000000000000L | ((ulong)(uint)slotIndex << 32) | (uint)((IHasSequence)attachment).Sequence.Id)
		{
			this.slotIndex = slotIndex;
			this.attachment = attachment;
			instant = true;
		}

		public void SetFrame(int frame, float time, SequenceMode mode, int index, float delay)
		{
			frame *= 3;
			frames[frame] = time;
			frames[frame + 1] = (int)mode | (index << 4);
			frames[frame + 2] = delay;
		}

		public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> events, float alpha, MixFrom from, bool add, bool mixOut, bool appliedPose)
		{
			Slot[] items = skeleton.slots.Items;
			if (!attachment.IsTimelineActive(items, slotIndex, appliedPose))
			{
				return;
			}
			int[] timelineSlots = attachment.TimelineSlots;
			float[] array = frames;
			int[] array2;
			if (mixOut || time < array[0])
			{
				if (from != MixFrom.Current)
				{
					SetupPose(items[slotIndex], appliedPose);
					array2 = timelineSlots;
					foreach (int num in array2)
					{
						SetupPose(items[num], appliedPose);
					}
				}
				return;
			}
			int num2 = Timeline.Search(array, time, 3);
			float before = array[num2];
			int modeAndIndex = (int)array[num2 + 1];
			float delay = array[num2 + 2];
			ApplyToSlot(items[slotIndex], appliedPose, time, before, modeAndIndex, delay);
			array2 = timelineSlots;
			foreach (int num3 in array2)
			{
				ApplyToSlot(items[num3], appliedPose, time, before, modeAndIndex, delay);
			}
		}

		private void SetupPose(Slot slot, bool appliedPose)
		{
			if (slot.bone.active)
			{
				SlotPose slotPose = (appliedPose ? slot.appliedPose : slot.pose);
				if (slotPose.attachment != null && slotPose.attachment.TimelineAttachment == attachment)
				{
					slotPose.SequenceIndex = -1;
				}
			}
		}

		private void ApplyToSlot(Slot slot, bool appliedPose, float time, float before, int modeAndIndex, float delay)
		{
			if (!slot.bone.active)
			{
				return;
			}
			SlotPose slotPose = (appliedPose ? slot.appliedPose : slot.pose);
			if (slotPose.attachment == null || slotPose.attachment.TimelineAttachment != attachment)
			{
				return;
			}
			int num = modeAndIndex >> 4;
			int num2 = ((IHasSequence)slotPose.attachment).Sequence.Regions.Length;
			SequenceMode sequenceMode = (SequenceMode)(modeAndIndex & 0xF);
			if (sequenceMode != SequenceMode.Hold)
			{
				num += (int)((time - before) / delay + 0.0001f);
				switch (sequenceMode)
				{
				case SequenceMode.Once:
					num = Math.Min(num2 - 1, num);
					break;
				case SequenceMode.Loop:
					num %= num2;
					break;
				case SequenceMode.Pingpong:
				{
					int num4 = (num2 << 1) - 2;
					num = ((num4 != 0) ? (num % num4) : 0);
					if (num >= num2)
					{
						num = num4 - num;
					}
					break;
				}
				case SequenceMode.OnceReverse:
					num = Math.Max(num2 - 1 - num, 0);
					break;
				case SequenceMode.LoopReverse:
					num = num2 - 1 - num % num2;
					break;
				case SequenceMode.PingpongReverse:
				{
					int num3 = (num2 << 1) - 2;
					num = ((num3 != 0) ? ((num + num2 - 1) % num3) : 0);
					if (num >= num2)
					{
						num = num3 - num;
					}
					break;
				}
				}
			}
			slotPose.SequenceIndex = num;
		}
	}
}
