namespace Spine
{
	public class AttachmentTimeline : Timeline, ISlotTimeline
	{
		private readonly int slotIndex;

		private readonly string[] attachmentNames;

		public override int FrameCount => frames.Length;

		public int SlotIndex => slotIndex;

		public string[] AttachmentNames => attachmentNames;

		public AttachmentTimeline(int frameCount, int slotIndex)
			: base(frameCount, 0x160000000000000uL | (ulong)(uint)slotIndex)
		{
			this.slotIndex = slotIndex;
			attachmentNames = new string[frameCount];
			instant = true;
		}

		public void SetFrame(int frame, float time, string attachmentName)
		{
			frames[frame] = time;
			attachmentNames[frame] = attachmentName;
		}

		public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> events, float alpha, MixFrom from, bool add, bool mixOut, bool appliedPose)
		{
			Slot slot = skeleton.slots.Items[slotIndex];
			if (!slot.bone.active)
			{
				return;
			}
			SlotPose pose = (appliedPose ? slot.appliedPose : slot.pose);
			if (mixOut || time < frames[0])
			{
				if (from != MixFrom.Current)
				{
					SetAttachment(skeleton, pose, slot.data.attachmentName);
				}
			}
			else
			{
				SetAttachment(skeleton, pose, attachmentNames[Timeline.Search(frames, time)]);
			}
		}

		private void SetAttachment(Skeleton skeleton, SlotPose pose, string attachmentName)
		{
			pose.Attachment = ((attachmentName == null) ? null : skeleton.GetAttachment(slotIndex, attachmentName));
		}
	}
}
