namespace Spine
{
	public class Slot : Posed<SlotData, SlotPose>
	{
		internal readonly Skeleton skeleton;

		internal readonly Bone bone;

		internal int attachmentState;

		public Bone Bone => bone;

		public Slot(SlotData data, Skeleton skeleton)
			: base(data, new SlotPose(), new SlotPose())
		{
			if (skeleton == null)
			{
				throw new ArgumentNullException("skeleton", "skeleton cannot be null.");
			}
			this.skeleton = skeleton;
			bone = skeleton.bones.Items[data.boneData.index];
			if (data.setupPose.GetDarkColor().HasValue)
			{
				pose.SetDarkColor(default(Color));
				constrainedPose.SetDarkColor(default(Color));
			}
			SetupPose();
		}

		public Slot(Slot slot, Bone bone, Skeleton skeleton)
			: base(slot.data, new SlotPose(), new SlotPose())
		{
			if (bone == null)
			{
				throw new ArgumentNullException("bone", "bone cannot be null.");
			}
			if (skeleton == null)
			{
				throw new ArgumentNullException("skeleton", "skeleton cannot be null.");
			}
			this.bone = bone;
			this.skeleton = skeleton;
			if (data.setupPose.GetDarkColor().HasValue)
			{
				pose.SetDarkColor(default(Color));
				constrainedPose.SetDarkColor(default(Color));
			}
			pose.Set(slot.pose);
		}

		public override void SetupPose()
		{
			pose.SetColor(data.setupPose.GetColor());
			if (pose.GetDarkColor().HasValue)
			{
				pose.SetDarkColor(data.setupPose.GetDarkColor());
			}
			pose.sequenceIndex = data.setupPose.sequenceIndex;
			if (data.attachmentName == null)
			{
				pose.Attachment = null;
				return;
			}
			pose.attachment = null;
			pose.Attachment = skeleton.GetAttachment(data.index, data.attachmentName);
		}
	}
}
