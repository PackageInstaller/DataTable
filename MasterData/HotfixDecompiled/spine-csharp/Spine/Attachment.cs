namespace Spine
{
	public abstract class Attachment
	{
		private static readonly int[] Empty = new int[0];

		internal Attachment timelineAttachment;

		internal int[] timelineSlots = Empty;

		public string Name { get; }

		public Attachment TimelineAttachment
		{
			get
			{
				return timelineAttachment;
			}
			set
			{
				timelineAttachment = value;
			}
		}

		public int[] TimelineSlots
		{
			get
			{
				return timelineSlots;
			}
			set
			{
				timelineSlots = value;
			}
		}

		protected Attachment(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name", "name cannot be null");
			}
			Name = name;
			timelineAttachment = this;
		}

		protected Attachment(Attachment other)
		{
			Name = other.Name;
			timelineAttachment = other.timelineAttachment;
			timelineSlots = other.timelineSlots;
		}

		public bool IsTimelineActive(Slot[] slots, int slotIndex, bool appliedPose)
		{
			Slot slot = slots[slotIndex];
			if (slot.Bone.Active)
			{
				Attachment attachment = (appliedPose ? slot.AppliedPose : slot.Pose).Attachment;
				if (attachment != null && attachment.timelineAttachment == this)
				{
					return true;
				}
			}
			int i = 0;
			for (int num = timelineSlots.Length; i < num; i++)
			{
				slot = slots[timelineSlots[i]];
				if (slot.Bone.Active)
				{
					Attachment attachment2 = (appliedPose ? slot.AppliedPose : slot.Pose).Attachment;
					if (attachment2 != null && attachment2.timelineAttachment == this)
					{
						return true;
					}
				}
			}
			return false;
		}

		public override string ToString()
		{
			return Name;
		}

		public abstract Attachment Copy();
	}
}
