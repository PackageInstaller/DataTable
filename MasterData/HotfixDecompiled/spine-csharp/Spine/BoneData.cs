namespace Spine
{
	public class BoneData : PosedData<BonePose>
	{
		internal int index;

		internal BoneData parent;

		internal float length;

		public int Index => index;

		public BoneData Parent => parent;

		public float Length
		{
			get
			{
				return length;
			}
			set
			{
				length = value;
			}
		}

		public BoneData(int index, string name, BoneData parent)
			: base(name, new BonePose())
		{
			if (index < 0)
			{
				throw new ArgumentException("index must be >= 0", "index");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name", "name cannot be null.");
			}
			this.index = index;
			this.parent = parent;
		}

		public BoneData(BoneData data, BoneData parent)
			: this(data.index, data.name, parent)
		{
			length = data.length;
			setupPose.Set(data.setupPose);
		}
	}
}
