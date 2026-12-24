namespace Spine
{
	public class SlotData : PosedData<SlotPose>
	{
		internal int index;

		internal BoneData boneData;

		internal string attachmentName;

		internal BlendMode blendMode;

		public int Index => index;

		public BoneData BoneData => boneData;

		public string AttachmentName
		{
			get
			{
				return attachmentName;
			}
			set
			{
				attachmentName = value;
			}
		}

		public BlendMode BlendMode
		{
			get
			{
				return blendMode;
			}
			set
			{
				blendMode = value;
			}
		}

		public SlotData(int index, string name, BoneData boneData)
			: base(name, new SlotPose())
		{
			if (index < 0)
			{
				throw new ArgumentException("index must be >= 0.", "index");
			}
			if (boneData == null)
			{
				throw new ArgumentNullException("boneData", "boneData cannot be null.");
			}
			this.index = index;
			this.boneData = boneData;
		}
	}
}
