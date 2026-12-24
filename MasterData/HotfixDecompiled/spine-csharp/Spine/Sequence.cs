namespace Spine
{
	public class Sequence
	{
		private static int nextID = 0;

		private static readonly object nextIdLock = new object();

		internal readonly int id;

		internal readonly TextureRegion[] regions;

		internal readonly bool pathSuffix;

		internal float[][] uvs;

		internal float[][] offsets;

		internal int start;

		internal int digits;

		internal int setupIndex;

		public int Start
		{
			get
			{
				return start;
			}
			set
			{
				start = value;
			}
		}

		public int Digits
		{
			get
			{
				return digits;
			}
			set
			{
				digits = value;
			}
		}

		public int SetupIndex
		{
			get
			{
				return setupIndex;
			}
			set
			{
				setupIndex = value;
			}
		}

		public TextureRegion[] Regions => regions;

		public bool HasPathSuffix => pathSuffix;

		public int Id => id;

		public Sequence(int count, bool pathSuffix)
		{
			lock (nextIdLock)
			{
				id = nextID++;
			}
			regions = new TextureRegion[count];
			this.pathSuffix = pathSuffix;
		}

		public Sequence(Sequence other)
		{
			lock (nextIdLock)
			{
				id = nextID++;
			}
			int num = other.regions.Length;
			regions = new TextureRegion[num];
			Array.Copy(other.regions, 0, regions, 0, num);
			start = other.start;
			digits = other.digits;
			setupIndex = other.setupIndex;
			pathSuffix = other.pathSuffix;
			if (other.uvs != null)
			{
				int num2 = other.uvs[0].Length;
				uvs = new float[num][];
				for (int i = 0; i < num; i++)
				{
					uvs[i] = new float[num2];
					Array.Copy(other.uvs[i], 0, uvs[i], 0, num2);
				}
			}
			if (other.offsets != null)
			{
				offsets = new float[num][];
				for (int j = 0; j < num; j++)
				{
					offsets[j] = new float[8];
					Array.Copy(other.offsets[j], 0, offsets[j], 0, 8);
				}
			}
		}

		public void Update(IHasSequence attachment)
		{
			int num = regions.Length;
			if (attachment is RegionAttachment regionAttachment)
			{
				uvs = new float[num][];
				offsets = new float[num][];
				for (int i = 0; i < num; i++)
				{
					uvs[i] = new float[8];
					offsets[i] = new float[8];
					RegionAttachment.ComputeUVs(regions[i], regionAttachment.x, regionAttachment.y, regionAttachment.scaleX, regionAttachment.scaleY, regionAttachment.rotation, regionAttachment.width, regionAttachment.height, offsets[i], uvs[i]);
				}
			}
			else if (attachment is MeshAttachment { regionUVs: var regionUVs })
			{
				uvs = new float[num][];
				offsets = null;
				for (int j = 0; j < num; j++)
				{
					uvs[j] = new float[regionUVs.Length];
					MeshAttachment.ComputeUVs(regions[j], regionUVs, uvs[j]);
				}
			}
		}

		public int ResolveIndex(SlotPose pose)
		{
			int num = pose.SequenceIndex;
			if (num == -1)
			{
				num = setupIndex;
			}
			if (num >= regions.Length)
			{
				num = regions.Length - 1;
			}
			return num;
		}

		public TextureRegion GetRegion(int index)
		{
			return regions[index];
		}

		public float[] GetUVs(int index)
		{
			return uvs[index];
		}

		public float[] GetOffsets(int index)
		{
			return offsets[index];
		}

		public string GetPath(string basePath, int index)
		{
			if (!pathSuffix)
			{
				return basePath;
			}
			StringBuilder stringBuilder = new StringBuilder(basePath.Length + digits);
			stringBuilder.Append(basePath);
			string text = (start + index).ToString();
			for (int num = digits - text.Length; num > 0; num--)
			{
				stringBuilder.Append('0');
			}
			stringBuilder.Append(text);
			return stringBuilder.ToString();
		}
	}
}
